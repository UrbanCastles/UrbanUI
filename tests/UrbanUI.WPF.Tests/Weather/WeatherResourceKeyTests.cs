using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tests.Infrastructure;

namespace UrbanUI.WPF.Tests.Weather
{
    [TestClass]
    public class WeatherResourceKeyTests
    {
        private static readonly HashSet<string> KnownUrbanUIKeys = new(StringComparer.OrdinalIgnoreCase)
        {
            // Text styles
            "UrbanUI.Text.Caption", "UrbanUI.Text.Body", "UrbanUI.Text.BodyStrong",
            "UrbanUI.Text.Subtitle", "UrbanUI.Text.Title", "UrbanUI.Text.TitleLarge", "UrbanUI.Text.Display",
            
            // Brushes
            "UrbanUI.Brush.Text.Primary", "UrbanUI.Brush.Text.Secondary", "UrbanUI.Brush.Text.Disabled",
            "UrbanUI.Brush.Accent", "UrbanUI.Brush.Accent.Text", "UrbanUI.Brush.Accent.Subtle",
            "UrbanUI.Brush.Surface.Layer", "UrbanUI.Brush.Surface.LayerAlt", "UrbanUI.Brush.Surface.Pane", "UrbanUI.Brush.Surface.Window",
            "UrbanUI.Color.Surface.Layer", "UrbanUI.Color.Surface.Pane",
            "UrbanUI.Brush.Control.Stroke", "UrbanUI.Brush.Control.Subtle.Rest", "UrbanUI.Brush.Control.Subtle.Hover",
            "UrbanUI.Brush.Control.Subtle.Pressed", "UrbanUI.Brush.Control.Fill", "UrbanUI.Brush.Control.Fill.Hover",
            "UrbanUI.Brush.Divider",
            "UrbanUI.Brush.Status.Warning.Foreground", "UrbanUI.Brush.Status.Success.Foreground",
            "UrbanUI.Brush.Status.Danger.Foreground", "UrbanUI.Brush.Status.Info.Foreground",
            
            // Corner radii
            "UrbanUI.CornerRadius.Control", "UrbanUI.CornerRadius.Card", "UrbanUI.CornerRadius.Overlay",
            "UrbanUI.CornerRadius.Small", "UrbanUI.CornerRadius.Glass",
            
            // Window styles
            "UrbanUI.Style.GlassWindow",
            
            // Converters defined in app
            "BoolToVisibilityConverter",
            "StringMatchConverter"
        };

        private static readonly HashSet<string> KnownWeatherKeys = new(StringComparer.OrdinalIgnoreCase)
        {
            // Weather sample's own keys from WeatherResources.xaml
            "Weather.Color.Temperature.Cold", "Weather.Brush.Temperature.Cold",
            "Weather.Color.Temperature.Warm", "Weather.Brush.Temperature.Warm",
            "Weather.Color.Sun.Rise", "Weather.Brush.Sun.Rise",
            "Weather.Color.Sun.Set", "Weather.Brush.Sun.Set",
            "Weather.CornerRadius.TemperatureBar",
            
            // Weather control styles and templates
            "Weather.HourlyStripTemplate", "Weather.HourlyStripStyle",
            "Weather.SunArcTemplate", "Weather.SunArcStyle",
            "Weather.TemperatureRangeBarTemplate", "Weather.TemperatureRangeBarStyle",
            "Weather.WeatherGaugeTemplate", "Weather.WeatherGaugeStyle",
            "Weather.WindCompassTemplate", "Weather.WindCompassStyle",
            
            // Local resources defined in view files
            "FrostedCardBg", "FrostedItemBg", "FrostedItemHoverBg", "FrostedTileBg",
            "Weather.Brush.FrostedSurface", "Weather.Brush.FrostedPane",
            "DetailTileBorder"
        };

        private static string GetWeatherSamplePath()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var location = Path.GetDirectoryName(assembly.Location)!;
            var repoRoot = Path.GetFullPath(Path.Combine(location, "..", "..", "..", "..", ".."));
            return Path.Combine(repoRoot, "samples", "UrbanUI.Weather");
        }

        [TestMethod]
        public void AllDynamicResourceKeysExist()
        {
            var samplePath = GetWeatherSamplePath();
            var xamlFiles = Directory.GetFiles(samplePath, "*.xaml", SearchOption.AllDirectories)
                .Where(f => !f.Contains("\\obj\\") && !f.Contains("\\bin\\"))
                .ToList();

            var missingKeys = new List<string>();
            var dynamicResourcePattern = new Regex(@"\{DynamicResource\s+([^}]+)\}", RegexOptions.Compiled);
            var staticResourcePattern = new Regex(@"\{StaticResource\s+([^}]+)\}", RegexOptions.Compiled);

            foreach (var file in xamlFiles)
            {
                var content = File.ReadAllText(file);
                var fileName = Path.GetFileName(file);

                foreach (Match match in dynamicResourcePattern.Matches(content))
                {
                    var key = match.Groups[1].Value.Trim();
                    if (!IsKnownKey(key))
                    {
                        missingKeys.Add($"{fileName}: DynamicResource '{key}'");
                    }
                }

                foreach (Match match in staticResourcePattern.Matches(content))
                {
                    var key = match.Groups[1].Value.Trim();
                    if (!IsKnownKey(key))
                    {
                        missingKeys.Add($"{fileName}: StaticResource '{key}'");
                    }
                }
            }

            if (missingKeys.Count > 0)
            {
                Assert.Fail($"Unknown resource keys found:\n{string.Join("\n", missingKeys)}");
            }
        }

        [TestMethod]
        public void NoStockTextBoxStyleReference()
        {
            var samplePath = GetWeatherSamplePath();
            var xamlFiles = Directory.GetFiles(samplePath, "*.xaml", SearchOption.AllDirectories)
                .Where(f => !f.Contains("\\obj\\") && !f.Contains("\\bin\\"))
                .ToList();

            var badReferences = new List<string>();
            var badPatterns = new[]
            {
                "UrbanUI.Style.TextField",
                "UrbanUI.Style.TextBox",
                "UrbanUI.Style.IconButton"
            };

            foreach (var file in xamlFiles)
            {
                var content = File.ReadAllText(file);
                var fileName = Path.GetFileName(file);

                foreach (var pattern in badPatterns)
                {
                    if (content.Contains(pattern))
                    {
                        badReferences.Add($"{fileName}: contains non-existent style '{pattern}'");
                    }
                }
            }

            if (badReferences.Count > 0)
            {
                Assert.Fail($"Non-existent style references found:\n{string.Join("\n", badReferences)}");
            }
        }

        [TestMethod]
        public void CitySearchBoxHasPlaceholderText()
        {
            var samplePath = GetWeatherSamplePath();
            var citiesPanelPath = Path.Combine(samplePath, "Views", "CitiesPanel.xaml");
            
            Assert.IsTrue(File.Exists(citiesPanelPath), "CitiesPanel.xaml should exist");
            
            var content = File.ReadAllText(citiesPanelPath);
            
            Assert.IsTrue(content.Contains("PlaceholderText=\"Search cities\""), 
                "City search box should have PlaceholderText='Search cities' set through the UrbanUI control");
            
            Assert.IsTrue(content.Contains("urban:AutoSuggestBox") || content.Contains("urban:TextField"),
                "City search should use urban:AutoSuggestBox or urban:TextField, not a plain TextBox");
            
            Assert.IsFalse(content.Contains("<TextBox ") && content.Contains("Style=\"{DynamicResource UrbanUI.Style.TextField}\""),
                "Should not use stock TextBox with non-existent UrbanUI.Style.TextField");
        }

        private static bool IsKnownKey(string key)
        {
            return KnownUrbanUIKeys.Contains(key) || 
                   KnownWeatherKeys.Contains(key) ||
                   key.StartsWith("x:") ||
                   key.Contains("{");
        }
    }
}
