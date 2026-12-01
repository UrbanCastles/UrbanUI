# Migrating to 0.9.2
0.9.2 adds `Expander` and deprecates `CollapsibleStackPane`. Existing code builds and runs; the compiler reports the obsolete control with CS0618. `CollapsibleStackPane` is removed in 1.0. The full list of changes is in the [CHANGELOG](../CHANGELOG.md).
## CollapsibleStackPane to Expander
`Expander` derives from the stock `Expander`, so `IsExpanded`, `Header`, `ExpandDirection` and the `Expanded` and `Collapsed` events work as usual. Colors come from theme tokens, and every part can be set with a property. See the [Expander README](../src/UrbanUI.WPF/Controls/Expander/README.md).
Before:
```text
<urban:CollapsibleStackPane Text="Dark Themes" IsExpanded="True" AnimationSpeed="250" FontSize="14" FontWeight="Bold">
    <WrapPanel x:Name="DarkThemes"/>
</urban:CollapsibleStackPane>
```
After:
```text
<urban:Expander Header="Dark Themes" IsExpanded="True" AnimationDuration="0:0:0.25" FontSize="14" FontWeight="Bold"
                BorderThickness="0" Background="Transparent" CornerRadius="0">
    <WrapPanel x:Name="DarkThemes"/>
</urban:Expander>
```
The last line of attributes keeps the flat look of the old control; leave it out to get the surface and border of the new one.
| CollapsibleStackPane | Expander |
|---|---|
| `Text` | `Header` |
| `IsExpanded` (default `true`) | `IsExpanded` (default `false`, set it explicitly) |
| `AnimationSpeed="250"` (milliseconds) | `AnimationDuration="0:0:0.25"` |
| header `ItemBackground` | `HeaderBackground` |
| header `ItemForeground` | `HeaderForeground` |
| header hover color | `HeaderHoverBackground` |
| `Background` of the pane | `ContentBackground` |
| `FontSize`, `FontWeight` | unchanged; they inherit into the header |
| `SetThemeUI`, `UpdateControllerTheme`, `UpdateContentThemes`, `GetTheme` | none. The header follows `ThemeManager`. Content that implements `ITheme` is updated by your page |
## Stock Expander
`UrbanUI.Style.Expander` and the implicit style use the same template as `Expander`. All four `ExpandDirection` values work, the arrow can sit on the left, and the header is a tab stop. A stock `Expander` accepts the `ExpanderAssist` attached properties; it does not animate.