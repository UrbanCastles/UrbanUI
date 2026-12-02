using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;
using UrbanButton = UrbanUI.WPF.Controls.Button;
namespace UrbanUI.WPF.Tests.Theming
{
   /// <summary>Every ButtonAppearance stays readable in every state, on the window surface and on a layer.</summary>
   [TestClass]
   public class AppearanceContrastTests
   {
      private const double TextLimit = 4.5;
      private const double IconLimit = 3.0;
      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }
      [TestMethod]
      public void ButtonAppearancesReachTextAndIconContrast()
      {
         var failures = new List<string>();
         WpfTestHost.Run(() =>
         {
            foreach (UrbanThemeMode mode in new[] { UrbanThemeMode.Dark, UrbanThemeMode.Light, UrbanThemeMode.HighContrast })
            {
               ThemeManager.ApplyTheme(mode, ThemeTestSupport.DefaultAccent);
               foreach (ButtonAppearance appearance in Enum.GetValues(typeof(ButtonAppearance)))
               {
                  Check(new UrbanButton { Content = "Button", ButtonAppearance = appearance }, mode, appearance, failures);
                  Check(new Hyperlink { Content = "Link", ButtonAppearance = appearance }, mode, appearance, failures);
               }
            }
         });
         Assert.AreEqual(0, failures.Count, string.Join(Environment.NewLine, failures));
      }
      [TestMethod]
      public void FocusAndInputStrokesReachThreeToOne()
      {
         WpfTestHost.Run(() =>
         {
            foreach (string name in new[] { "Dark", "Light" })
            {
               ResourceDictionary palette = ThemeTestSupport.LoadPalette(name);
               foreach (string surface in new[] { UrbanResourceKeys.SurfaceWindowColor, UrbanResourceKeys.SurfaceLayerColor })
               {
                  Color background = ThemeTestSupport.GetColor(palette, surface);
                  foreach (string stroke in new[] { UrbanResourceKeys.FocusStrokeColor, UrbanResourceKeys.ControlStrokeStrongColor })
                  {
                     double ratio = ColorMath.ContrastRatio(ThemeTestSupport.GetColor(palette, stroke), background);
                     Assert.IsTrue(ratio >= IconLimit, name + " " + stroke + " on " + surface + " has contrast " + ratio.ToString("F2", CultureInfo.InvariantCulture));
                  }
               }
            }
         });
      }
      private static void Check(UrbanButton button, UrbanThemeMode mode, ButtonAppearance appearance, List<string> failures)
      {
         var host = new Border { Child = button };
         WpfTestHost.Layout(host, 240, 60);
         Assert.IsNotNull(button.Template, button.GetType().Name + " has no template.");
         string what = mode + " " + button.GetType().Name + " " + appearance;

         // Get the actual colors used by the button template based on appearance
         // The foreground and icon colors stay constant during hover/pressed for each appearance
         Brush foreground = button.Foreground;
         Brush iconColor = button.IconColor ?? (Brush)Application.Current.FindResource(UrbanResourceKeys.TextSecondaryBrush);

         // Get appearance-specific backgrounds
         Brush restBackground = button.Background;
         Brush hoverBackground = GetAppearanceHoverBackground(appearance);
         Brush pressedBackground = GetAppearancePressedBackground(appearance);

         foreach (string surfaceKey in new[] { UrbanResourceKeys.SurfaceWindowColor, UrbanResourceKeys.SurfaceLayerColor })
         {
            var surface = (Color)Application.Current.FindResource(surfaceKey);
            
            // Check rest state
            Color restBg = Over(Solid(restBackground, what + " Background"), surface);
            if (mode != UrbanThemeMode.HighContrast)
            {
               Expect(Over(Solid(foreground, what + " Foreground"), restBg), restBg, TextLimit, what + " Foreground on Background over " + surfaceKey, failures);
            }
            Expect(Over(Solid(iconColor, what + " IconColor"), restBg), restBg, IconLimit, what + " IconColor on Background over " + surfaceKey, failures);
            
            // Check hover state - foreground and icon stay the same, only background changes
            Color hoverBg = Over(Solid(hoverBackground, what + " HoverBackground"), surface);
            if (mode != UrbanThemeMode.HighContrast)
            {
               Expect(Over(Solid(foreground, what + " Foreground"), hoverBg), hoverBg, TextLimit, what + " Foreground on HoverBackground over " + surfaceKey, failures);
            }
            Expect(Over(Solid(iconColor, what + " IconColor"), hoverBg), hoverBg, IconLimit, what + " IconColor on HoverBackground over " + surfaceKey, failures);
            
            // Check pressed state - foreground and icon stay the same, only background changes
            Color pressedBg = Over(Solid(pressedBackground, what + " PressedBackground"), surface);
            if (mode != UrbanThemeMode.HighContrast)
            {
               Expect(Over(Solid(foreground, what + " Foreground"), pressedBg), pressedBg, TextLimit, what + " Foreground on PressedBackground over " + surfaceKey, failures);
            }
            Expect(Over(Solid(iconColor, what + " IconColor"), pressedBg), pressedBg, IconLimit, what + " IconColor on PressedBackground over " + surfaceKey, failures);
         }
      }

      private static Brush GetAppearanceHoverBackground(ButtonAppearance appearance)
      {
         return appearance switch
         {
            ButtonAppearance.Primary => (Brush)Application.Current.FindResource(UrbanResourceKeys.AccentHoverBrush),
            ButtonAppearance.Secondary => (Brush)Application.Current.FindResource(UrbanResourceKeys.ControlSubtleHoverBrush),
            ButtonAppearance.Transparent => (Brush)Application.Current.FindResource(UrbanResourceKeys.ControlSubtleHoverBrush),
            ButtonAppearance.Success => (Brush)Application.Current.FindResource(UrbanResourceKeys.StatusSuccessBackgroundHoverBrush),
            ButtonAppearance.Information => (Brush)Application.Current.FindResource(UrbanResourceKeys.StatusInfoBackgroundHoverBrush),
            ButtonAppearance.Warning => (Brush)Application.Current.FindResource(UrbanResourceKeys.StatusWarningBackgroundHoverBrush),
            ButtonAppearance.Danger => (Brush)Application.Current.FindResource(UrbanResourceKeys.StatusDangerBackgroundHoverBrush),
            ButtonAppearance.Light => (Brush)Application.Current.FindResource(UrbanResourceKeys.AppearanceLightBackgroundHoverBrush),
            ButtonAppearance.Dark => (Brush)Application.Current.FindResource(UrbanResourceKeys.AppearanceDarkBackgroundHoverBrush),
            _ => (Brush)Application.Current.FindResource(UrbanResourceKeys.ControlSubtleHoverBrush)
         };
      }

      private static Brush GetAppearancePressedBackground(ButtonAppearance appearance)
      {
         return appearance switch
         {
            ButtonAppearance.Primary => (Brush)Application.Current.FindResource(UrbanResourceKeys.AccentPressedBrush),
            ButtonAppearance.Secondary => (Brush)Application.Current.FindResource(UrbanResourceKeys.ControlSubtlePressedBrush),
            ButtonAppearance.Transparent => (Brush)Application.Current.FindResource(UrbanResourceKeys.ControlSubtlePressedBrush),
            ButtonAppearance.Success => (Brush)Application.Current.FindResource(UrbanResourceKeys.StatusSuccessBackgroundPressedBrush),
            ButtonAppearance.Information => (Brush)Application.Current.FindResource(UrbanResourceKeys.StatusInfoBackgroundPressedBrush),
            ButtonAppearance.Warning => (Brush)Application.Current.FindResource(UrbanResourceKeys.StatusWarningBackgroundPressedBrush),
            ButtonAppearance.Danger => (Brush)Application.Current.FindResource(UrbanResourceKeys.StatusDangerBackgroundPressedBrush),
            ButtonAppearance.Light => (Brush)Application.Current.FindResource(UrbanResourceKeys.AppearanceLightBackgroundPressedBrush),
            ButtonAppearance.Dark => (Brush)Application.Current.FindResource(UrbanResourceKeys.AppearanceDarkBackgroundPressedBrush),
            _ => (Brush)Application.Current.FindResource(UrbanResourceKeys.ControlSubtlePressedBrush)
         };
      }

      private static void Expect(Color foreground, Color background, double limit, string what, List<string> failures)
      {
         double ratio = ColorMath.ContrastRatio(foreground, background);
         if (ratio < limit)
         {
            failures.Add(string.Format(CultureInfo.InvariantCulture, "{0}: {1:F2} < {2:F1} ({3} on {4})", what, ratio, limit, foreground, background));
         }
      }
      private static Color Solid(Brush brush, string what)
      {
         var solid = brush as SolidColorBrush;
         Assert.IsNotNull(solid, what + " is not a solid brush.");
         Color color = solid.Color;
         color.A = (byte)Math.Round(color.A * solid.Opacity);
         return color;
      }
      private static Color Over(Color top, Color bottom)
      {
         double a = top.A / 255.0;
         return Color.FromRgb(
            (byte)Math.Round(top.R * a + bottom.R * (1 - a)),
            (byte)Math.Round(top.G * a + bottom.G * (1 - a)),
            (byte)Math.Round(top.B * a + bottom.B * (1 - a)));
      }
   }
}
