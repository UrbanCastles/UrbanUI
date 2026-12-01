using System;
using System.Windows;
using System.Windows.Controls;

namespace UrbanUI.Weather.Views
{
    public partial class SettingsPanel : UserControl
    {
        public SettingsPanel()
        {
            InitializeComponent();
        }

        public event EventHandler? BackRequested;

        private void OnBackClick(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
