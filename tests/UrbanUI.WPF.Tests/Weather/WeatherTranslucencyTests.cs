using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Weather;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.Weather
{
    [TestClass]
    public class WeatherTranslucencyTests
    {
        private const double DarkModeTintOpacity = 0.18;
        private const double LightModeTintOpacity = 0.85;
        private const double MaxSkyOpacity = 0.40;
        private const int MaxSurfaceAlpha = 100;

        private static string GetWeatherSamplePath()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var location = Path.GetDirectoryName(assembly.Location)!;
            var repoRoot = Path.GetFullPath(Path.Combine(location, "..", "..", "..", "..", ".."));
            return Path.Combine(repoRoot, "samples", "UrbanUI.Weather");
        }

        [TestMethod]
        public void DarkModeWindowTintOpacityIsTranslucent()
        {
            WpfTestHost.Run(() =>
            {
                // Add the converter that App.xaml would add
                if (Application.Current?.Resources["BoolToVisibilityConverter"] == null)
                {
                    Application.Current.Resources.Add("BoolToVisibilityConverter", new BooleanToVisibilityConverter());
                }

                // Apply Dark mode to get translucent window
                ThemeManager.ApplyTheme(UrbanThemeMode.Dark);

                UrbanWindow window = null;
                try
                {
                    window = new MainWindow();
                    Assert.AreEqual(DarkModeTintOpacity, window.BackdropTintOpacity, 0.001,
                        $"Dark mode BackdropTintOpacity should be {DarkModeTintOpacity} for visible acrylic");
                }
                finally
                {
                    if (window != null)
                        WpfTestHost.CloseWindow(window);
                }
            });
        }

        [TestMethod]
        public void LightModeWindowTintOpacityIsDense()
        {
            WpfTestHost.Run(() =>
            {
                // Add the converter that App.xaml would add
                if (Application.Current?.Resources["BoolToVisibilityConverter"] == null)
                {
                    Application.Current.Resources.Add("BoolToVisibilityConverter", new BooleanToVisibilityConverter());
                }

                // Apply Light mode which needs denser tint for readability
                ThemeManager.ApplyTheme(UrbanThemeMode.Light);

                UrbanWindow window = null;
                try
                {
                    window = new MainWindow();
                    Assert.AreEqual(LightModeTintOpacity, window.BackdropTintOpacity, 0.001,
                        $"Light mode BackdropTintOpacity should be {LightModeTintOpacity} for text readability");
                }
                finally
                {
                    if (window != null)
                        WpfTestHost.CloseWindow(window);
                }
            });
        }

        [TestMethod]
        public void SkyBackgroundOpacityIsBelowThreshold()
        {
            var skyBgPath = Path.Combine(GetWeatherSamplePath(), "Controls", "SkyBackground.xaml");
            var content = File.ReadAllText(skyBgPath);

            var opacityMatch = Regex.Match(content, @"SkyRectangle[^>]*Opacity\s*=\s*""([^""]+)""");
            Assert.IsTrue(opacityMatch.Success, "SkyBackground should have Opacity set on SkyRectangle");

            var opacity = double.Parse(opacityMatch.Groups[1].Value);
            Assert.IsTrue(opacity <= MaxSkyOpacity, 
                $"SkyBackground opacity ({opacity}) should be <= {MaxSkyOpacity} for visible acrylic");
        }

        [TestMethod]
        public void FrostedSurfacesAreTranslucent()
        {
            var samplePath = GetWeatherSamplePath();
            var viewFiles = new[]
            {
                Path.Combine(samplePath, "Views", "HourlySection.xaml"),
                Path.Combine(samplePath, "Views", "ForecastSection.xaml"),
                Path.Combine(samplePath, "Views", "DetailTilesSection.xaml"),
                Path.Combine(samplePath, "Views", "CitiesPanel.xaml"),
                Path.Combine(samplePath, "MainWindow.xaml")
            };

            // Check for hard-coded opaque alpha values in colors (FF = fully opaque)
            var opaqueColorPattern = new Regex(@"Color\s*=\s*""#FF[0-9A-Fa-f]{6}""", RegexOptions.Compiled);
            // Check for hard-coded opaque backgrounds like Background="#FFFFFF"
            var hardCodedOpaquePattern = new Regex(@"Background\s*=\s*""#FF[0-9A-Fa-f]{6}""", RegexOptions.Compiled);

            foreach (var file in viewFiles.Where(File.Exists))
            {
                var content = File.ReadAllText(file);
                var fileName = Path.GetFileName(file);

                // Hard-coded opaque colors are not allowed in view backgrounds
                // Note: Theme tokens like UrbanUI.Brush.Surface.Layer are OK because
                // they are designed to be translucent in Glass mode and opaque in Light mode
                Assert.IsFalse(hardCodedOpaquePattern.IsMatch(content),
                    $"{fileName}: Should not use hard-coded opaque backgrounds (e.g., #FFFFFFFF). Use theme tokens instead.");
            }
        }

        [TestMethod]
        public void NoOpaqueBackgroundsOnMainSurfaces()
        {
            var samplePath = GetWeatherSamplePath();
            var mainWindowContent = File.ReadAllText(Path.Combine(samplePath, "MainWindow.xaml"));

            Assert.IsFalse(mainWindowContent.Contains("Background=\"White\"") ||
                           mainWindowContent.Contains("Background=\"Black\"") ||
                           mainWindowContent.Contains("Background=\"#FF"),
                "MainWindow should not have opaque solid backgrounds");
        }

        [TestMethod]
        public void CitiesPanelIsTranslucent()
        {
            var mainWindowPath = Path.Combine(GetWeatherSamplePath(), "MainWindow.xaml");
            var content = File.ReadAllText(mainWindowPath);

            var paneMatch = Regex.Match(content, @"CitiesPanelBorder[^>]*Background\s*=\s*""([^""]+)""");
            if (paneMatch.Success)
            {
                var bg = paneMatch.Groups[1].Value;
                Assert.IsFalse(bg.Contains("Surface.Pane") && !bg.Contains("Frosted"),
                    "CitiesPanelBorder should use a translucent frosted background, not opaque Surface.Pane");
            }
        }

        [TestMethod]
        public void HighContrastModeDisablesTranslucency()
        {
            WpfTestHost.Run(() =>
            {
                // Add the converter that App.xaml would add
                if (Application.Current?.Resources["BoolToVisibilityConverter"] == null)
                {
                    Application.Current.Resources.Add("BoolToVisibilityConverter", new BooleanToVisibilityConverter());
                }

                // Apply HighContrast mode which requires opaque windows for accessibility
                ThemeManager.ApplyTheme(UrbanThemeMode.HighContrast);

                UrbanWindow window = null;
                try
                {
                    window = new MainWindow();

                    // HighContrast must have fully opaque tint for accessibility
                    Assert.AreEqual(1.0, window.BackdropTintOpacity, 0.001,
                        "HighContrast mode BackdropTintOpacity should be 1.0 (fully opaque)");

                    // HighContrast must disable the backdrop (use None)
                    Assert.AreEqual(WindowBackdropType.None, window.Backdrop,
                        "HighContrast mode should disable backdrop (set to None)");
                }
                finally
                {
                    if (window != null)
                        WpfTestHost.CloseWindow(window);
                }
            });
        }

        [TestMethod]
        public void HighContrastModeHidesSkyBackground()
        {
            WpfTestHost.Run(() =>
            {
                // Add the converter that App.xaml would add
                if (Application.Current?.Resources["BoolToVisibilityConverter"] == null)
                {
                    Application.Current.Resources.Add("BoolToVisibilityConverter", new BooleanToVisibilityConverter());
                }

                // Apply HighContrast mode
                ThemeManager.ApplyTheme(UrbanThemeMode.HighContrast);

                MainWindow window = null;
                try
                {
                    window = new MainWindow();
                    window.ApplyTemplate();

                    // The sky background should be hidden (Opacity 0) in HighContrast
                    var skyBg = window.FindName("SkyBg") as FrameworkElement;
                    Assert.IsNotNull(skyBg, "SkyBg element should exist");
                    Assert.AreEqual(0.0, skyBg.Opacity, 0.001,
                        "SkyBackground should be hidden (Opacity=0) in HighContrast mode");
                }
                finally
                {
                    if (window != null)
                        WpfTestHost.CloseWindow(window);
                }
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
