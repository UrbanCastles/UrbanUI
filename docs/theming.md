# Theming

UrbanUI themes are built from tokens: named colors, brushes, sizes and durations that every control template reads with `DynamicResource`. Switching the theme swaps the palette behind those names, so the whole UI changes at once without restyling anything.

## Modes and accent

`ControlsDictionary` (merged in App.xaml, see [getting-started.md](getting-started.md)) sets the starting point. `ThemeManager` in `UrbanUI.WPF.Themes` changes it at run time:

```csharp
ThemeManager.ApplyTheme(UrbanThemeMode.Light);
ThemeManager.ApplyTheme(UrbanThemeMode.Dark, Colors.DeepSkyBlue);
ThemeManager.SetAccent(Colors.OrangeRed);
ThemeManager.ApplyTheme(UrbanThemeMode.System);
```

| Mode | Palette |
|---|---|
| `Dark` | The dark palette (the default) |
| `Light` | The light palette |
| `HighContrast` | Colors from the Windows high contrast theme (`SystemColors`) |
| `System` | Follows the Windows app mode and high contrast setting, and keeps following them while the app runs |

The accent is one color. UrbanUI derives the hover, pressed, subtle and text shades from it, and checks the text shade against the window surface so accent-colored text stays readable. In High Contrast the accent is the system highlight color.

| Member | Description |
|---|---|
| `ThemeManager.ApplyTheme(mode)` / `ApplyTheme(mode, accent)` | Applies a mode, and optionally an accent |
| `ThemeManager.SetAccent(accent)` | Changes the accent and keeps the mode |
| `ThemeManager.Mode` | The mode requested last |
| `ThemeManager.ActualMode` | The mode in effect: `Dark`, `Light` or `HighContrast`, never `System` |
| `ThemeManager.Accent` | The accent in effect |
| `ThemeManager.ThemeChanged` | Raised once after each change, with `Mode`, `ActualMode` and `Accent` |
| `ThemeManager.AnimationsEnabled` | Whether controls animate. Defaults to the Windows animation setting |
| `ThemeManager.SyncLegacyControls` | Same as `ControlsDictionary.SyncLegacyControls` |

```csharp
private void WatchTheme()
{
    ThemeManager.ThemeChanged += (sender, e) => Trace.WriteLine("Theme: " + e.ActualMode + ", accent " + e.Accent);
}
```

All `ThemeManager` members must be called on the UI thread, after a `ControlsDictionary` is merged.

## Tokens

Every key starts with `UrbanUI.` and is listed as a constant on `UrbanResourceKeys`, so code can use `UrbanResourceKeys.TextPrimaryBrush` instead of a string. Colors come in pairs: `UrbanUI.Color.X` (a `Color`) and `UrbanUI.Brush.X` (a `SolidColorBrush`).

| Group | Examples | Used for |
|---|---|---|
| `Surface.*` | `Surface.Window`, `.Pane`, `.Layer`, `.LayerAlt`, `.Overlay`, `.Smoke` | Window, side pane, cards, popups, dimming |
| `Text.*` | `Text.Primary`, `.Secondary`, `.Disabled` | Text and icons |
| `Accent.*` | `Accent`, `.Hover`, `.Pressed`, `.Foreground`, `.Subtle`, `.Text` | Primary buttons, selection, accent-colored text |
| `Control.*` | `Control.Fill` with `.Hover`, `.Pressed`, `.Disabled`; `Control.Stroke`, `.StrokeStrong`; `Control.Subtle.Hover`, `.Pressed` | Inputs and subtle buttons |
| `Status.*` | `Status.Success`, `.Warning`, `.Danger`, `.Info`, each with `.Background`, `.Background.Hover`, `.Background.Pressed` and `.Foreground` | InfoBar, Badge, status buttons |
| `Appearance.*` | `Appearance.Light.*`, `Appearance.Dark.*` | The `Light` and `Dark` button appearances |
| `Glass.*` | `Glass.Tint`, `Glass.Stroke` | `LiquidGlass` |
| `Code.*` | `Code.Background`, `.Foreground`, `.LineNumber`, `.Selection`, `.Element`, `.Attribute`, `.String`, `.MarkupExtension`, `.Property`, `.Keyword`, `.Number`, `.Operator`, `.Type`, `.Entity`, `.Comment`, `.Punctuation` | `CodeBlock` syntax colors |
| `ScrollBar.*` | `ScrollBar.Thumb`, `.Thumb.Hover`, `.Thumb.Pressed`, `.Track` | Scroll bars |
| Others | `Divider`, `Focus.Stroke`, `Shadow`, `Caption.CloseHover`, `Caption.CloseForeground`, `Avatar.0` to `Avatar.7`, `Avatar.Foreground`, `Skeleton.Base`, `Skeleton.Highlight` | Lines, focus ring, shadows, caption buttons, avatars, placeholders |
| Sizes | `UrbanUI.Size.ControlHeight` (32), `UrbanUI.Size.Icon.Small`, `.Medium`, `.Large` (16, 20, 24), `UrbanUI.Size.ScrollBar.*` | Control and icon sizes |
| Corner radii | `UrbanUI.CornerRadius.Small`, `.Control`, `.Overlay`, `.Glass`, `.ScrollBar` (2, 4, 8, 16, 3) | Corners |
| Type | `UrbanUI.FontFamily.Text`, `.Display`; `UrbanUI.FontSize.Caption`, `.Body`, `.Subtitle`, `.Title`, `.TitleLarge`, `.Display` | Fonts |
| Motion | `UrbanUI.Duration.Fast`, `.Normal`, `.Slow`, `UrbanUI.Duration.ScrollBar.Expand`, `.Collapse` | Animations |
| Strings | `UrbanUI.String.On`, `.Off`, `.Close`, `.Search`, `.NoResults` and others | Built-in texts, ready for localization |
| Text styles | `UrbanUI.Text.Caption`, `.Body`, `.BodyStrong`, `.Subtitle`, `.Title`, `.TitleLarge`, `.Display` | `TextBlock` styles |

Use them in your own XAML with `DynamicResource`, so your UI follows theme changes too:

```xml
<Border Background="{DynamicResource UrbanUI.Brush.Surface.Layer}"
        BorderBrush="{DynamicResource UrbanUI.Brush.Control.Stroke}" BorderThickness="1"
        CornerRadius="{DynamicResource UrbanUI.CornerRadius.Control}" Padding="16">
    <TextBlock Text="Card title" Style="{DynamicResource UrbanUI.Text.BodyStrong}"/>
</Border>
```

```csharp
private void MarkAsWarning(Border border)
{
    border.SetResourceReference(Border.BackgroundProperty, UrbanResourceKeys.StatusWarningBackgroundBrush);
}
```

## Custom themes

### Override a few tokens

A key defined in your own resources wins over the one in `ControlsDictionary`. Define it in `Application.Resources`, after the merged dictionaries, to change every control that uses it:

```xml
<Application xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:urban="https://github.com/UrbanCastles/UrbanUI">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <urban:ControlsDictionary Theme="Dark" Accent="#0067C0"/>
            </ResourceDictionary.MergedDictionaries>
            <CornerRadius x:Key="UrbanUI.CornerRadius.Control">6</CornerRadius>
            <FontFamily x:Key="UrbanUI.FontFamily.Text">Inter, Segoe UI</FontFamily>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

A color override applies in every mode. Keep a token's pair together: when you change `UrbanUI.Brush.X`, change `UrbanUI.Color.X` too, because some controls read the color.

### Per-mode brand colors

For colors that differ between Dark and Light, keep one dictionary per mode and swap it on `ThemeChanged`:

```csharp
public static class BrandTheme
{
    private static ResourceDictionary _current;

    public static void Attach()
    {
        ThemeManager.ThemeChanged += (sender, e) => Apply(e.ActualMode);
        Apply(ThemeManager.ActualMode);
    }

    private static void Apply(UrbanThemeMode mode)
    {
        Collection<ResourceDictionary> merged = Application.Current.Resources.MergedDictionaries;
        if (_current != null)
        {
            merged.Remove(_current);
        }
        _current = mode == UrbanThemeMode.HighContrast ? new ResourceDictionary() : new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/Contoso;component/Themes/Brand." + mode + ".xaml", UriKind.Absolute)
        };
        merged.Add(_current);
    }
}
```

Leave High Contrast alone, as above: its palette comes from the user's system colors and must not be overridden.

Check the contrast of your colors: body text needs 4.5:1 against its surface, large text, icons and control outlines 3:1.

## Theme files
A theme file lets users and apps add themes at runtime without recompiling. It is a small JSON file with a base mode, an optional accent and optional token overrides. UrbanUI maps it onto the same tokens as the sections above, so it covers every control. A theme file is data only. It is read as JSON and never loaded as XAML, so it is safe to accept from users.
```json
{
  "format": 1,
  "key": "midnight",
  "name": "Midnight",
  "details": "Deep blue",
  "base": "Dark",
  "accent": "#7AA2FF",
  "tokens": {
    "Surface.Window": "#0F1424",
    "Text.Primary": "#F2F4FF"
  }
}
```
| Property | Meaning |
|---|---|
| `format` | Optional. The file format version. It is `1`. |
| `key` | Required. 1 to 64 letters, digits, dots, dashes or underscores. Keys are compared ignoring case. |
| `name`, `details` | Optional text for pickers, up to 200 characters each. `name` defaults to the key. |
| `base` | Required. `Dark`, `Light` or `Glass`. `HighContrast` and `System` are rejected: High Contrast comes from the Windows colors and is never overridden. |
| `accent` | Optional hex color. Without it the current accent stays. The alpha channel is forced to 255, as for `SetAccent`. |
| `tokens` | Optional. A token name is the resource key without the `UrbanUI.Color.` prefix, for example `Surface.Window` for `UrbanUI.Color.Surface.Window`. Each value is a hex color: `#RGB`, `#RRGGBB` or `#AARRGGBB`. A name that is not an UrbanUI color is skipped with a trace warning, so a file written for a newer UrbanUI still loads. |
A token writes both `UrbanUI.Color.X` and `UrbanUI.Brush.X`, so controls that read either one follow. Token overrides land after the generated accent family, so `Accent.Hover` and the other accent tokens can be overridden too. A file is limited to 256 KB, 32 levels of nesting and 200 tokens. A file that breaks a rule is rejected as a whole and the others still load.
```csharp
private void ApplyThemeFromFile(string path)
{
    if (ThemeDefinition.TryLoad(path, out ThemeDefinition definition, out string error))
    {
        ThemeManager.RegisterTheme(definition);
        ThemeManager.ApplyTheme(definition);
    }
    else
    {
        Trace.WriteLine("Theme file rejected: " + error);
    }
}
```
`ThemeManager` keeps the list a theme picker needs:
- `ThemeManager.AvailableThemes` lists the built-in Dark, Light and Glass themes, then the registered ones.
- `ThemeManager.RegisterTheme(definition)` adds a theme, replacing one with the same key. `UnregisterTheme(key)` removes it.
- `ThemeManager.LoadThemesFromDirectory(folder)` registers every `*.json` file in a folder, for example a per-user themes folder, and returns the ones it loaded. A file that cannot be read or is invalid is skipped with a warning.
- `ThemeManager.CurrentDefinition` is the applied definition, or `null` after a plain `ApplyTheme(mode)`, `SetAccent` or `ApplyLegacyTheme`. `ThemeChangedEventArgs.Definition` carries the same value.
- `definition.ToJson()` writes a definition back out, and `ThemeDefinition.Parse` and `TryParse` read JSON text.
To remember the user's choice, store the theme `Key` in your own settings and apply the matching entry of `AvailableThemes` at start-up. In the showcase, the Theme Files page shows cards built from `AvailableThemes`.
In code you write yourself, merge a `ResourceDictionary` after `ControlsDictionary` as described under [Override a few tokens](#override-a-few-tokens). A theme file is the runtime equivalent for themes that come from users.
## Deprecated: legacy themes and `ThemesTool`
The original UrbanUI controls (`Card`, `Jumbotron`, `Menu`, `MenuItem`, `SideBarMenuItem`, `CollapsibleStackPane` (deprecated, use `Expander`), `UrbanWindow`'s chrome) predate tokens. They take a `Theme` object through the `ITheme` interface (`SetThemeUI(theme, updateContentThemes)` and `GetTheme()`). Two bridges connect it to the token theme and stay supported. Reading `Theme` objects from a JSON file with `ThemesTool` is deprecated and is removed in 1.0. Use [theme files](#theme-files) instead; [migration-0.10.md](migration-0.10.md) shows how to convert a JSON theme.
### From tokens to the legacy controls
`SyncLegacyControls="True"` on `ControlsDictionary` (or `ThemeManager.SyncLegacyControls = true`) builds a `Theme` from the current palette after every change and pushes it to every open window through the inherited `ThemeManager.Theme` attached property. The original controls then match the new ones. `ThemeManager.CreateLegacyTheme()` builds the same object on demand, and `ThemeManager.SetTheme(element, theme)` applies one to a part of the tree.
### From a legacy theme to the tokens
`ThemeManager.ApplyLegacyTheme(theme)` maps a `Theme` onto the token palette: the mode comes from `IsDarkTheme`, the accent from `MenuFocusMarkerColor`, and the brushes from the table below. New and original controls then share the legacy colors.
### The JSON format (deprecated)
`ThemesTool` (in `UrbanUI.WPF.Tools`, marked `[Obsolete]`) reads a JSON file that is a `Content` item of the app, with a `themes` array of objects; `GetThemes()` returns them all and `GetTheme(key)` finds one by `Key`, ignoring case. Entries without a `Key` are skipped with a warning. Invalid JSON throws `FormatException`.
```json
{
  "themes": [
    {
      "Key": "midnight",
      "Name": "Midnight",
      "IsDarkTheme": true,
      "ThemeBackground": "#0f1424",
      "ThemeForeground": "#f2f4ff",
      "MenuFocusMarkerColor": "#7aa2ff",
      "ItemBackground": "#1b2240"
    }
  ]
}
```
`ThemeChanger.ChangeThemeOfPages(theme)` (in `UrbanUI.WPF.Themes`) applies a legacy theme to every open window without touching the tokens, for apps that still theme only the original controls.
| Legacy `Theme` property | Token |
|---|---|
| `ThemeBackground` | `Surface.Window` |
| `ThemeForeground` | `Text.Primary` |
| `MenuBackground` | `Surface.Pane` |
| `MenuForeground` | `Text.Secondary` |
| `MenuFocusBackground` | `Accent.Subtle` |
| `MenuFocusForeground` | `Accent.Text` |
| `MenuHighlightBackground` | `Control.Fill.Hover` |
| `MenuHighlightForeground` | `Text.Primary` |
| `MenuFocusMarkerColor` | `Accent` |
| `MenuFocusIconColor` | `Accent.Text` |
| `ItemBackground` | `Surface.Layer` |
| `ItemForeground` | `Text.Primary` |
| `ItemFocusBackground` | `Control.Fill.Pressed` |
| `ItemFocusForeground` | `Accent.Text` |
| `ItemHighlightBackground` | `Control.Fill.Hover` |
| `ItemHighlightForeground` | `Text.Primary` |
| `DisabledBackground` | `Control.Fill.Disabled` |
| `DisabledForeground` | `Text.Disabled` |
For new work, use tokens and theme files: they cover every control, follow High Contrast and need no legacy objects.## Scroll bars

The thin overlay scroll bars read their own tokens, so they can be tuned without touching other controls:

| Key | Default | Used for |
|---|---|---|
| `UrbanUI.Brush.ScrollBar.Thumb` | Dark `#9A9A9A`, Light `#7C7C7C` | Thumb and arrows at rest |
| `UrbanUI.Brush.ScrollBar.Thumb.Hover` | Dark `#C2C2C2`, Light `#5C5C5C` | Under the pointer |
| `UrbanUI.Brush.ScrollBar.Thumb.Pressed` | Dark `#ADADAD`, Light `#6E6E6E` | While dragged |
| `UrbanUI.Brush.ScrollBar.Track` | Dark `#D9202020`, Light `#D9F9F9F9` | Track while expanded |
| `UrbanUI.Size.ScrollBar` | 12 | Bar width or height |
| `UrbanUI.Size.ScrollBar.Thumb`, `.Thumb.Expanded` | 3, 6 | Thumb thickness at rest and expanded |
| `UrbanUI.Size.ScrollBar.Arrow` | 8 | Arrow glyphs |
| `UrbanUI.CornerRadius.ScrollBar` | 3 | Thumb and track corners |
| `UrbanUI.Duration.ScrollBar.Expand`, `.Collapse` | 0.167 s, 0.333 s | Expand and collapse |

The thumb colors keep at least 3:1 against the track and every surface in each palette, and a unit test checks it. Keep that margin when you override them. Details and the styles: [ScrollBar](../src/UrbanUI.WPF/Controls/ScrollBar/README.md).

## High contrast

The High Contrast palette maps every token to a `SystemColors` value, so the UI uses the colors the user picked in Windows. Glass turns solid in high contrast: `UrbanWindow` drops its backdrop and `LiquidGlass` becomes an opaque panel. Test your own colors with a Windows high contrast theme on; in `System` mode the switch happens while the app runs.

## Related guides

- [native-controls.md](native-controls.md) for the styled stock controls.
- [urbanwindow.md](urbanwindow.md) for the window chrome and materials.
- [migration-0.8.md](migration-0.8.md) for the color changes since 0.8.
