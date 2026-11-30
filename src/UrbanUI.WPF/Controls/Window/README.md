# Window

`UrbanWindow`: a custom-chrome window with its own title bar and caption buttons, Snap Layouts, per-monitor DPI, title bar content, rounded corners and see-through glass materials. The full guide is [docs/urbanwindow.md](../../../../docs/urbanwindow.md); it also holds the fallback matrix.

## Purpose and when to use it

Use `UrbanWindow` instead of `Window` for every top-level window of an UrbanUI app. It draws the title bar in the theme colors, hosts dialogs (`ContentDialog.ShowAsync`) out of the box, gives stock scroll viewers the thin UrbanUI scroll bars, and can show Mica, Acrylic, blur or clear glass behind your content with a solid fallback where Windows cannot show it.

## Namespace and minimal example

`UrbanWindow` lives in `UrbanUI.WPF.Controls`; `WindowBackdropType` and `WindowCornerPreference` live in `UrbanUI.WPF.Controls.Window`. Both are mapped to `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"`. Merge `ControlsDictionary` into your application resources first ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:UrbanWindow x:Class="Contoso.MainWindow"
                   xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Title="Contoso" Width="560" Height="340">
    <Grid Margin="24">
        <TextBlock Text="Hello from UrbanUI" Style="{DynamicResource UrbanUI.Text.Subtitle}"/>
    </Grid>
</urban:UrbanWindow>
```

<img src="../../../../docs/images/window-light.png" alt="UrbanWindow in the Light theme" width="560"> <img src="../../../../docs/images/window-dark.png" alt="UrbanWindow in the Dark theme" width="560">

The code-behind class derives from `UrbanWindow`:

```csharp
public partial class MainWindow : UrbanWindow
{
    public MainWindow()
    {
        InitializeComponent();
    }
}
```

## Scenarios

### Glass

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Title="Contoso" Width="1100" Height="700"
                   Backdrop="AcrylicBlur" BackdropTint="#0B1A2E" BackdropTintOpacity="0.4"
                   CornerPreference="Round"/>
```

Read `ActualBackdrop` to see what Windows accepted, and `IsBackdropActive` to know whether any material shows. [docs/urbanwindow.md](../../../../docs/urbanwindow.md) explains each material, the tint and the fallbacks.

### Content in the title bar

`TitleBarContent` sits between the title and the caption buttons. Empty parts of the title bar still drag the window.

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Title="Contoso">
    <urban:UrbanWindow.TitleBarContent>
        <urban:AutoSuggestBox Width="320" Height="30" PlaceholderText="Search" HorizontalAlignment="Center" VerticalAlignment="Center"/>
    </urban:UrbanWindow.TitleBarContent>
</urban:UrbanWindow>
```

### A shadow in your own color

Windows draws the same gray shadow for every window. `ShadowMode="Custom"` replaces it with one the window draws, for example a glow in the accent color. It costs the Windows 11 rounded corners and system border, so keep it for windows where the look matters.

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Title="Contoso" ShadowMode="Custom" ShadowBlurRadius="24" ShadowOpacity="0.45"
                   ShadowColor="{DynamicResource UrbanUI.Color.Accent}"
                   WindowBorderBrush="{DynamicResource UrbanUI.Brush.Accent}"/>
```

### Binding the material to settings

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Backdrop="{Binding Settings.Backdrop}"
                   BackdropTintOpacity="{Binding Settings.TintOpacity}"/>
```

```csharp
private void UseGlass(bool on)
{
    Backdrop = on ? WindowBackdropType.AcrylicBlur : WindowBackdropType.None;
    BackdropTintOpacity = double.NaN;
}
```

### Restyling

The window style is the implicit one for `UrbanWindow`, with the template `UrbanUI.WPF.WindowStyle`. A replacement template must keep the named parts (see below) and should bind `PART_BackdropTint` to `ActualBackdropTint` and `ActualBackdropTintOpacity`.

## UrbanWindow

A `System.Windows.Window` that implements the legacy `ITheme` interface (`SetThemeUI`, `GetTheme`).

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Backdrop` | `WindowBackdropType` | `None` | Requested material |
| `BackdropTint` | `Brush` | `null` | Tint drawn over an active material. Null uses `Background`. Ignored while the window is solid |
| `BackdropTintOpacity` | `double` | `NaN` | Opacity of the tint over the material. `NaN` picks a value for the material; other values are kept between 0 and 1 |
| `BackdropTintEnd` | `Brush` | `null` | Solid brush the tint fades to at the bottom right. The start is drawn at 60% of its alpha. `UrbanUI.Style.GlassWindow` sets it (see the [glass guide](../../../../docs/glass.md)) |
| `ActualBackdrop` | `WindowBackdropType` | `None` | Material in effect after the fallback (read-only, known once the window handle exists) |
| `ActualBackdropTint` | `Brush` | `Background` | Tint in effect: `BackdropTint` while a material is active, otherwise `Background` (read-only) |
| `ActualBackdropTintOpacity` | `double` | `1` | Tint opacity in effect (read-only) |
| `IsBackdropActive` | `bool` | `false` | Whether a material is showing (read-only) |
| `CornerPreference` | `WindowCornerPreference` | `Default` | Window corners on Windows 11 |
| `TitleBarContent` | `object` | `null` | Content in the title bar, between the title and the caption buttons |
| `UseModernScrollBars` | `bool` | `true` | Whether stock `ScrollViewer` and `ScrollBar` controls in the window use the thin UrbanUI scroll bars. Controls with a style of their own keep it |
| `TitleBarStyle` | `WindowTitleBarStyle` | `Standard` | Layout and input model of the title bar (see `WindowTitleBarStyle` below) |
| `TitleBarBackground` | `Brush` | `null` | Brush painted behind the title row. Null paints nothing. Hidden in high contrast |
| `TitleBarForeground` | `Brush` | `null` | Title and caption glyph brush. Null picks white or near-black text for contrast with `TitleBarBackground` or, in the immersive styles, `Background` |
| `TitleBarHeight` | `double` | `35` | Minimum height of the title row |
| `TitleBarInset` | `Thickness` | `0` | Margin content needs to stay clear of the title row: 0 in `Standard`, the title row height at the top otherwise (read-only) |
| `CaptionButtonsWidth` | `double` | `0` | Width of the visible caption buttons, 0 when they are hidden (read-only) |
| `WindowBorderBrush` | `Brush` | `null` | Window border color. Windows 11 draws it (a transparent brush hides the border); Windows 10, a window without its shadow, or a brush without a single color get a 1 px border drawn by the window. Null keeps the Windows border |
| `ShadowMode` | `WindowShadowMode` | `System` | Which shadow the window gets: the Windows one, none, or one it draws itself (see `WindowShadowMode` below) |
| `ShadowColor` | `Color` | `Black` | Color of the shadow the window draws in `Custom` mode. Its alpha scales `ShadowOpacity` |
| `ShadowBlurRadius` | `double` | `16` | How far, in DIPs, the `Custom` shadow fades out past the window edges, from 0 (no shadow) to 100 |
| `ShadowOpacity` | `double` | `0.3` | Opacity of the `Custom` shadow right at the window edge, kept between 0 and 1 |

The usual `Window` members (`Title`, `Icon`, `WindowState`, `ResizeMode`, `WindowStyle`) work as before; `WindowStyle="None"` hides the title bar, and `ResizeMode="CanResizeWithGrip"` shows the UrbanUI grip. Without an `Icon` of your own the window shows the UrbanUI mark, drawn from vector art, so it stays sharp at 125%, 150% and every other display scale.

### Methods

| Method | Description |
|---|---|
| `SetThemeUI(Theme theme, bool UpdateContentThemes = false)` | Applies a legacy theme to the window chrome |
| `GetTheme()` | Gets the legacy theme in use |

### Events

None of its own.

### Template parts

`PART_MainGridContainer`, `PART_BackdropTint`, `PART_TopBarGrid`, `PART_dragGrid`, `PART_windowIcon`, `PART_windowTitle`, `PART_TitleBarContent`, `PART_minimizeButton`, `PART_maximizeButton`, `PART_restoreButton`, `PART_closeButton`, `PART_ContentPresenter`, `PART_WindowResizeGrip`, `PART_DialogHost` (a `ContentDialogHost`), `PART_TitleBarBackground` (a `Border` behind the title row), `PART_CaptionButtons` (the `Panel` that holds the caption buttons) and `PART_WindowBorder` (the `Border` drawn when Windows cannot draw `WindowBorderBrush`). The title bar styles, colors and border need only the parts they use.

## WindowBackdropType

| Value | Description |
|---|---|
| `Auto` | Mica on Windows 11, solid elsewhere |
| `None` | Solid `Background` (the default) |
| `Mica` | Opaque material tinted by the wallpaper (Windows 11) |
| `Acrylic` | See-through blurred glass: the system material on Windows 11 22H2 and later, a plain blur before |
| `Tabbed` | Mica Alt, for tab and title-bar heavy layouts |
| `AcrylicBlur` | See-through acrylic drawn by the window with your tint. It stays glass while the window is inactive, and a lighter blur shows while you move or resize it |
| `Blur` | A plain blur of what is behind the window, tinted by the app |
| `Transparent` | A clear view of what is behind the window, tinted by the app. The window still gets every click |

## WindowCornerPreference

| Value | Description |
|---|---|
| `Default` | Let the system decide |
| `DoNotRound` | Square corners |
| `Round` | Fully rounded corners |
| `RoundSmall` | Slightly rounded corners |

Corners apply on Windows 11; Windows 10 windows stay square.

## WindowTitleBarStyle

| Value | Description |
|---|---|
| `Standard` | The title bar is a row of its own above the content (the default) |
| `Immersive` | Content and `Background` start at the top edge under a transparent title row. Only the icon, title, `TitleBarContent` and caption buttons are drawn over it. Empty title bar space moves the window; mark clickable content there with `WindowChrome.IsHitTestVisibleInChrome` |
| `Tabs` | Like `Immersive` with the icon, title and `TitleBarContent` hidden, for a `TabView` with `UrbanUI.Style.TitleBarTabView`. `UrbanUI.Style.TabbedWindow` sets it with a 40 px title row and Mica Alt |

## WindowShadowMode

| Value | Description |
|---|---|
| `System` | Windows draws its shadow (the default) |
| `None` | No shadow. Windows also stops drawing its border and, on Windows 11, its rounded corners, so `WindowBorderBrush` is drawn by the window. Ignored while Mica, Mica Alt or the system Acrylic shows |
| `Custom` | A soft shadow the window draws itself in `ShadowColor`, `ShadowBlurRadius` and `ShadowOpacity`, on Windows 10 and 11. It turns the Windows frame off as `None` does, so the corners are square, and it is ignored the same way while a system material shows. In high contrast the Windows shadow stays. Opt in only where the look is worth it; see [Border and shadow](../../../../docs/urbanwindow.md#border-and-shadow) |

## Theme tokens and restyling

The title bar and the frame follow the token theme: `UrbanUI.Brush.Surface.Window` (the default `Background`), `UrbanUI.Brush.Text.Primary`, `UrbanUI.Brush.Caption.CloseHover` and `UrbanUI.Brush.Caption.CloseForeground` (the close button), and the caption strings `UrbanUI.String.Minimize`, `.Maximize`, `.Restore` and `.Close`. A `Background` set on the window itself wins over the theme. See [docs/theming.md](../../../../docs/theming.md).

## Keyboard and accessibility

- Right-clicking the title bar opens the system menu at the pointer, and the Windows snap shortcuts (Win+Up, Win+Down, Win+Left, Win+Right) work as with a normal window.
- The caption buttons have accessible names from the string tokens and are not tab stops, so Tab goes straight into your content.
- In high contrast, or with transparency effects turned off, the window drops to a solid `Background`. In high contrast a `Custom` shadow also gives way to the Windows shadow and border.
- The windows that draw a `Custom` shadow never take focus or clicks and have no taskbar button or Alt+Tab entry.

## Obsolete aliases

None.

## Related controls

- [ContentDialog](../ContentDialog/README.md), [Snackbar](../Snackbar/README.md) and [ScrollBar](../ScrollBar/README.md).
- [LiquidGlass](../LiquidGlass/README.md) for glass inside the window.
- [Settings](../Settings/README.md) for `ControlsDictionary`.
