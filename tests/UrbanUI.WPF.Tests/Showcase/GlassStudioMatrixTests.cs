using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Showcase.Pages;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Win32.Interop.Values;
namespace UrbanUI.WPF.Tests.Showcase
{
   /// <summary>The Glass Studio fallback matrix has to say what <see cref="BackdropResolver"/> really does.</summary>
   [TestClass]
   public class GlassStudioMatrixTests
   {
      private static string Label(BackdropPlan plan)
      {
         if (plan.Steps.Count == 0)
         {
            return "Solid";
         }
         BackdropStep step = plan.Steps[0];
         switch (step.Mechanism)
         {
            case BackdropMechanism.LegacyMica:
               return "Mica";
            case BackdropMechanism.SystemBackdrop:
               switch (step.Value)
               {
                  case InteropValues.DWMSBT_MAINWINDOW:
                     return "Mica";
                  case InteropValues.DWMSBT_TABBEDWINDOW:
                     return "Mica Alt";
                  case InteropValues.DWMSBT_TRANSIENTWINDOW:
                     return "Acrylic";
               }
               break;
            case BackdropMechanism.AccentBlur:
               switch (step.Value)
               {
                  case InteropValues.ACCENT_ENABLE_ACRYLICBLURBEHIND:
                     return "Acrylic blur";
                  case InteropValues.ACCENT_ENABLE_BLURBEHIND:
                     return "Blur";
                  case InteropValues.ACCENT_ENABLE_TRANSPARENTGRADIENT:
                     return "Transparent";
               }
               break;
         }
         return step.Mechanism + " " + step.Value;
      }
      [TestMethod]
      public void MatrixMaterialsHoldEveryBackdropOnce()
      {
         WindowBackdropType[] all = (WindowBackdropType[])Enum.GetValues(typeof(WindowBackdropType));
         Assert.AreEqual(all.Length, GlassStudioPage.MatrixMaterials.Length);
         Assert.AreEqual(all.Length, GlassStudioPage.MatrixMaterials.Distinct().Count());
         CollectionAssert.AreEquivalent(all, GlassStudioPage.MatrixMaterials);
      }
      [TestMethod]
      public void EveryRowHasOneCellPerMaterial()
      {
         foreach (GlassStudioPage.FallbackRow row in GlassStudioPage.FallbackRows)
         {
            Assert.AreEqual(GlassStudioPage.MatrixMaterials.Length, row.Cells.Count, row.Label);
         }
      }
      [TestMethod]
      public void SystemRowsMatchTheResolver()
      {
         var mismatches = new List<string>();
         int checkedRows = 0;
         foreach (GlassStudioPage.FallbackRow row in GlassStudioPage.FallbackRows.Where(r => !r.IsOverride))
         {
            checkedRows++;
            var env = new BackdropEnvironment(row.Os, true, false, false);
            for (int i = 0; i < GlassStudioPage.MatrixMaterials.Length; i++)
            {
               WindowBackdropType material = GlassStudioPage.MatrixMaterials[i];
               string actual = Label(BackdropResolver.Resolve(material, env));
               if (actual != row.Cells[i])
               {
                  mismatches.Add(row.Label + " (" + row.Os + "), " + material + ": the page says " + row.Cells[i] + ", the resolver gives " + actual);
               }
            }
         }
         Assert.AreEqual(7, checkedRows);
         Assert.AreEqual(0, mismatches.Count, string.Join(Environment.NewLine, mismatches));
      }
      [TestMethod]
      public void OverrideRowIsSolidAndResolvesToNoSteps()
      {
         GlassStudioPage.FallbackRow row = GlassStudioPage.FallbackRows.Single(r => r.IsOverride);
         Assert.AreSame(row, GlassStudioPage.FallbackRows[0]);
         Assert.AreEqual("By OS", row.Corners);
         var env = new BackdropEnvironment(row.Os, true, true, false);
         for (int i = 0; i < GlassStudioPage.MatrixMaterials.Length; i++)
         {
            Assert.AreEqual("Solid", row.Cells[i], GlassStudioPage.MatrixMaterials[i].ToString());
            Assert.AreEqual(0, BackdropResolver.Resolve(GlassStudioPage.MatrixMaterials[i], env).Steps.Count, GlassStudioPage.MatrixMaterials[i].ToString());
         }
      }
      [TestMethod]
      public void EachSystemRowIsHighlightedForItsOwnVersion()
      {
         for (int i = 0; i < GlassStudioPage.FallbackRows.Count; i++)
         {
            GlassStudioPage.FallbackRow row = GlassStudioPage.FallbackRows[i];
            if (!row.IsOverride)
            {
               Assert.AreEqual(i, GlassStudioPage.RowFor(row.Os), row.Label);
            }
         }
         Assert.AreEqual(6, GlassStudioPage.RowFor(new Version(10, 0, 17133)));
         Assert.AreEqual(5, GlassStudioPage.RowFor(new Version(10, 0, 17762)));
      }
   }
}
