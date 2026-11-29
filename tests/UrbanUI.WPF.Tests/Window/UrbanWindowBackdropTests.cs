using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Markup;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Win32.Helper;
namespace UrbanUI.WPF.Tests.Windowing
{
   [TestClass]
   [TestCategory("Hwnd")]
   public class UrbanWindowBackdropTests
   {
      private static UrbanWindow CreateWithHandle(WindowBackdropType backdrop)
      {
         var window = new UrbanWindow { Backdrop = backdrop };
         window.ApplyTemplate();
         new WindowInteropHelper(window).EnsureHandle();
         return window;
      }

      private static void RequireMicaSupport()
      {
         if (OSVersionHelper.OSVersion < OSVersionHelper.Win11)
         {
            Assert.Inconclusive("Mica needs Windows 11.");
         }
         if (!PersonalizationSettings.TransparencyEnabled || SystemParameters.HighContrast)
         {
            Assert.Inconclusive("Transparency effects are off or high contrast is on.");
         }
      }

      [TestMethod]
      public void MicaIsActiveOnWindows11()
      {
         RequireMicaSupport();
         WpfTestHost.Run(() =>
         {
            UrbanWindow window = CreateWithHandle(WindowBackdropType.Mica);
            try
            {
               Assert.AreEqual(WindowBackdropType.Mica, window.ActualBackdrop);
               Assert.IsTrue(window.IsBackdropActive);
               Assert.AreEqual(0.0, window.ActualBackdropTintOpacity);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }

      [TestMethod]
      public void BackdropCanBeSwitchedAtRuntime()
      {
         RequireMicaSupport();
         WpfTestHost.Run(() =>
         {
            UrbanWindow window = CreateWithHandle(WindowBackdropType.Mica);
            try
            {
               window.Backdrop = WindowBackdropType.Acrylic;
               Assert.AreEqual(WindowBackdropType.Acrylic, window.ActualBackdrop);
               Assert.IsTrue(window.IsBackdropActive);
               window.Backdrop = WindowBackdropType.None;
               Assert.AreEqual(WindowBackdropType.None, window.ActualBackdrop);
               Assert.IsFalse(window.IsBackdropActive);
               Assert.AreEqual(1.0, window.ActualBackdropTintOpacity);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }

      [TestMethod]
      public void ExplicitTintOpacityOverridesTheAutomaticValue()
      {
         RequireMicaSupport();
         WpfTestHost.Run(() =>
         {
            UrbanWindow window = CreateWithHandle(WindowBackdropType.Mica);
            try
            {
               window.BackdropTintOpacity = 0.35;
               Assert.AreEqual(0.35, window.ActualBackdropTintOpacity);
               window.BackdropTintOpacity = double.NaN;
               Assert.AreEqual(0.0, window.ActualBackdropTintOpacity);
               window.Backdrop = WindowBackdropType.None;
               window.BackdropTintOpacity = 0.35;
               Assert.AreEqual(1.0, window.ActualBackdropTintOpacity);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }

      [TestMethod]
      public void BackdropTintOpacityIsCoercedAndValidated()
      {
         WpfTestHost.Run(() =>
         {
            var window = new UrbanWindow();
            try
            {
               Assert.IsTrue(double.IsNaN(window.BackdropTintOpacity));
               window.BackdropTintOpacity = 2.5;
               Assert.AreEqual(1.0, window.BackdropTintOpacity);
               window.BackdropTintOpacity = -3;
               Assert.AreEqual(0.0, window.BackdropTintOpacity);
               window.BackdropTintOpacity = 0.4;
               Assert.AreEqual(0.4, window.BackdropTintOpacity);
               Assert.ThrowsException<ArgumentException>(() => window.BackdropTintOpacity = double.PositiveInfinity);
               Assert.ThrowsException<ArgumentException>(() => window.BackdropTintOpacity = double.NegativeInfinity);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }

      [TestMethod]
      public void UndefinedBackdropValueIsRejected()
      {
         WpfTestHost.Run(() =>
         {
            var window = new UrbanWindow();
            try
            {
               Assert.ThrowsException<ArgumentException>(() => window.Backdrop = (WindowBackdropType)99);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void TwoWindowsHaveIndependentChromeHelpers()
      {
         WpfTestHost.Run(() =>
         {
            UrbanWindow first = CreateWithHandle(WindowBackdropType.None);
            UrbanWindow second = CreateWithHandle(WindowBackdropType.None);
            try
            {
               Assert.IsNotNull(first.ChromeHelper);
               Assert.IsNotNull(second.ChromeHelper);
               Assert.AreNotSame(first.ChromeHelper, second.ChromeHelper);
               Assert.AreEqual(new WindowInteropHelper(first).Handle, first.ChromeHelper.Hwnd);
               Assert.AreEqual(new WindowInteropHelper(second).Handle, second.ChromeHelper.Hwnd);
               Assert.AreNotEqual(first.ChromeHelper.Hwnd, second.ChromeHelper.Hwnd);
            }
            finally
            {
               WpfTestHost.CloseWindow(first);
               WpfTestHost.CloseWindow(second);
            }
         });
      }

      [TestMethod]
      public void CloseReleasesTheChromeHelper()
      {
         WpfTestHost.Run(() =>
         {
            UrbanWindow window = CreateWithHandle(WindowBackdropType.None);
            Assert.IsNotNull(window.ChromeHelper);
            WpfTestHost.CloseWindow(window);
            Assert.IsNull(window.ChromeHelper);
         });
      }

      [TestMethod]
      public void AppLevelImplicitStyleBackdropIsApplied()
      {
         WpfTestHost.Run(() =>
         {
            Application app = Application.Current;
            const string xaml = "<ResourceDictionary xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
                                "xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\" " +
                                "xmlns:urban=\"https://github.com/UrbanCastles/UrbanUI\">" +
                                "<Style TargetType=\"{x:Type urban:UrbanWindow}\" BasedOn=\"{StaticResource {x:Type urban:UrbanWindow}}\">" +
                                "<Setter Property=\"Backdrop\" Value=\"Mica\"/></Style></ResourceDictionary>";
            var dictionary = (ResourceDictionary)XamlReader.Parse(xaml);
            app.Resources.MergedDictionaries.Add(dictionary);
            UrbanWindow window = null;
            try
            {
               window = new UrbanWindow();
               window.ApplyTemplate();
               Assert.AreEqual(WindowBackdropType.Mica, window.Backdrop);
            }
            finally
            {
               app.Resources.MergedDictionaries.Remove(dictionary);
               WpfTestHost.CloseWindow(window);
            }
         });
      }
   }
}