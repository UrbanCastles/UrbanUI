using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Theming
{
   [TestClass]
   public class ThemeDefinitionTests
   {
      private const string Midnight = "{ \"format\": 1, \"key\": \"midnight\", \"name\": \"Midnight\", \"details\": \"Deep blue\", \"base\": \"dark\", \"accent\": \"#7AA2FF\", \"tokens\": { \"Surface.Window\": \"#0F1424\", \"Text.Primary\": \"#F2F4FF\" } }";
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
      private static Color Resolve(string key)
      {
         return (Color)new FrameworkElement().FindResource(key);
      }
      private static Color ResolveBrush(string key)
      {
         return ((SolidColorBrush)new FrameworkElement().FindResource(key)).Color;
      }
      [TestMethod]
      public void ParseReadsAValidFile()
      {
         ThemeDefinition definition = ThemeDefinition.Parse(Midnight);
         Assert.AreEqual("midnight", definition.Key);
         Assert.AreEqual("Midnight", definition.Name);
         Assert.AreEqual("Deep blue", definition.Details);
         Assert.AreEqual(UrbanThemeMode.Dark, definition.BaseMode);
         Assert.AreEqual(Color.FromRgb(0x7A, 0xA2, 0xFF), definition.Accent);
         Assert.AreEqual(2, definition.Tokens.Count);
         Assert.AreEqual(Color.FromRgb(0x0F, 0x14, 0x24), definition.Tokens["Surface.Window"]);
      }
      [TestMethod]
      public void ParseAcceptsShortAndAlphaHexAndForcesAccentAlpha()
      {
         ThemeDefinition definition = ThemeDefinition.Parse("{\"key\":\"a\",\"base\":\"Light\",\"accent\":\"#80112233\",\"tokens\":{\"Surface.Window\":\"#abc\",\"Accent.Subtle\":\"#26112233\"}}");
         Assert.AreEqual(Color.FromArgb(255, 0x11, 0x22, 0x33), definition.Accent);
         Assert.AreEqual(Color.FromRgb(0xAA, 0xBB, 0xCC), definition.Tokens["Surface.Window"]);
         Assert.AreEqual(Color.FromArgb(0x26, 0x11, 0x22, 0x33), definition.Tokens["Accent.Subtle"]);
         Assert.AreEqual("a", definition.Name);
      }
      [TestMethod]
      public void ToJsonRoundTrips()
      {
         ThemeDefinition original = ThemeDefinition.Parse(Midnight);
         ThemeDefinition copy = ThemeDefinition.Parse(original.ToJson());
         Assert.AreEqual(original.Key, copy.Key);
         Assert.AreEqual(original.Name, copy.Name);
         Assert.AreEqual(original.Details, copy.Details);
         Assert.AreEqual(original.BaseMode, copy.BaseMode);
         Assert.AreEqual(original.Accent, copy.Accent);
         CollectionAssert.AreEquivalent(original.Tokens.ToList(), copy.Tokens.ToList());
      }
      [TestMethod]
      public void ParseRejectsInvalidFiles()
      {
         string longText = new string('x', 201);
         string[] bad =
         {
            "{\"base\":\"Dark\"}",
            "{\"key\":\"bad key\",\"base\":\"Dark\"}",
            "{\"key\":\"" + new string('k', 65) + "\",\"base\":\"Dark\"}",
            "{\"key\":\"a\"}",
            "{\"key\":\"a\",\"base\":\"HighContrast\"}",
            "{\"key\":\"a\",\"base\":\"System\"}",
            "{\"key\":\"a\",\"base\":\"Neon\"}",
            "{\"key\":\"a\",\"base\":\"Dark\",\"accent\":\"red\"}",
            "{\"key\":\"a\",\"base\":\"Dark\",\"accent\":\"#12\"}",
            "{\"key\":\"a\",\"base\":\"Dark\",\"tokens\":{\"Surface.Window\":\"#GGGGGG\"}}",
            "{\"key\":\"a\",\"base\":\"Dark\",\"tokens\":{\"Surface.Window\":\"resource://x\"}}",
            "{\"key\":\"a\",\"base\":\"Dark\",\"tokens\":{\"Surface.Window\":5}}",
            "{\"key\":\"a\",\"base\":\"Dark\",\"tokens\":{\"bad name!\":\"#FFFFFF\"}}",
            "{\"key\":\"a\",\"base\":\"Dark\",\"name\":\"" + longText + "\"}",
            "{\"key\":\"a\",\"base\":\"Dark\",\"format\":2}",
            "[1,2]",
            "\"text\"",
            "{\"key\":\"a\",\"base\":\"Dark\",\"tokens\":{\"x\":{\"y\":{\"z\":[[[[[[[[[[[[[[[[[[[[[[[[[[[[[[[[[[[[[[1]]]]]]]]]]]]]]]]]]]]]]]]]]]]]]]]]]]]]]}}}}",
            "<ResourceDictionary xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"/>"
         };
         foreach (string json in bad)
         {
            Assert.IsFalse(ThemeDefinition.TryParse(json, out ThemeDefinition definition, out string error), json);
            Assert.IsNull(definition);
            Assert.IsFalse(string.IsNullOrEmpty(error));
         }
      }
      [TestMethod]
      public void ParseRejectsTooManyTokensAndOversizeText()
      {
         var sb = new StringBuilder("{\"key\":\"a\",\"base\":\"Dark\",\"tokens\":{");
         for (int i = 0; i < 201; i++)
         {
            sb.Append(i == 0 ? "" : ",").Append("\"T").Append(i).Append("\":\"#FFFFFF\"");
         }
         sb.Append("}}");
         Assert.IsFalse(ThemeDefinition.TryParse(sb.ToString(), out _, out _));
         string big = "{\"key\":\"a\",\"base\":\"Dark\",\"details\":\"" + new string('x', 300 * 1024) + "\"}";
         Assert.IsFalse(ThemeDefinition.TryParse(big, out _, out string error));
         StringAssert.Contains(error, "KB");
      }
      [TestMethod]
      public void TryLoadReportsMissingAndOversizeFiles()
      {
         string folder = Path.Combine(Path.GetTempPath(), "urbanui-themes-" + Guid.NewGuid().ToString("N"));
         Directory.CreateDirectory(folder);
         try
         {
            Assert.IsFalse(ThemeDefinition.TryLoad(Path.Combine(folder, "missing.json"), out _, out string error));
            Assert.IsFalse(string.IsNullOrEmpty(error));
            string big = Path.Combine(folder, "big.json");
            File.WriteAllText(big, new string(' ', 300 * 1024));
            Assert.IsFalse(ThemeDefinition.TryLoad(big, out _, out _));
            string good = Path.Combine(folder, "good.json");
            File.WriteAllText(good, Midnight);
            Assert.IsTrue(ThemeDefinition.TryLoad(good, out ThemeDefinition definition, out _));
            Assert.AreEqual("midnight", definition.Key);
         }
         finally
         {
            Directory.Delete(folder, true);
         }
      }
      [TestMethod]
      public void ApplyThemeOverridesColorAndBrushTokensAndKeepsTheAccentFamily()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(ThemeDefinition.Parse("{\"key\":\"t\",\"base\":\"Dark\",\"accent\":\"#7AA2FF\",\"tokens\":{\"Surface.Window\":\"#0F1424\",\"Accent.Hover\":\"#FF00FF\"}}"));
            Assert.AreEqual(Color.FromRgb(0x0F, 0x14, 0x24), Resolve("UrbanUI.Color.Surface.Window"));
            Assert.AreEqual(Color.FromRgb(0x0F, 0x14, 0x24), ResolveBrush(UrbanResourceKeys.SurfaceWindowBrush));
            Assert.AreEqual(Color.FromRgb(0x7A, 0xA2, 0xFF), Resolve("UrbanUI.Color.Accent"));
            Assert.AreEqual(Color.FromRgb(0xFF, 0x00, 0xFF), Resolve("UrbanUI.Color.Accent.Hover"));
            Assert.AreNotEqual(Color.FromRgb(0x1A, 0xA8, 0x4E), Resolve("UrbanUI.Color.Accent.Pressed"));
            Assert.IsTrue(((SolidColorBrush)new FrameworkElement().FindResource(UrbanResourceKeys.SurfaceWindowBrush)).IsFrozen);
            Assert.AreEqual("t", ThemeManager.CurrentDefinition.Key);
            Assert.AreEqual(UrbanThemeMode.Dark, ThemeManager.ActualMode);
         });
      }
      [TestMethod]
      public void ApplyThemeKeepsCurrentAccentWhenTheFileHasNone()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.SetAccent(Colors.OrangeRed);
            ThemeManager.ApplyTheme(ThemeDefinition.Parse("{\"key\":\"t\",\"base\":\"Light\"}"));
            Assert.AreEqual(Colors.OrangeRed, ThemeManager.Accent);
            Assert.AreEqual(UrbanThemeMode.Light, ThemeManager.ActualMode);
         });
      }
      [TestMethod]
      public void ApplyThemeSkipsUnknownTokensWithAWarning()
      {
         WpfTestHost.Run(() =>
         {
            using (var capture = new TraceCapture())
            {
               ThemeManager.ApplyTheme(ThemeDefinition.Parse("{\"key\":\"t\",\"base\":\"Dark\",\"tokens\":{\"Future.Token\":\"#112233\",\"Surface.Window\":\"#0F1424\"}}"));
               Assert.IsTrue(capture.Events.Any(e => e.Type == TraceEventType.Warning && e.Message.Contains("Future.Token")));
            }
            Assert.AreEqual(Color.FromRgb(0x0F, 0x14, 0x24), Resolve("UrbanUI.Color.Surface.Window"));
            Assert.IsFalse(new FrameworkElement().TryFindResource("UrbanUI.Color.Future.Token") is Color);
         });
      }
      [TestMethod]
      public void ApplyingAPlainModeClearsOverridesAndTheDefinition()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(ThemeDefinition.Parse(Midnight));
            ThemeManager.ApplyTheme(UrbanThemeMode.Light);
            Assert.IsNull(ThemeManager.CurrentDefinition);
            Assert.AreEqual(Color.FromRgb(0xF3, 0xF3, 0xF3), ResolveBrush(UrbanResourceKeys.SurfaceWindowBrush));
         });
      }
      [TestMethod]
      public void SetAccentClearsTheDefinition()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(ThemeDefinition.Parse(Midnight));
            ThemeManager.SetAccent(Colors.Teal);
            Assert.IsNull(ThemeManager.CurrentDefinition);
            Assert.AreNotEqual(Color.FromRgb(0x0F, 0x14, 0x24), Resolve("UrbanUI.Color.Surface.Window"));
         });
      }
      [TestMethod]
      public void ThemeChangedFiresOnceWithTheDefinition()
      {
         WpfTestHost.Run(() =>
         {
            var received = new List<ThemeChangedEventArgs>();
            EventHandler<ThemeChangedEventArgs> handler = (s, e) => received.Add(e);
            ThemeManager.ThemeChanged += handler;
            try
            {
               ThemeDefinition definition = ThemeDefinition.Parse(Midnight);
               ThemeManager.ApplyTheme(definition);
               Assert.AreEqual(1, received.Count);
               Assert.AreSame(definition, received[0].Definition);
               ThemeManager.ApplyTheme(UrbanThemeMode.Dark);
               Assert.AreEqual(2, received.Count);
               Assert.IsNull(received[1].Definition);
            }
            finally
            {
               ThemeManager.ThemeChanged -= handler;
            }
         });
      }
      [TestMethod]
      public void AvailableThemesListsBuiltInsFirstAndRegisterReplacesByKey()
      {
         WpfTestHost.Run(() =>
         {
            IReadOnlyList<ThemeDefinition> initial = ThemeManager.AvailableThemes;
            CollectionAssert.AreEqual(new[] { "Dark", "Light", "Glass" }, initial.Take(3).Select(t => t.Name).ToArray());
            ThemeManager.RegisterTheme(ThemeDefinition.Parse(Midnight));
            ThemeManager.RegisterTheme(ThemeDefinition.Parse("{\"key\":\"MIDNIGHT\",\"name\":\"Second\",\"base\":\"Light\"}"));
            IReadOnlyList<ThemeDefinition> after = ThemeManager.AvailableThemes;
            Assert.AreEqual(initial.Count + 1, after.Count);
            Assert.AreEqual("Second", after[3].Name);
            Assert.IsTrue(ThemeManager.UnregisterTheme("midnight"));
            Assert.IsFalse(ThemeManager.UnregisterTheme("midnight"));
            Assert.ThrowsException<ArgumentException>(() => ThemeManager.RegisterTheme(ThemeDefinition.Parse("{\"key\":\"Dark\",\"base\":\"Dark\"}")));
         });
      }
      [TestMethod]
      public void LoadThemesFromDirectoryLoadsGoodFilesAndSkipsBadOnes()
      {
         string folder = Path.Combine(Path.GetTempPath(), "urbanui-themes-" + Guid.NewGuid().ToString("N"));
         Directory.CreateDirectory(folder);
         try
         {
            File.WriteAllText(Path.Combine(folder, "a.json"), Midnight);
            File.WriteAllText(Path.Combine(folder, "b.json"), "{\"key\":\"ember\",\"base\":\"Dark\",\"accent\":\"#FF8A4C\"}");
            File.WriteAllText(Path.Combine(folder, "c.json"), "{ not json");
            File.WriteAllText(Path.Combine(folder, "d.json"), "<ResourceDictionary/>");
            File.WriteAllText(Path.Combine(folder, "notes.txt"), "ignored");
            WpfTestHost.Run(() =>
            {
               using (var capture = new TraceCapture())
               {
                  IReadOnlyList<ThemeDefinition> loaded = ThemeManager.LoadThemesFromDirectory(folder);
                  Assert.AreEqual(2, loaded.Count);
                  Assert.AreEqual(5, ThemeManager.AvailableThemes.Count);
                  Assert.AreEqual(2, capture.Events.Count(e => e.Type == TraceEventType.Warning && e.Message.Contains("Skipped theme file")));
               }
               Assert.AreEqual(0, ThemeManager.LoadThemesFromDirectory(Path.Combine(folder, "missing")).Count);
            });
         }
         finally
         {
            Directory.Delete(folder, true);
         }
      }
   }
}