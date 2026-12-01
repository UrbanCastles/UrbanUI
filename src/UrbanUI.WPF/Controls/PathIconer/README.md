# PathIconer

A small control that draws a geometry as an icon, using either stroke or fill rendering.

## Purpose and when to use it

Use `PathIconer` for vector icons from path data (SVG `d` strings, icon fonts exported to paths). It centers the geometry and keeps its aspect ratio inside the control's size.

By default, `PathIconer` uses stroke-based rendering (`UseStroke="True"`), which works with line-based icons like `UrbanIcons`. Set `UseStroke="False"` for filled icons. The `Fill` property follows `UrbanUI.Brush.Text.Primary` unless you set it.

## Namespace and minimal example

`PathIconer` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<StackPanel Orientation="Horizontal">
    <!-- Stroke-based icon (default for line geometries like UrbanIcons) -->
    <urban:PathIconer DataPath="{x:Static urban:UrbanIcons.Settings}"
                      Width="24" Height="24" Margin="0,0,16,0"/>
    
    <!-- Filled icon -->
    <urban:PathIconer DataPath="M12,21 C12,21 3,14 3,8.5 A4.5,4.5 0 0 1 12,6.5 A4.5,4.5 0 0 1 21,8.5 C21,14 12,21 12,21 Z"
                      UseStroke="False"
                      Fill="{DynamicResource UrbanUI.Brush.Status.Danger.Foreground}"
                      Width="{DynamicResource UrbanUI.Size.Icon.Large}" Height="{DynamicResource UrbanUI.Size.Icon.Large}"/>
</StackPanel>
```

<img src="../../../../docs/images/pathiconer-light.png" alt="PathIconer in the Light theme" width="112"> <img src="../../../../docs/images/pathiconer-dark.png" alt="PathIconer in the Dark theme" width="112">

## Scenarios

### Icons from a view model

`DataPath` is a `Geometry`; XAML converts path strings, and code can use `Geometry.Parse`.

```xml
<urban:PathIconer DataPath="{Binding StatusIcon}" Fill="{Binding StatusBrush}" Width="16" Height="16"/>
```

### UrbanIcons

The `UrbanIcons` geometries are line-based icons. `PathIconer` renders them correctly by default using stroke.

```xml
<urban:PathIconer DataPath="{x:Static urban:UrbanIcons.Home}" Width="20" Height="20"/>
```

### Filled icons

For solid fill icons, set `UseStroke="False"`.

```xml
<urban:PathIconer DataPath="M12,2 L15,9 L22,9.5 L16.5,14 L18.5,21 L12,17 L5.5,21 L7.5,14 L2,9.5 L9,9 Z"
                  UseStroke="False" Width="24" Height="24"/>
```

### Sizes and restyling

Use the `UrbanUI.Size.Icon.Small`, `.Medium` and `.Large` tokens (16, 20 and 24) to keep icons consistent. Base a style on `UrbanUI.WPF.PathIconerStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:PathIconer}" BasedOn="{StaticResource UrbanUI.WPF.PathIconerStyle}">
            <Setter Property="Width" Value="{DynamicResource UrbanUI.Size.Icon.Medium}"/>
            <Setter Property="Height" Value="{DynamicResource UrbanUI.Size.Icon.Medium}"/>
            <Setter Property="Fill" Value="{DynamicResource UrbanUI.Brush.Accent.Text}"/>
        </Style>
    </Grid.Resources>
</Grid>
```

## PathIconer

A `Control`.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `DataPath` | `Geometry` | `null` | The geometry to draw |
| `Fill` | `Brush` | `UrbanUI.Brush.Text.Primary` (from the style) | Icon color. Used as stroke color when `UseStroke` is true |
| `UseStroke` | `bool` | `true` | When true, draws with stroke for line-based icons; when false, draws with fill |
| `Stroke` | `Brush` | `null` | Explicit stroke brush (falls back to `Fill` when null) |
| `StrokeThickness` | `double` | `1.4` | Stroke width when `UseStroke` is true |

### Events

None.

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Text.Primary` | Default `Fill` |
| `UrbanUI.Size.Icon.Small`, `.Medium`, `.Large` | Suggested sizes |

Style `UrbanUI.WPF.PathIconerStyle`, template `UrbanUI.WPF.PathIconControlTemplateStyle`. Before 0.9.0, `Fill` was white by default; see [docs/migration-0.8.md](../../../../docs/migration-0.8.md).

## Keyboard and accessibility

- Not a tab stop.
- An icon that carries meaning needs a text label next to it or `AutomationProperties.Name`.

## Obsolete aliases

None.

## Related controls

- [Button](../Button/README.md) (`IconPath`) and [Menu](../Menu/README.md) (`SideBarMenuItem.IconPath`), which use `PathIconer` inside.
