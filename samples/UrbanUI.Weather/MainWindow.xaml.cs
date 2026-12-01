using System;
using System.Threading.Tasks;
using System.Windows;
using UrbanUI.Weather.Services;
using UrbanUI.Weather.ViewModels;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Themes;

namespace UrbanUI.Weather
{
    /// <summary>The main weather window: a Glass UrbanWindow with the acrylic blur backdrop.</summary>
    public partial class MainWindow : UrbanWindow
    {
        private readonly WeatherViewModel _weatherViewModel;
        private readonly CitiesViewModel _citiesViewModel;
        private readonly SettingsViewModel _settingsViewModel;
        private readonly SettingsService _settingsService;

        public MainWindow()
        {
            InitializeComponent();
            
            // Initialize services
            var cacheService = new CacheService();
            _settingsService = new SettingsService();
            var openMeteoClient = new OpenMeteoClient(cacheService);
            
            // Initialize view models
            _weatherViewModel = new WeatherViewModel(openMeteoClient, _settingsService);
            _citiesViewModel = new CitiesViewModel(openMeteoClient, _settingsService);
            _settingsViewModel = new SettingsViewModel(_settingsService);
            
            // Wire up events
            _citiesViewModel.CitySelected += OnCitySelected;
            CitiesPanelView.SettingsRequested += OnSettingsRequested;
            SettingsPanelView.BackRequested += OnSettingsBackRequested;
            _settingsViewModel.ThemeChanged += OnThemeChanged;
            _settingsViewModel.PropertyChanged += OnSettingsPropertyChanged;
            
            // Set data contexts
            DataContext = _weatherViewModel;
            CitiesPanelView.DataContext = _citiesViewModel;
            SettingsPanelView.DataContext = _settingsViewModel;
            
            Loaded += OnLoaded;
            SizeChanged += OnSizeChanged;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            await _weatherViewModel.LoadDefaultCityAsync();
            UpdateTimeOfDay();
            UpdateResponsiveLayout();
            ApplyThemeFromSettings();
            ApplyAnimationsFromSettings();
        }

        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateResponsiveLayout();
        }

        private void UpdateResponsiveLayout()
        {
            if (ActualWidth >= 1000)
            {
                CitiesPanelColumn.Width = new GridLength(280);
                CitiesPanelBorder.Visibility = Visibility.Visible;
            }
            else
            {
                CitiesPanelColumn.Width = new GridLength(0);
                CitiesPanelBorder.Visibility = Visibility.Collapsed;
            }
        }

        private async void OnCitySelected(object? sender, Models.CityInfo city)
        {
            await _weatherViewModel.LoadWeatherAsync(city);
            UpdateTimeOfDay();
        }

        private void UpdateTimeOfDay()
        {
            var hour = DateTime.Now.Hour;
            if (hour >= 6 && hour < 18)
                SkyBg.TimeOfDay = "Day";
            else
                SkyBg.TimeOfDay = "Night";
        }

        private void OnSettingsRequested(object? sender, EventArgs e)
        {
            CitiesPanelView.Visibility = Visibility.Collapsed;
            SettingsPanelView.Visibility = Visibility.Visible;
        }

        private void OnSettingsBackRequested(object? sender, EventArgs e)
        {
            SettingsPanelView.Visibility = Visibility.Collapsed;
            CitiesPanelView.Visibility = Visibility.Visible;
        }

        private void OnThemeChanged(object? sender, EventArgs e)
        {
            ApplyThemeFromSettings();
        }

        private void OnSettingsPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(SettingsViewModel.AnimationsEnabled))
            {
                ApplyAnimationsFromSettings();
            }
        }

        private void ApplyThemeFromSettings()
        {
            var settings = _settingsService.Load();
            var theme = settings.ThemeMode switch
            {
                "Light" => UrbanThemeMode.Light,
                "Dark" => UrbanThemeMode.Dark,
                _ => UrbanThemeMode.System
            };
            ThemeManager.ApplyTheme(theme);
        }

        private void ApplyAnimationsFromSettings()
        {
            var settings = _settingsService.Load();
            SkyBg.AnimationsEnabled = settings.AnimationsEnabled;
        }
    }
}
