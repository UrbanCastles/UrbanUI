namespace UrbanUI.WPF.Win32.Interop.Values
{

   internal static class InteropValues
   {
      internal static class ExternDll
      {
         public const string
             User32 = "user32.dll",
             Kernel32 = "kernel32.dll",
             Shell32 = "shell32.dll",
             NTdll = "ntdll.dll",
             Dwmapi = "dwmapi.dll",
             Gdi32 = "gdi32.dll";
      }

      #region HT Buttons
      internal const int HTMAXBUTTON = 9;
      internal const int HTMINBUTTON = 8;
      internal const int HTCLOSE = 20;
      internal const int HTCLIENT = 1;
      internal const int HTCAPTION = 2;
      #endregion HT Buttons

      #region Window Menus
      internal const int WM_NCHITTEST = 0x0084;
      internal const int WM_NCLBUTTONDOWN = 0x00A1;
      internal const int WM_NCLBUTTONUP = 0x00A2;
      internal const int WM_NCRBUTTONUP = 0x00A5;

      internal const int SC_RESTORE = 0xF120;
      internal const int SC_MOVE = 0xF010;
      internal const int SC_SIZE = 0xF000;
      internal const int SC_MINIMIZE = 0xF020;
      internal const int SC_MAXIMIZE = 0xF030;
      internal const int SC_CLOSE = 0xF060;
      #endregion Window Menus

      #region Window Size Procs
      internal const int MONITOR_DEFAULTTONULL = 0x00000000;
      internal const int MONITOR_DEFAULTTOPRIMARY = 0x00000001;
      internal const int MONITOR_DEFAULTTONEAREST = 0x00000002;
      internal const int WM_GETMINMAXINFO = 0x0024;

      internal const int WM_EXITSIZEMOVE = 0x0232;
      internal const int WM_ENTERSIZEMOVE = 0x0231;
      internal const int WM_SIZE = 0x0005;
      internal const int WM_NCCALCSIZE = 0x0083;
      internal const int WM_WINDOWPOSCHANGED = 0x0047;

      internal const int SIZE_MAXHIDE = 4;
      internal const int SIZE_MAXIMIZED = 2;
      internal const int SIZE_MAXSHOW = 3;
      internal const int SIZE_MINIMIZED = 1;
      internal const int SIZE_RESTORED = 0;
      #endregion Window Size Procs

      #region Window UI
      internal const int WM_ERASEBKGND = 0x0014;
      internal const int WM_NCPAINT = 0x0085;

      internal const int RDW_INVALIDATE = 0x0001;
      internal const int RDW_INTERNALPAINT = 0x0002;
      internal const int RDW_ERASE = 0x0004;

      internal const int RDW_VALIDATE = 0x0008;
      internal const int RDW_NOINTERNALPAINT = 0x0010;
      internal const int RDW_NOERASE = 0x0020;

      internal const int RDW_NOCHILDREN = 0x0040;
      internal const int RDW_ALLCHILDREN = 0x0080;

      internal const int RDW_UPDATENOW = 0x0100;
      internal const int RDW_ERASENOW = 0x0200;

      internal const int RDW_FRAME = 0x0400;
      internal const int RDW_NOFRAME = 0x0800;


      internal const int GWL_STYLE = -16;
      internal const int GWL_EXSTYLE = -20;

      internal const int WS_CAPTION = 0x00C00000;
      internal const int WS_THICKFRAME = 0x00040000;
      internal const int WS_MINIMIZEBOX = 0x00020000;
      internal const int WS_MAXIMIZEBOX = 0x00010000;
      internal const int WS_SYSMENU = 0x00080000;
      internal const int WS_POPUP = unchecked((int)0x80000000);
      internal const int WS_DISABLED = 0x08000000;
      internal const int WS_EX_TRANSPARENT = 0x00000020;
      internal const int WS_EX_TOOLWINDOW = 0x00000080;
      internal const int WS_EX_LAYERED = 0x00080000;
      internal const int WS_EX_NOACTIVATE = 0x08000000;
      internal const int WM_PAINT = 0x000F;

      internal const uint SWP_NOSIZE = 0x0001;
      internal const uint SWP_NOMOVE = 0x0002;
      internal const uint SWP_NOZORDER = 0x0004;
      internal const uint SWP_NOREDRAW = 0x0008;
      internal const uint SWP_NOACTIVATE = 0x0010;
      internal const uint SWP_FRAMECHANGED = 0x0020;
      internal const uint SWP_SHOWWINDOW = 0x0040;
      internal const uint SWP_HIDEWINDOW = 0x0080;
      internal const uint SWP_NOCOPYBITS = 0x0100;
      internal const uint SWP_NOOWNERZORDER = 0x0200;
      internal const uint SWP_NOSENDCHANGING = 0x0400;
      internal const uint SWP_DRAWFRAME = SWP_FRAMECHANGED;
      internal const uint SWP_DEFERERASE = 0x2000;
      internal const uint SWP_ASYNCWINDOWPOS = 0x4000;

      internal const int GCLP_HBRBACKGROUND = -10;
      internal const int PS_SOLID = 0;

      internal const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;   // Windows 10 1809+
      internal const int DWMWA_MICA_EFFECT = 1029;             // Windows 11
      internal const int DWMWA_SYSTEMBACKDROP_TYPE = 38;       // Windows 11 22H2+
      internal const int DWMWA_CAPTION_COLOR = 35;             // Windows 11
      internal const int DWMWA_TEXT_COLOR = 36;                // Windows 11
      internal const int DWMWA_VISIBLE_FRAME_BORDER_THICKNESS = 37;
      internal const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
      internal const int DWMWA_BORDER_COLOR = 34;
      internal const int DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1 = 19;
      internal const int DWMWA_COLOR_DEFAULT = unchecked((int)0xFFFFFFFF);
      internal const int DWMWA_COLOR_NONE = unchecked((int)0xFFFFFFFE);
      internal const int DWMWA_NCRENDERING_POLICY = 2;
      internal const int DWMNCRP_USEWINDOWSTYLE = 0;
      internal const int DWMNCRP_DISABLED = 1;
      internal const int DWMSBT_NONE = 1;
      internal const int DWMSBT_MAINWINDOW = 2;
      internal const int DWMSBT_TRANSIENTWINDOW = 3;
      internal const int DWMSBT_TABBEDWINDOW = 4;
      internal const int DWM_BB_ENABLE = 0x00000001;
      internal const int DWM_BB_BLURREGION = 0x00000002;
      internal const int WCA_ACCENT_POLICY = 19;
      internal const int ACCENT_DISABLED = 0;
      internal const int ACCENT_ENABLE_BLURBEHIND = 3;
      internal const int ACCENT_ENABLE_TRANSPARENTGRADIENT = 2;
      internal const int ACCENT_ENABLE_ACRYLICBLURBEHIND = 4;
      internal const int ACCENT_FLAG_USE_GRADIENT_COLOR = 2;
      internal const int WM_SETTINGCHANGE = 0x001A;
      internal const int WM_THEMECHANGED = 0x031A;
      internal const int WM_DWMCOMPOSITIONCHANGED = 0x031E;
      internal const int WM_SYSCOMMAND = 0x0112;
      internal const int WM_SYSCHAR = 0x0106;
      internal const int WM_STYLECHANGING = 0x007C;
      internal const uint TPM_LEFTBUTTON = 0x0000;
      internal const uint TPM_RETURNCMD = 0x0100;
      #endregion Window UI

      #region Shadow Windows
      internal const int WM_DESTROY = 0x0002;
      internal const int WM_SHOWWINDOW = 0x0018;
      internal const int WM_MOUSEACTIVATE = 0x0021;
      internal const int WM_NCDESTROY = 0x0082;
      internal const int WM_DPICHANGED = 0x02E0;
      internal const int MA_NOACTIVATE = 3;
      internal const int HTTRANSPARENT = -1;
      internal const int SW_HIDE = 0;
      internal const int SW_SHOWNOACTIVATE = 4;
      internal const int ULW_ALPHA = 0x00000002;
      internal const byte AC_SRC_OVER = 0x00;
      internal const byte AC_SRC_ALPHA = 0x01;
      internal const int BI_RGB = 0;
      internal const uint DIB_RGB_COLORS = 0;
      #endregion Shadow Windows
   }
}
