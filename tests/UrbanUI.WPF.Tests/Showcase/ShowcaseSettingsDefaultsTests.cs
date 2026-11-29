using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Showcase.Infrastructure;
using UrbanUI.WPF.Controls.Window;
namespace UrbanUI.WPF.Tests.Showcase
{
   [TestClass]
   public class ShowcaseSettingsDefaultsTests
   {
      public TestContext TestContext { get; set; }
      [TestMethod]
      public void DefaultBackdropIsAcrylicBlur()
      {
         Assert.AreEqual(WindowBackdropType.AcrylicBlur, new ShowcaseSettings().Backdrop);
      }
      [TestMethod]
      public void UndefinedBackdropInTheFileFallsBackToAcrylicBlur()
      {
         string folder = Path.Combine(TestContext.TestResultsDirectory, "settings");
         Directory.CreateDirectory(folder);
         string file = Path.Combine(folder, "undefined-backdrop.json");
         File.WriteAllText(file, "{ \"Backdrop\": 99 }");
         Assert.AreEqual(WindowBackdropType.AcrylicBlur, ShowcaseSettings.Load(file).Backdrop);
      }
   }
}
