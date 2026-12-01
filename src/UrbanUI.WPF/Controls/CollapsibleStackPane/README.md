# CollapsibleStackPane
Deprecated since 0.9.2. Use [Expander](../Expander/README.md). It stays until 1.0.

| CollapsibleStackPane | Expander |
|---|---|
| `Text` | `Header` |
| `IsExpanded` (default `true`) | `IsExpanded` (default `false`, set it explicitly) |
| `AnimationSpeed` (milliseconds) | `AnimationDuration` (a `Duration`, for example `0:0:0.25`) |
| header `ItemBackground`, `ItemForeground` and hover color | `HeaderBackground`, `HeaderForeground` and `HeaderHoverBackground` |
| `Background` of the pane | `ContentBackground` |

See [migration-0.9.md](../../../../docs/migration-0.9.md).

A header that expands and collapses the content under it, with a rotating arrow and a height animation. One of the original UrbanUI controls.

## Purpose and when to use it

Use `CollapsibleStackPane` for groups in a side bar or for "Advanced options" sections. The header is a [SideBarMenuItem](../Menu/README.md) that toggles `IsExpanded`. Its colors come from the legacy `Theme`; set `SyncLegacyControls="True"` on `ControlsDictionary` so they follow the token theme. For new layouts, the styled stock `Expander` is the lighter option (see [native controls](../../../../docs/native-controls.md)).

## Namespace and minimal example

`CollapsibleStackPane` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:CollapsibleStackPane Text="Advanced options" IsExpanded="False" Width="320"/>
```

<img src="../../../../docs/images/collapsiblestackpane-light.png" alt="CollapsibleStackPane in the Light theme" width="368"> <img src="../../../../docs/images/collapsiblestackpane-dark.png" alt="CollapsibleStackPane in the Dark theme" width="368">

## Scenarios

### A group of menu items

The content is any element, usually a `StackPanel` of [SideBarMenuItem](../Menu/README.md) rows.

```xml
<urban:CollapsibleStackPane Text="Reports" IsExpanded="{Binding ReportsExpanded}" AnimationSpeed="200" Width="240">
    <StackPanel>
        <urban:SideBarMenuItem Text="Daily" Height="36"/>
        <urban:SideBarMenuItem Text="Monthly" Height="36"/>
    </StackPanel>
</urban:CollapsibleStackPane>
```

### Theming the content

`UpdateContentThemes()` pushes the current legacy theme to every `ITheme` element inside the pane; `SetThemeUI(theme, true)` does it as part of a theme change.

```csharp
private void ApplyTheme(Theme theme)
{
    ReportsPane.SetThemeUI(theme, true);
}
```

## CollapsibleStackPane
Deprecated since 0.9.2. Use [Expander](../Expander/README.md). It stays until 1.0.

| CollapsibleStackPane | Expander |
|---|---|
| `Text` | `Header` |
| `IsExpanded` (default `true`) | `IsExpanded` (default `false`, set it explicitly) |
| `AnimationSpeed` (milliseconds) | `AnimationDuration` (a `Duration`, for example `0:0:0.25`) |
| header `ItemBackground`, `ItemForeground` and hover color | `HeaderBackground`, `HeaderForeground` and `HeaderHoverBackground` |
| `Background` of the pane | `ContentBackground` |

See [migration-0.9.md](../../../../docs/migration-0.9.md).

A `UserControl` that implements the legacy `ITheme` interface. Its `Content` is the collapsible part.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `IsExpanded` | `bool` | `true` | Whether the content is shown |
| `Text` | `string` | empty | Header text |
| `AnimationSpeed` | `double` | `300` | Duration of the expand and collapse animation, in milliseconds |

### Methods

| Method | Description |
|---|---|
| `SetThemeUI(Theme theme, bool UpdateContentThemes = false)` | Applies a legacy theme to the header, and to the content when the second argument is true |
| `GetTheme()` | Gets the legacy theme in use |
| `UpdateControllerTheme(Theme theme, bool UpdateContentThemes = false)` | Applies a legacy theme to the header only |
| `UpdateContentThemes()` | Applies the current legacy theme to the `ITheme` elements in the content |

### Events

None of its own. The header raises `SideBarMenuItem.Toggled` with `MenuItemToggledEventArgs`, which bubbles out of the pane.

## Theme tokens and restyling

Colors come from the legacy theme of the header `SideBarMenuItem` (`ItemBackground`, `ItemForeground`, `MenuFocusMarkerColor` and others), which `SyncLegacyControls` fills from the token palette. There is no keyed style; the control uses its own template.

## Keyboard and accessibility

- The header is a `SideBarMenuItem`, which is clicked with the mouse: its inner button is not a tab stop, so Tab skips it. When keyboard users must open the section, use the styled `Expander` or bind `IsExpanded` to a command or setting they can reach.
- Screen readers read the header text through the inner button.

## Obsolete aliases

None.

## Related controls

- [Menu](../Menu/README.md) for `SideBarMenuItem`.
- [NavigationView](../NavigationView/README.md) for a complete side navigation.
