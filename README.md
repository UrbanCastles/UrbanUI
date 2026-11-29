# Urban UI - Transform Your WPF Applications with Modern Design

Welcome to Urban UI, your go-to UI Library Tool for breathing new life into WPF applications! Say goodbye to mundane designs and hello to a fresh, modern look that seamlessly integrates with conventional WPF controls. Elevate both functionality and user engagement with Urban UI.

🚧 **Work in Progress! More Controls Coming Soon** 🚧

We're constantly evolving to bring you even more stunning designs and enhanced features. Stay tuned for updates as we continue to expand our repertoire of supported controls.

[![NuGet](https://img.shields.io/nuget/v/UrbanUI.WPF.svg)](https://www.nuget.org/packages/UrbanUI.WPF/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/UrbanUI.WPF.svg)](https://www.nuget.org/packages/UrbanUI.WPF/)
[![Nuget Build](https://github.com/UrbanCastles/UrbanUI/actions/workflows/nuget-publish.yml/badge.svg)](https://github.com/UrbanCastles/UrbanUI/actions/workflows/nuget-publish.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://github.com/UrbanCastles/UrbanUI/blob/main/LICENSE)
[![GitHub stars](https://img.shields.io/github/stars/UrbanCastles/UrbanUI?style=social)](https://github.com/UrbanCastles/UrbanUI/stargazers)
[![Last Commit](https://img.shields.io/github/last-commit/UrbanCastles/UrbanUI)](https://github.com/UrbanCastles/UrbanUI/commits/main)
[![Repo Activity](https://img.shields.io/github/commit-activity/m/UrbanCastles/UrbanUI)](https://github.com/UrbanCastles/UrbanUI/graphs/commit-activity)
[![Contributors](https://img.shields.io/github/contributors/UrbanCastles/UrbanUI)](https://github.com/UrbanCastles/UrbanUI/graphs/contributors)
[![GitHub issues](https://img.shields.io/github/issues/UrbanCastles/UrbanUI)](https://github.com/UrbanCastles/UrbanUI/issues)
[![GitHub pull requests](https://img.shields.io/github/issues-pr/UrbanCastles/UrbanUI)](https://github.com/UrbanCastles/UrbanUI/pulls)
[![.NET](https://img.shields.io/badge/.NET-net462%20%7C%20net6%20%7C%20net8-blue?logo=dotnet)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/Platform-Windows-lightgrey?logo=windows)](https://www.microsoft.com/windows/)

## 📦 NuGet Package

```bash
dotnet add package UrbanUI.WPF
```

## Features:
- **Sleek Aesthetics:** Modernize your WPF applications with cutting-edge designs that captivate users.
- **Glass window:** `UrbanWindow` can use Mica, Mica Alt (Tabbed) or Acrylic system backdrops, with a solid fallback on systems that cannot show them.
- **Token theme system:** Dark, Light, High Contrast and System modes, plus a single accent color from which the palette is derived. Every value is a `DynamicResource` key, so themes switch at run time.
- **New controls:** ToggleSwitch, TextField, NumberBox, NavigationView, TabView, CommandPalette and more (see [New controls](#new-controls)).
- **Seamless Integration:** Opt-in styles for the stock WPF controls (CheckBox, ComboBox, Slider and others).
- **Snap Layout Support:** Enjoy advanced layout management with our Snap Layout feature, offering an exceptional user experience.

## Installation

```bash
dotnet add package UrbanUI.WPF
```

UrbanUI.WPF targets `net462`, `net6.0-windows` and `net8.0-windows`. Glass backdrops need Windows 10 or later; older systems use the solid fallback.

## Getting Started

### XAML namespace

Use the single XML namespace in any XAML file:

```xml
xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
```

The old form still works:

```xml
xmlns:urbanui="clr-namespace:UrbanUI.WPF.Controls;assembly=UrbanUI.WPF"
```

### App.xaml

Merge `ControlsDictionary` into the application resources:

```xml
<Application xmlns:urban="https://github.com/UrbanCastles/UrbanUI" ...>
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <urban:ControlsDictionary Theme="Dark" Accent="#1AA84E"/>
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

### MainWindow.xaml

Replace `Window` with `UrbanWindow`:

```xml
<urban:UrbanWindow x:Class="MultiTool.MainWindow"
                   xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Width="800" Height="600"
                   Title="Multi-Tool">
</urban:UrbanWindow>
```

## ControlsDictionary

| Property | Type | Default | Description |
|---|---|---|---|
| `Theme` | `UrbanThemeMode` | `Dark` | `Dark`, `Light`, `HighContrast` or `System` (follows the Windows setting) |
| `Accent` | `Color` | `#1AA84E` | Accent color. The alpha channel is ignored |
| `StyleNativeControls` | `bool` | `false` | Applies UrbanUI styles to stock WPF controls |
| `SyncLegacyControls` | `bool` | `false` | Pushes the current palette to the original UrbanUI controls that use the older `Theme` object |

## ThemeManager

`UrbanUI.WPF.Themes.ThemeManager` changes the theme at run time. A `ControlsDictionary` must be merged into the application resources first.

```csharp
using UrbanUI.WPF.Themes;

ThemeManager.ApplyTheme(UrbanThemeMode.Light);
ThemeManager.ApplyTheme(UrbanThemeMode.Dark, Colors.DeepSkyBlue);
ThemeManager.SetAccent(Colors.OrangeRed);
ThemeManager.ApplyTheme(UrbanThemeMode.System);   // follows Windows and reacts to changes

ThemeManager.ThemeChanged += (s, e) => Console.WriteLine($"{e.ActualMode} {e.Accent}");
```

- `Mode` is the last requested mode and `ActualMode` is what is in effect (`Dark`, `Light` or `HighContrast`, never `System`).
- In `System` mode the theme follows the Windows app mode and high contrast setting.
- Legacy bridge for the original controls: `ThemeManager.SetTheme(element, theme)` (inherited attached property), `ThemeManager.ApplyLegacyTheme(theme)` and `ThemeManager.CreateLegacyTheme()`.

## Glass window

`UrbanWindow` draws the window over a system backdrop when `Backdrop` is set.

| Property | Type | Default | Description |
|---|---|---|---|
| `Backdrop` | `WindowBackdropType` | `None` | Requested material |
| `BackdropTintOpacity` | `double` | `NaN` | Opacity of the `Background` tint over the backdrop. `NaN` picks a value that suits the material |
| `ActualBackdrop` | `WindowBackdropType` | `None` | Material in effect after fallback (read-only, known once the window handle exists) |
| `CornerPreference` | `WindowCornerPreference` | `Default` | Window corners (Windows 11) |
| `TitleBarContent` | `object` | `null` | Custom content in the title bar |

`WindowBackdropType` values:

| Value | Meaning |
|---|---|
| `Auto` | Mica on Windows 11, solid elsewhere |
| `None` | Solid `Background` (default) |
| `Mica` | Wallpaper-tinted material |
| `Acrylic` | See-through blurred glass |
| `Tabbed` | Mica Alt, for tabbed or title-bar-heavy layouts |

```xml
<urban:UrbanWindow x:Class="Contoso.MainWindow"
                   xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Title="Contoso" Width="1100" Height="700"
                   Background="#202020"
                   Backdrop="Acrylic"
                   BackdropTintOpacity="0.35"
                   CornerPreference="Round">
    <Grid Margin="24">
        <TextBlock Text="Glass" Style="{DynamicResource UrbanUI.Text.Title}"/>
    </Grid>
</urban:UrbanWindow>
```

### Fallback matrix

The first matching row applies. "solid" means the window keeps its normal `Background`.

| Condition | `None` | `Auto` | `Mica` | `Tabbed` | `Acrylic` | Corners |
|---|---|---|---|---|---|---|
| High contrast, transparency effects off, or `AllowsTransparency=true` | solid | solid | solid | solid | solid | per OS row |
| Windows 11 22H2 or later (build 22621+) | solid | Mica | Mica | Mica Alt | Acrylic (system backdrop) | honored |
| Windows 11 21H2 (22000-22620) | solid | Mica | Mica | Mica | Blur behind (tint 0.6) | honored |
| Windows 10 2004-21H2 (19041-21999) | solid | solid | solid | solid | Blur behind (tint 0.6) | square |
| Windows 10 1809-1909 (17763-19040) | solid | solid | solid | solid | Blur behind (tint 0.6) | square |
| Windows 10 1507-1803 (10240-17762) | solid | solid | solid | solid | Blur behind (tint 0.6) | square |
| Windows 7, 8, 8.1 (net462 only) | solid | solid | solid | solid | solid | square |

Windows shows Acrylic only while the window is active, and Mica turns flat when the window is inactive.

## New controls

| Control | Description |
|---|---|
| `ToggleSwitch` | On/off switch with header and custom on/off content |
| `TextField` | Text box with header, placeholder, helper and error text, and a clear button |
| `NumberBox` | Numeric input with spin buttons, min/max, wrap-around and number format |
| `AutoSuggestBox` | Text box with a suggestion popup and query events |
| `InfoBar` | Inline status message with severity, optional action and close button |
| `ProgressRing` | Determinate or indeterminate circular progress |
| `Badge` | Count or dot indicator with severity colors |
| `Avatar` | Picture or initials in a circle, with a stable color per name |
| `Skeleton` | Shimmering placeholder shown while content loads |
| `Snackbar` / `SnackbarHost` | Transient notifications with queueing, placement and an action |
| `ContentDialog` / `ContentDialogHost` | In-window modal dialog with primary, secondary and close buttons, shown with `ShowAsync()` |
| `NavigationView` | Side navigation with a pane that can collapse to icons, plus footer items |
| `TabView` | Closable tabs with an add button and keyboard shortcuts |
| `BreadcrumbBar` | Path navigation with clickable items and chevrons |
| `SettingsCard` | Settings row with icon, header, description and a trailing control |
| `CommandPalette` | Keyboard-driven command search with fuzzy matching (`FuzzyMatcher`) |

## Stock control styles

Set `StyleNativeControls="True"` on `ControlsDictionary` to restyle these stock controls: CheckBox, RadioButton, ComboBox, ComboBoxItem, Slider, ProgressBar, ToolTip, ListBox, ListBoxItem, Expander, TextBox and PasswordBox. The keyed styles (`UrbanUI.Style.CheckBox`, `UrbanUI.Style.ComboBox`, and so on) can also be used one by one with `Style="{StaticResource ...}"`. Without the flag, existing applications are not restyled.

## Diagnostics

UrbanUI writes warnings through a `TraceSource` and adds no listeners. Attach your own to see them:

```csharp
using System.Diagnostics;
using UrbanUI.WPF.Diagnostics;

UrbanDiagnostics.Source.Switch.Level = SourceLevels.Verbose;
UrbanDiagnostics.Source.Listeners.Add(new ConsoleTraceListener());
```

## Showcase

The `samples\UrbanUI.Showcase` project is a gallery of every control, the glass backdrops and the theme options.

```bash
dotnet run --project samples\UrbanUI.Showcase
```

Manual checklist:

- Check Mica, Acrylic, Tabbed and None in Glass Studio.
- Drag the window between monitors with different DPI, maximize on each, drag to restore from maximized, and right-click the title bar.
- Toggle Windows "Transparency effects" and high contrast and watch the fallback.
- Tab through each page.
- Open the command palette with Ctrl+K.
- Switch theme and accent.
- Open a second glass window.

## Building and testing

```bash
dotnet build UrbanUI.sln
dotnet test tests\UrbanUI.WPF.Tests\UrbanUI.WPF.Tests.csproj
```

The tests do not show windows or send input. Visual checks are rendered to PNG files in the test results folder.

See [CHANGELOG.md](CHANGELOG.md) for release notes.

## Acknowledgements

UrbanUI does not copy code from other projects. These MIT-licensed projects were used as behavior references only:

- [WPF-UI](https://github.com/lepoco/wpfui): backdrop sequencing, navigation and dialog behavior
- [ModernWpf](https://github.com/Kinnara/ModernWpf): NumberBox, ToggleSwitch and InfoBar semantics
- [MaterialDesignInXamlToolkit](https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit): snackbar queueing
- [HandyControl](https://github.com/HandyOrg/HandyControl): badge and avatar placeholder behavior
- [MahApps.Metro](https://github.com/MahApps/MahApps.Metro) and [ControlzEx](https://github.com/ControlzEx/ControlzEx): maximized window frame and native system menu behavior
- [FluentWPF](https://github.com/sourcechord/FluentWPF): accent policy on Windows 10
- [WinUI](https://github.com/microsoft/microsoft-ui-xaml): API naming conventions

---

## Screenshots:

1. **Sample UI Application:**
   ![Sample UI](https://github.com/UrbanCastles/UrbanUI/blob/main/samples/test_app.png)

2. **Snap Layout Support (Feature Highlight):**
   ![Snap Layout](https://github.com/UrbanCastles/UrbanUI/blob/main/samples/snap_layout.png)

---

## Contribution:

We welcome contributions! Feel free to open issues, submit pull requests, or provide feedback to help us make Urban UI even better.

🚀 **Transform your WPF applications into modern masterpieces with Urban UI!** 🚀
