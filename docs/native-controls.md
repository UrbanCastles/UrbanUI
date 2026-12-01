# Styled stock controls

UrbanUI ships styles for the stock WPF controls, so a `CheckBox` or a `ComboBox` next to UrbanUI controls looks like part of the same app. They are off by default, so an existing app does not change when it adds the library.

## Turning them on

Set `StyleNativeControls="True"` on `ControlsDictionary` to style every stock control of the list below in the whole app:

```xml
<Application xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:urban="https://github.com/UrbanCastles/UrbanUI">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <urban:ControlsDictionary Theme="Dark" StyleNativeControls="True"/>
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

Without the flag, use the keyed styles one by one. They are always available once `ControlsDictionary` is merged:

```xml
<StackPanel>
    <CheckBox Content="Remember me" Style="{StaticResource UrbanUI.Style.CheckBox}"/>
    <ComboBox Style="{StaticResource UrbanUI.Style.ComboBox}" Width="200"/>
</StackPanel>
```

To base your own style on one, use `BasedOn`:

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type CheckBox}" BasedOn="{StaticResource UrbanUI.Style.CheckBox}">
            <Setter Property="Margin" Value="0,0,0,8"/>
        </Style>
    </Grid.Resources>
</Grid>
```

The styles keep the stock behavior: the same properties, events, keys and automation peers. Only the look changes. Every color comes from the theme tokens (see [theming.md](theming.md)), so the controls follow Dark, Light, High Contrast and the accent at run time.

| Control | Keyed style |
|---|---|
| `CheckBox` | `UrbanUI.Style.CheckBox` |
| `RadioButton` | `UrbanUI.Style.RadioButton` |
| `ComboBox` and `ComboBoxItem` | `UrbanUI.Style.ComboBox`, `UrbanUI.Style.ComboBoxItem` |
| `Slider` | `UrbanUI.Style.Slider` |
| `ProgressBar` | `UrbanUI.Style.ProgressBar` |
| `ToolTip` | `UrbanUI.Style.ToolTip` |
| `ListBox` and `ListBoxItem` | `UrbanUI.Style.ListBox`, `UrbanUI.Style.ListBoxItem` |
| `Expander` | `UrbanUI.Style.Expander` |
| `TextBox` | `UrbanUI.Style.TextBox` |
| `PasswordBox` | `UrbanUI.Style.PasswordBox` |
| `ScrollViewer` and `ScrollBar` | `UrbanUI.Style.ScrollViewer`, `UrbanUI.Style.ScrollBar` |
| `RepeatButton` | `UrbanUI.Style.RepeatButton.Transparent` (keyed only, used by the slider) |

## CheckBox

A 20 DIP box with the accent fill and a check mark while checked, and a dash for the indeterminate state.

```xml
<StackPanel>
    <CheckBox Content="Send me updates" IsChecked="{Binding WantsUpdates}" Style="{StaticResource UrbanUI.Style.CheckBox}"/>
    <CheckBox Content="Select all" IsThreeState="True" IsChecked="{x:Null}" Style="{StaticResource UrbanUI.Style.CheckBox}"/>
</StackPanel>
```

Tokens: `Brush.Accent`, `Brush.Accent.Hover` and `Brush.Accent.Foreground` (checked), `Brush.Control.Fill` with `.Hover`, `.Pressed` and `.Disabled`, `Brush.Control.StrokeStrong` (the box outline), `Brush.Text.Primary` and `Brush.Text.Disabled`, `CornerRadius.Small`. Keyboard: Space toggles; the focus ring is `UrbanUI.Style.FocusVisual`.

## RadioButton

A round button with an accent dot while checked. Group buttons with `GroupName` as usual.

```xml
<StackPanel>
    <RadioButton Content="Small" GroupName="Size" Style="{StaticResource UrbanUI.Style.RadioButton}"/>
    <RadioButton Content="Large" GroupName="Size" IsChecked="True" Style="{StaticResource UrbanUI.Style.RadioButton}"/>
</StackPanel>
```

Tokens: as the check box, without the corner radius. Keyboard: Space checks, arrow keys move within the group.

## ComboBox

A field-like box with a chevron and a rounded drop-down on `Surface.Overlay`. Editable combo boxes get an inner text box in the same style, and the drop-down scrolls with the thin UrbanUI bars.

```xml
<ComboBox ItemsSource="{Binding Languages}" SelectedItem="{Binding Language}" Width="220" Style="{StaticResource UrbanUI.Style.ComboBox}"/>
```

Tokens: `Brush.Control.Fill` with `.Hover` and `.Pressed`, `Brush.Control.StrokeStrong` and `Brush.Control.Stroke`, `Brush.Surface.Overlay`, `Brush.Text.Primary`, `.Secondary` and `.Disabled`, `CornerRadius.Control` and `CornerRadius.Overlay`, `Size.ControlHeight`. Items use `UrbanUI.Style.ComboBoxItem` (`Brush.Accent.Subtle` for the selected item, `Brush.Accent` for its marker). Keyboard: Alt+Down or F4 opens the list, arrow keys select, Enter closes.

## Slider

A thin track with an accent fill up to a round thumb.

```xml
<Slider Minimum="0" Maximum="100" Value="{Binding Volume}" Width="200" Style="{StaticResource UrbanUI.Style.Slider}"/>
```

Tokens: `Brush.Accent` with `.Hover` and `.Pressed` (fill and thumb), `Brush.Control.StrokeStrong` (the track), `Brush.Surface.Overlay` and `Brush.Control.Stroke` (the thumb ring), `Brush.Text.Disabled`. Keyboard: arrow keys step by `SmallChange`, Page Up and Page Down by `LargeChange`, Home and End jump to the ends.

## ProgressBar

A thin rounded bar with an accent fill, determinate or indeterminate.

```xml
<ProgressBar Value="{Binding Percent}" Height="4" Width="240" Style="{StaticResource UrbanUI.Style.ProgressBar}"/>
```

Tokens: `Brush.Accent` (fill) and `Brush.Control.StrokeStrong` (track). Not focusable. For a round indicator, see [ProgressRing](../src/UrbanUI.WPF/Controls/ProgressRing/README.md).

## ToolTip

A rounded tooltip on `Surface.Overlay` with caption-size text.

```xml
<Button Content="Help" ToolTip="Opens the documentation">
    <Button.Resources>
        <Style TargetType="{x:Type ToolTip}" BasedOn="{StaticResource UrbanUI.Style.ToolTip}"/>
    </Button.Resources>
</Button>
```

Tokens: `Brush.Surface.Overlay`, `Brush.Control.Stroke`, `Brush.Text.Primary`, `CornerRadius.Control`, `FontSize.Caption`.

## ListBox

A rounded list on `Surface.Layer` with item hover and an accent selection marker. It scrolls with the thin UrbanUI bars.

```xml
<ListBox ItemsSource="{Binding Folders}" Height="160" Width="240" Style="{StaticResource UrbanUI.Style.ListBox}"/>
```

Tokens: `Brush.Surface.Layer`, `Brush.Control.Stroke`, `Brush.Text.Primary`, `CornerRadius.Control`; items (`UrbanUI.Style.ListBoxItem`) use `Brush.Control.Fill.Hover`, `Brush.Accent.Subtle`, `Brush.Accent` and `Brush.Text.Disabled`. Keyboard: the stock list keys, with the focus ring on the focused item.

## Expander

A header row with a chevron over a `Surface.Layer` panel. All four `ExpandDirection` values work, and the arrow can sit on either side.

```xml
<Expander Header="Details" IsExpanded="True" Width="240" Style="{StaticResource UrbanUI.Style.Expander}">
    <TextBlock Text="Expander content" Margin="12"/>
</Expander>
```

Tokens: `Brush.Surface.Layer`, `Brush.Control.Stroke`, `Brush.Control.Fill.Hover`, `Brush.Control.Fill.Pressed`, `Brush.Text.Primary`, `.Secondary` and `.Disabled`, `CornerRadius.Control`. The header is a tab stop and Space toggles it. The `ExpanderAssist` attached properties (`HeaderBackground`, `HeaderForeground`, `HeaderHoverBackground`, `HeaderPressedBackground`, `ArrowBrush`, `ArrowPosition`, `ContentBackground`, `CornerRadius`, `HeaderPadding`, `ContentPadding`) restyle a stock Expander. The stock one does not animate. For animation, Enter to toggle and the same properties as ordinary properties, use `urban:Expander` (see [Expander](../src/UrbanUI.WPF/Controls/Expander/README.md)). It replaces `CollapsibleStackPane`.

## TextBox and PasswordBox

Field-like boxes with a strong outline and an accent underline while focused, the same look as [TextField](../src/UrbanUI.WPF/Controls/TextField/README.md).

```xml
<StackPanel Width="240">
    <TextBox Text="{Binding UserName, UpdateSourceTrigger=PropertyChanged}" Style="{StaticResource UrbanUI.Style.TextBox}" Margin="0,0,0,8"/>
    <PasswordBox Style="{StaticResource UrbanUI.Style.PasswordBox}"/>
</StackPanel>
```

Tokens: `Brush.Control.Fill` with `.Hover` and `.Disabled`, `Brush.Control.StrokeStrong`, `Brush.Accent` (underline), `Brush.Text.Primary` and `Brush.Text.Disabled`, `CornerRadius.Control`, `Size.ControlHeight`. For a header, helper text or errors, use `TextField`.

## ScrollViewer and ScrollBar

Thin overlay scroll bars that grow under the pointer. With `StyleNativeControls`, every stock `ScrollViewer` and `ScrollBar` in the app uses them; every [UrbanWindow](../src/UrbanUI.WPF/Controls/Window/README.md) applies them to its own content even without the flag (`UseModernScrollBars`).

```xml
<ScrollViewer Style="{StaticResource UrbanUI.Style.ScrollViewer}" Height="200">
    <StackPanel/>
</ScrollViewer>
```

Tokens and details: [ScrollBar](../src/UrbanUI.WPF/Controls/ScrollBar/README.md).

## Obsolete aliases

None of the styled stock controls has obsolete names.

## Related guides

- [getting-started.md](getting-started.md) and [theming.md](theming.md).
