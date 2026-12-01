using System;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tools;
// ThemesTool is deprecated but keeps working until 1.0; these tests pin its behavior.
#pragma warning disable CS0618
namespace UrbanUI.WPF.Tests.Legacy
{
   [TestClass]
   public class JsonToolsTests
   {
      private const string ThemeJson = @"
{
  // line comment
  ""themes"": [
    {
      ""key"": ""midnight"",
      ""NAME"": ""Midnight"",
      ""Details"": ""Deep blue"",
      ""IsDarkTheme"": true,
      ""ThemeBackground"": ""#0f1424"",
      ""ThemeForeground"": ""#f2f4ff"",
      ""MenuFocusMarkerColor"": ""#7aa2ff"",
      ""DisabledForeground"": ""Red"",
      ""Unknown"": { ""ignored"": [1, 2, 3] },
    },
    /* block comment */
    { ""Key"": ""paper"", ""IsDarkTheme"": false, ""ThemeBackground"": ""#ffffff"", },
  ],
}";
      [TestMethod]
      public void ThemesToolReadsBrushesCaseInsensitivelyAndIgnoresUnknownProperties()
      {
         WpfTestHost.Run(() =>
         {
            var tool = new ThemesTool();
            tool.LoadThemesFromJson(ThemeJson);
            Assert.AreEqual(2, tool.GetThemes().Count);
            var midnight = tool.GetTheme("MIDNIGHT");
            Assert.AreEqual("Midnight", midnight.Name);
            Assert.AreEqual("Deep blue", midnight.Details);
            Assert.IsTrue(midnight.IsDarkTheme);
            Assert.AreEqual(Color.FromRgb(0x0F, 0x14, 0x24), ((SolidColorBrush)midnight.ThemeBackground).Color);
            Assert.AreEqual(Color.FromRgb(0x7A, 0xA2, 0xFF), ((SolidColorBrush)midnight.MenuFocusMarkerColor).Color);
            Assert.AreEqual(Colors.Red, ((SolidColorBrush)midnight.DisabledForeground).Color);
            Assert.IsNull(midnight.ItemBackground);
            Assert.IsFalse(tool.GetTheme("paper").IsDarkTheme);
         });
      }
      [TestMethod]
      public void ThemesToolGivesEmptyListForNullMissingOrEmptyDocuments()
      {
         var tool = new ThemesTool();
         tool.LoadThemesFromJson("{\"themes\":null}");
         Assert.AreEqual(0, tool.GetThemes().Count);
         tool.LoadThemesFromJson("{}");
         Assert.AreEqual(0, tool.GetThemes().Count);
         tool.LoadThemesFromJson("null");
         Assert.AreEqual(0, tool.GetThemes().Count);
         tool.LoadThemesFromJson("  ");
         Assert.AreEqual(0, tool.GetThemes().Count);
      }
      [TestMethod]
      public void ThemesToolThrowsFormatExceptionForMalformedInput()
      {
         var tool = new ThemesTool();
         Assert.ThrowsException<FormatException>(() => tool.LoadThemesFromJson("{\"themes\": [ {\"Key\": \"a\" "));
         Assert.ThrowsException<FormatException>(() => tool.LoadThemesFromJson("<ResourceDictionary/>"));
         Assert.ThrowsException<FormatException>(() => WpfTestHost.Run(() => tool.LoadThemesFromJson("{\"themes\":[{\"Key\":\"a\",\"ThemeBackground\":\"not a color\"}]}")));
      }
      [TestMethod]
      public void IconToolsReadsAllFieldsAndMatchesNamesIgnoringCase()
      {
         var tool = new IconTools();
         tool.LoadIconsFromJson(@"{ ""icons"": [ { ""name"": ""Home"", ""StrokePath"": ""M0,0 L1,1"", ""FilledPath"": ""M2,2"", ""Width"": 24, ""Height"": ""16.5"", ""FlipX"": true, ""FlipY"": false, ""extra"": 1 }, ] }");
         var icon = tool.GetIcon("HOME");
         Assert.IsNotNull(icon);
         Assert.AreEqual("Home", icon.Name);
         Assert.AreEqual("M0,0 L1,1", icon.StrokePath);
         Assert.AreEqual("M2,2", icon.FilledPath);
         Assert.AreEqual(24.0, icon.Width);
         Assert.AreEqual(16.5, icon.Height);
         Assert.IsTrue(icon.FlipX);
         Assert.IsFalse(icon.FlipY);
         Assert.IsNull(tool.GetIcon("missing"));
      }
      [TestMethod]
      public void IconToolsGivesEmptyListForNullAndFailsGracefullyOnMalformedInput()
      {
         var tool = new IconTools();
         tool.LoadIconsFromJson("{\"icons\":null}");
         Assert.IsNull(tool.GetIcon("Home"));
         tool.LoadIconsFromJson(string.Empty);
         Assert.IsNull(tool.GetIcon("Home"));
         Assert.ThrowsException<FormatException>(() => tool.LoadIconsFromJson("{\"icons\": [ {\"Name\": "));
      }
   }
}