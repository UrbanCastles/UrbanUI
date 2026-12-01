using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.Weather
{
    /// <summary>
    /// Verifies WCAG AA text contrast (4.5:1) for each theme mode in the Weather sample.
    /// </summary>
    [TestClass]
    public class WeatherContrastTests
    {
        /// <summary>WCAG AA minimum contrast ratio for body text.</summary>
        private const double WcagAaMinimum = 4.5;

        [TestMethod]
        public void DarkMode_TextOnSurface_MeetsWcagAA()
        {
            WpfTestHost.Run(() =>
            {
                ThemeManager.ApplyTheme(UrbanThemeMode.Dark);
                AssertTextContrastOnSolid("Dark");
            });
        }

        [TestMethod]
        public void LightMode_TextOnSurface_MeetsWcagAA()
        {
            WpfTestHost.Run(() =>
            {
                ThemeManager.ApplyTheme(UrbanThemeMode.Light);
                AssertTextContrastOnSolid("Light");
            });
        }

        [TestMethod]
        public void GlassMode_TextOnTint_MeetsWcagAA()
        {
            WpfTestHost.Run(() =>
            {
                ThemeManager.ApplyTheme(UrbanThemeMode.Glass);
                // Glass mode uses Glass.TintEnd as the opaque fallback surface
                // The Weather app uses a high tint opacity (0.85 in Light) to ensure contrast
                var textColor = GetResourceColor("UrbanUI.Color.Text.Primary");
                var tintColor = GetResourceColor("UrbanUI.Color.Glass.TintEnd");
                var ratio = ColorMath.ContrastRatio(textColor, tintColor);
                Assert.IsTrue(ratio >= WcagAaMinimum,
                    $"Glass Text.Primary ({ToHex(textColor)}) on Glass.TintEnd ({ToHex(tintColor)}) has contrast {ratio:F2}, expected >= {WcagAaMinimum}");
            });
        }

        [TestMethod]
        public void HighContrastMode_TextOnSurface_MeetsWcagAA()
        {
            WpfTestHost.Run(() =>
            {
                ThemeManager.ApplyTheme(UrbanThemeMode.HighContrast);
                AssertTextContrastOnSolid("HighContrast");
            });
        }

        [TestMethod]
        public void AllSolidModes_SecondaryTextOnSurface_MeetsWcagAA()
        {
            WpfTestHost.Run(() =>
            {
                // Test solid themes (not Glass, which uses transparent surfaces)
                foreach (var mode in new[] { UrbanThemeMode.Dark, UrbanThemeMode.Light, UrbanThemeMode.HighContrast })
                {
                    ThemeManager.ApplyTheme(mode);
                    var textColor = GetResourceColor("UrbanUI.Color.Text.Secondary");
                    var surfaceColor = GetResourceColor("UrbanUI.Color.Surface.Layer");
                    var ratio = ColorMath.ContrastRatio(textColor, surfaceColor);
                    Assert.IsTrue(ratio >= WcagAaMinimum,
                        $"{mode} Text.Secondary ({ToHex(textColor)}) on Surface.Layer ({ToHex(surfaceColor)}) has contrast {ratio:F2}, expected >= {WcagAaMinimum}");
                }
            });
        }

        [TestMethod]
        public void AllSolidModes_TextOnPane_MeetsWcagAA()
        {
            WpfTestHost.Run(() =>
            {
                // Test solid themes (not Glass, which uses transparent surfaces)
                foreach (var mode in new[] { UrbanThemeMode.Dark, UrbanThemeMode.Light, UrbanThemeMode.HighContrast })
                {
                    ThemeManager.ApplyTheme(mode);
                    var textColor = GetResourceColor("UrbanUI.Color.Text.Primary");
                    var paneColor = GetResourceColor("UrbanUI.Color.Surface.Pane");
                    var ratio = ColorMath.ContrastRatio(textColor, paneColor);
                    Assert.IsTrue(ratio >= WcagAaMinimum,
                        $"{mode} Text.Primary ({ToHex(textColor)}) on Surface.Pane ({ToHex(paneColor)}) has contrast {ratio:F2}, expected >= {WcagAaMinimum}");
                }
            });
        }

        private static void AssertTextContrastOnSolid(string modeName)
        {
            var textColor = GetResourceColor("UrbanUI.Color.Text.Primary");
            var surfaceColor = GetResourceColor("UrbanUI.Color.Surface.Layer");
            var ratio = ColorMath.ContrastRatio(textColor, surfaceColor);
            Assert.IsTrue(ratio >= WcagAaMinimum,
                $"{modeName} Text.Primary ({ToHex(textColor)}) on Surface.Layer ({ToHex(surfaceColor)}) has contrast {ratio:F2}, expected >= {WcagAaMinimum}");
        }

        private static Color GetResourceColor(string key)
        {
            return (Color)System.Windows.Application.Current.Resources[key];
        }

        private static string ToHex(Color c)
        {
            return $"#{c.A:X2}{c.R:X2}{c.G:X2}{c.B:X2}";
        }

        [TestCleanup]
        public void Cleanup()
        {
            WpfTestHost.Run(() =>
            {
                ThemeManager.ApplyTheme(UrbanThemeMode.Dark);
            });
        }
    }
}
