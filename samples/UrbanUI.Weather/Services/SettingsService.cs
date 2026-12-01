using System;
using System.IO;
using System.Text.Json;
using UrbanUI.Weather.Models;

namespace UrbanUI.Weather.Services
{
    public class SettingsService
    {
        private readonly string _settingsPath;
        private WeatherSettings? _settings;

        public SettingsService()
        {
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var appDir = Path.Combine(localAppData, "UrbanUI.Weather");
            Directory.CreateDirectory(appDir);
            _settingsPath = Path.Combine(appDir, "settings.json");
        }

        public virtual WeatherSettings Load()
        {
            if (_settings != null)
                return _settings;

            if (File.Exists(_settingsPath))
            {
                try
                {
                    var json = File.ReadAllText(_settingsPath);
                    _settings = JsonSerializer.Deserialize<WeatherSettings>(json);
                    if (_settings != null)
                        return _settings;
                }
                catch { }
            }

            _settings = new WeatherSettings
            {
                LastCity = new CityInfo { Name = "Manila", Latitude = 14.5995, Longitude = 120.9842 }
            };
            _settings.SavedCities.Add(_settings.LastCity);
            Save(_settings);
            return _settings;
        }

        public virtual void Save(WeatherSettings settings)
        {
            _settings = settings;
            try
            {
                var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_settingsPath, json);
            }
            catch { }
        }
    }
}
