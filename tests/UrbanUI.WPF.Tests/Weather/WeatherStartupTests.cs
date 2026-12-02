using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Weather;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.Weather
{
    /// <summary>
    /// Tests that the Weather app's MainWindow initializes correctly when the app
    /// starts in a given theme mode (the theme is applied before the window exists).
    /// </summary>
    [TestClass]
    public class WeatherStartupTests
    {
        /// <summary>The Weather app's near-black accent for Light mode.</summary>
        private static readonly Color LightModeAccent = Color.FromRgb(0x1F, 0x1F, 0x1F);
        /// <summary>The Weather app's white accent for Dark/Glass modes.</summary>
        private static readonly Color WhiteAccent = Color.FromRgb(0xFF, 0xFF, 0xFF);

        [TestMethod]
        public void LightModeStartup_BackdropTintOpacityIs085()
        {
            WpfTestHost.Run(() =>
            {
                // Add the converter that App.xaml would add
                if (Application.Current?.Resources["BoolToVisibilityConverter"] == null)
                {
                    Application.Current.Resources.Add("BoolToVisibilityConverter", new BooleanToVisibilityConverter());
                }

                // Apply Light mode BEFORE constructing the window (simulates saved Light mode)
                ThemeManager.ApplyTheme(UrbanThemeMode.Light, LightModeAccent);

                UrbanWindow window = null;
                try
                {
                    window = new MainWindow();
                    
                    // The window should have 0.85 opacity for Light mode so dark text reads
                    Assert.AreEqual(0.85, window.BackdropTintOpacity, 0.001,
                        "Light mode startup should use 0.85 tint opacity");
                }
                finally
                {
                    if (window != null)
                        WpfTestHost.CloseWindow(window);
                }
            });
        }

        [TestMethod]
        public void LightModeStartup_AccentIsNearBlack()
        {
            WpfTestHost.Run(() =>
            {
                // Add the converter that App.xaml would add
                if (Application.Current?.Resources["BoolToVisibilityConverter"] == null)
                {
                    Application.Current.Resources.Add("BoolToVisibilityConverter", new BooleanToVisibilityConverter());
                }

                // Apply Light mode BEFORE constructing the window
                ThemeManager.ApplyTheme(UrbanThemeMode.Light, LightModeAccent);

                UrbanWindow window = null;
                try
                {
                    window = new MainWindow();
                    
                    // The accent should be near-black for visibility on light surfaces
                    var resolvedAccent = (Color)Application.Current.Resources["UrbanUI.Color.Accent"];
                    Assert.AreEqual(LightModeAccent.R, resolvedAccent.R, "Light mode accent red should be 0x1F");
                    Assert.AreEqual(LightModeAccent.G, resolvedAccent.G, "Light mode accent green should be 0x1F");
                    Assert.AreEqual(LightModeAccent.B, resolvedAccent.B, "Light mode accent blue should be 0x1F");
                }
                finally
                {
                    if (window != null)
                        WpfTestHost.CloseWindow(window);
                }
            });
        }

        [TestMethod]
        public void DarkModeStartup_BackdropTintOpacityIs018()
        {
            WpfTestHost.Run(() =>
            {
                // Add the converter that App.xaml would add
                if (Application.Current?.Resources["BoolToVisibilityConverter"] == null)
                {
                    Application.Current.Resources.Add("BoolToVisibilityConverter", new BooleanToVisibilityConverter());
                }

                // Apply Dark mode BEFORE constructing the window
                ThemeManager.ApplyTheme(UrbanThemeMode.Dark, WhiteAccent);

                UrbanWindow window = null;
                try
                {
                    window = new MainWindow();
                    
                    // The window should have 0.18 opacity for Dark mode (translucent)
                    Assert.AreEqual(0.18, window.BackdropTintOpacity, 0.001,
                        "Dark mode startup should use 0.18 tint opacity");
                }
                finally
                {
                    if (window != null)
                        WpfTestHost.CloseWindow(window);
                }
            });
        }

        [TestMethod]
        public void DarkModeStartup_AccentIsWhite()
        {
            WpfTestHost.Run(() =>
            {
                // Add the converter that App.xaml would add
                if (Application.Current?.Resources["BoolToVisibilityConverter"] == null)
                {
                    Application.Current.Resources.Add("BoolToVisibilityConverter", new BooleanToVisibilityConverter());
                }

                // Apply Dark mode BEFORE constructing the window
                ThemeManager.ApplyTheme(UrbanThemeMode.Dark, WhiteAccent);

                UrbanWindow window = null;
                try
                {
                    window = new MainWindow();
                    
                    // The accent should be white for visibility on dark surfaces
                    var resolvedAccent = (Color)Application.Current.Resources["UrbanUI.Color.Accent"];
                    Assert.AreEqual(WhiteAccent.R, resolvedAccent.R, "Dark mode accent red should be 0xFF");
                    Assert.AreEqual(WhiteAccent.G, resolvedAccent.G, "Dark mode accent green should be 0xFF");
                    Assert.AreEqual(WhiteAccent.B, resolvedAccent.B, "Dark mode accent blue should be 0xFF");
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
