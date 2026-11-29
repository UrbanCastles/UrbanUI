using System;
using System.Windows;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.Theming
{
   [TestClass]
   public class ThemeManagerTests
   {
      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }

      private static Color Resolve(string key)
      {
         var probe = new FrameworkElement();
         return ((SolidColorBrush)probe.FindResource(key)).Color;
      }

      [TestMethod]
      public void ApplyLightChangesResolvedBrushAndRaisesOnce()
      {
         WpfTestHost.Run(() =>
         {
            int raised = 0;
            ThemeChangedEventArgs last = null;
            EventHandler<ThemeChangedEventArgs> handler = (s, e) => { raised++; last = e; };
            ThemeManager.ThemeChanged += handler;
            try
            {
               Assert.AreEqual(Color.FromRgb(0x20, 0x20, 0x20), Resolve(UrbanResourceKeys.SurfaceWindowBrush));
               ThemeManager.ApplyTheme(UrbanThemeMode.Light);
               Assert.AreEqual(Color.FromRgb(0xF3, 0xF3, 0xF3), Resolve(UrbanResourceKeys.SurfaceWindowBrush));
               Assert.AreEqual(1, raised);
               Assert.AreEqual(UrbanThemeMode.Light, last.Mode);
               Assert.AreEqual(UrbanThemeMode.Light, last.ActualMode);
               Assert.AreEqual(UrbanThemeMode.Light, ThemeManager.ActualMode);
            }
            finally
            {
               ThemeManager.ThemeChanged -= handler;
            }
         });
      }

      [TestMethod]
      public void HighContrastUsesSystemColors()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.HighContrast);
            Assert.AreEqual(UrbanThemeMode.HighContrast, ThemeManager.ActualMode);
            Assert.AreEqual(SystemColors.WindowColor, Resolve(UrbanResourceKeys.SurfaceWindowBrush));
            Assert.AreEqual(SystemColors.HighlightColor, Resolve(UrbanResourceKeys.AccentBrush));
         });
      }

      [TestMethod]
      public void SetAccentUpdatesAccentFamilyAndForcesOpaqueAlpha()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.SetAccent(Color.FromArgb(40, 0x00, 0x67, 0xC0));
            Assert.AreEqual(Color.FromRgb(0x00, 0x67, 0xC0), ThemeManager.Accent);
            Assert.AreEqual(Color.FromRgb(0x00, 0x67, 0xC0), Resolve(UrbanResourceKeys.AccentBrush));
            Assert.AreEqual(0x26, Resolve(UrbanResourceKeys.AccentSubtleBrush).A);
            Assert.AreNotEqual(Resolve(UrbanResourceKeys.AccentBrush), Resolve(UrbanResourceKeys.AccentHoverBrush));
         });
      }

      [TestMethod]
      public void SystemModeFollowsTheInjectedReaders()
      {
         WpfTestHost.Run(() =>
         {
            Func<bool?> lightReader = ThemeManager.AppsUseLightThemeReader;
            Func<bool> contrastReader = ThemeManager.HighContrastReader;
            try
            {
               bool? light = true;
               bool contrast = false;
               ThemeManager.AppsUseLightThemeReader = () => light;
               ThemeManager.HighContrastReader = () => contrast;

               ThemeManager.ApplyTheme(UrbanThemeMode.System);
               Assert.AreEqual(UrbanThemeMode.System, ThemeManager.Mode);
               Assert.AreEqual(UrbanThemeMode.Light, ThemeManager.ActualMode);

               light = false;
               ThemeManager.RefreshSystemMode();
               Assert.AreEqual(UrbanThemeMode.Dark, ThemeManager.ActualMode);
               Assert.AreEqual(UrbanThemeMode.System, ThemeManager.Mode);

               light = null;
               ThemeManager.RefreshSystemMode();
               Assert.AreEqual(UrbanThemeMode.Dark, ThemeManager.ActualMode);

               contrast = true;
               ThemeManager.RefreshSystemMode();
               Assert.AreEqual(UrbanThemeMode.HighContrast, ThemeManager.ActualMode);
            }
            finally
            {
               ThemeManager.AppsUseLightThemeReader = lightReader;
               ThemeManager.HighContrastReader = contrastReader;
            }
         });
      }

      [TestMethod]
      public void MissingControlsDictionaryThrows()
      {
         WpfTestHost.RunWithoutAppResources(() =>
         {
            var ex = Assert.ThrowsException<InvalidOperationException>(() => ThemeManager.ApplyTheme(UrbanThemeMode.Light));
            StringAssert.Contains(ex.Message, "ControlsDictionary");
            Assert.ThrowsException<InvalidOperationException>(() => ThemeManager.SetAccent(Colors.Red));
            Assert.ThrowsException<InvalidOperationException>(() => ThemeManager.CreateLegacyTheme());
         });
      }

      [TestMethod]
      public void SyncLegacyControlsPushesToWindows()
      {
         WpfTestHost.Run(() =>
         {
            var window = new Window();
            try
            {
               ThemeManager.SyncLegacyControls = true;
               ThemeManager.ApplyTheme(UrbanThemeMode.Light);
               Theme pushed = ThemeManager.GetTheme(window);
               Assert.IsNotNull(pushed);
               Assert.AreEqual("urbanui-light", pushed.Key);
               Assert.IsFalse(pushed.IsDarkTheme);
            }
            finally
            {
               window.Close();
            }
         });
      }

      [TestMethod]
      public void WindowsAreLeftAloneWhenSyncIsOff()
      {
         WpfTestHost.Run(() =>
         {
            var window = new Window();
            try
            {
               ThemeManager.ApplyTheme(UrbanThemeMode.Light);
               Assert.IsNull(ThemeManager.GetTheme(window));
            }
            finally
            {
               window.Close();
            }
         });
      }

      [TestMethod]
      public void ControlsDictionaryPropertiesDriveThemeManager()
      {
         WpfTestHost.Run(() =>
         {
            var dictionary = new UrbanUI.WPF.Controls.ControlsDictionary();
            Assert.AreEqual(UrbanThemeMode.Dark, dictionary.Theme);
            Assert.AreEqual(ThemeTestSupport.DefaultAccent, dictionary.Accent);
            Assert.IsFalse(dictionary.StyleNativeControls);
            dictionary.Accent = Color.FromArgb(5, 1, 2, 3);
            Assert.AreEqual(255, dictionary.Accent.A);
            dictionary.Theme = UrbanThemeMode.Light;
            Assert.AreEqual(UrbanThemeMode.Light, ThemeManager.Mode);
            Assert.AreEqual(Color.FromRgb(0xF3, 0xF3, 0xF3), (Color)dictionary[UrbanResourceKeys.SurfaceWindowColor]);
         });
      }
   }
}
