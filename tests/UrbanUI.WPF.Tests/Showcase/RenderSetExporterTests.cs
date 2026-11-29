using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Showcase.Infrastructure;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Tests.Visual;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Showcase
{
   /// <summary>The developer render export, called directly. The key binding and the palette item are never invoked.</summary>
   [TestClass]
   public class RenderSetExporterTests
   {
      public TestContext TestContext { get; set; }
      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }
      [TestMethod]
      public void ExportWritesOnePngPerCatalogPageAndRestoresTheTheme()
      {
         string folder = Path.Combine(TestContext.TestResultsDirectory, "export");
         WpfTestHost.Run(() =>
         {
            ThemeScope.Apply(UrbanThemeMode.Light, ThemeTestSupport.DefaultAccent, () =>
            {
               string written = RenderSetExporter.Export(folder, new[] { UrbanThemeMode.Dark });
               Assert.AreEqual(folder, written);
               Assert.AreEqual(UrbanThemeMode.Light, ThemeManager.ActualMode);
               Assert.AreEqual(ThemeTestSupport.DefaultAccent, ThemeManager.Accent);
            });
         });
         foreach (CatalogEntry entry in ControlCatalog.Entries)
         {
            var file = new FileInfo(Path.Combine(folder, entry.Id + "-dark.png"));
            Assert.IsTrue(file.Exists, "Missing " + file.FullName);
            Assert.IsTrue(file.Length > 0, "Empty " + file.FullName);
         }
         Assert.AreEqual(ControlCatalog.Entries.Count, Directory.GetFiles(folder, "*.png").Length);
         TestContext.WriteLine("Renders written to " + folder);
      }
   }
}
