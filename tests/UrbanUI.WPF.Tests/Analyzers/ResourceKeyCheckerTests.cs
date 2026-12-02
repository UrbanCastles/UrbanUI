using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UrbanUI.WPF.Tests.Analyzers
{
   /// <summary>
   /// Tests for the UrbanUI resource key XAML checker.
   /// </summary>
   [TestClass]
   public class ResourceKeyCheckerTests
   {
      private static readonly string RepoRoot;
      private static readonly string KeysFile;
      private static readonly HashSet<string> KnownKeys;

      static ResourceKeyCheckerTests()
      {
         string dir = AppContext.BaseDirectory;
         while (dir != null && !File.Exists(Path.Combine(dir, "UrbanUI.sln")))
            dir = Path.GetDirectoryName(dir);
         RepoRoot = dir ?? throw new InvalidOperationException("Cannot find repo root");
         KeysFile = Path.Combine(RepoRoot, @"src\UrbanUI.WPF\build\UrbanUI.ResourceKeys.txt");
         KnownKeys = new HashSet<string>(StringComparer.Ordinal);
         if (File.Exists(KeysFile))
         {
            foreach (string line in File.ReadAllLines(KeysFile))
            {
               string trimmed = line.Trim();
               if (!string.IsNullOrEmpty(trimmed) && !trimmed.StartsWith("#"))
                  KnownKeys.Add(trimmed);
            }
         }
      }

      /// <summary>
      /// Scans XAML for UrbanUI.* resource references and returns unknown keys.
      /// </summary>
      private static List<(string File, int Line, string Key)> ScanXaml(string folder)
      {
         var issues = new List<(string, int, string)>();
         // Only match public UrbanUI keys (not internal UrbanUI.WPF.* keys)
         var resourcePattern = new Regex(
             @"\{(?:DynamicResource|StaticResource)\s+(UrbanUI\.(?!WPF\.)[A-Za-z0-9_.]+)\s*\}",
             RegexOptions.Compiled);
         var basedOnPattern = new Regex(
             @"BasedOn\s*=\s*""\{(?:DynamicResource|StaticResource)\s+(UrbanUI\.(?!WPF\.)[A-Za-z0-9_.]+)\s*\}""",
             RegexOptions.Compiled);

         foreach (string file in Directory.EnumerateFiles(folder, "*.xaml", SearchOption.AllDirectories))
         {
            string[] lines = File.ReadAllLines(file);
            for (int i = 0; i < lines.Length; i++)
            {
               foreach (Match match in resourcePattern.Matches(lines[i]))
               {
                  string key = match.Groups[1].Value;
                  if (!KnownKeys.Contains(key))
                     issues.Add((file, i + 1, key));
               }
               foreach (Match match in basedOnPattern.Matches(lines[i]))
               {
                  string key = match.Groups[1].Value;
                  if (!KnownKeys.Contains(key))
                     issues.Add((file, i + 1, key));
               }
            }
         }
         return issues;
      }

      [TestMethod]
      public void KeysFileExists()
      {
         Assert.IsTrue(File.Exists(KeysFile), "Resource keys file not found at: " + KeysFile);
      }

      [TestMethod]
      public void KeysFileContainsExpectedKeys()
      {
         Assert.IsTrue(KnownKeys.Count > 200, "Expected over 200 keys but found " + KnownKeys.Count);
         Assert.IsTrue(KnownKeys.Contains("UrbanUI.Brush.Accent"));
         Assert.IsTrue(KnownKeys.Contains("UrbanUI.Color.Text.Primary"));
         Assert.IsTrue(KnownKeys.Contains("UrbanUI.Style.FocusVisual"));
         Assert.IsTrue(KnownKeys.Contains("UrbanUI.Text.Body"));
         Assert.IsTrue(KnownKeys.Contains("UrbanUI.CornerRadius.Control"));
      }

      [TestMethod]
      public void DetectsUnknownKeyInFixtureXaml()
      {
         // Create a temporary XAML file with an unknown key
         string tempDir = Path.Combine(Path.GetTempPath(), "UrbanUICheckerTest_" + Guid.NewGuid().ToString("N"));
         Directory.CreateDirectory(tempDir);
         try
         {
            string xamlPath = Path.Combine(tempDir, "TestPage.xaml");
            File.WriteAllText(xamlPath, @"<Page xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation"">
    <Border Background=""{DynamicResource UrbanUI.Brush.Accent}"" />
    <TextBlock Style=""{DynamicResource UrbanUI.Style.DoesNotExist}"" />
    <Border BorderBrush=""{StaticResource UrbanUI.Brush.DoesNotExist}"" />
</Page>");

            var issues = ScanXaml(tempDir);
            Assert.AreEqual(2, issues.Count, "Expected 2 unknown keys but found: " + string.Join(", ", issues.Select(i => i.Key)));
            Assert.IsTrue(issues.Any(i => i.Key == "UrbanUI.Style.DoesNotExist"), "Should detect UrbanUI.Style.DoesNotExist");
            Assert.IsTrue(issues.Any(i => i.Key == "UrbanUI.Brush.DoesNotExist"), "Should detect UrbanUI.Brush.DoesNotExist");
         }
         finally
         {
            try { Directory.Delete(tempDir, true); } catch { }
         }
      }

      [TestMethod]
      public void ShowcaseXamlUsesOnlyKnownKeys()
      {
         string showcaseDir = Path.Combine(RepoRoot, @"samples\UrbanUI.Showcase");
         var issues = ScanXaml(showcaseDir);
         Assert.AreEqual(0, issues.Count, "Showcase uses unknown UrbanUI keys:\n" +
             string.Join("\n", issues.Select(i => $"  {Path.GetFileName(i.File)}:{i.Line} - {i.Key}")));
      }

      [TestMethod]
      public void WeatherXamlUsesOnlyKnownKeys()
      {
         string weatherDir = Path.Combine(RepoRoot, @"samples\UrbanUI.Weather");
         var issues = ScanXaml(weatherDir);
         Assert.AreEqual(0, issues.Count, "Weather uses unknown UrbanUI keys:\n" +
             string.Join("\n", issues.Select(i => $"  {Path.GetFileName(i.File)}:{i.Line} - {i.Key}")));
      }

      [TestMethod]
      public void LibraryXamlUsesOnlyKnownKeys()
      {
         string libDir = Path.Combine(RepoRoot, @"src\UrbanUI.WPF");
         var issues = ScanXaml(libDir);
         Assert.AreEqual(0, issues.Count, "Library uses unknown UrbanUI keys:\n" +
             string.Join("\n", issues.Select(i => $"  {Path.GetFileName(i.File)}:{i.Line} - {i.Key}")));
      }
   }
}
