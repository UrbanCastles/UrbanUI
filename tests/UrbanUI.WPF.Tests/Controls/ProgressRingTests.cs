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
   public class ProgressRingTests
   {
      [TestMethod]
      public void DefaultsAreSet()
      {
         WpfTestHost.Run(() =>
         {
            var ring = new ProgressRing();
            Assert.IsTrue(ring.IsIndeterminate);
            Assert.IsTrue(ring.IsActive);
            Assert.AreEqual(4, ring.RingThickness);
            Assert.AreEqual(32, ring.Width);
            Assert.AreEqual(32, ring.Height);
            Assert.AreEqual(0, ring.Minimum);
            Assert.AreEqual(100, ring.Maximum);
            Assert.IsFalse(ring.Focusable);
            Assert.ThrowsException<ArgumentException>(() => ring.RingThickness = -1);
         });
      }
      [TestMethod]
      public void TemplateHasPartsWithAndWithoutAppResources()
      {
         WpfTestHost.Run(() => PartAssert.HasParts(new ProgressRing(), "PART_Arc"));
         WpfTestHost.RunWithoutAppResources(() => PartAssert.HasParts(new ProgressRing(), "PART_Arc"));
      }
      [TestMethod]
      public void DeterminateArcFollowsValue()
      {
         WpfTestHost.Run(() =>
         {
            var ring = new ProgressRing { IsIndeterminate = false };
            PartAssert.HasParts(ring, "PART_Arc");
            var arc = (System.Windows.Shapes.Path)ring.Template.FindName("PART_Arc", ring);
            Assert.IsTrue(arc.Data.IsEmpty());
            ring.Value = 50;
            Assert.IsInstanceOfType(arc.Data, typeof(PathGeometry));
            ring.Value = 100;
            Assert.IsInstanceOfType(arc.Data, typeof(EllipseGeometry));
            ring.Value = 0;
            Assert.IsTrue(arc.Data.IsEmpty());
         });
      }
      [TestMethod]
      public void IndeterminateDrawsQuarterArc()
      {
         WpfTestHost.Run(() =>
         {
            var ring = new ProgressRing();
            PartAssert.HasParts(ring, "PART_Arc");
            var arc = (System.Windows.Shapes.Path)ring.Template.FindName("PART_Arc", ring);
            Assert.IsInstanceOfType(arc.Data, typeof(PathGeometry));
         });
      }
      [TestMethod]
      public void InactiveRingIsCollapsed()
      {
         WpfTestHost.Run(() =>
         {
            var ring = PartAssert.Init(new ProgressRing { IsActive = false });
            WpfTestHost.Layout(ring, 400, 300);
            Assert.AreEqual(Visibility.Collapsed, ring.Visibility);
            ring.IsActive = true;
            Assert.AreEqual(Visibility.Visible, ring.Visibility);
         });
      }
      [TestMethod]
      public void AutomationPeerIsReadOnlyProgressBar()
      {
         WpfTestHost.Run(() =>
         {
            var peer = UIElementAutomationPeer.CreatePeerForElement(new ProgressRing { IsIndeterminate = false, Value = 25 });
            Assert.AreEqual(AutomationControlType.ProgressBar, peer.GetAutomationControlType());
            var provider = (System.Windows.Automation.Provider.IRangeValueProvider)peer.GetPattern(PatternInterface.RangeValue);
            Assert.IsTrue(provider.IsReadOnly);
            Assert.AreEqual(25, provider.Value);
            Assert.ThrowsException<InvalidOperationException>(() => provider.SetValue(5));
         });
      }
   }
}
