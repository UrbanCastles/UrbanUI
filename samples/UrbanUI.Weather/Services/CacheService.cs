using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using UrbanUI.Weather.Models;

namespace UrbanUI.Weather.Services
{
    public class CacheService
    {
        private readonly string _cacheDir;
        private readonly Dictionary<string, (WeatherData Data, DateTime Timestamp)> _memoryCache = new();
        private readonly TimeSpan _ttl = TimeSpan.FromMinutes(15);

        public CacheService()
        {
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            _cacheDir = Path.Combine(localAppData, "UrbanUI.Weather", "cache");
            Directory.CreateDirectory(_cacheDir);
        }

        public virtual WeatherData? GetWeatherData(string key)
        {
            if (_memoryCache.TryGetValue(key, out var cached))
            {
                if (DateTime.UtcNow - cached.Timestamp < _ttl)
                    return cached.Data;
                _memoryCache.Remove(key);
            }

            var filePath = Path.Combine(_cacheDir, $"{key}.json");
            if (File.Exists(filePath))
            {
                try
                {
                    var fileInfo = new FileInfo(filePath);
                    if (DateTime.UtcNow - fileInfo.LastWriteTimeUtc < _ttl)
                    {
                        var json = File.ReadAllText(filePath);
                        var data = JsonSerializer.Deserialize<WeatherData>(json);
                        if (data != null)
                        {
                            _memoryCache[key] = (data, fileInfo.LastWriteTimeUtc);
                            return data;
                        }
                    }
                }
                catch { }
            }

            return null;
        }

        public virtual void SetWeatherData(string key, WeatherData data)
        {
            _memoryCache[key] = (data, DateTime.UtcNow);
            
            var filePath = Path.Combine(_cacheDir, $"{key}.json");
            try
            {
                var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(filePath, json);
            }
            catch { }
        }
    }
}
