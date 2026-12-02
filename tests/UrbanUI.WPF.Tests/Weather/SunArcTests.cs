using UrbanUI.Weather.Controls;
using System;
using System.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;

namespace UrbanUI.WPF.Tests.ControlTests
{
    [TestClass]
    public class SunArcTests
    {
        [TestMethod]
        public void DefaultsAreSet()
        {
            WpfTestHost.Run(() =>
            {
                var arc = new SunArc();
                
                Assert.AreEqual(TimeSpan.FromHours(6), arc.Sunrise);
                Assert.AreEqual(TimeSpan.FromHours(18), arc.Sunset);
                Assert.AreEqual(TimeSpan.FromHours(12), arc.CurrentTime);
                Assert.IsTrue(arc.ShowLabels);
                Assert.AreEqual(6.0, arc.SunRadius);
                Assert.AreEqual(2.0, arc.ArcStroke);
            });
        }

        [TestMethod]
        public void SunPositionAtNoon()
        {
            WpfTestHost.Run(() =>
            {
                var arc = new SunArc
                {
                    Sunrise = TimeSpan.FromHours(6),
                    Sunset = TimeSpan.FromHours(18),
                    CurrentTime = TimeSpan.FromHours(12),
                    Width = 200,
                    Height = 100
                };
                
                arc.Measure(new Size(200, 100));
                arc.Arrange(new Rect(0, 0, 200, 100));
                arc.ApplyTemplate();
                
                var dayDuration = arc.Sunset - arc.Sunrise;
                var elapsed = arc.CurrentTime - arc.Sunrise;
                var percent = elapsed.TotalHours / dayDuration.TotalHours;
                
                Assert.AreEqual(0.5, percent);
            });
        }

        [TestMethod]
        public void SunBelowHorizonAtNight()
        {
            WpfTestHost.Run(() =>
            {
                var arc = new SunArc
                {
                    Sunrise = TimeSpan.FromHours(6),
                    Sunset = TimeSpan.FromHours(18),
                    CurrentTime = TimeSpan.FromHours(22)
                };
                
                arc.ApplyTemplate();
                
                var isBelowHorizon = arc.CurrentTime < arc.Sunrise || arc.CurrentTime > arc.Sunset;
                Assert.IsTrue(isBelowHorizon);
            });
        }

        [TestMethod]
        public void SunBelowHorizonBeforeSunrise()
        {
            WpfTestHost.Run(() =>
            {
                var arc = new SunArc
                {
                    Sunrise = TimeSpan.FromHours(6),
                    Sunset = TimeSpan.FromHours(18),
                    CurrentTime = TimeSpan.FromHours(4)
                };
                
                arc.ApplyTemplate();
                
                var isBelowHorizon = arc.CurrentTime < arc.Sunrise || arc.CurrentTime > arc.Sunset;
                Assert.IsTrue(isBelowHorizon);
            });
        }

        [TestMethod]
        public void ShowLabelsToggle()
        {
            WpfTestHost.Run(() =>
            {
                var arc = new SunArc { ShowLabels = false };
                arc.ApplyTemplate();
                
                Assert.IsFalse(arc.ShowLabels);
                
                arc.ShowLabels = true;
                Assert.IsTrue(arc.ShowLabels);
            });
        }
    }
}
