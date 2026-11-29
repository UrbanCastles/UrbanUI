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
   public class TextFieldTests
   {
      internal sealed class FocusedTextField : TextField
      {
         internal override bool IsFocusWithinField => true;
      }
      [TestMethod]
      public void DefaultsAreSet()
      {
         WpfTestHost.Run(() =>
         {
            var field = new TextField();
            Assert.IsTrue(field.IsClearButtonEnabled);
            Assert.IsFalse(field.HasError);
            Assert.AreEqual(new CornerRadius(4), field.CornerRadius);
         });
      }
      [TestMethod]
      public void TemplateHasPartsWithAndWithoutAppResources()
      {
         WpfTestHost.Run(() => PartAssert.HasParts(new TextField(), "PART_ContentHost", "PART_ClearButton"));
         WpfTestHost.RunWithoutAppResources(() => PartAssert.HasParts(new TextField(), "PART_ContentHost", "PART_ClearButton"));
      }
      [TestMethod]
      public void EscapeClearsOnlyWhenClearButtonIsVisible()
      {
         WpfTestHost.Run(() =>
         {
            var field = new FocusedTextField { Text = "hello" };
            PartAssert.HasParts(field, "PART_ClearButton");
            var button = (UIElement)field.Template.FindName("PART_ClearButton", field);
            Assert.AreEqual(Visibility.Visible, button.Visibility);
            Assert.IsTrue(field.HandleKey(Key.Escape, ModifierKeys.None));
            Assert.AreEqual(string.Empty, field.Text);
            Assert.AreEqual(Visibility.Collapsed, button.Visibility);
            Assert.IsFalse(field.HandleKey(Key.Escape, ModifierKeys.None));
            Assert.IsFalse(field.HandleKey(Key.A, ModifierKeys.None));
         });
      }
      [TestMethod]
      public void EscapeDoesNothingWithoutFocusOrWhenDisabledByOptions()
      {
         WpfTestHost.Run(() =>
         {
            var field = new TextField { Text = "hello" };
            Assert.IsFalse(field.HandleKey(Key.Escape, ModifierKeys.None));
            Assert.AreEqual("hello", field.Text);
            var focused = new FocusedTextField { Text = "x", IsClearButtonEnabled = false };
            Assert.IsFalse(focused.HandleKey(Key.Escape, ModifierKeys.None));
            focused.IsClearButtonEnabled = true;
            focused.AcceptsReturn = true;
            Assert.IsFalse(focused.HandleKey(Key.Escape, ModifierKeys.None));
            focused.AcceptsReturn = false;
            focused.IsReadOnly = true;
            Assert.IsFalse(focused.HandleKey(Key.Escape, ModifierKeys.None));
         });
      }
      [TestMethod]
      public void ErrorTextSetsHasErrorAndDisplayText()
      {
         WpfTestHost.Run(() =>
         {
            var field = new TextField();
            field.ErrorText = "Required";
            Assert.IsTrue(field.HasError);
            Assert.AreEqual("Required", field.DisplayErrorText);
            field.ErrorText = null;
            Assert.IsFalse(field.HasError);
            Assert.AreEqual(string.Empty, field.DisplayErrorText);
         });
      }
      [TestMethod]
      public void AutomationPeerFallsBackToHeaderAndPlaceholder()
      {
         WpfTestHost.Run(() =>
         {
            var peer = UIElementAutomationPeer.CreatePeerForElement(new TextField { Header = "Name", PlaceholderText = "Type a name" });
            Assert.AreEqual("Name", peer.GetName());
            Assert.AreEqual("Type a name", peer.GetHelpText());
            Assert.AreEqual(AutomationControlType.Edit, peer.GetAutomationControlType());
         });
      }
   }
}
