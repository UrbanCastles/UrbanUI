using System.Collections.ObjectModel;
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
   public class BreadcrumbBarTests
   {
      private static BreadcrumbBar Create(ObservableCollection<string> items)
      {
         var bar = new BreadcrumbBar { ItemsSource = items };
         PartAssert.Init(bar);
         WpfTestHost.Layout(bar, 600, 60);
         Assert.IsNotNull(bar.Template);
         return bar;
      }
      private static BreadcrumbBarItem Item(BreadcrumbBar bar, int index)
      {
         return (BreadcrumbBarItem)bar.ItemContainerGenerator.ContainerFromIndex(index);
      }
      [TestMethod]
      public void TemplatesRenderWithAndWithoutAppResources()
      {
         WpfTestHost.Run(() =>
         {
            PartAssert.HasParts(new BreadcrumbBarItem { Content = "Home" });
            Create(new ObservableCollection<string> { "Home", "Library" });
         });
         WpfTestHost.RunWithoutAppResources(() =>
         {
            PartAssert.HasParts(new BreadcrumbBarItem { Content = "Home" });
            Create(new ObservableCollection<string> { "Home", "Library" });
         });
      }
      [TestMethod]
      public void OnlyTheLastItemIsMarkedAndNotFocusable()
      {
         WpfTestHost.Run(() =>
         {
            BreadcrumbBar bar = Create(new ObservableCollection<string> { "Home", "Library", "Data" });
            Assert.IsFalse(Item(bar, 0).IsLastItem);
            Assert.IsFalse(Item(bar, 1).IsLastItem);
            Assert.IsTrue(Item(bar, 2).IsLastItem);
            Assert.IsTrue(Item(bar, 0).Focusable);
            Assert.IsFalse(Item(bar, 2).Focusable);
         });
      }
      [TestMethod]
      public void IsLastItemFollowsCollectionChanges()
      {
         WpfTestHost.Run(() =>
         {
            var items = new ObservableCollection<string> { "Home", "Library" };
            BreadcrumbBar bar = Create(items);
            items.Add("Data");
            WpfTestHost.Layout(bar, 600, 60);
            Assert.IsFalse(Item(bar, 1).IsLastItem);
            Assert.IsTrue(Item(bar, 2).IsLastItem);
            items.RemoveAt(2);
            WpfTestHost.Layout(bar, 600, 60);
            Assert.IsTrue(Item(bar, 1).IsLastItem);
            Assert.IsTrue(Item(bar, 1).IsLastItem);
            Assert.IsFalse(Item(bar, 0).IsLastItem);
         });
      }
      [TestMethod]
      public void InvokeRaisesItemClickedWithIndexAndItem()
      {
         WpfTestHost.Run(() =>
         {
            BreadcrumbBar bar = Create(new ObservableCollection<string> { "Home", "Library", "Data" });
            BreadcrumbBarItemClickedEventArgs clicked = null;
            int count = 0;
            bar.ItemClicked += (s, e) =>
            {
               clicked = e;
               count++;
            };
            Item(bar, 1).Invoke();
            Assert.AreEqual(1, count);
            Assert.AreEqual(1, clicked.Index);
            Assert.AreEqual("Library", clicked.Item);
            Item(bar, 2).Invoke();
            Assert.AreEqual(1, count);
         });
      }
      [TestMethod]
      public void EnterAndSpaceOnAnItemInvokeIt()
      {
         WpfTestHost.Run(() =>
         {
            BreadcrumbBar bar = Create(new ObservableCollection<string> { "Home", "Library" });
            int count = 0;
            bar.ItemClicked += (s, e) => count++;
            Assert.IsTrue(Item(bar, 0).HandleKey(Key.Enter, ModifierKeys.None));
            Assert.IsTrue(Item(bar, 0).HandleKey(Key.Space, ModifierKeys.None));
            Assert.IsFalse(Item(bar, 0).HandleKey(Key.Left, ModifierKeys.None));
            Assert.AreEqual(2, count);
         });
      }
      [TestMethod]
      public void LeftAndRightMoveBetweenFocusableItems()
      {
         WpfTestHost.Run(() =>
         {
            BreadcrumbBar bar = Create(new ObservableCollection<string> { "Home", "Library", "Data" });
            Assert.AreEqual(1, bar.MoveFocus(0, 1));
            Assert.AreEqual(-1, bar.MoveFocus(1, 1));
            Assert.AreEqual(0, bar.MoveFocus(1, -1));
            Assert.AreEqual(-1, bar.MoveFocus(0, -1));
            Assert.AreEqual(0, bar.MoveFocus(-1, 1));
            Assert.IsTrue(bar.HandleKey(Key.Left, ModifierKeys.None));
            Assert.IsFalse(bar.HandleKey(Key.Up, ModifierKeys.None));
         });
      }
      [TestMethod]
      public void OwnContainerItemsAreSupported()
      {
         WpfTestHost.Run(() =>
         {
            var bar = new BreadcrumbBar();
            bar.Items.Add(new BreadcrumbBarItem { Content = "Home" });
            bar.Items.Add(new BreadcrumbBarItem { Content = "Library" });
            PartAssert.Init(bar);
            WpfTestHost.Layout(bar, 600, 60);
            Assert.IsFalse(Item(bar, 0).IsLastItem);
            Assert.IsTrue(Item(bar, 1).IsLastItem);
         });
      }
      [TestMethod]
      public void AutomationPeersDescribeButtonsAndCurrentLocation()
      {
         WpfTestHost.Run(() =>
         {
            BreadcrumbBar bar = Create(new ObservableCollection<string> { "Home", "Library" });
            AutomationPeer first = UIElementAutomationPeer.CreatePeerForElement(Item(bar, 0));
            AutomationPeer last = UIElementAutomationPeer.CreatePeerForElement(Item(bar, 1));
            Assert.AreEqual(AutomationControlType.Button, first.GetAutomationControlType());
            Assert.IsNotNull(first.GetPattern(PatternInterface.Invoke));
            Assert.AreEqual("Home", first.GetName());
            Assert.AreEqual(AutomationControlType.Text, last.GetAutomationControlType());
            Assert.IsNull(last.GetPattern(PatternInterface.Invoke));
         });
      }
   }
}
