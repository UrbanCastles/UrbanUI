using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UrbanUI.WPF.Tests.Weather
{
    [TestClass]
    public class WeatherTranslucencyTests
    {
        private const double MaxTintOpacity = 0.30;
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
        public void WindowTintOpacityIsBelowThreshold()
        {
            var mainWindowPath = Path.Combine(GetWeatherSamplePath(), "MainWindow.xaml");
            var content = File.ReadAllText(mainWindowPath);

            var tintMatch = Regex.Match(content, @"BackdropTintOpacity\s*=\s*""([^""]+)""");
            Assert.IsTrue(tintMatch.Success, "MainWindow should have BackdropTintOpacity set");

            var tintOpacity = double.Parse(tintMatch.Groups[1].Value);
            Assert.IsTrue(tintOpacity <= MaxTintOpacity, 
                $"BackdropTintOpacity ({tintOpacity}) should be <= {MaxTintOpacity} for visible acrylic");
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
    }
}
