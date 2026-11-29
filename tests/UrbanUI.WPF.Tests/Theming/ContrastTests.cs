using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.Theming
{
   [TestClass]
   public class ContrastTests
   {
      private static readonly string[] Accents = { "#1AA84E", "#0067C0", "#E81123", "#FFB900", "#8764B8" };

      private static void AssertContrast(Color a, Color b, string what)
      {
         double ratio = ColorMath.ContrastRatio(a, b);
         Assert.IsTrue(ratio >= 4.5, what + " has contrast " + ratio.ToString("F2"));
      }

      [TestMethod]
      public void TextAndStatusPairsReachAA()
      {
         WpfTestHost.Run(() =>
         {
            foreach (string name in new[] { "Dark", "Light" })
            {
               var palette = ThemeTestSupport.LoadPalette(name);
               Color window = ThemeTestSupport.GetColor(palette, UrbanResourceKeys.SurfaceWindowColor);
               Color layer = ThemeTestSupport.GetColor(palette, UrbanResourceKeys.SurfaceLayerColor);
               Color primary = ThemeTestSupport.GetColor(palette, UrbanResourceKeys.TextPrimaryColor);
               Color secondary = ThemeTestSupport.GetColor(palette, UrbanResourceKeys.TextSecondaryColor);
               AssertContrast(primary, window, name + " primary on window");
               AssertContrast(primary, layer, name + " primary on layer");
               AssertContrast(secondary, window, name + " secondary on window");
               AssertContrast(secondary, layer, name + " secondary on layer");
               foreach (string status in new[] { "Success", "Warning", "Danger", "Info" })
               {
                  Color fg = ThemeTestSupport.GetColor(palette, "UrbanUI.Color.Status." + status + ".Foreground");
                  Color bg = ThemeTestSupport.GetColor(palette, "UrbanUI.Color.Status." + status + ".Background");
                  AssertContrast(fg, bg, name + " " + status);
               }
               foreach (string hex in Accents)
               {
                  Color accent = (Color)ColorConverter.ConvertFromString(hex);
                  AccentColors colors = AccentPalette.Generate(accent, name == "Dark", window, primary);
                  AssertContrast(colors.Foreground, colors.Accent, name + " " + hex + " foreground on accent");
                  AssertContrast(colors.Text, window, name + " " + hex + " accent text on window");
               }
            }
         });
      }

      [TestMethod]
      public void AvatarColorsCarryWhiteInitials()
      {
         WpfTestHost.Run(() =>
         {
            foreach (string name in new[] { "Dark", "Light" })
            {
               var palette = ThemeTestSupport.LoadPalette(name);
               for (int i = 0; i < 8; i++)
               {
                  AssertContrast(Colors.White, ThemeTestSupport.GetColor(palette, "UrbanUI.Color.Avatar." + i), name + " avatar " + i);
               }
            }
         });
      }
   }
}
