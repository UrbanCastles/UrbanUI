using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class NumberBoxTests
   {
      private static NumberBox Create()
      {
         var box = new NumberBox();
         PartAssert.HasParts(box, "PART_TextBox", "PART_UpButton", "PART_DownButton");
         return box;
      }
      [TestMethod]
      public void DefaultsAreSet()
      {
         WpfTestHost.Run(() =>
         {
            var box = new NumberBox();
            Assert.IsTrue(double.IsNaN(box.Value));
            Assert.AreEqual(double.NegativeInfinity, box.Minimum);
            Assert.AreEqual(double.PositiveInfinity, box.Maximum);
            Assert.AreEqual(1, box.SmallChange);
            Assert.AreEqual(10, box.LargeChange);
            Assert.AreEqual("G", box.NumberFormat);
            Assert.IsFalse(box.IsWrapEnabled);
            Assert.AreEqual(NumberBoxSpinButtonPlacement.Inline, box.SpinButtonPlacement);
         });
      }
      [TestMethod]
      public void TemplateHasPartsWithAndWithoutAppResources()
      {
         WpfTestHost.Run(() => Create());
         WpfTestHost.RunWithoutAppResources(() => Create());
      }
      [TestMethod]
      public void ValueIsClampedToRange()
      {
         WpfTestHost.Run(() =>
         {
            var box = new NumberBox { Minimum = 0, Maximum = 10 };
            box.Value = 50;
            Assert.AreEqual(10, box.Value);
            box.Value = -5;
            Assert.AreEqual(0, box.Value);
            box.Value = double.NaN;
            Assert.IsTrue(double.IsNaN(box.Value));
            box.Value = 4;
            box.Maximum = 3;
            Assert.AreEqual(3, box.Value);
         });
      }
      [TestMethod]
      public void MaximumBelowMinimumIsRaised()
      {
         WpfTestHost.Run(() =>
         {
            var box = new NumberBox { Minimum = 5 };
            box.Maximum = 2;
            Assert.AreEqual(5, box.Maximum);
            var other = new NumberBox { Maximum = 10 };
            other.Minimum = 20;
            Assert.AreEqual(20, other.Maximum);
         });
      }
      [TestMethod]
      public void InvalidLimitsAndStepsAreRejected()
      {
         WpfTestHost.Run(() =>
         {
            var box = new NumberBox();
            Assert.ThrowsException<ArgumentException>(() => box.Minimum = double.NaN);
            Assert.ThrowsException<ArgumentException>(() => box.Maximum = double.NaN);
            Assert.ThrowsException<ArgumentException>(() => box.SmallChange = 0);
            Assert.ThrowsException<ArgumentException>(() => box.SmallChange = -1);
            Assert.ThrowsException<ArgumentException>(() => box.LargeChange = double.NaN);
            Assert.ThrowsException<ArgumentException>(() => box.LargeChange = double.PositiveInfinity);
         });
      }
      [TestMethod]
      public void InvalidTextRevertsOnCommit()
      {
         WpfTestHost.Run(() =>
         {
            NumberBox box = Create();
            box.Value = 5;
            box.InputTextBox.Text = "abc";
            Assert.IsTrue(box.HandleKey(Key.Enter, ModifierKeys.None));
            Assert.AreEqual(5, box.Value);
            Assert.AreEqual("5", box.InputTextBox.Text);
         });
      }
      [TestMethod]
      public void ValidTextCommitsAndEmptyTextGivesNaN()
      {
         WpfTestHost.Run(() =>
         {
            NumberBox box = Create();
            box.InputTextBox.Text = "7";
            box.HandleKey(Key.Enter, ModifierKeys.None);
            Assert.AreEqual(7, box.Value);
            box.InputTextBox.Text = "";
            box.HandleKey(Key.Enter, ModifierKeys.None);
            Assert.IsTrue(double.IsNaN(box.Value));
            Assert.AreEqual(string.Empty, box.InputTextBox.Text);
         });
      }
      [TestMethod]
      public void EscapeRevertsTypedText()
      {
         WpfTestHost.Run(() =>
         {
            NumberBox box = Create();
            box.Value = 3;
            box.InputTextBox.Text = "99";
            Assert.IsTrue(box.HandleKey(Key.Escape, ModifierKeys.None));
            Assert.AreEqual("3", box.InputTextBox.Text);
            Assert.AreEqual(3, box.Value);
         });
      }
      [TestMethod]
      public void ArrowAndPageKeysStepBySmallAndLargeChange()
      {
         WpfTestHost.Run(() =>
         {
            NumberBox box = Create();
            box.Value = 5;
            Assert.IsTrue(box.HandleKey(Key.Up, ModifierKeys.None));
            Assert.AreEqual(6, box.Value);
            Assert.IsTrue(box.HandleKey(Key.Down, ModifierKeys.None));
            Assert.AreEqual(5, box.Value);
            Assert.IsTrue(box.HandleKey(Key.PageUp, ModifierKeys.None));
            Assert.AreEqual(15, box.Value);
            Assert.IsTrue(box.HandleKey(Key.PageDown, ModifierKeys.None));
            Assert.AreEqual(5, box.Value);
            box.SmallChange = 0.5;
            box.HandleKey(Key.Up, ModifierKeys.None);
            Assert.AreEqual(5.5, box.Value);
            Assert.IsFalse(box.HandleKey(Key.A, ModifierKeys.None));
         });
      }
      [TestMethod]
      public void StepRespectsLimitsAndWrap()
      {
         WpfTestHost.Run(() =>
         {
            NumberBox box = Create();
            box.Minimum = 0;
            box.Maximum = 10;
            box.Value = 10;
            box.HandleKey(Key.Up, ModifierKeys.None);
            Assert.AreEqual(10, box.Value);
            box.IsWrapEnabled = true;
            box.HandleKey(Key.Up, ModifierKeys.None);
            Assert.AreEqual(0, box.Value);
         });
      }
      [TestMethod]
      public void ValueChangedIsRaised()
      {
         WpfTestHost.Run(() =>
         {
            var box = new NumberBox();
            double seen = double.NaN;
            int count = 0;
            box.ValueChanged += (s, e) => { seen = e.NewValue; count++; };
            box.Value = 4;
            Assert.AreEqual(1, count);
            Assert.AreEqual(4, seen);
         });
      }
      [TestMethod]
      public void AutomationPeerExposesRangeValue()
      {
         WpfTestHost.Run(() =>
         {
            var peer = UIElementAutomationPeer.CreatePeerForElement(new NumberBox { Header = "Quantity", Minimum = 1, Maximum = 9, Value = 3 });
            Assert.AreEqual("Quantity", peer.GetName());
            Assert.AreEqual(AutomationControlType.Spinner, peer.GetAutomationControlType());
            var provider = peer.GetPattern(PatternInterface.RangeValue) as System.Windows.Automation.Provider.IRangeValueProvider;
            Assert.IsNotNull(provider);
            Assert.AreEqual(3, provider.Value);
            Assert.AreEqual(9, provider.Maximum);
         });
      }
   }
}
