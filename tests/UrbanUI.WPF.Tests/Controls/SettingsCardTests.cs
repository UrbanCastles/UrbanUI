using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Input;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class SettingsCardTests
   {
      private sealed class CountingCommand : ICommand
      {
         internal int Executed;
         internal bool Allowed = true;
         public event EventHandler CanExecuteChanged
         {
            add { }
            remove { }
         }
         public bool CanExecute(object parameter) => Allowed;
         public void Execute(object parameter) => Executed++;
      }
      [TestMethod]
      public void DefaultsAreSet()
      {
         WpfTestHost.Run(() =>
         {
            var card = new SettingsCard();
            Assert.IsFalse(card.IsClickEnabled);
            Assert.IsFalse(card.Focusable);
            Assert.IsTrue(card.IsActionIconVisible);
            Assert.IsNotNull(card.ActionIcon);
            Assert.AreEqual(SettingsCardContentAlignment.Right, card.ContentAlignment);
            Assert.AreEqual(476, card.WrapThreshold);
            Assert.IsFalse(card.IsWrapped);
         });
      }
      [TestMethod]
      public void TemplateRendersWithAndWithoutAppResources()
      {
         WpfTestHost.Run(() => PartAssert.HasParts(new SettingsCard { Header = "H", Description = "D", Content = "C" }));
         WpfTestHost.RunWithoutAppResources(() => PartAssert.HasParts(new SettingsCard { Header = "H", IsClickEnabled = true }));
      }
      [TestMethod]
      public void FocusableFollowsIsClickEnabled()
      {
         WpfTestHost.Run(() =>
         {
            var card = new SettingsCard();
            card.IsClickEnabled = true;
            Assert.IsTrue(card.Focusable);
            card.IsClickEnabled = false;
            Assert.IsFalse(card.Focusable);
            card.Focusable = true;
            Assert.IsFalse(card.Focusable);
         });
      }
      [TestMethod]
      public void WrapsBelowTheThresholdWhenAlignedRight()
      {
         WpfTestHost.Run(() =>
         {
            var card = new SettingsCard { Header = "H", Content = "C" };
            PartAssert.Init(card);
            WpfTestHost.Layout(card, 400, 100);
            Assert.IsTrue(card.IsWrapped);
            WpfTestHost.Layout(card, 600, 100);
            Assert.IsFalse(card.IsWrapped);
            card.WrapThreshold = 700;
            Assert.IsTrue(card.IsWrapped);
         });
      }
      [TestMethod]
      public void VerticalAlignmentAlwaysWrapsAndLeftNever()
      {
         WpfTestHost.Run(() =>
         {
            var card = new SettingsCard { Header = "H", Content = "C", ContentAlignment = SettingsCardContentAlignment.Vertical };
            PartAssert.Init(card);
            WpfTestHost.Layout(card, 900, 100);
            Assert.IsTrue(card.IsWrapped);
            card.ContentAlignment = SettingsCardContentAlignment.Left;
            WpfTestHost.Layout(card, 300, 100);
            Assert.IsFalse(card.IsWrapped);
         });
      }
      [TestMethod]
      public void InvokeRaisesClickAndExecutesCommandWhenClickable()
      {
         WpfTestHost.Run(() =>
         {
            var command = new CountingCommand();
            var card = new SettingsCard { IsClickEnabled = true, Command = command };
            int clicks = 0;
            card.Click += (s, e) => clicks++;
            card.Invoke();
            Assert.AreEqual(1, clicks);
            Assert.AreEqual(1, command.Executed);
            command.Allowed = false;
            card.Invoke();
            Assert.AreEqual(2, clicks);
            Assert.AreEqual(1, command.Executed);
         });
      }
      [TestMethod]
      public void InvokeDoesNothingWhenNotClickable()
      {
         WpfTestHost.Run(() =>
         {
            var command = new CountingCommand();
            var card = new SettingsCard { Command = command };
            int clicks = 0;
            card.Click += (s, e) => clicks++;
            card.Invoke();
            Assert.AreEqual(0, clicks);
            Assert.AreEqual(0, command.Executed);
         });
      }
      [TestMethod]
      public void EnterAndSpaceInvokeButOtherKeysDoNot()
      {
         WpfTestHost.Run(() =>
         {
            var card = new SettingsCard { IsClickEnabled = true };
            int clicks = 0;
            card.Click += (s, e) => clicks++;
            Assert.IsTrue(card.HandleKey(Key.Enter, ModifierKeys.None));
            Assert.IsTrue(card.HandleKey(Key.Space, ModifierKeys.None));
            Assert.IsFalse(card.HandleKey(Key.A, ModifierKeys.None));
            Assert.AreEqual(2, clicks);
            card.IsClickEnabled = false;
            Assert.IsFalse(card.HandleKey(Key.Enter, ModifierKeys.None));
         });
      }
      [TestMethod]
      public void AutomationPeerIsButtonWhenClickableAndGroupOtherwise()
      {
         WpfTestHost.Run(() =>
         {
            var card = new SettingsCard { Header = "Wi-Fi" };
            AutomationPeer peer = UIElementAutomationPeer.CreatePeerForElement(card);
            Assert.AreEqual("Wi-Fi", peer.GetName());
            Assert.AreEqual(AutomationControlType.Group, peer.GetAutomationControlType());
            Assert.IsNull(peer.GetPattern(PatternInterface.Invoke));
            card.IsClickEnabled = true;
            Assert.AreEqual(AutomationControlType.Button, peer.GetAutomationControlType());
            Assert.IsNotNull(peer.GetPattern(PatternInterface.Invoke));
         });
      }
   }
}
