# Migrating to 0.11.0
0.11.0 removes the original `Theme` object and the JSON themes read by `ThemesTool`, which 0.10.0 deprecated. Every control and `UrbanWindow` now read the UrbanUI tokens, so `ThemeManager.ApplyTheme(...)` and `SetAccent` change the whole UI at run time with no opt-in flag. Code that used `Theme`, `ITheme`, `SetThemeUI`, `ThemesTool`, `ThemeManager.ApplyLegacyTheme` or `SyncLegacyControls` no longer compiles; the table below gives the replacement for each. To move a JSON theme to a theme file, see [Converting a JSON theme to a theme file](migration-0.10.md#converting-a-json-theme-to-a-theme-file). The full list of changes is in the [CHANGELOG](../CHANGELOG.md).
## Removed: the JSON theme path
The original controls (`Card`, `Menu`, `MenuItem`, `SideBarMenuItem`, `Jumbotron`, `SlideUpGrid`, `CollapsibleStackPane`, `RichTextBox`, `HighlightMarker`, `Button`, `ScrollViewer`) and the `UrbanWindow` chrome no longer take their colors from a `Theme` object. They read the same UrbanUI tokens as every other control, so a `ThemeManager` call updates all of them, open or new, with nothing to switch on. A color you set on a control or window yourself still wins over the theme.

| Removed | Use instead |
|---|---|
| `Theme` (the class) | A `ThemeDefinition` theme file, or token overrides in an element's `Resources` ([theming.md](theming.md#override-a-few-tokens)) |
| `ThemesTool`, `ThemesTool.GetTheme(key)`, `GetThemes()` | `ThemeDefinition.Load`, `TryLoad` and `Parse`, or `ThemeManager.LoadThemesFromDirectory(folder)` and `ThemeManager.AvailableThemes` |
| `ThemeManager.ApplyLegacyTheme(theme)` | Convert the JSON entry to a theme file (see above) and call `ThemeManager.ApplyTheme(definition)` |
| `ThemeManager.CreateLegacyTheme()` | Nothing. Read the tokens, for example `Application.Current.FindResource(UrbanResourceKeys.SurfaceWindowBrush)` |
| `ControlsDictionary.SyncLegacyControls`, `ThemeManager.SyncLegacyControls` | Nothing. Remove the attribute. Controls and windows follow `ThemeManager` always |
| `ITheme`, `SetThemeUI(theme, updateContentThemes)`, `GetTheme()` on `UrbanWindow`, `Card`, `Menu`, `SideBarMenuItem`, `Jumbotron`, `SlideUpGrid`, `CollapsibleStackPane`, `RichTextBox`, `ScrollViewer`, `Button` | `ThemeManager.ApplyTheme(...)` for the whole UI. For one control, set its color properties (`Background`, `Foreground`, `ItemBackground` and so on) or override tokens in its `Resources` |
| `ThemeManager.SetTheme(element, theme)`, `GetTheme(element)` and the `ThemeManager.Theme` attached property | Token overrides in the `Resources` of the element that should look different |
| `ThemeChanger.ChangeThemeOfPages(theme)` | `ThemeManager.ApplyTheme(...)` |
| `SideBarMenuItem(Theme)`, `Jumbotron(Theme)`, `SlideUpGrid(Theme)`, `CollapsibleStackPane(Theme)` | The parameterless constructors |
| `CollapsibleStackPane.UpdateControllerTheme`, `UpdateContentThemes` | Nothing. The header follows `ThemeManager`. Prefer `Expander` |
| `ControlGenerator.generateCard(theme, ...)`, `GenerateThemeCard(theme, ...)` | Create the `Card` yourself and set `TitleText`, `MessageText`, `ImageBackgroundColor` and `IconColor` |

### Changing the theme from code
`ThemeManager` covers everything the legacy members did:

```text
ThemeManager.ApplyTheme(UrbanThemeMode.Light);                  // Dark, Light, Glass, HighContrast or System
ThemeManager.ApplyTheme(UrbanThemeMode.Dark, Colors.DeepSkyBlue); // mode and accent
ThemeManager.SetAccent(Colors.OrangeRed);                       // accent only
ThemeManager.ApplyTheme(definition);                            // a theme file
ThemeManager.ThemeChanged += (s, e) => { /* e.Mode, e.ActualMode, e.Accent, e.Definition */ };
```
`ThemeManager.Mode`, `ActualMode`, `Accent` and `CurrentDefinition` report the state. `Glass`, its palette, the Glass theme file and the acrylic blur backdrop are unchanged.

### Colors that used to come from the `Theme` object
| `Theme` property | Token |
|---|---|
| `ThemeBackground` | `Surface.Window` (the default `UrbanWindow.Background`) |
| `ThemeForeground` | `Text.Primary` (title, `Jumbotron` text, `Card` text) |
| `MenuBackground`, `ItemBackground` of `SideBarMenuItem` | `Surface.Pane` |
| `MenuForeground` | `Text.Secondary` (caption glyphs, menu and side bar text) |
| `MenuFocusBackground` | `Accent.Subtle` |
| `MenuFocusForeground`, `MenuFocusIconColor` | `Accent.Text` |
| `MenuHighlightBackground`, `ItemHighlightBackground` | `Control.Fill.Hover` |
| `MenuHighlightForeground`, `ItemHighlightForeground` | `Text.Primary` |
| `MenuFocusMarkerColor` | `Accent` |
| `ItemBackground` of `Card` | `Surface.Layer` |
| `ItemForeground` | `Text.Primary` |
| `ItemFocusBackground` | `Control.Fill.Pressed` |
| `ItemFocusForeground` | `Accent.Text` |
| `DisabledBackground` | `Control.Fill.Disabled` |
| `DisabledForeground` | `Text.Disabled` |
