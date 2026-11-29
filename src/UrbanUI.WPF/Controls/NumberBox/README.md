# NumberBox

A numeric input with spin buttons, range limits, keyboard stepping and a display format.

## Purpose and when to use it

Use `NumberBox` for quantities, sizes, percentages and other numbers the user types or nudges. It parses with the current culture, keeps the value inside `Minimum` and `Maximum`, and formats it with `NumberFormat` when the box loses focus or the user presses Enter. An empty box means "no value" (`NaN`).

For a value picked on a scale with no need for an exact number, a styled `Slider` is often better (see [native controls](../../../../docs/native-controls.md)).

## Namespace and minimal example

`NumberBox` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:NumberBox Header="Quantity" Value="12" Minimum="0" Maximum="99" Width="200"/>
```

<img src="../../../../docs/images/numberbox-light.png" alt="NumberBox in the Light theme" width="248"> <img src="../../../../docs/images/numberbox-dark.png" alt="NumberBox in the Dark theme" width="248">

## Scenarios

### Binding a value

`Value` binds two-way by default. Bind a `double` (or a `double?` through a converter of your own); typed text that does not parse is reverted on Enter or when focus leaves.

```xml
<urban:NumberBox Header="Font size" Value="{Binding FontSize}" Minimum="8" Maximum="72" SmallChange="1" LargeChange="8"/>
```

### Formats, wrap-around and no spin buttons

```xml
<StackPanel>
    <urban:NumberBox Header="Discount" Value="0.15" Minimum="0" Maximum="1" SmallChange="0.05" NumberFormat="P0"/>
    <urban:NumberBox Header="Hour" Value="23" Minimum="0" Maximum="23" IsWrapEnabled="True"/>
    <urban:NumberBox Header="Port" PlaceholderText="8080" SpinButtonPlacement="Hidden"/>
</StackPanel>
```

`IsWrapEnabled` jumps from `Maximum` to `Minimum` (and back) when stepping past a limit; it needs finite limits.

### Reacting to changes and restyling

`ValueChanged` is a bubbling `RoutedPropertyChangedEventHandler<double>`. Base a style on `UrbanUI.WPF.NumberBoxStyle`.

```csharp
private void OnQuantityChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
{
    TotalText.Text = double.IsNaN(e.NewValue) ? "-" : (e.NewValue * UnitPrice).ToString("C");
}
```

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:NumberBox}" BasedOn="{StaticResource UrbanUI.WPF.NumberBoxStyle}">
            <Setter Property="CornerRadius" Value="8"/>
        </Style>
    </Grid.Resources>
</Grid>
```

## NumberBox

A `Control` with a text box and two spin buttons.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Value` | `double` | `NaN` | The value. `NaN` means none. Kept between `Minimum` and `Maximum`. Binds two-way by default |
| `Minimum` | `double` | negative infinity | Lowest allowed value. `NaN` is rejected |
| `Maximum` | `double` | positive infinity | Highest allowed value. Raised to `Minimum` when lower; `NaN` is rejected |
| `SmallChange` | `double` | `1` | Step of the arrow keys and spin buttons. Must be greater than zero |
| `LargeChange` | `double` | `10` | Step of Page Up and Page Down. Must be greater than zero |
| `NumberFormat` | `string` | `G` | .NET numeric format string used to display the value |
| `IsWrapEnabled` | `bool` | `false` | Whether stepping past a limit jumps to the other limit |
| `SpinButtonPlacement` | `NumberBoxSpinButtonPlacement` | `Inline` | Where the spin buttons appear |
| `Header` | `object` | `null` | Content above the box |
| `PlaceholderText` | `string` | `null` | Hint shown while the box is empty |
| `CornerRadius` | `CornerRadius` | `4` | Corners of the box |

### Events

| Event | Arguments | Description |
|---|---|---|
| `ValueChanged` | `RoutedPropertyChangedEventArgs<double>` | Bubbling routed event raised when `Value` changes |

## NumberBoxSpinButtonPlacement

| Value | Description |
|---|---|
| `Hidden` | No spin buttons |
| `Inline` | Spin buttons inside the box, at its end |

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Control.Fill`, `.Fill.Hover`, `.Fill.Pressed`, `.Fill.Disabled` | Box and spin button fills |
| `UrbanUI.Brush.Control.StrokeStrong`, `UrbanUI.Brush.Accent` | Outline and the focus underline |
| `UrbanUI.Brush.Text.Primary`, `.Text.Secondary`, `.Text.Disabled` | Value, placeholder and disabled text |
| `UrbanUI.Size.ControlHeight`, `UrbanUI.CornerRadius.Small` | Height and the spin button corners |
| `UrbanUI.Style.ScrollViewer` | Text area |
| `UrbanUI.String.Increase`, `UrbanUI.String.Decrease` | Accessible names of the spin buttons |

Styles: `UrbanUI.WPF.NumberBoxStyle`, `UrbanUI.WPF.NumberBoxTemplate` and `UrbanUI.WPF.NumberBoxSpinButtonStyle`. Template parts: `PART_TextBox`, `PART_UpButton` and `PART_DownButton`.

## Keyboard and accessibility

- Up and Down step by `SmallChange`, Page Up and Page Down by `LargeChange`.
- Enter commits the typed text; Escape restores the text of the current value.
- The automation peer is a `Spinner` with the range value pattern, named after the `Header`, so screen readers read and set the value.

## Obsolete aliases

None.

## Related controls

- [TextField](../TextField/README.md) for text.
- [ToggleSwitch](../ToggleSwitch/README.md) for on and off settings.
- [SettingsCard](../SettingsCard/README.md) to place a number box in a settings row.
