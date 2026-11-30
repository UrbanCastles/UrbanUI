using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shell;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Win32.Helper;
namespace UrbanUI.WPF.Tests.Windowing
{
   /// <summary>A tabbed window: the tab strip sits in the title bar, empty strip space moves the window and the tabs stay clickable.</summary>
   [TestClass]
   [TestCategory("Hwnd")]
   public class UrbanWindowTabsTests
   {
      private const int WM_NCHITTEST = 0x0084;
      private const int HTCLIENT = 1;
      private const int HTCAPTION = 2;
      private const int HTMINBUTTON = 8;
      private const int HTMAXBUTTON = 9;
      private const int HTTOP = 12;
      private const int HTCLOSE = 20;
      private const int GWL_STYLE = -16;
      private const int WS_SYSMENU = 0x00080000;
      [DllImport("user32.dll")]
      private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
      [DllImport("user32.dll")]
      private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
      private sealed class Tabbed
      {
         internal UrbanWindow Window;
         internal TabView View;
         internal System.Windows.Controls.Button Footer;
         internal RecordingDwmApi Api;
         internal IntPtr Hwnd;
      }
      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }
      private static void RequireShownWindow()
      {
         if (TestWindow.IsHeadless)
            Assert.Inconclusive("The tab strip layout and hit test need a shown window; they are skipped with " + TestWindow.HeadlessVariable + "=1.");
      }
      private static Tabbed Create(int tabs = 3)
      {
         var footer = new System.Windows.Controls.Button { Content = "More", Width = 40, Height = 28 };
         WindowChrome.SetIsHitTestVisibleInChrome(footer, true);
         var view = new TabView { TabStripFooter = footer };
         view.SetResourceReference(FrameworkElement.StyleProperty, "UrbanUI.Style.TitleBarTabView");
         for (int i = 0; i < tabs; i++)
         {
            view.Items.Add(new TabViewItem { Header = "Tab " + i, Content = new TextBlock { Text = "Page " + i } });
         }
         view.SelectedIndex = 0;
         var window = new UrbanWindow { Width = 1000, Height = 600, Content = view };
         window.SetResourceReference(FrameworkElement.StyleProperty, "UrbanUI.Style.TabbedWindow");
         var api = new RecordingDwmApi();
         window.DwmApi = api;
         var environment = new BackdropEnvironment(Version.Parse("10.0.22621"), true, false, false);
         window.EnvironmentReader = w => environment;
         window.ApplyTemplate();
         return new Tabbed { Window = window, View = view, Footer = footer, Api = api };
      }
      private static Tabbed Show(int tabs = 3)
      {
         Tabbed tabbed = Create(tabs);
         tabbed.Hwnd = TestWindow.ShowWindow(tabbed.Window);
         TestWindow.Pump();
         return tabbed;
      }
      private static T Part<T>(TabView view, string name) where T : class
      {
         return view.Template.FindName(name, view) as T;
      }
      private static int NcHitTest(Tabbed tabbed, Point windowDip)
      {
         Point screen = tabbed.Window.PointToScreen(windowDip);
         int x = (int)Math.Round(screen.X);
         int y = (int)Math.Round(screen.Y);
         return SendMessage(tabbed.Hwnd, WM_NCHITTEST, IntPtr.Zero, new IntPtr((y << 16) | (x & 0xFFFF))).ToInt32();
      }
      private static Rect Bounds(FrameworkElement element, UrbanWindow window)
      {
         return new Rect(element.TranslatePoint(new Point(0, 0), window), element.RenderSize);
      }
      private static Point Center(FrameworkElement element, UrbanWindow window)
      {
         Rect r = Bounds(element, window);
         return new Point(r.X + r.Width / 2, r.Y + r.Height / 2);
      }
      [TestMethod]
      public void TabbedStyleUsesTabsAndMicaAlt()
      {
         WpfTestHost.Run(() =>
         {
            Tabbed tabbed = Create();
            try
            {
               tabbed.Hwnd = TestWindow.ShowWindow(tabbed.Window);
               Assert.AreEqual(WindowTitleBarStyle.Tabs, tabbed.Window.TitleBarStyle);
               Assert.AreEqual(40.0, tabbed.Window.TitleBarHeight);
               Assert.AreEqual(WindowBackdropType.Tabbed, tabbed.Window.Backdrop);
               CollectionAssert.Contains(tabbed.Api.AttributeCalls, (38, 4));
            }
            finally
            {
               WpfTestHost.CloseWindow(tabbed.Window);
            }
         });
      }
      [TestMethod]
      public void StripLinesUpWithTheTitleBar()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            Tabbed tabbed = Show();
            try
            {
               UrbanWindow window = tabbed.Window;
               Assert.AreEqual(0.0, tabbed.View.TranslatePoint(new Point(0, 0), window).Y, 0.01, "the view starts at the top edge");
               var host = Part<Border>(tabbed.View, "TabStripHost");
               Assert.AreEqual(40.0, window.TitleBarInset.Top, 0.5);
               Assert.AreEqual(window.TitleBarInset.Top, host.ActualHeight, 0.5);
               Assert.AreEqual(window.CaptionButtonsWidth, Part<Border>(tabbed.View, "CaptionSpacer").ActualWidth, 0.01);
               Rect add = Bounds(Part<FrameworkElement>(tabbed.View, "PART_AddButton"), window);
               Rect buttons = Bounds(window.minimizeButton, window);
               Assert.IsTrue(add.Right <= buttons.Left + 0.5, "the add button stays left of the caption buttons");
            }
            finally
            {
               WpfTestHost.CloseWindow(tabbed.Window);
            }
         });
      }
      [TestMethod]
      public void EmptyStripIsCaptionAndTabsAreClient()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            Tabbed tabbed = Show();
            try
            {
               UrbanWindow window = tabbed.Window;
               var addButton = Part<FrameworkElement>(tabbed.View, "PART_AddButton");
               Rect add = Bounds(addButton, window);
               var tab = (TabViewItem)tabbed.View.Items[1];
               var close = (FrameworkElement)tab.Template.FindName("PART_CloseButton", tab);
               Assert.AreEqual(HTCAPTION, NcHitTest(tabbed, new Point(add.Right + 40, 24)), "empty strip");
               Assert.AreEqual(HTCLIENT, NcHitTest(tabbed, Center(tab, window)), "tab");
               Assert.AreEqual(HTCLIENT, NcHitTest(tabbed, Center(close, window)), "tab close button");
               Assert.AreEqual(HTCLIENT, NcHitTest(tabbed, Center(addButton, window)), "add button");
               Assert.AreEqual(HTCLIENT, NcHitTest(tabbed, Center(tabbed.Footer, window)), "footer button");
               Assert.AreEqual(HTCLOSE, NcHitTest(tabbed, Center(window.closeButton, window)), "close");
               Assert.AreEqual(HTMINBUTTON, NcHitTest(tabbed, Center(window.minimizeButton, window)), "minimize");
               Assert.AreEqual(HTTOP, NcHitTest(tabbed, new Point(add.Right + 40, 3)), "top resize border");
               window.WindowState = WindowState.Maximized;
               TestWindow.Pump();
               Rect tabBounds = Bounds(tab, window);
               Assert.AreEqual(HTCAPTION, NcHitTest(tabbed, new Point(tabBounds.X + tabBounds.Width / 2, tabBounds.Y + 3)), "the gap above a tab");
            }
            finally
            {
               WpfTestHost.CloseWindow(tabbed.Window);
            }
         });
      }
      [TestMethod]
      public void TabsAddCloseAndSelectThroughTheApi()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            Tabbed tabbed = Show();
            try
            {
               TabView view = tabbed.View;
               view.AddTabButtonClick += (s, e) =>
               {
                  var added = new TabViewItem { Header = "New", Content = new TextBlock() };
                  view.Items.Add(added);
                  view.SelectedItem = added;
               };
               TabView.AddTabCommand.Execute(null, view);
               Assert.AreEqual(4, view.Items.Count);
               Assert.AreEqual(3, view.SelectedIndex);
               TabView.CloseTabCommand.Execute(null, view);
               Assert.AreEqual(3, view.Items.Count);
               view.SelectedIndex = 2;
               TabView.SelectNextTabCommand.Execute(null, view);
               Assert.AreEqual(0, view.SelectedIndex);
               Assert.IsTrue(((TabViewItem)view.Items[1]).RequestClose());
               Assert.AreEqual(2, view.Items.Count);
            }
            finally
            {
               WpfTestHost.CloseWindow(tabbed.Window);
            }
         });
      }
      [TestMethod]
      public void ManyTabsShrinkThenScroll()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            Tabbed tabbed = Show(30);
            try
            {
               UrbanWindow window = tabbed.Window;
               var strip = Part<TabStripPanel>(tabbed.View, "PART_TabStrip");
               Assert.IsTrue(tabbed.View.Items.Cast<TabViewItem>().All(t => Math.Abs(t.ActualWidth - 72) < 0.5), "every tab is 72 wide");
               Assert.IsTrue(strip.IsOverflowing);
               var addButton = Part<FrameworkElement>(tabbed.View, "PART_AddButton");
               Rect add = Bounds(addButton, window);
               Assert.AreEqual(Visibility.Visible, addButton.Visibility);
               Assert.IsTrue(add.Right <= Bounds(window.minimizeButton, window).Left + 0.5, "the add button stays left of the caption buttons");
               tabbed.View.SelectedIndex = 29;
               TestWindow.Pump();
               var last = (TabViewItem)tabbed.View.Items[29];
               double left = last.TranslatePoint(new Point(0, 0), strip).X;
               Assert.IsTrue(left >= -0.5 && left + last.ActualWidth <= strip.ActualWidth + 0.5, "the selected tab is inside the strip: " + left);
               Assert.AreEqual(HTCLIENT, NcHitTest(tabbed, new Point(add.Left - 10, 24)), "a tab fills the space left of the add button");
            }
            finally
            {
               WpfTestHost.CloseWindow(tabbed.Window);
            }
         });
      }
      [TestMethod]
      public void FewTabsUseTheMaximumWidth()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            Tabbed tabbed = Show(2);
            try
            {
               Assert.IsTrue(tabbed.View.Items.Cast<TabViewItem>().All(t => Math.Abs(t.ActualWidth - 240) < 0.5));
            }
            finally
            {
               WpfTestHost.CloseWindow(tabbed.Window);
            }
         });
      }
      [TestMethod]
      public void TabsKeepCaptionStylesAndSnapLayouts()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            Tabbed tabbed = Show();
            try
            {
               Assert.AreEqual(0, GetWindowLong(tabbed.Hwnd, GWL_STYLE) & WS_SYSMENU, "WS_SYSMENU stays off");
               int max = NcHitTest(tabbed, Center(tabbed.Window.maximizeButton, tabbed.Window));
               if (OSVersionHelper.IsWindows11_OrGreater)
                  Assert.AreEqual(HTMAXBUTTON, max);
               else
                  Assert.AreNotEqual(HTMAXBUTTON, max);
            }
            finally
            {
               WpfTestHost.CloseWindow(tabbed.Window);
            }
         });
      }
   }
}
