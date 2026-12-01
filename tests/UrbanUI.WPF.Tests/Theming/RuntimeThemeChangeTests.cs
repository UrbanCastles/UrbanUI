using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;
using Button = UrbanUI.WPF.Controls.Button;
using Menu = UrbanUI.WPF.Controls.Menu;
using MenuItem = UrbanUI.WPF.Controls.MenuItem;
using RichTextBox = UrbanUI.WPF.Controls.RichTextBox;
using ScrollViewer = UrbanUI.WPF.Controls.ScrollViewer;

namespace UrbanUI.WPF.Tests.Theming
{
   /// <summary>
   /// Changes the theme from code at runtime, the way a NuGet user does it, with public ThemeManager calls only. Windows and
   /// controls that exist before the change and ones created after it must show the same colors, with no opt-in flag.
   /// </summary>
   [TestClass]
   public class RuntimeThemeChangeTests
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

      private sealed class Surface
      {
         internal UrbanWindow Window;
         internal Card Card;
         internal Menu Menu;
         internal MenuItem MenuItem;
         internal SideBarMenuItem SideBarItem;
         internal Jumbotron Jumbotron;
         internal RichTextBox RichTextBox;
         internal Button Button;
         internal ScrollViewer ScrollViewer;
         internal TextBlock Title => (TextBlock)Window.Template.FindName("PART_windowTitle", Window);

         internal void Close()
         {
            WpfTestHost.CloseWindow(Window);
         }
      }

      private static Surface Build(bool glassStyle)
      {
         var surface = new Surface
         {
            Window = new UrbanWindow(),
            Card = new Card { TitleText = "Card" },
            Menu = new Menu(),
            MenuItem = new MenuItem { Header = "File" },
            SideBarItem = new SideBarMenuItem { Text = "Home" },
            Jumbotron = new Jumbotron(),
            RichTextBox = new RichTextBox(),
            Button = new Button { Content = "Button" },
            ScrollViewer = new ScrollViewer { Content = new TextBlock { Text = "Text" } }
         };
         if (glassStyle)
         {
            surface.Window.SetResourceReference(FrameworkElement.StyleProperty, "UrbanUI.Style.GlassWindow");
         }
         surface.Menu.Items.Add(surface.MenuItem);
         var panel = new StackPanel();
         foreach (UIElement child in new UIElement[] { surface.Card, surface.Menu, surface.SideBarItem, surface.Jumbotron, surface.RichTextBox, surface.Button, surface.ScrollViewer })
         {
            panel.Children.Add(child);
         }
         surface.Window.Content = panel;
         surface.Window.ApplyTemplate();
         WpfTestHost.Layout(panel, 600, 900);
         return surface;
      }

      private static string Describe(object value)
      {
         if (value is SolidColorBrush solid)
         {
            return solid.Color.ToString();
         }
         return value == null ? "null" : value.GetType().Name + ":" + value;
      }

      /// <summary>Resolves the colors a user sees on the window chrome and on each control.</summary>
      private static Dictionary<string, string> Capture(Surface s)
      {
         return new Dictionary<string, string>
         {
            ["Window.Background"] = Describe(s.Window.Background),
            ["Window.Title.Foreground"] = Describe(s.Title.Foreground),
            ["Window.Minimize.IconColor"] = Describe(s.Window.minimizeButton.IconColor),
            ["Window.Minimize.MouseEnterBackground"] = Describe(s.Window.minimizeButton.MouseEnterBackground),
            ["Window.Minimize.MousePressedBackground"] = Describe(s.Window.minimizeButton.MousePressedBackground),
            ["Card.Background"] = Describe(s.Card.Background),
            ["Card.Foreground"] = Describe(s.Card.Foreground),
            ["Card.MouseHoverBackground"] = Describe(s.Card.MouseHoverBackground),
            ["Card.PressedBackground"] = Describe(s.Card.PressedBackground),
            ["Card.DisabledForeground"] = Describe(s.Card.DisabledForeground),
            ["MenuItem.Foreground"] = Describe(s.MenuItem.Foreground),
            ["MenuItem.MouseEnterBackground"] = Describe(s.MenuItem.MouseEnterBackground),
            ["MenuItem.CheckedBackground"] = Describe(s.MenuItem.CheckedBackground),
            ["MenuItem.FocusMarkerColor"] = Describe(s.MenuItem.FocusMarkerColor),
            ["SideBarMenuItem.ItemBackground"] = Describe(s.SideBarItem.ItemBackground),
            ["SideBarMenuItem.TextForeground"] = Describe(s.SideBarItem.TextForeground),
            ["SideBarMenuItem.IconColor"] = Describe(s.SideBarItem.IconColor),
            ["SideBarMenuItem.FocusMarkerColor"] = Describe(s.SideBarItem.FocusMarkerColor),
            ["Jumbotron.Foreground"] = Describe(s.Jumbotron.Foreground),
            ["Jumbotron.ButtonBackground"] = Describe(s.Jumbotron.ButtonBackground),
            ["Jumbotron.ButtonForeground"] = Describe(s.Jumbotron.ButtonForeground),
            ["RichTextBox.Foreground"] = Describe(s.RichTextBox.Foreground),
            ["RichTextBox.Background"] = Describe(s.RichTextBox.Background),
            ["Button.Foreground"] = Describe(s.Button.Foreground),
            ["Button.Background"] = Describe(s.Button.Background),
            ["ScrollViewer.Foreground"] = Describe(s.ScrollViewer.Foreground)
         };
      }

      private static void AssertSame(Dictionary<string, string> expected, Dictionary<string, string> actual, string label)
      {
         List<string> differences = expected.Keys.Where(k => expected[k] != actual[k]).Select(k => k + ": expected " + expected[k] + " but was " + actual[k]).ToList();
         Assert.AreEqual(0, differences.Count, label + Environment.NewLine + string.Join(Environment.NewLine, differences));
      }

      private static object Token(string key)
      {
         return Application.Current.FindResource(key);
      }

      private static ThemeDefinition ThemeFile(string key)
      {
         string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Themes");
         ThemeManager.LoadThemesFromDirectory(folder);
         return ThemeManager.AvailableThemes.Single(t => t.Key == key);
      }

      /// <summary>Opens a surface in Dark, changes the theme, and compares it with one created after the change.</summary>
      private static void AssertLiveMatchesFresh(Action change, string label, bool glassStyle = false)
      {
         ThemeManager.ApplyTheme(UrbanThemeMode.Dark, ThemeTestSupport.DefaultAccent);
         Surface live = Build(glassStyle);
         Surface fresh = null;
         try
         {
            Dictionary<string, string> before = Capture(live);
            change();
            fresh = Build(glassStyle);
            Dictionary<string, string> expected = Capture(fresh);
            Dictionary<string, string> actual = Capture(live);
            AssertSame(expected, actual, label + ": a surface that was open during the change differs from one created after it.");
            Assert.IsTrue(before.Keys.Any(k => before[k] != actual[k]), label + ": nothing changed on the open surface.");
         }
         finally
         {
            live.Close();
            fresh?.Close();
         }
      }

      [DataTestMethod]
      [DataRow(UrbanThemeMode.Light)]
      [DataRow(UrbanThemeMode.HighContrast)]
      [DataRow(UrbanThemeMode.Glass)]
      public void ApplyThemeModeUpdatesOpenAndNewSurfaces(UrbanThemeMode mode)
      {
         WpfTestHost.Run(() => AssertLiveMatchesFresh(() => ThemeManager.ApplyTheme(mode), "ApplyTheme(" + mode + ")"));
      }

      [TestMethod]
      public void ApplyThemeModeWithAccentUpdatesOpenAndNewSurfaces()
      {
         WpfTestHost.Run(() => AssertLiveMatchesFresh(() => ThemeManager.ApplyTheme(UrbanThemeMode.Light, Accent), "ApplyTheme(Light, accent)"));
      }

      [TestMethod]
      public void SetAccentUpdatesOpenAndNewSurfaces()
      {
         WpfTestHost.Run(() => AssertLiveMatchesFresh(() => ThemeManager.SetAccent(Accent), "SetAccent"));
      }

      [TestMethod]
      public void SystemModeFollowsTheSystemTheme()
      {
         WpfTestHost.Run(() =>
         {
            Func<bool?> lightReader = ThemeManager.AppsUseLightThemeReader;
            Func<bool> contrastReader = ThemeManager.HighContrastReader;
            try
            {
               ThemeManager.AppsUseLightThemeReader = () => true;
               ThemeManager.HighContrastReader = () => false;
               AssertLiveMatchesFresh(() => ThemeManager.ApplyTheme(UrbanThemeMode.System), "ApplyTheme(System)");
               Assert.AreEqual(UrbanThemeMode.Light, ThemeManager.ActualMode);
            }
            finally
            {
               ThemeManager.ApplyTheme(UrbanThemeMode.Dark, ThemeTestSupport.DefaultAccent);
               ThemeManager.AppsUseLightThemeReader = lightReader;
               ThemeManager.HighContrastReader = contrastReader;
            }
         });
      }

      [DataTestMethod]
      [DataRow("daylight")]
      [DataRow("ember")]
      [DataRow("midnight")]
      public void ApplyingAThemeFileUpdatesOpenAndNewSurfaces(string key)
      {
         WpfTestHost.Run(() =>
         {
            ThemeDefinition file = ThemeFile(key);
            AssertLiveMatchesFresh(() => ThemeManager.ApplyTheme(file), "theme file " + key);
         });
      }

      [TestMethod]
      public void ApplyingAThemeFileUpdatesAWindowWithTheGlassStyle()
      {
         WpfTestHost.Run(() =>
         {
            ThemeDefinition file = ThemeFile("daylight");
            AssertLiveMatchesFresh(() => ThemeManager.ApplyTheme(file), "theme file on a Glass-style window", glassStyle: true);
         });
      }

      [TestMethod]
      public void OpenSurfaceShowsTheTokensOfTheCurrentTheme()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.Dark, ThemeTestSupport.DefaultAccent);
            Surface open = Build(glassStyle: false);
            try
            {
               foreach (UrbanThemeMode mode in new[] { UrbanThemeMode.Light, UrbanThemeMode.Dark, UrbanThemeMode.Glass, UrbanThemeMode.HighContrast, UrbanThemeMode.Light })
               {
                  ThemeManager.ApplyTheme(mode);
                  Assert.AreSame(Token(UrbanResourceKeys.SurfaceWindowBrush), open.Window.Background, mode + " window background");
                  Assert.AreSame(Token(UrbanResourceKeys.TextPrimaryBrush), open.Title.Foreground, mode + " title");
                  Assert.AreSame(Token(UrbanResourceKeys.TextSecondaryBrush), open.Window.minimizeButton.IconColor, mode + " caption glyph");
                  Assert.AreSame(Token(UrbanResourceKeys.ControlFillHoverBrush), open.Window.minimizeButton.MouseEnterBackground, mode + " caption hover");
                  Assert.AreSame(Token(UrbanResourceKeys.SurfaceLayerBrush), open.Card.Background, mode + " card background");
                  Assert.AreSame(Token(UrbanResourceKeys.TextPrimaryBrush), open.Card.Foreground, mode + " card foreground");
                  Assert.AreSame(Token(UrbanResourceKeys.SurfacePaneBrush), open.SideBarItem.ItemBackground, mode + " side bar item");
                  Assert.AreSame(Token(UrbanResourceKeys.TextSecondaryBrush), open.MenuItem.Foreground, mode + " menu item");
                  Assert.AreSame(Token(UrbanResourceKeys.TextPrimaryBrush), open.Jumbotron.Foreground, mode + " jumbotron");
               }
            }
            finally
            {
               open.Close();
            }
         });
      }

      [TestMethod]
      public void ColorsSetLocallyWinOverTheTheme()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.Dark, ThemeTestSupport.DefaultAccent);
            Surface open = Build(glassStyle: false);
            try
            {
               var cardBackground = new SolidColorBrush(Colors.DarkRed);
               var windowBackground = new SolidColorBrush(Colors.DarkSlateBlue);
               var itemBackground = new SolidColorBrush(Colors.Teal);
               open.Card.Background = cardBackground;
               open.Window.Background = windowBackground;
               open.SideBarItem.ItemBackground = itemBackground;
               ThemeManager.ApplyTheme(UrbanThemeMode.Light);
               Assert.AreSame(cardBackground, open.Card.Background);
               Assert.AreSame(windowBackground, open.Window.Background);
               Assert.AreSame(itemBackground, open.SideBarItem.ItemBackground);
               Assert.AreSame(Token(UrbanResourceKeys.TextPrimaryBrush), open.Card.Foreground, "colors that were not set keep following the theme");
            }
            finally
            {
               open.Close();
            }
         });
      }

      [TestMethod]
      public void ThemeChangedIsRaisedOnceForEachRuntimeChange()
      {
         WpfTestHost.Run(() =>
         {
            int raised = 0;
            UrbanThemeMode last = UrbanThemeMode.Dark;
            EventHandler<ThemeChangedEventArgs> handler = (sender, e) =>
            {
               raised++;
               last = e.ActualMode;
            };
            ThemeManager.ThemeChanged += handler;
            try
            {
               ThemeManager.ApplyTheme(UrbanThemeMode.Light);
               ThemeManager.SetAccent(Accent);
               ThemeManager.ApplyTheme(ThemeManager.AvailableThemes.Single(t => t.Key == "glass"));
               Assert.AreEqual(3, raised);
               Assert.AreEqual(UrbanThemeMode.Glass, last);
               Assert.AreEqual(UrbanThemeMode.Glass, ThemeManager.ActualMode);
               Assert.AreEqual(Accent, ThemeManager.Accent);
            }
            finally
            {
               ThemeManager.ThemeChanged -= handler;
            }
         });
      }
   }
}
