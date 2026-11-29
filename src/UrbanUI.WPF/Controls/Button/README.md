# Button

The UrbanUI button: a flat `Button` with ready-made color appearances, an optional path icon, hover, pressed and disabled brushes, and rounded corners.

## Purpose and when to use it

Use `Button` for actions. Pick a `ButtonAppearance` for the common looks (an accent `Primary` button, a quiet `Transparent` toolbar button, tonal status buttons) and the colors follow the theme and the accent. Leave `ButtonAppearance` unset and set the brushes yourself for a one-off look.

It derives from `System.Windows.Controls.Button`, so `Click`, `Command`, `IsDefault` and `IsCancel` work as usual.

## Namespace and minimal example

`Button` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)). Use the `urban:` prefix so you get this button and not the stock one.

```xml
<StackPanel Orientation="Horizontal">
    <urban:Button Content="Save" ButtonAppearance="Primary" Padding="16,6" Margin="0,0,8,0"/>
    <urban:Button Content="Cancel" ButtonAppearance="Secondary" Padding="16,6" Margin="0,0,8,0"/>
    <urban:Button Content="Delete" ButtonAppearance="Danger" Padding="16,6"/>
</StackPanel>
```

<img src="../../../../docs/images/button-light.png" alt="Button in the Light theme" width="270"> <img src="../../../../docs/images/button-dark.png" alt="Button in the Dark theme" width="270">

## Scenarios

### Commands and keyboard defaults

```xml
<StackPanel Orientation="Horizontal">
    <urban:Button Content="Save" ButtonAppearance="Primary" Command="{Binding SaveCommand}" IsDefault="True" Margin="0,0,8,0"/>
    <urban:Button Content="Close" ButtonAppearance="Secondary" Command="{Binding CloseCommand}" IsCancel="True"/>
</StackPanel>
```

### An icon button

`IconPath` takes any geometry, including the `UrbanIcons` set. `PressedIconPath` swaps the icon while pressed.

```xml
<urban:Button ButtonAppearance="Transparent" IconPath="{x:Static urban:UrbanIcons.Settings}"
              PathIconWidth="16" PathIconHeight="16" Width="32" Height="32" ToolTip="Settings"
              AutomationProperties.Name="Settings"/>
```

### Custom colors and shape

Without `ButtonAppearance`, the brush properties apply as set.

```xml
<urban:Button Content="Custom" Padding="16,6" CornerRadius="16"
              Background="#FF2B2B2B" Foreground="White"
              MouseEnterBackground="#FF3A3A3A" MousePressedBackground="#FF202020"
              MouseEnterForeground="White" MousePressedForeground="White"/>
```

### Restyling every button

Base a style on `UrbanUI.WPF.FlatButtonUIStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:Button}" BasedOn="{StaticResource UrbanUI.WPF.FlatButtonUIStyle}">
            <Setter Property="CornerRadius" Value="4"/>
            <Setter Property="Padding" Value="12,6"/>
            <Setter Property="MinHeight" Value="32"/>
        </Style>
    </Grid.Resources>
</Grid>
```

## Button

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `ButtonAppearance` | `ButtonAppearance?` | `null` | A ready-made color set. When set, it overrides the brush properties below |
| `CornerRadius` | `CornerRadius` | `0` | Corners |
| `MouseEnterBackground` | `Brush` | Green | Background under the pointer |
| `MouseEnterForeground` | `Brush` | White | Foreground under the pointer |
| `MousePressedBackground` | `Brush` | DarkGreen | Background while pressed |
| `MousePressedForeground` | `Brush` | White | Foreground while pressed |
| `DisabledBackground` | `Brush` | `UrbanUI.Brush.Control.Fill.Disabled` (from the style) | Background while disabled |
| `DisabledForeground` | `Brush` | `UrbanUI.Brush.Text.Disabled` (from the style) | Foreground while disabled |
| `TextStyle` | `TextDecorationCollection` | `null` | Decorations of the text, for example underline |
| `IconPath` | `Geometry` | `null` | Icon. Without one, only the content shows |
| `PressedIconPath` | `Geometry` | `null` | Icon while pressed |
| `IconMargin` | `Thickness` | `0` | Space around the icon |
| `IconColor` | `Brush` | Green | Icon fill |
| `MouseEnterIconColor` | `Brush` | White | Icon fill under the pointer |
| `PressedIconColor` | `Brush` | Gray | Icon fill while pressed |
| `DisabledIconColor` | `Brush` | `UrbanUI.Brush.Text.Disabled` (from the style) | Icon fill while disabled |
| `PathIconWidth` | `double` | `12` | Icon width |
| `PathIconHeight` | `double` | `12` | Icon height |

The green and white defaults only matter without `ButtonAppearance`; set the brushes you need in that case.

### Methods

`SetThemeUI(Theme theme, bool UpdateContentThemes = false)` and `GetTheme()` implement the legacy `ITheme` interface; see [docs/theming.md](../../../../docs/theming.md).

### Events

None of its own; `Click` comes from `ButtonBase`.

## ButtonAppearance

Each appearance maps to theme tokens, so it changes with the theme and the accent.

| Value | Background | Hover | Pressed | Foreground and icon |
|---|---|---|---|---|
| `Primary` | `Accent` | `Accent.Hover` | `Accent.Pressed` | `Accent.Foreground` |
| `Secondary` | transparent | `Control.Subtle.Hover` | `Control.Subtle.Pressed` | `Accent.Text` |
| `Transparent` | transparent | `Control.Subtle.Hover` | `Control.Subtle.Pressed` | `Text.Primary` |
| `Success` | `Status.Success.Background` | `.Background.Hover` | `.Background.Pressed` | `Status.Success.Foreground` |
| `Warning` | `Status.Warning.Background` | `.Background.Hover` | `.Background.Pressed` | `Status.Warning.Foreground` |
| `Danger` | `Status.Danger.Background` | `.Background.Hover` | `.Background.Pressed` | `Status.Danger.Foreground` |
| `Information` | `Status.Info.Background` | `.Background.Hover` | `.Background.Pressed` | `Status.Info.Foreground` |
| `Light` | `Appearance.Light.Background` | `.Background.Hover` | `.Background.Pressed` | `Appearance.Light.Foreground` |
| `Dark` | `Appearance.Dark.Background` | `.Background.Hover` | `.Background.Pressed` | `Appearance.Dark.Foreground` |

All keys start with `UrbanUI.Brush.`. `Light` and `Dark` look the same in every theme on purpose. Before 0.9.0 these were fixed Bootstrap colors; see [docs/migration-0.8.md](../../../../docs/migration-0.8.md).

## Theme tokens and restyling

The appearance tokens above, plus `UrbanUI.Brush.Control.Fill.Disabled`, `UrbanUI.Brush.Text.Disabled` and `UrbanUI.Style.FocusVisual` (the keyboard focus ring). Style `UrbanUI.WPF.FlatButtonUIStyle`, template `FlatButtonControlTemplateStyle`.

## Keyboard and accessibility

- Space and Enter click, as with any button. `IsDefault` and `IsCancel` map Enter and Escape in a window.
- The focus ring shows only for keyboard focus.
- Icon-only buttons need `AutomationProperties.Name` (and a `ToolTip`), since there is no text to read.

## Obsolete aliases

None.

## Related controls

- [Hyperlink](../Hyperlink/README.md): a button that opens a link.
- [PathIconer](../PathIconer/README.md) for icons outside buttons.
- [ContentDialog](../ContentDialog/README.md) for confirmation buttons.
