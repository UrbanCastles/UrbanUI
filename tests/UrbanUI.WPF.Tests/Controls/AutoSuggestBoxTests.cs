using System;
using System.Collections.Generic;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Input;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class AutoSuggestBoxTests
   {
      private static readonly string[] Parts = { "PART_TextBox", "PART_Popup", "PART_SuggestionsList", "PART_QueryButton" };
      private static AutoSuggestBox Create(params string[] items)
      {
         var box = new AutoSuggestBox { ItemsSource = new List<string>(items) };
         PartAssert.HasParts(box, Parts);
         return box;
      }
      [TestMethod]
      public void DefaultsAreSet()
      {
         WpfTestHost.Run(() =>
         {
            var box = new AutoSuggestBox();
            Assert.AreEqual(string.Empty, box.Text);
            Assert.IsFalse(box.IsSuggestionListOpen);
            Assert.IsTrue(box.UpdateTextOnSelect);
            Assert.AreEqual(320, box.MaxSuggestionListHeight);
            Assert.IsNotNull(box.QueryIcon);
         });
      }
      [TestMethod]
      public void TemplateHasPartsWithAndWithoutAppResources()
      {
         WpfTestHost.Run(() => Create("a"));
         WpfTestHost.RunWithoutAppResources(() => Create("a"));
      }
      [TestMethod]
      public void ListOpensOnlyForFocusedUserInputWithItems()
      {
         WpfTestHost.Run(() =>
         {
            AutoSuggestBox box = Create("alpha", "beta");
            box.NotifyTextBoxTextChanged("a", false);
            Assert.IsFalse(box.IsSuggestionListOpen);
            box.NotifyTextBoxTextChanged("al", true);
            Assert.IsTrue(box.IsSuggestionListOpen);
            box.ItemsSource = new List<string>();
            Assert.IsFalse(box.IsSuggestionListOpen);
            box.ItemsSource = new List<string> { "alpha" };
            Assert.IsTrue(box.IsSuggestionListOpen);
         });
      }
      [TestMethod]
      public void ProgrammaticTextChangeClosesTheList()
      {
         WpfTestHost.Run(() =>
         {
            AutoSuggestBox box = Create("alpha");
            box.NotifyTextBoxTextChanged("a", true);
            Assert.IsTrue(box.IsSuggestionListOpen);
            box.Text = "something else";
            Assert.IsFalse(box.IsSuggestionListOpen);
         });
      }
      [TestMethod]
      public void FocusLossClosesTheList()
      {
         WpfTestHost.Run(() =>
         {
            AutoSuggestBox box = Create("alpha");
            box.NotifyTextBoxTextChanged("a", true);
            box.NotifyTextBoxFocus(false);
            Assert.IsFalse(box.IsSuggestionListOpen);
            box.NotifyTextBoxFocus(true);
            Assert.IsTrue(box.IsSuggestionListOpen);
         });
      }
      [TestMethod]
      public void TextChangedReportsTheReason()
      {
         WpfTestHost.Run(() =>
         {
            AutoSuggestBox box = Create("alpha");
            var reasons = new List<AutoSuggestionBoxTextChangeReason>();
            box.TextChanged += (s, e) => reasons.Add(e.Reason);
            box.NotifyTextBoxTextChanged("a", true);
            box.Text = "b";
            CollectionAssert.AreEqual(
               new[] { AutoSuggestionBoxTextChangeReason.UserInput, AutoSuggestionBoxTextChangeReason.ProgrammaticChange },
               reasons);
         });
      }
      [TestMethod]
      public void DownAndUpMoveHighlightAndWrap()
      {
         WpfTestHost.Run(() =>
         {
            AutoSuggestBox box = Create("a", "b", "c");
            Assert.IsTrue(box.HandleKey(Key.Down, ModifierKeys.None));
            Assert.IsTrue(box.IsSuggestionListOpen);
            Assert.AreEqual(0, box.HighlightedIndex);
            box.HandleKey(Key.Down, ModifierKeys.None);
            box.HandleKey(Key.Down, ModifierKeys.None);
            Assert.AreEqual(2, box.HighlightedIndex);
            box.HandleKey(Key.Down, ModifierKeys.None);
            Assert.AreEqual(0, box.HighlightedIndex);
            box.HandleKey(Key.Up, ModifierKeys.None);
            Assert.AreEqual(2, box.HighlightedIndex);
         });
      }
      [TestMethod]
      public void DownWithoutItemsIsNotHandled()
      {
         WpfTestHost.Run(() =>
         {
            AutoSuggestBox box = Create();
            Assert.IsFalse(box.HandleKey(Key.Down, ModifierKeys.None));
         });
      }
      [TestMethod]
      public void EnterSubmitsHighlightedSuggestion()
      {
         WpfTestHost.Run(() =>
         {
            AutoSuggestBox box = Create("alpha", "beta");
            AutoSuggestBoxQuerySubmittedEventArgs submitted = null;
            object chosen = null;
            box.QuerySubmitted += (s, e) => submitted = e;
            box.SuggestionChosen += (s, e) => chosen = e.SelectedItem;
            box.HandleKey(Key.Down, ModifierKeys.None);
            box.HandleKey(Key.Down, ModifierKeys.None);
            Assert.IsTrue(box.HandleKey(Key.Enter, ModifierKeys.None));
            Assert.AreEqual("beta", chosen);
            Assert.IsNotNull(submitted);
            Assert.AreEqual("beta", submitted.ChosenSuggestion);
            Assert.AreEqual("beta", submitted.QueryText);
            Assert.AreEqual("beta", box.Text);
            Assert.IsFalse(box.IsSuggestionListOpen);
         });
      }
      [TestMethod]
      public void EnterWithoutHighlightSubmitsTextWithNullSuggestion()
      {
         WpfTestHost.Run(() =>
         {
            AutoSuggestBox box = Create("alpha");
            box.Text = "typed";
            AutoSuggestBoxQuerySubmittedEventArgs submitted = null;
            box.QuerySubmitted += (s, e) => submitted = e;
            Assert.IsTrue(box.HandleKey(Key.Enter, ModifierKeys.None));
            Assert.AreEqual("typed", submitted.QueryText);
            Assert.IsNull(submitted.ChosenSuggestion);
         });
      }
      [TestMethod]
      public void EscapeIsHandledOnlyWhenTheListWasOpen()
      {
         WpfTestHost.Run(() =>
         {
            AutoSuggestBox box = Create("alpha");
            Assert.IsFalse(box.HandleKey(Key.Escape, ModifierKeys.None));
            box.NotifyTextBoxTextChanged("a", true);
            Assert.IsTrue(box.HandleKey(Key.Escape, ModifierKeys.None));
            Assert.IsFalse(box.IsSuggestionListOpen);
         });
      }
      [TestMethod]
      public void ChoosingWithUpdateTextOnSelectOffKeepsText()
      {
         WpfTestHost.Run(() =>
         {
            AutoSuggestBox box = Create("alpha");
            box.UpdateTextOnSelect = false;
            box.Text = "al";
            box.ChooseSuggestion("alpha");
            Assert.AreEqual("al", box.Text);
         });
      }
      [TestMethod]
      public void DisplayMemberPathProvidesChosenText()
      {
         WpfTestHost.Run(() =>
         {
            var box = new AutoSuggestBox { DisplayMemberPath = "Length" };
            PartAssert.HasParts(box, Parts);
            box.ChooseSuggestion("abcd");
            Assert.AreEqual("4", box.Text);
         });
      }
      [TestMethod]
      public void AutomationPeerIsNamedFromPlaceholder()
      {
         WpfTestHost.Run(() =>
         {
            var peer = UIElementAutomationPeer.CreatePeerForElement(new AutoSuggestBox { PlaceholderText = "Search settings" });
            Assert.AreEqual("Search settings", peer.GetName());
            Assert.AreEqual(AutomationControlType.Group, peer.GetAutomationControlType());
            Assert.AreEqual("AutoSuggestBox", peer.GetClassName());
         });
      }
   }
}
