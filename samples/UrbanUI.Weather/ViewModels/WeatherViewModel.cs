using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Media;
using UrbanUI.Weather.Helpers;
using UrbanUI.Weather.Models;
using UrbanUI.Weather.Services;
using UrbanUI.WPF.Themes;

namespace UrbanUI.Weather.ViewModels
{
    public class WeatherViewModel : ViewModelBase
    {
        private readonly OpenMeteoClient _client;
        private readonly SettingsService _settings;
        private CityInfo? _currentCity;
        private string _temperature = "—";
        private string _condition = "Loading...";
        private string _feelsLike = "—";
        private string _high = "—";
        private string _low = "—";
        private bool _isLoading = true;
        private bool _isOffline;
        private WeatherData? _currentData;
        private AirQualityData? _currentAirQuality;

        public WeatherViewModel(OpenMeteoClient client, SettingsService settings)
        {
            _client = client;
            _settings = settings;
            HourlyForecast = new ObservableCollection<HourlyItemViewModel>();
            DailyForecast = new ObservableCollection<DailyItemViewModel>();
            DetailTiles = new ObservableCollection<DetailTileViewModel>();
        }

        public CityInfo? CurrentCity
        {
            get => _currentCity;
            set => SetProperty(ref _currentCity, value);
        }

        public string Temperature
        {
            get => _temperature;
            set => SetProperty(ref _temperature, value);
        }

        public string Condition
        {
            get => _condition;
            set => SetProperty(ref _condition, value);
        }

        public string FeelsLike
        {
            get => _feelsLike;
            set => SetProperty(ref _feelsLike, value);
        }

        public string High
        {
            get => _high;
            set => SetProperty(ref _high, value);
        }

        public string Low
        {
            get => _low;
            set => SetProperty(ref _low, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public bool IsOffline
        {
            get => _isOffline;
            set => SetProperty(ref _isOffline, value);
        }

        public ObservableCollection<HourlyItemViewModel> HourlyForecast { get; }
        public ObservableCollection<DailyItemViewModel> DailyForecast { get; }
        public ObservableCollection<DetailTileViewModel> DetailTiles { get; }

        public async Task LoadDefaultCityAsync()
        {
            var settings = _settings.Load();
            if (settings.LastCity != null)
            {
                CurrentCity = settings.LastCity;
                await LoadWeatherAsync(settings.LastCity);
            }
        }

        public async Task LoadWeatherAsync(CityInfo city)
        {
            IsLoading = true;
            IsOffline = false;
            CurrentCity = city;

            try
            {
                var dataTask = _client.GetForecastAsync(city.Latitude, city.Longitude);
                var airQualityTask = _client.GetAirQualityAsync(city.Latitude, city.Longitude);
                
                await Task.WhenAll(dataTask, airQualityTask);
                
                var data = await dataTask;
                _currentData = data;
                _currentAirQuality = await airQualityTask;
                
                if (data?.Current != null)
                {
                    Temperature = UnitConverter.FormatTemperature(data.Current.Temperature, "Celsius");
                    Condition = WmoCodeMapper.GetCondition(data.Current.WeatherCode);
                    FeelsLike = $"Feels like {UnitConverter.FormatTemperature(data.Current.ApparentTemperature, "Celsius")}";

                    if (data.Daily?.TemperatureMax != null && data.Daily.TemperatureMax.Length > 0)
                    {
                        High = UnitConverter.FormatTemperature(data.Daily.TemperatureMax[0], "Celsius");
                        Low = UnitConverter.FormatTemperature(data.Daily.TemperatureMin![0], "Celsius");
                    }

                    HourlyForecast.Clear();
                    if (data.Hourly?.Time != null)
                    {
                        var now = DateTime.Now;
                        for (int i = 0; i < Math.Min(24, data.Hourly.Time.Length); i++)
                        {
                            var time = DateTime.Parse(data.Hourly.Time[i]);
                            HourlyForecast.Add(new HourlyItemViewModel
                            {
                                Hour = time.ToString("HH:mm"),
                                Temperature = UnitConverter.FormatTemperature(data.Hourly.Temperature![i], "Celsius"),
                                IconPath = WmoCodeMapper.GetIcon(data.Hourly.WeatherCode![i], true),
                                IsNow = Math.Abs((time - now).TotalMinutes) < 60
                            });
                        }
                    }

                    DailyForecast.Clear();
                    if (data.Daily?.Time != null)
                    {
                        for (int i = 0; i < Math.Min(10, data.Daily.Time.Length); i++)
                        {
                            var date = DateTime.Parse(data.Daily.Time[i]);
                            DailyForecast.Add(new DailyItemViewModel
                            {
                                Day = i == 0 ? "Today" : date.ToString("ddd"),
                                High = data.Daily.TemperatureMax![i],
                                Low = data.Daily.TemperatureMin![i],
                                HighText = UnitConverter.FormatTemperature(data.Daily.TemperatureMax[i], "Celsius"),
                                LowText = UnitConverter.FormatTemperature(data.Daily.TemperatureMin[i], "Celsius"),
                                IconPath = WmoCodeMapper.GetIcon(data.Daily.WeatherCode![i], true),
                                Condition = WmoCodeMapper.GetCondition(data.Daily.WeatherCode[i])
                            });
                        }
                    }

                    UpdateDetailTiles(data, _currentAirQuality);
                }
                else
                {
                    IsOffline = true;
                }
            }
            catch
            {
                IsOffline = true;
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void UpdateDetailTiles(WeatherData data, AirQualityData? airQuality)
        {
            DetailTiles.Clear();

            if (data.Current == null)
                return;

            // UV Index
            if (data.Daily?.UvIndexMax != null && data.Daily.UvIndexMax.Length > 0)
            {
                DetailTiles.Add(new DetailTileViewModel
                {
                    Title = "UV Index",
                    Value = data.Daily.UvIndexMax[0].ToString("F1"),
                    Unit = "",
                    Description = GetUvDescription(data.Daily.UvIndexMax[0]),
                    IconPath = WeatherIcons.UvIndex,
                    ShowGauge = true,
                    GaugeValue = data.Daily.UvIndexMax[0],
                    GaugeMax = 11,
                    GaugeMin = 0
                });
            }

            // Wind
            DetailTiles.Add(new DetailTileViewModel
            {
                Title = "Wind",
                Value = data.Current.WindSpeed.ToString("F1"),
                Unit = "km/h",
                Description = GetWindDescription(data.Current.WindSpeed),
                IconPath = WeatherIcons.WeatherWind,
                GaugeValue = data.Current.WindDirection,
                ShowGauge = false
            });

            // Humidity
            DetailTiles.Add(new DetailTileViewModel
            {
                Title = "Humidity",
                Value = data.Current.Humidity.ToString(),
                Unit = "%",
                Description = GetHumidityDescription(data.Current.Humidity),
                IconPath = WeatherIcons.Humidity,
                ShowGauge = true,
                GaugeValue = data.Current.Humidity,
                GaugeMax = 100,
                GaugeMin = 0
            });

            // Pressure
            DetailTiles.Add(new DetailTileViewModel
            {
                Title = "Pressure",
                Value = data.Current.Pressure.ToString("F0"),
                Unit = "hPa",
                Description = GetPressureDescription(data.Current.Pressure),
                IconPath = WeatherIcons.Barometer,
                ShowGauge = true,
                GaugeValue = data.Current.Pressure,
                GaugeMax = 1050,
                GaugeMin = 950
            });

            // Sunrise/Sunset
            if (data.Daily?.Sunrise != null && data.Daily.Sunrise.Length > 0 &&
                data.Daily.Sunset != null && data.Daily.Sunset.Length > 0)
            {
                var sunrise = DateTime.Parse(data.Daily.Sunrise[0]);
                var sunset = DateTime.Parse(data.Daily.Sunset[0]);
                var now = DateTime.Now;
                var settingsData = _settings.Load();
                var use24h = settingsData.TimeFormat == "24h";
                DetailTiles.Add(new DetailTileViewModel
                {
                    Title = "Sun",
                    Value = $"{(sunset - sunrise).Hours}h {(sunset - sunrise).Minutes}m daylight",
                    Unit = "",
                    Description = "",
                    IconPath = WeatherIcons.WeatherSun,
                    ShowGauge = false,
                    Sunrise = sunrise.TimeOfDay,
                    Sunset = sunset.TimeOfDay,
                    CurrentTime = now.TimeOfDay,
                    Use24HourFormat = use24h
                });
            }

            // Visibility from real API data
            var visibilityKm = data.Current.Visibility.HasValue 
                ? data.Current.Visibility.Value / 1000.0 
                : (data.Hourly?.Visibility != null && data.Hourly.Visibility.Length > 0 
                    ? data.Hourly.Visibility[0] / 1000.0 
                    : 10.0);
            DetailTiles.Add(new DetailTileViewModel
            {
                Title = "Visibility",
                Value = visibilityKm.ToString("F1"),
                Unit = "km",
                Description = GetVisibilityDescription(visibilityKm),
                IconPath = WeatherIcons.Visibility,
                ShowGauge = false
            });

            // Air Quality from real API data
            var aqiValue = airQuality?.Current?.UsAqi ?? airQuality?.Current?.EuropeanAqi;
            var aqiCategory = GetAqiCategory(aqiValue);
            DetailTiles.Add(new DetailTileViewModel
            {
                Title = "Air Quality",
                Value = aqiValue?.ToString() ?? "N/A",
                Unit = aqiValue.HasValue ? "AQI" : "",
                Description = aqiCategory,
                IconPath = WeatherIcons.AirQuality,
                ShowGauge = false
            });

            // Precipitation
            var hasRain = data.Current.WeatherCode >= 51 && data.Current.WeatherCode <= 82;
            DetailTiles.Add(new DetailTileViewModel
            {
                Title = "Precipitation",
                Value = hasRain ? "Yes" : "No",
                Unit = "",
                Description = hasRain ? "Rain expected" : "No rain expected",
                IconPath = WeatherIcons.WeatherRain,
                ShowGauge = false
            });
        }

        private static string GetUvDescription(double uv)
        {
            return uv switch
            {
                < 3 => "Low",
                < 6 => "Moderate",
                < 8 => "High",
                < 11 => "Very High",
                _ => "Extreme"
            };
        }

        private static string GetWindDescription(double speed)
        {
            return speed switch
            {
                < 5 => "Calm",
                < 20 => "Light breeze",
                < 40 => "Moderate wind",
                < 60 => "Strong wind",
                _ => "Very strong"
            };
        }

        private static string GetHumidityDescription(int humidity)
        {
            return humidity switch
            {
                < 30 => "Dry",
                < 60 => "Comfortable",
                < 80 => "Humid",
                _ => "Very humid"
            };
        }

        private static string GetPressureDescription(double pressure)
        {
            return pressure switch
            {
                < 1000 => "Low pressure",
                < 1020 => "Normal",
                _ => "High pressure"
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
    }
}
