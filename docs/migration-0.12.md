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

---

## Deprecated controls

The following controls are marked `[Obsolete]` in 0.12 and will be removed in 1.0.

### Jumbotron

**Replacement:** Use a `Card` or a `Grid` with `UrbanUI.Text.*` styles.

#### Before (0.11)

```xml
<urban:Jumbotron HeaderText="Welcome"
                 IntroText="Build something sleek"
                 TitleText="UrbanUI"
                 MessageText="Modern controls for WPF."
                 ButtonText="Get started"
                 Width="560" Height="220"/>
```

#### After (0.12+)

```xml
<Border Width="560" Height="220" Padding="24"
        Background="{DynamicResource UrbanUI.Brush.Surface.Layer}"
        CornerRadius="8">
    <StackPanel VerticalAlignment="Center">
        <TextBlock Text="Welcome" FontSize="20" FontWeight="Bold"
                   Foreground="{DynamicResource UrbanUI.Brush.Text.Primary}"/>
        <TextBlock Text="Build something sleek" FontSize="16" FontWeight="Light" Margin="0,8,0,0"
                   Foreground="{DynamicResource UrbanUI.Brush.Text.Secondary}"/>
        <TextBlock Text="UrbanUI" FontSize="20" FontWeight="Bold" Margin="0,4,0,0"
                   Foreground="{DynamicResource UrbanUI.Brush.Text.Primary}"/>
        <TextBlock Text="Modern controls for WPF." FontSize="14" FontWeight="Light" Margin="0,4,0,0"
                   Foreground="{DynamicResource UrbanUI.Brush.Text.Secondary}"/>
        <urban:Button Content="Get started" ButtonAppearance="Primary" Margin="0,12,0,0"
                      HorizontalAlignment="Left" CornerRadius="6"/>
    </StackPanel>
</Border>
```

A `Border` or `Grid` with theme tokens gives you full layout control. For a background image, set the `Background` to an `ImageBrush`. For a clickable card, use `urban:Card` with `TitleText`, `SubText` and `MessageText`.

### SideBarMenuItem

**Replacement:** Use `NavigationView`.

#### Before (0.11)

```xml
<StackPanel Width="220">
    <urban:SideBarMenuItem Text="Dashboard"
                           IconPath="M2,2 L7,2 L7,7 L2,7 Z M9,2 L14,2 L14,7 L9,7 Z"
                           IsActiveSelected="True" Height="40"
                           IconTextOrientation="Horizontal"
                           TextMargin="12,0,0,0"/>
    <urban:SideBarMenuItem Text="Reports"
                           IconPath="M3,2 L13,2 L13,14 L3,14 Z"
                           Height="40"
                           IconTextOrientation="Horizontal"
                           TextMargin="12,0,0,0"/>
</StackPanel>
```

#### After (0.12+)

```xml
<urban:NavigationView Width="220" PaneDisplayMode="Left">
    <urban:NavigationView.MenuItems>
        <urban:NavigationViewItem Content="Dashboard"
                                  Icon="{x:Static urban:UrbanIcons.Home}"
                                  IsSelected="True"/>
        <urban:NavigationViewItem Content="Reports"
                                  Icon="{x:Static urban:UrbanIcons.Document}"/>
    </urban:NavigationView.MenuItems>
</urban:NavigationView>
```

`NavigationView` supports keyboard navigation, collapse/expand, and a header. Use `SelectionChanged` instead of handling `Selected` on each item.

---

## Internal rename: Seperator → Separator

The `Controls/Seperator` folder was renamed to `Controls/Separator` (correct spelling). The pack URI in Generic.xaml is updated. If your code referenced the old path directly, update it:

| Old path | New path |
|---|---|
| `Controls/Seperator/Seperator.xaml` | `Controls/Separator/Separator.xaml` |

The style itself targets `{x:Type Separator}` (the stock WPF control), so there is no public type to rename.
