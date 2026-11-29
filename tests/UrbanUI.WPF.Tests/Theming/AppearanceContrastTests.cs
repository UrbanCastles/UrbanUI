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
         var states = new[]
         {
            new KeyValuePair<string, Brush>("Background", button.Background),
            new KeyValuePair<string, Brush>("MouseEnterBackground", button.MouseEnterBackground),
            new KeyValuePair<string, Brush>("MousePressedBackground", button.MousePressedBackground)
         };
         var texts = new[]
         {
            new KeyValuePair<string, Brush>("Foreground", button.Foreground),
            new KeyValuePair<string, Brush>("MouseEnterForeground", button.MouseEnterForeground),
            new KeyValuePair<string, Brush>("MousePressedForeground", button.MousePressedForeground)
         };
         var icons = new[]
         {
            new KeyValuePair<string, Brush>("IconColor", button.IconColor),
            new KeyValuePair<string, Brush>("MouseEnterIconColor", button.MouseEnterIconColor),
            new KeyValuePair<string, Brush>("PressedIconColor", button.PressedIconColor)
         };
         foreach (string surfaceKey in new[] { UrbanResourceKeys.SurfaceWindowColor, UrbanResourceKeys.SurfaceLayerColor })
         {
            var surface = (Color)Application.Current.FindResource(surfaceKey);
            foreach (KeyValuePair<string, Brush> state in states)
            {
               Color background = Over(Solid(state.Value, what + " " + state.Key), surface);
               if (mode != UrbanThemeMode.HighContrast)
               {
                  foreach (KeyValuePair<string, Brush> text in texts)
                  {
                     Expect(Over(Solid(text.Value, what + " " + text.Key), background), background, TextLimit, what + " " + text.Key + " on " + state.Key + " over " + surfaceKey, failures);
                  }
               }
               foreach (KeyValuePair<string, Brush> icon in icons)
               {
                  Expect(Over(Solid(icon.Value, what + " " + icon.Key), background), background, IconLimit, what + " " + icon.Key + " on " + state.Key + " over " + surfaceKey, failures);
               }
            }
         }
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
