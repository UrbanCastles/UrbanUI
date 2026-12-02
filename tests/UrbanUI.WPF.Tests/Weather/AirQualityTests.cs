#nullable enable

using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Weather.Models;
using UrbanUI.Weather.Services;

namespace UrbanUI.WPF.Tests.Weather
{
    [TestClass]
    public class AirQualityTests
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

        private static string GetFixturePath(string filename)
        {
            var assembly = Assembly.GetExecutingAssembly();
            var location = Path.GetDirectoryName(assembly.Location)!;
            var testsRoot = Path.GetFullPath(Path.Combine(location, "..", "..", ".."));
            return Path.Combine(testsRoot, "Weather", "Fixtures", filename);
        }

        private static string LoadFixture(string filename)
        {
            var path = GetFixturePath(filename);
            return File.ReadAllText(path);
        }

        [TestMethod]
        public void ParsesAirQualityResponse()
        {
            var fixtureJson = LoadFixture("airquality_response.json");
            var data = JsonSerializer.Deserialize<AirQualityData>(fixtureJson);

            Assert.IsNotNull(data);
            Assert.IsNotNull(data.Current);
            Assert.AreEqual(42, data.Current.EuropeanAqi);
            Assert.AreEqual(65, data.Current.UsAqi);
            Assert.AreEqual(35.2, data.Current.Pm10);
            Assert.AreEqual(18.5, data.Current.Pm25);
            Assert.AreEqual(320.0, data.Current.CarbonMonoxide);
            Assert.AreEqual(25.8, data.Current.NitrogenDioxide);
            Assert.AreEqual(8.2, data.Current.SulphurDioxide);
            Assert.AreEqual(55.3, data.Current.Ozone);
        }

        [TestMethod]
        public async Task FetchesAirQualityFromApi()
        {
            var fixtureJson = LoadFixture("airquality_response.json");
            var mockHandler = new MockHttpMessageHandler(req =>
            {
                Assert.IsTrue(req.RequestUri!.ToString().Contains("air-quality-api.open-meteo.com"));
                return Task.FromResult(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(fixtureJson)
                });
            });

            var httpClient = new HttpClient(mockHandler) { BaseAddress = new Uri("https://api.open-meteo.com/") };
            httpClient.DefaultRequestHeaders.Add("User-Agent", "UrbanUI.Weather/1.0 (Educational sample app)");
            var cacheService = new TestCacheService();
            var client = new OpenMeteoClient(cacheService, httpClient);

            var result = await client.GetAirQualityAsync(14.5995, 120.9842);

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Current);
            Assert.AreEqual(65, result.Current.UsAqi);
        }

        [TestMethod]
        public void ParsesVisibilityFromForecast()
        {
            var fixtureJson = LoadFixture("forecast_response.json");
            var data = JsonSerializer.Deserialize<WeatherData>(fixtureJson);

            Assert.IsNotNull(data);
            Assert.IsNotNull(data.Current);
            Assert.AreEqual(24140, data.Current.Visibility);

            Assert.IsNotNull(data.Hourly);
            Assert.IsNotNull(data.Hourly.Visibility);
            Assert.AreEqual(24, data.Hourly.Visibility.Length);
            Assert.AreEqual(24140, data.Hourly.Visibility[0]);
        }

        [TestMethod]
        public void AqiCategoryMapping()
        {
            Assert.AreEqual("Good", GetAqiCategory(25));
            Assert.AreEqual("Good", GetAqiCategory(50));
            Assert.AreEqual("Moderate", GetAqiCategory(75));
            Assert.AreEqual("Moderate", GetAqiCategory(100));
            Assert.AreEqual("Unhealthy for Sensitive", GetAqiCategory(125));
            Assert.AreEqual("Unhealthy", GetAqiCategory(175));
            Assert.AreEqual("Very Unhealthy", GetAqiCategory(250));
            Assert.AreEqual("Hazardous", GetAqiCategory(350));
            Assert.AreEqual("Unavailable", GetAqiCategory(null));
        }

        [TestMethod]
        public void VisibilityDescriptionMapping()
        {
            Assert.AreEqual("Very poor", GetVisibilityDescription(0.5));
            Assert.AreEqual("Poor", GetVisibilityDescription(2.0));
            Assert.AreEqual("Moderate", GetVisibilityDescription(7.0));
            Assert.AreEqual("Good", GetVisibilityDescription(15.0));
            Assert.AreEqual("Excellent", GetVisibilityDescription(25.0));
        }

        private static string GetAqiCategory(int? aqi)
        {
            if (!aqi.HasValue) return "Unavailable";
            return aqi.Value switch
            {
                <= 50 => "Good",
                <= 100 => "Moderate",
                <= 150 => "Unhealthy for Sensitive",
                <= 200 => "Unhealthy",
                <= 300 => "Very Unhealthy",
                _ => "Hazardous"
            };
        }

        private static string GetVisibilityDescription(double km)
        {
            return km switch
            {
                < 1 => "Very poor",
                < 4 => "Poor",
                < 10 => "Moderate",
                < 20 => "Good",
                _ => "Excellent"
            };
        }

        private class TestCacheService : CacheService
        {
            public override WeatherData? GetWeatherData(string key) => null;
            public override void SetWeatherData(string key, WeatherData data) { }
            public override AirQualityData? GetAirQualityData(string key) => null;
            public override void SetAirQualityData(string key, AirQualityData data) { }
        }
    }
}
