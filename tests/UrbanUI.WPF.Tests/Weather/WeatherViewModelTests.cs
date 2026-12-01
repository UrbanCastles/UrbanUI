using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Weather.Helpers;
using UrbanUI.Weather.Models;
using UrbanUI.Weather.Services;
using UrbanUI.Weather.ViewModels;
using UrbanUI.WPF.Tests.Infrastructure;

namespace UrbanUI.WPF.Tests.Weather
{
    [TestClass]
    public class WeatherViewModelTests
    {
        private class MockHttpMessageHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, Task<HttpResponseMessage>> _responseFunc;

            public MockHttpMessageHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> responseFunc)
            {
                _responseFunc = responseFunc;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                return _responseFunc(request);
            }
        }

        private class MockSettingsService : SettingsService
        {
            private WeatherSettings _settings;

            public MockSettingsService()
            {
                _settings = new WeatherSettings
                {
                    LastCity = new CityInfo { Name = "Manila", Latitude = 14.5995, Longitude = 120.9842 },
                    TemperatureUnit = "Celsius"
                };
                _settings.SavedCities.Add(_settings.LastCity);
            }

            public override WeatherSettings Load() => _settings;
            public override void Save(WeatherSettings settings) => _settings = settings;
        }

        private class TestCacheService : CacheService
        {
            public override WeatherData GetWeatherData(string key) => null;
            public override void SetWeatherData(string key, WeatherData data) { }
        }

        private OpenMeteoClient CreateMockClient(string responseJson)
        {
            var mockHandler = new MockHttpMessageHandler(req =>
            {
                return Task.FromResult(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(responseJson)
                });
            });

            var httpClient = new HttpClient(mockHandler) { BaseAddress = new Uri("https://api.open-meteo.com/") };
            httpClient.DefaultRequestHeaders.Add("User-Agent", "UrbanUI.Weather/1.0 (Educational sample app)");
            return new OpenMeteoClient(new TestCacheService(), httpClient);
        }

        [TestMethod]
        public void LoadsDefaultCity()
        {
            WpfTestHost.Run(async () =>
            {
                var settings = new MockSettingsService();
                var client = CreateMockClient(@"{
                    ""current"": {
                        ""temperature"": 32.5,
                        ""apparent_temperature"": 36.2,
                        ""weather_code"": 1,
                        ""humidity"": 65
                    },
                    ""hourly"": {
                        ""time"": [""2024-01-01T00:00""],
                        ""temperature"": [26.1],
                        ""weather_code"": [0]
                    },
                    ""daily"": {
                        ""time"": [""2024-01-01""],
                        ""temperature_max"": [32.8],
                        ""temperature_min"": [24.9],
                        ""weather_code"": [1]
                    }
                }");

                var viewModel = new WeatherViewModel(client, settings);
                await viewModel.LoadDefaultCityAsync();

                Assert.IsNotNull(viewModel.CurrentCity);
                Assert.AreEqual("Manila", viewModel.CurrentCity.Name);
                Assert.AreEqual(14.5995, viewModel.CurrentCity.Latitude, 0.0001);
                Assert.AreEqual(120.9842, viewModel.CurrentCity.Longitude, 0.0001);
            });
        }

        [TestMethod]
        public void SwitchesCities()
        {
            WpfTestHost.Run(async () =>
            {
                var settings = new MockSettingsService();
                var client = CreateMockClient(@"{
                    ""current"": {
                        ""temperature"": 20.0,
                        ""apparent_temperature"": 18.0,
                        ""weather_code"": 0,
                        ""humidity"": 50
                    },
                    ""hourly"": {
                        ""time"": [""2024-01-01T00:00""],
                        ""temperature"": [19.0],
                        ""weather_code"": [0]
                    },
                    ""daily"": {
                        ""time"": [""2024-01-01""],
                        ""temperature_max"": [22.0],
                        ""temperature_min"": [18.0],
                        ""weather_code"": [0]
                    }
                }");

                var viewModel = new WeatherViewModel(client, settings);
                var newCity = new CityInfo { Name = "Tokyo", Latitude = 35.6762, Longitude = 139.6503 };
                
                await viewModel.LoadWeatherAsync(newCity);

                Assert.IsNotNull(viewModel.CurrentCity);
                Assert.AreEqual("Tokyo", viewModel.CurrentCity.Name);
                Assert.AreEqual("20°", viewModel.Temperature);
                Assert.AreEqual("Clear", viewModel.Condition);
                Assert.IsFalse(viewModel.IsLoading);
                Assert.IsFalse(viewModel.IsOffline);
            });
        }

        [TestMethod]
        public void ConvertsUnits()
        {
            var celsiusTemp = 25.0;
            var fahrenheitTemp = UnitConverter.CelsiusToFahrenheit(celsiusTemp);
            Assert.AreEqual(77.0, fahrenheitTemp, 0.1);

            var celsiusFormatted = UnitConverter.FormatTemperature(celsiusTemp, "Celsius");
            Assert.AreEqual("25°", celsiusFormatted);

            var fahrenheitFormatted = UnitConverter.FormatTemperature(celsiusTemp, "Fahrenheit");
            Assert.AreEqual("77°", fahrenheitFormatted);

            var speed = 10.0;
            var mph = UnitConverter.KmhToMph(speed);
            Assert.AreEqual(6.21371, mph, 0.0001);

            var speedFormatted = UnitConverter.FormatSpeed(speed, "kmh");
            Assert.AreEqual("10 kmh", speedFormatted);
        }

        [TestMethod]
        public void ComputesSkyCondition()
        {
            Assert.AreEqual("Clear", WmoCodeMapper.GetCondition(0));
            Assert.AreEqual("Cloudy", WmoCodeMapper.GetCondition(1));
            Assert.AreEqual("Cloudy", WmoCodeMapper.GetCondition(2));
            Assert.AreEqual("Cloudy", WmoCodeMapper.GetCondition(3));
            Assert.AreEqual("Fog", WmoCodeMapper.GetCondition(45));
            Assert.AreEqual("Fog", WmoCodeMapper.GetCondition(48));
            Assert.AreEqual("Rain", WmoCodeMapper.GetCondition(61));
            Assert.AreEqual("Rain", WmoCodeMapper.GetCondition(80));
            Assert.AreEqual("Snow", WmoCodeMapper.GetCondition(71));
            Assert.AreEqual("Snow", WmoCodeMapper.GetCondition(85));
            Assert.AreEqual("Storm", WmoCodeMapper.GetCondition(95));
            Assert.AreEqual("Storm", WmoCodeMapper.GetCondition(99));

            Assert.AreEqual("WeatherSun", WmoCodeMapper.GetIconName(0, true));
            Assert.AreEqual("WeatherMoon", WmoCodeMapper.GetIconName(0, false));
            Assert.AreEqual("WeatherCloudSun", WmoCodeMapper.GetIconName(1, true));
            Assert.AreEqual("WeatherCloudMoon", WmoCodeMapper.GetIconName(1, false));
            Assert.AreEqual("WeatherCloud", WmoCodeMapper.GetIconName(3, true));
            Assert.AreEqual("WeatherFog", WmoCodeMapper.GetIconName(45, true));
            Assert.AreEqual("WeatherRain", WmoCodeMapper.GetIconName(61, true));
            Assert.AreEqual("WeatherSnow", WmoCodeMapper.GetIconName(71, true));
            Assert.AreEqual("WeatherStorm", WmoCodeMapper.GetIconName(95, true));
        }

        [TestMethod]
        public void ComputesTimeOfDay()
        {
            var midnight = TimeSpan.Zero;
            var noon = TimeSpan.FromHours(12);
            var evening = TimeSpan.FromHours(18);
            var lateNight = TimeSpan.FromHours(23);

            var format24h = UnitConverter.FormatTime(midnight, "24h");
            Assert.AreEqual("00:00", format24h);

            var format24hNoon = UnitConverter.FormatTime(noon, "24h");
            Assert.AreEqual("12:00", format24hNoon);

            var format12hMidnight = UnitConverter.FormatTime(midnight, "12h");
            Assert.AreEqual("12:00 AM", format12hMidnight);

            var format12hNoon = UnitConverter.FormatTime(noon, "12h");
            Assert.AreEqual("12:00 PM", format12hNoon);

            var format12hEvening = UnitConverter.FormatTime(evening, "12h");
            Assert.AreEqual("6:00 PM", format12hEvening);

            var format12hLateNight = UnitConverter.FormatTime(lateNight, "12h");
            Assert.AreEqual("11:00 PM", format12hLateNight);
        }

        [TestMethod]
        public void ParsesAirQualityFromFixture()
        {
            // Sample response from the air quality API
            var airQualityJson = @"{
                ""current"": {
                    ""time"": ""2024-01-01T12:00"",
                    ""european_aqi"": 42,
                    ""us_aqi"": 65,
                    ""pm10"": 15.2,
                    ""pm2_5"": 8.3
                }
            }";

            var options = new System.Text.Json.JsonSerializerOptions();
            var airQuality = System.Text.Json.JsonSerializer.Deserialize<AirQualityData>(airQualityJson, options);

            Assert.IsNotNull(airQuality);
            Assert.IsNotNull(airQuality.Current);
            Assert.AreEqual(42, airQuality.Current.EuropeanAqi);
            Assert.AreEqual(65, airQuality.Current.UsAqi);
            Assert.AreEqual(15.2, airQuality.Current.Pm10.GetValueOrDefault(), 0.01);
            Assert.AreEqual(8.3, airQuality.Current.Pm25.GetValueOrDefault(), 0.01);
        }

        [TestMethod]
        public void AirQualityTileShowsValue()
        {
            WpfTestHost.Run(async () =>
            {
                var settings = new MockSettingsService();
                var mockHandler = new MockHttpMessageHandler(req =>
                {
                    var responseJson = req.RequestUri.Host.Contains("air-quality")
                        ? @"{
                            ""current"": {
                                ""time"": ""2024-01-01T12:00"",
                                ""european_aqi"": 42,
                                ""us_aqi"": 55
                            }
                        }"
                        : @"{
                            ""current"": {
                                ""temperature_2m"": 25.0,
                                ""apparent_temperature"": 26.0,
                                ""weather_code"": 0,
                                ""wind_speed_10m"": 10.0,
                                ""wind_direction_10m"": 180,
                                ""relative_humidity_2m"": 50,
                                ""pressure_msl"": 1013.25
                            },
                            ""hourly"": {
                                ""time"": [""2024-01-01T00:00""],
                                ""temperature_2m"": [24.0],
                                ""weather_code"": [0]
                            },
                            ""daily"": {
                                ""time"": [""2024-01-01""],
                                ""temperature_2m_max"": [28.0],
                                ""temperature_2m_min"": [22.0],
                                ""weather_code"": [0],
                                ""uv_index_max"": [6.5],
                                ""sunrise"": [""2024-01-01T06:00""],
                                ""sunset"": [""2024-01-01T18:00""]
                            }
                        }";
                    return Task.FromResult(new HttpResponseMessage
                    {
                        StatusCode = HttpStatusCode.OK,
                        Content = new StringContent(responseJson)
                    });
                });

                var httpClient = new HttpClient(mockHandler) { BaseAddress = new Uri("https://api.open-meteo.com/") };
                httpClient.DefaultRequestHeaders.Add("User-Agent", "UrbanUI.Weather/1.0 (Educational sample app)");
                var client = new OpenMeteoClient(new TestCacheService(), httpClient);

                var viewModel = new WeatherViewModel(client, settings);
                await viewModel.LoadWeatherAsync(new CityInfo { Name = "Test", Latitude = 0, Longitude = 0 });

                // Find the Air Quality tile (index 6)
                Assert.IsTrue(viewModel.DetailTiles.Count >= 7, "Should have at least 7 detail tiles");
                var airQualityTile = viewModel.DetailTiles[6];
                Assert.AreEqual("Air Quality", airQualityTile.Title);
                Assert.AreEqual("55", airQualityTile.Value, "Air Quality should show the US AQI value");
            });
        }
    }
}
