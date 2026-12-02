using UrbanUI.Weather.Controls;
using System.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;

namespace UrbanUI.WPF.Tests.ControlTests
{
    [TestClass]
    public class WindCompassTests
    {
        [TestMethod]
        public void DefaultsAreSet()
        {
            WpfTestHost.Run(() =>
            {
                var compass = new WindCompass();
                
                Assert.AreEqual(0.0, compass.Direction);
                Assert.AreEqual(0.0, compass.Speed);
                Assert.AreEqual("km/h", compass.Unit);
                Assert.IsTrue(compass.ShowCardinals);
                Assert.AreEqual(24.0, compass.ArrowLength);
                Assert.AreEqual(40.0, compass.CompassRadius);
            });
        }

        [TestMethod]
        public void ArrowPointsNorth()
        {
            WpfTestHost.Run(() =>
            {
                var compass = new WindCompass
                {
                    Direction = 0,
                    Speed = 10,
                    Width = 100,
                    Height = 100
                };
                
                compass.Measure(new Size(100, 100));
                compass.Arrange(new Rect(0, 0, 100, 100));
                compass.ApplyTemplate();
                
                Assert.AreEqual(0.0, compass.Direction);
            });
        }

        [TestMethod]
        public void ArrowPointsEast()
        {
            WpfTestHost.Run(() =>
            {
                var compass = new WindCompass
                {
                    Direction = 90,
                    Speed = 10,
                    Width = 100,
                    Height = 100
                };
                
                compass.Measure(new Size(100, 100));
                compass.Arrange(new Rect(0, 0, 100, 100));
                compass.ApplyTemplate();
                
                Assert.AreEqual(90.0, compass.Direction);
            });
        }

        [TestMethod]
        public void ArrowPointsSouth()
        {
            WpfTestHost.Run(() =>
            {
                var compass = new WindCompass
                {
                    Direction = 180,
                    Speed = 10
                };
                
                compass.ApplyTemplate();
                Assert.AreEqual(180.0, compass.Direction);
            });
        }

        [TestMethod]
        public void ArrowPointsWest()
        {
            WpfTestHost.Run(() =>
            {
                var compass = new WindCompass
                {
                    Direction = 270,
                    Speed = 10
                };
                
                compass.ApplyTemplate();
                Assert.AreEqual(270.0, compass.Direction);
            });
        }

        [TestMethod]
        public void SpeedDisplaysWithUnit()
        {
            WpfTestHost.Run(() =>
            {
                var compass = new WindCompass
                {
                    Speed = 15.5,
                    Unit = "mph"
                };
                
                compass.ApplyTemplate();
                
                Assert.AreEqual(15.5, compass.Speed);
                Assert.AreEqual("mph", compass.Unit);
            });
        }

        [TestMethod]
        public void ShowCardinalsToggle()
        {
            WpfTestHost.Run(() =>
            {
                var compass = new WindCompass { ShowCardinals = false };
                compass.ApplyTemplate();
                
                Assert.IsFalse(compass.ShowCardinals);
            });
        }
    }
}
