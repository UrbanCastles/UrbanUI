using System;
using System.Runtime.InteropServices;
using UrbanUI.WPF.Win32.Interop.Values;
using static UrbanUI.WPF.Win32.Interop.Structs.InteropStructs;

namespace UrbanUI.WPF.Win32.Interop.Methods
{
   internal static class InteropMethods
   {
      #region User32 APIs

      [DllImport(InteropValues.ExternDll.User32)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool GetCursorPos(out POINT lpPoint);

      [DllImport(InteropValues.ExternDll.User32, SetLastError = true)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

      [DllImport(InteropValues.ExternDll.User32, CharSet = CharSet.Auto)]
      internal static extern IntPtr DefWindowProc(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam);

      [DllImport(InteropValues.ExternDll.User32)]
      internal static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

      [DllImport(InteropValues.ExternDll.User32, SetLastError = true)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

      [DllImport(InteropValues.ExternDll.User32, SetLastError = true)]
      internal static extern IntPtr GetDC(IntPtr hWnd);

      [DllImport(InteropValues.ExternDll.User32, SetLastError = true)]
      internal static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

      [DllImport(InteropValues.ExternDll.User32, SetLastError = true)]
      public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

      [DllImport(InteropValues.ExternDll.User32, SetLastError = true)]
      internal static extern int FillRect(IntPtr hDC, [In] ref RECT lprc, IntPtr hbr);

      [DllImport(InteropValues.ExternDll.User32, SetLastError = true)]
      internal static extern bool GetWindowPlacement(IntPtr hWnd, ref WINDOWPLACEMENT lpwndpl);

      [DllImport(InteropValues.ExternDll.User32, EntryPoint = "SetClassLongPtr", SetLastError = true)]
      internal static extern IntPtr SetClassLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

      [DllImport(InteropValues.ExternDll.User32, SetLastError = true)]
      internal static extern IntPtr GetWindowDC(IntPtr hWnd);

      [DllImport(InteropValues.ExternDll.User32, SetLastError = true)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);

      [DllImport(InteropValues.ExternDll.User32, SetLastError = true)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool SetWindowPos(
          IntPtr hWnd,
          IntPtr hWndInsertAfter,
          int X,
          int Y,
          int cx,
          int cy,
          uint uFlags);

      [DllImport(InteropValues.ExternDll.User32)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool SetWindowCompositionAttribute(IntPtr hwnd, ref WINDOWCOMPOSITIONATTRIBDATA data);
      [DllImport(InteropValues.ExternDll.User32, EntryPoint = "GetWindowLong")]
      internal static extern int GetWindowLong(IntPtr hWnd, int nIndex);
      [DllImport(InteropValues.ExternDll.User32, EntryPoint = "SetWindowLong")]
      internal static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
      [DllImport(InteropValues.ExternDll.User32)]
      internal static extern IntPtr GetSystemMenu(IntPtr hWnd, [MarshalAs(UnmanagedType.Bool)] bool bRevert);
      [DllImport(InteropValues.ExternDll.User32)]
      internal static extern int TrackPopupMenuEx(IntPtr hMenu, uint uFlags, int x, int y, IntPtr hwnd, IntPtr lptpm);
      [DllImport(InteropValues.ExternDll.User32, SetLastError = true)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
      [DllImport(InteropValues.ExternDll.User32)]
      internal static extern IntPtr BeginPaint(IntPtr hWnd, out PAINTSTRUCT lpPaint);

      [DllImport(InteropValues.ExternDll.User32)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool EndPaint(IntPtr hWnd, [In] ref PAINTSTRUCT lpPaint);

      [DllImport(InteropValues.ExternDll.User32, CharSet = CharSet.Unicode, SetLastError = true)]
      internal static extern ushort RegisterClassEx([In] ref WNDCLASSEX lpwcx);

      [DllImport(InteropValues.ExternDll.User32, CharSet = CharSet.Unicode, SetLastError = true)]
      internal static extern IntPtr CreateWindowEx(int dwExStyle, string lpClassName, string lpWindowName, int dwStyle, int x, int y, int nWidth, int nHeight, IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);

      [DllImport(InteropValues.ExternDll.User32, SetLastError = true)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool DestroyWindow(IntPtr hWnd);

      [DllImport(InteropValues.ExternDll.User32, SetLastError = true)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, [In] ref POINT pptDst, [In] ref SIZE psize, IntPtr hdcSrc, [In] ref POINT pptSrc, int crKey, [In] ref BLENDFUNCTION pblend, int dwFlags);

      [DllImport(InteropValues.ExternDll.User32, SetLastError = true)]
      internal static extern IntPtr BeginDeferWindowPos(int nNumWindows);

      [DllImport(InteropValues.ExternDll.User32, SetLastError = true)]
      internal static extern IntPtr DeferWindowPos(IntPtr hWinPosInfo, IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

      [DllImport(InteropValues.ExternDll.User32, SetLastError = true)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool EndDeferWindowPos(IntPtr hWinPosInfo);

      [DllImport(InteropValues.ExternDll.User32)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

      [DllImport(InteropValues.ExternDll.User32)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool IsWindow(IntPtr hWnd);

      [DllImport(InteropValues.ExternDll.User32)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool IsWindowVisible(IntPtr hWnd);

      [DllImport(InteropValues.ExternDll.User32)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool IsIconic(IntPtr hWnd);

      [DllImport(InteropValues.ExternDll.User32)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool IsZoomed(IntPtr hWnd);

      /// <summary>Windows 10 1607 and later; older systems throw <see cref="EntryPointNotFoundException"/>.</summary>
      [DllImport(InteropValues.ExternDll.User32)]
      internal static extern uint GetDpiForWindow(IntPtr hwnd);

      #endregion

      #region Kernel32 APIs

      [DllImport(InteropValues.ExternDll.Kernel32, CharSet = CharSet.Unicode)]
      internal static extern IntPtr GetModuleHandle(string lpModuleName);

      #endregion

      #region Ntdll APIs

      [DllImport(InteropValues.ExternDll.NTdll)]
      internal static extern int RtlGetVersion(out RTL_OSVERSIONINFOEX lpVersionInformation);

      #endregion

      #region Dwmapi APIs

      [DllImport(InteropValues.ExternDll.Dwmapi, PreserveSig = true)]
      internal static extern int DwmExtendFrameIntoClientArea(IntPtr hwnd, ref MARGINS margins);

      [DllImport(InteropValues.ExternDll.Dwmapi, PreserveSig = true)]
      internal static extern int DwmIsCompositionEnabled([MarshalAs(UnmanagedType.Bool)] out bool pfEnabled);

      [DllImport(InteropValues.ExternDll.Dwmapi, PreserveSig = true)]
      internal static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref uint attrValue, int attrSize);

      [DllImport(InteropValues.ExternDll.Dwmapi, PreserveSig = true)]
      internal static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
      [DllImport(InteropValues.ExternDll.Dwmapi, PreserveSig = true)]
      internal static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out DwmWindowCornerPreference pvAttribute, int cbAttribute);

      [DllImport(InteropValues.ExternDll.Dwmapi, PreserveSig = true)]
      internal static extern int DwmEnableBlurBehindWindow(IntPtr hwnd, ref DWM_BLURBEHIND blurBehind);


      #endregion

      #region Gdi32 APIs

      [DllImport(InteropValues.ExternDll.Gdi32, SetLastError = true)]
      internal static extern IntPtr CreateSolidBrush(uint crColor);

      [DllImport(InteropValues.ExternDll.Gdi32, SetLastError = true)]
      internal static extern IntPtr CreateRectRgn(int left, int top, int right, int bottom);

      [DllImport(InteropValues.ExternDll.Gdi32, SetLastError = true)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool DeleteObject(IntPtr hObject);

      [DllImport(InteropValues.ExternDll.Gdi32, SetLastError = true)]
      internal static extern IntPtr CreateCompatibleDC(IntPtr hdc);

      [DllImport(InteropValues.ExternDll.Gdi32, SetLastError = true)]
      [return: MarshalAs(UnmanagedType.Bool)]
      internal static extern bool DeleteDC(IntPtr hdc);

      [DllImport(InteropValues.ExternDll.Gdi32, SetLastError = true)]
      internal static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);

      [DllImport(InteropValues.ExternDll.Gdi32, SetLastError = true)]
      internal static extern IntPtr CreateDIBSection(IntPtr hdc, [In] ref BITMAPINFOHEADER pbmi, uint usage, out IntPtr ppvBits, IntPtr hSection, uint offset);

      #endregion

      #region Shell32 APIs

      [DllImport(InteropValues.ExternDll.Shell32, SetLastError = true)]
      public static extern uint SHAppBarMessage(uint dwMessage, ref APPBARDATA pData);

      #endregion
   }
}
