using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.ControlTests
{
    /// <summary>
    /// Tests that library defaults provide good visibility in Light mode.
    /// </summary>
    [TestClass]
    public class LightModeDefaultsTests
    {
        [TestMethod]
        public void ControlStroke_IsVisibleOnWhiteSurface_InLightMode()
        {
            WpfTestHost.Run(() =>
            {
                ThemeManager.ApplyTheme(UrbanThemeMode.Light);

                var controlStroke = (Color)System.Windows.Application.Current.Resources["UrbanUI.Color.Control.Stroke"];
                var controlFill = (Color)System.Windows.Application.Current.Resources["UrbanUI.Color.Control.Fill"];

                // Control.Stroke should have enough contrast against Control.Fill (white)
                // to be visible as a border
                var ratio = ColorMath.ContrastRatio(controlStroke, controlFill);

                // We want at least 1.5:1 so the border is noticeable (this is for decorative borders,
                // not text, so the threshold is lower than WCAG AA)
                Assert.IsTrue(ratio >= 1.5,
                    $"Control.Stroke ({ToHex(controlStroke)}) on Control.Fill ({ToHex(controlFill)}) has contrast {ratio:F2}, expected >= 1.5 for visible borders");
            });
        }

        [TestMethod]
        public void ControlStroke_InLightMode_IsNotTooLight()
        {
            WpfTestHost.Run(() =>
            {
                ThemeManager.ApplyTheme(UrbanThemeMode.Light);

                var controlStroke = (Color)System.Windows.Application.Current.Resources["UrbanUI.Color.Control.Stroke"];

                // The stroke should be darker than the too-light #E0E0E0 (224)
                // Current value is #BFBFBF (191)
                var brightness = (controlStroke.R + controlStroke.G + controlStroke.B) / 3.0;
                Assert.IsTrue(brightness <= 200,
                    $"Control.Stroke ({ToHex(controlStroke)}) average brightness is {brightness:F0}, expected <= 200 for visibility");
            });
        }

        [TestMethod]
        public void ControlStroke_InDarkMode_UnchangedFromOriginal()
        {
            WpfTestHost.Run(() =>
            {
                ThemeManager.ApplyTheme(UrbanThemeMode.Dark);

                var controlStroke = (Color)System.Windows.Application.Current.Resources["UrbanUI.Color.Control.Stroke"];

                // Dark mode Control.Stroke should still be #3B3B3B
                Assert.AreEqual(0x3B, controlStroke.R, "Dark mode Control.Stroke.R unchanged");
                Assert.AreEqual(0x3B, controlStroke.G, "Dark mode Control.Stroke.G unchanged");
                Assert.AreEqual(0x3B, controlStroke.B, "Dark mode Control.Stroke.B unchanged");
            });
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
