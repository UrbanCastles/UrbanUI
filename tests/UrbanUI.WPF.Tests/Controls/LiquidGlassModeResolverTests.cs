using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class LiquidGlassModeResolverTests
   {
      // Columns: highContrast, transparency, software, sourceValid, hasArea, shader, depth, bezel, rim, expected.
      [DataTestMethod]
      [DataRow(false, true, false, true, true, true, 10.0, 16.0, 0.6, "Full", DisplayName = "everything on")]
      [DataRow(true, true, false, true, true, true, 10.0, 16.0, 0.6, "Solid", DisplayName = "high contrast")]
      [DataRow(false, false, false, true, true, true, 10.0, 16.0, 0.6, "Solid", DisplayName = "transparency off")]
      [DataRow(false, true, true, true, true, true, 10.0, 16.0, 0.6, "Flat", DisplayName = "software rendering")]
      [DataRow(false, true, false, false, true, true, 10.0, 16.0, 0.6, "Flat", DisplayName = "no valid source")]
      [DataRow(false, true, false, true, false, true, 10.0, 16.0, 0.6, "Flat", DisplayName = "no area")]
      [DataRow(false, true, false, true, true, false, 10.0, 16.0, 0.6, "Frosted", DisplayName = "missing shader")]
      [DataRow(false, true, false, true, true, true, 0.0, 16.0, 0.0, "Frosted", DisplayName = "no depth and no rim")]
      [DataRow(false, true, false, true, true, true, 10.0, 0.0, 0.0, "Frosted", DisplayName = "no bezel and no rim")]
      [DataRow(false, true, false, true, true, true, 0.0, 16.0, 0.6, "Full", DisplayName = "rim alone keeps the shader")]
      [DataRow(false, true, false, true, true, true, 10.0, 16.0, 0.0, "Full", DisplayName = "refraction alone keeps the shader")]
      [DataRow(true, true, true, true, true, true, 10.0, 16.0, 0.6, "Solid", DisplayName = "high contrast beats software")]
      [DataRow(false, false, false, false, true, true, 10.0, 16.0, 0.6, "Solid", DisplayName = "transparency off beats an invalid source")]
      [DataRow(false, true, false, true, false, false, 10.0, 16.0, 0.6, "Flat", DisplayName = "no area beats a missing shader")]
      [DataRow(false, true, true, false, false, false, 0.0, 0.0, 0.0, "Flat", DisplayName = "software beats the rest")]
      public void ResolvesTheFirstMatchingRule(bool highContrast, bool transparency, bool software, bool sourceValid, bool hasArea, bool shader,
                                               double depth, double bezel, double rim, string expected)
      {
         Assert.AreEqual((LiquidGlassRenderMode)Enum.Parse(typeof(LiquidGlassRenderMode), expected), LiquidGlassModeResolver.Resolve(highContrast, transparency, software, sourceValid, hasArea, shader, depth, bezel, rim));
      }
      [TestMethod]
      public void HasAreaNeedsTwoDipsOnBothSides()
      {
         Assert.IsTrue(LiquidGlassModeResolver.HasArea(2, 2));
         Assert.IsFalse(LiquidGlassModeResolver.HasArea(1.9, 200));
         Assert.IsFalse(LiquidGlassModeResolver.HasArea(200, 0));
      }
   }
}
