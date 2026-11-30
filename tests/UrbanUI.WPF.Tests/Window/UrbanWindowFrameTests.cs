using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shell;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Themes;
using UrbanUI.WPF.Win32.Helper;
namespace UrbanUI.WPF.Tests.Windowing
{
   /// <summary>
   /// The window border color goes to DWM on Windows 11 and is drawn by the window elsewhere, and the shadow can be turned off
   /// without touching the glass frame or the caption styles.
   /// </summary>
   [TestClass]
   [TestCategory("Hwnd")]
   public class UrbanWindowFrameTests
   {
      private const string Win11 = "10.0.22000";
      private const string Win11_22H2 = "10.0.22621";
      private const string Win10_22H2 = "10.0.19045";
      private const int BorderColor = 34;
      private const int TextColor = 36;
      private const int NcRenderingPolicy = 2;
      private const int ColorNone = unchecked((int)0xFFFFFFFE);
      private const int ColorDefault = -1;
      private const int WM_DWMCOMPOSITIONCHANGED = 0x031E;
      private const int GWL_STYLE = -16;
      private const int WS_CAPTION = 0x00C00000;
      private const int WS_SYSMENU = 0x00080000;
      private const int WS_THICKFRAME = 0x00040000;
      private const int WS_MINIMIZEBOX = 0x00020000;
      private const int WS_MAXIMIZEBOX = 0x00010000;
      [DllImport("user32.dll")]
      private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
      [DllImport("user32.dll")]
      private static extern IntPtr GetSystemMenu(IntPtr hWnd, [MarshalAs(UnmanagedType.Bool)] bool bRevert);
      [DllImport("dwmapi.dll")]
      private static extern int DwmGetWindowAttribute(IntPtr hwnd, int attribute, out int value, int size);
      public TestContext TestContext { get; set; }
      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }
      private static IntPtr Show(UrbanWindow window, IDwmApi api, string os, bool highContrast = false)
      {
         if (window.Content == null)
         {
            window.Content = new Grid();
         }
         window.DwmApi = api;
         var environment = new BackdropEnvironment(Version.Parse(os), true, highContrast, false);
         window.EnvironmentReader = w => environment;
         window.ApplyTemplate();
         return TestWindow.ShowWindow(window);
      }
      private static Border WindowBorder(UrbanWindow window)
      {
         return (Border)window.Template.FindName("PART_WindowBorder", window);
      }
      private static int[] Calls(RecordingDwmApi api, int attribute)
      {
         return api.AttributeCalls.Where(c => c.Attribute == attribute).Select(c => c.Value).ToArray();
      }
      private static SolidColorBrush Solid(byte r, byte g, byte b)
      {
         return new SolidColorBrush(Color.FromRgb(r, g, b));
      }
      private static void Refresh(UrbanWindow window, IntPtr hwnd)
      {
         bool handled = false;
         window.NativeInterop.HwndSourceHook(hwnd, WM_DWMCOMPOSITIONCHANGED, IntPtr.Zero, IntPtr.Zero, ref handled);
         TestWindow.Pump();
      }
      [TestMethod]
      public void DefaultWindowMakesNoNewFrameCalls()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow();
            try
            {
               IntPtr hwnd = Show(window, api, Win11_22H2);
               Refresh(window, hwnd);
               Assert.AreEqual(0, Calls(api, BorderColor).Length, "no border color");
               Assert.AreEqual(0, Calls(api, TextColor).Length, "no caption text color");
               Assert.AreEqual(0, Calls(api, NcRenderingPolicy).Length, "no rendering policy");
               Assert.IsFalse(window.DrawsWindowBorder);
               Assert.AreEqual(Visibility.Collapsed, WindowBorder(window).Visibility);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [DataTestMethod]
      [DataRow(Win11)]
      [DataRow(Win11_22H2)]
      public void BorderBrushSetsTheDwmBorderColor(string os)
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { WindowBorderBrush = Solid(0x12, 0x34, 0x56) };
            try
            {
               Show(window, api, os);
               Assert.AreEqual(0x00563412, Calls(api, BorderColor).Last());
               Assert.IsFalse(window.DrawsWindowBorder);
               Assert.AreEqual(Visibility.Collapsed, WindowBorder(window).Visibility);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void TransparentBorderHidesTheBorder()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { WindowBorderBrush = Brushes.Transparent };
            try
            {
               Show(window, api, Win11_22H2);
               Assert.AreEqual(ColorNone, Calls(api, BorderColor).Last());
               Assert.AreEqual(Visibility.Collapsed, WindowBorder(window).Visibility);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void ClearingTheBrushGivesTheBorderBackToWindows()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { WindowBorderBrush = Solid(0x12, 0x34, 0x56) };
            try
            {
               IntPtr hwnd = Show(window, api, Win11_22H2);
               Assert.AreEqual(0x00563412, Calls(api, BorderColor).Last());
               window.ClearValue(UrbanWindow.WindowBorderBrushProperty);
               int[] calls = Calls(api, BorderColor);
               Assert.AreEqual(ColorDefault, calls.Last());
               Assert.AreEqual(1, calls.Count(c => c == ColorDefault), "the default is sent once");
               Refresh(window, hwnd);
               Assert.AreEqual(calls.Length, Calls(api, BorderColor).Length, "nothing more after the refresh");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void AccentBorderFollowsTheThemeLive()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow();
            window.SetResourceReference(UrbanWindow.WindowBorderBrushProperty, UrbanResourceKeys.AccentBrush);
            try
            {
               Show(window, api, Win11_22H2);
               ThemeManager.SetAccent(Color.FromRgb(0xFF, 0xB9, 0x00));
               TestWindow.Pump();
               Assert.AreEqual(0x0000B9FF, Calls(api, BorderColor).Last(), "the new accent");
               int count = Calls(api, BorderColor).Length;
               ThemeManager.ApplyTheme(UrbanThemeMode.Light, Color.FromRgb(0xFF, 0xB9, 0x00));
               TestWindow.Pump();
               Assert.IsTrue(window.WindowBorderBrush is SolidColorBrush);
               Assert.AreEqual(TitleBarColors.ToColorRef(((SolidColorBrush)window.WindowBorderBrush).Color), Calls(api, BorderColor).Last(), "after the theme switch");
               Assert.IsTrue(Calls(api, BorderColor).Length >= count);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void FailedBorderAttributeFallsBackToTheDrawnBorder()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            api.AttributeResults[BorderColor] = unchecked((int)0x80070057);
            SolidColorBrush brush = Solid(0x12, 0x34, 0x56);
            var window = new UrbanWindow { WindowBorderBrush = brush };
            using (var capture = new TraceCapture())
            {
               try
               {
                  Show(window, api, Win11_22H2);
                  Border border = WindowBorder(window);
                  Assert.IsTrue(window.DrawsWindowBorder);
                  Assert.AreEqual(Visibility.Visible, border.Visibility);
                  Assert.AreSame(brush, border.BorderBrush);
                  Assert.AreEqual(new Thickness(1), border.BorderThickness);
                  Assert.IsTrue(capture.Events.Any(e => e.Message.Contains("DwmSetWindowAttribute(34)")), "the failure is logged");
               }
               finally
               {
                  WpfTestHost.CloseWindow(window);
               }
            }
         });
      }
      [TestMethod]
      public void Windows10DrawsTheBorder()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { WindowBorderBrush = Solid(0x12, 0x34, 0x56) };
            try
            {
               Show(window, api, Win10_22H2);
               Assert.AreEqual(0, Calls(api, BorderColor).Length);
               Assert.AreEqual(Visibility.Visible, WindowBorder(window).Visibility);
               Assert.AreEqual(new CornerRadius(0), WindowBorder(window).CornerRadius);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void BrushWithoutAColorIsDrawn()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var image = new ImageBrush(new WriteableBitmap(2, 2, 96, 96, PixelFormats.Bgra32, null));
            var window = new UrbanWindow { WindowBorderBrush = image };
            try
            {
               Show(window, api, Win11_22H2);
               Assert.AreEqual(0, Calls(api, BorderColor).Length);
               Assert.AreEqual(Visibility.Visible, WindowBorder(window).Visibility);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void HighContrastIgnoresTheBorderBrush()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { WindowBorderBrush = Solid(0x12, 0x34, 0x56) };
            try
            {
               Show(window, api, Win11_22H2, highContrast: true);
               Assert.AreEqual(0, Calls(api, BorderColor).Length);
               Assert.AreEqual(Visibility.Collapsed, WindowBorder(window).Visibility);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void DrawnBorderHidesWhileMaximized()
      {
         if (TestWindow.IsHeadless)
            Assert.Inconclusive("Maximizing needs a shown window; it is skipped with " + TestWindow.HeadlessVariable + "=1.");
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { WindowBorderBrush = Solid(0x12, 0x34, 0x56) };
            try
            {
               Show(window, api, Win10_22H2);
               window.WindowState = WindowState.Maximized;
               TestWindow.Pump();
               Assert.AreEqual(Visibility.Collapsed, WindowBorder(window).Visibility, "maximized");
               window.WindowState = WindowState.Normal;
               TestWindow.Pump();
               Assert.AreEqual(Visibility.Visible, WindowBorder(window).Visibility, "restored");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void DrawnBorderFollowsTheCorners()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            api.AttributeResults[BorderColor] = unchecked((int)0x80070057);
            var window = new UrbanWindow { WindowBorderBrush = Solid(0x12, 0x34, 0x56), CornerPreference = WindowCornerPreference.Round };
            try
            {
               Show(window, api, Win11_22H2);
               Assert.AreEqual(new CornerRadius(8), WindowBorder(window).CornerRadius, "Round");
               window.CornerPreference = WindowCornerPreference.RoundSmall;
               Assert.AreEqual(new CornerRadius(4), WindowBorder(window).CornerRadius, "RoundSmall");
               window.CornerPreference = WindowCornerPreference.DoNotRound;
               Assert.AreEqual(new CornerRadius(0), WindowBorder(window).CornerRadius, "DoNotRound");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [DataTestMethod]
      [DataRow(WindowBackdropType.None, Win11_22H2)]
      [DataRow(WindowBackdropType.AcrylicBlur, Win11_22H2)]
      [DataRow(WindowBackdropType.Blur, Win10_22H2)]
      public void ShadowNoneTurnsTheFrameOff(WindowBackdropType backdrop, string os)
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { Backdrop = backdrop, ShadowMode = WindowShadowMode.None };
            try
            {
               Show(window, api, os);
               Assert.AreEqual(1, Calls(api, NcRenderingPolicy).Last());
               if (backdrop != WindowBackdropType.None)
               {
                  CollectionAssert.AreEqual(new[] { true }, api.BlurBehindCalls);
                  Assert.AreEqual(WindowChromeHelper.AccentGlassFrame, WindowChrome.GetWindowChrome(window).GlassFrameThickness);
               }
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void ShadowBackOnRestoresTheWindowStyle()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { ShadowMode = WindowShadowMode.None };
            try
            {
               Show(window, api, Win11_22H2);
               window.ShadowMode = WindowShadowMode.System;
               Assert.AreEqual(0, Calls(api, NcRenderingPolicy).Last());
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [DataTestMethod]
      [DataRow(WindowBackdropType.Mica)]
      [DataRow(WindowBackdropType.Tabbed)]
      public void ShadowStaysWithSystemMaterials(WindowBackdropType backdrop)
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { Backdrop = backdrop, ShadowMode = WindowShadowMode.None };
            using (var capture = new TraceCapture())
            {
               try
               {
                  Show(window, api, Win11_22H2);
                  Assert.AreEqual(0, Calls(api, NcRenderingPolicy).Length);
                  Assert.IsTrue(capture.Events.Any(e => e.Message.Contains("ShadowMode None is ignored")));
               }
               finally
               {
                  WpfTestHost.CloseWindow(window);
               }
            }
         });
      }
      [TestMethod]
      public void MaterialSwitchesMoveTheFrameSetting()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { Backdrop = WindowBackdropType.AcrylicBlur, ShadowMode = WindowShadowMode.None };
            try
            {
               Show(window, api, Win11_22H2);
               window.Backdrop = WindowBackdropType.Mica;
               window.Backdrop = WindowBackdropType.AcrylicBlur;
               // Every accent update sends the setting again, so only the changes are compared.
               int[] calls = Calls(api, NcRenderingPolicy);
               int[] changes = calls.Where((value, i) => i == 0 || calls[i - 1] != value).ToArray();
               CollectionAssert.AreEqual(new[] { 1, 0, 1 }, changes);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void FrameOffSurvivesACompositionChange()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { ShadowMode = WindowShadowMode.None };
            try
            {
               IntPtr hwnd = Show(window, api, Win11_22H2);
               int before = Calls(api, NcRenderingPolicy).Length;
               Refresh(window, hwnd);
               int[] calls = Calls(api, NcRenderingPolicy);
               Assert.AreEqual(before + 1, calls.Length);
               Assert.AreEqual(1, calls.Last());
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void FrameOffMovesTheBorderIntoTheWindow()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { ShadowMode = WindowShadowMode.None, WindowBorderBrush = Solid(0x12, 0x34, 0x56) };
            try
            {
               Show(window, api, Win11_22H2);
               Assert.AreEqual(0, Calls(api, BorderColor).Length);
               Assert.AreEqual(Visibility.Visible, WindowBorder(window).Visibility);
               Assert.AreEqual(new CornerRadius(0), WindowBorder(window).CornerRadius);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void FrameSettingsKeepTheCaptionStyles()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { ShadowMode = WindowShadowMode.None, WindowBorderBrush = Solid(0x12, 0x34, 0x56) };
            try
            {
               IntPtr hwnd = Show(window, api, Win11_22H2);
               int style = GetWindowLong(hwnd, GWL_STYLE);
               Assert.AreEqual(0, style & WS_SYSMENU, "WS_SYSMENU stays off");
               Assert.AreEqual(WS_CAPTION, style & WS_CAPTION);
               Assert.AreEqual(WS_THICKFRAME, style & WS_THICKFRAME);
               Assert.AreEqual(WS_MINIMIZEBOX, style & WS_MINIMIZEBOX);
               Assert.AreEqual(WS_MAXIMIZEBOX, style & WS_MAXIMIZEBOX);
               Assert.AreEqual(WindowStyle.SingleBorderWindow, window.WindowStyle);
               Assert.IsFalse(window.AllowsTransparency);
               Assert.AreNotEqual(IntPtr.Zero, GetSystemMenu(hwnd, false));
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void BorderAndShadowApplyOnThisMachine()
      {
         if (TestWindow.IsHeadless)
            Assert.Inconclusive("The real DWM check needs a shown window; it is skipped with " + TestWindow.HeadlessVariable + "=1.");
         if (!OSVersionHelper.IsWindows11_OrGreater)
            Assert.Inconclusive("The border color and the rendering policy check need Windows 11.");
         WpfTestHost.Run(() =>
         {
            var api = new ForwardingDwmApi();
            var window = new UrbanWindow { WindowBorderBrush = Solid(0x12, 0x34, 0x56) };
            try
            {
               IntPtr hwnd = Show(window, api, OSVersionHelper.OSVersion.ToString());
               CollectionAssert.Contains(api.Calls, "attribute 34=5649426 -> 0x00000000");
               window.ShadowMode = WindowShadowMode.None;
               CollectionAssert.Contains(api.Calls, "attribute 2=1 -> 0x00000000");
               Assert.AreEqual(0, DwmGetWindowAttribute(hwnd, 1, out int off, 4));
               Assert.AreEqual(0, off, "the frame is off");
               window.ShadowMode = WindowShadowMode.System;
               CollectionAssert.Contains(api.Calls, "attribute 2=0 -> 0x00000000");
               Assert.AreEqual(0, DwmGetWindowAttribute(hwnd, 1, out int on, 4));
               Assert.AreNotEqual(0, on, "the frame is back");
               foreach (string line in api.Calls)
               {
                  TestContext.WriteLine(line);
               }
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
   }
}
