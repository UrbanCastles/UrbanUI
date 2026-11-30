using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Themes;
using UrbanUI.WPF.Win32.Helper;
using UrbanUI.WPF.Win32.Interop.Values;

namespace UrbanUI.WPF.Controls
{
   public partial class UrbanWindow
   {
      #region DP: WindowBorderBrush
      /// <summary>Identifies the <see cref="WindowBorderBrush"/> dependency property.</summary>
      public static readonly DependencyProperty WindowBorderBrushProperty = DependencyProperty.Register(
                                                                                                    nameof(WindowBorderBrush),
                                                                                                    typeof(Brush),
                                                                                                    typeof(UrbanWindow),
                                                                                                    new PropertyMetadata(null, OnWindowFrameChanged));

      /// <summary>
      /// Gets or sets the color of the window border. On Windows 11 Windows draws it in the brush's color (a transparent brush hides
      /// it); on Windows 10, with the shadow off, or for a brush without a single color, the window draws a 1 px border itself.
      /// Null keeps the border Windows draws.
      /// </summary>
      public Brush WindowBorderBrush
      {
         get => (Brush)GetValue(WindowBorderBrushProperty);
         set => SetValue(WindowBorderBrushProperty, value);
      }
      #endregion DP: WindowBorderBrush

      #region DP: ShadowMode
      /// <summary>Identifies the <see cref="ShadowMode"/> dependency property.</summary>
      public static readonly DependencyProperty ShadowModeProperty = DependencyProperty.Register(
                                                                                             nameof(ShadowMode),
                                                                                             typeof(WindowShadowMode),
                                                                                             typeof(UrbanWindow),
                                                                                             new PropertyMetadata(WindowShadowMode.System, OnWindowFrameChanged),
                                                                                             IsValidShadowMode);

      /// <summary>
      /// Gets or sets which shadow the window gets: the one Windows draws, none, or one the window draws itself in
      /// <see cref="ShadowColor"/>, <see cref="ShadowBlurRadius"/> and <see cref="ShadowOpacity"/>. <see cref="WindowShadowMode.None"/>
      /// and <see cref="WindowShadowMode.Custom"/> also remove the border and the rounded corners Windows draws, and are ignored while
      /// a system material (Mica, Mica Alt, Acrylic) shows.
      /// </summary>
      public WindowShadowMode ShadowMode
      {
         get => (WindowShadowMode)GetValue(ShadowModeProperty);
         set => SetValue(ShadowModeProperty, value);
      }
      #endregion DP: ShadowMode

      #region DP: ShadowColor
      /// <summary>Identifies the <see cref="ShadowColor"/> dependency property.</summary>
      public static readonly DependencyProperty ShadowColorProperty = DependencyProperty.Register(
                                                                                              nameof(ShadowColor),
                                                                                              typeof(Color),
                                                                                              typeof(UrbanWindow),
                                                                                              new PropertyMetadata(Colors.Black, OnShadowAppearanceChanged));

      /// <summary>
      /// Gets or sets the color of the shadow the window draws when <see cref="ShadowMode"/> is <see cref="WindowShadowMode.Custom"/>.
      /// Its alpha scales <see cref="ShadowOpacity"/>. The default is black.
      /// </summary>
      public Color ShadowColor
      {
         get => (Color)GetValue(ShadowColorProperty);
         set => SetValue(ShadowColorProperty, value);
      }
      #endregion DP: ShadowColor

      #region DP: ShadowBlurRadius
      /// <summary>Identifies the <see cref="ShadowBlurRadius"/> dependency property.</summary>
      public static readonly DependencyProperty ShadowBlurRadiusProperty = DependencyProperty.Register(
                                                                                                   nameof(ShadowBlurRadius),
                                                                                                   typeof(double),
                                                                                                   typeof(UrbanWindow),
                                                                                                   new PropertyMetadata(16.0, OnShadowAppearanceChanged),
                                                                                                   IsValidShadowBlurRadius);

      /// <summary>
      /// Gets or sets how far, in DIPs, the shadow the window draws fades out past its edges when <see cref="ShadowMode"/> is
      /// <see cref="WindowShadowMode.Custom"/>. From 0 (no shadow) to 100; the default is 16.
      /// </summary>
      public double ShadowBlurRadius
      {
         get => (double)GetValue(ShadowBlurRadiusProperty);
         set => SetValue(ShadowBlurRadiusProperty, value);
      }
      #endregion DP: ShadowBlurRadius

      #region DP: ShadowOpacity
      /// <summary>Identifies the <see cref="ShadowOpacity"/> dependency property.</summary>
      public static readonly DependencyProperty ShadowOpacityProperty = DependencyProperty.Register(
                                                                                                nameof(ShadowOpacity),
                                                                                                typeof(double),
                                                                                                typeof(UrbanWindow),
                                                                                                new PropertyMetadata(0.3, OnShadowAppearanceChanged, CoerceShadowOpacity),
                                                                                                IsValidShadowOpacity);

      /// <summary>
      /// Gets or sets the opacity of the shadow the window draws, right at the window edge, when <see cref="ShadowMode"/> is
      /// <see cref="WindowShadowMode.Custom"/>. Values are kept between 0 and 1; the default is 0.3.
      /// </summary>
      public double ShadowOpacity
      {
         get => (double)GetValue(ShadowOpacityProperty);
         set => SetValue(ShadowOpacityProperty, value);
      }
      #endregion DP: ShadowOpacity

      #region Frame
      private Border _windowBorder;
      private bool _shadowDisabled;
      private int? _sentBorderColor;
      private bool _drawsWindowBorder;
      private BackdropEnvironment? _frameEnvironment;
      private WindowShadow _customShadow;

      /// <summary>Whether the template border (<c>PART_WindowBorder</c>) draws <see cref="WindowBorderBrush"/>.</summary>
      internal bool DrawsWindowBorder => _drawsWindowBorder;

      /// <summary>Gets the shadow the window draws itself, or null when <see cref="ShadowMode"/> is not in effect as Custom.</summary>
      internal WindowShadow CustomShadow => _customShadow;

      private static bool IsValidShadowMode(object value)
      {
         return value is WindowShadowMode mode && Enum.IsDefined(typeof(WindowShadowMode), mode);
      }

      private static bool IsValidShadowBlurRadius(object value)
      {
         return value is double radius && !double.IsNaN(radius) && radius >= 0 && radius <= 100;
      }

      private static bool IsValidShadowOpacity(object value)
      {
         return value is double opacity && !double.IsNaN(opacity) && !double.IsInfinity(opacity);
      }

      private static object CoerceShadowOpacity(DependencyObject d, object baseValue)
      {
         return Math.Min(1.0, Math.Max(0.0, (double)baseValue));
      }

      private static void OnShadowAppearanceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is UrbanWindow window)
         {
            window._customShadow?.SetAppearance(window.ShadowColor, window.ShadowBlurRadius, window.ShadowOpacity);
         }
      }

      private static void OnWindowFrameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is UrbanWindow window && window._chrome != null)
         {
            window.ApplyWindowFrame(false);
         }
      }

      private void ResetWindowFrame()
      {
         DisposeCustomShadow();
         _shadowDisabled = false;
         _sentBorderColor = null;
         _sentTextColor = null;
         _drawsWindowBorder = false;
         _frameEnvironment = null;
      }

      /// <summary>
      /// Applies the shadow and the border color. <paramref name="resend"/> is true on the backdrop path, so a frame that is off
      /// and a custom border color are sent again after DWM restarts.
      /// </summary>
      private void ApplyWindowFrame(bool resend)
      {
         if (_chrome == null)
         {
            return;
         }
         BackdropEnvironment env = EnvironmentReader(this);
         _frameEnvironment = env;
         ApplyShadowMode(resend);
         ApplyWindowBorder(env, resend);
      }

      private void ApplyShadowMode(bool resend)
      {
         WindowShadowMode mode = ShadowMode;
         bool highContrast = _frameEnvironment?.HighContrast ?? false;
         // In high contrast a custom shadow gives way to the one Windows draws, as a custom border color does.
         bool requested = mode == WindowShadowMode.None || (mode == WindowShadowMode.Custom && !highContrast);
         bool systemMaterial = _backdropMechanism == BackdropMechanism.SystemBackdrop || _backdropMechanism == BackdropMechanism.LegacyMica;
         if (requested && systemMaterial)
         {
            UrbanTrace.WarnOnce(this, mode == WindowShadowMode.Custom ? "Window.Shadow.Material.Custom" : "Window.Shadow.Material", "ShadowMode " + mode
               + " is ignored while " + ActualBackdrop + " is showing, because Windows draws that material and the shadow as one window frame.");
         }
         bool off = requested && !systemMaterial;
         if (off != _shadowDisabled || (off && resend))
         {
            if (_chrome.SetNcRenderingPolicy(off ? InteropValues.DWMNCRP_DISABLED : InteropValues.DWMNCRP_USEWINDOWSTYLE))
            {
               _shadowDisabled = off;
            }
         }
         // The window draws its own shadow only once the Windows one is really off.
         UpdateCustomShadow(mode == WindowShadowMode.Custom && _shadowDisabled);
      }

      private void UpdateCustomShadow(bool wanted)
      {
         if (!wanted || _chrome == null)
         {
            DisposeCustomShadow();
            return;
         }
         if (_customShadow == null || _customShadow.IsDisposed)
         {
            _customShadow = WindowShadow.TryCreate(_chrome.Hwnd, ShadowColor, ShadowBlurRadius, ShadowOpacity, VisualTreeHelper.GetDpi(this).DpiScaleX, this);
         }
         else
         {
            _customShadow.SetAppearance(ShadowColor, ShadowBlurRadius, ShadowOpacity);
         }
      }

      private void DisposeCustomShadow()
      {
         WindowShadow shadow = _customShadow;
         _customShadow = null;
         shadow?.Dispose();
      }

      private void ApplyWindowBorder(BackdropEnvironment env, bool resend)
      {
         Brush brush = WindowBorderBrush;
         bool nativeFrame = OSVersionHelper.IsWin11OrGreater(env.OsVersion) && !_shadowDisabled;
         int? target = null;
         bool draw = false;
         if (brush != null && !env.HighContrast)
         {
            bool hasColor = BrushColor.TryGetColor(brush, out Color color);
            bool hidden = hasColor && (color.A == 0 || brush.Opacity <= 0);
            if (nativeFrame && hasColor)
            {
               target = hidden ? InteropValues.DWMWA_COLOR_NONE : TitleBarColors.ToColorRef(color);
            }
            else
            {
               draw = !hidden;
            }
         }
         if (target == null && _sentBorderColor != null)
         {
            // Hand the border back to Windows once.
            target = InteropValues.DWMWA_COLOR_DEFAULT;
         }
         if (target != null && (resend || target != _sentBorderColor))
         {
            if (_chrome.SetBorderColor(target.Value))
            {
               _sentBorderColor = target == InteropValues.DWMWA_COLOR_DEFAULT ? (int?)null : target;
            }
            else if (target != InteropValues.DWMWA_COLOR_DEFAULT && target != InteropValues.DWMWA_COLOR_NONE)
            {
               // Windows refused the color, so the window draws it.
               draw = true;
            }
         }
         _drawsWindowBorder = draw;
         UpdateWindowBorderVisual();
      }

      /// <summary>Shows or hides the drawn border and matches its corners to the ones Windows draws.</summary>
      private void UpdateWindowBorderVisual()
      {
         bool show = _drawsWindowBorder && WindowState != WindowState.Maximized && WindowStyle != WindowStyle.None;
         if (_windowBorder == null)
         {
            if (show)
            {
               UrbanTrace.VerboseOnce(this, "Window.BorderPart", "The window template has no PART_WindowBorder; WindowBorderBrush only shows where Windows draws the border.");
            }
            return;
         }
         _windowBorder.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
         double radius = 0;
         if (_frameEnvironment.HasValue && OSVersionHelper.IsWin11OrGreater(_frameEnvironment.Value.OsVersion) && !_shadowDisabled)
         {
            switch (CornerPreference)
            {
               case WindowCornerPreference.Default:
               case WindowCornerPreference.Round:
                  radius = 8;
                  break;
               case WindowCornerPreference.RoundSmall:
                  radius = 4;
                  break;
            }
         }
         _windowBorder.CornerRadius = new CornerRadius(radius);
      }
      #endregion Frame
   }
}
