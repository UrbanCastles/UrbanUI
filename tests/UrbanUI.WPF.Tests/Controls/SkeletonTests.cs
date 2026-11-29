using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class SkeletonTests
   {
      [TestMethod]
      public void DefaultsAreSet()
      {
         WpfTestHost.Run(() =>
         {
            var skeleton = new Skeleton();
            Assert.IsTrue(skeleton.IsActive);
            Assert.AreEqual(SkeletonShape.Rectangle, skeleton.Shape);
            Assert.IsFalse(skeleton.Focusable);
         });
      }
      [TestMethod]
      public void TemplateHasPartsWithAndWithoutAppResources()
      {
         WpfTestHost.Run(() => PartAssert.HasParts(new Skeleton(), "PART_Fill"));
         WpfTestHost.RunWithoutAppResources(() => PartAssert.HasParts(new Skeleton(), "PART_Fill"));
      }
      [TestMethod]
      public void ShimmerBrushIsPerInstanceAndNotFrozen()
      {
         WpfTestHost.Run(() =>
         {
            var first = new Skeleton();
            var second = new Skeleton();
            PartAssert.HasParts(first, "PART_Fill");
            PartAssert.HasParts(second, "PART_Fill");
            var brushA = ((Border)first.Template.FindName("PART_Fill", first)).Background as LinearGradientBrush;
            var brushB = ((Border)second.Template.FindName("PART_Fill", second)).Background as LinearGradientBrush;
            Assert.IsNotNull(brushA);
            Assert.IsNotNull(brushB);
            Assert.AreNotSame(brushA, brushB);
            Assert.IsFalse(brushA.IsFrozen);
            Assert.AreEqual(3, brushA.GradientStops.Count);
         });
      }
      [TestMethod]
      public void ShapesSetCornerRadiusAndHeight()
      {
         WpfTestHost.Run(() =>
         {
            var circle = new Skeleton { Shape = SkeletonShape.Circle, Width = 40, Height = 40 };
            PartAssert.HasParts(circle, "PART_Fill");
            var fill = (Border)circle.Template.FindName("PART_Fill", circle);
            Assert.AreEqual(20, fill.CornerRadius.TopLeft, 1e-9);
            circle.Shape = SkeletonShape.Rectangle;
            Assert.AreEqual(4, fill.CornerRadius.TopLeft, 1e-9);
            var line = PartAssert.Init(new Skeleton { Shape = SkeletonShape.TextLine });
            WpfTestHost.Layout(line, 400, 300);
            Assert.AreEqual(12, line.ActualHeight, 1e-9);
         });
      }
      [TestMethod]
      public void AutomationPeerIsNamedLoadingAndNotFocusable()
      {
         WpfTestHost.Run(() =>
         {
            var peer = UIElementAutomationPeer.CreatePeerForElement(new Skeleton());
            Assert.AreEqual("Loading", peer.GetName());
            Assert.IsFalse(peer.IsKeyboardFocusable());
         });
      }
   }
}
