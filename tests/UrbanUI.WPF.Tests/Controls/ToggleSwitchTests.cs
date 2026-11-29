using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class ToggleSwitchTests
   {
      [TestMethod]
      public void DefaultsAndThreeStateCoercion()
      {
         WpfTestHost.Run(() =>
         {
            var toggle = new ToggleSwitch { IsThreeState = true };
            Assert.IsFalse(toggle.IsThreeState);
            Assert.AreEqual(false, toggle.IsChecked ?? false);
            Assert.IsNull(toggle.Header);
            Assert.AreEqual("Off", toggle.StateContent);
         });
      }
      [TestMethod]
      public void TemplateHasPartsWithAndWithoutAppResources()
      {
         WpfTestHost.Run(() => PartAssert.HasParts(new ToggleSwitch(), "PART_Track", "PART_Knob"));
         WpfTestHost.RunWithoutAppResources(() => PartAssert.HasParts(new ToggleSwitch(), "PART_Track", "PART_Knob"));
      }
      [TestMethod]
      public void EnterTogglesAndOtherKeysAreIgnored()
      {
         WpfTestHost.Run(() =>
         {
            var toggle = new ToggleSwitch();
            Assert.IsTrue(toggle.HandleKey(Key.Enter, ModifierKeys.None));
            Assert.AreEqual(true, toggle.IsChecked);
            Assert.IsTrue(toggle.HandleKey(Key.Enter, ModifierKeys.None));
            Assert.AreEqual(false, toggle.IsChecked);
            Assert.IsFalse(toggle.HandleKey(Key.A, ModifierKeys.None));
         });
      }
      [TestMethod]
      public void KnobMovesAndStateContentFollows()
      {
         WpfTestHost.Run(() =>
         {
            var toggle = new ToggleSwitch { OnContent = "Enabled" };
            PartAssert.HasParts(toggle, "PART_Knob");
            var knob = (FrameworkElement)toggle.Template.FindName("PART_Knob", toggle);
            var transform = (TranslateTransform)knob.RenderTransform;
            Assert.AreEqual(0, transform.X);
            toggle.IsChecked = true;
            Assert.AreEqual(20, transform.X);
            Assert.AreEqual("Enabled", toggle.StateContent);
            toggle.IsChecked = false;
            Assert.AreEqual(0, transform.X);
            Assert.AreEqual("Off", toggle.StateContent);
         });
      }
      [TestMethod]
      public void AutomationPeerUsesHeaderAsName()
      {
         WpfTestHost.Run(() =>
         {
            var peer = UIElementAutomationPeer.CreatePeerForElement(new ToggleSwitch { Header = "Wi-Fi" });
            Assert.AreEqual("Wi-Fi", peer.GetName());
            Assert.AreEqual("ToggleSwitch", peer.GetClassName());
         });
      }
   }
}
