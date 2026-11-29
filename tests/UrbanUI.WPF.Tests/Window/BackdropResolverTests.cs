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
      private const string Win10_1709 = "10.0.16299";
      private const string Win10_1803 = "10.0.17134";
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

      private static string DescribeAccent(BackdropPlan plan)
      {
         return string.Join(">", plan.Steps.Select(s =>
         {
            switch (s.Mechanism)
            {
               case BackdropMechanism.SystemBackdrop: return "S" + s.Value;
               case BackdropMechanism.LegacyMica: return "L";
               default:
                  string text = "A" + s.Value;
                  if (s.MotionValue.HasValue)
                  {
                     text += "(m" + s.MotionValue.Value + ")";
                  }
                  if (s.AccentFlags != 0)
                  {
                     text += "/f" + s.AccentFlags;
                  }
                  return text;
            }
         }));
      }

      private static readonly string[] AllOperatingSystems = { Win7, Win10Rtm, Win10_1709, Win10_1803, Win10_1809, Win10_20H1, Win11, Win11_22H2 };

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
      [DataRow(WindowBackdropType.AcrylicBlur)]
      [DataRow(WindowBackdropType.Blur)]
      [DataRow(WindowBackdropType.Transparent)]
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
      [DataRow(WindowBackdropType.AcrylicBlur)]
      [DataRow(WindowBackdropType.Blur)]
      [DataRow(WindowBackdropType.Transparent)]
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
      [DataRow(WindowBackdropType.AcrylicBlur)]
      [DataRow(WindowBackdropType.Blur)]
      [DataRow(WindowBackdropType.Transparent)]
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

      [DataTestMethod]
      [DataRow(Win7, WindowBackdropType.AcrylicBlur, "", "BlurRequiresWindows10")]
      [DataRow(Win7, WindowBackdropType.Blur, "", "BlurRequiresWindows10")]
      [DataRow(Win7, WindowBackdropType.Transparent, "", "BlurRequiresWindows10")]
      [DataRow(Win10Rtm, WindowBackdropType.AcrylicBlur, "A3", "AcrylicBlurRequiresWindows10_1803")]
      [DataRow(Win10Rtm, WindowBackdropType.Blur, "A3", null)]
      [DataRow(Win10Rtm, WindowBackdropType.Transparent, "A2/f2", null)]
      [DataRow(Win10_1709, WindowBackdropType.AcrylicBlur, "A3", "AcrylicBlurRequiresWindows10_1803")]
      [DataRow(Win10_1709, WindowBackdropType.Blur, "A3", null)]
      [DataRow(Win10_1709, WindowBackdropType.Transparent, "A2/f2", null)]
      [DataRow(Win10_1803, WindowBackdropType.AcrylicBlur, "A4(m3)>A3", null)]
      [DataRow(Win10_1803, WindowBackdropType.Blur, "A3", null)]
      [DataRow(Win10_1803, WindowBackdropType.Transparent, "A2/f2", null)]
      [DataRow(Win10_1809, WindowBackdropType.AcrylicBlur, "A4(m3)>A3", null)]
      [DataRow(Win10_1809, WindowBackdropType.Blur, "A3", null)]
      [DataRow(Win10_1809, WindowBackdropType.Transparent, "A2/f2", null)]
      [DataRow(Win10_20H1, WindowBackdropType.AcrylicBlur, "A4(m3)>A3", null)]
      [DataRow(Win10_20H1, WindowBackdropType.Blur, "A3", null)]
      [DataRow(Win10_20H1, WindowBackdropType.Transparent, "A2/f2", null)]
      [DataRow(Win11, WindowBackdropType.AcrylicBlur, "A4(m3)>A3", null)]
      [DataRow(Win11, WindowBackdropType.Blur, "A3", null)]
      [DataRow(Win11, WindowBackdropType.Transparent, "A2/f2", null)]
      [DataRow(Win11_22H2, WindowBackdropType.AcrylicBlur, "A4(m3)>A3", null)]
      [DataRow(Win11_22H2, WindowBackdropType.Blur, "A3", null)]
      [DataRow(Win11_22H2, WindowBackdropType.Transparent, "A2/f2", null)]
      public void ResolvesAccentMaterialRow(string os, WindowBackdropType requested, string expectedSteps, string expectedReason)
      {
         BackdropPlan plan = BackdropResolver.Resolve(requested, Env(os));
         Assert.AreEqual(expectedSteps, DescribeAccent(plan));
         Assert.AreEqual(expectedReason, plan.FallbackReason);
      }

      [TestMethod]
      public void AccentStepsCarryFlagsColorMotionAndTint()
      {
         BackdropPlan acrylic = BackdropResolver.Resolve(WindowBackdropType.AcrylicBlur, Env(Win11_22H2));
         AssertStep(acrylic.Steps[0], 4, 0, 0x01000000u, 3, 0.5, WindowBackdropType.AcrylicBlur);
         AssertStep(acrylic.Steps[1], 3, 0, 0u, null, 0.6, WindowBackdropType.Blur);
         BackdropPlan blur = BackdropResolver.Resolve(WindowBackdropType.Blur, Env(Win11_22H2));
         AssertStep(blur.Steps[0], 3, 0, 0u, null, 0.6, WindowBackdropType.Blur);
         BackdropPlan transparent = BackdropResolver.Resolve(WindowBackdropType.Transparent, Env(Win11_22H2));
         AssertStep(transparent.Steps[0], 2, 2, 0u, null, 0.3, WindowBackdropType.Transparent);
      }

      [TestMethod]
      public void AcrylicBlurBefore1803ResultsInBlur()
      {
         BackdropPlan plan = BackdropResolver.Resolve(WindowBackdropType.AcrylicBlur, Env(Win10_1709));
         Assert.AreEqual(1, plan.Steps.Count);
         AssertStep(plan.Steps[0], 3, 0, 0u, null, 0.6, WindowBackdropType.Blur);
         Assert.AreEqual("AcrylicBlurRequiresWindows10_1803", plan.FallbackReason);
      }

      [TestMethod]
      public void ExistingMaterialsKeepZeroFlagsAndNoMotion()
      {
         WindowBackdropType[] existing = { WindowBackdropType.Auto, WindowBackdropType.Mica, WindowBackdropType.Tabbed, WindowBackdropType.Acrylic };
         foreach (string os in AllOperatingSystems)
         {
            foreach (WindowBackdropType requested in existing)
            {
               foreach (BackdropStep step in BackdropResolver.Resolve(requested, Env(os)).Steps)
               {
                  string context = requested + " on " + os;
                  Assert.AreEqual(0, step.AccentFlags, context);
                  Assert.AreEqual(0u, step.GradientColor, context);
                  Assert.IsNull(step.MotionValue, context);
               }
            }
         }
      }

      private static void AssertStep(BackdropStep step, int value, int flags, uint color, int? motion, double tint, WindowBackdropType result)
      {
         Assert.AreEqual(BackdropMechanism.AccentBlur, step.Mechanism);
         Assert.AreEqual(value, step.Value);
         Assert.AreEqual(flags, step.AccentFlags);
         Assert.AreEqual(color, step.GradientColor);
         Assert.AreEqual(motion, step.MotionValue);
         Assert.AreEqual(tint, step.AutoTintOpacity);
         Assert.AreEqual(result, step.Result);
      }
   }
}