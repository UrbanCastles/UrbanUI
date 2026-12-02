using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Weather.Models;
using UrbanUI.Weather.Services;

namespace UrbanUI.WPF.Tests.Weather
{
    [TestClass]
    public class OpenMeteoClientTests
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
            // From bin/Debug/net8.0-windows, go up to tests root, then to Weather/Fixtures
            var testsRoot = Path.GetFullPath(Path.Combine(location, "..", "..", ".."));
            return Path.Combine(testsRoot, "Weather", "Fixtures", filename);
        }

        private static string LoadFixture(string filename)
        {
            var path = GetFixturePath(filename);
            return File.ReadAllText(path);
        }

        [TestMethod]
        public async Task ParsesForecastResponse()
        {
            var fixtureJson = LoadFixture("forecast_response.json");
            var mockHandler = new MockHttpMessageHandler(req =>
            {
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

            var result = await client.GetForecastAsync(14.5995, 120.9842);

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Current);
            Assert.AreEqual(32.5, result.Current.Temperature);
            Assert.AreEqual(36.2, result.Current.ApparentTemperature);
            Assert.AreEqual(1, result.Current.WeatherCode);
            Assert.AreEqual(65, result.Current.Humidity);
            
            Assert.IsNotNull(result.Hourly);
            Assert.IsNotNull(result.Hourly.Time);
            Assert.AreEqual(24, result.Hourly.Time.Length);
            Assert.IsNotNull(result.Hourly.Temperature);
            Assert.AreEqual(26.1, result.Hourly.Temperature[0]);
            
            Assert.IsNotNull(result.Daily);
            Assert.IsNotNull(result.Daily.Time);
            Assert.AreEqual(10, result.Daily.Time.Length);
            Assert.IsNotNull(result.Daily.TemperatureMax);
            Assert.AreEqual(32.8, result.Daily.TemperatureMax[0]);
            Assert.IsNotNull(result.Daily.TemperatureMin);
            Assert.AreEqual(24.9, result.Daily.TemperatureMin[0]);
        }

        [TestMethod]
        public async Task ParsesGeocodingResponse()
        {
            var fixtureJson = LoadFixture("geocoding_response.json");
            var mockHandler = new MockHttpMessageHandler(req =>
            {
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

            var results = await client.SearchCitiesAsync("Manila");

            Assert.IsNotNull(results);
            Assert.AreEqual(3, results.Length);
            Assert.AreEqual("Manila", results[0].Name);
            Assert.AreEqual(14.5995, results[0].Latitude);
            Assert.AreEqual(120.9842, results[0].Longitude);
            Assert.AreEqual("Philippines", results[0].Country);
        }

        [TestMethod]
        public async Task HandlesEmptyGeocodingResponse()
        {
            var mockHandler = new MockHttpMessageHandler(req =>
            {
                return Task.FromResult(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("{\"results\":[]}")
                });
            });

            var httpClient = new HttpClient(mockHandler) { BaseAddress = new Uri("https://api.open-meteo.com/") };
            httpClient.DefaultRequestHeaders.Add("User-Agent", "UrbanUI.Weather/1.0 (Educational sample app)");
            var cacheService = new TestCacheService();
            var client = new OpenMeteoClient(cacheService, httpClient);

            var results = await client.SearchCitiesAsync("InvalidCity123");

            Assert.IsNotNull(results);
            Assert.AreEqual(0, results.Length);
        }

        [TestMethod]
        public async Task HandlesNetworkError()
        {
            var mockHandler = new MockHttpMessageHandler(req =>
            {
                return Task.FromResult(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.InternalServerError
                });
            });

            var httpClient = new HttpClient(mockHandler) { BaseAddress = new Uri("https://api.open-meteo.com/") };
            httpClient.DefaultRequestHeaders.Add("User-Agent", "UrbanUI.Weather/1.0 (Educational sample app)");
            var cacheService = new TestCacheService();
            var client = new OpenMeteoClient(cacheService, httpClient);

            var result = await client.GetForecastAsync(14.5995, 120.9842);

            Assert.IsNull(result);
        }

        [TestMethod]
        public async Task RespectsCacheTTL()
        {
            var fixtureJson = LoadFixture("forecast_response.json");
            var callCount = 0;
            var mockHandler = new MockHttpMessageHandler(req =>
            {
                callCount++;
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

            var result1 = await client.GetForecastAsync(14.5995, 120.9842);
            var result2 = await client.GetForecastAsync(14.5995, 120.9842);

            Assert.IsNotNull(result1);
            Assert.IsNotNull(result2);
            Assert.AreEqual(1, callCount);
        }

        private class TestCacheService : CacheService
        {
            private readonly Dictionary<string, (WeatherData Data, DateTime Timestamp)> _testCache = new();

            public override WeatherData GetWeatherData(string key)
            {
                if (_testCache.TryGetValue(key, out var cached))
                {
                    if (DateTime.UtcNow - cached.Timestamp < TimeSpan.FromMinutes(15))
                        return cached.Data;
                    _testCache.Remove(key);
                }
                return null;
            }

            public override void SetWeatherData(string key, WeatherData data)
            {
                _testCache[key] = (data, DateTime.UtcNow);
            }
        }
    }
}
