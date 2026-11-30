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
      /// Gets or sets whether Windows draws its shadow around the window. <see cref="WindowShadowMode.None"/> also removes the
      /// border and the rounded corners Windows draws, and is ignored while a system material (Mica, Mica Alt, Acrylic) shows.
      /// </summary>
      public WindowShadowMode ShadowMode
      {
         get => (WindowShadowMode)GetValue(ShadowModeProperty);
         set => SetValue(ShadowModeProperty, value);
      }
      #endregion DP: ShadowMode

      #region Frame
      private Border _windowBorder;
      private bool _shadowDisabled;
      private int? _sentBorderColor;
      private bool _drawsWindowBorder;
      private BackdropEnvironment? _frameEnvironment;

      /// <summary>Whether the template border (<c>PART_WindowBorder</c>) draws <see cref="WindowBorderBrush"/>.</summary>
      internal bool DrawsWindowBorder => _drawsWindowBorder;

      private static bool IsValidShadowMode(object value)
      {
         return value is WindowShadowMode mode && Enum.IsDefined(typeof(WindowShadowMode), mode);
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
         bool requested = ShadowMode == WindowShadowMode.None;
         bool systemMaterial = _backdropMechanism == BackdropMechanism.SystemBackdrop || _backdropMechanism == BackdropMechanism.LegacyMica;
         if (requested && systemMaterial)
         {
            UrbanTrace.WarnOnce(this, "Window.Shadow.Material", "ShadowMode None is ignored while " + ActualBackdrop
               + " is showing, because Windows draws that material and the shadow as one window frame.");
         }
         bool off = requested && !systemMaterial;
         if (off == _shadowDisabled && !(off && resend))
         {
            return;
         }
         if (_chrome.SetNcRenderingPolicy(off ? InteropValues.DWMNCRP_DISABLED : InteropValues.DWMNCRP_USEWINDOWSTYLE))
         {
            _shadowDisabled = off;
         }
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
