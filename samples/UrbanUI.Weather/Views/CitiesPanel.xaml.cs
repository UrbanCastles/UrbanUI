using System;
using System.Windows;
using System.Windows.Controls;
using UrbanUI.Weather.Models;
using UrbanUI.Weather.ViewModels;
using UrbanUI.WPF.Controls;

namespace UrbanUI.Weather.Views
{
    public partial class CitiesPanel : UserControl
    {
        public CitiesPanel()
        {
            InitializeComponent();
        }

        private CitiesViewModel? ViewModel => DataContext as CitiesViewModel;

        public event EventHandler? SettingsRequested;

        private void OnSearchTextChanged(object sender, AutoSuggestBoxTextChangedEventArgs e)
        {
            if (e.Reason == AutoSuggestionBoxTextChangeReason.UserInput && ViewModel != null)
            {
                if (ViewModel.SearchCommand.CanExecute(null))
                    ViewModel.SearchCommand.Execute(null);
            }
        }

        private void OnCitySuggestionChosen(object sender, AutoSuggestBoxSuggestionChosenEventArgs e)
        {
            if (e.SelectedItem is CityInfo city && ViewModel != null)
            {
                ViewModel.AddCityCommand.Execute(city);
                ViewModel.SelectCityCommand.Execute(city);
                CitySearchBox.Text = string.Empty;
            }
        }

        private void OnCitySearchSubmitted(object sender, AutoSuggestBoxQuerySubmittedEventArgs e)
        {
            if (e.ChosenSuggestion is CityInfo city && ViewModel != null)
            {
                ViewModel.AddCityCommand.Execute(city);
                ViewModel.SelectCityCommand.Execute(city);
                CitySearchBox.Text = string.Empty;
            }
        }

        private void OnSettingsClick(object sender, RoutedEventArgs e)
        {
            SettingsRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
