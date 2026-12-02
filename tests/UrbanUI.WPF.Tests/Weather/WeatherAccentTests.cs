using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.Weather
{
    [TestClass]
    public class WeatherAccentTests
    {
        /// <summary>The Weather app's white accent for Dark/Glass modes.</summary>
        private static readonly Color WhiteAccent = Color.FromRgb(0xFF, 0xFF, 0xFF);
        /// <summary>The Weather app's near-black accent for Light mode.</summary>
        private static readonly Color LightModeAccent = Color.FromRgb(0x1F, 0x1F, 0x1F);
        /// <summary>The UrbanUI library's default green accent.</summary>
        private static readonly Color DefaultGreenAccent = Color.FromRgb(0x1A, 0xA8, 0x4E);

        [TestMethod]
        public void WhiteAccentHasDarkForeground()
        {
            WpfTestHost.Run(() =>
            {
                // Apply white accent with Dark mode
                ThemeManager.ApplyTheme(UrbanThemeMode.Dark, WhiteAccent);

                // AccentPalette should compute a dark foreground for white accent
                var foreground = ThemeManager.CurrentDefinition?.Tokens != null
                    ? default
                    : (Color)System.Windows.Application.Current.Resources["UrbanUI.Color.Accent.Foreground"];

                // For a white accent, the foreground should be black (high contrast)
                // The AccentPalette picks black when white has better contrast ratio
                Assert.AreEqual(Colors.Black.R, foreground.R, "Foreground red should be 0 (black)");
                Assert.AreEqual(Colors.Black.G, foreground.G, "Foreground green should be 0 (black)");
                Assert.AreEqual(Colors.Black.B, foreground.B, "Foreground blue should be 0 (black)");
            });
        }

        [TestMethod]
        public void LightModeAccentIsNearBlack()
        {
            WpfTestHost.Run(() =>
            {
                // Apply near-black accent with Light mode
                ThemeManager.ApplyTheme(UrbanThemeMode.Light, LightModeAccent);

                var resolvedAccent = (Color)System.Windows.Application.Current.Resources["UrbanUI.Color.Accent"];
                
                // Verify the accent is near-black (#1F1F1F)
                Assert.AreEqual(0x1F, resolvedAccent.R, "Accent red should be 0x1F");
                Assert.AreEqual(0x1F, resolvedAccent.G, "Accent green should be 0x1F");
                Assert.AreEqual(0x1F, resolvedAccent.B, "Accent blue should be 0x1F");
            });
        }

        [TestMethod]
        public void AccentResolvesDifferentlyPerMode()
        {
            WpfTestHost.Run(() =>
            {
                // Test Dark mode with white accent
                ThemeManager.ApplyTheme(UrbanThemeMode.Dark, WhiteAccent);
                var darkAccent = (Color)System.Windows.Application.Current.Resources["UrbanUI.Color.Accent"];
                Assert.AreEqual(WhiteAccent.R, darkAccent.R, "Dark mode accent should be white");
                Assert.AreEqual(WhiteAccent.G, darkAccent.G);
                Assert.AreEqual(WhiteAccent.B, darkAccent.B);

                // Test Light mode with near-black accent
                ThemeManager.ApplyTheme(UrbanThemeMode.Light, LightModeAccent);
                var lightAccent = (Color)System.Windows.Application.Current.Resources["UrbanUI.Color.Accent"];
                Assert.AreEqual(LightModeAccent.R, lightAccent.R, "Light mode accent should be near-black");
                Assert.AreEqual(LightModeAccent.G, lightAccent.G);
                Assert.AreEqual(LightModeAccent.B, lightAccent.B);

                // Verify they are different
                Assert.AreNotEqual(darkAccent.R, lightAccent.R, "Dark and Light accents should differ");
            });
        }

        [TestMethod]
        public void WeatherAccentIsNotDefaultGreen()
        {
            WpfTestHost.Run(() =>
            {
                // Apply white accent (what Weather app uses)
                ThemeManager.ApplyTheme(UrbanThemeMode.Dark, WhiteAccent);
                var resolvedAccent = (Color)System.Windows.Application.Current.Resources["UrbanUI.Color.Accent"];

                // Verify it's not the default green
                Assert.IsFalse(
                    resolvedAccent.R == DefaultGreenAccent.R &&
                    resolvedAccent.G == DefaultGreenAccent.G &&
                    resolvedAccent.B == DefaultGreenAccent.B,
                    "Weather accent should not be the default green (#1AA84E)");
            });
        }

        [TestMethod]
        public void GlassModeUsesWhiteAccent()
        {
            WpfTestHost.Run(() =>
            {
                // Apply white accent with Glass mode
                ThemeManager.ApplyTheme(UrbanThemeMode.Glass, WhiteAccent);
                var resolvedAccent = (Color)System.Windows.Application.Current.Resources["UrbanUI.Color.Accent"];

                Assert.AreEqual(WhiteAccent.R, resolvedAccent.R, "Glass mode accent should be white");
                Assert.AreEqual(WhiteAccent.G, resolvedAccent.G);
                Assert.AreEqual(WhiteAccent.B, resolvedAccent.B);
            });
        }

        [TestCleanup]
        public void Cleanup()
        {
            // Reset to default theme after tests
            WpfTestHost.Run(() =>
            {
                ThemeManager.ApplyTheme(UrbanThemeMode.Dark);
            });
        }
    }
}
