using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shell;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   /// <summary>The tab commands an app can bind window-wide, and the title bar tab strip style.</summary>
   [TestClass]
   public class TabViewCommandTests
   {
      private const string TitleBarStyleKey = "UrbanUI.Style.TitleBarTabView";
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
      private static TabView Create(int tabs, bool titleBarStyle = false)
      {
         var view = new TabView();
         if (titleBarStyle)
         {
            view.SetResourceReference(FrameworkElement.StyleProperty, TitleBarStyleKey);
         }
         for (int i = 0; i < tabs; i++)
         {
            view.Items.Add(new TabViewItem { Header = "Tab " + i, Content = new TextBlock { Text = "Page " + i } });
         }
         view.SelectedIndex = 0;
         return view;
      }
      private static T Find<T>(TabView view, string name) where T : class
      {
         return view.Template.FindName(name, view) as T;
      }
      [TestMethod]
      public void AddTabCommandRaisesTheEventAndRunsTheCommand()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create(2);
            var command = new CountingCommand();
            view.AddTabButtonCommand = command;
            int raised = 0;
            view.AddTabButtonClick += (s, e) => raised++;
            using (TestWindow.Show(view, 600, 300))
            {
               Assert.IsTrue(TabView.AddTabCommand.CanExecute(null, view));
               TabView.AddTabCommand.Execute(null, view);
               Assert.AreEqual(1, raised);
               Assert.AreEqual(1, command.Executed);
               view.IsAddTabButtonVisible = false;
               Assert.IsFalse(TabView.AddTabCommand.CanExecute(null, view));
            }
         });
      }
      [TestMethod]
      public void CloseTabCommandClosesTheGivenOrSelectedTab()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create(4);
            using (TestWindow.Show(view, 600, 300))
            {
               var second = (TabViewItem)view.Items[1];
               TabView.CloseTabCommand.Execute(second, view);
               Assert.AreEqual(3, view.Items.Count);
               Assert.IsFalse(view.Items.Contains(second));
               view.SelectedIndex = 0;
               var selected = (TabViewItem)view.Items[0];
               TabView.CloseTabCommand.Execute(null, view);
               Assert.IsFalse(view.Items.Contains(selected), "null closes the selected tab");
               EventHandler<TabViewTabCloseRequestedEventArgs> cancel = (s, e) => e.Cancel = true;
               view.TabCloseRequested += cancel;
               TabView.CloseTabCommand.Execute(view.Items[0], view);
               Assert.AreEqual(2, view.Items.Count, "a cancelled request keeps the tab");
               view.TabCloseRequested -= cancel;
               var pinned = (TabViewItem)view.Items[0];
               pinned.IsClosable = false;
               Assert.IsFalse(TabView.CloseTabCommand.CanExecute(pinned, view));
               Assert.IsFalse(TabView.CloseTabCommand.CanExecute(new TabViewItem(), view), "a tab of another view");
               Assert.IsFalse(TabView.CloseTabCommand.CanExecute("not an item", view));
            }
         });
      }
      [TestMethod]
      public void SelectNextAndPreviousWrapAndSkipDisabledTabs()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create(4);
            using (TestWindow.Show(view, 600, 300))
            {
               ((TabViewItem)view.Items[1]).IsEnabled = false;
               view.SelectedIndex = 3;
               TabView.SelectNextTabCommand.Execute(null, view);
               Assert.AreEqual(0, view.SelectedIndex, "wraps to the first");
               TabView.SelectNextTabCommand.Execute(null, view);
               Assert.AreEqual(2, view.SelectedIndex, "skips the disabled tab");
               view.SelectedIndex = 0;
               TabView.SelectPreviousTabCommand.Execute(null, view);
               Assert.AreEqual(3, view.SelectedIndex, "wraps to the last");
            }
            TabView single = Create(1);
            using (TestWindow.Show(single, 600, 300))
            {
               Assert.IsFalse(TabView.SelectNextTabCommand.CanExecute(null, single));
               Assert.IsFalse(TabView.SelectPreviousTabCommand.CanExecute(null, single));
            }
         });
      }
      [TestMethod]
      public void CommandsAlsoWorkWithBoundItems()
      {
         WpfTestHost.Run(() =>
         {
            var items = new ObservableCollection<string> { "A", "B", "C" };
            var view = new TabView { ItemsSource = items, SelectedIndex = 0 };
            object requested = null;
            view.TabCloseRequested += (s, e) => requested = e.Item;
            using (TestWindow.Show(view, 600, 300))
            {
               TabView.CloseTabCommand.Execute("B", view);
               Assert.AreEqual("B", requested);
               Assert.AreEqual(3, items.Count, "the source belongs to the app");
            }
         });
      }
      [TestMethod]
      public void TitleBarStyleHasTheStripParts()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create(3, titleBarStyle: true);
            using (TestWindow.Show(view, 800, 300))
            {
               Assert.IsInstanceOfType(Find<object>(view, "PART_TabStrip"), typeof(TabStripPanel));
               Assert.IsTrue(WindowChrome.GetIsHitTestVisibleInChrome(Find<UIElement>(view, "PART_AddButton")));
               Assert.IsFalse(WindowChrome.GetIsHitTestVisibleInChrome(Find<UIElement>(view, "TabStripHost")));
               var tab = (TabViewItem)view.Items[0];
               var root = (UIElement)tab.Template.FindName("Root", tab);
               var close = (UIElement)tab.Template.FindName("PART_CloseButton", tab);
               Assert.IsTrue(WindowChrome.GetIsHitTestVisibleInChrome(root));
               Assert.IsTrue(WindowChrome.GetIsHitTestVisibleInChrome(close), "the close button inherits it");
            }
         });
      }
      [TestMethod]
      public void DefaultTabViewKeepsItsTabPanel()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create(3);
            using (TestWindow.Show(view, 800, 300))
            {
               Assert.IsInstanceOfType(Find<object>(view, "PART_TabStrip"), typeof(System.Windows.Controls.Primitives.TabPanel));
               Assert.IsNull(Find<object>(view, "TabStripHost"));
            }
         });
      }
      [TestMethod]
      public void SelectedTabMergesIntoTheContent()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create(3, titleBarStyle: true);
            using (TestWindow.Show(view, 800, 300))
            {
               var tab = (TabViewItem)view.Items[0];
               var bd = (Border)tab.Template.FindName("Bd", tab);
               var content = Find<Border>(view, "SelectedContentBorder");
               Assert.AreEqual(((SolidColorBrush)content.Background).Color, ((SolidColorBrush)bd.Background).Color);
               Assert.AreEqual(0.0, Find<Border>(view, "TabStripHost").BorderThickness.Bottom);
            }
         });
      }
      [TestMethod]
      public void SelectingATabBringsItIntoView()
      {
         WpfTestHost.Run(() =>
         {
            TabView view = Create(30, titleBarStyle: true);
            using (TestWindow.Show(view, 700, 300))
            {
               var strip = Find<TabStripPanel>(view, "PART_TabStrip");
               Assert.IsTrue(strip.IsOverflowing);
               view.SelectedIndex = 29;
               view.UpdateLayout();
               var last = (TabViewItem)view.Items[29];
               double left = last.TranslatePoint(new Point(0, 0), strip).X;
               Assert.IsTrue(left >= -0.5 && left + last.ActualWidth <= strip.ActualWidth + 0.5, "the last tab is inside the strip: " + left);
               view.SelectedIndex = 0;
               view.UpdateLayout();
               Assert.AreEqual(0.0, strip.HorizontalOffset);
            }
         });
      }
   }
}
