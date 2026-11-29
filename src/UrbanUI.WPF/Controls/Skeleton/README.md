# Skeleton

A loading placeholder in the shape of the coming content, with an optional shimmer.

## Purpose and when to use it

Use `Skeleton` while a list, a card or a profile loads, so the layout does not jump when the data arrives. Combine shapes to sketch the content: a circle for an avatar, text lines for a title and a subtitle, a rectangle for a picture. Swap the skeleton for the real content when loading ends.

## Namespace and minimal example

`Skeleton` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<StackPanel Orientation="Horizontal" Width="280">
    <urban:Skeleton Shape="Circle" Width="40" Height="40" IsActive="False"/>
    <StackPanel Margin="12,0,0,0" Width="200" VerticalAlignment="Center">
        <urban:Skeleton Shape="TextLine" IsActive="False" Margin="0,0,0,8"/>
        <urban:Skeleton Shape="TextLine" Width="120" HorizontalAlignment="Left" IsActive="False"/>
    </StackPanel>
</StackPanel>
```

<img src="../../../../docs/images/skeleton-light.png" alt="Skeleton in the Light theme" width="328"> <img src="../../../../docs/images/skeleton-dark.png" alt="Skeleton in the Dark theme" width="328">

`IsActive="False"` stops the shimmer; leave it at the default `True` in an app.

## Scenarios

### Switching to the content when it loads

```xml
<Grid>
    <Grid.Resources>
        <BooleanToVisibilityConverter x:Key="BoolToVisibility"/>
    </Grid.Resources>
    <urban:Skeleton Shape="Rectangle" Height="120" Visibility="{Binding IsLoading, Converter={StaticResource BoolToVisibility}}"/>
    <Image Source="{Binding Picture}" Height="120"/>
</Grid>
```

Hide the image the same way, or swap both through a `DataTrigger`.

### Restyling

The fill comes from `UrbanUI.Brush.Skeleton.Base` and the shimmer from `UrbanUI.Color.Skeleton.Highlight`. Base a style on `UrbanUI.WPF.SkeletonStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:Skeleton}" BasedOn="{StaticResource UrbanUI.WPF.SkeletonStyle}">
            <Setter Property="CornerRadius" Value="8"/>
        </Style>
    </Grid.Resources>
</Grid>
```

## Skeleton

A `Control`, not focusable. Set its `Width` and `Height` like any element; `TextLine` picks a low height on its own.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `IsActive` | `bool` | `true` | Whether the shimmer runs |
| `Shape` | `SkeletonShape` | `Rectangle` | Outline |
| `CornerRadius` | `CornerRadius` | `4` | Corners of the `Rectangle` and `TextLine` shapes |

### Events

None.

## SkeletonShape

| Value | Description |
|---|---|
| `Rectangle` | A rectangle with the control's corner radius |
| `Circle` | A circle or pill, as round as the size allows |
| `TextLine` | A short, low bar that stands for a line of text |

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Skeleton.Base` | Fill |
| `UrbanUI.Color.Skeleton.Highlight` | Shimmer band |

Style `UrbanUI.WPF.SkeletonStyle`, template `UrbanUI.WPF.SkeletonTemplate`, template part `PART_Fill`.

## Keyboard and accessibility

- Not focusable.
- The automation peer is a custom element named with the localized `UrbanUI.String.Loading` text.
- The shimmer runs only while the skeleton is loaded, visible and active, and not at all when animations are turned off.

## Obsolete aliases

None.

## Related controls

- [ProgressRing](../ProgressRing/README.md) for a spinner.
- [Avatar](../Avatar/README.md) and [Card](../Card/README.md) for the content that replaces it.
