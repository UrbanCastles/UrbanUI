using System;
using System.Text.Json.Serialization;

namespace UrbanUI.Weather.Models
{
    public class WeatherData
    {
        [JsonPropertyName("current")]
        public CurrentWeather? Current { get; set; }

        [JsonPropertyName("hourly")]
        public HourlyWeather? Hourly { get; set; }

        [JsonPropertyName("daily")]
        public DailyWeather? Daily { get; set; }
    }

    public class CurrentWeather
    {
        [JsonPropertyName("temperature_2m")]
        public double Temperature { get; set; }

        [JsonPropertyName("apparent_temperature")]
        public double ApparentTemperature { get; set; }

        [JsonPropertyName("weather_code")]
        public int WeatherCode { get; set; }

        [JsonPropertyName("wind_speed_10m")]
        public double WindSpeed { get; set; }

        [JsonPropertyName("wind_direction_10m")]
        public double WindDirection { get; set; }

        [JsonPropertyName("relative_humidity_2m")]
        public int Humidity { get; set; }

        [JsonPropertyName("surface_pressure")]
        public double Pressure { get; set; }
    }

    public class HourlyWeather
    {
        [JsonPropertyName("time")]
        public string[]? Time { get; set; }

        [JsonPropertyName("temperature_2m")]
        public double[]? Temperature { get; set; }

        [JsonPropertyName("weather_code")]
        public int[]? WeatherCode { get; set; }
    }

    public class DailyWeather
    {
        [JsonPropertyName("time")]
        public string[]? Time { get; set; }

        [JsonPropertyName("temperature_2m_max")]
        public double[]? TemperatureMax { get; set; }

        [JsonPropertyName("temperature_2m_min")]
        public double[]? TemperatureMin { get; set; }

        [JsonPropertyName("weather_code")]
        public int[]? WeatherCode { get; set; }

        [JsonPropertyName("sunrise")]
        public string[]? Sunrise { get; set; }

        [JsonPropertyName("sunset")]
        public string[]? Sunset { get; set; }

        [JsonPropertyName("uv_index_max")]
        public double[]? UvIndexMax { get; set; }
    }
}
