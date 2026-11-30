using System;
using System.Windows.Media;
using System.Windows.Shell;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Win32.Helper;
using UrbanUI.WPF.Win32.Interop.Values;
namespace UrbanUI.WPF.Controls.Window
{
   /// <summary>
   /// Applies native frame attributes to one window handle.
   /// </summary>
   internal sealed class WindowChromeHelper
   {
      private readonly IDwmApi _dwm;

      internal WindowChromeHelper(IntPtr hwnd, IDwmApi dwm)
      {
         Hwnd = hwnd;
         _dwm = dwm ?? throw new ArgumentNullException(nameof(dwm));
      }

      internal IntPtr Hwnd { get; }

      /// <summary>Sets the corner preference. Windows 11 only; returns false elsewhere.</summary>
      internal bool SetCornerPreference(WindowCornerPreference preference)
      {
         if (Hwnd == IntPtr.Zero || !OSVersionHelper.IsWindows11_OrGreater)
         {
            return false;
         }
         return SetAttribute(InteropValues.DWMWA_WINDOW_CORNER_PREFERENCE, (int)preference);
      }

      /// <summary>Sets the caption color, or restores the system default when <paramref name="color"/> is null. Windows 11 only.</summary>
      internal bool SetCaptionColor(Color? color)
      {
         if (Hwnd == IntPtr.Zero || !OSVersionHelper.IsWindows11_OrGreater)
         {
            return false;
         }
         int value = color.HasValue
            ? color.Value.R | (color.Value.G << 8) | (color.Value.B << 16)
            : InteropValues.DWMWA_COLOR_DEFAULT;
         return SetAttribute(InteropValues.DWMWA_CAPTION_COLOR, value);
      }

      /// <summary>
      /// Sets the window border color (a COLORREF, <c>DWMWA_COLOR_NONE</c> or <c>DWMWA_COLOR_DEFAULT</c>). The caller decides
      /// from its environment whether Windows supports it. Returns false when the call fails.
      /// </summary>
      internal bool SetBorderColor(int value)
      {
         return Hwnd != IntPtr.Zero && SetAttribute(InteropValues.DWMWA_BORDER_COLOR, value);
      }

      /// <summary>Sets the native caption text color (a COLORREF or <c>DWMWA_COLOR_DEFAULT</c>). Returns false when the call fails.</summary>
      internal bool SetTextColor(int value)
      {
         return Hwnd != IntPtr.Zero && SetAttribute(InteropValues.DWMWA_TEXT_COLOR, value);
      }

      /// <summary>
      /// Sets the non-client rendering policy. <c>DWMNCRP_DISABLED</c> removes the frame Windows draws around the window,
      /// shadow included, and <c>DWMNCRP_USEWINDOWSTYLE</c> restores it. Returns false when the call fails.
      /// </summary>
      internal bool SetNcRenderingPolicy(int policy)
      {
         return Hwnd != IntPtr.Zero && SetAttribute(InteropValues.DWMWA_NCRENDERING_POLICY, policy);
      }

      /// <summary>Switches the frame between light and dark rendering where the system supports it.</summary>
      internal bool SetDarkMode(bool isDark)
      {
         if (Hwnd == IntPtr.Zero)
         {
            return false;
         }
         Version os = OSVersionHelper.OSVersion;
         int attribute;
         if (OSVersionHelper.IsWin10_20H1OrGreater(os))
         {
            attribute = InteropValues.DWMWA_USE_IMMERSIVE_DARK_MODE;
         }
         else if (OSVersionHelper.IsWin10_1809OrGreater(os))
         {
            attribute = InteropValues.DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1;
         }
         else
         {
            return false;
         }
         return SetAttribute(attribute, isDark ? 1 : 0);
      }

      private bool SetAttribute(int attribute, int value)
      {
         int hr = _dwm.SetWindowAttribute(Hwnd, attribute, value);
         if (hr != 0)
         {
            UrbanTrace.WarnOnce(this, "Chrome." + attribute, "DwmSetWindowAttribute(" + attribute + ") failed with HRESULT 0x" + hr.ToString("X8") + ".");
            return false;
         }
         return true;
      }

      /// <summary>
      /// The glass frame over the whole window. Used by the system materials, which Windows draws as the frame, and by solid windows.
      /// </summary>
      internal static readonly System.Windows.Thickness SheetGlassFrame = new System.Windows.Thickness(-1);

      /// <summary>
      /// The glass frame for the accent materials. The opaque frame stays out of the client area, and the 1 px strip at the
      /// bottom edge keeps WPF's glass frame handling on, so WPF sets no window region.
      /// </summary>
      internal static readonly System.Windows.Thickness AccentGlassFrame = new System.Windows.Thickness(0, 0, 0, 1);

      /// <summary>
      /// Sets the glass frame thickness of the window's chrome when the chrome exists and the value differs.
      /// WPF then extends the frame into the client area itself.
      /// </summary>
      internal static void SetGlassFrameThickness(System.Windows.Window window, System.Windows.Thickness thickness)
      {
         var windowChrome = window == null ? null : WindowChrome.GetWindowChrome(window);
         if (windowChrome == null || windowChrome.GlassFrameThickness == thickness)
            return;
         windowChrome.GlassFrameThickness = thickness;
      }

      internal static void InitializeWindowChrome(System.Windows.Window window)
      {
         if (window == null)
            return;
         var windowChrome = WindowChrome.GetWindowChrome(window);
         if (windowChrome != null)
         {
            windowChrome.GlassFrameThickness = SheetGlassFrame;
            windowChrome.ResizeBorderThickness = window.ResizeMode == System.Windows.ResizeMode.NoResize ? default : new System.Windows.Thickness(8);
            windowChrome.CaptionHeight = 0;
            windowChrome.UseAeroCaptionButtons = false;
            windowChrome.NonClientFrameEdges = NonClientFrameEdges.None;
         }
         else
         {
            windowChrome = new WindowChrome()
            {
               GlassFrameThickness = SheetGlassFrame,
               ResizeBorderThickness = window.ResizeMode == System.Windows.ResizeMode.NoResize ? default : new System.Windows.Thickness(8),
               CaptionHeight = 0,
               UseAeroCaptionButtons = false,
               NonClientFrameEdges = NonClientFrameEdges.None,
            };
            WindowChrome.SetWindowChrome(window, windowChrome);
         }
      }
   }

   /// <summary>
   /// Controls how the corners of an <see cref="UrbanUI.WPF.Controls.UrbanWindow"/> are drawn. Honored on Windows 11 only.
   /// </summary>
   public enum WindowCornerPreference
   {
      /// <summary>Let the system decide.</summary>
      Default = 0,
      /// <summary>Square corners.</summary>
      DoNotRound = 1,
      /// <summary>Fully rounded corners.</summary>
      Round = 2,
      /// <summary>Slightly rounded corners.</summary>
      RoundSmall = 3
   }

   /// <summary>
   /// The material drawn behind an <see cref="UrbanUI.WPF.Controls.UrbanWindow"/>. When the system cannot provide the
   /// requested material the window falls back to a solid background.
   /// <see cref="Acrylic"/> uses the system material on Windows 11 22H2 and later; <see cref="AcrylicBlur"/> is drawn by the window itself.
   /// </summary>
   public enum WindowBackdropType
   {
      /// <summary>The platform-recommended material: Mica on Windows 11, none elsewhere.</summary>
      Auto = 0,
      /// <summary>A solid background. This is the default.</summary>
      None = 1,
      /// <summary>Mica, a wallpaper-tinted material that looks opaque.</summary>
      Mica = 2,
      /// <summary>A see-through blurred glass material.</summary>
      Acrylic = 3,
      /// <summary>Mica Alt, for tabbed or title-bar-heavy layouts.</summary>
      Tabbed = 4,
      /// <summary>
      /// See-through acrylic blur with the tint set by the app. It stays on when the window is inactive.
      /// While the window is moved or resized, a lighter blur is shown.
      /// </summary>
      AcrylicBlur = 5,
      /// <summary>A plain blur of what is behind the window, tinted by the app.</summary>
      Blur = 6,
      /// <summary>A clear see-through background with no blur, tinted by the app. The window still receives clicks everywhere.</summary>
      Transparent = 7
   }

   /// <summary>
   /// The layout and input model of the title bar of an <see cref="UrbanUI.WPF.Controls.UrbanWindow"/>.
   /// </summary>
   public enum WindowTitleBarStyle
   {
      /// <summary>The title bar is a row of its own above the content. This is the default.</summary>
      Standard = 0,
      /// <summary>
      /// The content and the background start at the top edge, under a transparent title row. Only the icon, the title,
      /// the title bar content and the caption buttons are drawn over it, and empty title bar space moves the window.
      /// </summary>
      Immersive = 1,
      /// <summary>
      /// Like <see cref="Immersive"/> with the icon, title and title bar content hidden, so a tab strip can sit next to the caption buttons.
      /// </summary>
      Tabs = 2
   }

   /// <summary>
   /// Whether Windows draws its shadow around an <see cref="UrbanUI.WPF.Controls.UrbanWindow"/>.
   /// </summary>
   public enum WindowShadowMode
   {
      /// <summary>The native shadow, drawn by Windows. This is the default.</summary>
      System = 0,
      /// <summary>
      /// No shadow. Windows also stops drawing its border and, on Windows 11, its rounded corners. Ignored while Mica,
      /// Mica Alt or the system Acrylic shows, because Windows draws those materials and the shadow as one frame.
      /// </summary>
      None = 1,
      /// <summary>
      /// A shadow drawn by the window in <c>ShadowColor</c>, <c>ShadowBlurRadius</c> and <c>ShadowOpacity</c>, in place of the one
      /// Windows draws. Like <see cref="None"/> it turns the Windows frame off, so the corners are square and the border is drawn by
      /// the window, and it is ignored while a system material shows. In high contrast the Windows shadow stays.
      /// </summary>
      Custom = 2
   }
}
