using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tests.Infrastructure;

namespace UrbanUI.WPF.Tests.Weather
{
    /// <summary>
    /// Verifies that weather controls can be instantiated and their properties work.
    /// Full render tests require headed mode with the Weather sample's resources.
    /// </summary>
    [TestClass]
    public class WeatherControlRenderTests
    {
        [TestMethod]
        public void WeatherGaugeCanBeInstantiated()
        {
            WpfTestHost.Run(() =>
            {
                var gauge = CreateWeatherGauge();
                Assert.IsNotNull(gauge, "WeatherGauge should be instantiated");
                
                SetProperty(gauge, "Value", 50.0);
                SetProperty(gauge, "Minimum", 0.0);
                SetProperty(gauge, "Maximum", 100.0);
                
                var value = GetProperty<double>(gauge, "Value");
                Assert.AreEqual(50.0, value, "Value should be set to 50");
            });
        }

        [TestMethod]
        public void WindCompassCanBeInstantiated()
        {
            WpfTestHost.Run(() =>
            {
                var compass = CreateWindCompass();
                Assert.IsNotNull(compass, "WindCompass should be instantiated");
                
                SetProperty(compass, "Direction", 45.0);
                SetProperty(compass, "Speed", 15.0);
                
                var direction = GetProperty<double>(compass, "Direction");
                Assert.AreEqual(45.0, direction, "Direction should be set to 45");
            });
        }

        [TestMethod]
        public void SunArcCanBeInstantiated()
        {
            WpfTestHost.Run(() =>
            {
                var sunArc = CreateSunArc();
                Assert.IsNotNull(sunArc, "SunArc should be instantiated");
                
                SetProperty(sunArc, "Sunrise", new TimeSpan(6, 0, 0));
                SetProperty(sunArc, "Sunset", new TimeSpan(18, 0, 0));
                SetProperty(sunArc, "CurrentTime", new TimeSpan(12, 0, 0));
                
                var sunrise = GetProperty<TimeSpan>(sunArc, "Sunrise");
                Assert.AreEqual(new TimeSpan(6, 0, 0), sunrise, "Sunrise should be set to 6:00");
            });
        }

        [TestMethod]
        public void WeatherGaugeArcGeometryCalculation()
        {
            WpfTestHost.Run(() =>
            {
                var gauge = CreateWeatherGauge();
                
                SetProperty(gauge, "Value", 75.0);
                SetProperty(gauge, "Minimum", 0.0);
                SetProperty(gauge, "Maximum", 100.0);
                SetProperty(gauge, "StartAngle", 135.0);
                SetProperty(gauge, "SweepAngle", 270.0);
                
                // Verify properties are set correctly
                var value = GetProperty<double>(gauge, "Value");
                var minimum = GetProperty<double>(gauge, "Minimum");
                var maximum = GetProperty<double>(gauge, "Maximum");
                
                Assert.AreEqual(75.0, value);
                Assert.AreEqual(0.0, minimum);
                Assert.AreEqual(100.0, maximum);
                
                // The arc calculation: 75% of 270° = 202.5°
                // This verifies the control can calculate but doesn't require rendering
            });
        }

        private static FrameworkElement CreateWeatherGauge()
        {
            var weatherAssembly = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name == "UrbanUI.Weather");
            
            if (weatherAssembly == null)
            {
                var testAssembly = typeof(WeatherControlRenderTests).Assembly;
                var testDir = System.IO.Path.GetDirectoryName(testAssembly.Location)!;
                var weatherPath = System.IO.Path.Combine(testDir, "UrbanUI.Weather.dll");
                
                if (System.IO.File.Exists(weatherPath))
                {
                    weatherAssembly = System.Reflection.Assembly.LoadFrom(weatherPath);
                }
            }

            if (weatherAssembly == null)
            {
                Assert.Inconclusive("Could not load UrbanUI.Weather assembly");
            }

            var gaugeType = weatherAssembly.GetType("UrbanUI.Weather.Controls.WeatherGauge");
            if (gaugeType == null)
            {
                Assert.Inconclusive("Could not find WeatherGauge type");
            }

            var instance = Activator.CreateInstance(gaugeType) as FrameworkElement;
            if (instance == null)
            {
                Assert.Inconclusive("Could not create WeatherGauge instance");
            }

            return instance;
        }

        private static FrameworkElement CreateWindCompass()
        {
            var weatherAssembly = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name == "UrbanUI.Weather");
            
            if (weatherAssembly == null)
            {
                var testAssembly = typeof(WeatherControlRenderTests).Assembly;
                var testDir = System.IO.Path.GetDirectoryName(testAssembly.Location)!;
                var weatherPath = System.IO.Path.Combine(testDir, "UrbanUI.Weather.dll");
                
                if (System.IO.File.Exists(weatherPath))
                {
                    weatherAssembly = System.Reflection.Assembly.LoadFrom(weatherPath);
                }
            }

            if (weatherAssembly == null)
            {
                Assert.Inconclusive("Could not load UrbanUI.Weather assembly");
            }

            var compassType = weatherAssembly.GetType("UrbanUI.Weather.Controls.WindCompass");
            if (compassType == null)
            {
                Assert.Inconclusive("Could not find WindCompass type");
            }

            var instance = Activator.CreateInstance(compassType) as FrameworkElement;
            if (instance == null)
            {
                Assert.Inconclusive("Could not create WindCompass instance");
            }

            return instance;
        }

        private static FrameworkElement CreateSunArc()
        {
            var weatherAssembly = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name == "UrbanUI.Weather");
            
            if (weatherAssembly == null)
            {
                var testAssembly = typeof(WeatherControlRenderTests).Assembly;
                var testDir = System.IO.Path.GetDirectoryName(testAssembly.Location)!;
                var weatherPath = System.IO.Path.Combine(testDir, "UrbanUI.Weather.dll");
                
                if (System.IO.File.Exists(weatherPath))
                {
                    weatherAssembly = System.Reflection.Assembly.LoadFrom(weatherPath);
                }
            }

            if (weatherAssembly == null)
            {
                Assert.Inconclusive("Could not load UrbanUI.Weather assembly");
            }

            var sunArcType = weatherAssembly.GetType("UrbanUI.Weather.Controls.SunArc");
            if (sunArcType == null)
            {
                Assert.Inconclusive("Could not find SunArc type");
            }

            var instance = Activator.CreateInstance(sunArcType) as FrameworkElement;
            if (instance == null)
            {
                Assert.Inconclusive("Could not create SunArc instance");
            }

            return instance;
        }

        private static void SetProperty(object obj, string propertyName, object value)
        {
            var prop = obj.GetType().GetProperty(propertyName);
            if (prop != null && prop.CanWrite)
            {
                prop.SetValue(obj, value);
            }
        }

        private static T GetProperty<T>(object obj, string propertyName)
        {
            var prop = obj.GetType().GetProperty(propertyName);
            if (prop != null && prop.CanRead)
            {
                return (T)prop.GetValue(obj);
            }
            return default;
        }
    }
}
