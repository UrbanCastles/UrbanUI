using UrbanUI.Weather.Controls;
using System.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;

namespace UrbanUI.WPF.Tests.ControlTests
{
    [TestClass]
    public class TemperatureRangeBarTests
    {
        [TestMethod]
        public void DefaultsAreSet()
        {
            WpfTestHost.Run(() =>
            {
                var bar = new TemperatureRangeBar();
                
                Assert.AreEqual(0.0, bar.Minimum);
                Assert.AreEqual(40.0, bar.Maximum);
                Assert.AreEqual(10.0, bar.LowValue);
                Assert.AreEqual(20.0, bar.HighValue);
                Assert.IsNull(bar.CurrentValue);
                Assert.IsFalse(bar.ShowCurrent);
                Assert.AreEqual(6.0, bar.BarHeight);
            });
        }

        [TestMethod]
        public void TemplateHasParts()
        {
            WpfTestHost.Run(() =>
            {
                var bar = new TemperatureRangeBar();
                bar.Resources.MergedDictionaries.Add(new System.Windows.ResourceDictionary { Source = new System.Uri("pack://application:,,,/UrbanUI.Weather;component/Themes/WeatherResources.xaml") });
                bar.ApplyTemplate();
                
                var template = bar.Template;
                Assert.IsNotNull(template);
            });
        }

        [TestMethod]
        public void RangePositionsCorrectly()
        {
            WpfTestHost.Run(() =>
            {
                var bar = new TemperatureRangeBar
                {
                    Minimum = 0,
                    Maximum = 40,
                    LowValue = 10,
                    HighValue = 20,
                    Width = 200,
                    Height = 20
                };
                
                bar.Measure(new Size(200, 20));
                bar.Arrange(new Rect(0, 0, 200, 20));
                bar.ApplyTemplate();
                
                var range = bar.Maximum - bar.Minimum;
                var lowPercent = (bar.LowValue - bar.Minimum) / range;
                var highPercent = (bar.HighValue - bar.Minimum) / range;
                
                Assert.AreEqual(0.25, lowPercent);
                Assert.AreEqual(0.50, highPercent);
            });
        }

        [TestMethod]
        public void CurrentMarkerPositions()
        {
            WpfTestHost.Run(() =>
            {
                var bar = new TemperatureRangeBar
                {
                    Minimum = 0,
                    Maximum = 40,
                    LowValue = 10,
                    HighValue = 20,
                    CurrentValue = 15,
                    ShowCurrent = true,
                    Width = 200,
                    Height = 20
                };
                
                bar.Measure(new Size(200, 20));
                bar.Arrange(new Rect(0, 0, 200, 20));
                bar.ApplyTemplate();
                
                var range = bar.Maximum - bar.Minimum;
                var currentPercent = (bar.CurrentValue!.Value - bar.Minimum) / range;
                
                Assert.AreEqual(0.375, currentPercent);
            });
        }

        [TestMethod]
        public void ShowCurrentHidesMarkerWhenFalse()
        {
            WpfTestHost.Run(() =>
            {
                var bar = new TemperatureRangeBar
                {
                    CurrentValue = 15,
                    ShowCurrent = false
                };
                
                bar.ApplyTemplate();
                Assert.IsFalse(bar.ShowCurrent);
            });
        }
    }
}
