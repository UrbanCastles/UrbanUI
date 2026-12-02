using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shell;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Tests.Visual;
using UrbanUI.WPF.Themes;
using UrbanUI.WPF.Win32.Helper;
namespace UrbanUI.WPF.Tests.Windowing
{
   /// <summary>
   /// The immersive and tab title bar styles: content under the title row, the caption hit test, title bar colors and the
   /// guarantee that a standard window is unchanged.
   /// </summary>
   [TestClass]
   [TestCategory("Hwnd")]
   public class UrbanWindowTitleBarStyleTests
   {
      private const string Win11_22H2 = "10.0.22621";
      private const int WM_NCHITTEST = 0x0084;
      private const int HTCLIENT = 1;
      private const int HTCAPTION = 2;
      private const int HTMINBUTTON = 8;
      private const int HTMAXBUTTON = 9;
      private const int HTTOP = 12;
      private const int HTCLOSE = 20;
      private const int GWL_STYLE = -16;
      private const int WS_CAPTION = 0x00C00000;
      private const int WS_SYSMENU = 0x00080000;
      private const int WS_THICKFRAME = 0x00040000;
      private const int TextColor = 36;
      [DllImport("user32.dll")]
      private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
      [DllImport("user32.dll")]
      private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
      [DllImport("user32.dll")]
      private static extern IntPtr GetSystemMenu(IntPtr hWnd, [MarshalAs(UnmanagedType.Bool)] bool bRevert);
      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }
      private static void RequireShownWindow()
      {
         if (TestWindow.IsHeadless)
            Assert.Inconclusive("The title bar layout and hit test need a shown window; they are skipped with " + TestWindow.HeadlessVariable + "=1.");
      }
      private static IntPtr Show(UrbanWindow window, RecordingDwmApi api = null, bool highContrast = false, string os = Win11_22H2)
      {
         if (window.Content == null)
         {
            window.Content = new Grid();
         }
         window.DwmApi = api ?? new RecordingDwmApi();
         var environment = new BackdropEnvironment(Version.Parse(os), true, highContrast, false);
         window.EnvironmentReader = w => environment;
         window.ApplyTemplate();
         IntPtr hwnd = TestWindow.ShowWindow(window);
         TestWindow.Pump();
         return hwnd;
      }
      private static T Part<T>(UrbanWindow window, string name) where T : class
      {
         return window.Template.FindName(name, window) as T;
      }
      private static int NcHitTest(UrbanWindow window, IntPtr hwnd, Point windowDip)
      {
         Point screen = window.PointToScreen(windowDip);
         int x = (int)Math.Round(screen.X);
         int y = (int)Math.Round(screen.Y);
         return SendMessage(hwnd, WM_NCHITTEST, IntPtr.Zero, new IntPtr((y << 16) | (x & 0xFFFF))).ToInt32();
      }
      private static Point Center(FrameworkElement element, UrbanWindow window)
      {
         return element.TranslatePoint(new Point(element.ActualWidth / 2, element.ActualHeight / 2), window);
      }
      private static Color PixelAt(BitmapSource bitmap, int x, int y)
      {
         var pixel = new byte[4];
         bitmap.CopyPixels(new Int32Rect(x, y, 1, 1), pixel, 4, 0);
         return Color.FromArgb(pixel[3], pixel[2], pixel[1], pixel[0]);
      }
      private static void AssertNear(Color expected, Color actual, string message)
      {
         Assert.IsTrue(Math.Abs(expected.R - actual.R) <= 2 && Math.Abs(expected.G - actual.G) <= 2 && Math.Abs(expected.B - actual.B) <= 2,
            message + ": expected " + expected + ", got " + actual);
      }
      private static Color BrushColorOf(Brush brush)
      {
         Assert.IsInstanceOfType(brush, typeof(SolidColorBrush));
         return ((SolidColorBrush)brush).Color;
      }
      [TestMethod]
      public void StandardTitleBarIsUnchanged()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            var content = new Grid();
            var window = new UrbanWindow { Width = 800, Height = 500, Content = content };
            try
            {
               IntPtr hwnd = Show(window);
               var topBar = Part<Grid>(window, "PART_TopBarGrid");
               Assert.AreEqual(topBar.ActualHeight + 1, content.TranslatePoint(new Point(0, 0), window).Y, 0.5, "content starts below the title row (layout rounding at the monitor DPI)");
               Assert.AreEqual(HTCLIENT, NcHitTest(window, hwnd, new Point(window.ActualWidth / 2, topBar.ActualHeight / 2)), "the drag grid moves the window");
               Assert.AreEqual(TitleBarHit.None, window.HitTestTitleBar(new Point(window.ActualWidth / 2, topBar.ActualHeight / 2)));
               Assert.AreEqual(new Thickness(0), window.TitleBarInset);
               Assert.IsTrue(Part<Grid>(window, "PART_dragGrid").IsHitTestVisible);
               Assert.AreEqual(35.0, topBar.MinHeight);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void ImmersiveContentStartsUnderTheCaption()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            var content = new Grid();
            var window = new UrbanWindow { Width = 800, Height = 500, Content = content, TitleBarStyle = WindowTitleBarStyle.Immersive };
            try
            {
               Show(window);
               Assert.AreEqual(new Point(0, 0), content.TranslatePoint(new Point(0, 0), window));
               Assert.AreEqual(window.ActualHeight, content.ActualHeight, 0.01);
               var topBar = Part<Grid>(window, "PART_TopBarGrid");
               var buttons = Part<Panel>(window, "PART_CaptionButtons");
               Assert.AreEqual(topBar.ActualHeight, window.TitleBarInset.Top, 0.01);
               Assert.AreEqual(buttons.ActualWidth, window.CaptionButtonsWidth, 0.01);
               Assert.IsTrue(window.CaptionButtonsWidth > 0);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void ImmersiveTitleRowPaintsNothing()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            Color windowColor = Color.FromRgb(0x10, 0x20, 0x30);
            Color contentColor = Color.FromRgb(0x33, 0x66, 0xAA);
            foreach (WindowTitleBarStyle style in new[] { WindowTitleBarStyle.Immersive, WindowTitleBarStyle.Standard })
            {
               var window = new UrbanWindow
               {
                  Width = 800,
                  Height = 500,
                  Background = new SolidColorBrush(windowColor),
                  Content = new Grid { Background = new SolidColorBrush(contentColor) },
                  TitleBarStyle = style
               };
               try
               {
                  Show(window);
                  if (style == WindowTitleBarStyle.Immersive)
                  {
                     PaintedLayer painted = VisualLayers.All(Part<Grid>(window, "PART_TopBarGrid")).FirstOrDefault(l => l.EffectiveAlpha > 0);
                     Assert.IsNull(painted, "the title row paints nothing: " + painted);
                  }
                  RenderTargetBitmap bitmap = PageRenderer.Snapshot(window, null, 96);
                  AssertNear(style == WindowTitleBarStyle.Immersive ? contentColor : windowColor, PixelAt(bitmap, (int)(window.ActualWidth / 2), 12), style.ToString());
               }
               finally
               {
                  WpfTestHost.CloseWindow(window);
               }
            }
         });
      }
      [TestMethod]
      public void ImmersiveHitTest()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            var unmarked = new Border { Background = Brushes.SteelBlue, Width = 120, Height = 30, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(60, 0, 0, 0) };
            var marked = new System.Windows.Controls.Button { Content = "Share", Width = 80, Height = 26, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(220, 4, 0, 0) };
            WindowChrome.SetIsHitTestVisibleInChrome(marked, true);
            var titleButton = new System.Windows.Controls.Button { Content = "Search", Width = 80, Height = 24 };
            var content = new Grid();
            content.Children.Add(unmarked);
            content.Children.Add(marked);
            var window = new UrbanWindow { Width = 900, Height = 500, Content = content, TitleBarStyle = WindowTitleBarStyle.Immersive, TitleBarContent = titleButton };
            try
            {
               IntPtr hwnd = Show(window);
               var topBar = Part<Grid>(window, "PART_TopBarGrid");
               Point unmarkedPoint = Center(unmarked, window);
               Point markedPoint = Center(marked, window);
               Point titlePoint = Center(titleButton, window);
               Point below = new Point(400, topBar.ActualHeight + 40);
               Assert.AreEqual(HTCAPTION, NcHitTest(window, hwnd, unmarkedPoint), "unmarked content in the band");
               Assert.AreEqual(HTCLIENT, NcHitTest(window, hwnd, markedPoint), "marked content");
               Assert.AreEqual(HTCLIENT, NcHitTest(window, hwnd, titlePoint), "title bar content");
               Assert.AreEqual(HTCLOSE, NcHitTest(window, hwnd, Center(window.closeButton, window)), "close");
               Assert.AreEqual(HTMINBUTTON, NcHitTest(window, hwnd, Center(window.minimizeButton, window)), "minimize");
               int max = NcHitTest(window, hwnd, Center(window.maximizeButton, window));
               if (OSVersionHelper.IsWindows11_OrGreater)
                  Assert.AreEqual(HTMAXBUTTON, max, "maximize shows Snap Layouts");
               else
                  Assert.AreNotEqual(HTMAXBUTTON, max);
               Assert.AreEqual(HTCLIENT, NcHitTest(window, hwnd, below), "below the band");
               Assert.AreEqual(HTTOP, NcHitTest(window, hwnd, new Point(300, 3)), "the top resize border");
               Assert.AreEqual(TitleBarHit.Caption, window.HitTestTitleBar(unmarkedPoint));
               Assert.AreEqual(TitleBarHit.Client, window.HitTestTitleBar(markedPoint));
               Assert.AreEqual(TitleBarHit.Client, window.HitTestTitleBar(titlePoint));
               Assert.AreEqual(TitleBarHit.None, window.HitTestTitleBar(below));
               Assert.AreEqual(TitleBarHit.None, window.HitTestTitleBar(new Point(300, 3)));
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void ImmersiveMaximizedBandIsCaption()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            var window = new UrbanWindow { Width = 800, Height = 500, TitleBarStyle = WindowTitleBarStyle.Immersive };
            try
            {
               IntPtr hwnd = Show(window);
               window.WindowState = WindowState.Maximized;
               TestWindow.Pump();
               var topBar = Part<Grid>(window, "PART_TopBarGrid");
               Point center = topBar.TranslatePoint(new Point(topBar.ActualWidth / 3, topBar.ActualHeight / 2), window);
               Assert.AreEqual(HTCAPTION, NcHitTest(window, hwnd, center));
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void ImmersiveKeepsCaptionStylesAndChrome()
      {
         WpfTestHost.Run(() =>
         {
            var window = new UrbanWindow { TitleBarStyle = WindowTitleBarStyle.Immersive };
            try
            {
               IntPtr hwnd = Show(window);
               int style = GetWindowLong(hwnd, GWL_STYLE);
               Assert.AreEqual(0, style & WS_SYSMENU, "WS_SYSMENU stays off");
               Assert.AreEqual(WS_CAPTION, style & WS_CAPTION);
               Assert.AreEqual(WS_THICKFRAME, style & WS_THICKFRAME);
               Assert.AreNotEqual(IntPtr.Zero, GetSystemMenu(hwnd, false));
               WindowChrome chrome = WindowChrome.GetWindowChrome(window);
               Assert.AreEqual(0.0, chrome.CaptionHeight);
               Assert.AreEqual(new Thickness(8), chrome.ResizeBorderThickness);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void TitleBarBackgroundPaintsTheTitleRow()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            Color header = Color.FromRgb(0x88, 0x44, 0x22);
            Color windowColor = Color.FromRgb(0x10, 0x20, 0x30);
            var window = new UrbanWindow { Width = 800, Height = 500, Background = new SolidColorBrush(windowColor), TitleBarBackground = new SolidColorBrush(header) };
            try
            {
               Show(window);
               var background = Part<Border>(window, "PART_TitleBarBackground");
               Assert.AreEqual(Visibility.Visible, background.Visibility);
               Assert.AreSame(window.TitleBarBackground, background.Background);
               Assert.AreEqual(Part<Grid>(window, "PART_TopBarGrid").ActualHeight, background.ActualHeight, 0.01);
               RenderTargetBitmap bitmap = PageRenderer.Snapshot(window, null, 96);
               AssertNear(header, PixelAt(bitmap, (int)(window.ActualWidth / 2), 12), "title row");
               AssertNear(windowColor, PixelAt(bitmap, (int)(window.ActualWidth / 2), 200), "content area");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
            var contrast = new UrbanWindow { TitleBarBackground = new SolidColorBrush(header) };
            try
            {
               Show(contrast, highContrast: true);
               Assert.AreEqual(Visibility.Collapsed, Part<Border>(contrast, "PART_TitleBarBackground").Visibility, "high contrast");
            }
            finally
            {
               WpfTestHost.CloseWindow(contrast);
            }
         });
      }
      [TestMethod]
      public void AutomaticCaptionColorsFollowTheBackground()
      {
         WpfTestHost.Run(() =>
         {
            var window = new UrbanWindow { TitleBarStyle = WindowTitleBarStyle.Immersive, Background = new SolidColorBrush(Color.FromRgb(0x0E, 0x3B, 0x43)) };
            try
            {
               Show(window);
               Assert.AreEqual(Colors.White, BrushColorOf(window.minimizeButton.IconColor));
               // State-color properties (MouseEnterBackground, etc.) removed in 0.12 - triggers now use DynamicResource directly
               // Caption button hover colors are set via local Resources override in ApplyCaptionColors for min/max/restore
               // Close button uses theme tokens (UrbanUI.Brush.Caption.CloseHover) which don't get overridden
               Assert.AreEqual(Colors.White, BrushColorOf(Part<TextBlock>(window, "PART_windowTitle").Foreground));
               window.Background = new SolidColorBrush(Color.FromRgb(0xF3, 0xF3, 0xF3));
               Assert.AreEqual(TitleBarColors.DarkText, BrushColorOf(window.minimizeButton.IconColor));
               window.Background = new ImageBrush(new WriteableBitmap(2, 2, 96, 96, PixelFormats.Bgra32, null));
               // When Background is non-solid, caption colors fall back to theme tokens (via style)
               // Compare colors instead of brush objects since the brush is resolved via style's DynamicResource
               var expectedThemeBrush = (SolidColorBrush)Application.Current.FindResource(UrbanResourceKeys.TextSecondaryBrush);
               var actualBrush = window.minimizeButton.IconColor as SolidColorBrush;
               Assert.IsNotNull(actualBrush, "IconColor should be a SolidColorBrush");
               Assert.AreEqual(expectedThemeBrush.Color, actualBrush.Color, "an image background keeps the theme colors");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void TitleBarForegroundWins()
      {
         WpfTestHost.Run(() =>
         {
            var foreground = new SolidColorBrush(Color.FromRgb(0xFF, 0xB9, 0x00));
            var window = new UrbanWindow { TitleBarStyle = WindowTitleBarStyle.Immersive, Background = Brushes.Black, TitleBarForeground = foreground };
            try
            {
               Show(window);
               Assert.AreSame(foreground, window.minimizeButton.IconColor);
               Assert.AreSame(foreground, Part<TextBlock>(window, "PART_windowTitle").Foreground);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void HighContrastUsesThemeCaptionColors()
      {
         WpfTestHost.Run(() =>
         {
            var window = new UrbanWindow { TitleBarStyle = WindowTitleBarStyle.Immersive, Background = Brushes.Black, TitleBarForeground = Brushes.Orange };
            try
            {
               Show(window, highContrast: true);
               // In high contrast, caption colors fall back to theme tokens (via style)
               // Compare colors instead of brush objects since the brush is resolved via style's DynamicResource
               var expectedThemeBrush = (SolidColorBrush)Application.Current.FindResource(UrbanResourceKeys.TextSecondaryBrush);
               var actualBrush = window.minimizeButton.IconColor as SolidColorBrush;
               Assert.IsNotNull(actualBrush, "IconColor should be a SolidColorBrush");
               Assert.AreEqual(expectedThemeBrush.Color, actualBrush.Color, "high contrast uses theme colors");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void StandardCaptionColorsAreUnchanged()
      {
         WpfTestHost.Run(() =>
         {
            var window = new UrbanWindow();
            try
            {
               Show(window);
               Assert.AreSame(Application.Current.FindResource(UrbanResourceKeys.TextSecondaryBrush), window.minimizeButton.IconColor);
               // State-color properties (MouseEnterBackground, etc.) removed in 0.12 - triggers use DynamicResource directly
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void CaptionTextColorFollowsTheTitle()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { TitleBarStyle = WindowTitleBarStyle.Immersive, Background = new SolidColorBrush(Color.FromRgb(0x0E, 0x3B, 0x43)) };
            var plain = new UrbanWindow();
            var plainApi = new RecordingDwmApi();
            try
            {
               Show(window, api);
               Assert.AreEqual(0x00FFFFFF, api.AttributeCalls.Last(c => c.Attribute == TextColor).Value);
               window.TitleBarStyle = WindowTitleBarStyle.Standard;
               Assert.AreEqual(-1, api.AttributeCalls.Last(c => c.Attribute == TextColor).Value);
               Show(plain, plainApi);
               Assert.IsFalse(plainApi.AttributeCalls.Any(c => c.Attribute == TextColor), "a default window sends no text color");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
               WpfTestHost.CloseWindow(plain);
            }
         });
      }
      [TestMethod]
      public void TitleBarStyleChangesAtRuntime()
      {
         RequireShownWindow();
         WpfTestHost.Run(() =>
         {
            var content = new Grid();
            var window = new UrbanWindow { Width = 800, Height = 500, Content = content };
            try
            {
               Show(window);
               double standardTop = content.TranslatePoint(new Point(0, 0), window).Y;
               Assert.IsTrue(standardTop > 0);
               window.TitleBarStyle = WindowTitleBarStyle.Immersive;
               TestWindow.Pump();
               Assert.AreEqual(0.0, content.TranslatePoint(new Point(0, 0), window).Y, 0.01);
               Assert.IsTrue(window.TitleBarInset.Top > 0);
               window.TitleBarStyle = WindowTitleBarStyle.Standard;
               TestWindow.Pump();
               Assert.AreEqual(standardTop, content.TranslatePoint(new Point(0, 0), window).Y, 0.01);
               Assert.AreEqual(new Thickness(0), window.TitleBarInset);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void TitleBarHeightIsValidated()
      {
         WpfTestHost.Run(() =>
         {
            var probe = new UrbanWindow();
            foreach (double bad in new[] { double.NaN, -1, double.PositiveInfinity })
            {
               Assert.ThrowsException<ArgumentException>(() => probe.TitleBarHeight = bad, bad.ToString());
            }
            probe.TitleBarHeight = 0;
            probe.TitleBarHeight = 48;
            probe.Close();
            if (TestWindow.IsHeadless)
               return;
            var window = new UrbanWindow { TitleBarHeight = 48 };
            try
            {
               Show(window);
               Assert.AreEqual(48.0, Part<Grid>(window, "PART_TopBarGrid").ActualHeight, 0.01);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void TabsHideTitleAndTitleBarContent()
      {
         WpfTestHost.Run(() =>
         {
            var window = new UrbanWindow { TitleBarStyle = WindowTitleBarStyle.Tabs, TitleBarContent = new TextBlock { Text = "hidden" } };
            using (var capture = new TraceCapture())
            {
               try
               {
                  Show(window);
                  Assert.AreEqual(Visibility.Collapsed, Part<FrameworkElement>(window, "TitleHost").Visibility);
                  Assert.AreEqual(Visibility.Collapsed, Part<FrameworkElement>(window, "PART_TitleBarContent").Visibility);
                  Assert.IsTrue(capture.Events.Any(e => e.Message.Contains("TitleBarContent is hidden when TitleBarStyle is Tabs")));
               }
               finally
               {
                  WpfTestHost.CloseWindow(window);
               }
            }
         });
      }
      [TestMethod]
      public void TemplateWithoutNewPartsStillWorks()
      {
         WpfTestHost.Run(() =>
         {
            var template = new ControlTemplate(typeof(UrbanWindow)) { VisualTree = new FrameworkElementFactory(typeof(System.Windows.Controls.ContentPresenter)) };
            var window = new UrbanWindow
            {
               Template = template,
               TitleBarStyle = WindowTitleBarStyle.Immersive,
               WindowBorderBrush = Brushes.Red,
               TitleBarBackground = Brushes.Blue
            };
            try
            {
               Show(window);
               Assert.AreEqual(TitleBarHit.None, window.HitTestTitleBar(new Point(100, 10)));
               Assert.AreEqual(new Thickness(0, 0, 0, 0), window.TitleBarInset);
               Assert.AreEqual(0.0, window.CaptionButtonsWidth);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void GlassStillSeesThroughWithImmersive()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { TitleBarStyle = WindowTitleBarStyle.Immersive };
            window.SetResourceReference(FrameworkElement.StyleProperty, "UrbanUI.Style.GlassWindow");
            try
            {
               IntPtr hwnd = Show(window, api);
               Assert.AreEqual(WindowChromeHelper.AccentGlassFrame, WindowChrome.GetWindowChrome(window).GlassFrameThickness);
               CollectionAssert.AreEqual(new[] { true }, api.BlurBehindCalls);
               Assert.AreEqual((byte)0, HwndSource.FromHwnd(hwnd).CompositionTarget.BackgroundColor.A);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void AllNewTemplatePartsExist()
      {
         WpfTestHost.Run(() =>
         {
            var window = new UrbanWindow();
            try
            {
               window.ApplyTemplate();
               Assert.IsInstanceOfType(Part<object>(window, "PART_TopBarGrid"), typeof(Grid));
               Assert.IsInstanceOfType(Part<object>(window, "PART_TitleBarBackground"), typeof(Border));
               Assert.IsInstanceOfType(Part<object>(window, "PART_CaptionButtons"), typeof(Panel));
               Assert.IsInstanceOfType(Part<object>(window, "PART_WindowBorder"), typeof(Border));
            }
            finally
            {
               window.Close();
            }
         });
      }
   }
}
