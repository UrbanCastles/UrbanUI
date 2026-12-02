using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UrbanUI.WPF.Tests.Hygiene
{
    /// <summary>
    /// Verifies that DependencyProperty metadata does not use hard-coded Brush or Color defaults
    /// (like Brushes.Green, Colors.White) which would prevent controls from following the theme.
    /// </summary>
    [TestClass]
    public class HardcodedColorDefaultsTests
    {
        private static readonly HashSet<string> AllowedExceptions = new(StringComparer.OrdinalIgnoreCase)
        {
            // Transparent is a valid default meaning "no color set"
            "Brushes.Transparent",
            "Colors.Transparent",
            // Shadow colors are visual effects, not theme colors
            "ShadowColor",
            "Colors.Black", // Shadow default - black is correct for shadows
            // Null defaults are fine
            "null"
        };

        private static readonly Regex HardcodedBrushPattern = new(
            @"PropertyMetadata\s*\(\s*(" +
            @"new\s+SolidColorBrush|" +
            @"Brushes\.\w+|" +
            @"Colors\.\w+|" +
            @"\(Brush\)|" +
            @"new\s+BrushConverter" +
            @")",
            RegexOptions.Compiled);

        private static string GetLibrarySourcePath()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var location = Path.GetDirectoryName(assembly.Location)!;
            var repoRoot = Path.GetFullPath(Path.Combine(location, "..", "..", "..", "..", ".."));
            return Path.Combine(repoRoot, "src", "UrbanUI.WPF");
        }

        [TestMethod]
        public void NoDependencyPropertyUsesHardcodedBrushDefault()
        {
            var libPath = GetLibrarySourcePath();
            if (!Directory.Exists(libPath))
            {
                Assert.Inconclusive($"Library source path not found: {libPath}");
            }

            var csFiles = Directory.GetFiles(libPath, "*.cs", SearchOption.AllDirectories)
                .Where(f => !f.Contains("\\obj\\") && !f.Contains("\\bin\\"))
                .ToList();

            var violations = new List<string>();

            foreach (var file in csFiles)
            {
                var content = File.ReadAllText(file);
                var fileName = Path.GetFileName(file);
                var relativePath = Path.GetRelativePath(libPath, file);

                var lines = content.Split('\n');
                for (int i = 0; i < lines.Length; i++)
                {
                    var line = lines[i];
                    
                    // Skip if line contains an allowed exception
                    if (AllowedExceptions.Any(ex => line.Contains(ex, StringComparison.OrdinalIgnoreCase)))
                        continue;

                    // Check for PropertyMetadata with hard-coded brush/color
                    var match = HardcodedBrushPattern.Match(line);
                    if (match.Success)
                    {
                        // Additional check: skip if it's in a comment
                        var trimmed = line.TrimStart();
                        if (trimmed.StartsWith("//") || trimmed.StartsWith("*") || trimmed.StartsWith("///"))
                            continue;

                        violations.Add($"{relativePath}:{i + 1}: {match.Groups[1].Value}");
                    }
                }
            }

            if (violations.Count > 0)
            {
                Assert.Fail($"Found {violations.Count} DependencyProperty(ies) with hard-coded color defaults. " +
                    $"Use theme tokens via DynamicResource in the control's style instead.\n" +
                    string.Join("\n", violations.Take(20)) +
                    (violations.Count > 20 ? $"\n... and {violations.Count - 20} more" : ""));
            }
        }

        [TestMethod]
        public void AllowedExceptionsListIsNotEmpty()
        {
            // Sanity check that the allowed list exists
            Assert.IsTrue(AllowedExceptions.Count > 0, "AllowedExceptions should contain at least Brushes.Transparent");
            Assert.IsTrue(AllowedExceptions.Contains("Brushes.Transparent"), "Transparent should be allowed");
        }
    }
}
