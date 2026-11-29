# NavigationView

Side navigation with a pane that can collapse to an icon rail, a footer list, a header and the page content.

## Purpose and when to use it

Use `NavigationView` as the frame of an app with a handful of top-level pages: settings apps, tools, dashboards. The pane lists the pages, the footer holds secondary entries such as Settings, and the content area shows the current page. Below `CompactModeThresholdWidth` the pane shrinks to an icon rail on its own.

For a row of peers that the user opens and closes, use [TabView](../TabView/README.md). For the path to the current location, add a [BreadcrumbBar](../BreadcrumbBar/README.md) to the `Header`.

## Namespace and minimal example

`NavigationView`, `NavigationViewItem` and `NavigationViewList` live in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:NavigationView Width="520" Height="260" Header="Home" OpenPaneLength="180" CompactModeThresholdWidth="300"
                      SelectedItem="{Binding ElementName=NavigationHomeItem, Mode=OneWay}">
    <urban:NavigationView.MenuItems>
        <urban:NavigationViewItem x:Name="NavigationHomeItem" Content="Home" Icon="{x:Static urban:UrbanIcons.Home}"/>
        <urban:NavigationViewItem Content="Documents" Icon="{x:Static urban:UrbanIcons.Document}"/>
        <urban:NavigationViewItem Content="Gallery" Icon="{x:Static urban:UrbanIcons.Grid}"/>
    </urban:NavigationView.MenuItems>
    <urban:NavigationView.FooterMenuItems>
        <urban:NavigationViewItem Content="Settings" Icon="{x:Static urban:UrbanIcons.Settings}"/>
    </urban:NavigationView.FooterMenuItems>
    <TextBlock Text="Page content" Margin="32,8,0,0"/>
</urban:NavigationView>
```

<img src="../../../../docs/images/navigationview-light.png" alt="NavigationView in the Light theme" width="568"> <img src="../../../../docs/images/navigationview-dark.png" alt="NavigationView in the Dark theme" width="568">

The content of the element is the page. `SelectedItem` is the only selection state: the menu and footer lists follow it, so select a page through `SelectedItem` (here with an `ElementName` binding), not through `IsSelected` on an item.

## Scenarios

### Pages from a view model

Bind `MenuItemsSource` to your pages and `SelectedItem` two-way. Items that are not `NavigationViewItem` containers are shown with `MenuItemTemplate`, and the content follows the selection through a binding.

```xml
<urban:NavigationView MenuItemsSource="{Binding Pages}"
                      FooterMenuItemsSource="{Binding FooterPages}"
                      SelectedItem="{Binding CurrentPage}"
                      Header="{Binding CurrentPage.Title}"
                      Content="{Binding CurrentPage.View}">
    <urban:NavigationView.MenuItemTemplate>
        <DataTemplate>
            <TextBlock Text="{Binding Title}"/>
        </DataTemplate>
    </urban:NavigationView.MenuItemTemplate>
</urban:NavigationView>
```

```csharp
public sealed class ShellViewModel : INotifyPropertyChanged
{
    private PageInfo _currentPage;

    public ObservableCollection<PageInfo> Pages { get; } = new ObservableCollection<PageInfo>
    {
        new PageInfo("Home"),
        new PageInfo("Reports")
    };

    public ObservableCollection<PageInfo> FooterPages { get; } = new ObservableCollection<PageInfo> { new PageInfo("Settings") };

    public PageInfo CurrentPage
    {
        get => _currentPage;
        set
        {
            _currentPage = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentPage)));
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;
}

public sealed class PageInfo
{
    public PageInfo(string title)
    {
        Title = title;
    }

    public string Title { get; }

    public object View { get; set; }
}
```

### Items that run an action

Set `SelectsOnInvoked="False"` on an item that should not become the selected page (a "Sign out" entry, a link) and handle `ItemInvoked`, which is raised for every invoke, even on the selected item.

```xml
<urban:NavigationView x:Name="Navigation">
    <urban:NavigationView.FooterMenuItems>
        <urban:NavigationViewItem Content="Sign out" Icon="{x:Static urban:UrbanIcons.Dismiss}" SelectsOnInvoked="False" Tag="sign-out"/>
    </urban:NavigationView.FooterMenuItems>
</urban:NavigationView>
```

```csharp
private void OnItemInvoked(object sender, NavigationViewItemInvokedEventArgs e)
{
    if ((e.InvokedItemContainer?.Tag as string) == "sign-out")
    {
        SignOut();
    }
}
```

`ItemInvoked` and `SelectionChanged` are plain CLR events, so hook them in code (`Navigation.ItemInvoked += OnItemInvoked;`) rather than in XAML.

### Pane header, footer, badges and a fixed compact rail

```xml
<urban:NavigationView PaneDisplayMode="LeftCompact" IsPaneToggleButtonVisible="False" CompactPaneLength="56">
    <urban:NavigationView.PaneHeader>
        <TextBlock Text="Contoso" Style="{DynamicResource UrbanUI.Text.BodyStrong}" Margin="12,8"/>
    </urban:NavigationView.PaneHeader>
    <urban:NavigationView.MenuItems>
        <urban:NavigationViewItem Content="Inbox" Icon="{x:Static urban:UrbanIcons.Document}">
            <urban:NavigationViewItem.InfoBadge>
                <urban:Badge Value="4"/>
            </urban:NavigationViewItem.InfoBadge>
        </urban:NavigationViewItem>
    </urban:NavigationView.MenuItems>
    <urban:NavigationView.PaneFooter>
        <urban:Avatar DisplayName="Rey Urbano" Size="32" Margin="8"/>
    </urban:NavigationView.PaneFooter>
</urban:NavigationView>
```

### Restyling

Base a style on `UrbanUI.WPF.NavigationViewStyle`, or the item style `UrbanUI.WPF.NavigationViewItemStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:NavigationViewItem}" BasedOn="{StaticResource UrbanUI.WPF.NavigationViewItemStyle}">
            <Setter Property="MinHeight" Value="44"/>
            <Setter Property="FontSize" Value="15"/>
        </Style>
    </Grid.Resources>
</Grid>
```

## NavigationView

A `Control` with the pane on the left and the header and content on the right.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `MenuItems` | `IList` | empty | Items of the menu list, used when `MenuItemsSource` is null |
| `MenuItemsSource` | `IEnumerable` | `null` | Items of the menu list |
| `FooterMenuItems` | `IList` | empty | Items of the footer list, used when `FooterMenuItemsSource` is null |
| `FooterMenuItemsSource` | `IEnumerable` | `null` | Items of the footer list |
| `MenuItemTemplate` | `DataTemplate` | `null` | Template for items that are not `NavigationViewItem` containers |
| `SelectedItem` | `object` | `null` | The selected item, from either list. Binds two-way by default |
| `IsPaneOpen` | `bool` | `true` | Whether the pane is open. A closed pane shows only the icon rail. Binds two-way by default |
| `PaneDisplayMode` | `NavigationViewPaneDisplayMode` | `Left` | Requested pane mode |
| `ActualPaneDisplayMode` | `NavigationViewPaneDisplayMode` | `Left` | Mode in effect after the width threshold (read-only) |
| `CompactModeThresholdWidth` | `double` | `640` | Width below which a `Left` pane becomes the compact rail. Invoking an item closes an overlaid compact pane |
| `OpenPaneLength` | `double` | `280` | Width of the open pane |
| `CompactPaneLength` | `double` | `48` | Width of the icon rail |
| `IsPaneToggleButtonVisible` | `bool` | `true` | Whether the button that opens and closes the pane is shown |
| `PaneHeader` | `object` | `null` | Content above the menu list |
| `PaneFooter` | `object` | `null` | Content below the footer list |
| `Header` | `object` | `null` | Header above the page content |
| `Content` | `object` | `null` | The current page. It is the XAML content property |

### Events

| Event | Arguments | Description |
|---|---|---|
| `SelectionChanged` | `NavigationViewSelectionChangedEventArgs` | The selected item changed |
| `ItemInvoked` | `NavigationViewItemInvokedEventArgs` | The user invoked an item, even one that is already selected |

## NavigationViewItem

One entry of the pane, based on `ListBoxItem`. `Content` is the label and `IsSelected` marks the current page.

| Property | Type | Default | Description |
|---|---|---|---|
| `Icon` | `Geometry` | `null` | Icon drawn with a stroke, like the `UrbanIcons` geometries |
| `InfoBadge` | `object` | `null` | A badge at the end of the item, usually a `Badge` |
| `SelectsOnInvoked` | `bool` | `true` | Whether invoking the item selects it. Turn it off for items that only run an action |

The inherited attached property `NavigationViewItem.IsCompact` (`GetIsCompact`, `SetIsCompact`) is true inside a pane that shows only icons, so item templates can hide their labels.

## NavigationViewList

The `ListBox` used for the menu and footer lists, with roving arrow-key focus and a single tab stop. You rarely create one yourself; restyle it through `UrbanUI.WPF.NavigationViewListStyle`. It declares no properties or events of its own.

## NavigationViewPaneDisplayMode

| Value | Description |
|---|---|
| `Left` | The pane is shown beside the content. It switches to `LeftCompact` when the view is narrower than `CompactModeThresholdWidth` |
| `LeftCompact` | The pane is a narrow rail with icons only. Opening it (`IsPaneOpen`) lays it over the content |

## NavigationViewSelectionChangedEventArgs

| Property | Type | Description |
|---|---|---|
| `SelectedItem` | `object` | The selected item, or null when the selection was cleared |
| `SelectedItemContainer` | `NavigationViewItem` | The container of the selected item, or null when it is not created yet |
| `IsFooterItem` | `bool` | Whether the selected item is in the footer list |

## NavigationViewItemInvokedEventArgs

| Property | Type | Description |
|---|---|---|
| `InvokedItem` | `object` | The item that was invoked |
| `InvokedItemContainer` | `NavigationViewItem` | The container of the invoked item |

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Surface.Pane` | Pane background |
| `UrbanUI.Brush.Control.Fill.Hover`, `UrbanUI.Brush.Control.Fill.Pressed` | Item hover and pressed fills |
| `UrbanUI.Brush.Control.Fill` | Selected item fill |
| `UrbanUI.Brush.Accent` | Selection indicator (`PART_SelectionIndicator`) |
| `UrbanUI.Brush.Text.Primary`, `UrbanUI.Brush.Text.Disabled` | Labels and icons |
| `UrbanUI.Brush.Divider` | Line above the footer |
| `UrbanUI.FontSize.Title` | Header text |
| `UrbanUI.Style.ScrollViewer` | Scrolling menu list |
| `UrbanUI.String.CloseNavigation` | Accessible name of the toggle button |

Styles: `UrbanUI.WPF.NavigationViewStyle`, `UrbanUI.WPF.NavigationViewItemStyle`, `UrbanUI.WPF.NavigationViewListStyle` and `UrbanUI.WPF.NavigationViewToggleButtonStyle`. Template parts: `PART_PaneRoot`, `PART_PaneSlot`, `PART_PaneToggleButton`, `PART_MenuItemsHost` and `PART_FooterMenuItemsHost` (both `NavigationViewList`).

## Keyboard and accessibility

- Each list is one tab stop. Up and Down move between items, Home and End jump to the ends, and Enter or Space invokes the focused item.
- The toggle button is a normal button with the accessible name from `UrbanUI.String.CloseNavigation`.
- The automation peer reports the control as a `Pane`; items are list items with their `Content` as the name.

## Obsolete aliases

None.

## Related controls

- [TabView](../TabView/README.md) for user-managed documents.
- [BreadcrumbBar](../BreadcrumbBar/README.md) for the path inside a page.
- [Badge](../Badge/README.md) for `InfoBadge`.
- [Menu](../Menu/README.md) for the legacy `SideBarMenuItem` side bar.
