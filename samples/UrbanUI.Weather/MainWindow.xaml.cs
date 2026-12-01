using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Navigation;
using UrbanUI.Weather.Services;
using UrbanUI.Weather.ViewModels;
using UrbanUI.WPF.Controls;

namespace UrbanUI.Weather
{
    /// <summary>The main weather window: a Glass UrbanWindow with the acrylic blur backdrop.</summary>
    public partial class MainWindow : UrbanWindow
    {
        private readonly WeatherViewModel _weatherViewModel;
        private readonly CitiesViewModel _citiesViewModel;

        public MainWindow()
        {
            InitializeComponent();
            
            // Initialize services
            var cacheService = new CacheService();
            var settingsService = new SettingsService();
            var openMeteoClient = new OpenMeteoClient(cacheService);
            
            // Initialize view models
            _weatherViewModel = new WeatherViewModel(openMeteoClient, settingsService);
            _citiesViewModel = new CitiesViewModel(openMeteoClient, settingsService);
            
            // Wire up events
            _citiesViewModel.CitySelected += OnCitySelected;
            
            // Set data contexts
            DataContext = _weatherViewModel;
            CitiesPanelView.DataContext = _citiesViewModel;
            
            Loaded += OnLoaded;
            SizeChanged += OnSizeChanged;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            await _weatherViewModel.LoadDefaultCityAsync();
            UpdateTimeOfDay();
            UpdateResponsiveLayout();
        }

        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateResponsiveLayout();
        }

        private void UpdateResponsiveLayout()
        {
            // Manual responsive layout based on window width
            if (ActualWidth >= 1000)
            {
                // Wide layout - show cities panel
                CitiesPanelColumn.Width = new GridLength(280);
                CitiesPanelBorder.Visibility = Visibility.Visible;
            }
            else
            {
                // Medium/Narrow - hide cities panel (can add toggle button later)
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

        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            e.Handled = true;
        }
    }
}
