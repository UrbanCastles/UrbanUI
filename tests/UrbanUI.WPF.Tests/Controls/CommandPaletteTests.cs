using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class CommandPaletteTests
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
      private static CommandPalette Create(params string[] titles)
      {
         var items = new List<CommandPaletteItem>();
         foreach (string title in titles)
         {
            items.Add(new CommandPaletteItem { Title = title });
         }
         var palette = new CommandPalette { ItemsSource = items };
         PartAssert.HasParts(palette, "PART_Popup", "PART_SearchBox", "PART_ResultsList");
         return palette;
      }
      private static string[] Titles(CommandPalette palette)
      {
         var titles = new List<string>();
         foreach (CommandPaletteItem item in palette.Results)
         {
            titles.Add(item.Title);
         }
         return titles.ToArray();
      }
      [TestMethod]
      public void DefaultsAreSet()
      {
         WpfTestHost.Run(() =>
         {
            var palette = new CommandPalette();
            Assert.IsFalse(palette.IsOpen);
            Assert.AreEqual(50, palette.MaxResults);
            Assert.AreEqual(string.Empty, palette.QueryText);
            Assert.IsNotNull(palette.Results);
            Assert.AreEqual(0, palette.Results.Count);
         });
      }
      [TestMethod]
      public void TemplateHasPartsWithAndWithoutAppResources()
      {
         WpfTestHost.Run(() => Create("A"));
         WpfTestHost.RunWithoutAppResources(() => Create("A"));
      }
      [TestMethod]
      public void PlaceholderDefaultsToTheSearchString()
      {
         WpfTestHost.Run(() =>
         {
            CommandPalette palette = Create("A");
            Assert.AreEqual("Search", palette.PlaceholderText);
         });
      }
      [TestMethod]
      public void MaxResultsIsCoercedToOneToFiveHundred()
      {
         WpfTestHost.Run(() =>
         {
            var palette = new CommandPalette { MaxResults = 0 };
            Assert.AreEqual(1, palette.MaxResults);
            palette.MaxResults = 9999;
            Assert.AreEqual(500, palette.MaxResults);
            palette.MaxResults = 25;
            Assert.AreEqual(25, palette.MaxResults);
         });
      }
      [TestMethod]
      public void EmptyQueryListsItemsInSourceOrderUpToMaxResults()
      {
         WpfTestHost.Run(() =>
         {
            CommandPalette palette = Create("C", "A", "B", "D");
            CollectionAssert.AreEqual(new[] { "C", "A", "B", "D" }, Titles(palette));
            palette.MaxResults = 2;
            CollectionAssert.AreEqual(new[] { "C", "A" }, Titles(palette));
         });
      }
      [TestMethod]
      public void QueryFiltersAndOrdersByScore()
      {
         WpfTestHost.Run(() =>
         {
            CommandPalette palette = Create("InfoBar Severity Overview", "Snackbar", "NavigationView");
            palette.SetQuery("nv");
            CollectionAssert.AreEqual(new[] { "NavigationView", "InfoBar Severity Overview" }, Titles(palette));
            Assert.AreEqual("nv", palette.QueryText);
            palette.SetQuery("zzz");
            Assert.AreEqual(0, palette.Results.Count);
         });
      }
      [TestMethod]
      public void KeywordsAreMatchedToo()
      {
         WpfTestHost.Run(() =>
         {
            var items = new List<CommandPaletteItem>
            {
               new CommandPaletteItem { Title = "Appearance", Keywords = "dark light theme" },
               new CommandPaletteItem { Title = "About" }
            };
            var palette = new CommandPalette { ItemsSource = items };
            palette.SetQuery("theme");
            CollectionAssert.AreEqual(new[] { "Appearance" }, Titles(palette));
         });
      }
      [TestMethod]
      public void EqualScoresKeepSourceOrder()
      {
         WpfTestHost.Run(() =>
         {
            CommandPalette palette = Create("Open B", "Open A", "Open C");
            palette.SetQuery("open");
            CollectionAssert.AreEqual(new[] { "Open B", "Open A", "Open C" }, Titles(palette));
         });
      }
      [TestMethod]
      public void ResultsFollowCollectionChanges()
      {
         WpfTestHost.Run(() =>
         {
            var items = new System.Collections.ObjectModel.ObservableCollection<CommandPaletteItem>();
            var palette = new CommandPalette { ItemsSource = items };
            Assert.AreEqual(0, palette.Results.Count);
            items.Add(new CommandPaletteItem { Title = "One" });
            Assert.AreEqual(1, palette.Results.Count);
         });
      }
      [TestMethod]
      public void OpeningClearsTheQuerySavesFocusAndClosingRestoresIt()
      {
         WpfTestHost.Run(() =>
         {
            CommandPalette palette = Create("Alpha", "Beta");
            var previous = new Border();
            IInputElement restored = null;
            palette.GetFocusedElement = () => previous;
            palette.RestoreFocus = element => restored = element;
            palette.SetQuery("alp");
            palette.IsOpen = true;
            Assert.AreEqual(string.Empty, palette.QueryText);
            Assert.AreEqual(2, palette.Results.Count);
            Assert.AreSame(previous, palette.SavedFocus);
            Assert.AreEqual(string.Empty, palette.SearchBox.Text);
            palette.IsOpen = false;
            Assert.AreSame(previous, restored);
            Assert.IsNull(palette.SavedFocus);
         });
      }
      [TestMethod]
      public void DownAndUpWrapAroundTheResults()
      {
         WpfTestHost.Run(() =>
         {
            CommandPalette palette = Create("A", "B", "C");
            Assert.AreEqual(0, palette.HighlightedIndex);
            palette.HandleKey(Key.Down, ModifierKeys.None);
            palette.HandleKey(Key.Down, ModifierKeys.None);
            Assert.AreEqual(2, palette.HighlightedIndex);
            palette.HandleKey(Key.Down, ModifierKeys.None);
            Assert.AreEqual(0, palette.HighlightedIndex);
            palette.HandleKey(Key.Up, ModifierKeys.None);
            Assert.AreEqual(2, palette.HighlightedIndex);
         });
      }
      [TestMethod]
      public void PageKeysMoveByEightAndClamp()
      {
         WpfTestHost.Run(() =>
         {
            var titles = new string[20];
            for (int i = 0; i < titles.Length; i++)
            {
               titles[i] = "Item " + i;
            }
            CommandPalette palette = Create(titles);
            palette.HandleKey(Key.PageDown, ModifierKeys.None);
            Assert.AreEqual(8, palette.HighlightedIndex);
            palette.HandleKey(Key.PageDown, ModifierKeys.None);
            palette.HandleKey(Key.PageDown, ModifierKeys.None);
            Assert.AreEqual(19, palette.HighlightedIndex);
            palette.HandleKey(Key.PageUp, ModifierKeys.None);
            Assert.AreEqual(11, palette.HighlightedIndex);
            palette.HandleKey(Key.PageUp, ModifierKeys.None);
            palette.HandleKey(Key.PageUp, ModifierKeys.None);
            Assert.AreEqual(0, palette.HighlightedIndex);
         });
      }
      [TestMethod]
      public void EnterInvokesTheHighlightedItemAndClosesTheCommandRunsWhenAllowed()
      {
         WpfTestHost.Run(() =>
         {
            var command = new CountingCommand();
            var items = new List<CommandPaletteItem>
            {
               new CommandPaletteItem { Title = "First" },
               new CommandPaletteItem { Title = "Second", Command = command }
            };
            var palette = new CommandPalette { ItemsSource = items };
            PartAssert.HasParts(palette, "PART_Popup");
            palette.IsOpen = true;
            var invoked = new List<CommandPaletteItem>();
            palette.ItemInvoked += (s, e) => invoked.Add(e.Item);
            palette.HandleKey(Key.Down, ModifierKeys.None);
            Assert.IsTrue(palette.HandleKey(Key.Enter, ModifierKeys.None));
            Assert.AreEqual(1, invoked.Count);
            Assert.AreSame(items[1], invoked[0]);
            Assert.AreEqual(1, command.Executed);
            Assert.IsFalse(palette.IsOpen);
         });
      }
      [TestMethod]
      public void CommandIsNotExecutedWhenItCannotExecute()
      {
         WpfTestHost.Run(() =>
         {
            var command = new CountingCommand { Allowed = false };
            var palette = new CommandPalette { ItemsSource = new[] { new CommandPaletteItem { Title = "Run", Command = command } } };
            palette.IsOpen = true;
            int invoked = 0;
            palette.ItemInvoked += (s, e) => invoked++;
            palette.HandleKey(Key.Enter, ModifierKeys.None);
            Assert.AreEqual(1, invoked);
            Assert.AreEqual(0, command.Executed);
            Assert.IsFalse(palette.IsOpen);
         });
      }
      [TestMethod]
      public void EnterWithNoResultsDoesNothing()
      {
         WpfTestHost.Run(() =>
         {
            var palette = new CommandPalette();
            palette.IsOpen = true;
            int invoked = 0;
            palette.ItemInvoked += (s, e) => invoked++;
            Assert.IsTrue(palette.HandleKey(Key.Enter, ModifierKeys.None));
            Assert.AreEqual(0, invoked);
            Assert.IsTrue(palette.IsOpen);
         });
      }
      [TestMethod]
      public void EscapeClosesThePalette()
      {
         WpfTestHost.Run(() =>
         {
            CommandPalette palette = Create("A");
            palette.IsOpen = true;
            Assert.IsTrue(palette.HandleKey(Key.Escape, ModifierKeys.None));
            Assert.IsFalse(palette.IsOpen);
            Assert.IsFalse(palette.HandleKey(Key.A, ModifierKeys.None));
         });
      }
      [TestMethod]
      public void PopupUsesTheCustomPlacementCallback()
      {
         WpfTestHost.Run(() =>
         {
            CommandPalette palette = Create("A");
            var popup = (Popup)palette.Template.FindName("PART_Popup", palette);
            Assert.AreEqual(PlacementMode.Custom, popup.Placement);
            Assert.IsNotNull(popup.CustomPopupPlacementCallback);
            CustomPopupPlacement[] placements = CommandPalette.ComputePlacement(new Size(200, 100), new Size(400, 300), new Point(0, 0));
            Assert.AreEqual(1, placements.Length);
            Assert.AreEqual(100, placements[0].Point.X);
            Assert.AreEqual(72, placements[0].Point.Y);
            placements = popup.CustomPopupPlacementCallback(new Size(200, 100), new Size(400, 300), new Point(0, 0));
            Assert.AreEqual(100, placements[0].Point.X);
         });
      }
      [TestMethod]
      public void AutomationPeerUsesTheClassName()
      {
         WpfTestHost.Run(() =>
         {
            AutomationPeer peer = UIElementAutomationPeer.CreatePeerForElement(new CommandPalette { PlaceholderText = "Find a command" });
            Assert.AreEqual("CommandPalette", peer.GetClassName());
            Assert.AreEqual("Find a command", peer.GetName());
         });
      }
   }
}
