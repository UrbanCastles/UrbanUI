using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class TabViewTests
   {
      private sealed class CountingCommand : ICommand
      {
         internal int Executed;
         public event EventHandler CanExecuteChanged
         {
            add { }
            remove { }
         }
         public bool CanExecute(object parameter) => true;
         public void Execute(object parameter) => Executed++;
      }
      private static TabView Create(int tabs = 3)
      {
         var view = new TabView();
         for (int i = 0; i < tabs; i++)
         {
            view.Items.Add(new TabViewItem { Header = "Tab " + i, Content = new TextBlock { Text = "Page " + i } });
         }
         PartAssert.Init(view);
         WpfTestHost.Layout(view, 600, 400);
         view.SelectedIndex = 0;
         return view;
      }
      [TestMethod]
      public void DefaultsAreSet()
      {
         WpfTestHost.Run(() =>
         {
            var view = new TabView();
            Assert.IsTrue(view.IsAddTabButtonVisible);
            Assert.IsNull(view.AddTabButtonCommand);
            var tab = new TabViewItem();
            Assert.IsTrue(tab.IsClosable);
            Assert.IsNull(tab.Icon);
         });
      }
      [TestMethod]
      public void TemplatesHavePartsWithAndWithoutAppResources()
      {
         Action check = () =>
         {
            PartAssert.HasParts(new TabView(), "PART_AddButton", "PART_TabStrip", "PART_SelectedContentHost");
            Create();
            PartAssert.HasParts(new TabViewItem { Header = "Tab" }, "PART_CloseButton");
         };
         WpfTestHost.Run(check);
         WpfTestHost.RunWithoutAppResources(check);
      }
      [TestMethod]
      public void CloseRemovesTheItemWhenItemsSourceIsNull()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create();
            var second = (TabViewItem)view.Items[1];
            TabViewTabCloseRequestedEventArgs requested = null;
            view.TabCloseRequested += (s, e) => requested = e;
            Assert.IsTrue(view.RequestClose(second));
            Assert.AreEqual(2, view.Items.Count);
            Assert.AreSame(second, requested.Item);
            Assert.AreSame(second, requested.Tab);
         });
      }
      [TestMethod]
      public void CancelledCloseKeepsTheItem()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create();
            view.TabCloseRequested += (s, e) => e.Cancel = true;
            Assert.IsFalse(view.RequestClose((TabViewItem)view.Items[1]));
            Assert.AreEqual(3, view.Items.Count);
         });
      }
      [TestMethod]
      public void BoundItemsAreLeftToTheConsumer()
      {
         WpfTestHost.Run(() =>
         {
            var source = new ObservableCollection<string> { "A", "B", "C" };
            var view = new TabView { ItemsSource = source };
            PartAssert.Init(view);
            WpfTestHost.Layout(view, 600, 400);
            var tab = (TabViewItem)view.ItemContainerGenerator.ContainerFromIndex(1);
            object closedItem = null;
            view.TabCloseRequested += (s, e) => closedItem = e.Item;
            view.RequestClose(tab);
            Assert.AreEqual("B", closedItem);
            Assert.AreEqual(3, source.Count);
         });
      }
      [TestMethod]
      public void NonClosableTabsDoNotRaiseTheRequest()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create();
            var tab = (TabViewItem)view.Items[0];
            tab.IsClosable = false;
            int requests = 0;
            view.TabCloseRequested += (s, e) => requests++;
            Assert.IsFalse(tab.RequestClose());
            Assert.AreEqual(0, requests);
            Assert.AreEqual(3, view.Items.Count);
         });
      }
      [TestMethod]
      public void TabItemRequestCloseUsesTheOwningView()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create();
            Assert.IsTrue(((TabViewItem)view.Items[2]).RequestClose());
            Assert.AreEqual(2, view.Items.Count);
            Assert.IsFalse(new TabViewItem().RequestClose());
         });
      }
      [TestMethod]
      public void ControlWAndControlF4CloseTheSelectedTab()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create();
            view.SelectedIndex = 1;
            Assert.IsTrue(view.HandleKey(Key.W, ModifierKeys.Control));
            Assert.AreEqual(2, view.Items.Count);
            view.SelectedIndex = 0;
            Assert.IsTrue(view.HandleKey(Key.F4, ModifierKeys.Control));
            Assert.AreEqual(1, view.Items.Count);
            Assert.IsFalse(view.HandleKey(Key.W, ModifierKeys.None));
            Assert.AreEqual(1, view.Items.Count);
         });
      }
      [TestMethod]
      public void ControlWDoesNothingForANonClosableTab()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create();
            ((TabViewItem)view.Items[0]).IsClosable = false;
            Assert.IsFalse(view.HandleKey(Key.W, ModifierKeys.Control));
            Assert.AreEqual(3, view.Items.Count);
         });
      }
      [TestMethod]
      public void ControlTRaisesAddTabAndRunsTheCommand()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create();
            var command = new CountingCommand();
            view.AddTabButtonCommand = command;
            int clicks = 0;
            view.AddTabButtonClick += (s, e) => clicks++;
            Assert.IsTrue(view.HandleKey(Key.T, ModifierKeys.Control));
            Assert.AreEqual(1, clicks);
            Assert.AreEqual(1, command.Executed);
            view.IsAddTabButtonVisible = false;
            Assert.IsFalse(view.HandleKey(Key.T, ModifierKeys.Control));
            Assert.AreEqual(1, clicks);
         });
      }
      [TestMethod]
      public void AutomationPeerUsesTheTabViewClassName()
      {
         WpfTestHost.Run(() =>
         {
            AutomationPeer peer = UIElementAutomationPeer.CreatePeerForElement(new TabView());
            Assert.AreEqual("TabView", peer.GetClassName());
            Assert.AreEqual(AutomationControlType.Tab, peer.GetAutomationControlType());
         });
      }
   }
}
