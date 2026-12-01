using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using UrbanUI.Weather.Models;

namespace UrbanUI.Weather.Services
{
    public class OpenMeteoClient
    {
        private readonly HttpClient _httpClient;
        private readonly CacheService _cache;

        public OpenMeteoClient(CacheService cache) : this(cache, null)
        {
        }

        public OpenMeteoClient(CacheService cache, HttpClient? httpClient)
        {
            _cache = cache;
            if (httpClient != null)
            {
                _httpClient = httpClient;
            }
            else
            {
                _httpClient = new HttpClient
                {
                    BaseAddress = new Uri("https://api.open-meteo.com/")
                };
                _httpClient.DefaultRequestHeaders.Add("User-Agent", "UrbanUI.Weather/1.0 (Educational sample app)");
            }
        }

        public async Task<WeatherData?> GetForecastAsync(double lat, double lon)
        {
            var cacheKey = $"{lat:F4}_{lon:F4}";
            var cached = _cache.GetWeatherData(cacheKey);
            if (cached != null)
                return cached;

            var url = $"v1/forecast?latitude={lat:F4}&longitude={lon:F4}" +
                      "&current=temperature_2m,apparent_temperature,weather_code,wind_speed_10m,wind_direction_10m,relative_humidity_2m,surface_pressure,visibility" +
                      "&hourly=temperature_2m,weather_code,visibility" +
                      "&daily=temperature_2m_max,temperature_2m_min,weather_code,sunrise,sunset,uv_index_max" +
                      "&timezone=auto";
            
            try
            {
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<WeatherData>(json);
                
                if (data != null)
                    _cache.SetWeatherData(cacheKey, data);
                
                return data;
            }
            catch
            {
                return cached;
            }
        }

        public async Task<AirQualityData?> GetAirQualityAsync(double lat, double lon)
        {
            var cacheKey = $"{lat:F4}_{lon:F4}";
            var cached = _cache.GetAirQualityData(cacheKey);
            if (cached != null)
                return cached;

            var url = $"https://air-quality-api.open-meteo.com/v1/air-quality?latitude={lat:F4}&longitude={lon:F4}" +
                      "&current=european_aqi,us_aqi,pm10,pm2_5,carbon_monoxide,nitrogen_dioxide,sulphur_dioxide,ozone";

            try
            {
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<AirQualityData>(json);

                if (data != null)
                    _cache.SetAirQualityData(cacheKey, data);

                return data;
            }
            catch
            {
                return cached;
            }
        }

        public async Task<GeocodingResult[]?> SearchCitiesAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return null;

            var url = $"v1/search?name={Uri.EscapeDataString(query)}&count=10&language=en&format=json";
            
            try
            {
                var response = await _httpClient.GetAsync("https://geocoding-api.open-meteo.com/" + url);
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<GeocodingResponse>(json);
                return result?.Results;
            }
            catch
            {
                return null;
            }
        }
    }
}
