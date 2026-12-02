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
[![Sponsor](https://img.shields.io/github/sponsors/UrbanCastles?label=Sponsor&logo=GitHub&color=ea4aaa)](https://github.com/sponsors/UrbanCastles)
[![Ko-fi](https://img.shields.io/badge/Ko--fi-urbancastle-FF5E5B?logo=ko-fi&logoColor=white)](https://ko-fi.com/urbancastle)

<img src="docs/images/readme-home-dark.png" alt="The UrbanUI showcase in the Dark theme: navigation pane, the skyline hero and glass cards" width="900">

*The showcase app, rendered in-process. Glass is shown over a stand-in wallpaper, because a render cannot see what Windows composes behind a window; on the desktop the window blurs whatever is behind it.*

## 📦 NuGet Package

```bash
dotnet add package UrbanUI.WPF
```

## Features:
- **Sleek Aesthetics:** Modernize your WPF applications with cutting-edge designs that captivate users.
- **Glass window:** `UrbanWindow` can use Mica, Mica Alt (Tabbed) and Acrylic system backdrops, or see-through acrylic, blur and clear glass that stays on when the window is inactive, with a solid fallback on systems that cannot show them.
- **Liquid glass:** `LiquidGlass` bends and blurs your own content behind a rounded glass panel, with a light sheen on the edge.
- **Token theme system:** Dark, Light, High Contrast and System modes, plus a single accent color from which the palette is derived. Every value is a `DynamicResource` key, so themes switch at run time.
- **Modern controls:** NavigationView, TabView, CommandPalette, ContentDialog, NumberBox, ToggleSwitch and more (see [Controls](#controls)).
- **Thin overlay scroll bars** that grow under the pointer, in every UrbanUI control and every `UrbanWindow`.
- **Seamless Integration:** Opt-in styles for the stock WPF controls (CheckBox, ComboBox, Slider and others).
- **Snap Layout Support:** Enjoy advanced layout management with our Snap Layout feature, offering an exceptional user experience.

## Installation

```bash
dotnet add package UrbanUI.WPF
```

UrbanUI.WPF targets `net462`, `net6.0-windows` and `net8.0-windows`. Glass backdrops need Windows 10 or later; older systems use the solid fallback.

## Getting Started

Merge `ControlsDictionary` into `Application.Resources` in App.xaml:

```xml
<Application x:Class="Contoso.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
             StartupUri="MainWindow.xaml">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <urban:ControlsDictionary Theme="Dark" Accent="#1AA84E"/>
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

Then make your window an `UrbanWindow`:

```xml
<urban:UrbanWindow x:Class="Contoso.MainWindow"
                   xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Title="Contoso" Width="900" Height="600"
                   Backdrop="AcrylicBlur">
    <Grid Margin="24">
        <urban:TextField Header="Name" PlaceholderText="Type your name" Width="280" HorizontalAlignment="Left" VerticalAlignment="Top"/>
    </Grid>
</urban:UrbanWindow>
```

The single XML namespace `https://github.com/UrbanCastles/UrbanUI` maps every control; the older `clr-namespace:UrbanUI.WPF.Controls;assembly=UrbanUI.WPF` form still works. The [getting started guide](docs/getting-started.md) walks through it step by step.

## Guides

- [Getting started](docs/getting-started.md): install, App.xaml and a first `UrbanWindow`.
- [Starter template](docs/starter-template.md): `dotnet new urbanui-app` creates a ready-to-run app.
- [UrbanWindow](docs/urbanwindow.md): title bar content, every window material, tint, corners and the fallback matrix.
- [Liquid glass](docs/glass.md): the `LiquidGlass` control, its limits and its performance.
- [Theming](docs/theming.md): tokens, `ThemeManager`, accents, custom themes and theme files.
- [Styled stock controls](docs/native-controls.md): `StyleNativeControls` and the keyed styles.
- [Analyzers](docs/analyzers.md): build-time resource key checker.
- [Migrating to 0.12.0](docs/migration-0.12.md): `Jumbotron` and `SideBarMenuItem` are deprecated; default control colors now follow the theme.
- [Migrating to 0.11.0](docs/migration-0.11.md): the `Theme` object and `ThemesTool` are removed, and every control follows `ThemeManager`.
- [Migrating to 0.10.0](docs/migration-0.10.md): theme files replace the JSON themes, and the Newtonsoft.Json dependency is gone.
- [Migrating to 0.9.2](docs/migration-0.9.md): `CollapsibleStackPane` to `Expander`, with a before and an after.
- [Migrating from 0.8.x](docs/migration-0.8.md): every visible change, with a before and an after.
- [Showcase](#showcase): the gallery app with every control.

## Controls

Each control has a README with a minimal example, scenarios with binding and commands, every property and event, its theme tokens and its keyboard behavior.

| Control | Description | Preview |
|---|---|---|
| [AutoSuggestBox](src/UrbanUI.WPF/Controls/AutoSuggestBox/README.md) | Text box with a suggestion list and query events | <img src="docs/images/autosuggestbox-light.png" width="160" alt="AutoSuggestBox"> |
| [Avatar](src/UrbanUI.WPF/Controls/Avatar/README.md) | Picture or initials in a circle, with a stable color per name | <img src="docs/images/avatar-light.png" width="160" alt="Avatar"> |
| [Badge](src/UrbanUI.WPF/Controls/Badge/README.md) | Count, text or dot marker with status colors | <img src="docs/images/badge-light.png" width="160" alt="Badge"> |
| [BreadcrumbBar](src/UrbanUI.WPF/Controls/BreadcrumbBar/README.md) | Clickable path to the current location | <img src="docs/images/breadcrumbbar-light.png" width="160" alt="BreadcrumbBar"> |
| [CodeBlock](src/UrbanUI.WPF/Controls/CodeBlock/README.md) | Highlighted XAML, XML, JSON and YAML with line numbers and a copy button | <img src="docs/images/codeblock-light.png" width="160" alt="CodeBlock"> |
| [Button](src/UrbanUI.WPF/Controls/Button/README.md) | Flat button with theme-aware appearances and an optional icon | <img src="docs/images/button-light.png" width="160" alt="Button"> |
| [Card](src/UrbanUI.WPF/Controls/Card/README.md) | Clickable content card with image, title and texts | <img src="docs/images/card-light.png" width="160" alt="Card"> |
| [ClipBorder](src/UrbanUI.WPF/Controls/ClipBorder/README.md) | Border that clips its child to its rounded corners | <img src="docs/images/clipborder-light.png" width="160" alt="ClipBorder"> |
| [CollapsibleStackPane](src/UrbanUI.WPF/Controls/CollapsibleStackPane/README.md) | Deprecated, use Expander | <img src="docs/images/collapsiblestackpane-light.png" width="160" alt="CollapsibleStackPane"> |
| [CommandPalette](src/UrbanUI.WPF/Controls/CommandPalette/README.md) | Keyboard-driven command search with fuzzy matching | Opens in a popup; see the showcase |
| [ContentDialog](src/UrbanUI.WPF/Controls/ContentDialog/README.md) | In-window modal dialog with an awaitable result | <img src="docs/images/contentdialog-light.png" width="160" alt="ContentDialog"> |
| [ContentPresenter](src/UrbanUI.WPF/Controls/ContentPresenter/README.md) | Content presenter that raises `ContentChanged` | <img src="docs/images/contentpresenter-light.png" width="160" alt="ContentPresenter"> |
| [Expander](src/UrbanUI.WPF/Controls/Expander/README.md) | Header that expands and collapses its content, with customizable colors and animation | <img src="docs/images/expander-light.png" width="160" alt="Expander"> |
| [Hyperlink](src/UrbanUI.WPF/Controls/Hyperlink/README.md) | Link button for web and mail addresses | <img src="docs/images/hyperlink-light.png" width="160" alt="Hyperlink"> |
| [InfoBar](src/UrbanUI.WPF/Controls/InfoBar/README.md) | Inline status message with severity, action and close button | <img src="docs/images/infobar-light.png" width="160" alt="InfoBar"> |
| [Jumbotron](src/UrbanUI.WPF/Controls/Jumbotron/README.md) | Large banner with a call to action | <img src="docs/images/jumbotron-light.png" width="160" alt="Jumbotron"> |
| [LiquidGlass](src/UrbanUI.WPF/Controls/LiquidGlass/README.md) | Glass panel that blurs and bends your own content behind it | <img src="docs/images/liquidglass-light.png" width="160" alt="LiquidGlass"> |
| [Menu](src/UrbanUI.WPF/Controls/Menu/README.md) | Menu bar, menu items, radio groups and side bar items | <img src="docs/images/menu-light.png" width="160" alt="Menu"> |
| [NavigationView](src/UrbanUI.WPF/Controls/NavigationView/README.md) | Side navigation that collapses to an icon rail | <img src="docs/images/navigationview-light.png" width="160" alt="NavigationView"> |
| [NumberBox](src/UrbanUI.WPF/Controls/NumberBox/README.md) | Numeric input with spin buttons, limits and a format | <img src="docs/images/numberbox-light.png" width="160" alt="NumberBox"> |
| [PathIconer](src/UrbanUI.WPF/Controls/PathIconer/README.md) | Filled vector icon from path data | <img src="docs/images/pathiconer-light.png" width="160" alt="PathIconer"> |
| [ProgressRing](src/UrbanUI.WPF/Controls/ProgressRing/README.md) | Determinate or indeterminate circular progress | <img src="docs/images/progressring-light.png" width="160" alt="ProgressRing"> |
| [RichTextBox](src/UrbanUI.WPF/Controls/RichTextBox/README.md) | Themed rich text box with a read-only selectable mode | <img src="docs/images/richtextbox-light.png" width="160" alt="RichTextBox"> |
| [ScrollBar](src/UrbanUI.WPF/Controls/ScrollBar/README.md) | Thin overlay scroll bar that grows under the pointer | <img src="docs/images/scrollbar-light.png" width="160" alt="ScrollBar"> |
| [ScrollViewer](src/UrbanUI.WPF/Controls/ScrollViewer/README.md) | Scroll viewer with the overlay scroll bars | <img src="docs/images/scrollviewer-light.png" width="160" alt="ScrollViewer"> |
| [Separator](src/UrbanUI.WPF/Controls/Separator/README.md) | Plain themed separator line | <img src="docs/images/separator-light.png" width="160" alt="Separator"> |
| [Settings](src/UrbanUI.WPF/Controls/Settings/README.md) | `ControlsDictionary`: the styles, tokens and palette | Resources only |
| [SettingsCard](src/UrbanUI.WPF/Controls/SettingsCard/README.md) | Settings row with icon, header, description and a control | <img src="docs/images/settingscard-light.png" width="160" alt="SettingsCard"> |
| [Skeleton](src/UrbanUI.WPF/Controls/Skeleton/README.md) | Loading placeholder with a shimmer | <img src="docs/images/skeleton-light.png" width="160" alt="Skeleton"> |
| [SlideUpGrid](src/UrbanUI.WPF/Controls/SlidingGrid/README.md) | Content host that slides new content in | <img src="docs/images/slidinggrid-light.png" width="160" alt="SlideUpGrid"> |
| [Snackbar](src/UrbanUI.WPF/Controls/Snackbar/README.md) | Short floating messages with queueing and an action | <img src="docs/images/snackbar-light.png" width="160" alt="Snackbar"> |
| [TabView](src/UrbanUI.WPF/Controls/TabView/README.md) | Closable tabs with an add button and shortcuts | <img src="docs/images/tabview-light.png" width="160" alt="TabView"> |
| [TextField](src/UrbanUI.WPF/Controls/TextField/README.md) | Text box with header, placeholder, helper and error text | <img src="docs/images/textfield-light.png" width="160" alt="TextField"> |
| [ToggleSwitch](src/UrbanUI.WPF/Controls/ToggleSwitch/README.md) | On and off switch with a header | <img src="docs/images/toggleswitch-light.png" width="160" alt="ToggleSwitch"> |
| [UrbanWindow](src/UrbanUI.WPF/Controls/Window/README.md) | Custom-chrome window with glass materials and title bar content | <img src="docs/images/window-light.png" width="160" alt="UrbanWindow"> |

Stock controls (CheckBox, RadioButton, ComboBox, Slider, ProgressBar, ToolTip, ListBox, Expander, TextBox, PasswordBox, ScrollViewer and ScrollBar) get the UrbanUI look with `StyleNativeControls="True"`; see [docs/native-controls.md](docs/native-controls.md).

## ControlsDictionary

| Property | Type | Default | Description |
|---|---|---|---|
| `Theme` | `UrbanThemeMode` | `Dark` | `Dark`, `Light`, `HighContrast` or `System` (follows the Windows setting) |
| `Accent` | `Color` | `#1AA84E` | Accent color. The alpha channel is ignored |
| `StyleNativeControls` | `bool` | `false` | Applies UrbanUI styles to stock WPF controls |

## ThemeManager

`UrbanUI.WPF.Themes.ThemeManager` changes the theme at run time. A `ControlsDictionary` must be merged into the application resources first.

```csharp
using UrbanUI.WPF.Themes;

ThemeManager.ApplyTheme(UrbanThemeMode.Light);
ThemeManager.ApplyTheme(UrbanThemeMode.Dark, Colors.DeepSkyBlue);
ThemeManager.SetAccent(Colors.OrangeRed);
ThemeManager.ApplyTheme(UrbanThemeMode.System);
```

`Mode` is the last requested mode and `ActualMode` is what is in effect (`Dark`, `Light`, `Glass` or `HighContrast`, never `System`). `ThemeChanged` is raised after every change. Every color, size and duration is a token with a constant on `UrbanResourceKeys`; [docs/theming.md](docs/theming.md) lists them, shows custom themes and describes theme files: small JSON files with a base mode, an accent and token overrides that users can load at runtime with `ThemeManager.ApplyTheme(ThemeDefinition)`. The old JSON themes (`ThemesTool`) and the `Theme` object are removed; see [docs/migration-0.11.md](docs/migration-0.11.md).

## Glass window

Set `Backdrop` on an `UrbanWindow` to show the desktop through it:

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Title="Contoso" Width="1100" Height="700"
                   Backdrop="AcrylicBlur" BackdropTint="#0B1A2E" BackdropTintOpacity="0.4"
                   CornerPreference="Round"/>
```

| Value | Meaning |
|---|---|
| `Auto` | Mica on Windows 11, solid elsewhere |
| `None` | Solid `Background` (default) |
| `Mica` | Wallpaper-tinted material |
| `Acrylic` | See-through blurred glass (the system material on Windows 11 22H2 and later) |
| `Tabbed` | Mica Alt, for tabbed or title-bar-heavy layouts |
| `AcrylicBlur` | See-through acrylic with your tint. It stays on when the window is inactive, with a lighter blur while the window moves |
| `Blur` | A plain blur of what is behind the window |
| `Transparent` | A clear see-through background with no blur; the window still gets every click |

`ActualBackdrop` reports what Windows accepted and `IsBackdropActive` whether a material shows. Which material each Windows version can show is in the [fallback matrix](docs/urbanwindow.md#fallback-matrix); the [UrbanWindow guide](docs/urbanwindow.md) covers tint, corners, title bar content and the move and resize behavior.

## Window styles

`TitleBarStyle="Immersive"` runs your content and background under the title bar, with only the title and the caption buttons drawn over them. `UrbanUI.Style.TabbedWindow` with a `TabView` in `UrbanUI.Style.TitleBarTabView` puts the tabs in the title bar, like a browser. `CanReorderTabs` lets the user drag a tab to a new place. `WindowBorderBrush` and `ShadowMode` set the border color and turn the shadow off, or, with `ShadowMode="Custom"`, replace it with a shadow in your own color, blur and opacity. See [title bar styles](docs/urbanwindow.md#title-bar-styles) and [custom shadow](docs/urbanwindow.md#custom-shadow).

<img src="docs/images/readme-tabbed-sample.png" width="420" alt="Tabbed sample window"> <img src="docs/images/readme-immersive-sample.png" width="420" alt="Immersive sample window">

## Liquid glass
`LiquidGlass` shows a blurred, edge-refracted view of another element of your app behind a rounded glass panel, with a light sheen on the bezel. It uses a `VisualBrush`, WPF's `BlurEffect` and a small precompiled `ps_2_0` pixel shader.

```xml
<Grid Width="360" Height="180">
    <Border x:Name="HeroScene" Background="{DynamicResource UrbanUI.Brush.Accent}"/>
    <urban:LiquidGlass BackdropSource="{Binding ElementName=HeroScene}" Width="220" Height="96" CornerRadius="48">
        <TextBlock Text="Liquid glass" Style="{DynamicResource UrbanUI.Text.BodyStrong}"
                   HorizontalAlignment="Center" VerticalAlignment="Center"/>
    </urban:LiquidGlass>
</Grid>
```

The source must be a separate layer behind the glass, such as a sibling in the same `Grid`. See the [LiquidGlass README](src/UrbanUI.WPF/Controls/LiquidGlass/README.md) and [docs/glass.md](docs/glass.md) for the properties, the fallback modes, the limits and the performance notes.

## Diagnostics

UrbanUI writes warnings through a `TraceSource` and adds no listeners. Attach your own to see them:

```csharp
using System.Diagnostics;
using UrbanUI.WPF.Diagnostics;

UrbanDiagnostics.Source.Switch.Level = SourceLevels.Verbose;
UrbanDiagnostics.Source.Listeners.Add(new ConsoleTraceListener());
```

## Showcase

The `samples\UrbanUI.Showcase` project is a gallery of every control, the window materials, Liquid Glass and the theme options.

```bash
dotnet run --project samples\UrbanUI.Showcase
```

| Page | Dark | Light |
|---|---|---|
| Home | <img src="docs/images/readme-home-dark.png" width="420" alt="Home page, Dark"> | <img src="docs/images/readme-home-light.png" width="420" alt="Home page, Light"> |
| Glass Studio | <img src="docs/images/readme-glass-studio-dark.png" width="420" alt="Glass Studio, Dark"> | <img src="docs/images/readme-glass-studio-light.png" width="420" alt="Glass Studio, Light"> |
| Window Styles | <img src="docs/images/readme-window-styles-dark.png" width="420" alt="Window Styles page, Dark"> | <img src="docs/images/readme-window-styles-light.png" width="420" alt="Window Styles page, Light"> |
| Liquid Glass | <img src="docs/images/readme-liquid-glass-dark.png" width="420" alt="Liquid Glass page, Dark"> | <img src="docs/images/readme-liquid-glass-light.png" width="420" alt="Liquid Glass page, Light"> |
| Inputs | <img src="docs/images/readme-inputs-dark.png" width="420" alt="Inputs page, Dark"> | <img src="docs/images/readme-inputs-light.png" width="420" alt="Inputs page, Light"> |
| Navigation | <img src="docs/images/readme-navigation-dark.png" width="420" alt="Navigation page, Dark"> | <img src="docs/images/readme-navigation-light.png" width="420" alt="Navigation page, Light"> |
| Feedback | <img src="docs/images/readme-feedback-dark.png" width="420" alt="Feedback page, Dark"> | <img src="docs/images/readme-feedback-light.png" width="420" alt="Feedback page, Light"> |
| Overlays | <img src="docs/images/readme-overlays-dark.png" width="420" alt="Overlays page, Dark"> | <img src="docs/images/readme-overlays-light.png" width="420" alt="Overlays page, Light"> |
| Settings | <img src="docs/images/readme-settings-dark.png" width="420" alt="Settings page, Dark"> | <img src="docs/images/readme-settings-light.png" width="420" alt="Settings page, Light"> |

These are in-process renders of the showcase window, made by the `ReadmeImages` tests. Window glass is illustrative: it is drawn over a stand-in wallpaper.

Press `Ctrl+Shift+F12` in the showcase (or pick "Export page renders" in the command palette) to save every page in Dark, Light and High Contrast as PNG files under `%LOCALAPPDATA%\UrbanUI.Showcase\renders\<date-time>`. The app renders its own pages.

Manual checklist:

- Check Mica, Acrylic, Tabbed and None in Glass Studio.
- Drag the window between monitors with different DPI, maximize on each, drag to restore from maximized, and right-click the title bar.
- Toggle Windows "Transparency effects" and high contrast and watch the fallback.
- Tab through each page.
- Open the command palette with Ctrl+K.
- Switch theme and accent.
- Open a second glass window.
- In Glass Studio pick AcrylicBlur. The desktop behind should show through blurred, with the chosen tint. Click another app: the window should stay glass.
- Pick Blur and Transparent. Blur should show no noise texture, and Transparent should show a clear view. Lower and raise the tint opacity.
- On Windows 11, check the corners and the border with AcrylicBlur, Blur and Transparent.
- Drag an AcrylicBlur window around quickly. It should follow the cursor without lag, show a plain blur while moving, and get the acrylic texture back when you let go.
- Resize an AcrylicBlur window quickly from an edge and judge it on its own. It gets the same plain blur, but resizing also pays for a frame redraw on every size step, so it can feel slower than a drag.
- Turn transparency effects off and high contrast on, then back. The window and every LiquidGlass should go solid and recover without a restart.
- On the Liquid Glass page, drag the lens over the skyline and the text. The edges should bend the content, and the glass should follow the lens without delay or stale content. Scroll the feed under the glass header.
- Hover a scroll bar: the thumb should grow from a thin line, the track and arrows should fade in, and the bar should shrink back when the pointer leaves.
- On Window Styles, open the tabbed window. Drag it by the empty strip and by the gap above the tabs, double-click the strip to maximize and restore, right-click it for the system menu, hover maximize for Snap Layouts, drag to the top of the screen for the Snap bar, and drag a maximized window down to restore it. Add 30 tabs and scroll with the wheel. Try Ctrl+T, Ctrl+W, Ctrl+Tab and Ctrl+Shift+Tab with focus in the address box.
- Open the immersive window with each backdrop and both backgrounds, in Dark and Light. The gradient and the map should run under the caption with no seam, the title and caption buttons should read on it, and Share should click while the band around it drags.
- Open a playground window. Try the system, accent, hidden and custom borders on Windows 11, and the drawn border on Windows 10. Turn the shadow off and on and check that the corners turn square while it is off. Set a title bar color and check the caption colors, then turn high contrast on and off.
- In the tabbed window, drag a tab past its neighbors and drop it: it should land there and stay selected. Drag one in a strip of 30 tabs to the far end, and press Escape during a drag to put a tab back.
- Turn the custom shadow on for a playground window and try a few colors, blurs and opacities. Drag the window quickly, resize it from every edge and corner, snap it, maximize and restore it, minimize and restore it, and move it to a monitor with another DPI. The shadow should stay attached without trailing, disappear while the window is maximized or minimized, never take a click, and never show in Alt+Tab or the taskbar.
- Look at the title bar icon at 125% and 150%: it should be sharp, not blurred.
- Leave the Liquid Glass page idle and watch the GPU use in Task Manager. It should stay near idle apart from the skyline twinkle.

## Samples

| Sample | Description |
|---|---|
| [Weather](samples/UrbanUI.Weather/README.md) | A weather app with real-time data from Open-Meteo, demonstrating glass backdrops, animated backgrounds and responsive layouts |

<img src="docs/images/readme-weather-dark.png" width="900" alt="Weather sample in Glass/Dark theme">

## Building and testing

```bash
dotnet build UrbanUI.sln
dotnet test tests\UrbanUI.WPF.Tests\UrbanUI.WPF.Tests.csproj
```

Window, visual and snapshot tests show their windows briefly while they run and close them again. Set `URBANUI_TESTS_HEADLESS=1` to run them without windows, for example on a build agent without a desktop. Rendered images come from `RenderTargetBitmap` and are written to PNG files in the test results folder.

- **Visual audit.** `--filter TestCategory=VisualAudit` renders every showcase page and the shell in Dark, Light and High Contrast and checks text and icon contrast (WCAG 4.5:1 for body text, 3:1 for large text and icons), icon sizes (at most 24 DIP) and clipped or truncated content. The renders go to the `renders` folder of the test results.
- **Golden images.** `GoldenImageTests` (same category) compare a set of pages and a controls gallery with the PNGs in `tests\UrbanUI.WPF.Tests\Visual\Baselines`. A render fails when more than 0.5 % of its pixels differ by more than 24 in any channel, and a diff image is written to the test results. After an intended visual change, run them once with `URBANUI_UPDATE_BASELINES=1` to rewrite the baselines (those runs report Inconclusive), look at the new PNGs and commit them.
- **Docs.** `--filter TestCategory=Docs` parses every XML snippet of the READMEs and guides, matches every C# snippet with `tests\UrbanUI.WPF.Tests\Docs\DocSnippets.cs` (which compiles), checks that each control README names every public member, resolves every link and image, and compares the doc images in `docs\images` with fresh renders. The minimal example of each control README is compiled in `Docs\DocSamples.xaml`. After an intended change, run `--filter TestCategory=Docs` once with `URBANUI_UPDATE_DOC_IMAGES=1` to rewrite the images, and `--filter TestCategory=ReadmeImages` with the same variable to rewrite only the README screenshots.
- **Shader.** The LiquidGlass pixel shader is precompiled and committed (`src\UrbanUI.WPF\Controls\LiquidGlass\Shaders\LiquidGlass.ps`), so builds need no shader compiler. After editing `LiquidGlass.hlsl`, rebuild it with `dotnet run --project tools\ShaderBuild -- src\UrbanUI.WPF\Controls\LiquidGlass\Shaders\LiquidGlass.hlsl` (see [docs/glass.md](docs/glass.md)).

See [CHANGELOG.md](CHANGELOG.md) for release notes.

## Releasing

The package is published by [.github/workflows/nuget-publish.yml](.github/workflows/nuget-publish.yml).

1. Set `<Version>` in `src/UrbanUI.WPF/UrbanUI.WPF.csproj`, add the notes to `CHANGELOG.md` and merge to `main`.
2. On GitHub, create a release with a new tag made of `v` and that version (for example `v0.9.1`) and publish it.
3. The workflow starts by itself. It stops if the tag does not match `<Version>`, runs the tests (headless, without the pixel comparisons and timing tests, which depend on the machine), packs, attaches the `.nupkg` to the release and pushes it to NuGet.org and GitHub Packages.

NuGet.org gets the package through Trusted Publishing: right before the push, the workflow trades a short-lived GitHub OIDC token for a nuget.org API key that lasts one hour, so no long-lived key is stored on GitHub. GitHub Packages gets the package with the workflow's own token.

One-time setup:

1. On nuget.org, open your username > Trusted Publishing and add a policy with Repository Owner `UrbanCastles`, Repository `UrbanUI`, Workflow File `nuget-publish.yml` and an empty Environment. Set its owner to the account or organization that owns `UrbanUI.WPF`.
2. On GitHub, add the repository secret `NUGET_USER` under Settings > Secrets and variables > Actions. It holds the nuget.org username (the profile name, not the email address).
3. For a private repository the policy starts out active for 7 days only. The first publish through it makes it permanent; if the 7 days run out first, restart them on nuget.org.

The policy matches on the workflow file name, so keep the file named `nuget-publish.yml`. The old `NUGET_API_KEY` and `NUPKG_GITHUB_PAT` secrets are no longer used and can be deleted.

Notes:

- GitHub runs the workflow from the tagged commit, so this applies to releases tagged after this change.
- When the NuGet login or the NuGet.org push fails with 401 or 403, check the Trusted Publishing policy and the `NUGET_USER` secret, then open the failed run and choose Re-run jobs. When the GitHub Packages push fails with 403, give this repository write access in the package settings under Manage Actions access.
- Actions > Publish NuGet package > Run workflow builds, tests and publishes the chosen branch without a release. Pushes to `release/*` branches that change `src` still publish as before.

## Acknowledgements

UrbanUI does not copy code from other projects. These MIT-licensed projects were used as behavior references only:

- [WPF-UI](https://github.com/lepoco/wpfui): backdrop sequencing, navigation and dialog behavior
- [ModernWpf](https://github.com/Kinnara/ModernWpf): NumberBox, ToggleSwitch and InfoBar semantics
- [MaterialDesignInXamlToolkit](https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit): snackbar queueing
- [HandyControl](https://github.com/HandyOrg/HandyControl): badge and avatar placeholder behavior
- [MahApps.Metro](https://github.com/MahApps/MahApps.Metro) and [ControlzEx](https://github.com/ControlzEx/ControlzEx): maximized window frame and native system menu behavior
- [FluentWPF](https://github.com/sourcechord/FluentWPF): accent policy on Windows 10
- [WinUI](https://github.com/microsoft/microsoft-ui-xaml): API naming conventions

Visual references only, no code used: [FluentWpfChromes](https://github.com/vbobroff-app/FluentWpfChromes) (window acrylic and blur), [WPF-Liquid-Glass-Effect](https://github.com/dragosniamtu/WPF-Liquid-Glass-Effect) (refraction look).

---

## Sponsor
UrbanUI is free and MIT-licensed, and I build it in my spare time. If it saves you time or ends up in something you ship, consider sponsoring it on GitHub or buying me a coffee on Ko-fi. Sponsorships keep new controls, fixes and docs coming.

[![Sponsor UrbanUI](https://img.shields.io/badge/Sponsor-UrbanUI-ea4aaa?logo=GitHub-Sponsors&logoColor=white&style=for-the-badge)](https://github.com/sponsors/UrbanCastles)
[![Buy me a coffee on Ko-fi](https://img.shields.io/badge/Buy%20me%20a%20coffee-Ko--fi-FF5E5B?logo=ko-fi&logoColor=white&style=for-the-badge)](https://ko-fi.com/urbancastle)

Starring the repo, reporting bugs and sharing screenshots of what you build also help a lot.

## Contribution:

We welcome contributions! Feel free to open issues, submit pull requests, or provide feedback to help us make Urban UI even better.

🚀 **Transform your WPF applications into modern masterpieces with Urban UI!** 🚀
