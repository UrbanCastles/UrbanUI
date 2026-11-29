using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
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
   /// <summary>The Glass theme mode and the <c>UrbanUI.Style.GlassWindow</c> window style.</summary>
   [TestClass]
   [TestCategory("Hwnd")]
   public class GlassPresetTests
   {
      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }
      private static Color Composite(Color top, Color under)
      {
         double a = top.A / 255.0;
         return Color.FromRgb((byte)Math.Round(top.R * a + under.R * (1 - a)), (byte)Math.Round(top.G * a + under.G * (1 - a)), (byte)Math.Round(top.B * a + under.B * (1 - a)));
      }
      private static Color Opaque(Color color, double opacity)
      {
         color.A = (byte)Math.Round(color.A * opacity);
         return color;
      }
      [TestMethod]
      public void GlassPaletteDefinesTheSameKeysAsDark()
      {
         WpfTestHost.Run(() =>
         {
            ResourceDictionary dark = ThemeTestSupport.LoadPalette("Dark");
            ResourceDictionary glass = ThemeTestSupport.LoadPalette("Glass");
            var darkKeys = dark.MergedDictionaries[1].Keys.Cast<object>().Select(k => k.ToString()).OrderBy(k => k).ToList();
            var glassKeys = glass.MergedDictionaries[1].Keys.Cast<object>().Select(k => k.ToString()).OrderBy(k => k).ToList();
            CollectionAssert.AreEqual(darkKeys, glassKeys);
         });
      }
      [TestMethod]
      public void GlassModeLoadsTheGlassPaletteAndKeepsTheAccent()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
            Assert.AreEqual(UrbanThemeMode.Glass, ThemeManager.ActualMode);
            var fill = (Color)Application.Current.FindResource(UrbanResourceKeys.ControlFillColor);
            Assert.IsTrue(fill.A < 64, "translucent control fill");
            var divider = (Color)Application.Current.FindResource(UrbanResourceKeys.DividerColor);
            Assert.IsTrue(divider.A >= 0x10 && divider.A <= 0x20, "divider is 6-12% white");
            Assert.AreEqual(ThemeTestSupport.DefaultAccent, (Color)Application.Current.FindResource(UrbanResourceKeys.AccentColor));
            Assert.IsTrue(ThemeManager.CreateLegacyTheme().IsDarkTheme);
         });
      }
      [TestMethod]
      public void GlassWindowStyleAppliesTheLookAndStaysGlassWhenInactive()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
            var api = new RecordingDwmApi();
            var window = new UrbanWindow();
            window.SetResourceReference(FrameworkElement.StyleProperty, "UrbanUI.Style.GlassWindow");
            window.DwmApi = api;
            window.EnvironmentReader = w => new BackdropEnvironment(Version.Parse("10.0.22621"), true, false, false);
            window.ApplyTemplate();
            try
            {
               TestWindow.ShowWindow(window);
               Assert.AreEqual(WindowBackdropType.AcrylicBlur, window.ActualBackdrop);
               Assert.IsTrue(window.IsBackdropActive);
               Assert.AreEqual(0.4, window.ActualBackdropTintOpacity, 1e-9);
               Assert.AreEqual(new Thickness(1), window.BorderThickness);
               Assert.AreSame(window.FindResource(UrbanResourceKeys.GlassStrokeBrush), window.BorderBrush);
               var tint = window.ActualBackdropTint as LinearGradientBrush;
               Assert.IsNotNull(tint, "the tint is a diagonal gradient");
               Assert.AreEqual(new Point(0, 0), tint.StartPoint);
               Assert.AreEqual(new Point(1, 1), tint.EndPoint);
               Color start = tint.GradientStops[0].Color;
               Color end = tint.GradientStops[1].Color;
               Assert.IsTrue(start.A < end.A, "lighter and more see-through at the top left");
               Assert.AreEqual(0, api.AccentCalls.Count(c => c.Item1 == 0), "no call turns the accent off, so the glass stays when the window is inactive");
               window.Backdrop = WindowBackdropType.None;
               Assert.IsFalse(window.ActualBackdropTint is LinearGradientBrush, "a solid window draws a flat background");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      /// <summary>Over a dark wallpaper the text on the glass reads at 4.5:1 and the divider stays faint, over the tint composited as the window draws it.</summary>
      [DataTestMethod]
      [DataRow(0x00, 0x00, 0x00)]
      [DataRow(0x1F, 0x3B, 0x66)]
      [DataRow(0x40, 0x5A, 0x86)]
      public void TextOnGlassPassesOverDarkWallpapers(int r, int g, int b)
      {
         WpfTestHost.Run(() =>
         {
            ResourceDictionary palette = ThemeTestSupport.LoadPalette("Glass");
            Color under = Color.FromRgb((byte)r, (byte)g, (byte)b);
            Color start = Opaque(ThemeTestSupport.GetColor(palette, UrbanResourceKeys.SurfaceWindowColor), 0.4 * 0.6);
            Color end = Opaque(ThemeTestSupport.GetColor(palette, UrbanResourceKeys.GlassTintEndColor), 0.4);
            foreach (Color tint in new[] { start, end })
            {
               Color surface = Composite(tint, under);
               Color primary = Composite(ThemeTestSupport.GetColor(palette, UrbanResourceKeys.TextPrimaryColor), surface);
               Color secondary = Composite(ThemeTestSupport.GetColor(palette, UrbanResourceKeys.TextSecondaryColor), surface);
               Color layerOver = Composite(ThemeTestSupport.GetColor(palette, UrbanResourceKeys.SurfaceLayerColor), surface);
               Assert.IsTrue(ColorMath.ContrastRatio(primary, surface) >= 4.5, "primary text on " + under);
               Assert.IsTrue(ColorMath.ContrastRatio(secondary, surface) >= 4.5, "secondary text on " + under);
               Assert.IsTrue(ColorMath.ContrastRatio(secondary, layerOver) >= 4.5, "secondary text on a layer over " + under);
            }
         });
      }
      [DataTestMethod]
      [DataRow(0x00, 0x00, 0x00)]
      [DataRow(0xFF, 0xFF, 0xFF)]
      public void CodeTokensPassOverTheTranslucentCodeBackground(int r, int g, int b)
      {
         WpfTestHost.Run(() =>
         {
            ResourceDictionary palette = ThemeTestSupport.LoadPalette("Glass");
            Color surface = Composite(Opaque(ThemeTestSupport.GetColor(palette, UrbanResourceKeys.GlassTintEndColor), 0.4), Color.FromRgb((byte)r, (byte)g, (byte)b));
            Color background = Composite(ThemeTestSupport.GetColor(palette, UrbanResourceKeys.CodeBackgroundColor), surface);
            string[] colors =
            {
               UrbanResourceKeys.CodeForegroundColor, UrbanResourceKeys.CodeLineNumberColor, UrbanResourceKeys.CodeElementColor, UrbanResourceKeys.CodeAttributeColor,
               UrbanResourceKeys.CodeStringColor, UrbanResourceKeys.CodeMarkupExtensionColor, UrbanResourceKeys.CodeCommentColor, UrbanResourceKeys.CodePunctuationColor,
               UrbanResourceKeys.CodeKeywordColor, UrbanResourceKeys.CodeNumberColor, UrbanResourceKeys.CodePropertyColor, UrbanResourceKeys.CodeOperatorColor,
               UrbanResourceKeys.CodeTypeColor, UrbanResourceKeys.CodeEntityColor
            };
            foreach (string key in colors)
            {
               double ratio = ColorMath.ContrastRatio(ThemeTestSupport.GetColor(palette, key), background);
               Assert.IsTrue(ratio >= 4.5, key + " has contrast " + ratio.ToString("F2"));
            }
         });
      }
      [TestMethod]
      public void ShowcaseShellTurnsIntoAcrylicGlassInGlassMode()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
            var window = new UrbanUI.Showcase.MainWindow();
            try
            {
               Assert.AreEqual(WindowBackdropType.AcrylicBlur, window.Backdrop);
               Assert.AreEqual(0.4, window.BackdropTintOpacity, 1e-9);
               Assert.IsNotNull(window.BackdropTintEnd);
               Assert.AreEqual(new Thickness(1), window.BorderThickness);
               ThemeManager.ApplyTheme(UrbanThemeMode.Dark, ThemeTestSupport.DefaultAccent);
               Assert.IsNull(window.BackdropTintEnd);
               Assert.AreEqual(new Thickness(0), window.BorderThickness);
               ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
               Assert.AreEqual(WindowBackdropType.AcrylicBlur, window.Backdrop);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      /// <summary>A light wallpaper is the known weak case of the preset. The lightest stand-in must still keep primary text above 2.5:1; pick a darker tint for such wallpapers.</summary>
      [TestMethod]
      public void TextOnGlassOverALightWallpaperStaysAboveTheFloor()
      {
         WpfTestHost.Run(() =>
         {
            ResourceDictionary palette = ThemeTestSupport.LoadPalette("Glass");
            Color surface = Composite(Opaque(ThemeTestSupport.GetColor(palette, UrbanResourceKeys.GlassTintEndColor), 0.4), Colors.White);
            Color primary = ThemeTestSupport.GetColor(palette, UrbanResourceKeys.TextPrimaryColor);
            Assert.IsTrue(ColorMath.ContrastRatio(primary, surface) >= 2.5);
         });
      }
   }
}
