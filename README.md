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
- **Glass window:** `UrbanWindow` can use Mica, Mica Alt (Tabbed) and Acrylic system backdrops, or see-through acrylic, blur and clear glass that stays on when the window is inactive, with a solid fallback on systems that cannot show them.
- **Liquid glass:** `LiquidGlass` bends and blurs your own content behind a rounded glass panel, with a light sheen on the edge.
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

## Theme tokens

Every color is a `UrbanUI.Color.*` key with a matching `UrbanUI.Brush.*` key, defined in the Dark, Light and High Contrast palettes and listed as constants on `UrbanUI.WPF.Themes.UrbanResourceKeys`. Use them with `DynamicResource` so your UI follows theme changes. These tokens are new in this release:

| Tokens | Used for |
|---|---|
| `Control.Subtle.Hover`, `Control.Subtle.Pressed` | Hover and pressed fills of transparent buttons, menu items and other subtle controls |
| `Status.{Success,Warning,Danger,Info}.Background.Hover` and `.Pressed` | Hover and pressed fills of the status button appearances |
| `Appearance.{Light,Dark}.Background`, `.Background.Hover`, `.Background.Pressed`, `.Foreground` | The `Light` and `Dark` button appearances, which look the same in every theme |
| `Avatar.Foreground` | Initials and the person icon on `Avatar` |
| `Shadow` | Drop shadows of popups and dialogs |
| `Glass.Tint`, `Glass.Stroke` | `LiquidGlass` tint and rim |
| `UrbanUI.Size.Icon.Small`, `.Medium`, `.Large` (16, 20, 24) | Icon sizes |
| `UrbanUI.CornerRadius.Glass` (16) | `LiquidGlass` corners |

`ButtonAppearance` colors now come from these tokens: `Primary` uses the accent, `Secondary` and `Transparent` use the subtle fills, and `Success`, `Warning`, `Danger` and `Information` are tonal (a status background with status text).

## Glass window

`UrbanWindow` draws the window over a backdrop material when `Backdrop` is set. See [docs/glass.md](docs/glass.md) for the full guide.

| Property | Type | Default | Description |
|---|---|---|---|
| `Backdrop` | `WindowBackdropType` | `None` | Requested material |
| `BackdropTint` | `Brush` | `null` | Tint drawn over an active material. `null` uses `Background`. Ignored while the window is solid |
| `BackdropTintOpacity` | `double` | `NaN` | Opacity of the tint over the backdrop. `NaN` picks a value that suits the material |
| `ActualBackdrop` | `WindowBackdropType` | `None` | Material in effect after fallback (read-only, known once the window handle exists) |
| `ActualBackdropTint` | `Brush` | `Background` | Tint in effect: `BackdropTint` while a material is active, otherwise `Background` (read-only) |
| `ActualBackdropTintOpacity` | `double` | `1.0` | Tint opacity in effect (read-only) |
| `IsBackdropActive` | `bool` | `false` | Whether a material is showing (read-only) |
| `CornerPreference` | `WindowCornerPreference` | `Default` | Window corners (Windows 11) |
| `TitleBarContent` | `object` | `null` | Custom content in the title bar |

`WindowBackdropType` values:

| Value | Meaning |
|---|---|
| `Auto` | Mica on Windows 11, solid elsewhere |
| `None` | Solid `Background` (default) |
| `Mica` | Wallpaper-tinted material |
| `Acrylic` | See-through blurred glass (the system material on Windows 11 22H2 and later) |
| `Tabbed` | Mica Alt, for tabbed or title-bar-heavy layouts |
| `AcrylicBlur` | See-through acrylic blur with the tint set by the app. It stays on when the window is inactive, and a lighter blur shows while the window is moved or resized |
| `Blur` | A plain blur of what is behind the window, tinted by the app |
| `Transparent` | A clear see-through background with no blur, tinted by the app. The window still receives clicks everywhere |

`Acrylic` and `AcrylicBlur` look alike but work differently. `Acrylic` asks Windows for its system material on Windows 11 22H2 and later, so it follows the system look and turns flat when the window is inactive. `AcrylicBlur` is drawn by the window itself through the accent policy. It keeps the glass when the window is inactive and uses your `BackdropTint`. Acrylic is costly to redraw, so while you drag or resize an `AcrylicBlur` window it switches to the plain blur and back when you let go. The automatic tint opacities are 0.5 for `AcrylicBlur`, 0.6 for `Blur` and 0.3 for `Transparent`.

```xml
<urban:UrbanWindow x:Class="Contoso.MainWindow"
                   xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Title="Contoso" Width="1100" Height="700"
                   Background="#202020"
                   Backdrop="AcrylicBlur"
                   BackdropTint="#0B1A2E"
                   BackdropTintOpacity="0.4"
                   CornerPreference="Round">
    <Grid Margin="24">
        <TextBlock Text="Glass" Style="{DynamicResource UrbanUI.Text.Title}"/>
    </Grid>
</urban:UrbanWindow>
```

### Fallback matrix

The first matching row applies. "solid" means the window keeps its normal `Background`. "S n" is the Windows 11 system backdrop type n, "L" is the older Mica attribute, and "A n" is accent state n (2 transparent, 3 blur, 4 acrylic). "x > y" means x is tried first and y if x fails.

| Condition | `None` | `Auto` | `Mica` | `Tabbed` | `Acrylic` | `AcrylicBlur` | `Blur` | `Transparent` |
|---|---|---|---|---|---|---|---|---|
| High contrast, transparency effects off, or `AllowsTransparency=true` | solid | solid | solid | solid | solid | solid | solid | solid |
| Windows 11 22H2 or later (22621+) | solid | S2 > L | S2 > L | S4 > S2 > L | S3 > A3 | A4 (move: A3) > A3 | A3 | A2 |
| Windows 11 21H2 (22000-22620) | solid | L | L | L | A3 | A4 (move: A3) > A3 | A3 | A2 |
| Windows 10 2004-21H2 (19041-21999) | solid | solid | solid | solid | A3 | A4 (move: A3) > A3 | A3 | A2 |
| Windows 10 1809-1909 (17763-19040) | solid | solid | solid | solid | A3 | A4 (move: A3) > A3 | A3 | A2 |
| Windows 10 1803 (17134-17762) | solid | solid | solid | solid | A3 | A4 (move: A3) > A3 | A3 | A2 |
| Windows 10 1507-1709 (10240-17133) | solid | solid | solid | solid | A3 | A3 (reported as `Blur`) | A3 | A2 |
| Windows 7, 8, 8.1 (net462 only) | solid | solid | solid | solid | solid | solid | solid | solid |

Corners are honored on Windows 11 and square on Windows 10 and older. The system materials (Mica, Tabbed, and Acrylic on 22H2 and later) turn flat when the window is inactive. `AcrylicBlur`, `Blur` and `Transparent` stay glass. When `AcrylicBlur` falls back to the plain blur, `ActualBackdrop` reports `Blur`.

## Liquid glass

`LiquidGlass` is a content control that shows a blurred, edge-refracted view of another element of your app behind a rounded glass panel, with a light sheen on the bezel. It uses a `VisualBrush`, WPF's `BlurEffect` and a small precompiled `ps_2_0` pixel shader. It never reads the screen.

```xml
<Grid>
    <Grid x:Name="Scene">
        <Image Source="city.jpg" Stretch="UniformToFill"/>
    </Grid>
    <urban:LiquidGlass BackdropSource="{Binding ElementName=Scene}"
                       Width="320" Height="160" CornerRadius="32"
                       BlurRadius="14" RefractionDepth="12">
        <TextBlock Text="Liquid glass" Style="{DynamicResource UrbanUI.Text.Subtitle}"
                   HorizontalAlignment="Center" VerticalAlignment="Center"/>
    </urban:LiquidGlass>
</Grid>
```

| Property | Type | Default | Description |
|---|---|---|---|
| `BackdropSource` | `UIElement` | `null` | The element shown behind the glass |
| `BlurRadius` | `double` | `12` | Gaussian blur in DIPs, 0 to 64. 0 turns the blur off |
| `RefractionDepth` | `double` | `10` | How far the backdrop bends at the outer edge, in DIPs, 0 to 64 |
| `BezelWidth` | `double` | `16` | Width of the curved edge band, 0 to 128. 0 turns refraction off |
| `RimIntensity` | `double` | `0.6` | Strength of the edge sheen, 0 to 1 |
| `Tint` | `Brush` | `UrbanUI.Brush.Glass.Tint` | Color laid over the backdrop |
| `TintOpacity` | `double` | `1.0` | Opacity of the tint layer, 0 to 1 |
| `CornerRadius` | `CornerRadius` | `UrbanUI.CornerRadius.Glass` (16) | Shape of the glass, per corner |

`RefreshBackdrop()` re-reads the glass position when the glass or its source moved only through a `RenderTransform`.

The source must be a separate layer behind the glass, such as a sibling in the same `Grid` or the `ScrollViewer` under a glass header. It must not be the glass, an ancestor of it or a descendant of it, and it cannot be a native child window (`HwndHost`, WebView2). The glass steps back on its own: without the shader it is frosted (blur, tint and rim), with software rendering or without a valid source it is flat (tint and rim), and in high contrast or with transparency effects turned off it becomes an opaque theme surface. Put text on glass in `UrbanUI.Brush.Text.Primary`, the control's default foreground. See [docs/glass.md](docs/glass.md) for the details, the limits and the performance notes.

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
| `LiquidGlass` | Glass panel that blurs and bends your own content behind it (see [Liquid glass](#liquid-glass)) |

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

Press `Ctrl+Shift+F12` in the showcase (or pick "Export page renders" in the command palette) to save every page in Dark, Light and High Contrast as PNG files under `%LOCALAPPDATA%\UrbanUI.Showcase\renders\<date-time>`. The app renders its own pages; nothing else on the screen is read.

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
- Leave the Liquid Glass page idle and watch the GPU use in Task Manager. It should stay near idle apart from the skyline twinkle.

## Building and testing

```bash
dotnet build UrbanUI.sln
dotnet test tests\UrbanUI.WPF.Tests\UrbanUI.WPF.Tests.csproj
```

The tests never send input or read the screen. Window, visual and snapshot tests show their windows briefly while they run (not topmost, without taking focus) and close them again. Set `URBANUI_TESTS_HEADLESS=1` to run them without windows, for example on a build agent without a desktop. Pixels come only from `RenderTargetBitmap` of the tests' own visuals and are written to PNG files in the test results folder.

- **Visual audit.** `dotnet test tests\UrbanUI.WPF.Tests\UrbanUI.WPF.Tests.csproj --filter TestCategory=VisualAudit` renders every showcase page and the shell in Dark, Light and High Contrast and checks text and icon contrast (WCAG 4.5:1 for body text, 3:1 for large text and icons), icon sizes (at most 24 DIP) and clipped or truncated content. The renders go to the `renders` folder of the test results.
- **Golden images.** `GoldenImageTests` (same category) compare a set of pages and a controls gallery with the PNGs in `tests\UrbanUI.WPF.Tests\Visual\Baselines`. A render fails when more than 0.5 % of its pixels differ by more than 24 in any channel, and a diff image is written to the test results. After an intended visual change, run them once with `URBANUI_UPDATE_BASELINES=1` to rewrite the baselines (those runs report Inconclusive), look at the new PNGs and commit them.
- **Shader.** The LiquidGlass pixel shader is precompiled and committed (`src\UrbanUI.WPF\Controls\LiquidGlass\Shaders\LiquidGlass.ps`), so builds need no shader compiler. After editing `LiquidGlass.hlsl`, rebuild it with `dotnet run --project tools\ShaderBuild -- src\UrbanUI.WPF\Controls\LiquidGlass\Shaders\LiquidGlass.hlsl` (see [docs/glass.md](docs/glass.md)).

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

Visual references only, no code used: [FluentWpfChromes](https://github.com/vbobroff-app/FluentWpfChromes) (window acrylic and blur), [WPF-Liquid-Glass-Effect](https://github.com/dragosniamtu/WPF-Liquid-Glass-Effect) (refraction look).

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
