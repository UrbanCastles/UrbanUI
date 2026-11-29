using System;
using System.Linq;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Win32.Helper;

namespace UrbanUI.WPF.Tests.Windowing
{
   [TestClass]
   [TestCategory("Hwnd")]
   public class UrbanWindowMaterialTests
   {
      private const string Win10_1709 = "10.0.16299";
      private const string Win11_22H2 = "10.0.22621";
      private const int WM_ENTERSIZEMOVE = 0x0231;
      private const int WM_EXITSIZEMOVE = 0x0232;

      private static UrbanWindow CreateWithHandle(WindowBackdropType backdrop, RecordingDwmApi api, string os = Win11_22H2)
      {
         var window = new UrbanWindow { Backdrop = backdrop };
         window.DwmApi = api;
         window.EnvironmentReader = w => new BackdropEnvironment(Version.Parse(os), true, false, false);
         window.ApplyTemplate();
         new WindowInteropHelper(window).EnsureHandle();
         return window;
      }

      private static void WithWindow(WindowBackdropType backdrop, RecordingDwmApi api, Action<UrbanWindow> body, string os = Win11_22H2)
      {
         UrbanWindow window = null;
         try
         {
            window = CreateWithHandle(backdrop, api, os);
            body(window);
         }
         finally
         {
            WpfTestHost.CloseWindow(window);
         }
      }

      private static bool SendSizeMove(UrbanWindow window, int message)
      {
         bool handled = true;
         IntPtr hwnd = new WindowInteropHelper(window).Handle;
         window.NativeInterop.HwndSourceHook(hwnd, message, IntPtr.Zero, IntPtr.Zero, ref handled);
         return handled;
      }

      [TestMethod]
      public void AcrylicBlurMakesExactlyOneAccentCall()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            WithWindow(WindowBackdropType.AcrylicBlur, api, window =>
            {
               CollectionAssert.AreEqual(new[] { (4, 0, 0x01000000u) }, api.AccentCalls);
               Assert.AreEqual(WindowBackdropType.AcrylicBlur, window.ActualBackdrop);
               Assert.IsTrue(window.IsBackdropActive);
               Assert.AreEqual(0.5, window.ActualBackdropTintOpacity);
               Assert.AreEqual(1, api.FrameExtensions);
            });
         });
      }

      [DataTestMethod]
      [DataRow(WindowBackdropType.Blur, 3, 0, 0.6)]
      [DataRow(WindowBackdropType.Transparent, 2, 2, 0.3)]
      public void BlurAndTransparentMakeTheirAccentCall(WindowBackdropType backdrop, int state, int flags, double tint)
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            WithWindow(backdrop, api, window =>
            {
               CollectionAssert.AreEqual(new[] { (state, flags, 0u) }, api.AccentCalls);
               Assert.AreEqual(backdrop, window.ActualBackdrop);
               Assert.IsTrue(window.IsBackdropActive);
               Assert.AreEqual(tint, window.ActualBackdropTintOpacity);
            });
         });
      }

      [TestMethod]
      public void AcrylicBlurBefore1803ResultsInBlur()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            WithWindow(WindowBackdropType.AcrylicBlur, api, window =>
            {
               CollectionAssert.AreEqual(new[] { (3, 0, 0u) }, api.AccentCalls);
               Assert.AreEqual(WindowBackdropType.Blur, window.ActualBackdrop);
               Assert.AreEqual(0.6, window.ActualBackdropTintOpacity);
            }, Win10_1709);
         });
      }

      [TestMethod]
      public void SizeMoveSwapsAcrylicBlurOnceEachWay()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            WithWindow(WindowBackdropType.AcrylicBlur, api, window =>
            {
               api.AccentCalls.Clear();
               Assert.IsFalse(SendSizeMove(window, WM_ENTERSIZEMOVE));
               Assert.IsFalse(SendSizeMove(window, WM_ENTERSIZEMOVE));
               CollectionAssert.AreEqual(new[] { (3, 0, 0x01000000u) }, api.AccentCalls);
               Assert.IsFalse(SendSizeMove(window, WM_EXITSIZEMOVE));
               Assert.IsFalse(SendSizeMove(window, WM_EXITSIZEMOVE));
               CollectionAssert.AreEqual(new[] { (3, 0, 0x01000000u), (4, 0, 0x01000000u) }, api.AccentCalls);
            });
         });
      }

      [DataTestMethod]
      [DataRow(WindowBackdropType.Mica)]
      [DataRow(WindowBackdropType.Acrylic)]
      [DataRow(WindowBackdropType.Blur)]
      [DataRow(WindowBackdropType.Transparent)]
      public void SizeMoveMakesNoCallForOtherMaterials(WindowBackdropType backdrop)
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            WithWindow(backdrop, api, window =>
            {
               int accentCalls = api.AccentCalls.Count;
               int attributeCalls = api.AttributeCalls.Count;
               Assert.IsFalse(SendSizeMove(window, WM_ENTERSIZEMOVE));
               Assert.IsFalse(SendSizeMove(window, WM_EXITSIZEMOVE));
               Assert.AreEqual(accentCalls, api.AccentCalls.Count);
               Assert.AreEqual(attributeCalls, api.AttributeCalls.Count);
            });
         });
      }

      [TestMethod]
      public void ReapplyingDuringAMoveKeepsTheLightState()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            WithWindow(WindowBackdropType.AcrylicBlur, api, window =>
            {
               SendSizeMove(window, WM_ENTERSIZEMOVE);
               window.Backdrop = WindowBackdropType.Blur;
               window.Backdrop = WindowBackdropType.AcrylicBlur;
               Assert.AreEqual((3, 0, 0x01000000u), api.AccentCalls.Last());
               Assert.AreEqual(WindowBackdropType.AcrylicBlur, window.ActualBackdrop);
            });
         });
      }

      [TestMethod]
      public void SwitchingToMicaDuringAMoveResetsTheAccentWithoutASwap()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            WithWindow(WindowBackdropType.AcrylicBlur, api, window =>
            {
               SendSizeMove(window, WM_ENTERSIZEMOVE);
               api.AccentCalls.Clear();
               window.Backdrop = WindowBackdropType.Mica;
               CollectionAssert.AreEqual(new[] { (0, 0, 0u) }, api.AccentCalls);
               Assert.AreEqual(WindowBackdropType.Mica, window.ActualBackdrop);
               SendSizeMove(window, WM_EXITSIZEMOVE);
               CollectionAssert.AreEqual(new[] { (0, 0, 0u) }, api.AccentCalls);
            });
         });
      }

      [TestMethod]
      public void ActualBackdropTintUsesBackdropTintWhileActive()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            WithWindow(WindowBackdropType.AcrylicBlur, api, window =>
            {
               var background = new SolidColorBrush(Colors.DarkSlateGray);
               var tint = new SolidColorBrush(Colors.MidnightBlue);
               window.Background = background;
               Assert.AreSame(background, window.ActualBackdropTint);
               window.BackdropTint = tint;
               Assert.AreSame(tint, window.ActualBackdropTint);
               window.Backdrop = WindowBackdropType.None;
               Assert.AreSame(background, window.ActualBackdropTint);
               window.Backdrop = WindowBackdropType.AcrylicBlur;
               Assert.AreSame(tint, window.ActualBackdropTint);
               window.BackdropTint = null;
               Assert.AreSame(background, window.ActualBackdropTint);
            });
         });
      }

      [TestMethod]
      public void AcrylicBlurIsActiveOnThisMachine()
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
            var window = new UrbanWindow { Backdrop = WindowBackdropType.AcrylicBlur };
            try
            {
               window.ApplyTemplate();
               new WindowInteropHelper(window).EnsureHandle();
               Assert.AreEqual(WindowBackdropType.AcrylicBlur, window.ActualBackdrop);
               Assert.IsTrue(window.IsBackdropActive);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
   }
}
