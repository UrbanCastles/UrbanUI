# Separator

An implicit style for the stock `Separator`: a plain line drawn from the separator's own `Background`, without the default margins and bevel.

## Purpose and when to use it

Every `Separator` inside an app that merges `ControlsDictionary` gets this style. Give it a `Background` from the theme, usually `UrbanUI.Brush.Divider`, and a height or width. Menus have their own separator style in [Menu](../Menu/README.md).

## Namespace and minimal example

The style is implicit, so a stock `Separator` is all you need.

```xml
<StackPanel Width="240">
    <TextBlock Text="Above"/>
    <Separator Height="1" Margin="0,12" Background="{DynamicResource UrbanUI.Brush.Divider}"/>
    <TextBlock Text="Below"/>
</StackPanel>
```

<img src="../../../../docs/images/separator-light.png" alt="Separator in the Light theme" width="288"> <img src="../../../../docs/images/separator-dark.png" alt="Separator in the Dark theme" width="288">

## Scenarios

### A vertical divider

```xml
<StackPanel Orientation="Horizontal" Height="24">
    <TextBlock Text="Left" VerticalAlignment="Center"/>
    <Separator Width="1" Margin="12,0" Background="{DynamicResource UrbanUI.Brush.Divider}"/>
    <TextBlock Text="Right" VerticalAlignment="Center"/>
</StackPanel>
```

### Restyling

Add your own implicit `Separator` style later in the resources, or set `Style` on one separator.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type Separator}">
            <Setter Property="Background" Value="{DynamicResource UrbanUI.Brush.Divider}"/>
            <Setter Property="Height" Value="1"/>
        </Style>
    </Grid.Resources>
</Grid>
```

## Theme tokens and restyling

The style sets no colors: the line is the separator's `Background`, `BorderBrush` and `BorderThickness`. `UrbanUI.Brush.Divider` is the usual choice. It sets `Margin` to `0,1,0,1`, `SnapsToDevicePixels` and `OverridesDefaultStyle`.

## Keyboard and accessibility

Not focusable. Screen readers see a separator element.

## Obsolete aliases

The folder was renamed from `Seperator` to `Separator` in 0.12. The pack URI in Generic.xaml was updated; if your code referenced the old path directly, update it to `Controls/Separator/Separator.xaml`.

## Related controls

- [Menu](../Menu/README.md) for menu separators.
