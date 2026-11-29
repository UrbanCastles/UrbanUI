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
   public class InfoBarTests
   {
      [TestMethod]
      public void DefaultsAreSet()
      {
         WpfTestHost.Run(() =>
         {
            var bar = new InfoBar();
            Assert.IsTrue(bar.IsOpen);
            Assert.IsTrue(bar.IsClosable);
            Assert.IsTrue(bar.IsIconVisible);
            Assert.AreEqual(InfoBarSeverity.Informational, bar.Severity);
         });
      }
      [TestMethod]
      public void TemplateHasPartsWithAndWithoutAppResources()
      {
         WpfTestHost.Run(() => PartAssert.HasParts(new InfoBar { Title = "T", Message = "M" }, "PART_CloseButton"));
         WpfTestHost.RunWithoutAppResources(() => PartAssert.HasParts(new InfoBar { Severity = InfoBarSeverity.Error }, "PART_CloseButton"));
      }
      [TestMethod]
      public void CancelledProgrammaticCloseKeepsBarOpen()
      {
         WpfTestHost.Run(() =>
         {
            var bar = new InfoBar();
            int closed = 0;
            InfoBarCloseReason reason = InfoBarCloseReason.CloseButton;
            bar.Closing += (s, e) =>
            {
               reason = e.Reason;
               e.Cancel = true;
            };
            bar.Closed += (s, e) => closed++;
            bar.IsOpen = false;
            Assert.IsTrue(bar.IsOpen);
            Assert.AreEqual(0, closed);
            Assert.AreEqual(InfoBarCloseReason.Programmatic, reason);
            Assert.AreEqual(Visibility.Visible, bar.Visibility);
         });
      }
      [TestMethod]
      public void ProgrammaticCloseRaisesClosedAndCollapses()
      {
         WpfTestHost.Run(() =>
         {
            var bar = new InfoBar();
            InfoBarCloseReason? reason = null;
            bar.Closed += (s, e) => reason = e.Reason;
            bar.IsOpen = false;
            Assert.IsFalse(bar.IsOpen);
            Assert.AreEqual(InfoBarCloseReason.Programmatic, reason);
            Assert.AreEqual(Visibility.Collapsed, bar.Visibility);
            bar.IsOpen = true;
            Assert.AreEqual(Visibility.Visible, bar.Visibility);
         });
      }
      [TestMethod]
      public void CloseButtonPathRaisesClosingThenClosed()
      {
         WpfTestHost.Run(() =>
         {
            var bar = new InfoBar();
            int closing = 0;
            InfoBarCloseReason? reason = null;
            bar.Closing += (s, e) => { closing++; Assert.AreEqual(InfoBarCloseReason.CloseButton, e.Reason); };
            bar.Closed += (s, e) => reason = e.Reason;
            bar.RequestClose();
            Assert.AreEqual(1, closing);
            Assert.IsFalse(bar.IsOpen);
            Assert.AreEqual(InfoBarCloseReason.CloseButton, reason);
         });
      }
      [TestMethod]
      public void CancelledCloseButtonKeepsBarOpen()
      {
         WpfTestHost.Run(() =>
         {
            var bar = new InfoBar();
            bar.Closing += (s, e) => e.Cancel = true;
            bar.RequestClose();
            Assert.IsTrue(bar.IsOpen);
         });
      }
      [TestMethod]
      public void AutomationPeerNamesTitleAndMessage()
      {
         WpfTestHost.Run(() =>
         {
            var peer = UIElementAutomationPeer.CreatePeerForElement(new InfoBar { Title = "Saved", Message = "All changes stored" });
            Assert.AreEqual("Saved: All changes stored", peer.GetName());
            Assert.AreEqual(AutomationControlType.StatusBar, peer.GetAutomationControlType());
         });
      }
   }
}
