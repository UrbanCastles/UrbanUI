# Settings

`ControlsDictionary`: the resource dictionary that carries every UrbanUI style, the theme tokens and the active palette. Merge it once into `Application.Resources`.

## Purpose and when to use it

Every UrbanUI app needs one `ControlsDictionary`. Its properties pick the starting theme and accent, opt in to styled stock controls, and connect the original controls to the token theme. At run time, change the theme with `ThemeManager` (see [docs/theming.md](../../../../docs/theming.md)).

## Namespace and minimal example

`ControlsDictionary` lives in `UrbanUI.WPF.Controls`, mapped to `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"`. This is the content of `Application.Resources` in App.xaml:

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:urban="https://github.com/UrbanCastles/UrbanUI">
    <ResourceDictionary.MergedDictionaries>
        <urban:ControlsDictionary Theme="Dark" Accent="#1AA84E"/>
    </ResourceDictionary.MergedDictionaries>
</ResourceDictionary>
```

The dictionary has no picture of its own; every image in these docs shows controls styled by it.

## Scenarios

### The whole App.xaml

```xml
<Application x:Class="Contoso.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
             StartupUri="MainWindow.xaml">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <urban:ControlsDictionary Theme="System" Accent="#0067C0" StyleNativeControls="True" SyncLegacyControls="True"/>
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

`Theme="System"` follows the Windows app mode and high contrast setting while the app runs.

### Your own resources next to it

Merge your dictionaries after `ControlsDictionary`, so they can use and override its tokens.

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    xmlns:urban="https://github.com/UrbanCastles/UrbanUI">
    <ResourceDictionary.MergedDictionaries>
        <urban:ControlsDictionary Theme="Light"/>
    </ResourceDictionary.MergedDictionaries>
    <SolidColorBrush x:Key="UrbanUI.Brush.Divider" Color="#FFD0D0D0"/>
</ResourceDictionary>
```

### Changing the theme later

```csharp
ThemeManager.ApplyTheme(UrbanThemeMode.Light, Color.FromRgb(0x00, 0x67, 0xC0));
```

## ControlsDictionary

A `ResourceDictionary`. Setting `Theme` or `Accent` in XAML applies at once; `ThemeManager` changes them later.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Theme` | `UrbanThemeMode` | `Dark` | `Dark`, `Light`, `HighContrast` or `System` |
| `Accent` | `Color` | `#1AA84E` | Accent color. The alpha channel is ignored |
| `StyleNativeControls` | `bool` | `false` | Applies UrbanUI styles to stock WPF controls (see [docs/native-controls.md](../../../../docs/native-controls.md)) |
| `SyncLegacyControls` | `bool` | `false` | Pushes the palette to every window as a legacy `Theme`, so the original controls follow the token theme |

### Events

None. Listen to `ThemeManager.ThemeChanged`.

## Theme tokens and restyling

The dictionary holds every key listed on `UrbanResourceKeys`: colors and brushes (`UrbanUI.Color.*`, `UrbanUI.Brush.*`), sizes, corner radii, fonts, durations and strings. Override any of them in your own resources to restyle all controls that use it. [docs/theming.md](../../../../docs/theming.md) lists the groups and shows custom themes.

## Keyboard and accessibility

Not a visual element. In `System` mode, a switch to a Windows high contrast theme swaps in the High Contrast palette, which takes its colors from the system.

## Obsolete aliases

None.

## Related controls

- [Window](../Window/README.md) for the window that uses it.
- [docs/getting-started.md](../../../../docs/getting-started.md) and [docs/theming.md](../../../../docs/theming.md).
