# TabView

A tab control with closable tabs, an add button, and keyboard shortcuts for both.

## Purpose and when to use it

Use `TabView` when the user opens, closes and switches between documents or views of the same kind: files in an editor, connections in a database tool, terminals. It is a `TabControl`, so everything you know about `TabControl` (`Items`, `ItemsSource`, `SelectedItem`, `ContentTemplate`) still applies.

For fixed top-level pages, use a [NavigationView](../NavigationView/README.md) instead.

## Namespace and minimal example

`TabView` and `TabViewItem` live in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:TabView Width="420" Height="160" SelectedIndex="0">
    <urban:TabViewItem Header="Overview" Icon="{x:Static urban:UrbanIcons.Home}">
        <TextBlock Text="Overview page" Margin="16"/>
    </urban:TabViewItem>
    <urban:TabViewItem Header="Notes" Icon="{x:Static urban:UrbanIcons.Document}">
        <TextBlock Text="Notes page" Margin="16"/>
    </urban:TabViewItem>
    <urban:TabViewItem Header="Pinned" IsClosable="False">
        <TextBlock Text="Pinned page" Margin="16"/>
    </urban:TabViewItem>
</urban:TabView>
```

<img src="../../../../docs/images/tabview-light.png" alt="TabView in the Light theme" width="468"> <img src="../../../../docs/images/tabview-dark.png" alt="TabView in the Dark theme" width="468">

With items declared in XAML (no `ItemsSource`), the close button removes the tab for you.

## Scenarios

### Documents from a view model

With `ItemsSource` bound, the tab view never removes items itself. Handle `TabCloseRequested` and remove the item from your collection, and bind `AddTabButtonCommand` to add one.

```xml
<urban:TabView ItemsSource="{Binding Documents}"
               SelectedItem="{Binding ActiveDocument}"
               AddTabButtonCommand="{Binding NewDocumentCommand}"
               DisplayMemberPath="Title">
    <urban:TabView.ContentTemplate>
        <DataTemplate>
            <TextBox Text="{Binding Text}" AcceptsReturn="True"/>
        </DataTemplate>
    </urban:TabView.ContentTemplate>
</urban:TabView>
```

```csharp
public sealed class EditorViewModel
{
    public EditorViewModel()
    {
        NewDocumentCommand = new RelayCommand(_ => Documents.Add(new EditorDocument { Title = "Untitled " + (Documents.Count + 1) }));
    }

    public ObservableCollection<EditorDocument> Documents { get; } = new ObservableCollection<EditorDocument>();

    public EditorDocument ActiveDocument { get; set; }

    public ICommand NewDocumentCommand { get; }
}

public sealed class EditorDocument
{
    public string Title { get; set; }

    public string Text { get; set; }

    public bool IsDirty { get; set; }
}
```

### Asking before a tab closes

`TabCloseRequested` is a bubbling routed event. Set `Cancel` to keep the tab.

```csharp
private void OnTabCloseRequested(object sender, TabViewTabCloseRequestedEventArgs e)
{
    var document = (EditorDocument)e.Item;
    if (document.IsDirty)
    {
        e.Cancel = true;
        return;
    }
    Editor.Documents.Remove(document);
}
```

Hook it with `Tabs.TabCloseRequested += OnTabCloseRequested;` or `AddHandler(TabView.TabCloseRequestedEvent, ...)` on an ancestor.

### Strip content and restyling

`TabStripHeader` sits before the first tab and `TabStripFooter` after the add button. Base a style on `UrbanUI.WPF.TabViewStyle` or `UrbanUI.WPF.TabViewItemStyle`.

```xml
<urban:TabView IsAddTabButtonVisible="False">
    <urban:TabView.Resources>
        <Style TargetType="{x:Type urban:TabViewItem}" BasedOn="{StaticResource UrbanUI.WPF.TabViewItemStyle}">
            <Setter Property="MinWidth" Value="120"/>
        </Style>
    </urban:TabView.Resources>
    <urban:TabView.TabStripHeader>
        <TextBlock Text="Files" Margin="12,0" VerticalAlignment="Center"/>
    </urban:TabView.TabStripHeader>
    <urban:TabView.TabStripFooter>
        <urban:Button Content="Share" ButtonAppearance="Transparent" Margin="8,0"/>
    </urban:TabView.TabStripFooter>
</urban:TabView>
```

### Tabs in the window title bar

Give the window `UrbanUI.Style.TabbedWindow` and the view `UrbanUI.Style.TitleBarTabView`, and the tabs sit in the title bar next to the caption buttons. Empty strip space moves the window, tabs shrink evenly down to 72 px and then scroll, and the selected tab merges into the content below. The [Window README](../Window/README.md) has the details.

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Style="{DynamicResource UrbanUI.Style.TabbedWindow}">
    <urban:TabView Style="{DynamicResource UrbanUI.Style.TitleBarTabView}" ItemsSource="{Binding Tabs}"/>
</urban:UrbanWindow>
```

## TabView

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `IsAddTabButtonVisible` | `bool` | `true` | Whether the add button is shown after the last tab |
| `AddTabButtonCommand` | `ICommand` | `null` | Runs when the add button or Ctrl+T is used |
| `TabStripHeader` | `object` | `null` | Content before the first tab |
| `TabStripFooter` | `object` | `null` | Content after the add button |

### Events

| Event | Arguments | Description |
|---|---|---|
| `AddTabButtonClick` | `RoutedEventArgs` | Bubbling routed event raised by the add button and Ctrl+T, before `AddTabButtonCommand` runs |
| `TabCloseRequested` | `TabViewTabCloseRequestedEventArgs` | Bubbling routed event raised when the user asks to close a tab. Set `Cancel` to keep it |

### Commands

| Command | Description |
|---|---|
| `AddTabCommand` | Does what the add button does: raises `AddTabButtonClick`, then runs `AddTabButtonCommand`. Can run while the add button is visible |
| `CloseTabCommand` | Closes the tab given as the parameter (a `TabViewItem` or an item), or the selected tab when the parameter is null, through `TabCloseRequested` |
| `SelectNextTabCommand` | Selects the next enabled tab, wrapping around |
| `SelectPreviousTabCommand` | Selects the previous enabled tab, wrapping around |

## TabViewItem

One tab, based on `TabItem`. `Header` is the label.

| Property | Type | Default | Description |
|---|---|---|---|
| `IsClosable` | `bool` | `true` | Whether the tab has a close button and closes with the middle mouse button, Ctrl+W and Ctrl+F4 |
| `Icon` | `Geometry` | `null` | Icon before the header |

## TabViewTabCloseRequestedEventArgs

| Property | Type | Description |
|---|---|---|
| `Item` | `object` | The item of the tab that should close (the tab itself when there is no `ItemsSource`) |
| `Tab` | `TabViewItem` | The tab that should close |
| `Cancel` | `bool` | Set to true to keep the tab |

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Surface.Pane` | Tab strip |
| `UrbanUI.Brush.Surface.Layer` | Selected tab and content area |
| `UrbanUI.Brush.Control.Fill.Hover`, `UrbanUI.Brush.Control.Fill.Pressed` | Tab and button hover and pressed fills |
| `UrbanUI.Brush.Accent` | Selected tab marker |
| `UrbanUI.Brush.Divider` | Line under the strip |
| `UrbanUI.Brush.Text.Primary`, `.Text.Secondary`, `.Text.Disabled` | Headers and icons |
| `UrbanUI.String.AddTab`, `UrbanUI.String.CloseTab` | Accessible names of the add and close buttons |

Styles: `UrbanUI.WPF.TabViewStyle`, `UrbanUI.WPF.TabViewItemStyle`, `UrbanUI.WPF.TabViewAddButtonStyle` and `UrbanUI.WPF.TabViewCloseButtonStyle`, plus `UrbanUI.Style.TitleBarTabView` and `UrbanUI.WPF.TitleBarTabViewItemStyle` for tabs in the window title bar. Template parts: `PART_TabStrip` and `PART_AddButton` on the view, `PART_CloseButton` on each tab.

## Keyboard and accessibility

- The tabs keep the `TabControl` keys: Ctrl+Tab and Ctrl+Shift+Tab switch tabs, and the arrow keys move along the strip.
- Ctrl+W and Ctrl+F4 close the selected tab when it is closable. Ctrl+T adds a tab when the add button is visible.
- To make the keys work wherever focus is in the window, bind them to the commands on the window: `<KeyBinding Gesture="Ctrl+T" Command="{x:Static urban:TabView.AddTabCommand}" CommandTarget="{Binding ElementName=Tabs}"/>`, and the same for `CloseTabCommand`, `SelectNextTabCommand` and `SelectPreviousTabCommand`.
- The automation peer is the `TabControl` peer with the class name `TabView`; the add and close buttons have accessible names from the string tokens.

## Obsolete aliases

None.

## Related controls

- [NavigationView](../NavigationView/README.md) for fixed pages.
- [ContentDialog](../ContentDialog/README.md) to confirm closing a changed document.
- [Badge](../Badge/README.md) to mark tabs with changes.
