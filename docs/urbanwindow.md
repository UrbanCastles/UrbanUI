# UrbanWindow

`UrbanWindow` replaces `Window` in an UrbanUI app. It draws its own title bar and caption buttons in the theme colors, keeps Snap Layouts and the system menu, handles several monitors with different DPI, hosts dialogs, and can show the desktop through the window as Mica, Acrylic, blur or clear glass. This guide covers each of those; the member tables are in the [Window README](../src/UrbanUI.WPF/Controls/Window/README.md).

## A first window

```xml
<urban:UrbanWindow x:Class="Contoso.MainWindow"
                   xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Title="Contoso" Width="1100" Height="700">
    <Grid Margin="24">
        <TextBlock Text="Hello" Style="{DynamicResource UrbanUI.Text.Title}"/>
    </Grid>
</urban:UrbanWindow>
```

The code-behind class derives from `UrbanWindow` instead of `Window`. `ControlsDictionary` must be merged into the application resources ([getting-started.md](getting-started.md)).

## Title bar

The title bar shows the icon, the title and the minimize, maximize or restore, and close buttons. Dragging it moves the window, double-clicking maximizes, dragging a maximized window restores it under the pointer, and right-clicking opens the system menu at the pointer. Hovering the maximize button shows Snap Layouts on Windows 11.

Without an `Icon` of your own the window shows the UrbanUI mark, a green tile with a bold "U". It is vector art, so the title bar draws it at the monitor's DPI and it stays sharp at 125% and 150%, and the taskbar and Alt+Tab get icons rendered from it at the sizes Windows asks for. `Themes/default_icon.ico` in the library holds the same mark at 16 to 256 px.

`TitleBarContent` places your own content between the title and the caption buttons, for example a search box. Empty parts still drag the window, and the content gets the mouse as usual.

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Title="Contoso">
    <urban:UrbanWindow.TitleBarContent>
        <Grid>
            <urban:AutoSuggestBox Width="360" Height="30" PlaceholderText="Search  Ctrl+K"
                                  HorizontalAlignment="Center" VerticalAlignment="Center"/>
            <urban:Button ButtonAppearance="Transparent" IconPath="{x:Static urban:UrbanIcons.Moon}"
                          HorizontalAlignment="Right" Width="32" Height="28" ToolTip="Switch theme"
                          AutomationProperties.Name="Switch theme"/>
        </Grid>
    </urban:UrbanWindow.TitleBarContent>
</urban:UrbanWindow>
```

`TitleBarBackground` paints a brush behind the title row, for example a header color or gradient that matches your content. The title and the caption buttons then pick white or near-black for contrast with it; set `TitleBarForeground` to choose the color yourself. `TitleBarHeight` sets the minimum height of the title row (35 by default). A window `Background` already runs under the title bar, so a gradient set there needs no title bar color of its own. In high contrast the theme colors win.

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Title="Contoso" TitleBarHeight="40" TitleBarBackground="{DynamicResource UrbanUI.Brush.Accent}"/>
```

`WindowStyle="None"` hides the title bar. `ResizeMode="CanResizeWithGrip"` shows the UrbanUI resize grip. The caption buttons have accessible names from the `UrbanUI.String.Minimize`, `.Maximize`, `.Restore` and `.Close` tokens and are not tab stops.

## Title bar styles

`TitleBarStyle` decides how the title bar is laid out:

| Style | What you get |
|---|---|
| `Standard` | The title bar is a row of its own above the content. This is the default |
| `Immersive` | The content and the background start at the top edge. The title row is transparent, so only the icon, the title, `TitleBarContent` and the caption buttons are drawn over your content |
| `Tabs` | Like `Immersive`, with the icon, the title and `TitleBarContent` hidden, so a tab strip can sit next to the caption buttons |

### Immersive with glass

The immersive styles work with any backdrop, including `AcrylicBlur` and the `GlassWindow` preset. The transparent title row floats over the see-through glass, so the desktop shows through where content is translucent and behind the title row. Combine `TitleBarStyle="Immersive"` with `Style="{DynamicResource UrbanUI.Style.GlassWindow}"` and `Backdrop="AcrylicBlur"` for a full-bleed glass window with a transparent title bar.

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   x:Name="Root"
                   Title="Immersive Glass" TitleBarStyle="Immersive"
                   Style="{DynamicResource UrbanUI.Style.GlassWindow}"
                   Backdrop="AcrylicBlur">
    <Grid Margin="{Binding TitleBarInset, ElementName=Root}">
        <TextBlock Text="Content below the transparent title row, over the glass"/>
    </Grid>
</urban:UrbanWindow>
```

Use `UrbanUI.Brush.Surface.Pane` for panels that should let the blur show through; it is transparent in the Glass palette. The Window Styles page in the Showcase has an immersive glass sample.

### Content under the title bar

In `Immersive` and `Tabs`, Windows itself moves the window from the title row: empty space there drags, double-click maximizes and restores, the window snaps, and right-click opens the system menu. Your content in that row counts as empty space unless you mark it with `WindowChrome.IsHitTestVisibleInChrome="True"`; marked elements and everything inside them get the mouse as usual. `TitleBarContent` and the caption buttons are always clickable, and the 8 px resize border at the top edge still resizes.

Bind `TitleBarInset` as a margin for content that should start below the title row, and use `CaptionButtonsWidth` to keep content in the row clear of the caption buttons. The caption buttons pick a readable color from `TitleBarBackground` or from a solid or gradient `Background`. Over an image, a visual brush or a material they keep the theme colors, so set `TitleBarForeground` when your own art sits under them.

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   xmlns:shell="clr-namespace:System.Windows.Shell;assembly=PresentationFramework"
                   x:Name="Root" Title="Field Map" TitleBarStyle="Immersive">
    <urban:UrbanWindow.Background>
        <LinearGradientBrush>
            <GradientStop Color="#0E3B43" Offset="0"/>
            <GradientStop Color="#05080A" Offset="1"/>
        </LinearGradientBrush>
    </urban:UrbanWindow.Background>
    <Grid>
        <Grid Margin="{Binding TitleBarInset, ElementName=Root}"/>
        <urban:Button Content="Share" HorizontalAlignment="Right" VerticalAlignment="Top" Margin="0,4,150,0"
                      shell:WindowChrome.IsHitTestVisibleInChrome="True"/>
    </Grid>
</urban:UrbanWindow>
```

### Tabs in the title bar

Give the window `UrbanUI.Style.TabbedWindow` (`TitleBarStyle="Tabs"`, a 40 px title row and the Mica Alt backdrop, `Tabbed`) and the `TabView` `UrbanUI.Style.TitleBarTabView`. The tabs, their close buttons, the add button and the strip header and footer are clickable; empty strip space and the gap above the tabs move the window. Tabs share the strip between 240 and 72 px; when even 72 px tabs don't fit, the strip scrolls with the mouse wheel and keeps the selected tab in view. Bind the `TabView` commands to keys on the window so they work wherever focus is. With `CanReorderTabs="True"` on the `TabView` the user can drag a tab to a new place in the strip; tabs never leave the window. The [TabView README](../src/UrbanUI.WPF/Controls/TabView/README.md#reordering-tabs) shows how to move bound items.

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Style="{DynamicResource UrbanUI.Style.TabbedWindow}">
    <urban:UrbanWindow.InputBindings>
        <KeyBinding Gesture="Ctrl+T" Command="{x:Static urban:TabView.AddTabCommand}" CommandTarget="{Binding ElementName=Tabs}"/>
        <KeyBinding Gesture="Ctrl+W" Command="{x:Static urban:TabView.CloseTabCommand}" CommandTarget="{Binding ElementName=Tabs}"/>
        <KeyBinding Gesture="Ctrl+Tab" Command="{x:Static urban:TabView.SelectNextTabCommand}" CommandTarget="{Binding ElementName=Tabs}"/>
        <KeyBinding Gesture="Ctrl+Shift+Tab" Command="{x:Static urban:TabView.SelectPreviousTabCommand}" CommandTarget="{Binding ElementName=Tabs}"/>
    </urban:UrbanWindow.InputBindings>
    <urban:TabView x:Name="Tabs" Style="{DynamicResource UrbanUI.Style.TitleBarTabView}" ItemsSource="{Binding Tabs}"/>
</urban:UrbanWindow>
```

## Window materials
Set `Backdrop` to let the desktop and the windows behind your app show through.

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Title="Contoso" Width="1100" Height="700"
                   Backdrop="AcrylicBlur"/>
```

| Material | Look | When the window is inactive | Needs |
|---|---|---|---|
| `None` | The solid `Background` (the default) | No change | Any Windows |
| `Auto` | Mica where Windows supports it, solid elsewhere | Mica turns flat | Windows 11 for Mica |
| `Mica` | Opaque material tinted by the wallpaper | Turns flat | Windows 11 |
| `Tabbed` | Mica Alt, a stronger wallpaper tint for tab and title-bar heavy layouts | Turns flat | Windows 11 22H2 (Mica on 21H2) |
| `Acrylic` | Blurred see-through glass. The system material on Windows 11 22H2 and later, a plain blur before that | The system material turns flat; the blur stays | Windows 10 |
| `AcrylicBlur` | Blurred see-through glass with the acrylic noise texture, drawn by the window itself. A lighter blur shows while you move or resize the window | Stays glass | Windows 10 1803 (a plain blur on older Windows 10) |
| `Blur` | A plain blur of what is behind the window, no noise | Stays glass | Windows 10 |
| `Transparent` | A clear view of what is behind the window, no blur | Stays glass | Windows 10 |

`Acrylic` and `AcrylicBlur` look alike but come from different places. `Acrylic` asks Windows for its system material, so it follows the system look and goes flat when the window loses focus. `AcrylicBlur` uses the window's own accent policy: it keeps the glass when the window is inactive and lets you pick the tint color. Pick `Acrylic` to match other Windows 11 apps, and `AcrylicBlur` for glass all the time.

The system materials (`Mica`, `Tabbed`, and `Acrylic` on Windows 11 22H2 and later) are drawn by Windows as the window frame, so `UrbanWindow` extends the frame over the whole window. The accent materials (`AcrylicBlur`, `Blur`, `Transparent`, and `Acrylic` before 22H2) are drawn behind the window. The frame is opaque on Windows 10 and 11, so for these materials `UrbanWindow` keeps the frame to a one-pixel strip at the bottom edge and asks Windows to use the alpha of the window's own pixels. The window keeps its normal style: the title bar, caption buttons, Snap Layouts, resizing and the system menu work as before, and you need neither `AllowsTransparency` nor `WindowStyle="None"`. Content that paints an opaque background still covers the glass, for example the navigation pane in the Dark and Light themes.

`Transparent` only changes how the window looks. The window still gets every click, including over the see-through areas.

Read `ActualBackdrop` to see what is in effect after a fallback, and `IsBackdropActive` to know whether any material is showing. Both are known once the window handle exists, so read them in `SourceInitialized` or later.

```csharp
private void OnSourceInitialized(object sender, EventArgs e)
{
    var window = (UrbanWindow)sender;
    StatusText.Text = window.IsBackdropActive ? window.ActualBackdrop + " is showing" : "Solid background";
}
```

## Tint

The window draws a tint layer between the material and your content.

| Property | Type | Default | Meaning |
|---|---|---|---|
| `BackdropTint` | `Brush` | `null` | Tint over an active material. `null` uses `Background` |
| `BackdropTintOpacity` | `double` | `NaN` | Opacity of the tint. `NaN` picks a value for the material |
| `ActualBackdropTint` | `Brush` | read-only | `BackdropTint` while a material is active, otherwise `Background` |
| `ActualBackdropTintOpacity` | `double` | read-only | The opacity in effect |

The automatic opacities are 0.5 for `AcrylicBlur`, 0.6 for `Blur` (and for `Acrylic` when it falls back to a blur) and 0.3 for `Transparent`. System materials such as Mica carry their own tint, so their automatic opacity is 0.

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Backdrop="AcrylicBlur" BackdropTint="#0B1A2E" BackdropTintOpacity="0.4"/>
```

`BackdropTint` is separate from `Background` on purpose. When the material cannot be shown (high contrast, transparency effects off, an old Windows), the window goes back to its normal `Background`, not to the tint color.

A low tint is more see-through and less readable. Below about 0.4, text can be hard to read when a bright window sits behind yours. Keep the automatic tint for content-heavy windows and lower it only for small, decorative ones. Put text in `UrbanUI.Brush.Text.Primary`.

If you replace the template, bind `PART_BackdropTint` to `ActualBackdropTint` and `ActualBackdropTintOpacity`. Templates that bind `Background` keep working but ignore `BackdropTint`.

## Corners

`CornerPreference` asks Windows 11 for `Round`, `RoundSmall` or square (`DoNotRound`) corners; `Default` lets the system decide. Windows 10 windows stay square.

## Border and shadow

`WindowBorderBrush` colors the window border. Who draws it depends on the system:

- On Windows 11 Windows draws it in the brush's color. A transparent brush hides the border.
- On Windows 10, with the shadow turned off, for a brush without a single color (an image or visual brush), or when Windows refuses the color, the window draws a 1 px border itself. It hides while the window is maximized.
- Null keeps the border Windows draws, which follows the accent color when "Show accent color on title bars and window borders" is on. In high contrast the system border always wins.

`WindowBorderBrush="{DynamicResource UrbanUI.Brush.Accent}"` follows the UrbanUI accent and updates when the theme or the accent changes. A brush changed in place is not tracked; set a new brush instead.

`ShadowMode="None"` turns off the shadow Windows draws around the window. Windows then also stops drawing its border and, on Windows 11, its rounded corners, so the corners turn square and `WindowBorderBrush` is drawn by the window. Mica, Mica Alt and the system Acrylic are drawn by Windows together with the shadow, so the shadow stays while one of them shows.

### Custom shadow

Windows has no setting for the color, size or offset of its shadow. `ShadowMode="Custom"` turns the Windows shadow off and has the window draw its own: a soft shadow on all four sides in `ShadowColor`, fading out over `ShadowBlurRadius` DIPs (16 by default), with `ShadowOpacity` (0.3 by default) right at the window edge. The color's own alpha scales the opacity, so `ShadowColor="{DynamicResource UrbanUI.Color.Accent}"` gives a glow that follows the accent.

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Title="Contoso" ShadowMode="Custom" ShadowBlurRadius="24" ShadowOpacity="0.45"
                   ShadowColor="{DynamicResource UrbanUI.Color.Accent}"/>
```

Owned windows always sit above their owner, so the shadow cannot be one window behind yours. The window puts four thin windows around its edges instead. They are layered and click-through, never take focus, have no taskbar button or Alt+Tab entry, and are destroyed with the window. They follow it from inside its own move and size messages, so they are in place before Windows shows the new position; a move only repositions them and a resize redraws them. They hide while the window is minimized, maximized or hidden, and they are redrawn for the DPI of the monitor the window is on.

`Custom` is opt-in, and `System` stays the default, for these reasons:

- It turns the Windows frame off as `None` does, so on Windows 11 the corners are square and `WindowBorderBrush` is drawn by the window.
- Like `None`, it is ignored while Mica, Mica Alt or the system Acrylic shows. `AcrylicBlur`, `Blur` and `Transparent` work with it.
- In high contrast the Windows shadow and border come back.
- Windows animates minimize and restore, while the shadow appears at once when the window is restored.
- The tests prove that the edges are in place when each move returns, but how smooth a fast drag looks can only be judged by eye.

## Fallback matrix
This is the only copy of the matrix; other docs link here. The first matching row applies. "solid" means the window keeps its normal `Background`. "S n" is the Windows 11 system backdrop type n, "L" is the older Mica attribute, and "A n" is accent state n (2 transparent, 3 blur, 4 acrylic). "x > y" means x is tried first and y if x fails.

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

When `AcrylicBlur` falls back to the plain blur, `ActualBackdrop` reports `Blur`. The window follows changes to high contrast and the transparency setting while it runs.

## Moving and resizing

Acrylic blur is expensive to redraw. With `AcrylicBlur`, Windows would recompute it for every frame of a drag, and on many Windows 10 and 11 builds the window then lags behind the mouse. `UrbanWindow` switches to the lighter plain blur when a move or resize starts (`WM_ENTERSIZEMOVE`) and back to acrylic when it ends (`WM_EXITSIZEMOVE`). The tint is drawn by WPF and stays the same, so the only visible change is the noise texture fading out while you drag. No timers are involved.

Dragging by the title bar, drag-to-restore and resizing from the edges all use the switch. Snapping with the keyboard and the maximize button change the window once and do not need it.

In the `Immersive` and `Tabs` title bar styles Windows moves the window itself, so dragging, snapping and drag-to-restore also work with touch and pen.

A `Custom` shadow is moved from the window's own move messages, so it keeps up with drags, snaps and keyboard moves without a timer.

Resizing pays one more cost that this does not remove: WPF redraws the window frame on every `WM_SIZE`, so a large window with heavy content can still feel slower to resize than to move.

## Monitors and DPI

Each window reads its own DPI and follows it when it moves between monitors. A maximized window fills the work area of its monitor without covering the taskbar, and hit testing of the edges works on mixed-DPI setups. The default icon and a `Custom` shadow are drawn again for the new DPI.

## Dialogs, snackbars and scroll bars

- Every `UrbanWindow` contains a `ContentDialogHost` (`PART_DialogHost`), so `ContentDialog.ShowAsync()` works without extra markup. See [ContentDialog](../src/UrbanUI.WPF/Controls/ContentDialog/README.md).
- Add a `SnackbarHost` over your content for snackbars. See [Snackbar](../src/UrbanUI.WPF/Controls/Snackbar/README.md).
- `UseModernScrollBars` (default `true`) gives stock `ScrollViewer` and `ScrollBar` controls in the window the thin UrbanUI bars. Set it to `False` to keep the stock bars. See [ScrollBar](../src/UrbanUI.WPF/Controls/ScrollBar/README.md).

## Theme

The window follows the token theme: its default `Background` is `UrbanUI.Brush.Surface.Window`, the title and caption glyphs use `UrbanUI.Brush.Text.Primary`, and the close button turns `UrbanUI.Brush.Caption.CloseHover` under the pointer. A `Background` set on the window itself wins over the theme. The window follows `ThemeManager.ApplyTheme(...)` while it is open, with no flag to set. See [theming.md](theming.md).

## Related guides

- [glass.md](glass.md) for `LiquidGlass`, glass inside the window.
- [theming.md](theming.md) for the tokens and `ThemeManager`.
- [migration-0.8.md](migration-0.8.md) for what changed since 0.8.
