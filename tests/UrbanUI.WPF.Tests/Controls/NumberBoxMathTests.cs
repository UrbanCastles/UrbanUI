using System;
using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class NumberBoxMathTests
   {
      private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
      [TestMethod]
      public void StepAddsAndClamps()
      {
         Assert.AreEqual(6, NumberBoxMath.Step(5, 1, 0, 10, false));
         Assert.AreEqual(10, NumberBoxMath.Step(9.5, 1, 0, 10, false));
         Assert.AreEqual(0, NumberBoxMath.Step(0.5, -1, 0, 10, false));
      }
      [TestMethod]
      public void StepFromNaNStartsAtZeroClamped()
      {
         Assert.AreEqual(1, NumberBoxMath.Step(double.NaN, 1, double.NegativeInfinity, double.PositiveInfinity, false));
         Assert.AreEqual(6, NumberBoxMath.Step(double.NaN, 1, 5, 10, false));
      }
      [TestMethod]
      public void StepWrapsOnlyWithFiniteLimits()
      {
         Assert.AreEqual(0, NumberBoxMath.Step(10, 1, 0, 10, true));
         Assert.AreEqual(10, NumberBoxMath.Step(0, -1, 0, 10, true));
         Assert.AreEqual(double.PositiveInfinity, NumberBoxMath.Step(5, double.PositiveInfinity, 0, double.PositiveInfinity, true));
      }
      [TestMethod]
      public void TryParseHandlesNumbersEmptyAndGarbage()
      {
         Assert.IsTrue(NumberBoxMath.TryParse("12.5", Invariant, out double value));
         Assert.AreEqual(12.5, value);
         Assert.IsTrue(NumberBoxMath.TryParse("1,234", Invariant, out value));
         Assert.AreEqual(1234, value);
         Assert.IsTrue(NumberBoxMath.TryParse("  ", Invariant, out value));
         Assert.IsTrue(double.IsNaN(value));
         Assert.IsTrue(NumberBoxMath.TryParse(null, Invariant, out value));
         Assert.IsTrue(double.IsNaN(value));
         Assert.IsFalse(NumberBoxMath.TryParse("abc", Invariant, out value));
         Assert.IsFalse(NumberBoxMath.TryParse("Infinity", Invariant, out value));
      }
      [TestMethod]
      public void FormatUsesFormatAndBlanksNaN()
      {
         Assert.AreEqual("", NumberBoxMath.Format(double.NaN, "G", Invariant));
         Assert.AreEqual("5", NumberBoxMath.Format(5, "G", Invariant));
         Assert.AreEqual("5.00", NumberBoxMath.Format(5, "F2", Invariant));
         Assert.AreEqual("5", NumberBoxMath.Format(5, null, Invariant));
         Assert.AreEqual("5", NumberBoxMath.Format(5, "Z9", Invariant));
      }
   }
}
