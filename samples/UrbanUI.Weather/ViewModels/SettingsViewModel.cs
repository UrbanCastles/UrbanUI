using System;
using System.ComponentModel;
using UrbanUI.Weather.Services;
using UrbanUI.Weather.Models;

namespace UrbanUI.Weather.ViewModels
{
    public class SettingsViewModel : ViewModelBase
    {
        private readonly SettingsService _settingsService;
        private string _temperatureUnit = "Celsius";
        private string _windSpeedUnit = "kmh";
        private string _timeFormat = "24h";
        private string _themeMode = "Auto";
        private bool _animationsEnabled = true;

        public SettingsViewModel(SettingsService settingsService)
        {
            _settingsService = settingsService;
            LoadSettings();
        }

        public string TemperatureUnit
        {
            get => _temperatureUnit;
            set
            {
                if (SetProperty(ref _temperatureUnit, value))
                    SaveSettings();
            }
        }

        public string WindSpeedUnit
        {
            get => _windSpeedUnit;
            set
            {
                if (SetProperty(ref _windSpeedUnit, value))
                    SaveSettings();
            }
        }

        public string TimeFormat
        {
            get => _timeFormat;
            set
            {
                if (SetProperty(ref _timeFormat, value))
                    SaveSettings();
            }
        }

        public string ThemeMode
        {
            get => _themeMode;
            set
            {
                if (SetProperty(ref _themeMode, value))
                {
                    SaveSettings();
                    OnThemeChanged();
                }
            }
        }

        public bool AnimationsEnabled
        {
            get => _animationsEnabled;
            set
            {
                if (SetProperty(ref _animationsEnabled, value))
                    SaveSettings();
            }
        }

        public event EventHandler? ThemeChanged;

        private void LoadSettings()
        {
            var settings = _settingsService.Load();
            _temperatureUnit = settings.TemperatureUnit;
            _windSpeedUnit = settings.WindSpeedUnit;
            _timeFormat = settings.TimeFormat;
            _themeMode = settings.ThemeMode;
            _animationsEnabled = settings.AnimationsEnabled;
        }

        private void SaveSettings()
        {
            var settings = _settingsService.Load();
            settings.TemperatureUnit = _temperatureUnit;
            settings.WindSpeedUnit = _windSpeedUnit;
            settings.TimeFormat = _timeFormat;
            settings.ThemeMode = _themeMode;
            settings.AnimationsEnabled = _animationsEnabled;
            _settingsService.Save(settings);
        }

        private void OnThemeChanged()
        {
            ThemeChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
