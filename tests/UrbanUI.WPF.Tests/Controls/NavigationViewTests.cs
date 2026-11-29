using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Input;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class NavigationViewTests
   {
      private static readonly string[] Parts = { "PART_PaneRoot", "PART_PaneSlot", "PART_PaneToggleButton", "PART_MenuItemsHost", "PART_FooterMenuItemsHost" };
      private static NavigationViewItem MenuItem(string text)
      {
         return new NavigationViewItem { Content = text };
      }
      private static NavigationView Create(double width = 900)
      {
         var view = new NavigationView();
         view.MenuItems.Add(MenuItem("Home"));
         view.MenuItems.Add(MenuItem("Library"));
         view.MenuItems.Add(MenuItem("Settings"));
         view.FooterMenuItems.Add(MenuItem("Account"));
         PartAssert.Init(view);
         WpfTestHost.Layout(view, width, 600);
         return view;
      }
      private static NavigationViewItem Container(NavigationViewList list, int index)
      {
         return (NavigationViewItem)list.ItemContainerGenerator.ContainerFromIndex(index);
      }
      [TestMethod]
      public void DefaultsAreSet()
      {
         WpfTestHost.Run(() =>
         {
            var view = new NavigationView();
            Assert.IsTrue(view.IsPaneOpen);
            Assert.AreEqual(NavigationViewPaneDisplayMode.Left, view.PaneDisplayMode);
            Assert.AreEqual(NavigationViewPaneDisplayMode.Left, view.ActualPaneDisplayMode);
            Assert.AreEqual(640, view.CompactModeThresholdWidth);
            Assert.AreEqual(280, view.OpenPaneLength);
            Assert.AreEqual(48, view.CompactPaneLength);
            Assert.IsTrue(view.IsPaneToggleButtonVisible);
            Assert.IsNull(view.SelectedItem);
            Assert.AreEqual(0, view.MenuItems.Count);
            Assert.AreEqual(0, view.FooterMenuItems.Count);
         });
      }
      [TestMethod]
      public void TemplatesHavePartsWithAndWithoutAppResources()
      {
         Action check = () =>
         {
            PartAssert.HasParts(new NavigationView(), Parts);
            PartAssert.HasParts(new NavigationViewItem { Content = "Home" }, "PART_SelectionIndicator");
         };
         WpfTestHost.Run(check);
         WpfTestHost.RunWithoutAppResources(check);
      }
      [TestMethod]
      public void InvokingAMenuItemSelectsItInBothPlaces()
      {
         WpfTestHost.Run(() =>
         {
            NavigationView view = Create();
            NavigationViewItem home = Container(view.MenuList, 0);
            view.MenuList.Invoke(home);
            Assert.AreSame(home, view.SelectedItem);
            Assert.AreSame(home, view.MenuList.SelectedItem);
            Assert.IsNull(view.FooterList.SelectedItem);
         });
      }
      [TestMethod]
      public void FooterSelectionClearsMenuSelection()
      {
         WpfTestHost.Run(() =>
         {
            NavigationView view = Create();
            view.MenuList.Invoke(Container(view.MenuList, 1));
            NavigationViewItem account = Container(view.FooterList, 0);
            view.FooterList.Invoke(account);
            Assert.AreSame(account, view.SelectedItem);
            Assert.AreSame(account, view.FooterList.SelectedItem);
            Assert.IsNull(view.MenuList.SelectedItem);
            view.MenuList.Invoke(Container(view.MenuList, 2));
            Assert.IsNull(view.FooterList.SelectedItem);
         });
      }
      [TestMethod]
      public void SettingSelectedItemSelectsInTheListThatHoldsIt()
      {
         WpfTestHost.Run(() =>
         {
            NavigationView view = Create();
            object library = view.MenuItems[1];
            object account = view.FooterMenuItems[0];
            view.SelectedItem = library;
            Assert.AreSame(library, view.MenuList.SelectedItem);
            Assert.IsNull(view.FooterList.SelectedItem);
            view.SelectedItem = account;
            Assert.IsNull(view.MenuList.SelectedItem);
            Assert.AreSame(account, view.FooterList.SelectedItem);
         });
      }
      [TestMethod]
      public void SettingAnUnknownItemClearsBothLists()
      {
         WpfTestHost.Run(() =>
         {
            NavigationView view = Create();
            view.SelectedItem = view.MenuItems[0];
            view.SelectedItem = new NavigationViewItem { Content = "Not in any list" };
            Assert.IsNull(view.MenuList.SelectedItem);
            Assert.IsNull(view.FooterList.SelectedItem);
            view.SelectedItem = view.MenuItems[0];
            view.SelectedItem = null;
            Assert.IsNull(view.MenuList.SelectedItem);
         });
      }
      [TestMethod]
      public void SelectionChangedReportsItemAndFooterFlag()
      {
         WpfTestHost.Run(() =>
         {
            NavigationView view = Create();
            var events = new List<NavigationViewSelectionChangedEventArgs>();
            view.SelectionChanged += (s, e) => events.Add(e);
            view.MenuList.Invoke(Container(view.MenuList, 0));
            view.FooterList.Invoke(Container(view.FooterList, 0));
            Assert.AreEqual(2, events.Count);
            Assert.IsFalse(events[0].IsFooterItem);
            Assert.AreSame(view.MenuItems[0], events[0].SelectedItem);
            Assert.AreSame(view.MenuItems[0], events[0].SelectedItemContainer);
            Assert.IsTrue(events[1].IsFooterItem);
         });
      }
      [TestMethod]
      public void ItemInvokedIsRaisedEvenWhenAlreadySelected()
      {
         WpfTestHost.Run(() =>
         {
            NavigationView view = Create();
            NavigationViewItem home = Container(view.MenuList, 0);
            int invoked = 0;
            int selectionChanges = 0;
            view.ItemInvoked += (s, e) =>
            {
               invoked++;
               Assert.AreSame(home, e.InvokedItem);
               Assert.AreSame(home, e.InvokedItemContainer);
            };
            view.SelectionChanged += (s, e) => selectionChanges++;
            view.MenuList.Invoke(home);
            view.MenuList.Invoke(home);
            Assert.AreEqual(2, invoked);
            Assert.AreEqual(1, selectionChanges);
         });
      }
      [TestMethod]
      public void ItemsThatDoNotSelectOnInvokeLeaveTheSelectionAlone()
      {
         WpfTestHost.Run(() =>
         {
            NavigationView view = Create();
            NavigationViewItem home = Container(view.MenuList, 0);
            NavigationViewItem action = Container(view.MenuList, 1);
            action.SelectsOnInvoked = false;
            view.MenuList.Invoke(home);
            int invoked = 0;
            view.ItemInvoked += (s, e) => invoked++;
            view.MenuList.Invoke(action);
            Assert.AreEqual(1, invoked);
            Assert.AreSame(home, view.SelectedItem);
            Assert.AreSame(home, view.MenuList.SelectedItem);
         });
      }
      [TestMethod]
      public void DataItemsAreSelectedByTheirDataObject()
      {
         WpfTestHost.Run(() =>
         {
            var view = new NavigationView { MenuItemsSource = new List<string> { "Home", "Library" } };
            PartAssert.Init(view);
            WpfTestHost.Layout(view, 900, 600);
            var container = (NavigationViewItem)view.MenuList.ItemContainerGenerator.ContainerFromIndex(1);
            view.MenuList.Invoke(container);
            Assert.AreEqual("Library", view.SelectedItem);
            Assert.AreEqual("Library", view.MenuList.SelectedItem);
         });
      }
      [TestMethod]
      public void WidthThresholdSwitchesTheDisplayMode()
      {
         WpfTestHost.Run(() =>
         {
            NavigationView view = Create(900);
            Assert.AreEqual(NavigationViewPaneDisplayMode.Left, view.ActualPaneDisplayMode);
            Assert.IsTrue(view.IsPaneOpen);
            WpfTestHost.Layout(view, 600, 600);
            Assert.AreEqual(NavigationViewPaneDisplayMode.LeftCompact, view.ActualPaneDisplayMode);
            Assert.IsFalse(view.IsPaneOpen);
            Assert.AreEqual(view.CompactPaneLength, view.PaneRoot.Width);
            WpfTestHost.Layout(view, 900, 600);
            Assert.AreEqual(NavigationViewPaneDisplayMode.Left, view.ActualPaneDisplayMode);
            Assert.IsTrue(view.IsPaneOpen);
            Assert.AreEqual(view.OpenPaneLength, view.PaneRoot.Width);
         });
      }
      [TestMethod]
      public void LeftCompactModeIsKeptAtAnyWidth()
      {
         WpfTestHost.Run(() =>
         {
            NavigationView view = Create(900);
            view.PaneDisplayMode = NavigationViewPaneDisplayMode.LeftCompact;
            Assert.AreEqual(NavigationViewPaneDisplayMode.LeftCompact, view.ActualPaneDisplayMode);
            WpfTestHost.Layout(view, 1400, 600);
            Assert.AreEqual(NavigationViewPaneDisplayMode.LeftCompact, view.ActualPaneDisplayMode);
            view.PaneDisplayMode = NavigationViewPaneDisplayMode.Left;
            Assert.AreEqual(NavigationViewPaneDisplayMode.Left, view.ActualPaneDisplayMode);
         });
      }
      [TestMethod]
      public void TogglingThePaneChangesItsWidth()
      {
         WpfTestHost.Run(() =>
         {
            NavigationView view = Create(900);
            view.IsPaneOpen = false;
            Assert.AreEqual(view.CompactPaneLength, view.PaneRoot.Width);
            Assert.IsTrue(NavigationViewItem.GetIsCompact(Container(view.MenuList, 0)));
            view.IsPaneOpen = true;
            Assert.AreEqual(view.OpenPaneLength, view.PaneRoot.Width);
            Assert.IsFalse(NavigationViewItem.GetIsCompact(Container(view.MenuList, 0)));
         });
      }
      [TestMethod]
      public void OpenPaneOverlaysTheContentInCompactMode()
      {
         WpfTestHost.Run(() =>
         {
            NavigationView view = Create(600);
            view.IsPaneOpen = true;
            var slot = (FrameworkElement)view.Template.FindName("PART_PaneSlot", view);
            Assert.AreEqual(view.CompactPaneLength, slot.Width);
            Assert.AreEqual(view.OpenPaneLength, view.PaneRoot.Width);
            view.MenuList.Invoke(Container(view.MenuList, 0));
            Assert.IsFalse(view.IsPaneOpen);
         });
      }
      [TestMethod]
      public void CompactPaneShowsTheContentAsToolTipWhenNoneIsSet()
      {
         WpfTestHost.Run(() =>
         {
            NavigationView view = Create(600);
            NavigationViewItem home = Container(view.MenuList, 0);
            Assert.AreEqual("Home", home.ToolTip);
            Assert.IsTrue(home.HasAutomaticToolTip);
            view.IsPaneOpen = true;
            WpfTestHost.Layout(view, 600, 600);
            Assert.IsNull(home.ToolTip);
            var explicitTip = Container(view.MenuList, 1);
            explicitTip.ToolTip = "Custom";
            view.IsPaneOpen = false;
            Assert.AreEqual("Custom", explicitTip.ToolTip);
            Assert.IsFalse(explicitTip.HasAutomaticToolTip);
         });
      }
      [TestMethod]
      public void LengthPropertiesRejectInvalidValues()
      {
         WpfTestHost.Run(() =>
         {
            var view = new NavigationView();
            Assert.ThrowsException<ArgumentException>(() => view.OpenPaneLength = -1);
            Assert.ThrowsException<ArgumentException>(() => view.CompactPaneLength = double.NaN);
            Assert.ThrowsException<ArgumentException>(() => view.CompactModeThresholdWidth = double.PositiveInfinity);
            view.OpenPaneLength = 0;
            Assert.AreEqual(0, view.OpenPaneLength);
         });
      }
      [TestMethod]
      public void KeyboardMovesCurrentIndexWithoutSelecting()
      {
         WpfTestHost.Run(() =>
         {
            NavigationView view = Create();
            NavigationViewList list = view.MenuList;
            Assert.AreEqual(-1, list.CurrentIndex);
            Assert.IsTrue(list.HandleKey(Key.Down, ModifierKeys.None));
            Assert.AreEqual(0, list.CurrentIndex);
            list.HandleKey(Key.Down, ModifierKeys.None);
            Assert.AreEqual(1, list.CurrentIndex);
            list.HandleKey(Key.End, ModifierKeys.None);
            Assert.AreEqual(2, list.CurrentIndex);
            list.HandleKey(Key.Down, ModifierKeys.None);
            Assert.AreEqual(2, list.CurrentIndex);
            list.HandleKey(Key.Up, ModifierKeys.None);
            Assert.AreEqual(1, list.CurrentIndex);
            list.HandleKey(Key.Home, ModifierKeys.None);
            Assert.AreEqual(0, list.CurrentIndex);
            Assert.IsNull(view.SelectedItem);
            Assert.IsFalse(list.HandleKey(Key.A, ModifierKeys.None));
         });
      }
      [TestMethod]
      public void EnterAndSpaceInvokeTheCurrentItem()
      {
         WpfTestHost.Run(() =>
         {
            NavigationView view = Create();
            NavigationViewList list = view.MenuList;
            int invoked = 0;
            view.ItemInvoked += (s, e) => invoked++;
            list.HandleKey(Key.Enter, ModifierKeys.None);
            Assert.AreEqual(0, invoked);
            list.HandleKey(Key.Down, ModifierKeys.None);
            list.HandleKey(Key.Down, ModifierKeys.None);
            list.HandleKey(Key.Enter, ModifierKeys.None);
            Assert.AreEqual(1, invoked);
            Assert.AreSame(view.MenuItems[1], view.SelectedItem);
            list.HandleKey(Key.Space, ModifierKeys.None);
            Assert.AreEqual(2, invoked);
         });
      }
      [TestMethod]
      public void KeyboardSkipsDisabledItems()
      {
         WpfTestHost.Run(() =>
         {
            NavigationView view = Create();
            Container(view.MenuList, 1).IsEnabled = false;
            view.MenuList.HandleKey(Key.Home, ModifierKeys.None);
            view.MenuList.HandleKey(Key.Down, ModifierKeys.None);
            Assert.AreEqual(2, view.MenuList.CurrentIndex);
         });
      }
      [TestMethod]
      public void ContentAndHeaderAreHostedInTheTemplate()
      {
         WpfTestHost.Run(() =>
         {
            var view = new NavigationView { Header = "Home", Content = new System.Windows.Controls.TextBlock { Text = "Body" } };
            PartAssert.Init(view);
            WpfTestHost.Layout(view, 900, 600);
            Assert.IsTrue(view.ActualHeight > 0);
         });
      }
      [TestMethod]
      public void AutomationPeerIsAPane()
      {
         WpfTestHost.Run(() =>
         {
            AutomationPeer peer = UIElementAutomationPeer.CreatePeerForElement(new NavigationView());
            Assert.AreEqual(AutomationControlType.Pane, peer.GetAutomationControlType());
            Assert.AreEqual("NavigationView", peer.GetClassName());
         });
      }
   }
}
