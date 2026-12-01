using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.Windowing
{
   [TestClass]
   public class BackdropApplierTests
   {
      private sealed class FakeDwmApi : IDwmApi
      {
         internal readonly List<string> Calls = new List<string>();
         internal readonly List<(int State, int Flags, uint Color)> AccentCalls = new List<(int State, int Flags, uint Color)>();
         internal Func<int, int, int> AttributeResult = (attribute, value) => 0;
         internal bool AccentResult = true;

         public int SetWindowAttribute(IntPtr hwnd, int attribute, int value)
         {
            Calls.Add(attribute + "=" + value);
            return AttributeResult(attribute, value);
         }

         public bool SetAccentPolicy(IntPtr hwnd, int accentState, int accentFlags, uint gradientColorAbgr)
         {
            Calls.Add("accent:" + accentState);
            AccentCalls.Add((accentState, accentFlags, gradientColorAbgr));
            return AccentResult;
         }

         public int ExtendFrameIntoClientArea(IntPtr hwnd, int left, int right, int top, int bottom)
         {
            Calls.Add("extend");
            return 0;
         }

         public int EnableBlurBehind(IntPtr hwnd, bool enable)
         {
            Calls.Add("blurbehind:" + enable);
            return 0;
         }
      }

      private static readonly IntPtr Hwnd = new IntPtr(0x1234);
      private const int Failure = unchecked((int)0x80004005);

      private static BackdropPlan Plan(WindowBackdropType requested, string os = "10.0.22621")
      {
         return BackdropResolver.Resolve(requested, new BackdropEnvironment(Version.Parse(os), true, false, false));
      }

      [TestMethod]
      public void FirstSuccessfulStepWins()
      {
         var api = new FakeDwmApi();
         BackdropResult result = BackdropApplier.Apply(Hwnd, Plan(WindowBackdropType.Mica), BackdropMechanism.None, api);
         CollectionAssert.AreEqual(new[] { "38=2" }, api.Calls);
         Assert.AreEqual(WindowBackdropType.Mica, result.Actual);
         Assert.AreEqual(BackdropMechanism.SystemBackdrop, result.Mechanism);
         Assert.AreEqual(0.0, result.AutoTintOpacity);
      }

      [TestMethod]
      public void FailedStepFallsThroughToTheNext()
      {
         var api = new FakeDwmApi { AttributeResult = (attribute, value) => attribute == 38 ? Failure : 0 };
         BackdropResult result = BackdropApplier.Apply(Hwnd, Plan(WindowBackdropType.Mica), BackdropMechanism.None, api);
         CollectionAssert.AreEqual(new[] { "38=2", "1029=1" }, api.Calls);
         Assert.AreEqual(WindowBackdropType.Mica, result.Actual);
         Assert.AreEqual(BackdropMechanism.LegacyMica, result.Mechanism);
      }

      [TestMethod]
      public void TabbedFallsBackToMicaWhenTabbedIsRejected()
      {
         var api = new FakeDwmApi { AttributeResult = (attribute, value) => value == 4 ? Failure : 0 };
         BackdropResult result = BackdropApplier.Apply(Hwnd, Plan(WindowBackdropType.Tabbed), BackdropMechanism.None, api);
         CollectionAssert.AreEqual(new[] { "38=4", "38=2" }, api.Calls);
         Assert.AreEqual(WindowBackdropType.Mica, result.Actual);
      }

      [TestMethod]
      public void AcrylicUsesBlurWhenSystemBackdropFails()
      {
         var api = new FakeDwmApi { AttributeResult = (attribute, value) => Failure };
         BackdropResult result = BackdropApplier.Apply(Hwnd, Plan(WindowBackdropType.Acrylic), BackdropMechanism.None, api);
         CollectionAssert.AreEqual(new[] { "38=3", "accent:3" }, api.Calls);
         Assert.AreEqual(WindowBackdropType.Acrylic, result.Actual);
         Assert.AreEqual(BackdropMechanism.AccentBlur, result.Mechanism);
         Assert.AreEqual(0.6, result.AutoTintOpacity);
      }

      [TestMethod]
      public void EveryStepFailingYieldsNone()
      {
         var api = new FakeDwmApi { AttributeResult = (attribute, value) => Failure, AccentResult = false };
         BackdropResult result = BackdropApplier.Apply(Hwnd, Plan(WindowBackdropType.Acrylic), BackdropMechanism.None, api, new object());
         Assert.AreEqual(WindowBackdropType.None, result.Actual);
         Assert.AreEqual(BackdropMechanism.None, result.Mechanism);
         Assert.AreEqual(1.0, result.AutoTintOpacity);
         Assert.AreEqual(2, api.Calls.Count);
      }

      [TestMethod]
      public void EmptyPlanMakesNoCallsWithoutAPreviousMechanism()
      {
         var api = new FakeDwmApi();
         BackdropResult result = BackdropApplier.Apply(Hwnd, Plan(WindowBackdropType.None), BackdropMechanism.None, api);
         Assert.AreEqual(0, api.Calls.Count);
         Assert.AreEqual(WindowBackdropType.None, result.Actual);
      }

      [TestMethod]
      public void PreviousSystemBackdropIsResetFirst()
      {
         var api = new FakeDwmApi();
         BackdropApplier.Apply(Hwnd, Plan(WindowBackdropType.None), BackdropMechanism.SystemBackdrop, api);
         CollectionAssert.AreEqual(new[] { "38=1" }, api.Calls);
      }

      [TestMethod]
      public void PreviousLegacyMicaIsResetFirst()
      {
         var api = new FakeDwmApi();
         BackdropApplier.Apply(Hwnd, Plan(WindowBackdropType.Acrylic, "10.0.22000"), BackdropMechanism.LegacyMica, api);
         CollectionAssert.AreEqual(new[] { "1029=0", "accent:3" }, api.Calls);
      }

      [TestMethod]
      public void PreviousAccentBlurIsResetFirst()
      {
         var api = new FakeDwmApi();
         BackdropResult result = BackdropApplier.Apply(Hwnd, Plan(WindowBackdropType.Mica), BackdropMechanism.AccentBlur, api);
         CollectionAssert.AreEqual(new[] { "accent:0", "38=2" }, api.Calls);
         Assert.AreEqual(WindowBackdropType.Mica, result.Actual);
      }

      [DataTestMethod]
      [DataRow("SystemBackdrop", "38=1")]
      [DataRow("LegacyMica", "1029=0")]
      [DataRow("AccentBlur", "accent:0")]
      public void ReleaseSendsTheResetOfThePreviousMechanism(string previous, string expected)
      {
         var api = new FakeDwmApi();
         BackdropApplier.Release(Hwnd, (BackdropMechanism)Enum.Parse(typeof(BackdropMechanism), previous), api);
         CollectionAssert.AreEqual(new[] { expected }, api.Calls);
      }
      [TestMethod]
      public void ReleaseWithoutAPreviousMechanismMakesNoCalls()
      {
         var api = new FakeDwmApi();
         BackdropApplier.Release(Hwnd, BackdropMechanism.None, api);
         Assert.AreEqual(0, api.Calls.Count);
      }
      [TestMethod]
      public void AcrylicBlurMakesOneAccentCallWithItsColor()
      {
         var api = new FakeDwmApi();
         BackdropResult result = BackdropApplier.Apply(Hwnd, Plan(WindowBackdropType.AcrylicBlur), BackdropMechanism.None, api);
         CollectionAssert.AreEqual(new[] { (4, 0, 0x01000000u) }, api.AccentCalls);
         Assert.AreEqual(1, api.Calls.Count);
         Assert.AreEqual(WindowBackdropType.AcrylicBlur, result.Actual);
         Assert.AreEqual(BackdropMechanism.AccentBlur, result.Mechanism);
         Assert.AreEqual(0.5, result.AutoTintOpacity);
         Assert.AreEqual(3, result.Step.MotionValue);
      }

      [TestMethod]
      public void BlurAndTransparentUseTheirAccentStates()
      {
         var blurApi = new FakeDwmApi();
         BackdropResult blur = BackdropApplier.Apply(Hwnd, Plan(WindowBackdropType.Blur), BackdropMechanism.None, blurApi);
         CollectionAssert.AreEqual(new[] { (3, 0, 0u) }, blurApi.AccentCalls);
         Assert.AreEqual(WindowBackdropType.Blur, blur.Actual);
         Assert.AreEqual(0.6, blur.AutoTintOpacity);
         var transparentApi = new FakeDwmApi();
         BackdropResult transparent = BackdropApplier.Apply(Hwnd, Plan(WindowBackdropType.Transparent), BackdropMechanism.None, transparentApi);
         CollectionAssert.AreEqual(new[] { (2, 2, 0u) }, transparentApi.AccentCalls);
         Assert.AreEqual(WindowBackdropType.Transparent, transparent.Actual);
         Assert.AreEqual(0.3, transparent.AutoTintOpacity);
      }

      [TestMethod]
      public void MotionStateNeedsAnAccentStepWithAMotionValue()
      {
         var api = new FakeDwmApi();
         BackdropStep mica = Plan(WindowBackdropType.Mica).Steps[0];
         BackdropStep blur = Plan(WindowBackdropType.Blur).Steps[0];
         BackdropStep acrylic = Plan(WindowBackdropType.AcrylicBlur).Steps[0];
         Assert.IsFalse(BackdropApplier.ApplyMotionState(Hwnd, mica, true, api));
         Assert.IsFalse(BackdropApplier.ApplyMotionState(Hwnd, blur, true, api));
         Assert.IsFalse(BackdropApplier.ApplyMotionState(IntPtr.Zero, acrylic, true, api));
         Assert.IsFalse(BackdropApplier.ApplyMotionState(Hwnd, default(BackdropStep), true, api));
         Assert.AreEqual(0, api.Calls.Count);
      }

      [TestMethod]
      public void MotionStateSwapsBetweenLightAndFullAcrylic()
      {
         var api = new FakeDwmApi();
         BackdropStep acrylic = Plan(WindowBackdropType.AcrylicBlur).Steps[0];
         Assert.IsTrue(BackdropApplier.ApplyMotionState(Hwnd, acrylic, true, api));
         Assert.IsTrue(BackdropApplier.ApplyMotionState(Hwnd, acrylic, false, api));
         CollectionAssert.AreEqual(new[] { (3, 0, 0x01000000u), (4, 0, 0x01000000u) }, api.AccentCalls);
      }

      [TestMethod]
      public void MotionStateFailureWarnsOnce()
      {
         var api = new FakeDwmApi { AccentResult = false };
         BackdropStep acrylic = Plan(WindowBackdropType.AcrylicBlur).Steps[0];
         var owner = new object();
         using (var capture = new TraceCapture())
         {
            Assert.IsTrue(BackdropApplier.ApplyMotionState(Hwnd, acrylic, true, api, owner));
            Assert.IsTrue(BackdropApplier.ApplyMotionState(Hwnd, acrylic, false, api, owner));
            Assert.AreEqual(1, capture.Events.Count(e => e.Type == TraceEventType.Warning && e.Message.Contains("Backdrop.Motion")));
         }
         Assert.AreEqual(2, api.AccentCalls.Count);
      }
   }
}