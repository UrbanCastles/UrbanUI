# CommandPalette

A keyboard-first search box that opens over the window, matches commands as you type and runs the one you pick.

## Purpose and when to use it

Use `CommandPalette` when an app has more commands and pages than its menus can show comfortably. Users press a shortcut you choose (Ctrl+K and Ctrl+Shift+P are common), type a few letters and press Enter. Results are ranked with `FuzzyMatcher` (in `UrbanUI.WPF.Tools`) against each item's `Title` and `Keywords`.

The palette does not replace visible navigation. Keep the main pages in a [NavigationView](../NavigationView/README.md) and put the long tail in the palette.

## Namespace and minimal example

`CommandPalette` and `CommandPaletteItem` live in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:CommandPalette ItemsSource="{Binding Commands}"
                      IsOpen="{Binding IsPaletteOpen}"
                      PlaceholderText="Search pages and commands"/>
```

The palette draws its box in a popup near the top of the window, so put it anywhere in the window, usually as the last child of the root `Grid`. It shows nothing while it is closed. A render of the page cannot draw the popup, so this README has no picture; the showcase Overlays page shows it live.

## Scenarios

### Commands from a view model

Give each `CommandPaletteItem` a `Command`. Invoking an item closes the palette, then runs the command when `CanExecute` allows it.

```csharp
public sealed class PaletteViewModel
{
    public PaletteViewModel()
    {
        Commands = new List<CommandPaletteItem>
        {
            new CommandPaletteItem { Title = "Open settings", Category = "Page", Icon = UrbanIcons.Settings, Shortcut = "Ctrl+,", Command = new RelayCommand(_ => OpenSettings()) },
            new CommandPaletteItem { Title = "Switch theme", Category = "Command", Keywords = "dark light mode", Icon = UrbanIcons.Moon, Command = new RelayCommand(_ => ToggleTheme()) },
            new CommandPaletteItem { Title = "New document", Subtitle = "Start from an empty page", Icon = UrbanIcons.Document, Shortcut = "Ctrl+N", Command = NewDocumentCommand }
        };
    }

    public IList<CommandPaletteItem> Commands { get; }

    public bool IsPaletteOpen { get; set; }

    public ICommand NewDocumentCommand { get; } = new RelayCommand(_ => { });

    private void OpenSettings()
    {
    }

    private void ToggleTheme()
    {
    }
}
```

`RelayCommand` stands for any `ICommand` implementation, for example the one in CommunityToolkit.Mvvm.

### Opening it with a shortcut

The app decides the shortcut. Toggle `IsOpen` from a key binding on the window:

```csharp
InputBindings.Add(new KeyBinding(new RelayCommand(_ => Palette.IsOpen = !Palette.IsOpen), Key.K, ModifierKeys.Control));
```

### Reacting without commands

`ItemInvoked` is a bubbling routed event, so it can be handled on the palette or any ancestor. It is raised after the palette closed.

```xml
<Grid>
    <urban:CommandPalette x:Name="Palette" ItemsSource="{Binding Commands}" MaxResults="20"/>
</Grid>
```

```csharp
private void OnPaletteItemInvoked(object sender, CommandPaletteItemInvokedEventArgs e)
{
    Navigate(e.Item.Tag as string);
}
```

### Restyling

Base a style on `UrbanUI.WPF.CommandPaletteStyle`. Each result row uses `UrbanUI.WPF.CommandPaletteItemTemplate` and `UrbanUI.WPF.CommandPaletteItemStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:CommandPalette}" BasedOn="{StaticResource UrbanUI.WPF.CommandPaletteStyle}">
            <Setter Property="MaxResults" Value="12"/>
        </Style>
    </Grid.Resources>
</Grid>
```

## CommandPalette

A `Control` that is not focusable itself; its search box takes focus when it opens.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `IsOpen` | `bool` | `false` | Whether the palette is shown. Binds two-way by default |
| `ItemsSource` | `IEnumerable` | `null` | The commands to search, as `CommandPaletteItem` objects |
| `PlaceholderText` | `string` | `null` | Hint in the empty search box. Null shows the localized `UrbanUI.String.Search` text |
| `MaxResults` | `int` | `50` | How many results are listed, kept between 1 and 500 |
| `Results` | `ReadOnlyObservableCollection<CommandPaletteItem>` | empty | Items that match the query, best match first (read-only) |
| `QueryText` | `string` | empty | Text typed in the search box (read-only) |

### Events

| Event | Arguments | Description |
|---|---|---|
| `ItemInvoked` | `CommandPaletteItemInvokedEventArgs` | Bubbling routed event raised when the user invokes an item, after the palette closed |

## CommandPaletteItem

A plain class (not a control) describing one command.

| Property | Type | Default | Description |
|---|---|---|---|
| `Title` | `string` | `null` | Main text, matched against the query |
| `Subtitle` | `string` | `null` | Secondary text below the title |
| `Category` | `string` | `null` | Group name at the end of the row |
| `Keywords` | `string` | `null` | Extra words matched against the query but not shown |
| `Icon` | `Geometry` | `null` | Icon drawn with a stroke, like the `UrbanIcons` geometries |
| `Shortcut` | `string` | `null` | Shortcut text at the end of the row, for example `Ctrl+S` |
| `Command` | `ICommand` | `null` | Runs when the item is invoked and can execute |
| `CommandParameter` | `object` | `null` | Parameter passed to `Command` |
| `Tag` | `object` | `null` | Any value the app wants to attach |

## CommandPaletteItemInvokedEventArgs

| Property | Type | Description |
|---|---|---|
| `Item` | `CommandPaletteItem` | The invoked item |

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Surface.Overlay`, `UrbanUI.Brush.Control.Stroke` | Panel and outline |
| `UrbanUI.Brush.Divider` | Line under the search box |
| `UrbanUI.Brush.Accent.Subtle`, `UrbanUI.Brush.Control.Fill.Hover` | Highlighted and hovered rows |
| `UrbanUI.Brush.Accent` | Caret and selection in the search box |
| `UrbanUI.Brush.Text.Primary`, `UrbanUI.Brush.Text.Secondary` | Titles, subtitles, categories and shortcuts |
| `UrbanUI.Color.Shadow`, `UrbanUI.CornerRadius.Overlay` | Shadow and corners |
| `UrbanUI.FontSize.Subtitle` | Search text |
| `UrbanUI.String.Search`, `UrbanUI.String.NoResults` | Placeholder and empty-result text |

Styles and templates: `UrbanUI.WPF.CommandPaletteStyle`, `UrbanUI.WPF.CommandPaletteTemplate`, `UrbanUI.WPF.CommandPaletteItemStyle` and `UrbanUI.WPF.CommandPaletteItemTemplate`. Template parts: `PART_Popup`, `PART_SearchBox` and `PART_ResultsList`.

## Keyboard and accessibility

- Opening focuses the search box. Closing returns focus to the element that had it.
- Up and Down move the highlight and wrap around, Page Up and Page Down jump by a page, Enter invokes the highlighted item and Escape closes.
- Clicking outside the palette closes it.
- The automation peer reports a `Window`, and the results are a list box, so screen readers announce the highlighted row.

## Obsolete aliases

None.

## Related controls

- [AutoSuggestBox](../AutoSuggestBox/README.md) for search inside a page.
- [NavigationView](../NavigationView/README.md) for the main pages.
- [ContentDialog](../ContentDialog/README.md) for a modal question.
