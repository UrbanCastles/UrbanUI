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
   public class BadgeTests
   {
      [TestMethod]
      public void FormatValueCoversEdges()
      {
         Assert.AreEqual("0", Badge.FormatValue(0, 99));
         Assert.AreEqual("5", Badge.FormatValue(5, 99));
         Assert.AreEqual("99", Badge.FormatValue(99, 99));
         Assert.AreEqual("99+", Badge.FormatValue(100, 99));
         Assert.AreEqual("0", Badge.FormatValue(-3, 99));
      }
      [TestMethod]
      public void DefaultsAndDisplayRules()
      {
         WpfTestHost.Run(() =>
         {
            var badge = new Badge();
            Assert.IsTrue(badge.IsDot);
            Assert.AreEqual(string.Empty, badge.DisplayText);
            Assert.IsFalse(badge.Focusable);
            badge.Value = 5;
            Assert.IsFalse(badge.IsDot);
            Assert.AreEqual("5", badge.DisplayText);
            badge.MaxValue = 3;
            Assert.AreEqual("3+", badge.DisplayText);
            badge.Text = "New";
            Assert.AreEqual("New", badge.DisplayText);
            badge.Text = null;
            badge.Value = null;
            Assert.IsTrue(badge.IsDot);
            badge.MaxValue = 0;
            Assert.AreEqual(1, badge.MaxValue);
         });
      }
      [TestMethod]
      public void TemplateAppliesWithAndWithoutAppResources()
      {
         WpfTestHost.Run(() => PartAssert.HasParts(new Badge { Value = 7, Appearance = BadgeAppearance.Danger }));
         WpfTestHost.RunWithoutAppResources(() => PartAssert.HasParts(new Badge()));
      }
      [TestMethod]
      public void AutomationPeerNamesDotAndText()
      {
         WpfTestHost.Run(() =>
         {
            var dot = UIElementAutomationPeer.CreatePeerForElement(new Badge());
            Assert.AreEqual("\u2022", dot.GetName());
            Assert.AreEqual(AutomationControlType.Text, dot.GetAutomationControlType());
            Assert.IsFalse(dot.IsKeyboardFocusable());
            var counted = UIElementAutomationPeer.CreatePeerForElement(new Badge { Value = 12 });
            Assert.AreEqual("12", counted.GetName());
         });
      }
   }
}
