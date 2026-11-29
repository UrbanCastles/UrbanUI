using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.Theming
{
   [TestClass]
   public class LegacyBridgeTests
   {
      private sealed class ThemedBorder : Border, ITheme
      {
         internal int Calls;
         internal Theme Received;
         internal bool? UpdateContent;

         public void SetThemeUI(Theme theme, bool UpdateContentThemes = false)
         {
            Calls++;
            Received = theme;
            UpdateContent = UpdateContentThemes;
         }

         public Theme GetTheme()
         {
            return Received;
         }
      }

      private static Theme MakeTheme(bool dark, string background, string marker)
      {
         Func<string, Brush> brush = hex => new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
         return new Theme
         {
            IsDarkTheme = dark,
            ThemeBackground = brush(background),
            ThemeForeground = brush("#010101"),
            MenuFocusMarkerColor = brush(marker),
            MenuHighlightBackground = brush("#0A0B0C"),
            ItemHighlightBackground = brush("#0D0E0F")
         };
      }

      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }

      [TestMethod]
      public void InheritedThemeReachesDescendantsIncludingLateOnes()
      {
         WpfTestHost.Run(() =>
         {
            var root = new StackPanel();
            var early = new ThemedBorder();
            root.Children.Add(early);
            var theme = new Theme { Key = "t" };
            ThemeManager.SetTheme(root, theme);
            Assert.AreSame(theme, early.Received);
            Assert.AreEqual(true, early.UpdateContent);

            var late = new ThemedBorder();
            root.Children.Add(late);
            Assert.AreSame(theme, late.Received);

            int before = early.Calls;
            ThemeManager.SetTheme(root, null);
            Assert.AreEqual(before, early.Calls);
         });
      }

      [TestMethod]
      public void ApplyLegacyThemeMapsBrushesAndAccent()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyLegacyTheme(MakeTheme(false, "#112233", "#FF0000"));
            var probe = new FrameworkElement();
            Assert.AreEqual(UrbanThemeMode.Light, ThemeManager.ActualMode);
            Assert.AreEqual(Color.FromRgb(0xFF, 0, 0), ThemeManager.Accent);
            Assert.AreEqual(Color.FromRgb(0x11, 0x22, 0x33), ((SolidColorBrush)probe.FindResource(UrbanResourceKeys.SurfaceWindowBrush)).Color);
            Assert.AreEqual(Color.FromRgb(1, 1, 1), ((SolidColorBrush)probe.FindResource(UrbanResourceKeys.TextPrimaryBrush)).Color);
            Assert.AreEqual(Color.FromRgb(0x0A, 0x0B, 0x0C), ((SolidColorBrush)probe.FindResource(UrbanResourceKeys.ControlFillHoverBrush)).Color);
            Assert.AreEqual(Color.FromRgb(0xFF, 0, 0), ((SolidColorBrush)probe.FindResource(UrbanResourceKeys.AccentBrush)).Color);
         });
      }

      [TestMethod]
      public void ApplyLegacyThemeKeepsNonSolidBrushesInBrushKeysOnly()
      {
         WpfTestHost.Run(() =>
         {
            Theme theme = MakeTheme(true, "#112233", "#00FF00");
            theme.ThemeBackground = new LinearGradientBrush(Colors.Navy, Colors.Black, 90);
            ThemeManager.ApplyLegacyTheme(theme);
            var probe = new FrameworkElement();
            Assert.IsInstanceOfType(probe.FindResource(UrbanResourceKeys.SurfaceWindowBrush), typeof(LinearGradientBrush));
            Assert.AreEqual(Color.FromRgb(0x20, 0x20, 0x20), (Color)probe.FindResource(UrbanResourceKeys.SurfaceWindowColor));
         });
      }

      [TestMethod]
      public void CreateLegacyThemeRoundTrips()
      {
         WpfTestHost.Run(() =>
         {
            Theme dark = ThemeManager.CreateLegacyTheme();
            Assert.AreEqual("urbanui-dark", dark.Key);
            Assert.AreEqual("UrbanUI Dark", dark.Name);
            Assert.IsTrue(dark.IsDarkTheme);
            Assert.IsTrue(dark.ThemeBackground.IsFrozen);
            Assert.AreEqual(Color.FromRgb(0x20, 0x20, 0x20), ((SolidColorBrush)dark.ThemeBackground).Color);

            ThemeManager.ApplyTheme(UrbanThemeMode.Light);
            Theme light = ThemeManager.CreateLegacyTheme();
            Assert.AreEqual("urbanui-light", light.Key);
            Assert.IsFalse(light.IsDarkTheme);

            ThemeManager.ApplyLegacyTheme(light);
            Theme again = ThemeManager.CreateLegacyTheme();
            Assert.AreEqual("urbanui-light", again.Key);
            Assert.AreEqual(((SolidColorBrush)light.ThemeBackground).Color, ((SolidColorBrush)again.ThemeBackground).Color);
            Assert.AreEqual(((SolidColorBrush)light.ItemForeground).Color, ((SolidColorBrush)again.ItemForeground).Color);
         });
      }

      [TestMethod]
      public void ApplyLegacyThemeRejectsNull()
      {
         WpfTestHost.Run(() => Assert.ThrowsException<ArgumentNullException>(() => ThemeManager.ApplyLegacyTheme(null)));
      }

      [TestMethod]
      public void ChangeThemeOfPagesSetsEveryWindow()
      {
         WpfTestHost.Run(() =>
         {
            var first = new Window();
            var second = new Window();
            try
            {
               var theme = new Theme { Key = "pages" };
               ThemeChanger.ChangeThemeOfPages(theme);
               Assert.AreSame(theme, ThemeManager.GetTheme(first));
               Assert.AreSame(theme, ThemeManager.GetTheme(second));
            }
            finally
            {
               first.Close();
               second.Close();
            }
         });
      }
   }
}
