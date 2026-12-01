using System.Collections.Generic;

namespace UrbanUI.Weather.Models
{
    public class WeatherSettings
    {
        public string TemperatureUnit { get; set; } = "Celsius";
        public string WindSpeedUnit { get; set; } = "kmh";
        public string TimeFormat { get; set; } = "24h";
        public string ThemeMode { get; set; } = "Auto";
        public bool AnimationsEnabled { get; set; } = true;
        public List<CityInfo> SavedCities { get; set; } = new();
        public CityInfo? LastCity { get; set; }
    }

    public class CityInfo
    {
        public string Name { get; set; } = "";
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
