using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Docs;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.Theming
{
   /// <summary>The library themes through tokens only: the Theme object, ITheme and the JSON theme reader are gone.</summary>
   [TestClass]
   public class NoLegacyThemeLayerTests
   {
      private static readonly string[] RemovedTypeNames = { "Theme", "ITheme", "ThemeChanger", "ThemesTool", "LegacyThemeMap", "Defaults", "ControlGenerator" };
      private static readonly string[] RemovedMemberNames = { "SetThemeUI", "GetTheme", "SetTheme", "ThemeProperty", "SyncLegacyControls", "ApplyLegacyTheme", "CreateLegacyTheme", "UpdateControllerTheme", "UpdateContentThemes" };

      [TestMethod]
      public void NoTypeOfTheLibraryIsNamedAfterTheLegacyLayer()
      {
         Type[] found = typeof(UrbanWindow).Assembly.GetTypes().Where(t => RemovedTypeNames.Contains(t.Name)).ToArray();
         Assert.AreEqual(0, found.Length, "Types that should be gone: " + string.Join(", ", found.Select(t => t.FullName)));
      }

      [TestMethod]
      public void NoMemberOfTheLibraryBelongsToTheLegacyLayer()
      {
         const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
         string[] found = typeof(UrbanWindow).Assembly.GetTypes()
            .SelectMany(t => t.GetMembers(all).Where(m => RemovedMemberNames.Contains(m.Name) || m.Name.IndexOf("Legacy", StringComparison.OrdinalIgnoreCase) >= 0 && !(m is Type) && m.DeclaringType.Name != nameof(Controls.Window.BackdropMechanism)).Select(m => t.FullName + "." + m.Name))
            .ToArray();
         Assert.AreEqual(0, found.Length, "Members that should be gone: " + string.Join(", ", found));
      }

      [TestMethod]
      public void ThemeManagerKeepsTheRuntimeApi()
      {
         Type manager = typeof(ThemeManager);
         foreach (string name in new[] { "Mode", "ActualMode", "Accent", "CurrentDefinition", "AvailableThemes", "ThemeChanged", "SetAccent", "RegisterTheme", "UnregisterTheme", "LoadThemesFromDirectory" })
         {
            Assert.IsTrue(manager.GetMember(name, BindingFlags.Public | BindingFlags.Static).Length > 0, "ThemeManager." + name);
         }
         Assert.AreEqual(3, manager.GetMethods(BindingFlags.Public | BindingFlags.Static).Count(m => m.Name == "ApplyTheme"));
         Assert.IsNotNull(typeof(ControlsDictionary).GetProperty("Theme"));
         Assert.IsNotNull(typeof(UrbanThemeMode).GetField("Glass"));
      }

      [TestMethod]
      public void NoSourceFileOfTheLibraryUsesTheLegacyLayer()
      {
         string folder = Path.Combine(DocMarkdown.RepositoryRoot(), "src", "UrbanUI.WPF");
         string[] markers = { "SetThemeUI", "getDefaultThemeSetups", "LegacyThemeMap", "SyncLegacyControls", "ApplyLegacyTheme", "CreateLegacyTheme", "ITheme" };
         var hits = Directory.GetFiles(folder, "*.*", SearchOption.AllDirectories)
            .Where(f => (f.EndsWith(".cs") || f.EndsWith(".xaml")) && !f.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar) && !f.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar))
            .SelectMany(f => File.ReadAllLines(f).Select((line, i) => new { f, line, number = i + 1 }))
            .Where(x => markers.Any(m => x.line.Contains(m)))
            .Select(x => x.f.Substring(folder.Length) + ":" + x.number + ": " + x.line.Trim())
            .ToList();
         Assert.AreEqual(0, hits.Count, string.Join(Environment.NewLine, hits));
      }
   }
}
