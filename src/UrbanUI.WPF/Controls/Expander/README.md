# Expander
A header that expands and collapses the content under it. It derives from the stock `Expander`, takes its colors from theme tokens, and lets you change the header, arrow, content, border and animation without a new template.
## Purpose and when to use it
Use `Expander` for "Advanced options" sections, grouped settings and any block the user opens on demand. It replaces [CollapsibleStackPane](../CollapsibleStackPane/README.md), which is deprecated. Because it derives from `System.Windows.Controls.Expander`, `IsExpanded`, `Header`, `HeaderTemplate`, `ExpandDirection` and the `Expanded` and `Collapsed` events work as usual. A stock `Expander` with `UrbanUI.Style.Expander` (or the implicit styles) has the same look, and takes the same properties as `ExpanderAssist` attached properties.
## Namespace and minimal example
`Expander` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).
```xml
<urban:Expander Header="Advanced options" IsExpanded="True" Width="320">
    <TextBlock Text="Content of the section." TextWrapping="Wrap"/>
</urban:Expander>
```
<img src="../../../../docs/images/expander-light.png" alt="Expander in the Light theme" width="368"> <img src="../../../../docs/images/expander-dark.png" alt="Expander in the Dark theme" width="368">
## Scenarios
### Custom colors
Set a brush to replace the token. `ClearValue` returns to the token.
```xml
<urban:Expander Header="Reports"
                HeaderBackground="#33007ACC"
                HeaderHoverBackground="#55007ACC"
                HeaderPressedBackground="#77007ACC"
                ArrowBrush="#007ACC"
                ContentBackground="#11007ACC"
                BorderBrush="#007ACC"
                CornerRadius="8">
    <TextBlock Text="Daily and monthly reports."/>
</urban:Expander>
```
### Arrow on the left
```xml
<urban:Expander Header="Filters" ArrowPosition="Left" IsExpanded="True">
    <TextBlock Text="Filter options."/>
</urban:Expander>
```
### No animation
`IsAnimated="False"` changes state at once. The animation also stays off when `ThemeManager.AnimationsEnabled` is false. Use `AnimationDuration` for a slower or faster motion.
```xml
<urban:Expander Header="Details" IsAnimated="False">
    <TextBlock Text="Shown without motion."/>
</urban:Expander>
<urban:Expander Header="Slow" AnimationDuration="0:0:0.4">
    <TextBlock Text="Opens in 400 ms."/>
</urban:Expander>
```
### Expand direction
All four `ExpandDirection` values lay out the header and the arrow for that side.
```xml
<urban:Expander Header="Up" ExpandDirection="Up">
    <TextBlock Text="Opens upward."/>
</urban:Expander>
<urban:Expander Header="Right" ExpandDirection="Right">
    <TextBlock Text="Opens to the right."/>
</urban:Expander>
```
### A header template
```xml
<urban:Expander IsExpanded="True">
    <urban:Expander.Header>
        <StackPanel Orientation="Horizontal">
            <urban:Badge Value="3"/>
            <TextBlock Text="Alerts" Margin="8,0,0,0"/>
        </StackPanel>
    </urban:Expander.Header>
    <TextBlock Text="Three alerts."/>
</urban:Expander>
```
### The stock Expander
A stock `Expander` styled with `UrbanUI.Style.Expander` takes the same values as attached properties. It does not animate and does not toggle on Enter; `IsAnimated` and `AnimationDuration` apply to `urban:Expander` only.
```xml
<Expander Header="Stock" Style="{StaticResource UrbanUI.Style.Expander}"
          urban:ExpanderAssist.HeaderBackground="#33007ACC"
          urban:ExpanderAssist.ArrowPosition="Left">
    <TextBlock Text="Same template as urban:Expander."/>
</Expander>
```
In code:
```csharp
private void Customize(UrbanUI.WPF.Controls.Expander expander)
{
    expander.HeaderBackground = Brushes.SteelBlue;
    expander.ArrowPosition = ExpanderArrowPosition.Left;
    expander.AnimationDuration = new Duration(TimeSpan.FromMilliseconds(300));
}
```
### Moving from CollapsibleStackPane
| CollapsibleStackPane | Expander |
|---|---|
| `Text` | `Header` |
| `IsExpanded` (default `true`) | `IsExpanded` (default `false`, set it explicitly) |
| `AnimationSpeed="250"` (milliseconds) | `AnimationDuration="0:0:0.25"` |
| legacy `ItemBackground` of the header | `HeaderBackground` |
| legacy `ItemForeground` of the header | `HeaderForeground` |
| hover color of the header | `HeaderHoverBackground` |
| `Background` of the pane | `ContentBackground` |
| `SetThemeUI`, `UpdateControllerTheme`, `UpdateContentThemes`, `GetTheme` | none. Tokens follow `ThemeManager`; update `ITheme` content in your page |
See [migration-0.9.md](../../../../docs/migration-0.9.md) for a before and after.
## Expander
`Expander : System.Windows.Controls.Expander`. Every property below is a dependency property. Unset values resolve to the token in the table.
### Properties
| Property | Type | Default | Description |
|---|---|---|---|
| `HeaderBackground` | `Brush` | `Transparent` | Background of the header row |
| `HeaderForeground` | `Brush` | the control's `Foreground` (`UrbanUI.Brush.Text.Primary` by default) | Foreground of the header content. Leave it unset to follow `Foreground` |
| `HeaderHoverBackground` | `Brush` | `UrbanUI.Brush.Control.Fill.Hover` | Header background under the pointer |
| `HeaderPressedBackground` | `Brush` | `UrbanUI.Brush.Control.Fill.Pressed` | Header background while pressed |
| `ArrowBrush` | `Brush` | `UrbanUI.Brush.Text.Secondary` | Stroke of the arrow |
| `ArrowPosition` | `ExpanderArrowPosition` | `Right` | Side of the header with the arrow |
| `ContentBackground` | `Brush` | `Transparent` | Background behind the content |
| `CornerRadius` | `CornerRadius` | `UrbanUI.CornerRadius.Control` | Corner radius of the border and header |
| `HeaderPadding` | `Thickness` | `12,4` | Padding of the header row |
| `ContentPadding` | `Thickness` | `12,4,12,12` | Padding around the content |
| `IsAnimated` | `bool` | `true` | Animate expand and collapse |
| `AnimationDuration` | `Duration` | `UrbanUI.Duration.Normal` | Length of the animation |
`Background` (`UrbanUI.Brush.Surface.Layer`), `BorderBrush` (`UrbanUI.Brush.Control.Stroke`) and `BorderThickness` (`1`) are the stock properties, set by the style.
### Events
The stock `Expanded` and `Collapsed` events. They are raised when `IsExpanded` changes, before the animation ends.
## ExpanderAssist
A static class with the same properties as attached properties: `HeaderBackground`, `HeaderForeground`, `HeaderHoverBackground`, `HeaderPressedBackground`, `ArrowBrush`, `ArrowPosition`, `ContentBackground`, `CornerRadius`, `HeaderPadding`, `ContentPadding`, `IsAnimated` and `AnimationDuration`. Each has a `Get` and a `Set` method, for example `ExpanderAssist.GetHeaderBackground` and `ExpanderAssist.SetHeaderBackground`. `Expander` exposes them as its own properties.
## ExpanderArrowPosition
| Value | Meaning |
|---|---|
| `Right` | The arrow is at the right end of the header |
| `Left` | The arrow is at the left end of the header |
## Theme tokens and restyling
The style key is `UrbanUI.Style.Expander`, and `urban:Expander` uses it by default. It reads these tokens: `UrbanUI.Brush.Surface.Layer`, `UrbanUI.Brush.Control.Stroke`, `UrbanUI.Brush.Text.Primary`, `UrbanUI.Brush.Text.Secondary`, `UrbanUI.Brush.Text.Disabled`, `UrbanUI.Brush.Control.Fill.Hover`, `UrbanUI.Brush.Control.Fill.Pressed`, `UrbanUI.CornerRadius.Control` and `UrbanUI.Duration.Normal`. They change with the Dark, Light, HighContrast and Glass themes. A template that replaces the style keeps working with the properties when it names the parts `PART_HeaderToggle` (a `ToggleButton`) and `PART_ExpandHost` (the element that is animated).
## Keyboard and accessibility
- The header is a tab stop. Space toggles it through the toggle button, and Enter toggles it from `Expander`.
- The automation peer is the stock `ExpanderAutomationPeer`, so screen readers get the expand and collapse state and the `ExpandCollapse` pattern.
- With `ThemeManager.AnimationsEnabled` off, or `IsAnimated` false, the content shows and hides at once.
## Obsolete aliases
None.
## Related controls
- [CollapsibleStackPane](../CollapsibleStackPane/README.md), deprecated, replaced by `Expander`.
- [SettingsCard](../SettingsCard/README.md) for one row of one setting.
- [Card](../Card/README.md) for a surface without a header.