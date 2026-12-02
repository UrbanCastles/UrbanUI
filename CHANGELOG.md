# Changelog

## Unreleased
### Added
- Build-time resource key checker: the package ships an MSBuild target that scans XAML for `{DynamicResource UrbanUI.*}` and `{StaticResource UrbanUI.*}` references and reports unknown keys as build warnings (UUI0001). Catches typos like `UrbanUI.Brush.Acent` before run time. Set `UrbanUICheckResourceKeys=false` to disable. See [docs/analyzers.md](docs/analyzers.md).
- Documentation for the Immersive title bar style with Glass/AcrylicBlur backdrop. The combination was supported since 0.9.1 and covered by the test `GlassStillSeesThroughWithImmersive`, now documented in urbanwindow.md, glass.md and Controls/Window/README.md.
- Showcase sample window demonstrating `TitleBarStyle="Immersive"` with `UrbanUI.Style.GlassWindow` and `Backdrop="AcrylicBlur"` on the Window Styles page.
- PathIconer has `RenderMode` (`Auto`, `Fill`, `Stroke`; default `Auto`), `Stroke` and `StrokeThickness` (default 1.5), and a read-only `EffectiveUseStroke`. In `Auto`, icons made only of open lines (such as `UrbanIcons.Settings`) are drawn as round-capped strokes and every other icon is filled as before, so existing icons and the window caption glyphs keep their look.
- Tests for Button Secondary appearance, PathIconer stroke rendering, caption button hover states, and weather control pixel rendering.

### Changed
- Default colors of Button, MenuItem, SideBarMenuItem, Card, Jumbotron and UrbanWindow now follow the theme. Hard-coded Brushes.Green, Brushes.White and similar defaults are removed from DependencyProperty metadata; the control styles set theme tokens instead. Local values set by apps still win.
- Button Secondary appearance now uses Control.Fill background with Control.Stroke border and Text.Primary foreground, giving it a proper button look instead of the previous transparent link style.
- Caption button hover and pressed overlays use higher alpha values (0x33 and 0x26) for better visibility on transparent and blurred title bars.
- Control.Stroke in Light mode is now #BFBFBF (was #E0E0E0), making borders on Secondary buttons and other controls more visible against white backgrounds.
- GlassWindow with AcrylicBlur backdrop uses a higher auto tint opacity (0.85) in Light mode when no explicit BackdropTintOpacity is set, ensuring dark text remains readable over any desktop.
- Separator folder and file renamed from `Seperator` to `Separator` (correct spelling). Pack URI in Generic.xaml updated.

### Deprecated
- `Jumbotron` is obsolete and will be removed in 1.0. Use a Card or a Grid with `UrbanUI.Text.*` styles instead. See [docs/migration-0.12.md](docs/migration-0.12.md).
- `SideBarMenuItem` is obsolete and will be removed in 1.0. Use `NavigationView` instead. See [docs/migration-0.12.md](docs/migration-0.12.md).
- `CollapsibleStackPane` message updated to clarify removal in 1.0.

### Fixed
- PathIconer renders line-based UrbanIcons (Settings, Dismiss, etc.) correctly by using stroke instead of fill.
- Caption buttons in UrbanWindow with Immersive or Tabs title bar style and AcrylicBlur backdrop now show visible hover and pressed states.
- GlassWindow tint now updates when the theme changes, applying the appropriate opacity for the new mode.

## 0.11.0
### Changed
- UrbanWindow, Card, Menu, MenuItem, SideBarMenuItem, Jumbotron, CollapsibleStackPane, SlideUpGrid, RichTextBox, HighlightMarker, Button and ScrollViewer read the UrbanUI tokens. ThemeManager.ApplyTheme, SetAccent and ApplyTheme(ThemeDefinition) change all of them, open or new, at run time with no opt-in flag. A color set on a control still wins.
- The default Background of UrbanWindow is UrbanUI.Brush.Surface.Window, set by its style. A GlassWindow with no BackdropTint tints with it too.
- Invalid JSON in IconTools throws FormatException; ThemesTool is gone.
### Fixed
- Switching from a Glass window (AcrylicBlur) to a Mica or system backdrop released the accent blur after the Mica attribute was set, which could leave a black window. The accent is now released first.
- Windows opened after a theme change no longer start with the dark default colors.
- Showcase: the Code Block samples for a custom language and for a color scheme show the C# separately from the XAML, and the custom INI language is registered so the sample is highlighted.
### Removed
- The Theme class, ITheme (SetThemeUI, GetTheme), ThemeChanger, ThemesTool, ControlGenerator, ThemeManager.ApplyLegacyTheme, CreateLegacyTheme, SetTheme, GetTheme and ThemeProperty, and SyncLegacyControls on ThemeManager and ControlsDictionary. See [docs/migration-0.11.md](docs/migration-0.11.md) for the replacement of each. Glass, the Glass theme file and the acrylic blur backdrop are unchanged.
## 0.10.0
### Added
- Theme files. ThemeDefinition reads a small JSON file with a base mode (Dark, Light or Glass), an optional accent and optional color token overrides. Files are data only and are never loaded as XAML. ThemeDefinition has Parse, TryParse, Load, TryLoad and ToJson.
- ThemeManager.ApplyTheme(ThemeDefinition), CurrentDefinition, AvailableThemes, RegisterTheme, UnregisterTheme and LoadThemesFromDirectory. A token override writes both the UrbanUI.Color.* and the UrbanUI.Brush.* key, so every control follows.
- The showcase has a Theme Files page with sample theme files. It replaces the Legacy Themes page.
- [docs/migration-0.10.md](docs/migration-0.10.md).
### Changed
- ThemeChangedEventArgs.Definition carries the applied ThemeDefinition.
- Invalid JSON in ThemesTool and IconTools now throws FormatException instead of Newtonsoft.Json's JsonReaderException or JsonSerializationException. The file formats and the public members are unchanged.
- [docs/theming.md](docs/theming.md) documents theme files as the way to add themes at runtime. The JSON themes are in a section marked deprecated.
### Deprecated
- ThemesTool and the JSON theme format are obsolete and stay until 1.0. Use ThemeDefinition and ThemeManager.ApplyTheme(ThemeDefinition); see [docs/migration-0.10.md](docs/migration-0.10.md).
### Removed
- The Newtonsoft.Json dependency is gone. UrbanUI.WPF has no NuGet dependencies; ThemesTool and IconTools use a small JSON reader inside the library.
## 0.9.2
### Added
- `Expander` (`urban:Expander`), a real control that derives from the stock `Expander`, so `IsExpanded`, `Header`, `ExpandDirection` and the `Expanded` and `Collapsed` events keep working. It adds `HeaderBackground`, `HeaderForeground`, `HeaderHoverBackground`, `HeaderPressedBackground`, `ArrowBrush`, `ArrowPosition`, `ContentBackground`, `CornerRadius`, `HeaderPadding`, `ContentPadding`, `IsAnimated` and `AnimationDuration`. Unset values resolve to theme tokens, and the animation follows `ThemeManager.AnimationsEnabled`. Enter and Space toggle it from the header.
- `ExpanderAssist`: the same properties as attached properties, so a stock `Expander` with `UrbanUI.Style.Expander` accepts them too.
### Changed
- `UrbanUI.Style.Expander` (and the implicit style) uses the new Expander template: all four `ExpandDirection` values, an arrow on either side, and the customization properties. Stock and UrbanUI expanders now look the same. The header text follows `Foreground` unless `HeaderForeground` is set. The header is a tab stop.
### Deprecated
- `CollapsibleStackPane` is obsolete and stays until 1.0. Use `Expander`; see [docs/migration-0.9.md](docs/migration-0.9.md) for the property mapping.

## 0.9.1

### Added

- `UrbanWindow.TitleBarStyle` with `Immersive` (content and background run under a transparent title row) and `Tabs` (a tab strip next to the caption buttons), plus the read-only `TitleBarInset` and `CaptionButtonsWidth` for laying content out around the title row. Empty title bar space in these styles moves, snaps and maximizes the window through Windows itself.
- `TitleBarBackground`, `TitleBarForeground` and `TitleBarHeight`. The caption buttons pick a readable color for the title bar background.
- `WindowBorderBrush`: the window border color, drawn by Windows 11 or as a 1 px border by the window elsewhere.
- `ShadowMode`: turns the shadow Windows draws around the window off.
- `ShadowMode="Custom"` with `ShadowColor`, `ShadowBlurRadius` and `ShadowOpacity`: an opt-in shadow in your own color, drawn by four owned, click-through layered windows around the window. Like `None`, it turns the Windows frame off, so Windows 11 corners are square.
- `TabView.CanReorderTabs` and `TabReorderRequested`: drag a tab to a new place in the title bar tab strip. Tabs never leave the window.
- `TabView.AddTabCommand`, `CloseTabCommand`, `SelectNextTabCommand` and `SelectPreviousTabCommand`, and the `UrbanUI.Style.TitleBarTabView` style for tabs in the title bar.
- `UrbanUI.Style.TabbedWindow`: tabs in the title bar with the Mica Alt backdrop.
- The Window Styles showcase page with a tabbed window, an immersive window and a border and shadow playground.

### Fixed
- `AcrylicBlur`, `Blur` and `Transparent` windows, the Glass preset and the glass app sample show the desktop through the window again. The window frame was extended over the whole client area, and that frame is opaque on Windows 10 and 11, so the glass looked solid. The title bar, caption buttons, Snap Layouts and resizing are unchanged.

### Changed

- A new default window icon: a green rounded tile with a bold "U", with frames from 16 to 256 px, used by every title bar style. The title bar draws it from its vector source at the monitor's DPI, so it is sharp at 125% and 150%, and a window without its own `Icon` now reports this vector image as `Icon`. An `Icon` set by the app still wins.
- The NuGet package is now published when a GitHub release is published. The workflow checks the tag against `<Version>`, runs the tests first and attaches the `.nupkg` to the release. It publishes to NuGet.org through Trusted Publishing instead of a stored API key, pushes to GitHub Packages with the workflow's own token, and uses the Node 24 versions of its actions. See the release steps in the README for the one-time nuget.org setup.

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
- See-through window materials `AcrylicBlur`, `Blur` and `Transparent` on `WindowBackdropType`. They stay on when the window is inactive and fall back to a plain blur or a solid background where Windows cannot show them.
- `UrbanWindow.BackdropTint` and the read-only `ActualBackdropTint`, so the tint color under a material can differ from the solid `Background`.
- A lighter blur while an `AcrylicBlur` window is moved or resized, so the window keeps up with the mouse. The acrylic comes back when the move ends.
- `LiquidGlass`, a glass panel that blurs and bends the edge of your own content behind it, with a light sheen on the bezel. It steps back to frosted, flat or solid on its own (no shader, software rendering, high contrast, transparency effects off). See `docs\glass.md`.
- Glass tokens `UrbanUI.Color/Brush.Glass.Tint`, `UrbanUI.Color/Brush.Glass.Stroke` and `UrbanUI.CornerRadius.Glass`, and the icon `UrbanIcons.Drop`.
- Theme tokens `Control.Subtle.Hover` and `.Pressed`, `Status.{Success,Warning,Danger,Info}.Background.Hover` and `.Pressed`, `Appearance.{Light,Dark}.*`, `Avatar.Foreground`, `Shadow`, and the icon sizes `UrbanUI.Size.Icon.Small`, `.Medium` and `.Large` (16, 20 and 24), all with `UrbanResourceKeys` constants.
- `tools\ShaderBuild`, a small console tool that rebuilds the precompiled LiquidGlass shader. It is not part of the solution or the package.
- Showcase: a Liquid Glass page, a Glass Studio with all eight materials, a tint color picker and the fallback matrix, glass on the Home hero, AcrylicBlur as the default backdrop, and `Ctrl+Shift+F12` ("Export page renders" in the command palette) to save PNG renders of every page in each theme.
- Tests: an in-process visual audit (contrast, icon size, overflow) over every showcase page in Dark, Light and High Contrast, and golden images with a tolerance under `tests\UrbanUI.WPF.Tests\Visual\Baselines`, refreshed with `URBANUI_UPDATE_BASELINES=1`. Window, visual and snapshot tests show their windows while they run; `URBANUI_TESTS_HEADLESS=1` runs them without windows.
- Thin overlay scroll bars: a 3 DIP thumb that grows to 6 DIP under the pointer or while dragged, with the track and small line arrows fading in. They lie over the content instead of taking a column, and follow the theme in Dark, Light and High Contrast. Keyed styles `UrbanUI.Style.ScrollBar` and `UrbanUI.Style.ScrollViewer` (the original `UrbanUI.WPF.ScrollBar.ScrollBarStyle` key still works), used by every UrbanUI template that scrolls (ListBox, ComboBox drop-down, NavigationView, AutoSuggestBox, CommandPalette, TextField, NumberBox, RichTextBox, menus).
- Stock `ScrollViewer` and `ScrollBar` are styled too when `StyleNativeControls` is on, and inside every `UrbanWindow` through the new `UrbanWindow.UseModernScrollBars` (default `true`).
- Scroll bar tokens `UrbanUI.Color/Brush.ScrollBar.Thumb`, `.Thumb.Hover`, `.Thumb.Pressed` and `.Track`, the sizes `UrbanUI.Size.ScrollBar` (12), `.ScrollBar.Thumb` (3), `.ScrollBar.Thumb.Expanded` (6) and `.ScrollBar.Arrow` (8), `UrbanUI.CornerRadius.ScrollBar` (3), and the durations `UrbanUI.Duration.ScrollBar.Expand` and `.Collapse`, all with `UrbanResourceKeys` constants.

- `CodeBlock`, a read-only code view with built-in highlighting for XAML, XML, JSON and YAML, line numbers, line wrapping and a copy button (`CopyCommand`). Lexers are pluggable through `CodeLexers.Register` and `ICodeLexer` (namespace `UrbanUI.WPF.Controls.Code`), and `Language` accepts `Auto`. Only the visible rows are drawn, code above 50,000 characters is highlighted on a worker thread, and `MaxHighlightLength` caps the highlighted part. Theme changes only swap brushes; `ColorScheme` overrides colors for one block.
- Code tokens `UrbanUI.Color/Brush.Code.*` (background, foreground, line number, selection and the token colors), `UrbanUI.FontFamily.Mono` and the strings `UrbanUI.String.Copy` and `UrbanUI.String.Copied`, all with `UrbanResourceKeys` constants.
- Showcase: a Code Block page with a live editor and a language picker, and every XAML preview uses `CodeBlock`.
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
- The native caption buttons could show through behind a translucent backdrop, next to the UrbanUI ones.
- Success, Information, Warning and Danger buttons had white text on light Bootstrap colors (as low as 1.95:1).
- Transparent buttons had white text and icons, which disappeared in the Light theme.
- Secondary buttons and hyperlinks used a fixed blue (#3C96DB) that was hard to read in Light and on dark layers.
- Hovering a Secondary, Transparent or Light button turned its text white.
- Disabled buttons were a bright gray block in the Dark theme.
- Menu items were dark on dark in the Dark theme.
- `PathIconer` icons were white by default and disappeared on light surfaces.
- The outline of TextField, NumberBox, AutoSuggestBox, TextBox, PasswordBox and ComboBox almost disappeared in Dark (about 1.5:1).
- The styled TextBox and PasswordBox reported a white `Background` in Dark while drawing a dark fill.
- `RichTextBox` had no fill and no border, because its template used resource keys that UrbanUI does not define.
- Avatar initials were dark text on the avatar colors in Light.
- Accent-colored text missed 4.5:1 on hover fills and layers, for example the active legacy `SideBarMenuItem`.
- `SettingsCard` cut its header and description off instead of wrapping them.
- Drop shadows, the legacy side bar text and the menu shortcut text used fixed colors instead of theme tokens.
- Showcase: unreadable hero text over the skyline in Light and High Contrast, white and stretched icons on the Home tiles, gray stock buttons on the Foundations swatches and the XAML and Copy buttons, sample buttons without padding, oversized PathIconer samples, and accent-colored icons on light surfaces.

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
| `PART_BackdropTint` in the `UrbanWindow` template binds `ActualBackdropTint` instead of `Background` | Custom templates that bind `Background` keep working but ignore `BackdropTint` |
| `ButtonAppearance` colors on `Button` and `Hyperlink` follow the theme tokens: `Primary` uses the accent, `Secondary` and `Transparent` use the subtle hover and pressed fills, the status appearances are tonal (status background with status text), and `Light` and `Dark` keep their colors through the `Appearance.*` tokens. Hover also sets the foreground, and disabled colors come from the tokens | Buttons change color with the theme and accent. Apps that relied on the old Bootstrap colors look different |
| `PathIconer.Fill` defaults to `null`, and the style sets it to `UrbanUI.Brush.Text.Primary` | Icons follow the text color instead of always being white. Set `Fill` to keep white |
| `MenuItem` sub-items use `Text.Primary` and the subtle hover and pressed fills | Readable menus in Dark |
| Input outlines use `Control.StrokeStrong` instead of `Control.Stroke` | Field edges are easier to see |
| The accent palette keeps hover and pressed readable with `Accent.Foreground` and computes `Accent.Text` against the window surface with some margin | Slightly different accent shades, for example `Accent.Text` `#FF1EC25A` in Dark and `#FF106A31` in Light for the default accent |
| `Avatar` initials use `Avatar.Foreground` (white) instead of `Text.Primary` | Initials stay white in Light |
| The showcase starts with the `AcrylicBlur` backdrop instead of `Mica` | Glass on every Windows 10 and 11 machine |
| `UrbanWindow` merges implicit `ScrollViewer` and `ScrollBar` styles into its resources (`UseModernScrollBars`, default `true`) | Stock scroll bars in an `UrbanWindow` become the thin overlay bars, and content can run under the vertical bar. Set `UseModernScrollBars="False"` to keep the stock bars |
| The UrbanUI `ScrollViewer` and `RichTextBox` take their scroll bar colors from the `ScrollBar.*` tokens. `ScrollBrush` and `ScrollTrackBrush` default to `null` and override the tokens only when set, and the legacy theme no longer writes them | The thumb stays visible in every theme. It used to follow the legacy `ItemHighlightBackground`, which was close to the surface color |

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