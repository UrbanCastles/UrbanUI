# Getting started

This guide takes a new WPF app to a themed `UrbanWindow` with a few UrbanUI controls in about five minutes.

**Quick start:** use the [starter template](starter-template.md) to skip the setup:

```bash
dotnet new install templates/UrbanUI.App
dotnet new urbanui-app -n MyApp
```

Or follow the steps below for manual setup.

## 1. Install the package

UrbanUI.WPF targets `net462`, `net6.0-windows` and `net8.0-windows`.

```bash
dotnet add package UrbanUI.WPF
```

Glass backdrops need Windows 10 or later; older systems keep a solid background.

## 2. Merge ControlsDictionary in App.xaml

`ControlsDictionary` carries every style, the theme tokens and the active palette. Merge it into `Application.Resources`:

```xml
<Application x:Class="Contoso.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
             StartupUri="MainWindow.xaml">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <urban:ControlsDictionary Theme="System" Accent="#1AA84E" StyleNativeControls="True"/>
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

- `Theme`: `Dark` (the default), `Light`, `HighContrast`, or `System` to follow Windows.
- `Accent`: one color; hover, pressed and text shades are derived from it.
- `StyleNativeControls`: also styles stock controls such as `CheckBox` and `ComboBox` ([native-controls.md](native-controls.md)).

The XML namespace `https://github.com/UrbanCastles/UrbanUI` maps the controls, the window types, the themes and the converters. The older form still works:

```text
xmlns:urbanui="clr-namespace:UrbanUI.WPF.Controls;assembly=UrbanUI.WPF"
```

## 3. Make MainWindow an UrbanWindow

Replace `Window` with `urban:UrbanWindow` in MainWindow.xaml:

```xml
<urban:UrbanWindow x:Class="Contoso.MainWindow"
                   xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Title="Contoso" Width="900" Height="600"
                   Backdrop="AcrylicBlur">
    <Grid Margin="24">
        <StackPanel MaxWidth="420" HorizontalAlignment="Left">
            <TextBlock Text="Welcome" Style="{DynamicResource UrbanUI.Text.Title}" Margin="0,0,0,16"/>
            <urban:TextField Header="Name" PlaceholderText="Type your name" Margin="0,0,0,12"/>
            <urban:ToggleSwitch Header="Send me updates" Margin="0,0,0,16"/>
            <urban:Button Content="Continue" ButtonAppearance="Primary" HorizontalAlignment="Left" Padding="16,6"/>
        </StackPanel>
    </Grid>
</urban:UrbanWindow>
```

and the base class in MainWindow.xaml.cs:

```csharp
public partial class MainWindow : UrbanWindow
{
    public MainWindow()
    {
        InitializeComponent();
    }
}
```

`UrbanWindow` lives in `UrbanUI.WPF.Controls`. Run the app: the window has the UrbanUI title bar, a glass background on Windows 10 and 11, and the controls follow the Windows light or dark setting.

## 4. Switch the theme at run time

`ThemeManager` (in `UrbanUI.WPF.Themes`) changes the theme and accent of the whole app:

```csharp
private void OnDarkModeToggled(bool dark)
{
    ThemeManager.ApplyTheme(dark ? UrbanThemeMode.Dark : UrbanThemeMode.Light);
}
```

## Next steps

- Browse the controls in the [README](../README.md#controls); each one has a README with examples.
- [urbanwindow.md](urbanwindow.md): title bar content, every window material, the fallback matrix.
- [theming.md](theming.md): tokens, accents and custom themes.
- [glass.md](glass.md): `LiquidGlass` panels.
- [analyzers.md](analyzers.md): the build-time resource key checker.
- [migration-0.9.md](migration-0.9.md) if you use `CollapsibleStackPane`.
- [migration-0.8.md](migration-0.8.md) if you are upgrading.
- Run the showcase with `dotnet run --project samples\UrbanUI.Showcase` to see every control live.

## Minimal app setup

If you want to wire everything by hand, here is the exact setup to copy.

### App.xaml

```xml
<Application x:Class="Contoso.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
             StartupUri="MainWindow.xaml">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <urban:ControlsDictionary Theme="System" Accent="#1AA84E" StyleNativeControls="True"/>
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

### MainWindow.xaml

```xml
<urban:UrbanWindow x:Class="Contoso.MainWindow"
                   xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Title="Contoso" Width="1024" Height="680"
                   WindowStartupLocation="CenterScreen"
                   Backdrop="Auto">
    <Grid>
        <urban:NavigationView x:Name="Navigation"
                              OpenPaneLength="200"
                              CompactModeThresholdWidth="800">
            <urban:NavigationView.PaneHeader>
                <StackPanel Orientation="Horizontal" Margin="12,8,0,8">
                    <TextBlock Text="Contoso" Style="{DynamicResource UrbanUI.Text.BodyStrong}" VerticalAlignment="Center"/>
                </StackPanel>
            </urban:NavigationView.PaneHeader>
            <urban:NavigationView.MenuItems>
                <urban:NavigationViewItem Content="Home" Icon="{x:Static urban:UrbanIcons.Home}" IsSelected="True"/>
            </urban:NavigationView.MenuItems>
            <urban:NavigationView.FooterMenuItems>
                <urban:NavigationViewItem Content="Settings" Icon="{x:Static urban:UrbanIcons.Settings}"/>
            </urban:NavigationView.FooterMenuItems>
            <Grid Margin="24">
                <TextBlock Text="Hello, UrbanUI!" Style="{DynamicResource UrbanUI.Text.Title}"/>
            </Grid>
        </urban:NavigationView>
    </Grid>
</urban:UrbanWindow>
```

This gives you an UrbanWindow with a NavigationView, one menu item and a settings item in the footer, with glass on Windows 11 and a solid background elsewhere.
- Run the showcase with `dotnet run --project samples\UrbanUI.Showcase` to see every control live.
