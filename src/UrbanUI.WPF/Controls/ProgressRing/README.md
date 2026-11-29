# ProgressRing

A circular progress indicator that spins while the duration is unknown, or fills to show a value.

## Purpose and when to use it

Use `ProgressRing` for short waits where a bar would be too heavy: a button that is saving, a card that is loading, a page that fetches data. It is a `RangeBase`, so a determinate ring uses `Minimum`, `Maximum` (100 by default) and `Value`.

For a placeholder that shows the shape of the coming content, use [Skeleton](../Skeleton/README.md).

## Namespace and minimal example

`ProgressRing` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:ProgressRing Width="40" Height="40" IsIndeterminate="False" Value="65"/>
```

<img src="../../../../docs/images/progressring-light.png" alt="ProgressRing in the Light theme" width="88"> <img src="../../../../docs/images/progressring-dark.png" alt="ProgressRing in the Dark theme" width="88">

## Scenarios

### Busy while loading

`IsActive` collapses the ring when false, so bind it to your busy flag.

```xml
<StackPanel Orientation="Horizontal">
    <urban:ProgressRing IsActive="{Binding IsLoading}" Width="20" Height="20" RingThickness="2"/>
    <TextBlock Text="Loading files" Margin="8,0,0,0" VerticalAlignment="Center"/>
</StackPanel>
```

### Showing progress

```xml
<urban:ProgressRing IsIndeterminate="False" Minimum="0" Maximum="{Binding TotalFiles}" Value="{Binding CopiedFiles}" Width="48" Height="48"/>
```

### Restyling

The arc uses `Foreground`. Base a style on `UrbanUI.WPF.ProgressRingStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:ProgressRing}" BasedOn="{StaticResource UrbanUI.WPF.ProgressRingStyle}">
            <Setter Property="Foreground" Value="{DynamicResource UrbanUI.Brush.Status.Success.Foreground}"/>
        </Style>
    </Grid.Resources>
</Grid>
```

## ProgressRing

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `IsIndeterminate` | `bool` | `true` | Whether the ring spins without showing a value |
| `IsActive` | `bool` | `true` | Whether the ring is shown and animating. False collapses it |
| `RingThickness` | `double` | `4` | Stroke thickness, drawn at most half the diameter |

From `RangeBase`: `Minimum` (0), `Maximum` (100 here) and `Value`. `Width` and `Height` default to 32. The ring is not focusable.

### Events

None of its own; `ValueChanged` comes from `RangeBase`.

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Accent` | Default `Foreground` (the arc) |

Style `UrbanUI.WPF.ProgressRingStyle`, template `UrbanUI.WPF.ProgressRingTemplate`, template part `PART_Arc` (a `Path`).

## Keyboard and accessibility

- Not focusable.
- The automation peer is a `ProgressBar` with a read-only range value pattern (`Value`, `Minimum` and `Maximum`).
- With animations turned off, an indeterminate ring shows a still arc.

## Obsolete aliases

None.

## Related controls

- [Skeleton](../Skeleton/README.md) for loading placeholders.
- [InfoBar](../InfoBar/README.md) to report the result.
