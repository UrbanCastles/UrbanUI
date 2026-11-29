# ClipBorder

A `Border` that clips its child to its own rounded corners.

## Purpose and when to use it

A plain `Border` with a `CornerRadius` rounds its background, but a child (an image, a video, a colored panel) still draws over the corners. `ClipBorder` clips the child to the same rounded shape, so pictures and headers inside a rounded card stay inside it.

## Namespace and minimal example

`ClipBorder` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:ClipBorder CornerRadius="16" Width="320" Height="80" Background="{DynamicResource UrbanUI.Brush.Accent}">
    <Grid>
        <Grid.ColumnDefinitions>
            <ColumnDefinition Width="120"/>
            <ColumnDefinition/>
        </Grid.ColumnDefinitions>
        <Rectangle Fill="{DynamicResource UrbanUI.Brush.Accent.Pressed}"/>
    </Grid>
</urban:ClipBorder>
```

<img src="../../../../docs/images/clipborder-light.png" alt="ClipBorder in the Light theme" width="368"> <img src="../../../../docs/images/clipborder-dark.png" alt="ClipBorder in the Dark theme" width="368">

The darker rectangle reaches the corner and is clipped by it.

## Scenarios

### A rounded picture

```xml
<urban:ClipBorder CornerRadius="12" Width="240" Height="135">
    <Image Source="{Binding Cover}" Stretch="UniformToFill"/>
</urban:ClipBorder>
```

### Restyling

The clip is set by `UrbanUI.WPF.ClipBorderStyle` (a `Border` style that binds `Clip` through `BorderClipConverter`). You can apply that style to a plain `Border` too.

```xml
<Border CornerRadius="8" Style="{StaticResource UrbanUI.WPF.ClipBorderStyle}" Width="200" Height="100">
    <Rectangle Fill="{DynamicResource UrbanUI.Brush.Accent}" Margin="-20"/>
</Border>
```

## ClipBorder

A `Border`. It declares no properties or events of its own: `CornerRadius`, `Background`, `BorderBrush`, `BorderThickness` and `Padding` come from `Border`. The clip follows the size and the corner radius as they change.

## Theme tokens and restyling

None of its own. Style `UrbanUI.WPF.ClipBorderStyle`.

## Keyboard and accessibility

A layout element: not focusable and not seen by screen readers; its content is.

## Obsolete aliases

None.

## Related controls

- [Card](../Card/README.md), which rounds its image area, and [LiquidGlass](../LiquidGlass/README.md), which clips its backdrop the same way.
