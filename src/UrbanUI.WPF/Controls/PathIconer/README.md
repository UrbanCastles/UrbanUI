# PathIconer

A small control that draws a geometry as an icon, using either stroke or fill rendering.

## Purpose and when to use it

Use `PathIconer` for vector icons from path data (SVG `d` strings, icon fonts exported to paths). It centers the geometry and keeps its aspect ratio inside the control's size.

By default, `PathIconer` uses `RenderMode="Auto"`, which automatically detects whether to use stroke or fill based on the geometry. Line-based icons like `UrbanIcons` (open figures or negligible fill area) render with stroke; filled icons render with fill. You can override this with `RenderMode="Stroke"` or `RenderMode="Fill"`. The `Fill` property follows `UrbanUI.Brush.Text.Primary` unless you set it.

## Namespace and minimal example

`PathIconer` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<StackPanel Orientation="Horizontal">
    <!-- Auto mode: stroke for line geometries like UrbanIcons -->
    <urban:PathIconer DataPath="{x:Static urban:UrbanIcons.Settings}"
                      Width="24" Height="24" Margin="0,0,16,0"/>
    
    <!-- Explicit fill mode for solid icons -->
    <urban:PathIconer DataPath="M12,21 C12,21 3,14 3,8.5 A4.5,4.5 0 0 1 12,6.5 A4.5,4.5 0 0 1 21,8.5 C21,14 12,21 12,21 Z"
                      RenderMode="Fill"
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

The `UrbanIcons` geometries are line-based icons. `PathIconer` renders them correctly by default using stroke in Auto mode.

```xml
<urban:PathIconer DataPath="{x:Static urban:UrbanIcons.Home}" Width="20" Height="20"/>
```

### Filled icons

For solid fill icons, set `RenderMode="Fill"`.

```xml
<urban:PathIconer DataPath="M12,2 L15,9 L22,9.5 L16.5,14 L18.5,21 L12,17 L5.5,21 L7.5,14 L2,9.5 L9,9 Z"
                  RenderMode="Fill" Width="24" Height="24"/>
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

## IconRenderMode

The `IconRenderMode` enum controls how the geometry is rendered:

| Value | Behavior |
|---|---|
| `Auto` | Detects stroke vs fill from the geometry. Open figures or negligible fill area use stroke; otherwise uses fill. This is the default. |
| `Fill` | Always uses fill to render the geometry. Use for solid icons. |
| `Stroke` | Always uses stroke with round caps and joins. Use for line-based icons when Auto detection does not give the desired result. |

Auto mode works by checking if the geometry has an area less than 1.0 (pure lines) or contains any open `PathFigure`. UrbanIcons are designed as outline shapes and Auto mode correctly detects them as stroke-based.

## PathIconer

A `Control`.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `DataPath` | `Geometry` | `null` | The geometry to draw |
| `Fill` | `Brush` | `UrbanUI.Brush.Text.Primary` (from the style) | Icon color. Used as stroke color when rendering with stroke |
| `RenderMode` | `IconRenderMode` | `Auto` | How to render the geometry: Auto, Fill, or Stroke |
| `EffectiveUseStroke` | `bool` | (computed) | Read-only. Whether the icon is currently rendered using stroke. Computed from `RenderMode` and the geometry |
| `Stroke` | `Brush` | `null` | Explicit stroke brush (falls back to `Fill` when null) |
| `StrokeThickness` | `double` | `1.5` | Stroke width when rendering with stroke |
| `UseStroke` | `bool` | (n/a) | Obsolete. Use `RenderMode` instead. Setting true maps to `RenderMode="Stroke"`; false maps to `RenderMode="Fill"` |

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

| Obsolete | Use instead |
|---|---|
| `UseStroke` | `RenderMode`. Setting `UseStroke="True"` maps to `RenderMode="Stroke"`; `UseStroke="False"` maps to `RenderMode="Fill"`. For auto-detection, use `RenderMode="Auto"` (the default). |

## Related controls

- [Button](../Button/README.md) (`IconPath`) and [Menu](../Menu/README.md) (`SideBarMenuItem.IconPath`), which use `PathIconer` inside.
