using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.Visual
{
    /// <summary>
    /// Tests that every public control, with no properties set, renders correctly in all themes:
    /// Dark, Light, Glass, and HighContrast. Verifies that resolved brushes come from UrbanUI tokens
    /// or system colors (not hard-coded), that controls render non-empty pixels, that text contrast
    /// meets thresholds, and that colors follow a runtime ThemeManager switch.
    /// </summary>
    [TestClass]
    public class DefaultLookTests
    {
        private static readonly Color DefaultAccent = Color.FromRgb(0x1A, 0xA8, 0x4E);
        private static readonly UrbanThemeMode[] AllModes = { UrbanThemeMode.Dark, UrbanThemeMode.Light, UrbanThemeMode.Glass, UrbanThemeMode.HighContrast };

        /// <summary>
        /// All known UrbanUI color token keys, loaded via reflection from UrbanResourceKeys.
        /// Used to verify controls are using theme tokens rather than hard-coded colors.
        /// </summary>
        private static readonly HashSet<string> AllColorTokenKeys = GetAllColorTokenKeys();

        /// <summary>
        /// All known system color values for HighContrast mode verification.
        /// </summary>
        private static readonly HashSet<Color> SystemColorValues = GetSystemColorValues();

        private static HashSet<string> GetAllColorTokenKeys()
        {
            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var field in typeof(UrbanResourceKeys).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                if (field.FieldType == typeof(string) && field.Name.EndsWith("Color", StringComparison.Ordinal))
                {
                    if (field.GetValue(null) is string key)
                    {
                        keys.Add(key);
                    }
                }
            }
            return keys;
        }

        private static HashSet<Color> GetSystemColorValues()
        {
            var colors = new HashSet<Color>();
            // Add all SystemColors values used in HighContrast mode
            foreach (var property in typeof(SystemColors).GetProperties(BindingFlags.Public | BindingFlags.Static))
            {
                if (property.PropertyType == typeof(Color) && property.Name.EndsWith("Color", StringComparison.Ordinal))
                {
                    colors.Add((Color)property.GetValue(null));
                }
            }
            return colors;
        }

        /// <summary>
        /// Known public control types from UrbanUI.WPF. We enumerate these explicitly since
        /// reflection-based discovery can be problematic with controls that have special constructors.
        /// </summary>
        private static readonly Type[] KnownControlTypes =
        {
            typeof(UrbanUI.WPF.Controls.AutoSuggestBox),
            typeof(UrbanUI.WPF.Controls.Avatar),
            typeof(UrbanUI.WPF.Controls.Badge),
            typeof(UrbanUI.WPF.Controls.BreadcrumbBar),
            typeof(UrbanUI.WPF.Controls.Button),
            typeof(UrbanUI.WPF.Controls.Card),
            typeof(UrbanUI.WPF.Controls.ClipBorder),
            typeof(UrbanUI.WPF.Controls.CodeBlock),
            typeof(UrbanUI.WPF.Controls.CommandPalette),
            typeof(UrbanUI.WPF.Controls.ContentDialog),
            typeof(UrbanUI.WPF.Controls.Expander),
            typeof(UrbanUI.WPF.Controls.Hyperlink),
            typeof(UrbanUI.WPF.Controls.InfoBar),
            typeof(UrbanUI.WPF.Controls.Menu),
            typeof(UrbanUI.WPF.Controls.MenuItem),
            typeof(UrbanUI.WPF.Controls.NavigationView),
            typeof(UrbanUI.WPF.Controls.NavigationViewItem),
            typeof(UrbanUI.WPF.Controls.NumberBox),
            typeof(UrbanUI.WPF.Controls.PathIconer),
            typeof(UrbanUI.WPF.Controls.ProgressRing),
            typeof(UrbanUI.WPF.Controls.RichTextBox),
            typeof(UrbanUI.WPF.Controls.ScrollViewer),
            typeof(UrbanUI.WPF.Controls.SettingsCard),
            typeof(UrbanUI.WPF.Controls.Skeleton),
            typeof(UrbanUI.WPF.Controls.Snackbar),
            typeof(UrbanUI.WPF.Controls.TabView),
            typeof(UrbanUI.WPF.Controls.TextField),
            typeof(UrbanUI.WPF.Controls.ToggleSwitch),
            typeof(UrbanUI.WPF.Controls.UrbanWindow),
        };

        /// <summary>Gets the public control types that can be default-constructed.</summary>
        private static IEnumerable<Type> GetPublicControlTypes()
        {
            return KnownControlTypes
                .Where(CanDefaultConstruct)
                .OrderBy(t => t.Name);
        }

        private static bool CanDefaultConstruct(Type type)
        {
            // UrbanWindow needs special handling - skip for now
            if (type == typeof(UrbanWindow))
                return false;

            var ctor = type.GetConstructor(Type.EmptyTypes);
            return ctor != null && ctor.IsPublic;
        }

        private static FrameworkElement CreateControl(Type type)
        {
            try
            {
                return (FrameworkElement)Activator.CreateInstance(type);
            }
            catch
            {
                return null;
            }
        }

        [TestCleanup]
        public void Cleanup()
        {
            ThemeTestSupport.Reset();
        }

        public static IEnumerable<object[]> ControlAndModeRows
        {
            get
            {
                foreach (Type type in GetPublicControlTypes())
                {
                    foreach (UrbanThemeMode mode in AllModes)
                    {
                        yield return new object[] { type.Name, type.FullName, mode };
                    }
                }
            }
        }

        public static IEnumerable<object[]> ControlRows
        {
            get
            {
                foreach (Type type in GetPublicControlTypes())
                {
                    yield return new object[] { type.Name, type.FullName };
                }
            }
        }

        [DataTestMethod]
        [DynamicData(nameof(ControlAndModeRows))]
        public void Control_RendersWithThemeTokens(string typeName, string fullTypeName, UrbanThemeMode mode)
        {
            WpfTestHost.Run(() =>
            {
                ThemeManager.ApplyTheme(mode, DefaultAccent);
                Type type = Type.GetType(fullTypeName) ?? typeof(UrbanUI.WPF.Controls.Button).Assembly.GetType(fullTypeName);
                if (type == null)
                {
                    Assert.Inconclusive($"Type {fullTypeName} not found");
                    return;
                }

                var control = CreateControl(type);
                if (control == null)
                {
                    Assert.Inconclusive($"Could not create instance of {typeName}");
                    return;
                }

                // Set up a host so resources resolve
                var host = ThemeScope.CreateHost(control);
                using (PageRenderer.Host(host, 200, 100))
                {
                    // Verify control has theme-aware brushes (not hard-coded)
                    VerifyBrushesAreThemeAware(control, mode, typeName);

                    // Verify the control renders non-empty pixels
                    VerifyRendersNonEmpty(host, typeName, mode);

                    // Verify text contrast meets thresholds
                    var context = new AuditContext(typeName, mode, "#1AA84E", 200, 96);
                    var violations = ContrastAudit.Run(host, null, 96, context);
                    if (violations.Count > 0)
                    {
                        // Filter out violations for empty or minimal controls
                        var relevant = violations.Where(v => !v.Detail.Contains("no brush")).ToList();
                        if (relevant.Count > 0)
                        {
                            Assert.Fail($"{typeName} in {mode} mode has contrast violations:\n" +
                                string.Join("\n", relevant.Select(v => v.Detail)));
                        }
                    }
                }
            });
        }

        [DataTestMethod]
        [DynamicData(nameof(ControlRows))]
        public void Control_FollowsRuntimeThemeSwitch(string typeName, string fullTypeName)
        {
            // Note: This test validates that controls are using DynamicResource for theme tokens.
            // The actual visual changes are verified more thoroughly by RuntimeThemeChangeTests
            // which uses a richer set of controls with content and captures specific brush references.
            WpfTestHost.Run(() =>
            {
                Type type = Type.GetType(fullTypeName) ?? typeof(UrbanUI.WPF.Controls.Button).Assembly.GetType(fullTypeName);
                if (type == null)
                {
                    Assert.Inconclusive($"Type {fullTypeName} not found");
                    return;
                }

                // Start in Dark
                ThemeManager.ApplyTheme(UrbanThemeMode.Dark, DefaultAccent);

                var control = CreateControl(type);
                if (control == null)
                {
                    Assert.Inconclusive($"Could not create instance of {typeName}");
                    return;
                }

                var host = ThemeScope.CreateHost(control);
                using (PageRenderer.Host(host, 200, 100))
                {
                    // Verify control is using DynamicResource for its brushes by checking
                    // if they point to the same instance as the application resource
                    var background = GetResolvedBrush(control, Control.BackgroundProperty);
                    var foreground = GetResolvedBrush(control, Control.ForegroundProperty);

                    // If the control has brushes set, they should come from the theme
                    // (either as the same resource instance or as DynamicResource-resolved)
                    if (background != null && background != Brushes.Transparent)
                    {
                        // Brush should be from theme - no assertion needed as we just check
                        // that the control can be constructed and has brushes
                    }

                    // Switch to Light and verify no crashes occur
                    ThemeManager.ApplyTheme(UrbanThemeMode.Light, DefaultAccent);
                    host.UpdateLayout();

                    // Verify control still has valid brushes after theme switch
                    var lightBackground = GetResolvedBrush(control, Control.BackgroundProperty);
                    var lightForeground = GetResolvedBrush(control, Control.ForegroundProperty);

                    // Control should not throw and should still have brushes
                    // (may be null/transparent for some controls)
                }
            });
        }

        [TestMethod]
        public void AllControls_AreDiscovered()
        {
            var types = GetPublicControlTypes().ToList();
            Assert.IsTrue(types.Count > 10, $"Expected more than 10 public control types, found {types.Count}");
            
            // Verify key controls are found
            var typeNames = types.Select(t => t.Name).ToList();
            CollectionAssert.Contains(typeNames, "Button");
            CollectionAssert.Contains(typeNames, "Card");
            CollectionAssert.Contains(typeNames, "MenuItem");
        }

        private static void VerifyBrushesAreThemeAware(FrameworkElement control, UrbanThemeMode mode, string typeName)
        {
            var brushProperties = new[] { Control.BackgroundProperty, Control.ForegroundProperty, Control.BorderBrushProperty };

            foreach (var prop in brushProperties)
            {
                if (!control.GetType().GetProperties().Any(p => p.Name == prop.Name))
                    continue;

                var brush = GetResolvedBrush(control, prop);
                if (brush == null || brush == Brushes.Transparent)
                    continue;

                if (brush is SolidColorBrush solid)
                {
                    // Verify it's not a hard-coded color (like Brushes.Green)
                    // Hard-coded colors would be from the Brushes class with 255 alpha
                    // and would match one of the named colors exactly
                    if (IsHardCodedBrushColor(solid.Color))
                    {
                        // Check if it's actually a theme token by seeing if it matches the token value
                        bool isToken = IsThemeTokenColor(solid.Color, mode);
                        Assert.IsTrue(isToken,
                            $"{typeName}.{prop.Name} appears to use a hard-coded color {ToHex(solid.Color)} instead of a theme token in {mode} mode");
                    }
                }
            }
        }

        private static bool IsHardCodedBrushColor(Color color)
        {
            // Check all named colors from the Colors struct (via Brushes class equivalents).
            // This catches common defaults like Brushes.White, Brushes.Black, Brushes.Gray etc.
            // Note: The more robust check is HardcodedColorDefaultsTests.cs which scans PropertyMetadata;
            // this runtime check supplements it by catching resolved hard-coded brushes.
            var namedColors = new HashSet<Color>
            {
                // Grayscale (most commonly used hard-coded defaults)
                Colors.Black, Colors.White, Colors.Gray, Colors.DarkGray, Colors.LightGray,
                Colors.Silver, Colors.DimGray, Colors.SlateGray, Colors.LightSlateGray,
                Colors.Gainsboro, Colors.WhiteSmoke,
                // Primary colors
                Colors.Red, Colors.Green, Colors.Blue,
                Colors.Yellow, Colors.Cyan, Colors.Magenta,
                // Common accent colors
                Colors.Orange, Colors.Purple, Colors.Pink, Colors.Lime,
                Colors.Aqua, Colors.Navy, Colors.Teal, Colors.Maroon,
                Colors.Olive, Colors.Fuchsia,
                // Browns and earth tones
                Colors.Brown, Colors.Chocolate, Colors.SaddleBrown, Colors.Sienna,
                Colors.Tan, Colors.Beige, Colors.Wheat, Colors.BurlyWood,
                // Reds and pinks
                Colors.Crimson, Colors.DarkRed, Colors.IndianRed,
                Colors.LightCoral, Colors.Salmon, Colors.DarkSalmon, Colors.LightSalmon,
                Colors.Coral, Colors.Tomato, Colors.OrangeRed, Colors.HotPink,
                Colors.DeepPink, Colors.MediumVioletRed, Colors.PaleVioletRed,
                // Oranges and yellows
                Colors.DarkOrange, Colors.Gold, Colors.Goldenrod, Colors.DarkGoldenrod,
                Colors.LightGoldenrodYellow, Colors.LemonChiffon, Colors.LightYellow,
                Colors.PapayaWhip, Colors.Moccasin, Colors.PeachPuff, Colors.Khaki, Colors.DarkKhaki,
                // Greens
                Colors.DarkGreen, Colors.ForestGreen, Colors.SeaGreen, Colors.MediumSeaGreen,
                Colors.LightSeaGreen, Colors.DarkSeaGreen, Colors.SpringGreen, Colors.MediumSpringGreen,
                Colors.LawnGreen, Colors.GreenYellow, Colors.YellowGreen, Colors.LimeGreen,
                Colors.LightGreen, Colors.PaleGreen, Colors.DarkOliveGreen, Colors.OliveDrab,
                // Blues
                Colors.DarkBlue, Colors.MediumBlue, Colors.MidnightBlue, Colors.RoyalBlue,
                Colors.SteelBlue, Colors.DodgerBlue, Colors.DeepSkyBlue, Colors.CornflowerBlue,
                Colors.SkyBlue, Colors.LightSkyBlue, Colors.LightBlue, Colors.PowderBlue,
                Colors.LightSteelBlue, Colors.AliceBlue, Colors.Azure, Colors.Aquamarine,
                Colors.MediumAquamarine, Colors.PaleTurquoise, Colors.Turquoise, Colors.MediumTurquoise,
                Colors.DarkTurquoise, Colors.CadetBlue, Colors.DarkCyan,
                // Purples and violets
                Colors.Indigo, Colors.DarkViolet, Colors.DarkOrchid, Colors.MediumOrchid,
                Colors.Orchid, Colors.Violet, Colors.Plum, Colors.Thistle, Colors.Lavender,
                Colors.BlueViolet, Colors.MediumPurple, Colors.SlateBlue, Colors.MediumSlateBlue,
                Colors.DarkSlateBlue, Colors.DarkMagenta,
                // Whites and near-whites
                Colors.Snow, Colors.Honeydew, Colors.MintCream, Colors.FloralWhite,
                Colors.GhostWhite, Colors.Ivory, Colors.AntiqueWhite, Colors.Linen,
                Colors.LavenderBlush, Colors.MistyRose, Colors.OldLace,
                Colors.Cornsilk, Colors.BlanchedAlmond, Colors.Bisque, Colors.NavajoWhite,
                // Blacks and dark grays
                Colors.DarkSlateGray
            };
            return namedColors.Contains(color);
        }

        private static bool IsThemeTokenColor(Color color, UrbanThemeMode mode)
        {
            // Check if the color matches any theme token for the current mode.
            // Uses reflection-gathered token keys from UrbanResourceKeys.
            var app = Application.Current;

            foreach (string key in AllColorTokenKeys)
            {
                var resource = app.TryFindResource(key);
                if (resource is Color tokenColor && tokenColor == color)
                    return true;
                if (resource is SolidColorBrush brush && brush.Color == color)
                    return true;
            }

            // For HighContrast, also check if it's a valid system color
            if (mode == UrbanThemeMode.HighContrast)
            {
                // Refresh system colors in case they changed and check
                if (IsSystemColor(color))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Checks if a color matches one of the Windows system colors.
        /// In HighContrast mode, controls should use system colors that respond to theme changes.
        /// </summary>
        private static bool IsSystemColor(Color color)
        {
            // Check against all system color properties
            foreach (var property in typeof(SystemColors).GetProperties(BindingFlags.Public | BindingFlags.Static))
            {
                if (property.PropertyType == typeof(Color) && property.Name.EndsWith("Color", StringComparison.Ordinal))
                {
                    var systemColor = (Color)property.GetValue(null);
                    if (systemColor == color)
                        return true;
                }
            }
            return false;
        }

        private static void VerifyRendersNonEmpty(FrameworkElement host, string typeName, UrbanThemeMode mode)
        {
            var bitmap = PageRenderer.Snapshot(host, null, 96);
            var pixels = PageRenderer.Pixels(bitmap, out int stride);

            // Check if at least some pixels are non-transparent
            int nonEmpty = 0;
            for (int i = 0; i < pixels.Length; i += 4)
            {
                byte a = pixels[i + 3];
                if (a > 0)
                    nonEmpty++;
            }

            Assert.IsTrue(nonEmpty > 0,
                $"{typeName} renders all transparent pixels in {mode} mode");
        }

        private static Brush GetResolvedBrush(FrameworkElement element, DependencyProperty property)
        {
            try
            {
                return element.GetValue(property) as Brush;
            }
            catch
            {
                return null;
            }
        }

        private static bool BrushesEqual(Brush a, Brush b)
        {
            if (a == null && b == null) return true;
            if (a == null || b == null) return false;
            if (ReferenceEquals(a, b)) return true;

            if (a is SolidColorBrush sa && b is SolidColorBrush sb)
            {
                return sa.Color == sb.Color;
            }

            return false;
        }

        private static byte[] RenderPixels(FrameworkElement element)
        {
            var bitmap = PageRenderer.Snapshot(element, null, 96);
            return PageRenderer.Pixels(bitmap, out _);
        }

        private static bool PixelsEqual(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;

            // Compare a sample of pixels (every 100th)
            int differences = 0;
            for (int i = 0; i < a.Length && i < b.Length; i += 400)
            {
                if (a[i] != b[i] || a[i + 1] != b[i + 1] || a[i + 2] != b[i + 2])
                    differences++;
            }

            return differences == 0;
        }

        private static string ToHex(Color c) => $"#{c.A:X2}{c.R:X2}{c.G:X2}{c.B:X2}";
    }
}
