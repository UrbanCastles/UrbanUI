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
        public void PathIconer_DefaultsToAutoMode()
        {
            WpfTestHost.Run(() =>
            {
                var icon = new PathIconer();
                PartAssert.Init(icon);
                
                Assert.AreEqual(IconRenderMode.Auto, icon.RenderMode, "PathIconer should default to RenderMode=Auto");
                Assert.AreEqual(1.5, icon.StrokeThickness, "Default stroke thickness should be 1.5");
            });
        }

        [TestMethod]
        public void PathIconer_AutoDetectsLineGeometry()
        {
            WpfTestHost.Run(() =>
            {
                // UrbanIcons.Settings is a line-based icon (has open figures or negligible area)
                var icon = new PathIconer
                {
                    DataPath = UrbanIcons.Settings,
                    RenderMode = IconRenderMode.Auto
                };
                PartAssert.Init(icon);
                
                Assert.IsTrue(icon.EffectiveUseStroke, "Settings icon should auto-detect as stroke-based");
            });
        }

        [TestMethod]
        public void PathIconer_AutoDetectsFilledGeometry()
        {
            WpfTestHost.Run(() =>
            {
                // A filled rectangle has significant area
                var filledGeometry = Geometry.Parse("M0,0 L100,0 L100,100 L0,100 Z");
                var icon = new PathIconer
                {
                    DataPath = filledGeometry,
                    RenderMode = IconRenderMode.Auto
                };
                PartAssert.Init(icon);
                
                Assert.IsFalse(icon.EffectiveUseStroke, "Filled rectangle should auto-detect as fill-based");
            });
        }

        [TestMethod]
        public void PathIconer_CaptionIconsUseFill()
        {
            WpfTestHost.Run(() =>
            {
                // The caption button icons (minimize, maximize, close) are filled geometries
                // These are the same paths used in UrbanWindow.xaml
                var minimizeIcon = Geometry.Parse("M2048 819v205H0V819h2048z");
                var maximizeIcon = Geometry.Parse("M3 3v10h10V3H3zm9 9H4V4h8v8z");
                var closeIcon = Geometry.Parse("m1169 1024l879 879l-145 145l-879-879l-879 879L0 1903l879-879L0 145L145 0l879 879L1903 0l145 145l-879 879z");
                
                foreach (var geometry in new[] { minimizeIcon, maximizeIcon, closeIcon })
                {
                    var icon = new PathIconer
                    {
                        DataPath = geometry,
                        RenderMode = IconRenderMode.Auto
                    };
                    PartAssert.Init(icon);
                    
                    Assert.IsFalse(icon.EffectiveUseStroke, $"Caption icon should auto-detect as fill-based (area={geometry.GetArea()})");
                }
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
                    RenderMode = IconRenderMode.Auto,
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
                    RenderMode = IconRenderMode.Fill,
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

        [TestMethod]
        public void PathIconer_ExplicitStrokeModeWorks()
        {
            WpfTestHost.Run(() =>
            {
                // Force stroke mode on a filled geometry
                var filledGeometry = Geometry.Parse("M0,0 L10,0 L10,10 L0,10 Z");
                var icon = new PathIconer
                {
                    DataPath = filledGeometry,
                    Fill = Brushes.Red,
                    RenderMode = IconRenderMode.Stroke,
                    Width = 20,
                    Height = 20
                };
                PartAssert.Init(icon);
                
                Assert.IsTrue(icon.EffectiveUseStroke, "Explicit Stroke mode should override auto-detection");
            });
        }

        [TestMethod]
        public void PathIconer_ExplicitFillModeWorks()
        {
            WpfTestHost.Run(() =>
            {
                // Force fill mode on a line-based geometry
                var icon = new PathIconer
                {
                    DataPath = UrbanIcons.Settings,
                    Fill = Brushes.Red,
                    RenderMode = IconRenderMode.Fill,
                    Width = 20,
                    Height = 20
                };
                PartAssert.Init(icon);
                
                Assert.IsFalse(icon.EffectiveUseStroke, "Explicit Fill mode should override auto-detection");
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
