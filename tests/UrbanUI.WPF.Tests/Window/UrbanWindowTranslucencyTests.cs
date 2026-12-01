using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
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
   /// The accent materials (AcrylicBlur, Blur, Transparent, and Acrylic before 22H2) keep the opaque window frame out of the
   /// client area and ask DWM to use the alpha of the window's pixels, while the window keeps its normal caption styles.
   /// </summary>
   [TestClass]
   [TestCategory("Hwnd")]
   public class UrbanWindowTranslucencyTests
   {
      private const string Win11_22H2 = "10.0.22621";
      private const string Win10_22H2 = "10.0.19045";
      private const string GlassWindowStyle = "UrbanUI.Style.GlassWindow";
      private const string ShowcaseDarkUri = "pack://application:,,,/UrbanUI.Showcase;component/Themes/ShowcaseDark.xaml";
      private const int GWL_STYLE = -16;
      private const int WS_CAPTION = 0x00C00000;
      private const int WS_SYSMENU = 0x00080000;
      private const int WS_THICKFRAME = 0x00040000;
      private const int WS_MINIMIZEBOX = 0x00020000;
      private const int WS_MAXIMIZEBOX = 0x00010000;
      private const int WM_NCHITTEST = 0x0084;
      private const int WM_DPICHANGED = 0x02E0;
      private const int WM_DWMCOMPOSITIONCHANGED = 0x031E;
      private const int HTMINBUTTON = 8;
      private const int HTMAXBUTTON = 9;
      private const int HTCLOSE = 20;

      [StructLayout(LayoutKind.Sequential)]
      private struct RECT
      {
         public int Left, Top, Right, Bottom;
      }

      [DllImport("user32.dll")]
      private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

      [DllImport("user32.dll")]
      private static extern IntPtr GetSystemMenu(IntPtr hWnd, [MarshalAs(UnmanagedType.Bool)] bool bRevert);

      [DllImport("user32.dll")]
      [return: MarshalAs(UnmanagedType.Bool)]
      private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

      [DllImport("user32.dll")]
      private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

      public TestContext TestContext { get; set; }

      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }

      private static BackdropEnvironment FakeEnvironment(string os, bool transparencyEnabled = true, bool highContrast = false, bool allowsTransparency = false)
      {
         return new BackdropEnvironment(Version.Parse(os), transparencyEnabled, highContrast, allowsTransparency);
      }

      /// <summary>Gives the window a recording DWM API and a fake environment, applies the template and shows it.</summary>
      private static IntPtr Show(UrbanWindow window, RecordingDwmApi api, BackdropEnvironment environment)
      {
         // WPF raises ContentRendered, which ShowWindow waits for, only for a window with content.
         if (window.Content == null)
         {
            window.Content = new System.Windows.Controls.Grid();
         }
         window.DwmApi = api;
         window.EnvironmentReader = w => environment;
         window.ApplyTemplate();
         return TestWindow.ShowWindow(window);
      }

      private static UrbanWindow CreateGlassWindow()
      {
         var window = new UrbanWindow { Content = new System.Windows.Controls.Grid() };
         window.SetResourceReference(FrameworkElement.StyleProperty, GlassWindowStyle);
         return window;
      }

      private static Thickness GlassFrame(UrbanWindow window)
      {
         return WindowChrome.GetWindowChrome(window).GlassFrameThickness;
      }

      private static void AssertTransparent(UrbanWindow window, IntPtr hwnd, string step)
      {
         TestWindow.Pump();
         Assert.AreEqual((byte)0, HwndSource.FromHwnd(hwnd).CompositionTarget.BackgroundColor.A, step + ": the composition target is transparent");
         Assert.AreEqual(WindowChromeHelper.AccentGlassFrame, GlassFrame(window), step + ": the frame stays out of the client area");
         Assert.IsTrue(window.IsBackdropActive, step + ": the backdrop is active");
      }

      [DataTestMethod]
      [DataRow(WindowBackdropType.AcrylicBlur, Win11_22H2)]
      [DataRow(WindowBackdropType.Blur, Win11_22H2)]
      [DataRow(WindowBackdropType.Transparent, Win11_22H2)]
      [DataRow(WindowBackdropType.AcrylicBlur, Win10_22H2)]
      [DataRow(WindowBackdropType.Acrylic, Win10_22H2)]
      public void AccentMaterialsKeepTheFrameOutOfTheClientArea(WindowBackdropType backdrop, string os)
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { Backdrop = backdrop };
            try
            {
               Show(window, api, FakeEnvironment(os));
               Assert.AreEqual(WindowChromeHelper.AccentGlassFrame, GlassFrame(window));
               CollectionAssert.AreEqual(new[] { true }, api.BlurBehindCalls);
               Assert.IsTrue(window.IsBackdropActive);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }

      [DataTestMethod]
      [DataRow(WindowBackdropType.None)]
      [DataRow(WindowBackdropType.Mica)]
      [DataRow(WindowBackdropType.Tabbed)]
      [DataRow(WindowBackdropType.Acrylic)]
      public void SystemAndSolidMaterialsKeepTheFullFrame(WindowBackdropType backdrop)
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { Backdrop = backdrop };
            try
            {
               Show(window, api, FakeEnvironment(Win11_22H2));
               Assert.AreEqual(WindowChromeHelper.SheetGlassFrame, GlassFrame(window));
               Assert.AreEqual(0, api.BlurBehindCalls.Count);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }

      [DataTestMethod]
      [DataRow(true, true, false, DisplayName = "High contrast")]
      [DataRow(false, false, false, DisplayName = "Transparency effects off")]
      [DataRow(true, false, true, DisplayName = "AllowsTransparency")]
      public void SolidFallbacksKeepTheFullFrame(bool transparencyEnabled, bool highContrast, bool allowsTransparency)
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { Backdrop = WindowBackdropType.AcrylicBlur };
            try
            {
               Show(window, api, FakeEnvironment(Win11_22H2, transparencyEnabled, highContrast, allowsTransparency));
               Assert.AreEqual(WindowBackdropType.None, window.ActualBackdrop);
               Assert.AreEqual(WindowChromeHelper.SheetGlassFrame, GlassFrame(window));
               Assert.AreEqual(0, api.BlurBehindCalls.Count);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }

      [TestMethod]
      public void SwitchingMaterialsMovesTheFrameAndTheOptIn()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { Backdrop = WindowBackdropType.AcrylicBlur };
            try
            {
               Show(window, api, FakeEnvironment(Win11_22H2));
               Assert.AreEqual(WindowChromeHelper.AccentGlassFrame, GlassFrame(window), "AcrylicBlur");

               window.Backdrop = WindowBackdropType.Mica;
               Assert.AreEqual(WindowChromeHelper.SheetGlassFrame, GlassFrame(window), "Mica");
               Assert.AreEqual((0, 0, 0u), api.AccentCalls.Last(), "the accent is off before Mica");
               CollectionAssert.Contains(api.AttributeCalls, (38, 2), "Mica is set as the system backdrop");

               window.Backdrop = WindowBackdropType.AcrylicBlur;
               Assert.AreEqual(WindowChromeHelper.AccentGlassFrame, GlassFrame(window), "AcrylicBlur again");
               Assert.AreEqual((38, 1), api.AttributeCalls.Last(c => c.Attribute == 38), "the system backdrop is off before the accent");
               Assert.AreEqual((4, 0, 0x01000000u), api.AccentCalls.Last(), "the acrylic accent is back");

               window.Backdrop = WindowBackdropType.None;
               Assert.AreEqual(WindowChromeHelper.SheetGlassFrame, GlassFrame(window), "None");
               CollectionAssert.AreEqual(new[] { true, false, true, false }, api.BlurBehindCalls);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }

      [TestMethod]
      public void CompositionTargetStaysTransparent()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
            var api = new RecordingDwmApi();
            UrbanWindow window = CreateGlassWindow();
            bool dpiChanged = false;
            try
            {
               IntPtr hwnd = Show(window, api, FakeEnvironment(Win11_22H2));
               AssertTransparent(window, hwnd, "after show");

               ThemeManager.ApplyTheme(UrbanThemeMode.Dark, ThemeTestSupport.DefaultAccent);
               AssertTransparent(window, hwnd, "after the switch to Dark");
               ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
               AssertTransparent(window, hwnd, "after the switch back to Glass");

               window.Template = null;
               TestWindow.Pump();
               window.ClearValue(System.Windows.Controls.Control.TemplateProperty);
               window.ApplyTemplate();
               AssertTransparent(window, hwnd, "after the template is applied again");

               window.WindowState = WindowState.Maximized;
               AssertTransparent(window, hwnd, "maximized");
               window.WindowState = WindowState.Normal;
               AssertTransparent(window, hwnd, "restored");

               int optIns = api.BlurBehindCalls.Count;
               bool handled = false;
               window.NativeInterop.HwndSourceHook(hwnd, WM_DWMCOMPOSITIONCHANGED, IntPtr.Zero, IntPtr.Zero, ref handled);
               AssertTransparent(window, hwnd, "after WM_DWMCOMPOSITIONCHANGED");
               Assert.IsTrue(api.BlurBehindCalls.Count > optIns, "the refresh opts in again");
               Assert.IsTrue(api.BlurBehindCalls.Last(), "the last call turns the opt-in on");

               DpiChangedEventHandler onDpiChanged = (sender, e) => dpiChanged = true;
               window.DpiChanged += onDpiChanged;
               IntPtr rectPtr = IntPtr.Zero;
               try
               {
                  Assert.IsTrue(GetWindowRect(hwnd, out RECT rect), "GetWindowRect");
                  var suggested = new RECT
                  {
                     Left = rect.Left,
                     Top = rect.Top,
                     Right = rect.Left + (int)((rect.Right - rect.Left) * 1.5),
                     Bottom = rect.Top + (int)((rect.Bottom - rect.Top) * 1.5)
                  };
                  rectPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(RECT)));
                  Marshal.StructureToPtr(suggested, rectPtr, false);
                  SendMessage(hwnd, WM_DPICHANGED, new IntPtr(144 | (144 << 16)), rectPtr);
                  AssertTransparent(window, hwnd, "after WM_DPICHANGED");
               }
               finally
               {
                  window.DpiChanged -= onDpiChanged;
                  if (rectPtr != IntPtr.Zero)
                  {
                     Marshal.FreeHGlobal(rectPtr);
                  }
               }
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
            if (!dpiChanged)
            {
               Assert.Inconclusive("WM_DPICHANGED was not handled, so the process is not per-monitor DPI aware.");
            }
         });
      }

      [DataTestMethod]
      [DataRow("plain")]
      [DataRow("sample")]
      [DataRow("shell")]
      [DataRow("dark-acrylicblur")]
      public void GlassWindowsHaveNoOpaqueLayerBehindTheirContent(string scenario)
      {
         if (TestWindow.IsHeadless)
         {
            Assert.Inconclusive("The layer check needs a shown, laid-out window; it is skipped with " + TestWindow.HeadlessVariable + "=1.");
         }
         WpfTestHost.Run(() =>
         {
            bool syncLegacyControls = ThemeManager.SyncLegacyControls;
            var showcaseDark = new ResourceDictionary { Source = new Uri(ShowcaseDarkUri, UriKind.Absolute) };
            ThemeManager.SyncLegacyControls = true;
            Application.Current.Resources.MergedDictionaries.Add(showcaseDark);
            UrbanWindow window = null;
            try
            {
               ThemeManager.ApplyTheme(scenario == "dark-acrylicblur" ? UrbanThemeMode.Dark : UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
               switch (scenario)
               {
                  case "plain":
                     window = CreateGlassWindow();
                     window.Width = 640;
                     window.Height = 420;
                     window.Content = new System.Windows.Controls.Grid();
                     break;
                  case "sample":
                     window = new UrbanUI.Showcase.Pages.GlassSampleWindow();
                     break;
                  case "shell":
                     window = new UrbanUI.Showcase.MainWindow { Width = 1100, Height = 720 };
                     break;
                  default:
                     window = new UrbanWindow { Backdrop = WindowBackdropType.AcrylicBlur, Width = 640, Height = 420, Content = new System.Windows.Controls.Grid() };
                     break;
               }
               Show(window, new RecordingDwmApi(), FakeEnvironment(Win11_22H2));
               TestWindow.Pump();
               var target = scenario == "shell"
                  ? (System.Windows.Media.Visual)window.FindName("PageHost")
                  : (System.Windows.Media.Visual)window.Template.FindName("PART_ContentPresenter", window);
               Assert.IsNotNull(target, "the content element was found");

               List<PaintedLayer> layers = VisualLayers.BehindContent(window, target);
               TestContext.WriteLine(scenario + ": " + layers.Count + " painted layers behind the content");
               foreach (PaintedLayer layer in layers)
               {
                  TestContext.WriteLine("  " + layer);
               }
               PaintedLayer opaque = layers.FirstOrDefault(layer => layer.EffectiveAlpha > 0.5);
               Assert.IsNull(opaque, "First opaque layer behind the content: " + opaque);

               if (scenario == "sample")
               {
                  double windowArea = window.ActualWidth * window.ActualHeight;
                  PaintedLayer large = VisualLayers.All(target).FirstOrDefault(layer => layer.Area > windowArea * 0.2 && layer.EffectiveAlpha > 0.5);
                  Assert.IsNull(large, "Opaque layer covering more than 20% of the window inside the content: " + large);
               }
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
               Application.Current.Resources.MergedDictionaries.Remove(showcaseDark);
               ThemeManager.SyncLegacyControls = syncLegacyControls;
            }
         });
      }

      [TestMethod]
      public void CaptionStylesStayStandardWithGlass()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
            UrbanWindow window = CreateGlassWindow();
            try
            {
               IntPtr hwnd = Show(window, new RecordingDwmApi(), FakeEnvironment(Win11_22H2));
               Assert.AreEqual(WindowStyle.SingleBorderWindow, window.WindowStyle);
               Assert.IsFalse(window.AllowsTransparency);
               int style = GetWindowLong(hwnd, GWL_STYLE);
               Assert.AreEqual(WS_CAPTION, style & WS_CAPTION, "WS_CAPTION");
               Assert.AreEqual(WS_THICKFRAME, style & WS_THICKFRAME, "WS_THICKFRAME");
               Assert.AreEqual(WS_MINIMIZEBOX, style & WS_MINIMIZEBOX, "WS_MINIMIZEBOX");
               Assert.AreEqual(WS_MAXIMIZEBOX, style & WS_MAXIMIZEBOX, "WS_MAXIMIZEBOX");
               Assert.AreEqual(0, style & WS_SYSMENU, "WS_SYSMENU stays off");
               Assert.AreNotEqual(IntPtr.Zero, GetSystemMenu(hwnd, false), "the system menu exists");
               Assert.AreEqual(new Thickness(8), WindowChrome.GetWindowChrome(window).ResizeBorderThickness);

               window.Backdrop = WindowBackdropType.Mica;
               window.Backdrop = WindowBackdropType.AcrylicBlur;
               Assert.AreEqual(0, GetWindowLong(hwnd, GWL_STYLE) & WS_SYSMENU, "WS_SYSMENU stays off after a material switch");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }

      [TestMethod]
      public void CaptionButtonsHitTestWithGlass()
      {
         if (TestWindow.IsHeadless)
         {
            Assert.Inconclusive("The hit test needs a shown, laid-out window; it is skipped with " + TestWindow.HeadlessVariable + "=1.");
         }
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
            UrbanWindow window = CreateGlassWindow();
            try
            {
               IntPtr hwnd = Show(window, new RecordingDwmApi(), FakeEnvironment(Win11_22H2));
               TestWindow.Pump();
               Assert.AreEqual(Visibility.Visible, window.minimizeButton.Visibility, "minimize button");
               Assert.AreEqual(Visibility.Visible, window.maximizeButton.Visibility, "maximize button");
               Assert.AreEqual(Visibility.Visible, window.closeButton.Visibility, "close button");

               Assert.AreEqual(HTCLOSE, HitTest(window, hwnd, window.closeButton, out bool closeHandled), "close");
               Assert.IsTrue(closeHandled, "close is handled");
               Assert.AreEqual(HTMINBUTTON, HitTest(window, hwnd, window.minimizeButton, out bool minimizeHandled), "minimize");
               Assert.IsTrue(minimizeHandled, "minimize is handled");
               int maximize = HitTest(window, hwnd, window.maximizeButton, out bool maximizeHandled);
               if (OSVersionHelper.IsWindows11_OrGreater)
               {
                  Assert.AreEqual(HTMAXBUTTON, maximize, "maximize shows Snap Layouts");
                  Assert.IsTrue(maximizeHandled, "maximize is handled");
               }
               else
               {
                  Assert.IsFalse(maximizeHandled, "maximize is left to the client area before Windows 11");
               }
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }

      private static int HitTest(UrbanWindow window, IntPtr hwnd, FrameworkElement button, out bool handled)
      {
         Point centre = button.PointToScreen(new Point(button.ActualWidth / 2, button.ActualHeight / 2));
         int x = (int)Math.Round(centre.X);
         int y = (int)Math.Round(centre.Y);
         var lParam = new IntPtr((y << 16) | (x & 0xFFFF));
         handled = false;
         return window.NativeInterop.HwndSourceHook(hwnd, WM_NCHITTEST, IntPtr.Zero, lParam, ref handled).ToInt32();
      }

      [TestMethod]
      public void AccentGlassOptsInOnThisMachine()
      {
         if (OSVersionHelper.OSVersion < OSVersionHelper.Win10_1803)
         {
            Assert.Inconclusive("Acrylic blur needs Windows 10 1803 or later.");
         }
         if (!PersonalizationSettings.TransparencyEnabled || SystemParameters.HighContrast)
         {
            Assert.Inconclusive("Transparency effects are off or high contrast is on.");
         }
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
            var api = new ForwardingDwmApi();
            UrbanWindow window = CreateGlassWindow();
            window.DwmApi = api;
            try
            {
               window.ApplyTemplate();
               IntPtr hwnd = TestWindow.ShowWindow(window);
               foreach (string call in api.Calls)
               {
                  TestContext.WriteLine(call);
               }
               Assert.AreEqual(WindowBackdropType.AcrylicBlur, window.ActualBackdrop);
               CollectionAssert.Contains(api.Calls, "extend -1,-1,-1,-1 -> 0x00000000", "the frame is extended");
               Assert.IsTrue(api.Calls.Any(call => call.StartsWith("accent 4 ", StringComparison.Ordinal) && call.EndsWith("-> True", StringComparison.Ordinal)), "the acrylic accent call succeeds");
               CollectionAssert.Contains(api.Calls, "blurbehind True -> 0x00000000", "the client area opts in to per-pixel alpha");
               Assert.AreEqual((byte)0, HwndSource.FromHwnd(hwnd).CompositionTarget.BackgroundColor.A, "the composition target is transparent");
               Assert.AreEqual(WindowChromeHelper.AccentGlassFrame, GlassFrame(window));
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
   }
}
