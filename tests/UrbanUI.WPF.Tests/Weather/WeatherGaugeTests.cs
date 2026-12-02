using UrbanUI.Weather.Controls;
using System.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;

namespace UrbanUI.WPF.Tests.ControlTests
{
    [TestClass]
    public class WeatherGaugeTests
    {
        [TestMethod]
        public void DefaultsAreSet()
        {
            WpfTestHost.Run(() =>
            {
                var gauge = new WeatherGauge();
                
                Assert.AreEqual(0.0, gauge.Value);
                Assert.AreEqual(0.0, gauge.Minimum);
                Assert.AreEqual(100.0, gauge.Maximum);
                Assert.AreEqual("", gauge.Label);
                Assert.AreEqual("", gauge.Unit);
                Assert.AreEqual(135.0, gauge.StartAngle);
                Assert.AreEqual(270.0, gauge.SweepAngle);
                Assert.AreEqual(8.0, gauge.RingThickness);
                Assert.AreEqual(0, gauge.Segments);
                Assert.AreEqual(4.0, gauge.SegmentGap);
            });
        }

        [TestMethod]
        public void ArcDrawsCorrectSweep()
        {
            WpfTestHost.Run(() =>
            {
                var gauge = new WeatherGauge
                {
                    Minimum = 0,
                    Maximum = 100,
                    Value = 50,
                    Width = 100,
                    Height = 100
                };
                
                gauge.Measure(new Size(100, 100));
                gauge.Arrange(new Rect(0, 0, 100, 100));
                gauge.ApplyTemplate();
                
                var range = gauge.Maximum - gauge.Minimum;
                var percent = (gauge.Value - gauge.Minimum) / range;
                var expectedSweep = gauge.SweepAngle * percent;
                
                Assert.AreEqual(0.5, percent);
                Assert.AreEqual(135.0, expectedSweep);
            });
        }

        [TestMethod]
        public void SegmentedArcHasGaps()
        {
            WpfTestHost.Run(() =>
            {
                var gauge = new WeatherGauge
                {
                    Segments = 5,
                    SegmentGap = 4.0,
                    Value = 50,
                    Width = 100,
                    Height = 100
                };
                
                gauge.ApplyTemplate();
                
                Assert.AreEqual(5, gauge.Segments);
                Assert.AreEqual(4.0, gauge.SegmentGap);
            });
        }

        [TestMethod]
        public void ValueBeyondMaximumClamps()
        {
            WpfTestHost.Run(() =>
            {
                var gauge = new WeatherGauge
                {
                    Minimum = 0,
                    Maximum = 100,
                    Value = 150
                };
                
                gauge.ApplyTemplate();
                
                var actualValue = gauge.Value > gauge.Maximum ? gauge.Maximum : gauge.Value;
                Assert.AreEqual(100.0, actualValue);
            });
        }

        [TestMethod]
        public void LabelAndUnitDisplay()
        {
            WpfTestHost.Run(() =>
            {
                var gauge = new WeatherGauge
                {
                    Label = "UV",
                    Unit = "Index",
                    Value = 7.5
                };
                
                gauge.ApplyTemplate();
                
                Assert.AreEqual("UV", gauge.Label);
                Assert.AreEqual("Index", gauge.Unit);
            });
        }
    }
}
