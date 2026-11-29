using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Showcase.Pages;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Tests.Visual;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Showcase
{
   /// <summary>The Liquid Glass page, shown in a real window (see <see cref="TestWindow"/>) at 1280 x 800.</summary>
   [TestClass]
   public class LiquidGlassPageTests
   {
      private GlassReaders _readers;
      [TestInitialize]
      public void Initialize()
      {
         WpfTestHost.Run(() => _readers = GlassReaders.Force());
      }
      [TestCleanup]
      public void Cleanup()
      {
         WpfTestHost.Run(() =>
         {
            _readers.Restore();
            Assert.AreEqual(0, GlassEnvironment.RegisteredCount, "A glass on the page stayed registered after its window closed.");
         });
         ThemeTestSupport.Reset();
      }
      [TestMethod]
      public void MovingTheLensKeepsItOnTheStageAndMovesItsBackdrop()
      {
         WpfTestHost.Run(() =>
         {
            ThemeScope.Apply(UrbanThemeMode.Dark, ThemeTestSupport.DefaultAccent, () =>
            {
               var page = new LiquidGlassPage();
               Border host = ThemeScope.CreateHost(page);
               using (TestWindow.Show(host, 1280, 800))
               {
                  LiquidGlass lens = page.Lens;
                  Assert.AreEqual(LiquidGlassRenderMode.Full, lens.ActualMode);
                  var brush = (VisualBrush)((Shape)lens.Template.FindName("PART_Backdrop", lens)).Fill;
                  double before = brush.Viewbox.X;
                  page.MoveLensBy(500, 0);
                  host.UpdateLayout();
                  TestWindow.Pump();
                  AssertInsideStage(page);
                  Assert.IsTrue(brush.Viewbox.X > before, "The backdrop did not follow the lens.");
                  page.MoveLensBy(5000, 5000);
                  host.UpdateLayout();
                  Rect bounds = AssertInsideStage(page);
                  Assert.AreEqual(page.LensLayer.ActualWidth, bounds.Right, 0.5);
                  Assert.AreEqual(page.LensLayer.ActualHeight, bounds.Bottom, 0.5);
                  page.MoveLensBy(-9000, -9000);
                  host.UpdateLayout();
                  bounds = AssertInsideStage(page);
                  Assert.AreEqual(0, bounds.Left, 0.5);
                  Assert.AreEqual(0, bounds.Top, 0.5);
               }
            });
         });
      }
      [TestMethod]
      public void EveryGlassOnThePageHasABackdrop()
      {
         WpfTestHost.Run(() =>
         {
            ThemeScope.Apply(UrbanThemeMode.Light, ThemeTestSupport.DefaultAccent, () =>
            {
               var page = new LiquidGlassPage();
               using (TestWindow.Show(ThemeScope.CreateHost(page), 1280, 800))
               {
                  Assert.AreEqual(LiquidGlassRenderMode.Full, page.Lens.ActualMode);
                  Assert.AreEqual(LiquidGlassRenderMode.Full, page.Dock.ActualMode);
                  Assert.AreEqual(LiquidGlassRenderMode.Full, page.FeedHeader.ActualMode);
                  Assert.AreEqual(24, page.FeedPanel.Children.Count);
               }
            });
         });
      }
      private static Rect AssertInsideStage(LiquidGlassPage page)
      {
         Rect stage = new Rect(page.LensLayer.RenderSize);
         Rect bounds = page.Lens.TransformToAncestor(page.LensLayer).TransformBounds(new Rect(page.Lens.RenderSize));
         Assert.IsTrue(bounds.Left >= stage.Left - 0.5 && bounds.Top >= stage.Top - 0.5 && bounds.Right <= stage.Right + 0.5 && bounds.Bottom <= stage.Bottom + 0.5,
            "The lens " + bounds + " left the stage " + stage + ".");
         return bounds;
      }
   }
}
