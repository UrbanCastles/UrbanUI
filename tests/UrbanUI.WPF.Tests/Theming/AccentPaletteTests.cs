using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.Theming
{
   [TestClass]
   public class AccentPaletteTests
   {
      private static readonly Color DarkSurface = Color.FromRgb(0x20, 0x20, 0x20);
      private static readonly Color LightSurface = Color.FromRgb(0xF3, 0xF3, 0xF3);

      [TestMethod]
      public void DerivedColorsFollowTheRules()
      {
         ColorMath.ToHsl(ThemeTestSupport.DefaultAccent, out _, out _, out double baseLightness);

         AccentColors dark = AccentPalette.Generate(ThemeTestSupport.DefaultAccent, true, DarkSurface, Colors.White);
         ColorMath.ToHsl(dark.Hover, out _, out _, out double darkHover);
         ColorMath.ToHsl(dark.Pressed, out _, out _, out double darkPressed);
         Assert.IsTrue(darkHover > baseLightness);
         Assert.IsTrue(darkPressed < baseLightness);
         Assert.AreEqual(0x26, dark.Subtle.A);
         Assert.AreEqual(255, dark.Accent.A);

         AccentColors light = AccentPalette.Generate(ThemeTestSupport.DefaultAccent, false, LightSurface, Color.FromRgb(0x1B, 0x1B, 0x1B));
         ColorMath.ToHsl(light.Hover, out _, out _, out double lightHover);
         ColorMath.ToHsl(light.Pressed, out _, out _, out double lightPressed);
         Assert.IsTrue(lightHover < baseLightness);
         Assert.IsTrue(lightPressed < lightHover);
      }

      [TestMethod]
      public void AlphaOfTheInputIsForcedOpaque()
      {
         AccentColors colors = AccentPalette.Generate(Color.FromArgb(10, 0x1A, 0xA8, 0x4E), true, DarkSurface, Colors.White);
         Assert.AreEqual(255, colors.Accent.A);
      }

      [TestMethod]
      public void ForegroundIsTheMoreReadableOfWhiteAndBlack()
      {
         foreach (string hex in new[] { "#1AA84E", "#0067C0", "#E81123", "#FFB900", "#8764B8", "#000000", "#FFFFFF", "#808080" })
         {
            Color accent = (Color)ColorConverter.ConvertFromString(hex);
            AccentColors colors = AccentPalette.Generate(accent, true, DarkSurface, Colors.White);
            Assert.IsTrue(ColorMath.ContrastRatio(colors.Foreground, accent) >= 4.58, hex);
         }
      }

      [TestMethod]
      public void AccentTextLoopTerminatesAndFallsBackToTextPrimary()
      {
         Color textPrimary = Color.FromRgb(0x12, 0x34, 0x56);
         AccentColors impossible = AccentPalette.Generate(Colors.White, true, Colors.White, textPrimary);
         Assert.AreEqual(textPrimary, impossible.Text);

         AccentColors reachable = AccentPalette.Generate(Color.FromRgb(0x10, 0x10, 0x40), true, DarkSurface, Colors.White);
         Assert.IsTrue(ColorMath.ContrastRatio(reachable.Text, DarkSurface) >= 4.5);
      }

      [TestMethod]
      public void StaticPaletteDefaultsMatchTheGenerator()
      {
         WpfTestHost.Run(() =>
         {
            foreach (string name in new[] { "Dark", "Light" })
            {
               var palette = ThemeTestSupport.LoadPalette(name);
               AccentColors expected = AccentPalette.Generate(
                  ThemeTestSupport.DefaultAccent,
                  name == "Dark",
                  ThemeTestSupport.GetColor(palette, UrbanResourceKeys.SurfaceWindowColor),
                  ThemeTestSupport.GetColor(palette, UrbanResourceKeys.TextPrimaryColor));
               Assert.AreEqual(expected.Accent, ThemeTestSupport.GetColor(palette, UrbanResourceKeys.AccentColor), name);
               Assert.AreEqual(expected.Hover, ThemeTestSupport.GetColor(palette, UrbanResourceKeys.AccentHoverColor), name);
               Assert.AreEqual(expected.Pressed, ThemeTestSupport.GetColor(palette, UrbanResourceKeys.AccentPressedColor), name);
               Assert.AreEqual(expected.Foreground, ThemeTestSupport.GetColor(palette, UrbanResourceKeys.AccentForegroundColor), name);
               Assert.AreEqual(expected.Text, ThemeTestSupport.GetColor(palette, UrbanResourceKeys.AccentTextColor), name);
               Assert.AreEqual(expected.Subtle, ThemeTestSupport.GetColor(palette, UrbanResourceKeys.AccentSubtleColor), name);
            }
         });
      }
   }
}
