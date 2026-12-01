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
        public string? Country { get; set; }
        public string? Admin1 { get; set; }

        /// <summary>Gets or sets whether this city was saved before Country/Admin1 were available and may have incomplete info.</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public bool NeedsRefresh { get; set; }

        /// <summary>Gets a display subtitle like "Calabarzon, Philippines" or the coordinates if no location info.</summary>
        public string Subtitle
        {
            get
            {
                var parts = new List<string>();
                if (!string.IsNullOrWhiteSpace(Admin1))
                    parts.Add(Admin1);
                if (!string.IsNullOrWhiteSpace(Country))
                    parts.Add(Country);
                if (parts.Count > 0)
                    return string.Join(", ", parts);
                // Legacy city: show coordinates only with a warning indicator
                return NeedsRefresh ? $"⚠ {Latitude:F2}, {Longitude:F2}" : $"{Latitude:F2}, {Longitude:F2}";
            }
        }

        /// <summary>Gets a full display name like "Laguna, Calabarzon, Philippines".</summary>
        public string FullName
        {
            get
            {
                var parts = new List<string> { Name };
                if (!string.IsNullOrWhiteSpace(Admin1))
                    parts.Add(Admin1);
                if (!string.IsNullOrWhiteSpace(Country))
                    parts.Add(Country);
                return string.Join(", ", parts);
            }
        }
    }
}
