# BreadcrumbBar

The path to the current location as a row of clickable items separated by chevrons.

## Purpose and when to use it

Use `BreadcrumbBar` for hierarchies: folders, categories, nested settings pages. Each item but the last can be clicked to go back up; the last one is the current location. It is an `ItemsControl`, so bind `ItemsSource` to the path.

## Namespace and minimal example

`BreadcrumbBar` and `BreadcrumbBarItem` live in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:BreadcrumbBar>
    <sys:String>Home</sys:String>
    <sys:String>Library</sys:String>
    <sys:String>Settings</sys:String>
</urban:BreadcrumbBar>
```

<img src="../../../../docs/images/breadcrumbbar-light.png" alt="BreadcrumbBar in the Light theme" width="255"> <img src="../../../../docs/images/breadcrumbbar-dark.png" alt="BreadcrumbBar in the Dark theme" width="255">

`sys` maps `clr-namespace:System;assembly=mscorlib`.

## Scenarios

### A path from a view model

Bind the path and handle `ItemClicked` to go back to an earlier level.

```xml
<urban:BreadcrumbBar x:Name="Path" ItemsSource="{Binding Folders}" DisplayMemberPath="Name"/>
```

```csharp
private void OnPathItemClicked(object sender, BreadcrumbBarItemClickedEventArgs e)
{
    var folders = (ObservableCollection<Folder>)Path.ItemsSource;
    while (folders.Count > e.Index + 1)
    {
        folders.RemoveAt(folders.Count - 1);
    }
}
```

`ItemClicked` is a bubbling routed event; hook it with `Path.ItemClicked += OnPathItemClicked;`.

### In a page header, restyled

Base a style on `UrbanUI.WPF.BreadcrumbBarStyle` or the item style `UrbanUI.WPF.BreadcrumbBarItemStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:BreadcrumbBarItem}" BasedOn="{StaticResource UrbanUI.WPF.BreadcrumbBarItemStyle}">
            <Setter Property="FontSize" Value="20"/>
        </Style>
    </Grid.Resources>
    <urban:BreadcrumbBar ItemsSource="{Binding Path}"/>
</Grid>
```

## BreadcrumbBar

An `ItemsControl` whose items are shown in `BreadcrumbBarItem` containers.

### Properties

None of its own; use `ItemsSource`, `Items`, `ItemTemplate` and `DisplayMemberPath` from `ItemsControl`.

### Events

| Event | Arguments | Description |
|---|---|---|
| `ItemClicked` | `BreadcrumbBarItemClickedEventArgs` | Bubbling routed event raised when the user clicks an item that is not the last one |

## BreadcrumbBarItem

One entry, a `ContentControl`. The last item is the current location; it is not focusable and cannot be clicked.

| Property | Type | Default | Description |
|---|---|---|---|
| `IsLastItem` | `bool` | `false` | Whether this is the last item of its bar (read-only) |
| `IsPressed` | `bool` | `false` | Whether the item is being pressed (read-only) |

## BreadcrumbBarItemClickedEventArgs

| Property | Type | Description |
|---|---|---|
| `Index` | `int` | Zero-based position of the clicked item |
| `Item` | `object` | The clicked item |

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Text.Primary` | Current item |
| `UrbanUI.Brush.Text.Secondary` | Earlier items and chevrons |
| `UrbanUI.Brush.Control.Fill.Hover`, `UrbanUI.Brush.Control.Fill.Pressed` | Hover and pressed fills |
| `UrbanUI.Brush.Text.Disabled` | Disabled bar |
| `UrbanUI.CornerRadius.Control` | Item corners |

Styles and templates: `UrbanUI.WPF.BreadcrumbBarStyle`, `UrbanUI.WPF.BreadcrumbBarTemplate`, `UrbanUI.WPF.BreadcrumbBarItemStyle` and `UrbanUI.WPF.BreadcrumbBarItemTemplate`.

## Keyboard and accessibility

- The bar is one tab stop. Left and Right move between the clickable items, and Enter or Space clicks the focused one.
- The bar's automation peer is a `Group`; each clickable item is named after its content and offers the invoke pattern.

## Obsolete aliases

None.

## Related controls

- [NavigationView](../NavigationView/README.md): put the bar in its `Header`.
- [Hyperlink](../Hyperlink/README.md) for single links.
