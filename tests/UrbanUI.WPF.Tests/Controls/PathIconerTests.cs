using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.ControlTests
{
    [TestClass]
    public class PathIconerTests
    {
        [TestMethod]
        public void PathIconer_DefaultsToStrokeMode()
        {
            WpfTestHost.Run(() =>
            {
                var icon = new PathIconer();
                PartAssert.Init(icon);
                
                Assert.IsTrue(icon.UseStroke, "PathIconer should default to UseStroke=True");
                Assert.AreEqual(1.4, icon.StrokeThickness, "Default stroke thickness should be 1.4");
            });
        }

        [TestMethod]
        public void PathIconer_RendersStrokeGeometry()
        {
            WpfTestHost.Run(() =>
            {
                // Use UrbanIcons.Settings which is a line-based icon
                var icon = new PathIconer
                {
                    DataPath = UrbanIcons.Settings,
                    Fill = Brushes.White,
                    UseStroke = true,
                    StrokeThickness = 1.4,
                    Width = 24,
                    Height = 24
                };
                PartAssert.Init(icon);
                WpfTestHost.Layout(icon, 24, 24);

                // Render to bitmap and check it has non-empty pixels
                var bitmap = RenderToBitmap(icon, 24, 24);
                Assert.IsTrue(HasNonTransparentPixels(bitmap), "PathIconer with line geometry should render visible pixels");
            });
        }

        [TestMethod]
        public void PathIconer_FillModeStillWorks()
        {
            WpfTestHost.Run(() =>
            {
                // Create a filled geometry (a simple rectangle)
                var filledGeometry = Geometry.Parse("M0,0 L10,0 L10,10 L0,10 Z");
                var icon = new PathIconer
                {
                    DataPath = filledGeometry,
                    Fill = Brushes.Red,
                    UseStroke = false,
                    Width = 20,
                    Height = 20
                };
                PartAssert.Init(icon);
                WpfTestHost.Layout(icon, 20, 20);

                // Render to bitmap and check it has non-empty pixels
                var bitmap = RenderToBitmap(icon, 20, 20);
                Assert.IsTrue(HasNonTransparentPixels(bitmap), "PathIconer in fill mode should render visible pixels");
            });
        }

        private static RenderTargetBitmap RenderToBitmap(FrameworkElement element, int width, int height)
        {
            var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(element);
            return bitmap;
        }

        private static bool HasNonTransparentPixels(RenderTargetBitmap bitmap)
        {
            var pixels = new byte[bitmap.PixelWidth * bitmap.PixelHeight * 4];
            bitmap.CopyPixels(pixels, bitmap.PixelWidth * 4, 0);
            
            for (int i = 3; i < pixels.Length; i += 4)
            {
                if (pixels[i] > 0) // Alpha channel > 0
                    return true;
            }
            return false;
        }
    }
}
