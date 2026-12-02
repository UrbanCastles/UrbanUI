using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using UrbanUI.WPF.Themes;

namespace UrbanUI.App;

public partial class SettingsPage : UserControl
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    private void OnThemeChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ThemeComboBox.SelectedItem is ComboBoxItem item && item.Tag is string tag)
        {
            var mode = tag switch
            {
                "Dark" => UrbanThemeMode.Dark,
                "Light" => UrbanThemeMode.Light,
                _ => UrbanThemeMode.System
            };
            ThemeManager.ApplyTheme(mode);
        }
    }

    private void OnAccentClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement element && element.Tag is string hex)
        {
            var color = (Color)ColorConverter.ConvertFromString(hex);
            ThemeManager.SetAccent(color);
        }
    }
}
