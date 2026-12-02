# Menu

The original UrbanUI menu family: `Menu` and `MenuItem` for menu bars and drop-down menus, `MenuItemGrouper` for radio-style groups of checkable items, and `SideBarMenuItem` for icon side bars.

## Purpose and when to use it

- `Menu` with `MenuItem` children builds a menu bar (horizontal or vertical) with icons, a selection marker and themed drop-downs.
- `MenuItemGrouper.GroupName` turns checkable menu items into a group where only one is checked at a time, per window.
- `SideBarMenuItem` is a single icon-and-text button for a side bar, which shows a marker while it is the active page.

Their colors come from the theme tokens, so they follow `ThemeManager` at run time (see [docs/theming.md](../../../../docs/theming.md)). Sub-menus already use the theme tokens. For new side navigation, [NavigationView](../NavigationView/README.md) is the modern choice.

## Namespace and minimal example

All types live in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:Menu Width="320" HorizontalAlignment="Left" Orientation="Horizontal">
    <urban:MenuItem Header="File">
        <urban:MenuItem Header="New"/>
        <urban:MenuItem Header="Open"/>
    </urban:MenuItem>
    <urban:MenuItem Header="View">
        <urban:MenuItem Header="Compact" IsCheckable="True" IsChecked="True"/>
        <urban:MenuItem Header="Grid" IsCheckable="True"/>
    </urban:MenuItem>
</urban:Menu>
```

<img src="../../../../docs/images/menu-light.png" alt="Menu in the Light theme" width="368"> <img src="../../../../docs/images/menu-dark.png" alt="Menu in the Dark theme" width="368">

## Scenarios

### Commands and icons

```xml
<urban:Menu Orientation="Horizontal">
    <urban:MenuItem Header="Save" Command="{Binding SaveCommand}" InputGestureText="Ctrl+S"
                    IconPath="{x:Static urban:UrbanIcons.Document}" PathIconWidth="14" PathIconHeight="14"/>
    <urban:MenuItem Header="Settings" Command="{Binding OpenSettingsCommand}" IconPath="{x:Static urban:UrbanIcons.Settings}"/>
</urban:Menu>
```

### A radio-style group

Only one item of a group is checked at a time in a window. `HoldUncheckingWhenGrouped` keeps the checked item checked when it is clicked again.

```xml
<urban:MenuItem Header="Zoom">
    <urban:MenuItem Header="100%" IsCheckable="True" IsChecked="True" urban:MenuItemGrouper.GroupName="Zoom" HoldUncheckingWhenGrouped="True"/>
    <urban:MenuItem Header="150%" IsCheckable="True" urban:MenuItemGrouper.GroupName="Zoom" HoldUncheckingWhenGrouped="True"/>
    <urban:MenuItem Header="200%" IsCheckable="True" urban:MenuItemGrouper.GroupName="Zoom" HoldUncheckingWhenGrouped="True"/>
</urban:MenuItem>
```

### A side bar

```xml
<StackPanel Width="220">
    <urban:SideBarMenuItem Text="Dashboard" IconPath="M2,2 L7,2 L7,7 L2,7 Z M9,2 L14,2 L14,7 L9,7 Z M2,9 L7,9 L7,14 L2,14 Z M9,9 L14,9 L14,14 L9,14 Z"
                           IsActiveSelected="True" Height="40" IconTextOrientation="Horizontal" TextMargin="12,0,0,0"/>
    <urban:SideBarMenuItem Text="Reports" IconPath="M3,2 L13,2 L13,14 L3,14 Z" Height="40" IconTextOrientation="Horizontal" TextMargin="12,0,0,0"/>
</StackPanel>
```

`Selected` is raised when an item becomes the active page. With `IsToggling="True"`, a click flips `IsActiveSelected` and raises `Toggled` with `MenuItemToggledEventArgs` instead.

```csharp
private void OnSideBarSelected(object sender, RoutedEventArgs e)
{
    var item = (SideBarMenuItem)e.OriginalSource;
    ShowPage(item.Text);
}
```

### Restyling

Base a style on `UrbanUI.WPF.MenuUIStyle` for the bar. Menu items use the template styles in `MenuItem.xaml` and the `WpfUiMenuItem` style for sub-items.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:Menu}" BasedOn="{StaticResource UrbanUI.WPF.MenuUIStyle}">
            <Setter Property="CornerRadius" Value="8"/>
        </Style>
    </Grid.Resources>
</Grid>
```

## Menu

A `System.Windows.Controls.Menu`. Its top-level items take their colors from the theme tokens.

| Property | Type | Default | Description |
|---|---|---|---|
| `Background` | `Brush` | `#0078D7` | Bar background (a new property that hides the inherited one) |
| `Orientation` | `Orientation` | `Vertical` | Direction of the top-level items |
| `CornerRadius` | `CornerRadius` | `0` | Corners of the bar |
| `IconTextOrientation` | `Orientation` | `Horizontal` | Whether icons sit beside or above the item text |
| `ShowSelectionMarker` | `bool` | `true` | Whether checked top-level items show the marker |

## MenuItem

A `System.Windows.Controls.MenuItem` with icons, a focus marker and themed drop-downs. `Header`, `Command`, `IsCheckable`, `IsChecked` and `InputGestureText` work as usual. Colors left unset come from the theme: the menu style sets them from UrbanUI tokens and the template switches them for the hover, pressed, checked and disabled states, so they follow `ThemeManager` at run time. A value you set on the item wins.
| Property | Type | Default | Description |
|---|---|---|---|
| `Background` | `Brush` | token `Surface.Pane` | Background at rest. Hover, pressed and checked backgrounds come from the template |
| `Foreground` | `Brush` | token `Text.Secondary` (`Text.Primary` in drop-downs) | Text at rest. Hover, checked and disabled text come from the template |
| `IconColor` | `Brush` | token `Text.Secondary` | Icon fill at rest. Hover, pressed, checked and disabled icon colors come from the template |
| `IconPath` | `Geometry` | `null` | Icon |
| `PressedIconPath` | `Geometry` | `null` | Icon while pressed |
| `CheckedIconPath` | `Geometry` | `null` | Icon while checked |
| `HideIconWhenNull` | `bool` | `true` | Whether the icon column collapses when there is no icon |
| `IconMargin` | `Thickness` | `4` | Space around the icon |
| `PathIconWidth` | `double` | `12` | Icon width |
| `PathIconHeight` | `double` | `12` | Icon height |
| `FocusMarkerColor` | `Brush` | token `Accent` | Color of the selection marker |
| `FocusMarkerCornerRadius` | `CornerRadius` | `4` | Corners of the selection marker |
| `CornerRadius` | `CornerRadius` | `0` | Corners of the item |
| `TextStyle` | `TextDecorationCollection` | `null` | Decorations of the header text |
| `ShowTopLevelHeaderArrow` | `bool` | `true` | Whether a top-level item with children shows an arrow |
| `PopupBackground` | `Brush` | theme drop-down surface | Drop-down background |
| `PopupBorderBrush` | `Brush` | theme drop-down outline | Drop-down outline |
| `PopupBorderThickness` | `Thickness` | `1` | Drop-down outline thickness |
| `PopupCornerRadius` | `CornerRadius` | `2` | Drop-down corners |
| `CheckedType` | `MenuItemCheckedType` | `Check` | How a checked item is marked |
| `HoldUncheckingWhenGrouped` | `bool` | `false` | In a `MenuItemGrouper` group, keeps the item checked when it is clicked again |

The state colors `MouseEnterBackground`, `MousePressedBackground`, `CheckedBackground`, `DisabledBackground`, `MouseEnterForeground`, `MousePressedForeground`, `CheckedForeground`, `DisabledForeground`, `MouseEnterIconColor`, `PressedIconColor`, `CheckedIconColor` and `DisabledIconColor` were removed in 0.12. To change a state color, override its token in the item's `Resources`; see [migration-0.12.md](../../../../docs/migration-0.12.md).
## MenuItemCheckedType

| Value | Description |
|---|---|
| `Check` | A check mark |
| `BadgeMarker` | The selection marker bar |

## MenuItemGrouper

A `DependencyObject` that only carries the attached property `GroupName` (`GetGroupName`, `SetGroupName`) for `MenuItem`. Items with the same group name in the same window behave like radio buttons. It declares no instance properties or events.

## SideBarMenuItem

> **Deprecated since 0.12.** Use [NavigationView](../NavigationView/README.md) instead. This control will be removed in 1.0. See [migration-0.12.md](../../../../docs/migration-0.12.md).

A `UserControl` for one side bar entry: an icon (`PathIconer`), a text and a selection marker. Its colors come from the theme tokens. It has `RotateIcon(double milliseconds, double rotationAngle)` to animate its icon.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Text` | `string` | empty | Text. Hidden when empty |
| `IconPath` | `string` | empty | Path data of the icon |
| `FocusedIconPath` | `string` | empty | Path data of the icon while active |
| `IconColor` | `Brush` | Green | Icon fill |
| `FocusIconColor` | `Brush` | Gray | Icon fill while active |
| `IconWidth` | `double` | `22` | Icon width |
| `IconHeight` | `double` | `22` | Icon height |
| `IconMargin` | `Thickness` | `0` | Space around the icon |
| `IconHorizontalAlignment` | `HorizontalAlignment` | `Center` | Icon alignment |
| `FlipIconVertically` | `bool` | `false` | Mirrors the icon vertically |
| `FlipIconHorizontally` | `bool` | `false` | Mirrors the icon horizontally |
| `IconTextOrientation` | `Orientation` | `Vertical` | Icon above (`Vertical`) or beside (`Horizontal`) the text |
| `TextForeground` | `Brush` | Gray | Text color |
| `TextMargin` | `Thickness` | `0` | Space around the text |
| `TextHorizontalAlignment` | `HorizontalAlignment` | `Center` | Text alignment |
| `ItemBackground` | `Brush` | Gray | Background |
| `ItemRadius` | `CornerRadius` | `4` | Corners |
| `MouseHighlightColor` | `Brush` | LightGray | Background under the pointer |
| `IconHighlightColor` | `Brush` | Black | Icon under the pointer |
| `TextHighlightColor` | `Brush` | White | Text under the pointer |
| `FocusTextColor` | `Brush` | White | Text while active |
| `ShowMarker` | `bool` | `true` | Whether the active item shows the marker |
| `FocusMarkerColor` | `Brush` | Green | Marker color |
| `FocusMarkerCornerRadius` | `CornerRadius` | `4` | Marker corners |
| `IsActiveSelected` | `bool` | `false` | Whether the item is the active one |
| `IsActiveFocusableMenu` | `bool` | `true` | Whether a click makes the item active |
| `IsToggling` | `bool` | `false` | Whether a click flips `IsActiveSelected` and raises `Toggled` |
| `IsSubMenuItem` | `bool` | `false` | Marks an item nested under another one |
| `MenuTriggerFocusAlreadyAdded` | `bool` | `false` | Internal bookkeeping of the focus trigger; leave it alone |
| `DisableClickEvents` | `bool` | `false` | Ignores clicks, for example during an animation |

### Events

| Event | Arguments | Description |
|---|---|---|
| `Selected` | `RoutedEventArgs` | Bubbling routed event raised when the item becomes active |
| `Toggled` | `MenuItemToggledEventArgs` | Bubbling routed event raised by a toggling item, with the new state |

## MenuItemToggledEventArgs

The `RoutedEventArgs` of `SideBarMenuItem.Toggled`. Constructor: `MenuItemToggledEventArgs(RoutedEvent routedEvent, object source, bool isActive)`.

| Property | Type | Description |
|---|---|---|
| `IsActive` | `bool` | The new value of `IsActiveSelected` |

## MenuSelectedEventArgs

`RoutedEventArgs` with a page to show, for apps that raise their own "menu selected" event. The library does not raise it. Constructor: `MenuSelectedEventArgs(RoutedEvent routedEvent, object source, object pageToShow)`.

| Property | Type | Description |
|---|---|---|
| `PageToShow` | `object` | The page the selection asks for |

## Theme tokens and restyling

Top-level items and side bar items take their colors from tokens: `Surface.Pane` (background), `Text.Secondary` (text and icons), `Control.Fill.Hover` (hover), `Accent.Subtle` (pressed and checked), `Accent.Text` (pressed and checked text) and `Accent` (focus marker). Set a color on the item to override its token. Sub-menu items use `UrbanUI.Brush.Text.Primary`, `UrbanUI.Brush.Text.Secondary` (shortcut text) and `UrbanUI.Brush.Control.Subtle.Hover` and `.Pressed`. Drop-downs scroll with the UrbanUI [ScrollViewer](../ScrollViewer/README.md).

Keys: `UrbanUI.WPF.MenuUIStyle` and `MenuDefaultControlTemplateStyle` for the bar; `MenuItem.TopLevelHeaderControlTemplateStyle`, `MenuItem.TopLevelItemControlTemplateStyle`, `MenuItem.SubMenuHeaderControlTemplateStyle`, `MenuItem.SubMenuItemControlTemplateStyle` and the `WpfUiMenuItem` style for items.

## Keyboard and accessibility

- `Menu` and `MenuItem` keep the stock keys: Alt or F10 to reach the bar, arrow keys to move, Enter to open or invoke, Escape to close. The focus ring shows on keyboard focus.
- `SideBarMenuItem` is clicked with the mouse: its inner button is not a tab stop. For keyboard-friendly side navigation, use [NavigationView](../NavigationView/README.md).

## Obsolete aliases

These misspelled names still work and forward to the new ones:

| Old name | Use instead |
|---|---|
| `SideBarMenuItem.MouseHightlightColor` and `MouseHightlightColorProperty` | `MouseHighlightColor` and `MouseHighlightColorProperty` |
| `SideBarMenuItem.IconHightlightColor` and `IconHightlightColorProperty` | `IconHighlightColor` and `IconHighlightColorProperty` |
| `SideBarMenuItem.TextHightlightColor` and `TextHightlightColorProperty` | `TextHighlightColor` and `TextHighlightColorProperty` |
| `SideBarMenuItem.FocusMarkerCorderRadius` and `FocusMarkerCorderRadiusProperty` | `FocusMarkerCornerRadius` and `FocusMarkerCornerRadiusProperty` |
| `MenuItem.FocusMarkerCorderRadius` and `FocusMarkerCorderRadiusProperty` | `FocusMarkerCornerRadius` and `FocusMarkerCornerRadiusProperty` |

## Related controls

- [NavigationView](../NavigationView/README.md) and [CollapsibleStackPane](../CollapsibleStackPane/README.md) (deprecated, replaced by [Expander](../Expander/README.md)).
- [CommandPalette](../CommandPalette/README.md) for keyboard command search.
