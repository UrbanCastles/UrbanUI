using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Showcase;
using UrbanUI.Showcase.Controls;
using UrbanUI.Showcase.Infrastructure;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Tests.Windowing;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Showcase
{
   /// <summary>
   /// Switches the theme while the showcase window is open, the way the title bar button and the Theme Files page do,
   /// and checks every brush in the window against a window that was opened in the target theme.
   /// </summary>
   [TestClass]
   public class ShowcaseThemeSwitchTests
   {
      private static readonly DependencyProperty[] BrushProperties =
      {
         Control.ForegroundProperty, Control.BackgroundProperty, Control.BorderBrushProperty, TextBlock.ForegroundProperty,
         Border.BackgroundProperty, Border.BorderBrushProperty, Panel.BackgroundProperty, Shape.FillProperty, Shape.StrokeProperty,
         TextElement.ForegroundProperty
      };
      private ResourceDictionary _native;
      [TestInitialize]
      public void Initialize()
      {
         WpfTestHost.Run(() =>
         {
            _native = new ResourceDictionary { Source = new Uri("pack://application:,,,/UrbanUI.WPF;component/Themes/NativeControls.Implicit.xaml", UriKind.Absolute) };
            Application.Current.Resources.MergedDictionaries.Add(_native);
         });
      }
      [TestCleanup]
      public void Cleanup()
      {
         WpfTestHost.Run(() =>
         {
            Application.Current.Resources.MergedDictionaries.Remove(_native);
            foreach (ThemeDefinition theme in ThemeManager.AvailableThemes.Skip(3).ToList())
            {
               ThemeManager.UnregisterTheme(theme.Key);
            }
         });
         ThemeTestSupport.Reset();
      }
      /// <summary>Does what MainWindow.ToggleTheme does, without saving the settings.</summary>
      private static void ToggleTheme()
      {
         UrbanThemeMode next = ThemeManager.ActualMode == UrbanThemeMode.Light ? UrbanThemeMode.Dark : UrbanThemeMode.Light;
         ThemeManager.ApplyTheme(next, ThemeManager.Accent);
      }
      /// <summary>Reads a theme file from Assets/Themes, as the Theme Files page does.</summary>
      private static ThemeDefinition ThemeFile(string key)
      {
         string folder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Themes");
         ThemeManager.LoadThemesFromDirectory(folder);
         return ThemeManager.AvailableThemes.Single(t => t.Key == key);
      }
      private static Dictionary<string, Dictionary<string, string>> CaptureAllPages(MainWindow window)
      {
         var pages = new Dictionary<string, Dictionary<string, string>>();
         foreach (CatalogEntry entry in ControlCatalog.Entries)
         {
            window.NavigateTo(entry.Id);
            window.ApplyTemplate();
            WpfTestHost.Layout((FrameworkElement)VisualTreeHelper.GetChild(window, 0), 1280, 800);
            var brushes = new Dictionary<string, string>();
            Collect(window, "Window", brushes);
            pages[entry.Id] = brushes;
         }
         return pages;
      }
      private static void Collect(DependencyObject node, string path, Dictionary<string, string> brushes)
      {
         string name = (node as FrameworkElement)?.Name;
         string here = path + "/" + node.GetType().Name + (string.IsNullOrEmpty(name) ? string.Empty : "#" + name);
         foreach (DependencyProperty property in BrushProperties)
         {
            if ((property == TextElement.ForegroundProperty || property.OwnerType.IsInstanceOfType(node)) && node.GetValue(property) is SolidColorBrush brush)
            {
               brushes[here + "." + property.OwnerType.Name + "." + property.Name] = brush.Color.ToString();
            }
         }
         // The skyline tints its lit windows with the accent from a ThemeChanged handler it adds on Loaded, which only a shown
         // window raises. A swatch picker shows fixed colors chosen when its page was created, not theme colors.
         if (node is System.Windows.Media.Visual && !(node is SkylineView) && !(node is SwatchPicker))
         {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(node); i++)
            {
               Collect(VisualTreeHelper.GetChild(node, i), here + "[" + i + "]", brushes);
            }
         }
      }
      private static Dictionary<string, Dictionary<string, string>> OpenIn(Action applyTheme)
      {
         applyTheme();
         var window = new MainWindow();
         try
         {
            return CaptureAllPages(window);
         }
         finally
         {
            WpfTestHost.CloseWindow(window);
         }
      }
      private static Dictionary<string, Dictionary<string, string>> SwitchWhileOpen(Action start, Action change)
      {
         start();
         var window = new MainWindow();
         try
         {
            CaptureAllPages(window);
            change();
            return CaptureAllPages(window);
         }
         finally
         {
            WpfTestHost.CloseWindow(window);
         }
      }
      private static void AssertSame(Dictionary<string, Dictionary<string, string>> expected, Dictionary<string, Dictionary<string, string>> actual, string label)
      {
         var differences = new List<string>();
         foreach (KeyValuePair<string, Dictionary<string, string>> page in expected)
         {
            Assert.AreEqual(page.Value.Count, actual[page.Key].Count, label + ": page '" + page.Key + "' has a different element tree.");
            foreach (KeyValuePair<string, string> brush in page.Value)
            {
               if (!actual[page.Key].TryGetValue(brush.Key, out string value) || value != brush.Value)
               {
                  differences.Add(page.Key + " " + brush.Key + ": expected " + brush.Value + " but was " + (value ?? "missing"));
               }
            }
         }
         Assert.AreEqual(0, differences.Count, label + Environment.NewLine + string.Join(Environment.NewLine, differences.Take(20)));
      }
      [TestMethod]
      public void ThemeButtonDarkToLightMatchesAWindowOpenedInLight()
      {
         WpfTestHost.Run(() =>
         {
            var expected = OpenIn(() => ThemeManager.ApplyTheme(UrbanThemeMode.Light, ThemeTestSupport.DefaultAccent));
            var actual = SwitchWhileOpen(() => ThemeManager.ApplyTheme(UrbanThemeMode.Dark, ThemeTestSupport.DefaultAccent), ToggleTheme);
            AssertSame(expected, actual, "Dark to Light through the theme button");
         });
      }
      [TestMethod]
      public void ThemeButtonLightToDarkMatchesAWindowOpenedInDark()
      {
         WpfTestHost.Run(() =>
         {
            var expected = OpenIn(() => ThemeManager.ApplyTheme(UrbanThemeMode.Dark, ThemeTestSupport.DefaultAccent));
            var actual = SwitchWhileOpen(() => ThemeManager.ApplyTheme(UrbanThemeMode.Light, ThemeTestSupport.DefaultAccent), ToggleTheme);
            AssertSame(expected, actual, "Light to Dark through the theme button");
         });
      }
      [TestMethod]
      public void ThemeFileMatchesAWindowOpenedInThatFile()
      {
         WpfTestHost.Run(() =>
         {
            ThemeDefinition daylight = ThemeFile("daylight");
            var expected = OpenIn(() => ThemeManager.ApplyTheme(daylight));
            var actual = SwitchWhileOpen(() => ThemeManager.ApplyTheme(UrbanThemeMode.Dark, ThemeTestSupport.DefaultAccent), () => ThemeManager.ApplyTheme(daylight));
            AssertSame(expected, actual, "Dark to the Daylight theme file");
         });
      }
      [TestMethod]
      public void ThemeButtonAndBuiltInThemeCardGiveTheSameWindow()
      {
         WpfTestHost.Run(() =>
         {
            ThemeDefinition light = ThemeManager.AvailableThemes.Single(t => t.Key == "light");
            Action dark = () => ThemeManager.ApplyTheme(UrbanThemeMode.Dark, ThemeTestSupport.DefaultAccent);
            var viaButton = SwitchWhileOpen(dark, ToggleTheme);
            var viaFile = SwitchWhileOpen(dark, () => ThemeManager.ApplyTheme(light));
            AssertSame(viaButton, viaFile, "Theme button and the Light card");
         });
      }
      [TestMethod]
      public void WindowOpenedAfterASwitchGetsTheCurrentTitleColors()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.Light, ThemeTestSupport.DefaultAccent);
            var window = new MainWindow();
            try
            {
               window.ApplyTemplate();
               var title = (TextBlock)window.Template.FindName("PART_windowTitle", window);
               Color expected = ((SolidColorBrush)Application.Current.FindResource(UrbanResourceKeys.TextPrimaryBrush)).Color;
               Assert.AreEqual(expected, ((SolidColorBrush)title.Foreground).Color);
               Assert.AreSame(Application.Current.FindResource(UrbanResourceKeys.SurfaceWindowBrush), window.Background);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      #region Glass and the theme button
      /// <summary>What the window shows besides the page contents: the surfaces, the title bar, the backdrop and the border.</summary>
      private static Dictionary<string, string> WindowLook(MainWindow window)
      {
         window.ApplyTemplate();
         var title = (TextBlock)window.Template.FindName("PART_windowTitle", window);
         var look = new Dictionary<string, string>
         {
            ["Background"] = Describe(window.Background),
            ["TitleBarBackground"] = Describe(window.TitleBarBackground),
            ["TitleForeground"] = Describe(title.Foreground),
            ["ActualBackdrop"] = window.ActualBackdrop.ToString(),
            ["IsBackdropActive"] = window.IsBackdropActive.ToString(),
            ["ActualBackdropTint"] = Describe(window.ActualBackdropTint),
            ["BorderThickness"] = window.BorderThickness.ToString(),
            ["BorderBrush"] = Describe(window.BorderBrush)
         };
         foreach (string part in new[] { "PART_minimizeButton", "PART_maximizeButton", "PART_restoreButton", "PART_closeButton" })
         {
            var button = window.Template.FindName(part, window) as Control;
            look[part + ".Foreground"] = Describe(button?.Foreground);
            look[part + ".Background"] = Describe(button?.Background);
         }
         return look;
      }
      private static string Describe(Brush brush)
      {
         if (brush is SolidColorBrush solid)
         {
            return solid.Color.ToString();
         }
         if (brush is GradientBrush gradient)
         {
            return gradient.GetType().Name + "(" + string.Join(";", gradient.GradientStops.Select(s => s.Color + "@" + s.Offset)) + ")";
         }
         return brush == null ? "null" : brush.GetType().Name;
      }
      /// <summary>Opens the showcase window on a fake Windows 11 22H2 backdrop environment, with Mica as the saved backdrop.</summary>
      private static MainWindow OpenWithFakeBackdrop(RecordingDwmApi api)
      {
         ShowcaseSettings.Current.Backdrop = WindowBackdropType.Mica;
         ShowcaseSettings.Current.BackdropTintOpacity = null;
         var window = new MainWindow();
         var environment = new BackdropEnvironment(Version.Parse("10.0.22621"), true, false, false);
         window.DwmApi = api;
         window.EnvironmentReader = w => environment;
         window.ApplyTemplate();
         TestWindow.ShowWindow(window);
         return window;
      }
      private static void AssertLooksSame(Dictionary<string, string> expected, Dictionary<string, string> actual, string label)
      {
         var differences = expected.Where(p => actual[p.Key] != p.Value).Select(p => p.Key + ": expected " + p.Value + " but was " + actual[p.Key]).ToList();
         Assert.AreEqual(0, differences.Count, label + Environment.NewLine + string.Join(Environment.NewLine, differences));
      }
      [TestMethod]
      public void GlassThenThemeButtonMatchesAWindowOpenedInLight()
      {
         WpfTestHost.Run(() =>
         {
            WindowBackdropType savedBackdrop = ShowcaseSettings.Current.Backdrop;
            double? savedTint = ShowcaseSettings.Current.BackdropTintOpacity;
            ThemeManager.ApplyTheme(UrbanThemeMode.Light, ThemeTestSupport.DefaultAccent);
            var lightApi = new RecordingDwmApi();
            MainWindow light = OpenWithFakeBackdrop(lightApi);
            var glassApi = new RecordingDwmApi();
            MainWindow glass = null;
            try
            {
               Dictionary<string, string> expectedLook = WindowLook(light);
               var expectedPages = CaptureAllPages(light);
               ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
               glass = OpenWithFakeBackdrop(glassApi);
               Assert.AreEqual(WindowBackdropType.AcrylicBlur, glass.ActualBackdrop, "Glass uses the acrylic blur backdrop");
               CollectionAssert.Contains(glassApi.AccentCalls, (4, 0, 0x01000000u), "Glass sends the acrylic accent policy");
               ToggleTheme();
               Assert.AreEqual(UrbanThemeMode.Light, ThemeManager.ActualMode);
               AssertLooksSame(expectedLook, WindowLook(glass), "Glass then the theme button, against a window opened in Light");
               AssertSame(expectedPages, CaptureAllPages(glass), "Glass then the theme button, all pages");
               string log = string.Join(", ", glassApi.Log);
               int material = glassApi.Log.LastIndexOf("attr:38=2");
               Assert.IsTrue(material >= 0, log);
               Assert.IsTrue(glassApi.Log.LastIndexOf("accent:0") < material && glassApi.Log.LastIndexOf("accent:0") > glassApi.Log.LastIndexOf("accent:4"), "the accent is released before Mica: " + log);
               Assert.IsTrue(glassApi.Log.LastIndexOf("blur:False") < material && glassApi.Log.LastIndexOf("blur:False") > glassApi.Log.LastIndexOf("blur:True"), "blur-behind is off before Mica: " + log);
            }
            finally
            {
               ShowcaseSettings.Current.Backdrop = savedBackdrop;
               ShowcaseSettings.Current.BackdropTintOpacity = savedTint;
               WpfTestHost.CloseWindow(light);
               if (glass != null)
               {
                  WpfTestHost.CloseWindow(glass);
               }
            }
         });
      }
      [TestMethod]
      public void GlassToLightToGlassBringsTheAcrylicBackdropBack()
      {
         WpfTestHost.Run(() =>
         {
            WindowBackdropType savedBackdrop = ShowcaseSettings.Current.Backdrop;
            double? savedTint = ShowcaseSettings.Current.BackdropTintOpacity;
            ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
            var api = new RecordingDwmApi();
            MainWindow window = OpenWithFakeBackdrop(api);
            try
            {
               Dictionary<string, string> glassLook = WindowLook(window);
               ThemeManager.ApplyTheme(UrbanThemeMode.Light, ThemeTestSupport.DefaultAccent);
               Assert.AreEqual(WindowBackdropType.Mica, window.ActualBackdrop);
               int before = api.Log.Count;
               ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
               TestWindow.Pump();
               List<string> back = api.Log.Skip(before).ToList();
               Assert.AreEqual(WindowBackdropType.AcrylicBlur, window.ActualBackdrop);
               CollectionAssert.Contains(back, "accent:4", string.Join(", ", back));
               Assert.AreEqual("blur:True", back.Last(e => e.StartsWith("blur:", StringComparison.Ordinal)));
               AssertLooksSame(glassLook, WindowLook(window), "Glass, Light, Glass");
            }
            finally
            {
               ShowcaseSettings.Current.Backdrop = savedBackdrop;
               ShowcaseSettings.Current.BackdropTintOpacity = savedTint;
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      #endregion Glass and the theme button
   }
}
