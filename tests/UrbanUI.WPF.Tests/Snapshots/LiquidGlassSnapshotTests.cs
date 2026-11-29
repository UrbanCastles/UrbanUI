using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Showcase.Controls;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Tests.Visual;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Snapshots
{
   /// <summary>
   /// Pixel tests of the glass, rendered in-process with RenderTargetBitmap. Each case renders a text-free 400 x 200 scene alone
   /// and again with a 200 x 100 glass at (100, 50) on a sibling canvas, then compares the two. Each scene is shown in a
   /// real window (see <see cref="TestWindow"/>) and its own content is rendered.
   /// </summary>
   [TestClass]
   [TestCategory("Snapshot")]
   public class LiquidGlassSnapshotTests
   {
      private const int SceneWidth = 400;
      private const int SceneHeight = 200;
      private GlassReaders _readers;
      public TestContext TestContext { get; set; }
      private sealed class Rendered
      {
         internal byte[] Bare;
         internal byte[] Composite;
         internal int Stride;
         internal LiquidGlassRenderMode Mode;
      }
      [TestInitialize]
      public void Initialize()
      {
         WpfTestHost.Run(() => _readers = GlassReaders.Force());
      }
      [TestCleanup]
      public void Cleanup()
      {
         WpfTestHost.Run(() => _readers.Restore());
         ThemeTestSupport.Reset();
      }
      [TestMethod]
      public void RefractionBendsTheSideStripsAndKeepsTheCenter()
      {
         WpfTestHost.Run(() =>
         {
            Rendered rendered = Render(Checkerboard(6), glass =>
            {
               glass.BlurRadius = 0;
               glass.RefractionDepth = 12;
               glass.BezelWidth = 24;
            });
            Assert.AreEqual(LiquidGlassRenderMode.Full, rendered.Mode);
            int changed = 0;
            int total = 0;
            for (int y = 74; y < 126; y++)
            {
               for (int x = 100; x < 300; x++)
               {
                  if (x >= 124 && x < 276)
                  {
                     continue;
                  }
                  total++;
                  if (MaxDifference(rendered, x, y) > 24)
                  {
                     changed++;
                  }
               }
            }
            double fraction = changed / (double)total;
            TestContext.WriteLine("Changed side-strip pixels: " + changed + " of " + total + " (" + fraction.ToString("P1") + ").");
            Assert.IsTrue(fraction >= 0.2, "Only " + fraction.ToString("P1") + " of the side-strip pixels changed.");
            Assert.IsTrue(MaxDifference(rendered, 200, 100) <= 3, "The center pixel moved.");
         });
      }
      [TestMethod]
      public void PixelOutsideARoundedCornerShowsTheScene()
      {
         WpfTestHost.Run(() =>
         {
            Rendered rendered = Render(Checkerboard(6), glass =>
            {
               glass.BlurRadius = 8;
               glass.RefractionDepth = 12;
               glass.BezelWidth = 24;
            });
            Assert.AreEqual(LiquidGlassRenderMode.Full, rendered.Mode);
            Assert.IsTrue(MaxDifference(rendered, 101, 51) <= 3, "The corner pixel is covered by the glass.");
         });
      }
      [TestMethod]
      public void BlurFlattensFineStripes()
      {
         WpfTestHost.Run(() =>
         {
            Rendered rendered = Render(Stripes(4), glass =>
            {
               glass.BlurRadius = 8;
               glass.RefractionDepth = 0;
            });
            Assert.AreEqual(LiquidGlassRenderMode.Frosted, rendered.Mode);
            double bare = RedVariance(rendered.Bare, rendered.Stride, 180, 220, 90, 110);
            double blurred = RedVariance(rendered.Composite, rendered.Stride, 180, 220, 90, 110);
            TestContext.WriteLine("Red variance: bare " + bare.ToString("F1") + ", blurred " + blurred.ToString("F1") + ".");
            Assert.IsTrue(bare > 0);
            Assert.IsTrue(blurred <= 0.25 * bare, "The blur kept " + (blurred / bare).ToString("P1") + " of the variance.");
         });
      }
      [TestMethod]
      public void HighContrastPaintsTheLayerSurface()
      {
         WpfTestHost.Run(() =>
         {
            GlassEnvironment.HighContrastReader = () => true;
            Rendered rendered = Render(Checkerboard(6), glass => { });
            Assert.AreEqual(LiquidGlassRenderMode.Solid, rendered.Mode);
            var expected = (Color)Application.Current.FindResource(UrbanResourceKeys.SurfaceLayerColor);
            int i = 100 * rendered.Stride + 200 * 4;
            byte[] p = rendered.Composite;
            Assert.IsTrue(Math.Abs(p[i] - expected.B) <= 1 && Math.Abs(p[i + 1] - expected.G) <= 1 && Math.Abs(p[i + 2] - expected.R) <= 1,
               "The center is not the Surface.Layer color " + expected + ".");
         });
      }
      [DataTestMethod]
      [DataRow(UrbanThemeMode.Dark, "liquid-glass-dark")]
      [DataRow(UrbanThemeMode.Light, "liquid-glass-light")]
      public void StyledGlassOverTheSkyline(UrbanThemeMode mode, string name)
      {
         WpfTestHost.Run(() =>
         {
            ThemeScope.Apply(mode, ThemeTestSupport.DefaultAccent, () =>
            {
               var skyline = new SkylineView();
               var title = new TextBlock { Text = "Liquid glass", HorizontalAlignment = HorizontalAlignment.Center };
               title.SetResourceReference(FrameworkElement.StyleProperty, UrbanResourceKeys.TextSubtitle);
               var caption = new TextBlock { Text = "Blur, refraction and a light rim", HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 0) };
               caption.SetResourceReference(FrameworkElement.StyleProperty, UrbanResourceKeys.TextBody);
               var content = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
               content.Children.Add(title);
               content.Children.Add(caption);
               var glass = new LiquidGlass
               {
                  BackdropSource = skyline,
                  Width = 360,
                  Height = 160,
                  CornerRadius = new CornerRadius(40),
                  BlurRadius = 10,
                  RefractionDepth = 16,
                  BezelWidth = 30,
                  Content = content
               };
               var overlay = new Canvas();
               Canvas.SetLeft(glass, 140);
               Canvas.SetTop(glass, 60);
               overlay.Children.Add(glass);
               var root = new Grid();
               root.Children.Add(skyline);
               root.Children.Add(overlay);
               using (TestWindow.Show(root, 640, 300))
               {
                  SnapshotWriter.Save(root, name, TestContext, 640, 300);
                  Assert.AreEqual(LiquidGlassRenderMode.Full, glass.ActualMode);
               }
            });
         });
      }
      private static Rendered Render(BitmapSource scene, Action<LiquidGlass> configure)
      {
         var image = new Image { Source = scene, Stretch = Stretch.None, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
         var glass = new LiquidGlass
         {
            Width = 200,
            Height = 100,
            CornerRadius = new CornerRadius(20),
            BorderThickness = new Thickness(0),
            TintOpacity = 0,
            RimIntensity = 0,
            BackdropSource = image
         };
         configure(glass);
         Canvas.SetLeft(glass, 100);
         Canvas.SetTop(glass, 50);
         var overlay = new Canvas();
         overlay.Children.Add(glass);
         var root = new Grid();
         root.Children.Add(image);
         root.Children.Add(overlay);
         using (TestWindow.Show(root, SceneWidth, SceneHeight))
         {
            var rendered = new Rendered { Mode = glass.ActualMode, Stride = SceneWidth * 4 };
            rendered.Bare = Pixels(image);
            rendered.Composite = Pixels(root);
            return rendered;
         }
      }
      private static byte[] Pixels(System.Windows.Media.Visual visual)
      {
         var bitmap = new RenderTargetBitmap(SceneWidth, SceneHeight, 96, 96, PixelFormats.Pbgra32);
         bitmap.Render(visual);
         bitmap.Freeze();
         var pixels = new byte[SceneWidth * 4 * SceneHeight];
         bitmap.CopyPixels(pixels, SceneWidth * 4, 0);
         return pixels;
      }
      private static int MaxDifference(Rendered rendered, int x, int y)
      {
         int i = y * rendered.Stride + x * 4;
         int max = 0;
         for (int c = 0; c < 3; c++)
         {
            max = Math.Max(max, Math.Abs(rendered.Bare[i + c] - rendered.Composite[i + c]));
         }
         return max;
      }
      private static double RedVariance(byte[] pixels, int stride, int x0, int x1, int y0, int y1)
      {
         double sum = 0;
         double squares = 0;
         int count = 0;
         for (int y = y0; y < y1; y++)
         {
            for (int x = x0; x < x1; x++)
            {
               double red = pixels[y * stride + x * 4 + 2];
               sum += red;
               squares += red * red;
               count++;
            }
         }
         double mean = sum / count;
         return squares / count - mean * mean;
      }
      private static BitmapSource Checkerboard(int cell)
      {
         return Scene((x, y) => ((x / cell) + (y / cell)) % 2 == 0 ? (byte)0 : (byte)255);
      }
      private static BitmapSource Stripes(int width)
      {
         return Scene((x, y) => (x / width) % 2 == 0 ? (byte)0 : (byte)255);
      }
      private static BitmapSource Scene(Func<int, int, byte> value)
      {
         int stride = SceneWidth * 4;
         var pixels = new byte[stride * SceneHeight];
         for (int y = 0; y < SceneHeight; y++)
         {
            for (int x = 0; x < SceneWidth; x++)
            {
               byte v = value(x, y);
               int i = y * stride + x * 4;
               pixels[i] = v;
               pixels[i + 1] = v;
               pixels[i + 2] = v;
               pixels[i + 3] = 255;
            }
         }
         BitmapSource bitmap = BitmapSource.Create(SceneWidth, SceneHeight, 96, 96, PixelFormats.Bgra32, null, pixels, stride);
         bitmap.Freeze();
         return bitmap;
      }
   }
}
