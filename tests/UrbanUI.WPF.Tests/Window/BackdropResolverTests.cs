using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls.Window;
namespace UrbanUI.WPF.Tests.Windowing
{
   [TestClass]
   public class BackdropResolverTests
   {
      private const string Win7 = "6.1.7601";
      private const string Win10Rtm = "10.0.10240";
      private const string Win10_1809 = "10.0.17763";
      private const string Win10_20H1 = "10.0.19041";
      private const string Win11 = "10.0.22000";
      private const string Win11_22H2 = "10.0.22621";

      private static string Describe(BackdropPlan plan)
      {
         return string.Join(">", plan.Steps.Select(s =>
         {
            switch (s.Mechanism)
            {
               case BackdropMechanism.SystemBackdrop: return "S" + s.Value;
               case BackdropMechanism.LegacyMica: return "L";
               default: return "A";
            }
         }));
      }

      private static BackdropEnvironment Env(string os, bool transparency = true, bool highContrast = false, bool allowsTransparency = false)
      {
         return new BackdropEnvironment(Version.Parse(os), transparency, highContrast, allowsTransparency);
      }

      [DataTestMethod]
      [DataRow(Win7, WindowBackdropType.None, "", null)]
      [DataRow(Win7, WindowBackdropType.Auto, "", null)]
      [DataRow(Win7, WindowBackdropType.Mica, "", "MaterialRequiresWindows11")]
      [DataRow(Win7, WindowBackdropType.Tabbed, "", "MaterialRequiresWindows11")]
      [DataRow(Win7, WindowBackdropType.Acrylic, "", "BlurRequiresWindows10")]
      [DataRow(Win10Rtm, WindowBackdropType.None, "", null)]
      [DataRow(Win10Rtm, WindowBackdropType.Auto, "", null)]
      [DataRow(Win10Rtm, WindowBackdropType.Mica, "", "MaterialRequiresWindows11")]
      [DataRow(Win10Rtm, WindowBackdropType.Tabbed, "", "MaterialRequiresWindows11")]
      [DataRow(Win10Rtm, WindowBackdropType.Acrylic, "A", null)]
      [DataRow(Win10_1809, WindowBackdropType.None, "", null)]
      [DataRow(Win10_1809, WindowBackdropType.Auto, "", null)]
      [DataRow(Win10_1809, WindowBackdropType.Mica, "", "MaterialRequiresWindows11")]
      [DataRow(Win10_1809, WindowBackdropType.Tabbed, "", "MaterialRequiresWindows11")]
      [DataRow(Win10_1809, WindowBackdropType.Acrylic, "A", null)]
      [DataRow(Win10_20H1, WindowBackdropType.None, "", null)]
      [DataRow(Win10_20H1, WindowBackdropType.Auto, "", null)]
      [DataRow(Win10_20H1, WindowBackdropType.Mica, "", "MaterialRequiresWindows11")]
      [DataRow(Win10_20H1, WindowBackdropType.Tabbed, "", "MaterialRequiresWindows11")]
      [DataRow(Win10_20H1, WindowBackdropType.Acrylic, "A", null)]
      [DataRow(Win11, WindowBackdropType.None, "", null)]
      [DataRow(Win11, WindowBackdropType.Auto, "L", null)]
      [DataRow(Win11, WindowBackdropType.Mica, "L", null)]
      [DataRow(Win11, WindowBackdropType.Tabbed, "L", "MaterialRequiresWindows11")]
      [DataRow(Win11, WindowBackdropType.Acrylic, "A", null)]
      [DataRow(Win11_22H2, WindowBackdropType.None, "", null)]
      [DataRow(Win11_22H2, WindowBackdropType.Auto, "S2>L", null)]
      [DataRow(Win11_22H2, WindowBackdropType.Mica, "S2>L", null)]
      [DataRow(Win11_22H2, WindowBackdropType.Tabbed, "S4>S2>L", null)]
      [DataRow(Win11_22H2, WindowBackdropType.Acrylic, "S3>A", null)]
      public void ResolvesMatrixRow(string os, WindowBackdropType requested, string expectedSteps, string expectedReason)
      {
         BackdropPlan plan = BackdropResolver.Resolve(requested, Env(os));
         Assert.AreEqual(expectedSteps, Describe(plan));
         Assert.AreEqual(expectedReason, plan.FallbackReason);
      }

      [DataTestMethod]
      [DataRow(WindowBackdropType.Auto)]
      [DataRow(WindowBackdropType.Mica)]
      [DataRow(WindowBackdropType.Tabbed)]
      [DataRow(WindowBackdropType.Acrylic)]
      public void HighContrastForcesSolid(WindowBackdropType requested)
      {
         BackdropPlan plan = BackdropResolver.Resolve(requested, Env(Win11_22H2, highContrast: true));
         Assert.AreEqual(0, plan.Steps.Count);
         Assert.AreEqual("HighContrast", plan.FallbackReason);
      }

      [DataTestMethod]
      [DataRow(WindowBackdropType.Auto)]
      [DataRow(WindowBackdropType.Mica)]
      [DataRow(WindowBackdropType.Tabbed)]
      [DataRow(WindowBackdropType.Acrylic)]
      public void DisabledTransparencyForcesSolid(WindowBackdropType requested)
      {
         BackdropPlan plan = BackdropResolver.Resolve(requested, Env(Win11_22H2, transparency: false));
         Assert.AreEqual(0, plan.Steps.Count);
         Assert.AreEqual("TransparencyDisabled", plan.FallbackReason);
      }

      [DataTestMethod]
      [DataRow(WindowBackdropType.Auto)]
      [DataRow(WindowBackdropType.Mica)]
      [DataRow(WindowBackdropType.Tabbed)]
      [DataRow(WindowBackdropType.Acrylic)]
      public void AllowsTransparencyForcesSolid(WindowBackdropType requested)
      {
         BackdropPlan plan = BackdropResolver.Resolve(requested, Env(Win11_22H2, allowsTransparency: true));
         Assert.AreEqual(0, plan.Steps.Count);
         Assert.AreEqual("AllowsTransparency", plan.FallbackReason);
      }

      [TestMethod]
      public void HighContrastWinsOverOtherOverrides()
      {
         BackdropPlan plan = BackdropResolver.Resolve(WindowBackdropType.Mica, Env(Win11_22H2, transparency: false, highContrast: true, allowsTransparency: true));
         Assert.AreEqual("HighContrast", plan.FallbackReason);
      }

      [TestMethod]
      public void NoneNeverReportsAFallback()
      {
         BackdropPlan plan = BackdropResolver.Resolve(WindowBackdropType.None, Env(Win11_22H2, transparency: false, highContrast: true));
         Assert.AreEqual(0, plan.Steps.Count);
         Assert.IsNull(plan.FallbackReason);
      }

      [TestMethod]
      public void StepResultsAndTintOnWindows11Tabbed()
      {
         BackdropPlan plan = BackdropResolver.Resolve(WindowBackdropType.Tabbed, Env(Win11_22H2));
         Assert.AreEqual(WindowBackdropType.Tabbed, plan.Steps[0].Result);
         Assert.AreEqual(WindowBackdropType.Mica, plan.Steps[1].Result);
         Assert.AreEqual(WindowBackdropType.Mica, plan.Steps[2].Result);
         Assert.IsTrue(plan.Steps.All(s => s.AutoTintOpacity == 0.0));
      }

      [TestMethod]
      public void AcrylicTintIsZeroThroughDwmAndSixTenthsThroughBlur()
      {
         BackdropPlan plan = BackdropResolver.Resolve(WindowBackdropType.Acrylic, Env(Win11_22H2));
         Assert.AreEqual(BackdropMechanism.SystemBackdrop, plan.Steps[0].Mechanism);
         Assert.AreEqual(3, plan.Steps[0].Value);
         Assert.AreEqual(0.0, plan.Steps[0].AutoTintOpacity);
         Assert.AreEqual(BackdropMechanism.AccentBlur, plan.Steps[1].Mechanism);
         Assert.AreEqual(3, plan.Steps[1].Value);
         Assert.AreEqual(0.6, plan.Steps[1].AutoTintOpacity);
         Assert.AreEqual(WindowBackdropType.Acrylic, plan.Steps[1].Result);
      }

      [TestMethod]
      public void UnknownOperatingSystemStaysSolid()
      {
         BackdropPlan plan = BackdropResolver.Resolve(WindowBackdropType.Acrylic, new BackdropEnvironment(new Version(0, 0), true, false, false));
         Assert.AreEqual(0, plan.Steps.Count);
         Assert.AreEqual("BlurRequiresWindows10", plan.FallbackReason);
      }
   }
}