# Migrating to 0.12.0

0.12.0 removes hard-coded color defaults from DependencyProperty metadata across Button, MenuItem, SideBarMenuItem, Card, Jumbotron and UrbanWindow. These controls now follow the theme by default instead of starting with explicit colors like `Brushes.Green`, `Brushes.White` or `Brushes.Black`. The control styles apply theme tokens via `DynamicResource`, so every control responds to `ThemeManager.ApplyTheme(...)` without any special configuration.

## What changed

| Control | Property | Old default | New default |
|---|---|---|---|
| Button | Background | `Brushes.Green` | `UrbanUI.Brush.Accent` (via style) |
| Button | Foreground | `Brushes.White` | `UrbanUI.Brush.Accent.Text` (via style) |
| Button | IconColor | `Brushes.White` | Follows Foreground (via style) |
| MenuItem | Background | `Brushes.Transparent` | `UrbanUI.Brush.Surface.Pane` (via style) |
| MenuItem | Foreground | `Brushes.White` | `UrbanUI.Brush.Text.Primary` (via style) |
| MenuItem | IconColor | `Brushes.White` | `UrbanUI.Brush.Text.Secondary` (via style) |
| SideBarMenuItem | Background, Foreground, IconColor | Various hard-coded values | Theme tokens (via style) |
| Card | Background | `Brushes.White` | `UrbanUI.Brush.Surface.Layer` (via style) |
| Card | Foreground | `Brushes.Black` | `UrbanUI.Brush.Text.Primary` (via style) |
| Jumbotron | Background, Foreground | Hard-coded values | Theme tokens (via style) |
| UrbanWindow | CaptionButtonIconColor, CaptionButtonBackground | `Brushes.White`, `Brushes.Transparent` | Theme tokens when using theme-based caption colors |

## Who is affected

You are affected if your app:

1. Created controls without setting color properties and expected the old hard-coded values (for example, expected `Button.Background` to be green without setting it).
2. Had logic that depended on specific default brush objects (comparing with `Brushes.Green`).

You are **not** affected if:

- You always set colors explicitly on your controls.
- You relied on controls following the theme (they now do so more consistently).

## Migration steps

### If you relied on the old hard-coded defaults

Set the colors explicitly on your controls:

```xml
<!-- Before: relied on Button defaulting to green -->
<urban:Button Content="OK"/>

<!-- After: set the colors you want -->
<urban:Button Content="OK" Background="#1AA84E" Foreground="White"/>
```

### If you compared brush objects

Compare colors instead of brush objects:

```text
// Before: compared brush objects (now fails because style creates new brushes)
if (button.Background == Brushes.Green)

// After: compare colors
if (button.Background is SolidColorBrush brush && brush.Color == Colors.Green)
```

## Properties removed from READMEs

The following properties were removed from Button and Jumbotron because they duplicated functionality available through ButtonAppearance styles or were legacy holdovers:

- **Button**: `MouseEnterBackground`, `MousePressedBackground`, `MouseEnterForeground`, `MousePressedForeground`, `DisabledBackground`, `DisabledForeground`, `MouseEnterIconColor`, `PressedIconColor`, `DisabledIconColor`
- **Jumbotron**: `ButtonBackground`, `ButtonForeground`, `ButtonHighlightBackground`, `ButtonHighlightForeground`, `ButtonPressedBackground`, `ButtonPressedForeground`

These properties may still exist in the code for binary compatibility but are candidates for removal in a future version. Use `ButtonAppearance` or theme tokens instead.

## Full list of changes

See the [CHANGELOG](../CHANGELOG.md).
