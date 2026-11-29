using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls.Window;
namespace UrbanUI.WPF.Tests.Windowing
{
   [TestClass]
   public class BackdropApplierTests
   {
      private sealed class FakeDwmApi : IDwmApi
      {
         internal readonly List<string> Calls = new List<string>();
         internal Func<int, int, int> AttributeResult = (attribute, value) => 0;
         internal bool AccentResult = true;

         public int SetWindowAttribute(IntPtr hwnd, int attribute, int value)
         {
            Calls.Add(attribute + "=" + value);
            return AttributeResult(attribute, value);
         }

         public bool SetAccentPolicy(IntPtr hwnd, int accentState, uint gradientColorAbgr)
         {
            Calls.Add("accent:" + accentState);
            return AccentResult;
         }

         public int ExtendFrameIntoClientArea(IntPtr hwnd, int left, int right, int top, int bottom)
         {
            Calls.Add("extend");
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
   }
}