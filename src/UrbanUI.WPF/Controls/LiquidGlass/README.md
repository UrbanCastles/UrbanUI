# LiquidGlass

A rounded glass panel that blurs and bends the edge of your own content behind it, with a light sheen on the bezel.

## Purpose and when to use it

Use `LiquidGlass` for floating surfaces that sit over rich content: a toolbar over a map, a header over a scrolling feed, a lens over artwork. The glass paints another element of your app (its `BackdropSource`) with a `VisualBrush`, blurs it, bends it near the edge with a small pixel shader and lays a tint and rim on top. It never reads the screen or other windows.

Use it sparingly. Every glass redraws when its source changes, so it suits a few panels per view, not every card in a list. For a see-through window, use `UrbanWindow.Backdrop` instead (see [docs/urbanwindow.md](../../../../docs/urbanwindow.md)); for the full guide, see [docs/glass.md](../../../../docs/glass.md).

## Namespace and minimal example

`LiquidGlass` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<Grid Width="360" Height="180">
    <Border x:Name="GlassScene">
        <Border.Background>
            <LinearGradientBrush StartPoint="0,0" EndPoint="1,1">
                <GradientStop Color="#FF0F6CBD" Offset="0"/>
                <GradientStop Color="#FF8764B8" Offset="0.5"/>
                <GradientStop Color="#FF1AA84E" Offset="1"/>
            </LinearGradientBrush>
        </Border.Background>
        <TextBlock Text="Content behind the glass" FontSize="28" FontWeight="SemiBold" Foreground="White"
                   TextWrapping="Wrap" Margin="24" VerticalAlignment="Center"/>
    </Border>
    <urban:LiquidGlass BackdropSource="{Binding ElementName=GlassScene}"
                       Width="220" Height="96" CornerRadius="48"
                       HorizontalAlignment="Right" VerticalAlignment="Bottom" Margin="0,0,16,16">
        <TextBlock Text="Liquid glass" Style="{DynamicResource UrbanUI.Text.BodyStrong}"
                   HorizontalAlignment="Center" VerticalAlignment="Center"/>
    </urban:LiquidGlass>
</Grid>
```

<img src="../../../../docs/images/liquidglass-light.png" alt="LiquidGlass in the Light theme" width="408"> <img src="../../../../docs/images/liquidglass-dark.png" alt="LiquidGlass in the Dark theme" width="408">

The source and the glass are siblings in the same `Grid`, with the glass on top. That is the shape to start from.

## Scenarios

### A glass header over a scrolling list

Point the glass at the `ScrollViewer` itself. The list scrolls under the header and the glass follows it on every layout pass.

```xml
<Grid Height="320">
    <ScrollViewer x:Name="Feed" VerticalScrollBarVisibility="Auto">
        <ItemsControl ItemsSource="{Binding Stories}" Margin="12,72,12,12">
            <ItemsControl.ItemTemplate>
                <DataTemplate>
                    <Border Margin="0,0,0,8" Padding="12" CornerRadius="8" Background="{DynamicResource UrbanUI.Brush.Surface.Layer}">
                        <TextBlock Text="{Binding Title}"/>
                    </Border>
                </DataTemplate>
            </ItemsControl.ItemTemplate>
        </ItemsControl>
    </ScrollViewer>
    <urban:LiquidGlass BackdropSource="{Binding ElementName=Feed}" Height="56" VerticalAlignment="Top"
                       Margin="8" CornerRadius="16" BlurRadius="18" RefractionDepth="6">
        <TextBlock Text="City feed" Style="{DynamicResource UrbanUI.Text.BodyStrong}" VerticalAlignment="Center"/>
    </urban:LiquidGlass>
</Grid>
```

### Binding the look to settings

Every property is a dependency property, so a settings panel can drive the glass through bindings. Values outside a range are clamped.

```xml
<StackPanel>
    <Slider x:Name="BlurSlider" Minimum="0" Maximum="40" Value="12"/>
    <Slider x:Name="RimSlider" Minimum="0" Maximum="1" Value="0.6"/>
    <urban:LiquidGlass BackdropSource="{Binding ElementName=Scene}" Width="240" Height="120"
                       BlurRadius="{Binding Value, ElementName=BlurSlider}"
                       RimIntensity="{Binding Value, ElementName=RimSlider}"
                       TintOpacity="{Binding GlassTintOpacity}"/>
</StackPanel>
```

### A custom tint and a style for every glass

`Tint` takes any brush. To change all glass panels at once, override the `UrbanUI.Brush.Glass.Tint` token, or base a style on `UrbanUI.WPF.LiquidGlassStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:LiquidGlass}" BasedOn="{StaticResource UrbanUI.WPF.LiquidGlassStyle}">
            <Setter Property="CornerRadius" Value="24"/>
            <Setter Property="BezelWidth" Value="20"/>
            <Setter Property="Tint" Value="#661B2A4A"/>
        </Style>
    </Grid.Resources>
</Grid>
```

### Moving the glass with a transform

The glass re-reads its position on layout passes. When the glass or its source moves only through a `RenderTransform` (a drag, an animation), call `RefreshBackdrop()` after each move.

```csharp
private void OnLensDragDelta(object sender, DragDeltaEventArgs e)
{
    LensTransform.X += e.HorizontalChange;
    LensTransform.Y += e.VerticalChange;
    Lens.RefreshBackdrop();
}
```

## LiquidGlass

A `ContentControl`. The content sits above the tint, inside `Padding` (16 by default). `Background` is the hit-test fill (transparent by default; set it to `null` to let clicks through), and `BorderBrush` and `BorderThickness` draw the rim.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `BackdropSource` | `UIElement` | `null` | The element painted behind the glass. It must be a separate layer, not the glass, an ancestor or a descendant of it |
| `BlurRadius` | `double` | `12` | Gaussian blur of the backdrop in DIPs, 0 to 64. 0 turns the blur off |
| `RefractionDepth` | `double` | `10` | How far the backdrop bends at the outer edge, in DIPs, 0 to 64 |
| `BezelWidth` | `double` | `16` | Width of the curved edge band where the backdrop bends and the rim shines, 0 to 128. 0 turns refraction off |
| `RimIntensity` | `double` | `0.6` | Strength of the sheen on the bezel, 0 to 1 |
| `Tint` | `Brush` | `UrbanUI.Brush.Glass.Tint` (from the style) | Brush laid over the backdrop |
| `TintOpacity` | `double` | `1` | Opacity of the tint layer, 0 to 1. The tint brush carries its own alpha as well |
| `CornerRadius` | `CornerRadius` | `UrbanUI.CornerRadius.Glass` (16, from the style) | Radius of each corner. Negative and non-finite values are rejected |

`NaN` and infinity are rejected with an `ArgumentException` for the `double` properties.

### Methods

| Method | Description |
|---|---|
| `RefreshBackdrop()` | Re-reads the position of the glass over its source. Call it after a move that only changed a `RenderTransform` |

### Events

None beyond those inherited from `ContentControl`.

### Fallback modes

The glass picks its mode on its own and follows system changes while it runs:

| Mode | When | What you see |
|---|---|---|
| Full | The normal case | Blur, edge refraction, tint and rim |
| Frosted | The shader is not available, or `BezelWidth` and `RimIntensity` are both 0 | Blur, tint and rim |
| Flat | Software rendering, no valid source, or a glass smaller than 2 DIPs | Tint and rim |
| Solid | High contrast, or transparency effects turned off in Windows | An opaque `Surface.Layer` panel with a strong outline |

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Glass.Tint` | Default `Tint` |
| `UrbanUI.Brush.Glass.Stroke` | Default rim (`BorderBrush`) |
| `UrbanUI.CornerRadius.Glass` | Default `CornerRadius` |
| `UrbanUI.Brush.Text.Primary` | Default `Foreground` |
| `UrbanUI.Brush.Surface.Layer`, `UrbanUI.Brush.Control.StrokeStrong` | The Solid mode |

The constants are on `UrbanResourceKeys` (`GlassTintBrush`, `GlassStrokeBrush`, `CornerRadiusGlass`). The style is `UrbanUI.WPF.LiquidGlassStyle` and the template `UrbanUI.WPF.LiquidGlassTemplate`. A replacement template must keep the nine parts the control drives: `PART_Root`, `PART_HitArea`, `PART_BackdropHost`, `PART_Refraction`, `PART_BackdropClip`, `PART_Backdrop` (a `Shape`), `PART_Tint`, `PART_Solid` and `PART_Rim`.

**Text on glass.** Use `UrbanUI.Brush.Text.Primary`, the default `Foreground`. The default tint keeps primary text readable over a pure white or pure black backdrop; a lower `TintOpacity` or a lighter tint trades that for transparency.

## Keyboard and accessibility

The glass is not focusable and adds no keys; its content keeps its own keyboard behavior. It has no automation peer of its own, so screen readers see the content directly. In high contrast the glass turns into an opaque panel with a strong outline, so the content keeps the system colors.

## Obsolete aliases

None.

## Related controls

- [Window](../Window/README.md): see-through window materials (`Backdrop`, `BackdropTint`).
- [Card](../Card/README.md) and [SettingsCard](../SettingsCard/README.md): opaque surfaces for content that does not sit over art.
- [docs/glass.md](../../../../docs/glass.md): limits, performance and the shader.
