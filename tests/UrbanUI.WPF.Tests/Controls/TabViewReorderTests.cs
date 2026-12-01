using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   /// <summary>
   /// Dragging a tab to a new place in the title bar strip. The tests drive the strip's drag steps directly (the same calls its
   /// mouse handlers make), so no input is simulated.
   /// </summary>
   [TestClass]
   public class TabViewReorderTests
   {
      private const string TitleBarStyleKey = "UrbanUI.Style.TitleBarTabView";
      private static TabView Create(int tabs, bool canReorder = true)
      {
         var view = new TabView { CanReorderTabs = canReorder };
         view.SetResourceReference(FrameworkElement.StyleProperty, TitleBarStyleKey);
         for (int i = 0; i < tabs; i++)
         {
            view.Items.Add(new TabViewItem { Header = "Tab " + i, Content = new TextBlock { Text = "Page " + i } });
         }
         view.SelectedIndex = 0;
         return view;
      }
      private static TabStripPanel Strip(TabView view)
      {
         return view.Template.FindName("PART_TabStrip", view) as TabStripPanel;
      }
      private static TabViewItem[] Tabs(TabView view)
      {
         return view.Items.Cast<TabViewItem>().ToArray();
      }
      private static double Left(UIElement tab, TabStripPanel strip)
      {
         return tab.TranslatePoint(new Point(0, 0), strip).X;
      }
      [TestMethod]
      public void DragMovesTheTabAndTheOthersMakeRoom()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create(4);
            using (TestWindow.Show(view, 1000, 120))
            {
               TabStripPanel strip = Strip(view);
               double width = strip.TabWidth;
               TabViewItem[] tabs = Tabs(view);
               Assert.IsTrue(strip.BeginReorder(tabs[0], width / 2));
               strip.UpdateReorder(width / 2 + 1.6 * width);
               view.UpdateLayout();
               Assert.IsTrue(strip.IsReordering);
               Assert.AreEqual(1.6 * width, Left(tabs[0], strip), 0.5, "the dragged tab follows the pointer");
               Assert.AreEqual(2, strip.ReorderTargetSlot);
               Assert.AreEqual(0.0, Left(tabs[1], strip), 0.5, "the tabs it passed move back by one");
               Assert.AreEqual(width, Left(tabs[2], strip), 0.5);
               Assert.AreEqual(3 * width, Left(tabs[3], strip), 0.5, "the tabs after the drop place stay");
               TabViewTabReorderRequestedEventArgs seen = null;
               view.TabReorderRequested += (s, e) => seen = e;
               Assert.IsTrue(strip.EndReorder(true));
               view.UpdateLayout();
               Assert.IsFalse(strip.IsReordering);
               CollectionAssert.AreEqual(new[] { tabs[1], tabs[2], tabs[0], tabs[3] }, Tabs(view));
               Assert.IsNotNull(seen, "TabReorderRequested is raised");
               Assert.AreEqual(0, seen.OldIndex);
               Assert.AreEqual(2, seen.NewIndex);
               Assert.AreSame(tabs[0], seen.Item);
               Assert.AreSame(tabs[0], seen.Tab);
               Assert.AreSame(tabs[0], view.SelectedItem, "the dragged tab stays selected");
               Assert.AreEqual(2 * width, Left(tabs[0], strip), 0.5);
            }
         });
      }
      [TestMethod]
      public void DragStopsAtTheEndsOfTheStrip()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create(4);
            using (TestWindow.Show(view, 1000, 120))
            {
               TabStripPanel strip = Strip(view);
               double width = strip.TabWidth;
               TabViewItem[] tabs = Tabs(view);
               Assert.IsTrue(strip.BeginReorder(tabs[1], 1.5 * width));
               strip.UpdateReorder(-5000);
               Assert.AreEqual(0.0, strip.ReorderLeft);
               Assert.AreEqual(0, strip.ReorderTargetSlot);
               strip.UpdateReorder(5000);
               Assert.AreEqual(3 * width, strip.ReorderLeft, 0.01);
               Assert.AreEqual(3, strip.ReorderTargetSlot);
               view.UpdateLayout();
               Assert.AreEqual(3 * width, Left(tabs[1], strip), 0.5);
               Assert.AreEqual(2 * width, Left(tabs[3], strip), 0.5);
               Assert.IsTrue(strip.EndReorder(true));
               CollectionAssert.AreEqual(new[] { tabs[0], tabs[2], tabs[3], tabs[1] }, Tabs(view));
            }
         });
      }
      [TestMethod]
      public void CancelledDragPutsEveryTabBack()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create(4);
            using (TestWindow.Show(view, 1000, 120))
            {
               TabStripPanel strip = Strip(view);
               double width = strip.TabWidth;
               TabViewItem[] tabs = Tabs(view);
               int requests = 0;
               view.TabReorderRequested += (s, e) => requests++;
               Assert.IsTrue(strip.BeginReorder(tabs[3], 3.5 * width));
               strip.UpdateReorder(width);
               Assert.IsFalse(strip.EndReorder(false));
               view.UpdateLayout();
               Assert.AreEqual(0, requests, "a cancelled drag asks for nothing");
               CollectionAssert.AreEqual(tabs, Tabs(view));
               for (int i = 0; i < tabs.Length; i++)
               {
                  Assert.AreEqual(i * width, Left(tabs[i], strip), 0.5, "tab " + i);
               }
               Assert.IsTrue(strip.BeginReorder(tabs[2], 2.5 * width));
               view.Items.Remove(tabs[2]);
               Assert.IsFalse(strip.IsReordering, "removing the dragged tab ends the drag");
            }
         });
      }
      [TestMethod]
      public void CancelledRequestKeepsTheOrder()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create(3);
            using (TestWindow.Show(view, 1000, 120))
            {
               TabStripPanel strip = Strip(view);
               double width = strip.TabWidth;
               TabViewItem[] tabs = Tabs(view);
               view.TabReorderRequested += (s, e) => e.Cancel = true;
               Assert.IsTrue(strip.BeginReorder(tabs[0], width / 2));
               strip.UpdateReorder(width / 2 + 2 * width);
               Assert.IsFalse(strip.EndReorder(true));
               CollectionAssert.AreEqual(tabs, Tabs(view));
            }
         });
      }
      [TestMethod]
      public void BoundItemsAreMovedByTheApp()
      {
         WpfTestHost.Run(() =>
         {
            var source = new ObservableCollection<string> { "A", "B", "C" };
            var view = new TabView { CanReorderTabs = true, ItemsSource = source };
            view.SetResourceReference(FrameworkElement.StyleProperty, TitleBarStyleKey);
            view.SelectedItem = "B";
            using (TestWindow.Show(view, 1000, 120))
            {
               TabStripPanel strip = Strip(view);
               double width = strip.TabWidth;
               var first = (TabViewItem)view.ItemContainerGenerator.ContainerFromItem("A");
               TabViewTabReorderRequestedEventArgs seen = null;
               view.TabReorderRequested += (s, e) => seen = e;
               Assert.IsTrue(strip.BeginReorder(first, width / 2));
               strip.UpdateReorder(width / 2 + 2 * width);
               Assert.IsTrue(strip.EndReorder(true));
               Assert.AreEqual("A", seen.Item);
               Assert.AreEqual(0, seen.OldIndex);
               Assert.AreEqual(2, seen.NewIndex);
               CollectionAssert.AreEqual(new[] { "A", "B", "C" }, source, "a bound source is left to the app");
               view.TabReorderRequested += (s, e) => source.Move(e.OldIndex, e.NewIndex);
               Assert.IsTrue(strip.BeginReorder(first, width / 2));
               strip.UpdateReorder(width / 2 + 2 * width);
               Assert.IsTrue(strip.EndReorder(true));
               view.UpdateLayout();
               CollectionAssert.AreEqual(new[] { "B", "C", "A" }, source);
               Assert.AreEqual("B", view.SelectedItem, "the selection stays");
               Assert.AreEqual(2 * width, Left(view.ItemContainerGenerator.ContainerFromItem("A") as UIElement, strip), 0.5);
            }
         });
      }
      [TestMethod]
      public void CollapsedTabsKeepTheirIndex()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create(4);
            TabViewItem[] tabs = Tabs(view);
            tabs[1].Visibility = Visibility.Collapsed;
            using (TestWindow.Show(view, 1000, 120))
            {
               TabStripPanel strip = Strip(view);
               double width = strip.TabWidth;
               Assert.IsTrue(strip.BeginReorder(tabs[3], 2.5 * width));
               strip.UpdateReorder(width / 2);
               Assert.AreEqual(0, strip.ReorderTargetSlot);
               Assert.IsTrue(strip.EndReorder(true));
               CollectionAssert.AreEqual(new[] { tabs[3], tabs[0], tabs[1], tabs[2] }, Tabs(view));
            }
         });
      }
      [TestMethod]
      public void DragScrollsAnOverflowingStrip()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create(20);
            using (TestWindow.Show(view, 840, 120))
            {
               TabStripPanel strip = Strip(view);
               Assert.IsTrue(strip.IsOverflowing);
               double width = strip.TabWidth;
               TabViewItem[] tabs = Tabs(view);
               Assert.IsTrue(strip.BeginReorder(tabs[0], width / 2));
               strip.UpdateReorder(strip.ViewportWidth + 200);
               view.UpdateLayout();
               Assert.IsTrue(strip.HorizontalOffset > 0, "the strip scrolls with the dragged tab");
               double left = Left(tabs[0], strip);
               Assert.IsTrue(left >= -0.5 && left + width <= strip.ViewportWidth + 0.5, "the dragged tab stays in view: " + left);
               int target = strip.ReorderTargetSlot;
               Assert.IsTrue(target > 0);
               Assert.IsTrue(strip.EndReorder(true));
               Assert.AreSame(tabs[0], view.Items[target]);
            }
         });
      }
      [TestMethod]
      public void ReorderIsOffUntilTheViewAllowsIt()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create(3, canReorder: false);
            using (TestWindow.Show(view, 1000, 120))
            {
               TabStripPanel strip = Strip(view);
               TabViewItem[] tabs = Tabs(view);
               Assert.IsFalse(strip.BeginReorder(tabs[0], 10), "CanReorderTabs is false by default");
               view.CanReorderTabs = true;
               view.IsEnabled = false;
               Assert.IsFalse(strip.BeginReorder(tabs[0], 10), "a disabled view");
               view.IsEnabled = true;
               Assert.IsFalse(strip.BeginReorder(new TabViewItem(), 10), "not a tab of this strip");
               Assert.IsTrue(strip.BeginReorder(tabs[0], 10));
               Assert.IsFalse(strip.BeginReorder(tabs[1], 10), "one drag at a time");
               strip.EndReorder(false);
            }
            var plain = new TabView { CanReorderTabs = true };
            plain.Items.Add(new TabViewItem { Header = "One" });
            plain.Items.Add(new TabViewItem { Header = "Two" });
            using (TestWindow.Show(plain, 600, 120))
            {
               Assert.IsNull(Strip(plain), "the default template keeps its wrapping panel and does not reorder");
            }
         });
      }
   }
}
