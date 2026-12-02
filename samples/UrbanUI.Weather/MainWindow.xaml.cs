using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using UrbanUI.Weather.Services;
using UrbanUI.Weather.ViewModels;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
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
        private readonly Func<DateTime> _clock;

        /// <summary>White accent for Dark, Glass and Auto modes.</summary>
        private static readonly Color WhiteAccent = Color.FromRgb(0xFF, 0xFF, 0xFF);
        /// <summary>Near-black accent for Light mode where white would be invisible.</summary>
        private static readonly Color LightModeAccent = Color.FromRgb(0x1F, 0x1F, 0x1F);

        public MainWindow() : this(null, null, null, null)
        {
        }

        /// <summary>
        /// Internal constructor for testing with injected services. Pass null for any service to use the default.
        /// </summary>
        internal MainWindow(OpenMeteoClient? openMeteoClient, CacheService? cacheService, SettingsService? settingsService, Func<DateTime>? clock)
        {
            InitializeComponent();
            
            // Initialize services (use provided or create defaults)
            var cache = cacheService ?? new CacheService();
            _settingsService = settingsService ?? new SettingsService();
            var client = openMeteoClient ?? new OpenMeteoClient(cache);
            _clock = clock ?? (() => DateTime.Now);
            
            // Initialize view models
            _weatherViewModel = new WeatherViewModel(client, _settingsService);
            _citiesViewModel = new CitiesViewModel(client, _settingsService);
            _settingsViewModel = new SettingsViewModel(_settingsService);
            
            // Wire up events
            _citiesViewModel.CitySelected += OnCitySelected;
            CitiesPanelView.SettingsRequested += OnSettingsRequested;
            SettingsPanelView.BackRequested += OnSettingsBackRequested;
            _settingsViewModel.ThemeChanged += OnThemeChanged;
            _settingsViewModel.PropertyChanged += OnSettingsPropertyChanged;
            ThemeManager.ThemeChanged += OnGlobalThemeChanged;
            
            // Set data contexts
            DataContext = _weatherViewModel;
            CitiesPanelView.DataContext = _citiesViewModel;
            SettingsPanelView.DataContext = _settingsViewModel;
            
            // Apply the current theme's visuals (opacity, sky colors) at startup.
            // The theme may have been applied before this window existed (e.g. saved Light mode).
            UpdateSkyForTheme(ThemeManager.ActualMode);
            UpdateWindowVisuals(ThemeManager.ActualMode);
            
            Loaded += OnLoaded;
            SizeChanged += OnSizeChanged;
            Closed += OnWindowClosed;
        }

        /// <summary>Gets the weather view model for testing.</summary>
        internal WeatherViewModel WeatherViewModel => _weatherViewModel;

        /// <summary>Gets the sky background control for testing.</summary>
        internal Controls.SkyBackground SkyBackgroundControl => SkyBg;

        private void OnWindowClosed(object? sender, EventArgs e)
        {
            ThemeManager.ThemeChanged -= OnGlobalThemeChanged;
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
            var hour = _clock().Hour;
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

        private void OnGlobalThemeChanged(object? sender, ThemeChangedEventArgs e)
        {
            // Update sky background and visuals when the actual theme changes
            UpdateSkyForTheme(e.ActualMode);
            UpdateWindowVisuals(e.ActualMode);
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
            
            // Apply theme with the Weather app's custom accent
            // Dark/Glass/Auto: white accent; Light: near-black (white invisible on light surfaces)
            var accent = (theme == UrbanThemeMode.Light) ? LightModeAccent : WhiteAccent;
            ThemeManager.ApplyTheme(theme, accent);
        }

        private void UpdateSkyForTheme(UrbanThemeMode actualMode)
        {
            // Tell the sky background which theme is active so it can use appropriate colors
            SkyBg.IsLightTheme = (actualMode == UrbanThemeMode.Light);
        }

        private void UpdateWindowVisuals(UrbanThemeMode actualMode)
        {
            // Update the backdrop and tint based on theme
            if (actualMode == UrbanThemeMode.HighContrast)
            {
                // HighContrast: turn off translucency entirely for accessibility
                // - Use None backdrop (solid opaque window)
                // - Set tint opacity to 1.0 (fully opaque)
                // - Sky layer will use system colors via theme tokens
                Backdrop = WindowBackdropType.None;
                BackdropTintOpacity = 1.0;
                SkyBg.Opacity = 0; // Hide the decorative sky completely
            }
            else if (actualMode == UrbanThemeMode.Light)
            {
                // Light mode needs a denser tint so dark text reads over any desktop
                Backdrop = WindowBackdropType.AcrylicBlur;
                BackdropTintOpacity = 0.85;
                SkyBg.Opacity = 0.35;
            }
            else
            {
                // Dark and Glass modes use translucent backdrop
                Backdrop = WindowBackdropType.AcrylicBlur;
                BackdropTintOpacity = 0.18;
                SkyBg.Opacity = 0.35;
            }
        }

        private void ApplyAnimationsFromSettings()
        {
            var settings = _settingsService.Load();
            SkyBg.AnimationsEnabled = settings.AnimationsEnabled;
        }
    }
}
