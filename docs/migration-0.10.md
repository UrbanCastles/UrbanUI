# Migrating to 0.10.0
0.10.0 adds theme files, deprecates the JSON themes read by `ThemesTool` and removes the Newtonsoft.Json dependency. Existing code builds and runs; the compiler reports `ThemesTool` with CS0618. `ThemesTool` is removed in 1.0. The full list of changes is in the [CHANGELOG](../CHANGELOG.md).
## What changed
- **Theme files.** `ThemeDefinition` reads a small JSON file (base mode, accent, token overrides) and `ThemeManager.ApplyTheme(ThemeDefinition)` maps it onto the UrbanUI tokens, so every control follows. See [Theme files](theming.md#theme-files).
- **`ThemesTool` is deprecated.** It keeps working until 1.0 and reads the same JSON format as before.
- **No NuGet dependencies.** UrbanUI.WPF no longer references Newtonsoft.Json. `ThemesTool` and `IconTools` read their files with a small reader inside the library, and the file formats are unchanged. Comments and trailing commas are still accepted.
- **Invalid JSON throws `FormatException`.** `ThemesTool.LoadThemes`, the `ThemesTool(Uri)` constructor and `IconTools.LoadIcons` used to throw Newtonsoft's `JsonReaderException` or `JsonSerializationException`. Catch `FormatException` instead. No public type exposed a Newtonsoft type, so no signature changed.
- **`ThemeChangedEventArgs.Definition`** carries the applied `ThemeDefinition`, or `null` after a plain mode, accent or legacy theme.
## Converting a JSON theme to a theme file
Before, an entry of `themes.json`:
```json
{
  "themes": [
    {
      "Key": "midnight",
      "Name": "Midnight",
      "Details": "Deep blue",
      "IsDarkTheme": true,
      "ThemeBackground": "#0f1424",
      "ThemeForeground": "#f2f4ff",
      "MenuFocusMarkerColor": "#7aa2ff",
      "ItemBackground": "#1b2240"
    }
  ]
}
```
After, one file per theme, for example `midnight.json`:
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
    "Text.Primary": "#F2F4FF",
    "Surface.Layer": "#1B2240"
  }
}
```
| `themes.json` property | Theme file |
|---|---|
| `Key`, `Name`, `Details` | `key`, `name`, `details` |
| `IsDarkTheme` | `base`: `Dark` when true, `Light` when false |
| `MenuFocusMarkerColor` | `accent` |
| `ThemeBackground` | token `Surface.Window` |
| `ThemeForeground` | token `Text.Primary` |
| `MenuBackground` | token `Surface.Pane` |
| `MenuForeground` | token `Text.Secondary` |
| `MenuFocusBackground` | token `Accent.Subtle` |
| `MenuFocusForeground` | token `Accent.Text` |
| `MenuHighlightBackground`, `ItemHighlightBackground` | token `Control.Fill.Hover` |
| `ItemBackground` | token `Surface.Layer` |
| `ItemFocusBackground` | token `Control.Fill.Pressed` |
| `DisabledBackground` | token `Control.Fill.Disabled` |
| `DisabledForeground` | token `Text.Disabled` |
Tokens are optional. A theme file with only a `base` and an `accent` is a valid theme. The colors are hex values, so a named color such as `Red` becomes `#FF0000`.
## Loading and listing themes
Before:
```text
var tool = new ThemesTool(new Uri("Assets/themes.json", UriKind.Relative));
ThemeManager.ApplyLegacyTheme(tool.GetTheme("midnight"));
```
After:
```text
ThemeManager.LoadThemesFromDirectory(themeFolder);
foreach (ThemeDefinition theme in ThemeManager.AvailableThemes)
{
    // build a card or a menu entry from theme.Name and theme.Details
}
ThemeManager.ApplyTheme(chosenTheme);
```
`ThemeManager.RegisterTheme` adds a single definition, for example one read with `ThemeDefinition.TryLoad`. `AvailableThemes` lists Dark, Light and Glass first. `ThemeManager.CurrentDefinition` tells which definition is applied.
## Keeping the JSON path in 0.10
Nothing has to change to keep `ThemesTool` and `ThemeManager.ApplyLegacyTheme` working in 0.10. To silence CS0618 in the files that use them, wrap the usage in `#pragma warning disable CS0618` and restore it afterwards. They are removed in 0.11.0; see [migration-0.11.md](migration-0.11.md).