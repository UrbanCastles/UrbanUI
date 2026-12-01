using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Showcase.Pages;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Tests.Windowing;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Showcase
{
   /// <summary>The Window Styles page and its sample windows.</summary>
   [TestClass]
   [TestCategory("Hwnd")]
   public class WindowStylesPageTests
   {
      private const int WM_NCHITTEST = 0x0084;
      private const int HTCLIENT = 1;
      private const int HTCAPTION = 2;
      [DllImport("user32.dll")]
      private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }
      private static void RequireShownWindow()
      {
         if (TestWindow.IsHeadless)
            Assert.Inconclusive("The sample windows need to be shown; they are skipped with " + TestWindow.HeadlessVariable + "=1.");
      }
      private static IntPtr Show(UrbanWindow window, RecordingDwmApi api)
      {
         window.DwmApi = api;
         var environment = new BackdropEnvironment(Version.Parse("10.0.22621"), true, false, false);
         window.EnvironmentReader = w => environment;
         IntPtr hwnd = TestWindow.ShowWindow(window);
         TestWindow.Pump();
         return hwnd;
      }
      private static int NcHitTest(UrbanWindow window, IntPtr hwnd, Point windowDip)
      {
         Point screen = window.PointToScreen(windowDip);
         int x = (int)Math.Round(screen.X);
         int y = (int)Math.Round(screen.Y);
         return SendMessage(hwnd, WM_NCHITTEST, IntPtr.Zero, new IntPtr((y << 16) | (x & 0xFFFF))).ToInt32();
      }
      [TestMethod]
      public void TabbedSampleStartsWithThreeTabs()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            var window = new TabbedSampleWindow();
            bool closed = false;
            window.Closed += (s, e) => closed = true;
            try
            {
               IntPtr hwnd = Show(window, new RecordingDwmApi());
               var view = (TabView)window.FindName("Tabs");
               Assert.AreEqual(3, window.Model.Tabs.Count);
               Assert.AreEqual("Start", window.Title);
               var add = (FrameworkElement)view.Template.FindName("PART_AddButton", view);
               Point addRight = add.TranslatePoint(new Point(add.ActualWidth + 40, add.ActualHeight / 2), window);
               Assert.AreEqual(HTCAPTION, NcHitTest(window, hwnd, addRight), "empty strip");
               TabView.AddTabCommand.Execute(null, view);
               Assert.AreEqual(4, window.Model.Tabs.Count);
               Assert.AreSame(window.Model.Tabs[3], window.Model.Selected);
               Assert.AreEqual("New tab 1", window.Title);
               for (int i = 0; i < 10 && !closed; i++)
               {
                  TabView.CloseTabCommand.Execute(null, view);
                  TestWindow.Pump();
               }
               Assert.IsTrue(closed, "closing the last tab closes the window");
            }
            finally
            {
               if (!closed)
               {
                  WpfTestHost.CloseWindow(window);
               }
            }
         });
      }
      [TestMethod]
      public void TabbedSampleReordersItsTabs()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            var window = new TabbedSampleWindow();
            try
            {
               Show(window, new RecordingDwmApi());
               var view = (TabView)window.FindName("Tabs");
               Assert.IsTrue(view.CanReorderTabs);
               var strip = (TabStripPanel)view.Template.FindName("PART_TabStrip", view);
               DemoTab start = window.Model.Tabs[0];
               var tab = (TabViewItem)view.ItemContainerGenerator.ContainerFromItem(start);
               double width = strip.TabWidth;
               // The same steps the strip's mouse handlers take for a drag of the first tab past the other two.
               Assert.IsTrue(strip.BeginReorder(tab, width / 2));
               strip.UpdateReorder(width / 2 + 2 * width);
               Assert.IsTrue(strip.EndReorder(true));
               TestWindow.Pump();
               CollectionAssert.AreEqual(new[] { "Docs", "Downloads", "Start" }, window.Model.Tabs.Select(t => t.Title).ToArray());
               Assert.AreSame(start, window.Model.Selected, "the dragged tab stays selected");
               Assert.AreEqual("Start", window.Title);
               Assert.AreEqual(2 * width, tab.TranslatePoint(new Point(0, 0), strip).X, 0.5);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void PlaygroundAppliesTheCustomShadowLive()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            var page = new WindowStylesPage();
            UrbanWindow window = page.CreatePlaygroundWindow();
            var api = new RecordingDwmApi();
            try
            {
               Show(window, api);
               Assert.IsNull(window.CustomShadow, "the playground starts with the Windows shadow");
               ((UrbanUI.WPF.Controls.ToggleSwitch)page.FindName("CustomShadowSwitch")).IsChecked = true;
               ((Slider)page.FindName("ShadowBlurSlider")).Value = 30;
               page.ApplyPlaygroundSettings(window);
               var picker = (UrbanUI.Showcase.Controls.SwatchPicker)page.FindName("ShadowPicker");
               Assert.AreEqual(WindowShadowMode.Custom, window.ShadowMode);
               Assert.AreEqual(picker.SelectedColor, window.ShadowColor);
               Assert.AreEqual(30.0, window.ShadowBlurRadius);
               Assert.IsNotNull(window.CustomShadow);
               Assert.IsTrue(window.CustomShadow.IsShown, "the window draws its shadow");
               Assert.AreEqual(1, api.AttributeCalls.Last(c => c.Attribute == 2).Value, "the Windows shadow is off");
               ((Slider)page.FindName("ShadowOpacitySlider")).Value = 0.6;
               Assert.AreEqual(0.6, window.ShadowOpacity, 1e-9, "the sliders apply live");
               ((UrbanUI.WPF.Controls.ToggleSwitch)page.FindName("CustomShadowSwitch")).IsChecked = false;
               page.ApplyPlaygroundSettings(window);
               Assert.AreEqual(WindowShadowMode.System, window.ShadowMode);
               Assert.IsNull(window.CustomShadow, "turning it off removes the shadow windows");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void ImmersiveSampleRunsTheArtUnderTheCaption()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            var window = new ImmersiveSampleWindow();
            try
            {
               IntPtr hwnd = Show(window, new RecordingDwmApi());
               var art = (FrameworkElement)window.FindName("MapArt");
               var share = (FrameworkElement)window.FindName("ShareButton");
               var panel = (FrameworkElement)window.FindName("LeftPanel");
               Assert.AreEqual(new Point(0, 0), art.TranslatePoint(new Point(0, 0), window));
               Point shareCenter = share.TranslatePoint(new Point(share.ActualWidth / 2, share.ActualHeight / 2), window);
               Assert.AreEqual(HTCLIENT, NcHitTest(window, hwnd, shareCenter), "Share");
               Assert.AreEqual(HTCAPTION, NcHitTest(window, hwnd, new Point(shareCenter.X - share.ActualWidth, shareCenter.Y)), "the band left of Share");
               Assert.AreEqual(window.TitleBarInset.Top, panel.TranslatePoint(new Point(0, 0), window).Y, 0.5);
               window.UseImageBrushBackground();
               Assert.IsInstanceOfType(window.Background, typeof(ImageBrush));
               Assert.AreEqual(Visibility.Collapsed, art.Visibility);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void PlaygroundAppliesBorderAndShadowLive()
      {
         WpfTestHost.Run(() =>
         {
            var page = new WindowStylesPage();
            UrbanWindow window = page.CreatePlaygroundWindow();
            var api = new RecordingDwmApi();
            bool closed = false;
            window.Closed += (s, e) => closed = true;
            try
            {
               Show(window, api);
               page.Border = WindowStylesPage.BorderChoice.Custom;
               var picker = (UrbanUI.Showcase.Controls.SwatchPicker)page.FindName("BorderPicker");
               ((UrbanUI.WPF.Controls.ToggleSwitch)page.FindName("ShadowSwitch")).IsChecked = false;
               page.ApplyPlaygroundSettings(window);
               Color color = picker.SelectedColor;
               CollectionAssert.Contains(api.AttributeCalls, (34, TitleBarColors.ToColorRef(color)), "the custom border color");
               Assert.AreEqual(1, api.AttributeCalls.Last(c => c.Attribute == 2).Value);
               page.Border = WindowStylesPage.BorderChoice.Accent;
               ((UrbanUI.WPF.Controls.ToggleSwitch)page.FindName("ShadowSwitch")).IsChecked = true;
               page.ApplyPlaygroundSettings(window);
               Color accent = ((SolidColorBrush)window.WindowBorderBrush).Color;
               Assert.AreEqual(TitleBarColors.ToColorRef(accent), api.AttributeCalls.Last(c => c.Attribute == 34).Value);
               window.Close();
               Assert.AreEqual(0, page.Playgrounds.Count, "a closed window leaves the list");
            }
            finally
            {
               if (!closed)
               {
                  WpfTestHost.CloseWindow(window);
               }
            }
         });
      }
   }
}
