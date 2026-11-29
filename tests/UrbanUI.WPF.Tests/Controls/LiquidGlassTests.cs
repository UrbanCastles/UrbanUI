using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.ControlTests
{
   /// <summary>Control tests of <see cref="LiquidGlass"/>. Scenes are shown in a real window (see <see cref="TestWindow"/>).</summary>
   [TestClass]
   public class LiquidGlassTests
   {
      private static readonly string[] PartNames =
      {
         "PART_Root", "PART_HitArea", "PART_BackdropHost", "PART_Refraction", "PART_BackdropClip", "PART_Backdrop", "PART_Tint", "PART_Solid", "PART_Rim"
      };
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
            Assert.AreEqual(0, GlassEnvironment.RegisteredCount, "A glass stayed registered after its window closed.");
         });
      }
      private sealed class Scene : IDisposable
      {
         internal TestWindow Host;
         internal Grid Root;
         internal Canvas Overlay;
         internal Rectangle Source;
         internal LiquidGlass Glass;
         public void Dispose()
         {
            Host.Dispose();
         }
      }
      /// <summary>Shows a 400 x 200 root with a source rectangle and, on a sibling canvas, a 120 x 80 glass at (40, 30).</summary>
      private static Scene ShowScene(Action<LiquidGlass> configure = null)
      {
         var source = new Rectangle { Fill = Brushes.SteelBlue };
         var glass = new LiquidGlass { Width = 120, Height = 80, BackdropSource = source };
         configure?.Invoke(glass);
         Canvas.SetLeft(glass, 40);
         Canvas.SetTop(glass, 30);
         var overlay = new Canvas();
         overlay.Children.Add(glass);
         var root = new Grid();
         root.Children.Add(source);
         root.Children.Add(overlay);
         return new Scene { Host = TestWindow.Show(root, 400, 200), Root = root, Overlay = overlay, Source = source, Glass = glass };
      }
      private static T Part<T>(LiquidGlass glass, string name) where T : class
      {
         var part = glass.Template.FindName(name, glass) as T;
         Assert.IsNotNull(part, "missing " + name);
         return part;
      }
      [TestMethod]
      public void DefaultsComeFromTheDesignAndTheTokens()
      {
         WpfTestHost.Run(() =>
         {
            var glass = new LiquidGlass();
            using (TestWindow.Show(glass, 200, 100))
            {
               Assert.AreEqual(12, glass.BlurRadius, 1e-9);
               Assert.AreEqual(10, glass.RefractionDepth, 1e-9);
               Assert.AreEqual(16, glass.BezelWidth, 1e-9);
               Assert.AreEqual(0.6, glass.RimIntensity, 1e-9);
               Assert.AreEqual(1, glass.TintOpacity, 1e-9);
               Assert.IsNull(glass.BackdropSource);
               Assert.AreSame(glass.FindResource(UrbanResourceKeys.GlassTintBrush), glass.Tint);
               Assert.AreSame(glass.FindResource(UrbanResourceKeys.GlassStrokeBrush), glass.BorderBrush);
               Assert.AreEqual(new CornerRadius(16), glass.CornerRadius);
               Assert.AreEqual(glass.FindResource(UrbanResourceKeys.CornerRadiusGlass), glass.CornerRadius);
               Assert.IsFalse(glass.Focusable);
               Assert.IsFalse(glass.IsTabStop);
            }
         });
      }
      [TestMethod]
      public void OutOfRangeValuesAreClamped()
      {
         WpfTestHost.Run(() =>
         {
            var glass = new LiquidGlass { BlurRadius = 100, RefractionDepth = 99, BezelWidth = 500, RimIntensity = 2, TintOpacity = 3 };
            Assert.AreEqual(64, glass.BlurRadius, 1e-9);
            Assert.AreEqual(64, glass.RefractionDepth, 1e-9);
            Assert.AreEqual(128, glass.BezelWidth, 1e-9);
            Assert.AreEqual(1, glass.RimIntensity, 1e-9);
            Assert.AreEqual(1, glass.TintOpacity, 1e-9);
            glass.BlurRadius = -4;
            glass.RefractionDepth = -1;
            glass.BezelWidth = -1;
            glass.RimIntensity = -1;
            glass.TintOpacity = -0.5;
            Assert.AreEqual(0, glass.BlurRadius, 1e-9);
            Assert.AreEqual(0, glass.RefractionDepth, 1e-9);
            Assert.AreEqual(0, glass.BezelWidth, 1e-9);
            Assert.AreEqual(0, glass.RimIntensity, 1e-9);
            Assert.AreEqual(0, glass.TintOpacity, 1e-9);
         });
      }
      [TestMethod]
      public void NonFiniteValuesAndNegativeCornersAreRejected()
      {
         WpfTestHost.Run(() =>
         {
            var glass = new LiquidGlass();
            Assert.ThrowsException<ArgumentException>(() => glass.BlurRadius = double.NaN);
            Assert.ThrowsException<ArgumentException>(() => glass.RefractionDepth = double.PositiveInfinity);
            Assert.ThrowsException<ArgumentException>(() => glass.BezelWidth = double.NegativeInfinity);
            Assert.ThrowsException<ArgumentException>(() => glass.RimIntensity = double.NaN);
            Assert.ThrowsException<ArgumentException>(() => glass.TintOpacity = double.PositiveInfinity);
            Assert.ThrowsException<ArgumentException>(() => glass.CornerRadius = new CornerRadius(-1));
            Assert.ThrowsException<ArgumentException>(() => glass.CornerRadius = new CornerRadius(0, double.NaN, 0, 0));
            Assert.ThrowsException<ArgumentException>(() => glass.CornerRadius = new CornerRadius(0, 0, double.PositiveInfinity, 0));
            Assert.AreEqual(12, glass.BlurRadius, 1e-9);
         });
      }
      [TestMethod]
      public void TemplateHasAllNineParts()
      {
         WpfTestHost.Run(() => PartAssert.HasParts(new LiquidGlass(), PartNames));
      }
      [TestMethod]
      public void ParsesFromXamlUnderTheUrbanNamespace()
      {
         WpfTestHost.Run(() =>
         {
            object parsed = XamlReader.Parse("<urban:LiquidGlass xmlns:urban=\"https://github.com/UrbanCastles/UrbanUI\" BlurRadius=\"8\" CornerRadius=\"4,8,12,16\" RimIntensity=\"0.3\"/>");
            var glass = parsed as LiquidGlass;
            Assert.IsNotNull(glass);
            Assert.AreEqual(8, glass.BlurRadius, 1e-9);
            Assert.AreEqual(0.3, glass.RimIntensity, 1e-9);
            Assert.AreEqual(new CornerRadius(4, 8, 12, 16), glass.CornerRadius);
         });
      }
      [TestMethod]
      public void NoSourceGivesFlatWithoutABrush()
      {
         WpfTestHost.Run(() =>
         {
            using (Scene scene = ShowScene(glass => glass.BackdropSource = null))
            {
               Assert.AreEqual(LiquidGlassRenderMode.Flat, scene.Glass.ActualMode);
               Assert.IsNull(Part<Shape>(scene.Glass, "PART_Backdrop").Fill);
               Assert.AreEqual(Visibility.Collapsed, Part<UIElement>(scene.Glass, "PART_BackdropHost").Visibility);
               Assert.AreEqual(Visibility.Visible, Part<UIElement>(scene.Glass, "PART_Tint").Visibility);
               Assert.IsFalse(scene.Glass.IsTrackingLayout);
            }
         });
      }
      [TestMethod]
      public void SiblingSourceGivesFullWithBlurAndShader()
      {
         WpfTestHost.Run(() =>
         {
            using (Scene scene = ShowScene())
            {
               LiquidGlass glass = scene.Glass;
               Assert.AreEqual(LiquidGlassRenderMode.Full, glass.ActualMode);
               var backdrop = Part<Shape>(glass, "PART_Backdrop");
               var brush = backdrop.Fill as VisualBrush;
               Assert.IsNotNull(brush);
               Assert.AreSame(scene.Source, brush.Visual);
               Assert.AreEqual(BrushMappingMode.Absolute, brush.ViewboxUnits);
               Assert.IsFalse(brush.IsFrozen);
               var blur = backdrop.Effect as BlurEffect;
               Assert.IsNotNull(blur);
               Assert.AreEqual(12, blur.Radius, 1e-9);
               Assert.AreEqual(KernelType.Gaussian, blur.KernelType);
               Assert.IsInstanceOfType(Part<UIElement>(glass, "PART_Refraction").Effect, typeof(LiquidGlassEffect));
               Assert.AreEqual(new Thickness(-14), Part<FrameworkElement>(glass, "PART_Refraction").Margin);
               Assert.IsNotNull(Part<UIElement>(glass, "PART_BackdropHost").Clip);
               Assert.IsTrue(glass.IsTrackingLayout);
               glass.BlurRadius = 20;
               Assert.AreEqual(20, blur.Radius, 1e-9);
               Assert.AreEqual(new Thickness(-22), Part<FrameworkElement>(glass, "PART_Refraction").Margin);
            }
         });
      }
      [TestMethod]
      public void ZeroBlurRemovesTheBlurPass()
      {
         WpfTestHost.Run(() =>
         {
            using (Scene scene = ShowScene(glass => glass.BlurRadius = 0))
            {
               var backdrop = Part<Shape>(scene.Glass, "PART_Backdrop");
               Assert.AreEqual(LiquidGlassRenderMode.Full, scene.Glass.ActualMode);
               Assert.IsNotNull(backdrop.Fill);
               Assert.IsNull(backdrop.Effect);
               scene.Glass.BlurRadius = 6;
               Assert.IsInstanceOfType(backdrop.Effect, typeof(BlurEffect));
            }
         });
      }
      [TestMethod]
      public void NoRefractionAndNoRimGiveFrosted()
      {
         WpfTestHost.Run(() =>
         {
            using (Scene scene = ShowScene(glass =>
            {
               glass.RefractionDepth = 0;
               glass.RimIntensity = 0;
            }))
            {
               Assert.AreEqual(LiquidGlassRenderMode.Frosted, scene.Glass.ActualMode);
               Assert.IsNotNull(Part<Shape>(scene.Glass, "PART_Backdrop").Fill);
               Assert.IsNull(Part<UIElement>(scene.Glass, "PART_Refraction").Effect);
               scene.Glass.RimIntensity = 0.5;
               Assert.AreEqual(LiquidGlassRenderMode.Full, scene.Glass.ActualMode);
               Assert.IsInstanceOfType(Part<UIElement>(scene.Glass, "PART_Refraction").Effect, typeof(LiquidGlassEffect));
            }
         });
      }
      [TestMethod]
      public void HighContrastGivesSolidWithOnlyTheSolidPart()
      {
         WpfTestHost.Run(() =>
         {
            GlassEnvironment.HighContrastReader = () => true;
            using (Scene scene = ShowScene())
            {
               LiquidGlass glass = scene.Glass;
               Assert.AreEqual(LiquidGlassRenderMode.Solid, glass.ActualMode);
               Assert.AreEqual(Visibility.Visible, Part<UIElement>(glass, "PART_Solid").Visibility);
               Assert.AreEqual(Visibility.Collapsed, Part<UIElement>(glass, "PART_BackdropHost").Visibility);
               Assert.AreEqual(Visibility.Collapsed, Part<UIElement>(glass, "PART_Tint").Visibility);
               Assert.AreEqual(Visibility.Collapsed, Part<UIElement>(glass, "PART_Rim").Visibility);
               Assert.IsNull(Part<Shape>(glass, "PART_Backdrop").Fill);
               Assert.IsFalse(glass.IsTrackingLayout);
            }
         });
      }
      [TestMethod]
      public void TransparencyOffGivesSolidAndSoftwareGivesFlat()
      {
         WpfTestHost.Run(() =>
         {
            GlassEnvironment.TransparencyReader = () => false;
            using (Scene scene = ShowScene())
            {
               Assert.AreEqual(LiquidGlassRenderMode.Solid, scene.Glass.ActualMode);
            }
            GlassEnvironment.TransparencyReader = () => true;
            GlassEnvironment.SoftwareRenderingReader = () => true;
            using (Scene scene = ShowScene())
            {
               Assert.AreEqual(LiquidGlassRenderMode.Flat, scene.Glass.ActualMode);
               Assert.IsNull(Part<Shape>(scene.Glass, "PART_Backdrop").Fill);
            }
         });
      }
      [TestMethod]
      public void AncestorSourceGivesFlatAndWarnsOnce()
      {
         WpfTestHost.Run(() =>
         {
            using (var capture = new TraceCapture())
            {
               var glass = new LiquidGlass { Width = 120, Height = 80 };
               var root = new Grid();
               root.Children.Add(glass);
               glass.BackdropSource = root;
               using (TestWindow.Show(root, 400, 200))
               {
                  glass.RefreshMode();
                  glass.RefreshMode();
                  Assert.AreEqual(LiquidGlassRenderMode.Flat, glass.ActualMode);
                  Assert.IsNull(Part<Shape>(glass, "PART_Backdrop").Fill);
                  int warnings = capture.Events.Count(e => e.Type == TraceEventType.Warning && e.Message.Contains("LiquidGlass.Source"));
                  Assert.AreEqual(1, warnings);
               }
            }
         });
      }
      [TestMethod]
      public void SelfAndDescendantSourcesGiveFlat()
      {
         WpfTestHost.Run(() =>
         {
            var self = new LiquidGlass { Width = 120, Height = 80 };
            self.BackdropSource = self;
            using (TestWindow.Show(self, 120, 80))
            {
               Assert.AreEqual(LiquidGlassRenderMode.Flat, self.ActualMode);
            }
            var inner = new Border();
            var parent = new LiquidGlass { Width = 120, Height = 80, Content = inner, BackdropSource = inner };
            using (TestWindow.Show(parent, 120, 80))
            {
               Assert.AreEqual(LiquidGlassRenderMode.Flat, parent.ActualMode);
               Assert.IsNull(Part<Shape>(parent, "PART_Backdrop").Fill);
            }
         });
      }
      [TestMethod]
      public void WaitsForASourceThatJoinsTheTreeLater()
      {
         WpfTestHost.Run(() =>
         {
            var source = new Rectangle { Fill = Brushes.SteelBlue };
            using (Scene scene = ShowScene(glass => glass.BackdropSource = source))
            {
               Assert.AreEqual(LiquidGlassRenderMode.Flat, scene.Glass.ActualMode);
               Assert.IsTrue(scene.Glass.IsTrackingLayout);
               scene.Root.Children.Insert(0, source);
               scene.Root.UpdateLayout();
               TestWindow.Pump();
               Assert.AreEqual(LiquidGlassRenderMode.Full, scene.Glass.ActualMode);
               Assert.IsNotNull(Part<Shape>(scene.Glass, "PART_Backdrop").Fill);
            }
         });
      }
      [TestMethod]
      public void ViewboxFollowsALayoutMoveAndIdlePassesDoNothing()
      {
         WpfTestHost.Run(() =>
         {
            using (Scene scene = ShowScene())
            {
               LiquidGlass glass = scene.Glass;
               var brush = (VisualBrush)Part<Shape>(glass, "PART_Backdrop").Fill;
               double pad = LiquidGlassLayout.Padding(glass.BlurRadius);
               AssertRect(new Rect(40 - pad, 30 - pad, 120 + 2 * pad, 80 + 2 * pad), brush.Viewbox);
               Canvas.SetLeft(glass, 150);
               Canvas.SetTop(glass, 60);
               scene.Root.UpdateLayout();
               TestWindow.Pump();
               AssertRect(new Rect(150 - pad, 60 - pad, 120 + 2 * pad, 80 + 2 * pad), brush.Viewbox);
               int count = glass.ViewboxUpdateCount;
               scene.Root.UpdateLayout();
               scene.Root.InvalidateArrange();
               scene.Root.UpdateLayout();
               TestWindow.Pump();
               Assert.AreEqual(count, glass.ViewboxUpdateCount);
            }
         });
      }
      [TestMethod]
      public void UnloadDropsTheBrushAndStopsTracking()
      {
         WpfTestHost.Run(() =>
         {
            using (Scene scene = ShowScene())
            {
               LiquidGlass glass = scene.Glass;
               var backdrop = Part<Shape>(glass, "PART_Backdrop");
               var brush = (VisualBrush)backdrop.Fill;
               Assert.IsNotNull(brush.Visual);
               if (scene.Host.IsHeaded)
               {
                  // The real path: the shown glass loaded and registered, and leaving the tree raises Unloaded.
                  Assert.AreEqual(1, GlassEnvironment.RegisteredCount);
                  scene.Overlay.Children.Remove(glass);
                  scene.Root.UpdateLayout();
                  TestWindow.Pump();
               }
               else
               {
                  glass.OnHostLoaded();
                  glass.OnHostUnloaded();
               }
               Assert.IsNull(backdrop.Fill);
               Assert.IsNull(brush.Visual);
               Assert.IsNull(backdrop.Effect);
               Assert.IsNull(Part<UIElement>(glass, "PART_Refraction").Effect);
               Assert.IsFalse(glass.IsTrackingLayout);
               Assert.AreEqual(0, GlassEnvironment.RegisteredCount);
               int count = glass.ViewboxUpdateCount;
               Canvas.SetLeft(glass, 200);
               scene.Root.UpdateLayout();
               glass.BlurRadius = 4;
               scene.Root.UpdateLayout();
               TestWindow.Pump();
               Assert.AreEqual(count, glass.ViewboxUpdateCount);
               Assert.IsNull(backdrop.Fill);
            }
         });
      }
      [TestMethod]
      public void HiddenGlassHoldsNoBrushUntilShownAgain()
      {
         WpfTestHost.Run(() =>
         {
            using (Scene scene = ShowScene())
            {
               if (!scene.Host.IsHeaded)
               {
                  Assert.Inconclusive("Visibility changes only reach a loaded glass in a shown window. " + TestWindow.HeadlessVariable + " is set.");
               }
               LiquidGlass glass = scene.Glass;
               var backdrop = Part<Shape>(glass, "PART_Backdrop");
               Assert.IsNotNull(backdrop.Fill);
               glass.Visibility = Visibility.Collapsed;
               TestWindow.Pump();
               Assert.IsNull(backdrop.Fill);
               Assert.IsFalse(glass.IsTrackingLayout);
               glass.Visibility = Visibility.Visible;
               scene.Root.UpdateLayout();
               TestWindow.Pump();
               Assert.AreEqual(LiquidGlassRenderMode.Full, glass.ActualMode);
               Assert.IsNotNull(backdrop.Fill);
               Assert.IsTrue(glass.IsTrackingLayout);
            }
         });
      }
      private static void AssertRect(Rect expected, Rect actual)
      {
         Assert.IsTrue(LiquidGlassLayout.NearlyEqual(expected, actual, 0.01), "expected " + expected + ", got " + actual);
      }
   }
}
