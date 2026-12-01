using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Win32.Helper;
namespace UrbanUI.WPF.Tests.Windowing
{
   /// <summary>
   /// <c>ShadowMode="Custom"</c>: four owned, layered, click-through tool windows around the window. The tests read the edge windows'
   /// styles, owners, rectangles and bitmaps; they never read the screen.
   /// </summary>
   [TestClass]
   [TestCategory("Hwnd")]
   public class UrbanWindowCustomShadowTests
   {
      private const string Win11_22H2 = "10.0.22621";
      private const string Win10_22H2 = "10.0.19045";
      private const int NcRenderingPolicy = 2;
      private const int GWL_STYLE = -16;
      private const int GWL_EXSTYLE = -20;
      private const int GW_OWNER = 4;
      private const int WS_POPUP = unchecked((int)0x80000000);
      private const int WS_DISABLED = 0x08000000;
      private const int WS_SYSMENU = 0x00080000;
      private const int WS_EX_TRANSPARENT = 0x00000020;
      private const int WS_EX_TOOLWINDOW = 0x00000080;
      private const int WS_EX_APPWINDOW = 0x00040000;
      private const int WS_EX_LAYERED = 0x00080000;
      private const int WS_EX_NOACTIVATE = 0x08000000;
      private const int WM_NCHITTEST = 0x0084;
      private const int WM_MOUSEACTIVATE = 0x0021;
      private const int WM_DPICHANGED = 0x02E0;
      private const int HTTRANSPARENT = -1;
      private const int MA_NOACTIVATE = 3;
      private const uint SWP_NOSIZE = 0x0001;
      private const uint SWP_NOMOVE = 0x0002;
      private const uint SWP_NOZORDER = 0x0004;
      private const uint SWP_NOACTIVATE = 0x0010;
      private const int SW_SHOWNOACTIVATE = 4;
      private const int SW_SHOWMINNOACTIVE = 7;
      private const uint GR_GDIOBJECTS = 0;
      private const uint GR_USEROBJECTS = 1;
      [StructLayout(LayoutKind.Sequential)]
      private struct RECT
      {
         public int Left, Top, Right, Bottom;
      }
      [DllImport("user32.dll")]
      private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
      [DllImport("user32.dll")]
      private static extern IntPtr GetWindow(IntPtr hWnd, int uCmd);
      [DllImport("user32.dll")]
      [return: MarshalAs(UnmanagedType.Bool)]
      private static extern bool IsWindow(IntPtr hWnd);
      [DllImport("user32.dll")]
      [return: MarshalAs(UnmanagedType.Bool)]
      private static extern bool IsWindowVisible(IntPtr hWnd);
      [DllImport("user32.dll")]
      [return: MarshalAs(UnmanagedType.Bool)]
      private static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);
      [DllImport("user32.dll")]
      [return: MarshalAs(UnmanagedType.Bool)]
      private static extern bool SetWindowPos(IntPtr hWnd, IntPtr insertAfter, int x, int y, int cx, int cy, uint flags);
      [DllImport("user32.dll")]
      [return: MarshalAs(UnmanagedType.Bool)]
      private static extern bool ShowWindow(IntPtr hWnd, int command);
      [DllImport("user32.dll")]
      private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
      [DllImport("user32.dll")]
      private static extern uint GetGuiResources(IntPtr process, uint flags);
      [DllImport("kernel32.dll")]
      private static extern IntPtr GetCurrentProcess();
      [DllImport("dwmapi.dll")]
      private static extern int DwmGetWindowAttribute(IntPtr hwnd, int attribute, out int value, int size);
      public TestContext TestContext { get; set; }
      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }
      private static void RequireShownWindow()
      {
         if (TestWindow.IsHeadless)
            Assert.Inconclusive("The shadow is laid out around a shown window; it is skipped with " + TestWindow.HeadlessVariable + "=1.");
      }
      private static UrbanWindow Create()
      {
         return new UrbanWindow { Width = 480, Height = 320, Content = new Grid(), ShadowMode = WindowShadowMode.Custom };
      }
      private static IntPtr Show(UrbanWindow window, IDwmApi api, string os = Win11_22H2, bool highContrast = false)
      {
         window.DwmApi = api;
         var environment = new BackdropEnvironment(Version.Parse(os), true, highContrast, false);
         window.EnvironmentReader = w => environment;
         IntPtr hwnd = TestWindow.ShowWindow(window);
         TestWindow.Pump();
         return hwnd;
      }
      private static RECT Bounds(IntPtr hwnd)
      {
         Assert.IsTrue(GetWindowRect(hwnd, out RECT rect));
         return rect;
      }
      private static string Text(RECT r)
      {
         return r.Left + "," + r.Top + "," + r.Right + "," + r.Bottom;
      }
      /// <summary>Checks that the four edges sit around the window as it is now.</summary>
      private static void AssertSurrounds(WindowShadow shadow, IntPtr hwnd, string when)
      {
         RECT w = Bounds(hwnd);
         int e = shadow.Extent;
         IntPtr[] edges = shadow.Handles;
         Assert.AreEqual(Text(new RECT { Left = w.Left - e, Top = w.Top - e, Right = w.Right + e, Bottom = w.Top }), Text(Bounds(edges[WindowShadowRenderer.Top])), when + ": top");
         Assert.AreEqual(Text(new RECT { Left = w.Left - e, Top = w.Bottom, Right = w.Right + e, Bottom = w.Bottom + e }), Text(Bounds(edges[WindowShadowRenderer.Bottom])), when + ": bottom");
         Assert.AreEqual(Text(new RECT { Left = w.Left - e, Top = w.Top, Right = w.Left, Bottom = w.Bottom }), Text(Bounds(edges[WindowShadowRenderer.Left])), when + ": left");
         Assert.AreEqual(Text(new RECT { Left = w.Right, Top = w.Top, Right = w.Right + e, Bottom = w.Bottom }), Text(Bounds(edges[WindowShadowRenderer.Right])), when + ": right");
      }
      private static void AssertAllVisible(WindowShadow shadow, bool visible, string when)
      {
         foreach (IntPtr edge in shadow.Handles)
         {
            Assert.AreEqual(visible, IsWindowVisible(edge), when);
         }
         Assert.AreEqual(visible, shadow.IsShown, when);
      }
      private static int[] PolicyCalls(RecordingDwmApi api)
      {
         return api.AttributeCalls.Where(c => c.Attribute == NcRenderingPolicy).Select(c => c.Value).ToArray();
      }
      private static int Alpha(int pixel) => (pixel >> 24) & 0xFF;
      [TestMethod]
      public void DefaultWindowHasNoShadowWindows()
      {
         WpfTestHost.Run(() =>
         {
            int before = WindowShadow.LiveWindowCount;
            var window = new UrbanWindow { Content = new Grid() };
            try
            {
               Show(window, new RecordingDwmApi());
               Assert.IsNull(window.CustomShadow);
               Assert.AreEqual(before, WindowShadow.LiveWindowCount);
               window.ShadowMode = WindowShadowMode.None;
               Assert.IsNull(window.CustomShadow, "None draws no shadow either");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void CustomShadowUsesFourOwnedLayeredToolWindows()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            UrbanWindow window = Create();
            int before = WindowShadow.LiveWindowCount;
            try
            {
               IntPtr hwnd = Show(window, api);
               CollectionAssert.Contains(api.AttributeCalls, (NcRenderingPolicy, 1), "the Windows shadow and frame are off");
               WindowShadow shadow = window.CustomShadow;
               Assert.IsNotNull(shadow);
               Assert.AreEqual(before + 4, WindowShadow.LiveWindowCount);
               Assert.AreEqual(4, shadow.Handles.Distinct().Count());
               foreach (IntPtr edge in shadow.Handles)
               {
                  Assert.IsTrue(IsWindow(edge));
                  Assert.AreEqual(hwnd, GetWindow(edge, GW_OWNER), "owned by the window, so it moves in the z-order with it");
                  int ex = GetWindowLong(edge, GWL_EXSTYLE);
                  Assert.AreEqual(WS_EX_LAYERED, ex & WS_EX_LAYERED, "layered");
                  Assert.AreEqual(WS_EX_TRANSPARENT, ex & WS_EX_TRANSPARENT, "click-through");
                  Assert.AreEqual(WS_EX_NOACTIVATE, ex & WS_EX_NOACTIVATE, "never activated");
                  Assert.AreEqual(WS_EX_TOOLWINDOW, ex & WS_EX_TOOLWINDOW, "a tool window has no Alt+Tab entry");
                  Assert.AreEqual(0, ex & WS_EX_APPWINDOW, "an owned window without WS_EX_APPWINDOW has no taskbar button");
                  int style = GetWindowLong(edge, GWL_STYLE);
                  Assert.AreEqual(WS_POPUP, style & WS_POPUP);
                  Assert.AreEqual(WS_DISABLED, style & WS_DISABLED, "takes no input");
                  Assert.AreEqual(HTTRANSPARENT, SendMessage(edge, WM_NCHITTEST, IntPtr.Zero, IntPtr.Zero).ToInt32(), "the pointer goes through");
                  Assert.AreEqual(MA_NOACTIVATE, SendMessage(edge, WM_MOUSEACTIVATE, hwnd, IntPtr.Zero).ToInt32());
               }
               Assert.AreEqual(0, GetWindowLong(hwnd, GWL_STYLE) & WS_SYSMENU, "WS_SYSMENU stays off");
               Assert.AreEqual(WindowStyle.SingleBorderWindow, window.WindowStyle);
               Assert.IsFalse(window.AllowsTransparency);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void CustomShadowSurroundsTheWindow()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            UrbanWindow window = Create();
            try
            {
               IntPtr hwnd = Show(window, new RecordingDwmApi());
               WindowShadow shadow = window.CustomShadow;
               Assert.AreEqual(VisualTreeHelper.GetDpi(window).DpiScaleX, shadow.Scale, 1e-6, "drawn for the window's DPI");
               Assert.AreEqual(WindowShadowRenderer.Extent(16, shadow.Scale), shadow.Extent);
               AssertAllVisible(shadow, true, "shown with the window");
               AssertSurrounds(shadow, hwnd, "shown");
               RECT w = Bounds(hwnd);
               Assert.AreEqual(w.Right - w.Left + 2 * shadow.Extent, shadow.EdgeSize(WindowShadowRenderer.Top).Width);
               Assert.AreEqual(w.Bottom - w.Top, shadow.EdgeSize(WindowShadowRenderer.Left).Height);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void CustomShadowFollowsMovesAndResizesAtOnce()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            UrbanWindow window = Create();
            try
            {
               IntPtr hwnd = Show(window, new RecordingDwmApi());
               WindowShadow shadow = window.CustomShadow;
               int redraws = shadow.RedrawCount;
               RECT start = Bounds(hwnd);
               for (int step = 1; step <= 5; step++)
               {
                  Assert.IsTrue(SetWindowPos(hwnd, IntPtr.Zero, start.Left + 13 * step, start.Top + 7 * step, 0, 0, SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE));
                  // No dispatcher pump: the edges are in place by the time the move returns.
                  AssertSurrounds(shadow, hwnd, "move " + step);
               }
               Assert.AreEqual(redraws, shadow.RedrawCount, "moving draws nothing, it only repositions");
               Assert.IsTrue(SetWindowPos(hwnd, IntPtr.Zero, 0, 0, start.Right - start.Left + 60, start.Bottom - start.Top + 40, SWP_NOMOVE | SWP_NOZORDER | SWP_NOACTIVATE));
               AssertSurrounds(shadow, hwnd, "resize");
               Assert.IsTrue(shadow.RedrawCount > redraws, "resizing redraws the edges");
               RECT resized = Bounds(hwnd);
               Assert.AreEqual(resized.Right - resized.Left + 2 * shadow.Extent, shadow.EdgeSize(WindowShadowRenderer.Top).Width);
               Assert.IsTrue(SetWindowPos(hwnd, IntPtr.Zero, start.Left - 20, start.Top - 10, 300, 200, SWP_NOZORDER | SWP_NOACTIVATE));
               AssertSurrounds(shadow, hwnd, "move and resize from the top left");
               TestWindow.Pump();
               AssertSurrounds(shadow, hwnd, "after WPF caught up");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void CustomShadowHidesWhileMaximizedMinimizedOrHidden()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            UrbanWindow window = Create();
            try
            {
               IntPtr hwnd = Show(window, new RecordingDwmApi());
               WindowShadow shadow = window.CustomShadow;
               AssertAllVisible(shadow, true, "normal");
               window.WindowState = WindowState.Maximized;
               TestWindow.Pump();
               AssertAllVisible(shadow, false, "maximized");
               window.WindowState = WindowState.Normal;
               TestWindow.Pump();
               AssertAllVisible(shadow, true, "restored from maximized");
               AssertSurrounds(shadow, hwnd, "restored from maximized");
               ShowWindow(hwnd, SW_SHOWMINNOACTIVE);
               TestWindow.Pump();
               AssertAllVisible(shadow, false, "minimized");
               ShowWindow(hwnd, SW_SHOWNOACTIVATE);
               TestWindow.Pump();
               Assert.AreEqual(WindowState.Normal, window.WindowState);
               AssertAllVisible(shadow, true, "restored from minimized");
               AssertSurrounds(shadow, hwnd, "restored from minimized");
               window.Hide();
               TestWindow.Pump();
               AssertAllVisible(shadow, false, "hidden");
               window.Show();
               TestWindow.Pump();
               AssertAllVisible(shadow, true, "shown again");
               AssertSurrounds(shadow, hwnd, "shown again");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void CustomShadowIsDestroyedWithTheWindow()
      {
         WpfTestHost.Run(() =>
         {
            int before = WindowShadow.LiveWindowCount;
            UrbanWindow window = Create();
            bool closed = false;
            try
            {
               Show(window, new RecordingDwmApi());
               WindowShadow shadow = window.CustomShadow;
               IntPtr[] edges = shadow.Handles;
               Assert.IsTrue(edges.All(IsWindow));
               WpfTestHost.CloseWindow(window);
               closed = true;
               Assert.IsTrue(edges.All(e => !IsWindow(e)), "every edge window is gone");
               Assert.IsTrue(shadow.IsDisposed);
               Assert.IsNull(window.CustomShadow);
               Assert.AreEqual(before, WindowShadow.LiveWindowCount, "nothing is left behind");
            }
            finally
            {
               if (!closed)
               {
                  WpfTestHost.CloseWindow(window);
               }
            }
         });
      }
      [TestMethod]
      public void LeavingCustomDestroysTheShadow()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            int before = WindowShadow.LiveWindowCount;
            UrbanWindow window = Create();
            try
            {
               Show(window, api);
               IntPtr[] first = window.CustomShadow.Handles;
               window.ShadowMode = WindowShadowMode.System;
               Assert.IsNull(window.CustomShadow);
               Assert.IsTrue(first.All(e => !IsWindow(e)), "System destroys the edges");
               Assert.AreEqual(0, PolicyCalls(api).Last(), "the Windows shadow is back");
               Assert.AreEqual(before, WindowShadow.LiveWindowCount);
               window.ShadowMode = WindowShadowMode.Custom;
               Assert.IsNotNull(window.CustomShadow);
               Assert.AreEqual(1, PolicyCalls(api).Last());
               IntPtr[] second = window.CustomShadow.Handles;
               window.ShadowMode = WindowShadowMode.None;
               Assert.IsNull(window.CustomShadow);
               Assert.IsTrue(second.All(e => !IsWindow(e)), "None destroys the edges");
               Assert.AreEqual(1, PolicyCalls(api).Last(), "the frame stays off for None");
               Assert.AreEqual(before, WindowShadow.LiveWindowCount);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void CustomShadowGivesWayToSystemMaterials()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            UrbanWindow window = Create();
            window.Backdrop = WindowBackdropType.Mica;
            using (var trace = new TraceCapture())
            {
               try
               {
                  Show(window, api);
                  Assert.IsNull(window.CustomShadow, "Mica keeps the Windows shadow");
                  Assert.AreEqual(0, PolicyCalls(api).Length);
                  Assert.IsTrue(trace.Events.Any(e => e.Type == TraceEventType.Warning && e.Message.Contains("ShadowMode Custom is ignored")));
                  window.Backdrop = WindowBackdropType.AcrylicBlur;
                  Assert.IsNotNull(window.CustomShadow, "an accent material lets the window draw its shadow");
                  Assert.AreEqual(1, PolicyCalls(api).Last());
                  window.Backdrop = WindowBackdropType.Tabbed;
                  Assert.IsNull(window.CustomShadow);
                  Assert.AreEqual(0, PolicyCalls(api).Last(), "Mica Alt turns the Windows frame back on");
               }
               finally
               {
                  WpfTestHost.CloseWindow(window);
               }
            }
         });
      }
      [DataTestMethod]
      [DataRow(WindowBackdropType.AcrylicBlur, Win11_22H2)]
      [DataRow(WindowBackdropType.Transparent, Win11_22H2)]
      [DataRow(WindowBackdropType.Blur, Win10_22H2)]
      public void CustomShadowKeepsTheGlassSeeThrough(WindowBackdropType backdrop, string os)
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            UrbanWindow window = Create();
            window.Backdrop = backdrop;
            try
            {
               Show(window, api, os);
               Assert.IsTrue(window.IsBackdropActive);
               Assert.IsNotNull(window.CustomShadow, "an accent material lets the window draw its shadow");
               Assert.AreEqual(1, PolicyCalls(api).Last(), "the Windows frame is off");
               Assert.AreEqual(WindowChromeHelper.AccentGlassFrame, System.Windows.Shell.WindowChrome.GetWindowChrome(window).GlassFrameThickness, "the frame stays out of the client area");
               CollectionAssert.AreEqual(new[] { true }, api.BlurBehindCalls, "the window's own alpha is used");
               window.Backdrop = WindowBackdropType.None;
               Assert.IsNotNull(window.CustomShadow, "a solid window keeps its custom shadow");
               Assert.AreEqual(WindowChromeHelper.SheetGlassFrame, System.Windows.Shell.WindowChrome.GetWindowChrome(window).GlassFrameThickness);
               CollectionAssert.AreEqual(new[] { true, false }, api.BlurBehindCalls);
               window.Backdrop = backdrop;
               Assert.IsNotNull(window.CustomShadow);
               Assert.AreEqual(1, PolicyCalls(api).Last());
               Assert.AreEqual(WindowChromeHelper.AccentGlassFrame, System.Windows.Shell.WindowChrome.GetWindowChrome(window).GlassFrameThickness);
               CollectionAssert.AreEqual(new[] { true, false, true }, api.BlurBehindCalls);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void HighContrastKeepsTheWindowsShadow()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            UrbanWindow window = Create();
            try
            {
               Show(window, api, Win11_22H2, highContrast: true);
               Assert.IsNull(window.CustomShadow);
               Assert.AreEqual(0, PolicyCalls(api).Length, "the Windows frame stays on");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void CustomShadowWorksOnWindows10()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            UrbanWindow window = Create();
            window.WindowBorderBrush = new SolidColorBrush(Color.FromRgb(0x12, 0x34, 0x56));
            try
            {
               Show(window, api, Win10_22H2);
               Assert.IsNotNull(window.CustomShadow);
               Assert.AreEqual(1, PolicyCalls(api).Last());
               Assert.IsTrue(window.DrawsWindowBorder, "with the Windows frame off the window draws the border");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void ShadowSettingsRedrawTheEdges()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            UrbanWindow window = Create();
            window.ShadowColor = Color.FromRgb(255, 0, 0);
            window.ShadowOpacity = 0.5;
            try
            {
               IntPtr hwnd = Show(window, new RecordingDwmApi());
               WindowShadow shadow = window.CustomShadow;
               int e = shadow.Extent;
               int middle = (int)shadow.EdgeSize(WindowShadowRenderer.Top).Width / 2;
               int edge = shadow.PixelAt(WindowShadowRenderer.Top, middle, e - 1);
               int a = Alpha(edge);
               Assert.IsTrue(a > 0.4 * 255 && a <= 0.5 * 255 + 1, "next to the window the alpha is about the opacity: " + a);
               Assert.AreEqual(a, (edge >> 16) & 0xFF, "premultiplied red");
               Assert.AreEqual(0, edge & 0xFFFF, "no green or blue");
               Assert.IsTrue(Alpha(shadow.PixelAt(WindowShadowRenderer.Top, middle, 0)) < a / 8, "the shadow fades out");
               Assert.IsTrue(Alpha(shadow.PixelAt(WindowShadowRenderer.Top, e - 1, e - 1)) < a, "the corner is lighter than the edge");
               window.ShadowColor = Colors.Blue;
               edge = shadow.PixelAt(WindowShadowRenderer.Top, middle, e - 1);
               Assert.AreEqual(Alpha(edge), edge & 0xFF, "premultiplied blue");
               Assert.AreEqual(0, (edge >> 16) & 0xFF, "no red");
               window.ShadowOpacity = 0.25;
               Assert.AreEqual(a / 2.0, Alpha(shadow.PixelAt(WindowShadowRenderer.Top, middle, e - 1)), 2, "half the opacity");
               window.ShadowOpacity = 7;
               Assert.AreEqual(1.0, window.ShadowOpacity, "the opacity is kept at 1 or below");
               window.ShadowBlurRadius = 32;
               Assert.AreEqual(WindowShadowRenderer.Extent(32, shadow.Scale), shadow.Extent);
               AssertSurrounds(shadow, hwnd, "wider blur");
               window.ShadowBlurRadius = 0;
               AssertAllVisible(shadow, false, "no blur, no shadow");
               window.ShadowBlurRadius = 8;
               AssertAllVisible(shadow, true, "blur again");
               AssertSurrounds(shadow, hwnd, "narrow blur");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void ShadowSettingsAreValidated()
      {
         WpfTestHost.Run(() =>
         {
            var window = new UrbanWindow();
            try
            {
               Assert.AreEqual(Colors.Black, window.ShadowColor);
               Assert.AreEqual(16.0, window.ShadowBlurRadius);
               Assert.AreEqual(0.3, window.ShadowOpacity);
               foreach (double bad in new[] { double.NaN, -1, 101, double.PositiveInfinity })
               {
                  Assert.ThrowsException<ArgumentException>(() => window.ShadowBlurRadius = bad, "blur " + bad);
               }
               Assert.ThrowsException<ArgumentException>(() => window.ShadowOpacity = double.NaN);
               Assert.ThrowsException<ArgumentException>(() => window.ShadowMode = (WindowShadowMode)7);
               window.ShadowOpacity = -2;
               Assert.AreEqual(0.0, window.ShadowOpacity);
               window.ShadowBlurRadius = 100;
               Assert.AreEqual(100.0, window.ShadowBlurRadius);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void CustomShadowFollowsTheDpi()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            UrbanWindow window = Create();
            try
            {
               IntPtr hwnd = Show(window, new RecordingDwmApi());
               WindowShadow shadow = window.CustomShadow;
               bool handled = false;
               // The message the window gets when it moves to a 150% monitor, given to the shadow's hook only, so WPF does not rescale the test window.
               shadow.OwnerHook(hwnd, WM_DPICHANGED, new IntPtr(0x00900090), IntPtr.Zero, ref handled);
               Assert.IsFalse(handled, "the window still handles the DPI change itself");
               Assert.AreEqual(1.5, shadow.Scale, 1e-9);
               Assert.AreEqual(24, shadow.Extent);
               AssertSurrounds(shadow, hwnd, "150%");
               shadow.OwnerHook(hwnd, WM_DPICHANGED, new IntPtr(0x00C000C0), IntPtr.Zero, ref handled);
               Assert.AreEqual(32, shadow.Extent, "200%");
               AssertSurrounds(shadow, hwnd, "200%");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void CreatingAndDisposingShadowsLeaksNothing()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            var window = new UrbanWindow { Width = 480, Height = 320, Content = new Grid() };
            try
            {
               IntPtr hwnd = Show(window, new RecordingDwmApi());
               IntPtr process = GetCurrentProcess();
               // One round first, so the window class and first-use allocations are not counted.
               WindowShadow.TryCreate(hwnd, Colors.Black, 16, 0.3, 1, window).Dispose();
               int live = WindowShadow.LiveWindowCount;
               uint gdi = GetGuiResources(process, GR_GDIOBJECTS);
               uint user = GetGuiResources(process, GR_USEROBJECTS);
               for (int i = 0; i < 20; i++)
               {
                  WindowShadow shadow = WindowShadow.TryCreate(hwnd, Colors.Black, 16 + i, 0.3, 1, window);
                  Assert.IsTrue(shadow.IsShown, "round " + i + " is drawn and shown");
                  Assert.IsTrue(shadow.RedrawCount >= 4);
                  shadow.Dispose();
               }
               uint gdiAfter = GetGuiResources(process, GR_GDIOBJECTS);
               uint userAfter = GetGuiResources(process, GR_USEROBJECTS);
               TestContext.WriteLine("GDI objects " + gdi + " -> " + gdiAfter + ", USER objects " + user + " -> " + userAfter);
               Assert.AreEqual(live, WindowShadow.LiveWindowCount);
               Assert.IsTrue(gdiAfter < gdi + 8, "20 shadows would leak 160 GDI objects; " + gdi + " -> " + gdiAfter);
               // The USER count moves by a few on its own (20 rounds and 80 rounds both end within 4 of the start), so a small margin
               // is allowed. One leaked window per round would add 20.
               Assert.IsTrue(userAfter < user + 10, "20 shadows would leak 80 windows; " + user + " -> " + userAfter);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void CustomShadowTurnsTheFrameOffOnThisMachine()
      {
         RequireShownWindow();
         if (!OSVersionHelper.IsWindows11_OrGreater)
            Assert.Inconclusive("The rendering policy check needs Windows 11.");
         WpfTestHost.Run(() =>
         {
            var api = new ForwardingDwmApi();
            UrbanWindow window = Create();
            try
            {
               IntPtr hwnd = Show(window, api, OSVersionHelper.OSVersion.ToString());
               CollectionAssert.Contains(api.Calls, "attribute 2=1 -> 0x00000000");
               Assert.AreEqual(0, DwmGetWindowAttribute(hwnd, 1, out int enabled, 4));
               Assert.AreEqual(0, enabled, "Windows draws no frame or shadow of its own");
               Assert.IsTrue(window.CustomShadow.IsShown);
               window.ShadowMode = WindowShadowMode.System;
               CollectionAssert.Contains(api.Calls, "attribute 2=0 -> 0x00000000");
               Assert.IsNull(window.CustomShadow);
               foreach (string line in api.Calls)
               {
                  TestContext.WriteLine(line);
               }
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void CustomShadowAndGlassApplyTogetherOnThisMachine()
      {
         RequireShownWindow();
         if (OSVersionHelper.OSVersion < OSVersionHelper.Win10_1803)
            Assert.Inconclusive("Acrylic blur needs Windows 10 1803 or later.");
         if (!PersonalizationSettings.TransparencyEnabled || SystemParameters.HighContrast)
            Assert.Inconclusive("Transparency effects are off or high contrast is on.");
         WpfTestHost.Run(() =>
         {
            var api = new ForwardingDwmApi();
            UrbanWindow window = Create();
            window.Backdrop = WindowBackdropType.AcrylicBlur;
            try
            {
               Show(window, api, OSVersionHelper.OSVersion.ToString());
               foreach (string line in api.Calls)
               {
                  TestContext.WriteLine(line);
               }
               Assert.AreEqual(WindowBackdropType.AcrylicBlur, window.ActualBackdrop);
               Assert.IsTrue(api.Calls.Any(call => call.StartsWith("accent 4 ", StringComparison.Ordinal) && call.EndsWith("-> True", StringComparison.Ordinal)), "the acrylic accent call succeeds");
               CollectionAssert.Contains(api.Calls, "blurbehind True -> 0x00000000", "the client area opts in to per-pixel alpha");
               CollectionAssert.Contains(api.Calls, "attribute 2=1 -> 0x00000000", "the Windows frame is off");
               Assert.AreEqual(WindowChromeHelper.AccentGlassFrame, System.Windows.Shell.WindowChrome.GetWindowChrome(window).GlassFrameThickness);
               Assert.IsTrue(window.CustomShadow.IsShown, "the window draws its own shadow around the glass");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
   }
}
