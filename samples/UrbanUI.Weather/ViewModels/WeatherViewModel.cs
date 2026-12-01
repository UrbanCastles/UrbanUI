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
                var data = await _client.GetForecastAsync(city.Latitude, city.Longitude);
                _currentData = data;
                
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

                    UpdateDetailTiles(data);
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

        private void UpdateDetailTiles(WeatherData data)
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
                DetailTiles.Add(new DetailTileViewModel
                {
                    Title = "Sun",
                    Value = $"{sunrise:HH:mm} - {sunset:HH:mm}",
                    Unit = "",
                    IconPath = WeatherIcons.WeatherSun,
                    ShowGauge = false
                });
            }

            // Visibility (placeholder - would need additional API param)
            DetailTiles.Add(new DetailTileViewModel
            {
                Title = "Visibility",
                Value = "10",
                Unit = "km",
                IconPath = WeatherIcons.Visibility,
                ShowGauge = false
            });

            // Air Quality (placeholder - would need separate API call)
            DetailTiles.Add(new DetailTileViewModel
            {
                Title = "Air Quality",
                Value = "Good",
                Unit = "",
                IconPath = WeatherIcons.AirQuality,
                ShowGauge = false
            });

            // Precipitation (derived from weather code)
            var hasRain = data.Current.WeatherCode >= 51 && data.Current.WeatherCode <= 82;
            DetailTiles.Add(new DetailTileViewModel
            {
                Title = "Precipitation",
                Value = hasRain ? "Yes" : "No",
                Unit = "",
                IconPath = WeatherIcons.WeatherRain,
                ShowGauge = false
            });
        }
    }
}
