# Changelog

## 0.9.0

### Added

- Glass window style for `UrbanWindow`: `Backdrop` (`Auto`, `None`, `Mica`, `Acrylic`, `Tabbed`), `BackdropTintOpacity`, and read-only `ActualBackdrop`, `ActualBackdropTintOpacity` and `IsBackdropActive`. Windows without support fall back to a solid background.
- `UrbanWindow.TitleBarContent` for custom content in the title bar.
- Token theme system with Dark, Light, High Contrast and System modes, accent color generation, and semantic `UrbanUI.*` resource keys (`UrbanResourceKeys`).
- `ThemeManager` with `ApplyTheme`, `SetAccent`, `ThemeChanged`, and a bridge to the original `Theme` object (`SetTheme`, `ApplyLegacyTheme`, `CreateLegacyTheme`).
- `ControlsDictionary` properties `Theme`, `Accent`, `StyleNativeControls` and `SyncLegacyControls`.
- 16 new controls: `ToggleSwitch`, `TextField`, `NumberBox`, `AutoSuggestBox`, `InfoBar`, `ProgressRing`, `Badge`, `Avatar`, `Skeleton`, `Snackbar` (with `SnackbarHost`), `ContentDialog` (with `ContentDialogHost`), `NavigationView`, `TabView`, `BreadcrumbBar`, `SettingsCard` and `CommandPalette` (with `FuzzyMatcher`).
- Opt-in styles for stock WPF controls (CheckBox, RadioButton, ComboBox, Slider, ProgressBar, ToolTip, ListBox, Expander, TextBox, PasswordBox), enabled with `StyleNativeControls`.
- XML namespace `https://github.com/UrbanCastles/UrbanUI`. The `clr-namespace` form still works.
- `net8.0-windows` target in addition to `net462` and `net6.0-windows`.
- `UrbanDiagnostics.Source`, a `TraceSource` for library warnings. No listeners are added by default.
- Showcase app (`samples\UrbanUI.Showcase`) and an MSTest project (`tests\UrbanUI.WPF.Tests`).
- The package now ships an XML documentation file. Compiler warning CS1591 (missing XML comments) stays suppressed, so some members of the original controls are still undocumented.

### Fixed

- `UrbanWindow` resizing and hit testing on setups with several monitors and mixed DPI (GitHub #22, item 3), including 64-bit overflow in the hit-test coordinates.
- Wrong padding of a maximized `UrbanWindow`, which could cut off content or leave a gap.
- Dragging a maximized window to restore it, and the position of the system menu opened from the title bar.
- DPI was read once for the whole process. Each window now uses its own DPI.
- Chrome helper state was shared between windows. Each window now has its own.
- Event handler leaks, re-templating, missing template parts and `MINMAXINFO` handling in `UrbanWindow`.
- An unsafe `SolidColorBrush` cast, theme application overwriting a locally set `Background`, and the close button hover color.
- `SlideUpGrid` `Direction`, `OpacityOnSlide` and `AnimationSpeed` are now dependency properties, and the slide distance no longer depends on a `MainWindow`.
- `SideBarMenuItem` no longer throws on empty or invalid icon path data.
- Misspelled property names (see Deprecated).
- Dead code removed: `Card.FlatButton_Clicked` and a duplicate `Template` setter in `Menu.xaml`. `ThemeChanger.ChangeThemeOfPages` now does what its name says.
- Two unused-field compiler warnings.
- Wrong `#endregion` labels in `Button`, `MenuItem` and `ThemesTool`.
- `MenuItemGrouper` kept windows alive after they closed, and checking an item in one window unchecked items in other windows.
- `Hyperlink` opened any URI scheme and could throw when the launch failed.
- `ThemesTool` failed on entries with an empty key, compared keys case-sensitively, and failed when no theme file was present.
- Default brushes in dependency property metadata were not frozen.
- Needless `Dispatcher.Invoke` calls on the UI thread in `Card`, `Jumbotron`, `SideBarMenuItem` and `UrbanWindow`.
- Keyboard focus was not visible on `Button`, `Hyperlink`, `MenuItem` and the `Card` button.
- Caption buttons had no accessible names and could be reached with Tab.
- Custom content in the title bar (GitHub #22, item 2) is now supported through `TitleBarContent`.

### Changed

| Change | Effect |
|---|---|
| `UrbanWindow` theme application no longer overwrites a `Background` set locally on the window | A window with its own `Background` keeps it |
| Close button hover uses `UrbanUI.Brush.Caption.CloseHover` (`#C42B1C`, the Windows 11 red) instead of `Brushes.Red` | Slightly darker red on hover |
| `Card.ImageBackgroundColor` defaults to `Transparent` instead of `Blue` | Cards that relied on the blue default must set the color |
| `Hyperlink` opens only `http`, `https` and `mailto` links | Other schemes are ignored and logged |
| `Button`, `Hyperlink`, `MenuItem` and `Card` show the UrbanUI focus ring on keyboard focus instead of the dotted rectangle | Visible only when tabbing |
| Caption glyphs are 11 px instead of 10 px | Slightly larger glyphs |
| `MenuItemGrouper` groups are scoped per window | Items in different windows no longer affect each other |
| `ThemeChanger.ChangeThemeOfPages(theme)` applies the theme to all open windows | It used to do nothing |

### Deprecated

These names still work and now forward to the new ones. They are marked `[Obsolete]`.

| Old name | Use instead |
|---|---|
| `SideBarMenuItem.MouseHightlightColor` | `MouseHighlightColor` |
| `SideBarMenuItem.IconHightlightColor` | `IconHighlightColor` |
| `SideBarMenuItem.TextHightlightColor` | `TextHighlightColor` |
| `SideBarMenuItem.FocusMarkerCorderRadius` | `FocusMarkerCornerRadius` |
| `MenuItem.FocusMarkerCorderRadius` | `FocusMarkerCornerRadius` |

The matching `...Property` fields are deprecated the same way.
