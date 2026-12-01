using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Windows.Media;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Win32.Interop.Methods;
using UrbanUI.WPF.Win32.Interop.Values;
using static UrbanUI.WPF.Win32.Interop.Structs.InteropStructs;

namespace UrbanUI.WPF.Controls.Window
{
   /// <summary>
   /// Draws a soft shadow around a window with four windows, one per edge. Owned windows always sit above their owner, so a single
   /// window behind it is not possible; the edges cover only the area outside the window. Each edge is an owned, layered,
   /// click-through, never-activated tool window (no taskbar button, no Alt+Tab entry) drawn with <c>UpdateLayeredWindow</c> from a
   /// premultiplied 32-bit bitmap. The edges follow the owner from inside its <c>WM_WINDOWPOSCHANGED</c>, before the message returns,
   /// hide while it is hidden, minimized or maximized, redraw for its DPI, and are destroyed with it. Create and dispose it on the
   /// owner's thread.
   /// </summary>
   internal sealed class WindowShadow : IDisposable
   {
      private delegate IntPtr WindowProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);

      private const int ExtendedStyle = InteropValues.WS_EX_LAYERED | InteropValues.WS_EX_TRANSPARENT | InteropValues.WS_EX_NOACTIVATE | InteropValues.WS_EX_TOOLWINDOW;
      private const int Style = InteropValues.WS_POPUP | InteropValues.WS_DISABLED;
      private const uint MoveFlags = InteropValues.SWP_NOSIZE | InteropValues.SWP_NOZORDER | InteropValues.SWP_NOACTIVATE | InteropValues.SWP_NOOWNERZORDER;
      private const int CapacityStep = 64;

      private static readonly object ClassGate = new object();
      private static readonly ConcurrentDictionary<IntPtr, Edge> LiveEdges = new ConcurrentDictionary<IntPtr, Edge>();
      private static WindowProc _windowProc;
      private static string _className;
      private static IntPtr _instance;

      private readonly IntPtr _owner;
      private readonly HwndSource _source;
      private readonly HwndSourceHook _hook;
      private readonly object _traceOwner;
      private readonly Edge[] _edges = new Edge[WindowShadowRenderer.EdgeCount];
      private Color _color;
      private double _blurRadius;
      private double _opacity;
      private double _scale;
      private RECT _window;
      private bool _hasWindow;
      private bool _dirty = true;
      private bool _disposed;

      private sealed class Edge
      {
         internal IntPtr Hwnd;
         internal IntPtr Dc;
         internal IntPtr Bitmap;
         internal IntPtr OldBitmap;
         internal IntPtr Bits;
         internal int CapacityWidth;
         internal int CapacityHeight;
         internal int Width;
         internal int Height;
         internal int[] Buffer;
      }

      private WindowShadow(IntPtr owner, HwndSource source, Color color, double blurRadius, double opacity, double scale, object traceOwner)
      {
         _owner = owner;
         _source = source;
         _color = color;
         _blurRadius = blurRadius;
         _opacity = opacity;
         _scale = scale;
         _traceOwner = traceOwner;
         // One delegate instance, so Dispose removes exactly the hook that was added.
         _hook = OwnerHook;
      }

      /// <summary>Gets the number of shadow edge windows alive in the process.</summary>
      internal static int LiveWindowCount => LiveEdges.Count;

      /// <summary>Gets the edge window handles, in the order top, bottom, left, right. A destroyed edge is zero.</summary>
      internal IntPtr[] Handles
      {
         get
         {
            var handles = new IntPtr[_edges.Length];
            for (int i = 0; i < _edges.Length; i++)
            {
               handles[i] = _edges[i]?.Hwnd ?? IntPtr.Zero;
            }
            return handles;
         }
      }

      /// <summary>Gets whether any edge window is visible.</summary>
      internal bool IsShown
      {
         get
         {
            foreach (Edge edge in _edges)
            {
               if (edge != null && edge.Hwnd != IntPtr.Zero && InteropMethods.IsWindowVisible(edge.Hwnd))
               {
                  return true;
               }
            }
            return false;
         }
      }

      /// <summary>Gets how far the shadow reaches past the window, in device pixels.</summary>
      internal int Extent => WindowShadowRenderer.Extent(_blurRadius, _scale);

      /// <summary>Gets the device pixels per DIP the shadow is drawn for.</summary>
      internal double Scale => _scale;

      /// <summary>Gets how often an edge bitmap was drawn. A move only repositions the edges and draws nothing.</summary>
      internal int RedrawCount { get; private set; }

      /// <summary>Gets whether the shadow was disposed, by its window or because its owner was destroyed.</summary>
      internal bool IsDisposed => _disposed;

      /// <summary>
      /// Creates the shadow for an owner window that has an <see cref="HwndSource"/>. Returns null, with a warning, when the edge
      /// windows cannot be created.
      /// </summary>
      internal static WindowShadow TryCreate(IntPtr owner, Color color, double blurRadius, double opacity, double fallbackScale, object traceOwner)
      {
         HwndSource source = owner == IntPtr.Zero ? null : HwndSource.FromHwnd(owner);
         if (source == null || source.IsDisposed)
         {
            return null;
         }
         string className = EnsureWindowClass(traceOwner);
         if (className == null)
         {
            return null;
         }
         var shadow = new WindowShadow(owner, source, color, blurRadius, opacity, ReadScale(owner, fallbackScale), traceOwner);
         for (int i = 0; i < shadow._edges.Length; i++)
         {
            IntPtr hwnd = InteropMethods.CreateWindowEx(ExtendedStyle, className, string.Empty, Style, 0, 0, 0, 0, owner, IntPtr.Zero, _instance, IntPtr.Zero);
            if (hwnd == IntPtr.Zero)
            {
               UrbanTrace.WarnOnce(traceOwner, "Window.Shadow.Create", "The shadow windows could not be created (error " + Marshal.GetLastWin32Error() + "); the window has no shadow of its own.");
               shadow.Dispose();
               return null;
            }
            var edge = new Edge { Hwnd = hwnd };
            LiveEdges[hwnd] = edge;
            shadow._edges[i] = edge;
         }
         source.AddHook(shadow._hook);
         shadow.Sync();
         return shadow;
      }

      /// <summary>Changes the color, blur radius (DIPs) and opacity, and redraws the edges when one of them changed.</summary>
      internal void SetAppearance(Color color, double blurRadius, double opacity)
      {
         if (_color == color && _blurRadius == blurRadius && _opacity == opacity)
         {
            return;
         }
         _color = color;
         _blurRadius = blurRadius;
         _opacity = opacity;
         _dirty = true;
         Sync();
      }

      /// <summary>
      /// Lays the edges out around the owner as it is now: hidden while the owner is hidden, minimized or maximized, moved when it
      /// moved, and redrawn when its size or the appearance changed.
      /// </summary>
      internal void Sync()
      {
         if (_disposed)
         {
            return;
         }
         int extent = Extent;
         if (extent <= 0
            || !InteropMethods.IsWindowVisible(_owner)
            || InteropMethods.IsIconic(_owner)
            || InteropMethods.IsZoomed(_owner)
            || !InteropMethods.GetWindowRect(_owner, out RECT window)
            || window.Right <= window.Left
            || window.Bottom <= window.Top)
         {
            Hide();
            return;
         }
         RECT[] bounds = WindowShadowRenderer.Layout(window, extent);
         bool resized = _dirty || !_hasWindow
            || window.Right - window.Left != _window.Right - _window.Left
            || window.Bottom - window.Top != _window.Bottom - _window.Top;
         if (resized)
         {
            for (int i = 0; i < _edges.Length; i++)
            {
               Redraw(_edges[i], bounds[i], window, extent);
            }
            _dirty = false;
         }
         else if (window.Left != _window.Left || window.Top != _window.Top)
         {
            Move(bounds);
         }
         _window = window;
         _hasWindow = true;
         Show();
      }

      /// <summary>
      /// Watches the owner. Runs inside the owner's window procedure, so the edges are in place before the move or size change
      /// that caused the message is composed.
      /// </summary>
      internal IntPtr OwnerHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
      {
         switch (msg)
         {
            case InteropValues.WM_WINDOWPOSCHANGED:
            case InteropValues.WM_SIZE:
               Sync();
               break;
            case InteropValues.WM_DPICHANGED:
               int dpi = (int)(wParam.ToInt64() & 0xFFFF);
               if (dpi > 0 && Math.Abs(dpi / 96.0 - _scale) > 0.0001)
               {
                  _scale = dpi / 96.0;
                  _dirty = true;
                  Sync();
               }
               break;
            case InteropValues.WM_DESTROY:
               // Windows destroys owned windows before their owner, so only the bitmaps are left to free.
               Dispose();
               break;
         }
         return IntPtr.Zero;
      }

      /// <summary>Reads a premultiplied BGRA pixel of an edge bitmap as it was last drawn.</summary>
      internal int PixelAt(int edge, int x, int y)
      {
         Edge target = _edges[edge];
         if (target == null || target.Bits == IntPtr.Zero || x < 0 || y < 0 || x >= target.Width || y >= target.Height)
         {
            throw new ArgumentOutOfRangeException(nameof(x));
         }
         return Marshal.ReadInt32(IntPtr.Add(target.Bits, (y * target.CapacityWidth + x) * 4));
      }

      /// <summary>Gets the size, in device pixels, an edge bitmap was last drawn at.</summary>
      internal System.Windows.Size EdgeSize(int edge)
      {
         Edge target = _edges[edge];
         return target == null ? new System.Windows.Size(0, 0) : new System.Windows.Size(target.Width, target.Height);
      }

      /// <summary>Destroys the edge windows and frees their bitmaps.</summary>
      public void Dispose()
      {
         if (_disposed)
         {
            return;
         }
         _disposed = true;
         if (!_source.IsDisposed)
         {
            _source.RemoveHook(_hook);
         }
         foreach (Edge edge in _edges)
         {
            if (edge == null)
            {
               continue;
            }
            IntPtr hwnd = edge.Hwnd;
            if (hwnd != IntPtr.Zero)
            {
               edge.Hwnd = IntPtr.Zero;
               LiveEdges.TryRemove(hwnd, out _);
               InteropMethods.DestroyWindow(hwnd);
            }
            FreeBitmap(edge);
            edge.Buffer = null;
         }
      }

      private void Redraw(Edge edge, RECT bounds, RECT window, int extent)
      {
         if (edge == null || edge.Hwnd == IntPtr.Zero)
         {
            return;
         }
         int width = bounds.Right - bounds.Left;
         int height = bounds.Bottom - bounds.Top;
         if (width <= 0 || height <= 0)
         {
            return;
         }
         if (!EnsureBitmap(edge, width, height))
         {
            UrbanTrace.WarnOnce(_traceOwner, "Window.Shadow.Bitmap", "The shadow bitmap could not be created (error " + Marshal.GetLastWin32Error() + "); the shadow may not show.");
            return;
         }
         int count = width * height;
         if (edge.Buffer == null || edge.Buffer.Length < count)
         {
            edge.Buffer = new int[count];
         }
         WindowShadowRenderer.Fill(edge.Buffer, bounds, window, extent, _color, _opacity);
         int stride = edge.CapacityWidth * 4;
         for (int y = 0; y < height; y++)
         {
            Marshal.Copy(edge.Buffer, y * width, IntPtr.Add(edge.Bits, y * stride), width);
         }
         edge.Width = width;
         edge.Height = height;
         var position = new POINT(bounds.Left, bounds.Top);
         var size = new SIZE { cx = width, cy = height };
         var origin = new POINT(0, 0);
         var blend = new BLENDFUNCTION { BlendOp = InteropValues.AC_SRC_OVER, SourceConstantAlpha = 255, AlphaFormat = InteropValues.AC_SRC_ALPHA };
         if (!InteropMethods.UpdateLayeredWindow(edge.Hwnd, IntPtr.Zero, ref position, ref size, edge.Dc, ref origin, 0, ref blend, InteropValues.ULW_ALPHA))
         {
            UrbanTrace.WarnOnce(_traceOwner, "Window.Shadow.Update", "UpdateLayeredWindow failed (error " + Marshal.GetLastWin32Error() + "); the shadow may not show.");
         }
         RedrawCount++;
      }

      /// <summary>Moves the edges in one batch, so they land together.</summary>
      private void Move(RECT[] bounds)
      {
         IntPtr batch = InteropMethods.BeginDeferWindowPos(_edges.Length);
         for (int i = 0; i < _edges.Length && batch != IntPtr.Zero; i++)
         {
            Edge edge = _edges[i];
            if (edge != null && edge.Hwnd != IntPtr.Zero)
            {
               batch = InteropMethods.DeferWindowPos(batch, edge.Hwnd, IntPtr.Zero, bounds[i].Left, bounds[i].Top, 0, 0, MoveFlags);
            }
         }
         if (batch != IntPtr.Zero && InteropMethods.EndDeferWindowPos(batch))
         {
            return;
         }
         for (int i = 0; i < _edges.Length; i++)
         {
            Edge edge = _edges[i];
            if (edge != null && edge.Hwnd != IntPtr.Zero)
            {
               InteropMethods.SetWindowPos(edge.Hwnd, IntPtr.Zero, bounds[i].Left, bounds[i].Top, 0, 0, MoveFlags);
            }
         }
      }

      private void Show()
      {
         foreach (Edge edge in _edges)
         {
            if (edge != null && edge.Hwnd != IntPtr.Zero && edge.Width > 0 && !InteropMethods.IsWindowVisible(edge.Hwnd))
            {
               InteropMethods.ShowWindow(edge.Hwnd, InteropValues.SW_SHOWNOACTIVATE);
            }
         }
      }

      private void Hide()
      {
         foreach (Edge edge in _edges)
         {
            if (edge != null && edge.Hwnd != IntPtr.Zero && InteropMethods.IsWindowVisible(edge.Hwnd))
            {
               InteropMethods.ShowWindow(edge.Hwnd, InteropValues.SW_HIDE);
            }
         }
      }

      /// <summary>Makes sure the edge has a top-down 32-bit bitmap of at least the size, grown in steps so resizing rarely reallocates.</summary>
      private static bool EnsureBitmap(Edge edge, int width, int height)
      {
         if (edge.Bitmap != IntPtr.Zero && edge.CapacityWidth >= width && edge.CapacityHeight >= height)
         {
            return true;
         }
         int capacityWidth = RoundUp(Math.Max(width, edge.CapacityWidth + edge.CapacityWidth / 2));
         int capacityHeight = RoundUp(Math.Max(height, edge.CapacityHeight + edge.CapacityHeight / 2));
         FreeBitmap(edge);
         var header = new BITMAPINFOHEADER
         {
            biSize = Marshal.SizeOf(typeof(BITMAPINFOHEADER)),
            biWidth = capacityWidth,
            biHeight = -capacityHeight,
            biPlanes = 1,
            biBitCount = 32,
            biCompression = InteropValues.BI_RGB
         };
         IntPtr dc = InteropMethods.CreateCompatibleDC(IntPtr.Zero);
         if (dc == IntPtr.Zero)
         {
            return false;
         }
         IntPtr bitmap = InteropMethods.CreateDIBSection(IntPtr.Zero, ref header, InteropValues.DIB_RGB_COLORS, out IntPtr bits, IntPtr.Zero, 0);
         if (bitmap == IntPtr.Zero || bits == IntPtr.Zero)
         {
            if (bitmap != IntPtr.Zero)
            {
               InteropMethods.DeleteObject(bitmap);
            }
            InteropMethods.DeleteDC(dc);
            return false;
         }
         edge.OldBitmap = InteropMethods.SelectObject(dc, bitmap);
         edge.Dc = dc;
         edge.Bitmap = bitmap;
         edge.Bits = bits;
         edge.CapacityWidth = capacityWidth;
         edge.CapacityHeight = capacityHeight;
         return true;
      }

      private static void FreeBitmap(Edge edge)
      {
         if (edge.Dc != IntPtr.Zero)
         {
            if (edge.OldBitmap != IntPtr.Zero)
            {
               InteropMethods.SelectObject(edge.Dc, edge.OldBitmap);
            }
            InteropMethods.DeleteDC(edge.Dc);
         }
         if (edge.Bitmap != IntPtr.Zero)
         {
            InteropMethods.DeleteObject(edge.Bitmap);
         }
         edge.Dc = IntPtr.Zero;
         edge.Bitmap = IntPtr.Zero;
         edge.OldBitmap = IntPtr.Zero;
         edge.Bits = IntPtr.Zero;
         edge.CapacityWidth = 0;
         edge.CapacityHeight = 0;
         edge.Width = 0;
         edge.Height = 0;
      }

      private static int RoundUp(int value)
      {
         return (value + CapacityStep - 1) / CapacityStep * CapacityStep;
      }

      private static double ReadScale(IntPtr hwnd, double fallback)
      {
         try
         {
            uint dpi = InteropMethods.GetDpiForWindow(hwnd);
            if (dpi > 0)
            {
               return dpi / 96.0;
            }
         }
         catch (EntryPointNotFoundException)
         {
            // Before Windows 10 1607 the DPI comes from WPF.
         }
         return fallback > 0 ? fallback : 1.0;
      }

      private static string EnsureWindowClass(object traceOwner)
      {
         lock (ClassGate)
         {
            if (_className != null)
            {
               return _className;
            }
            var proc = new WindowProc(EdgeWindowProc);
            IntPtr instance = InteropMethods.GetModuleHandle(null);
            // A name per load of the library, so two copies in one process never share a window procedure.
            string name = "UrbanUI.WindowShadow." + Guid.NewGuid().ToString("N");
            var windowClass = new WNDCLASSEX
            {
               cbSize = Marshal.SizeOf(typeof(WNDCLASSEX)),
               lpfnWndProc = Marshal.GetFunctionPointerForDelegate(proc),
               hInstance = instance,
               lpszClassName = name
            };
            if (InteropMethods.RegisterClassEx(ref windowClass) == 0)
            {
               UrbanTrace.WarnOnce(traceOwner, "Window.Shadow.Class", "The shadow window class could not be registered (error " + Marshal.GetLastWin32Error() + "); the window has no shadow of its own.");
               return null;
            }
            // The class calls the procedure for as long as the process runs, so it stays referenced.
            _windowProc = proc;
            _instance = instance;
            _className = name;
            return name;
         }
      }

      private static IntPtr EdgeWindowProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam)
      {
         switch ((int)msg)
         {
            case InteropValues.WM_NCHITTEST:
               // Clicks and the pointer go to whatever is below the shadow.
               return new IntPtr(InteropValues.HTTRANSPARENT);
            case InteropValues.WM_MOUSEACTIVATE:
               return new IntPtr(InteropValues.MA_NOACTIVATE);
            case InteropValues.WM_SHOWWINDOW:
               // Windows hides and shows owned windows with their owner when it is minimized and restored. The shadow decides that
               // itself, because a window restored to maximized must not get its shadow back.
               if (lParam != IntPtr.Zero)
               {
                  return IntPtr.Zero;
               }
               break;
            case InteropValues.WM_NCDESTROY:
               if (LiveEdges.TryRemove(hwnd, out Edge edge))
               {
                  edge.Hwnd = IntPtr.Zero;
               }
               break;
         }
         return InteropMethods.DefWindowProc(hwnd, msg, wParam, lParam);
      }
   }
}
