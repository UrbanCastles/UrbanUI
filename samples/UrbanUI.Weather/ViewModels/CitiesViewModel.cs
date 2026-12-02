using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using UrbanUI.Weather.Models;
using UrbanUI.Weather.Services;

namespace UrbanUI.Weather.ViewModels
{
    public class CitiesViewModel : ViewModelBase
    {
        private readonly OpenMeteoClient _client;
        private readonly SettingsService _settingsService;
        private string _searchQuery = string.Empty;
        private bool _isSearching;

        public CitiesViewModel(OpenMeteoClient client, SettingsService settingsService)
        {
            _client = client;
            _settingsService = settingsService;
            SearchResults = new ObservableCollection<CityInfo>();
            SavedCities = new ObservableCollection<CityInfo>();
            
            SearchCommand = new RelayCommand(async () => await SearchCitiesAsync(), () => !string.IsNullOrWhiteSpace(SearchQuery));
            AddCityCommand = new RelayCommand<CityInfo>(AddCity, city => city != null);
            RemoveCityCommand = new RelayCommand<CityInfo>(RemoveCity, city => city != null);
            SelectCityCommand = new RelayCommand<CityInfo>(SelectCity, city => city != null);
            
            LoadSavedCities();
        }

        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                if (SetProperty(ref _searchQuery, value))
                    ((RelayCommand)SearchCommand).RaiseCanExecuteChanged();
            }
        }

        public bool IsSearching
        {
            get => _isSearching;
            set => SetProperty(ref _isSearching, value);
        }

        public ObservableCollection<CityInfo> SearchResults { get; }
        public ObservableCollection<CityInfo> SavedCities { get; }

        public ICommand SearchCommand { get; }
        public ICommand AddCityCommand { get; }
        public ICommand RemoveCityCommand { get; }
        public ICommand SelectCityCommand { get; }

        public event EventHandler<CityInfo>? CitySelected;

        private async Task SearchCitiesAsync()
        {
            if (string.IsNullOrWhiteSpace(SearchQuery))
                return;

            IsSearching = true;
            SearchResults.Clear();

            try
            {
                var results = await _client.SearchCitiesAsync(SearchQuery);
                if (results != null)
                {
                    foreach (var result in results.Take(5))
                    {
                        SearchResults.Add(new CityInfo
                        {
                            Name = result.Name,
                            Latitude = result.Latitude,
                            Longitude = result.Longitude,
                            Country = result.Country,
                            Admin1 = result.Admin1
                        });
                    }
                }
            }
            catch
            {
                // Silently fail search
            }
            finally
            {
                IsSearching = false;
            }
        }

        private void AddCity(CityInfo? city)
        {
            if (city == null || SavedCities.Any(c => c.Name == city.Name && Math.Abs(c.Latitude - city.Latitude) < 0.01))
                return;

            SavedCities.Add(city);
            SaveCities();
        }

        private void RemoveCity(CityInfo? city)
        {
            if (city == null)
                return;

            SavedCities.Remove(city);
            SaveCities();
        }

        private void SelectCity(CityInfo? city)
        {
            if (city == null)
                return;

            CitySelected?.Invoke(this, city);
        }

        private void LoadSavedCities()
        {
            var settings = _settingsService.Load();
            SavedCities.Clear();
            foreach (var city in settings.SavedCities)
            {
                SavedCities.Add(city);
            }
        }

        private void SaveCities()
        {
            var settings = _settingsService.Load();
            settings.SavedCities = SavedCities.ToList();
            _settingsService.Save(settings);
        }
    }

    // Simple relay command implementation
    public class RelayCommand : ICommand
    {
        private readonly Func<Task> _executeAsync;
        private readonly Func<bool>? _canExecute;

        public RelayCommand(Func<Task> executeAsync, Func<bool>? canExecute = null)
        {
            _executeAsync = executeAsync;
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

        public async void Execute(object? parameter) => await _executeAsync();

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }

    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T?> _execute;
        private readonly Func<T?, bool>? _canExecute;

        public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => _canExecute?.Invoke((T?)parameter) ?? true;

        public void Execute(object? parameter) => _execute((T?)parameter);

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
