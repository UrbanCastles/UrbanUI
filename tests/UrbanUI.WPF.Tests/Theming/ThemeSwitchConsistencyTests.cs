using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Theming
{
   [TestClass]
   public class ThemeSwitchConsistencyTests
   {
      private static readonly Color Accent = Color.FromRgb(0x1F, 0x5F, 0xD1);
      [TestCleanup]
      public void Cleanup()
      {
         WpfTestHost.Run(() =>
         {
            foreach (ThemeDefinition theme in ThemeManager.AvailableThemes.Skip(3).ToList())
            {
               ThemeManager.UnregisterTheme(theme.Key);
            }
         });
         ThemeTestSupport.Reset();
      }
      private static List<string> PaletteKeys()
      {
         return ThemeTestSupport.LoadPalette("Dark").MergedDictionaries[1].Keys.OfType<string>().ToList();
      }
      /// <summary>Resolves every palette color and brush key the way a control would, through the application resources.</summary>
      private static Dictionary<string, string> Snapshot()
      {
         var probe = new FrameworkElement();
         var result = new Dictionary<string, string>();
         foreach (string key in PaletteKeys())
         {
            object value = probe.TryFindResource(key);
            Assert.IsNotNull(value, "Key '" + key + "' does not resolve.");
            result[key] = value is SolidColorBrush brush ? brush.Color.ToString() : value.ToString();
         }
         return result;
      }
      private static void AssertSame(Dictionary<string, string> expected, Dictionary<string, string> actual, string label)
      {
         List<string> differences = expected.Keys.Where(k => expected[k] != actual[k]).Select(k => k + ": expected " + expected[k] + " but was " + actual[k]).ToList();
         Assert.AreEqual(0, differences.Count, label + Environment.NewLine + string.Join(Environment.NewLine, differences));
      }
      private static ThemeDefinition Daylight()
      {
         return ThemeDefinition.Parse("{ \"format\": 1, \"key\": \"daylight\", \"name\": \"Daylight\", \"base\": \"Light\", \"accent\": \"#1F5FD1\", \"tokens\": { \"Surface.Window\": \"#FBFCFE\", \"Surface.Layer\": \"#EEF2FA\", \"Text.Primary\": \"#1D2433\", \"Text.Secondary\": \"#38425A\" } }");
      }
      private static ThemeDefinition Plain(UrbanThemeMode mode)
      {
         return new ThemeDefinition("plain-" + mode, "Plain " + mode, mode, Accent);
      }
      [TestMethod]
      public void DarkThenLightLeavesNoStaleKeys()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.Light, Accent);
            Dictionary<string, string> direct = Snapshot();
            ThemeManager.ApplyTheme(UrbanThemeMode.Dark, Accent);
            ThemeManager.ApplyTheme(UrbanThemeMode.Light, Accent);
            AssertSame(direct, Snapshot(), "Dark then Light");
            ThemeManager.ApplyTheme(UrbanThemeMode.Dark, Accent);
            Dictionary<string, string> dark = Snapshot();
            ThemeManager.ApplyTheme(UrbanThemeMode.Light, Accent);
            ThemeManager.ApplyTheme(UrbanThemeMode.Dark, Accent);
            AssertSame(dark, Snapshot(), "Light then Dark");
         });
      }
      [TestMethod]
      public void EveryPaletteKeyFollowsTheMode()
      {
         WpfTestHost.Run(() =>
         {
            foreach (string name in new[] { "Dark", "Light" })
            {
               ThemeManager.ApplyTheme(name == "Dark" ? UrbanThemeMode.Light : UrbanThemeMode.Dark, Accent);
               ThemeManager.ApplyTheme(name == "Dark" ? UrbanThemeMode.Dark : UrbanThemeMode.Light, Accent);
               System.Windows.ResourceDictionary palette = ThemeTestSupport.LoadPalette(name);
               var probe = new FrameworkElement();
               var accentKeys = new Regex("^UrbanUI\\.(Color|Brush)\\.Accent(\\.|$)");
               foreach (string key in PaletteKeys().Where(k => !accentKeys.IsMatch(k)))
               {
                  object expected = palette[key];
                  object actual = probe.FindResource(key);
                  string e = expected is SolidColorBrush eb ? eb.Color.ToString() : expected.ToString();
                  string a = actual is SolidColorBrush ab ? ab.Color.ToString() : actual.ToString();
                  Assert.AreEqual(e, a, name + " " + key);
               }
            }
         });
      }
      [TestMethod]
      public void ThemeFileAfterLightAndBackLeavesNoStaleKeys()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.Light, Accent);
            Dictionary<string, string> light = Snapshot();
            ThemeManager.ApplyTheme(Daylight());
            ThemeManager.ApplyTheme(UrbanThemeMode.Dark, Accent);
            ThemeManager.ApplyTheme(UrbanThemeMode.Light, Accent);
            AssertSame(light, Snapshot(), "Light after a theme file");
            ThemeManager.ApplyTheme(Daylight());
            Dictionary<string, string> file = Snapshot();
            ThemeManager.ApplyTheme(UrbanThemeMode.Dark, Accent);
            ThemeManager.ApplyTheme(Daylight());
            AssertSame(file, Snapshot(), "Theme file after Dark");
         });
      }
      [TestMethod]
      public void MenuSwitchAndPlainThemeFileGiveTheSameResources()
      {
         WpfTestHost.Run(() =>
         {
            foreach (UrbanThemeMode mode in new[] { UrbanThemeMode.Dark, UrbanThemeMode.Light, UrbanThemeMode.Glass })
            {
               ThemeManager.ApplyTheme(UrbanThemeMode.HighContrast, Accent);
               ThemeManager.ApplyTheme(mode, Accent);
               Dictionary<string, string> menu = Snapshot();
               ThemeManager.ApplyTheme(UrbanThemeMode.HighContrast, Accent);
               ThemeManager.ApplyTheme(Plain(mode));
               AssertSame(menu, Snapshot(), "Theme file for " + mode);
               Assert.AreEqual(mode, ThemeManager.ActualMode);
            }
         });
      }
      [TestMethod]
      public void LiveElementsFollowEachSwitch()
      {
         WpfTestHost.Run(() =>
         {
            var window = new Window();
            try
            {
               var panel = new System.Windows.Controls.StackPanel();
               var targets = new Dictionary<string, System.Windows.Controls.Border>();
               foreach (string key in PaletteKeys().Where(k => k.StartsWith("UrbanUI.Brush.", StringComparison.Ordinal)))
               {
                  var border = new System.Windows.Controls.Border();
                  border.SetResourceReference(System.Windows.Controls.Border.BackgroundProperty, key);
                  targets[key] = border;
                  panel.Children.Add(border);
               }
               window.Content = panel;
               Action<string> check = label =>
               {
                  Dictionary<string, string> expected = Snapshot();
                  var actual = targets.ToDictionary(p => p.Key, p => ((SolidColorBrush)p.Value.Background).Color.ToString());
                  AssertSame(targets.Keys.ToDictionary(k => k, k => expected[k]), actual, label);
               };
               ThemeManager.ApplyTheme(UrbanThemeMode.Light, Accent);
               check("Light");
               ThemeManager.ApplyTheme(UrbanThemeMode.Dark, Accent);
               check("Dark");
               ThemeManager.ApplyTheme(Daylight());
               check("Theme file");
               ThemeManager.ApplyTheme(UrbanThemeMode.Dark, Accent);
               check("Dark after a theme file");
               ThemeManager.ApplyTheme(Plain(UrbanThemeMode.Light));
               check("Plain Light theme file");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void WindowsOpenedAfterAThemeChangeUseTheCurrentPalette()
      {
         WpfTestHost.Run(() =>
         {
            foreach (Action apply in new Action[] { () => ThemeManager.ApplyTheme(UrbanThemeMode.Light, Accent), () => ThemeManager.ApplyTheme(Daylight()) })
            {
               ThemeManager.ApplyTheme(UrbanThemeMode.Dark, Accent);
               apply();
               object background = new FrameworkElement().FindResource(UrbanResourceKeys.SurfaceWindowBrush);
               var urban = new UrbanUI.WPF.Controls.UrbanWindow();
               try
               {
                  urban.ApplyTemplate();
                  Assert.AreSame(background, urban.Background);
               }
               finally
               {
                  WpfTestHost.CloseWindow(urban);
               }
            }
         });
      }
      [TestMethod]
      public void WindowOpenedBeforeAndAfterAThemeFileLookTheSame()
      {
         WpfTestHost.Run(() =>
         {
            var before = new UrbanUI.WPF.Controls.UrbanWindow();
            UrbanUI.WPF.Controls.UrbanWindow after = null;
            try
            {
               before.ApplyTemplate();
               ThemeManager.ApplyTheme(Daylight());
               after = new UrbanUI.WPF.Controls.UrbanWindow();
               after.ApplyTemplate();
               Assert.AreSame(before.Background, after.Background);
               Assert.AreSame(before.minimizeButton.IconColor, after.minimizeButton.IconColor);
               // State-color properties (MouseEnterBackground, etc.) removed in 0.12 - triggers use DynamicResource directly
               ThemeManager.ApplyTheme(UrbanThemeMode.Light, Accent);
               Assert.AreSame(before.Background, after.Background);
               Assert.AreSame(before.minimizeButton.IconColor, after.minimizeButton.IconColor);
            }
            finally
            {
               WpfTestHost.CloseWindow(before);
               WpfTestHost.CloseWindow(after);
            }
         });
      }
   }
}
