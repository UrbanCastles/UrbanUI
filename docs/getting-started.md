# Getting started

This guide takes a new WPF app to a themed `UrbanWindow` with a few UrbanUI controls in about five minutes.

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
- `SyncLegacyControls`: makes the original UrbanUI controls (`Card`, `Menu`, `SideBarMenuItem`) follow the theme ([theming.md](theming.md)).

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
- [migration-0.9.md](migration-0.9.md) if you use `CollapsibleStackPane`.
- [migration-0.8.md](migration-0.8.md) if you are upgrading.
- Run the showcase with `dotnet run --project samples\UrbanUI.Showcase` to see every control live.
