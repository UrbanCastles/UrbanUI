using System.Windows;
using UrbanUI.WPF.Controls;

namespace UrbanUI.App;

public partial class MainWindow : UrbanWindow
{
    private readonly HomePage _homePage = new();
    private readonly DashboardPage _dashboardPage = new();
    private readonly SettingsPage _settingsPage = new();

    public MainWindow()
    {
        InitializeComponent();
        PageHost.Content = _homePage;
    }

    private void Navigation_SelectionChanged(object sender, NavigationViewSelectionChangedEventArgs e)
    {
        if (e.SelectedItemContainer is NavigationViewItem item && item.Tag is string tag)
        {
            PageHost.Content = tag switch
            {
                "Home" => _homePage,
                "Dashboard" => _dashboardPage,
                "Settings" => _settingsPage,
                _ => _homePage
            };
        }
    }
}
