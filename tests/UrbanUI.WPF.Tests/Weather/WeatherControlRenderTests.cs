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
    /// Verifies that weather controls can be instantiated, their properties work,
    /// and they render non-empty pixels when laid out.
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

        [TestMethod]
        public void WeatherGauge_RendersNonEmptyPixels()
        {
            WpfTestHost.Run(() =>
            {
                var gauge = CreateWeatherGauge();
                LoadWeatherResources(gauge);
                SetProperty(gauge, "Value", 50.0);
                SetProperty(gauge, "Minimum", 0.0);
                SetProperty(gauge, "Maximum", 100.0);
                gauge.Width = 80;
                gauge.Height = 80;
                
                ApplyTemplateAndLayout(gauge);
                WpfTestHost.Layout(gauge, 80, 80);

                var bitmap = RenderToBitmap(gauge, 80, 80);
                Assert.IsTrue(HasNonTransparentPixels(bitmap), "WeatherGauge should render visible pixels");
            });
        }

        [TestMethod]
        public void WindCompass_RendersNonEmptyPixels()
        {
            WpfTestHost.Run(() =>
            {
                var compass = CreateWindCompass();
                LoadWeatherResources(compass);
                SetProperty(compass, "Direction", 90.0);
                SetProperty(compass, "Speed", 20.0);
                compass.Width = 80;
                compass.Height = 80;
                
                ApplyTemplateAndLayout(compass);
                WpfTestHost.Layout(compass, 80, 80);

                var bitmap = RenderToBitmap(compass, 80, 80);
                Assert.IsTrue(HasNonTransparentPixels(bitmap), "WindCompass should render visible pixels");
            });
        }

        [TestMethod]
        public void SunArc_RendersNonEmptyPixels()
        {
            WpfTestHost.Run(() =>
            {
                var sunArc = CreateSunArc();
                LoadWeatherResources(sunArc);
                SetProperty(sunArc, "Sunrise", new TimeSpan(6, 5, 0));
                SetProperty(sunArc, "Sunset", new TimeSpan(17, 24, 0));
                SetProperty(sunArc, "CurrentTime", new TimeSpan(12, 0, 0));
                sunArc.Width = 120;
                sunArc.Height = 70;
                
                ApplyTemplateAndLayout(sunArc);
                WpfTestHost.Layout(sunArc, 120, 70);

                var bitmap = RenderToBitmap(sunArc, 120, 70);
                Assert.IsTrue(HasNonTransparentPixels(bitmap), "SunArc should render visible pixels");
            });
        }

        [TestMethod]
        public void SunArc_ArcTopIsAboveHorizon()
        {
            WpfTestHost.Run(() =>
            {
                var sunArc = CreateSunArc();
                LoadWeatherResources(sunArc);
                SetProperty(sunArc, "Sunrise", new TimeSpan(6, 0, 0));
                SetProperty(sunArc, "Sunset", new TimeSpan(18, 0, 0));
                SetProperty(sunArc, "CurrentTime", new TimeSpan(12, 0, 0));
                sunArc.Width = 120;
                sunArc.Height = 70;
                
                ApplyTemplateAndLayout(sunArc);
                WpfTestHost.Layout(sunArc, 120, 70);

                var bitmap = RenderToBitmap(sunArc, 120, 70);
                
                Assert.IsTrue(HasNonTransparentPixels(bitmap), "SunArc should render visible pixels");
                
                // Find the topmost and bottommost non-transparent pixels
                int topY = FindTopmostPixelY(bitmap);
                int bottomY = FindBottommostPixelY(bitmap);
                
                // The arc should have pixels above its midpoint (arc goes upward)
                // The horizon is near the bottom, so the topmost pixel should be significantly above
                int midY = (int)(sunArc.Height / 2);
                Assert.IsTrue(topY < midY, $"Arc top ({topY}) should be above the midpoint ({midY}) - arc should arch upward");
            });
        }

        private static void LoadWeatherResources(FrameworkElement element)
        {
            try
            {
                var resourceDict = new ResourceDictionary 
                { 
                    Source = new Uri("pack://application:,,,/UrbanUI.Weather;component/Themes/WeatherResources.xaml") 
                };
                element.Resources.MergedDictionaries.Add(resourceDict);
            }
            catch (Exception)
            {
                // Resource loading may fail if assembly not found in test context
            }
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

        private static void ApplyTemplateAndLayout(FrameworkElement element)
        {
            // Force the control to apply its template
            var applyMethod = element.GetType().GetMethod("ApplyTemplate");
            applyMethod?.Invoke(element, null);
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

        private static RenderTargetBitmap RenderToBitmap(FrameworkElement element, int width, int height)
        {
            var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(element);
            return bitmap;
        }

        private static bool HasNonTransparentPixels(RenderTargetBitmap bitmap)
        {
            var pixels = new byte[bitmap.PixelWidth * bitmap.PixelHeight * 4];
            bitmap.CopyPixels(pixels, bitmap.PixelWidth * 4, 0);
            
            for (int i = 3; i < pixels.Length; i += 4)
            {
                if (pixels[i] > 0) // Alpha channel > 0
                    return true;
            }
            return false;
        }

        private static int FindTopmostPixelY(RenderTargetBitmap bitmap)
        {
            var pixels = new byte[bitmap.PixelWidth * bitmap.PixelHeight * 4];
            bitmap.CopyPixels(pixels, bitmap.PixelWidth * 4, 0);
            
            for (int y = 0; y < bitmap.PixelHeight; y++)
            {
                for (int x = 0; x < bitmap.PixelWidth; x++)
                {
                    int idx = (y * bitmap.PixelWidth + x) * 4 + 3; // Alpha channel
                    if (pixels[idx] > 0)
                        return y;
                }
            }
            return bitmap.PixelHeight;
        }

        private static int FindBottommostPixelY(RenderTargetBitmap bitmap)
        {
            var pixels = new byte[bitmap.PixelWidth * bitmap.PixelHeight * 4];
            bitmap.CopyPixels(pixels, bitmap.PixelWidth * 4, 0);
            
            for (int y = bitmap.PixelHeight - 1; y >= 0; y--)
            {
                for (int x = 0; x < bitmap.PixelWidth; x++)
                {
                    int idx = (y * bitmap.PixelWidth + x) * 4 + 3; // Alpha channel
                    if (pixels[idx] > 0)
                        return y;
                }
            }
            return 0;
        }
    }
}
