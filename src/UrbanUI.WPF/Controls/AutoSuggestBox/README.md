# AutoSuggestBox

A text box that lists suggestions under it while the user types. You decide what to suggest; the box shows, highlights and submits.

## Purpose and when to use it

Use `AutoSuggestBox` for search fields and for inputs with a known set of likely values (cities, contacts, settings). Filtering is up to you: update `ItemsSource` from `TextChanged`, or from the bound `Text` in a view model. The list opens when the box has focus, the last change was typed by the user and there is at least one suggestion.

For a fixed list without typing, use a `ComboBox` (see [native controls](../../../../docs/native-controls.md)). For running commands, use the [CommandPalette](../CommandPalette/README.md).

## Namespace and minimal example

`AutoSuggestBox` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:AutoSuggestBox Header="Search" PlaceholderText="Search settings" Width="280"/>
```

<img src="../../../../docs/images/autosuggestbox-light.png" alt="AutoSuggestBox in the Light theme" width="328"> <img src="../../../../docs/images/autosuggestbox-dark.png" alt="AutoSuggestBox in the Dark theme" width="328">

## Scenarios

### Filtering in a view model

Bind `Text` with `UpdateSourceTrigger=PropertyChanged` and replace the suggestions in the setter. Code that sets `Text` (the `ProgrammaticChange` reason) never opens the list, so the view model can reset the box freely.

```xml
<urban:AutoSuggestBox Header="City"
                      Text="{Binding CityQuery, UpdateSourceTrigger=PropertyChanged}"
                      ItemsSource="{Binding CitySuggestions}"
                      DisplayMemberPath="Name"
                      PlaceholderText="Start typing a city"/>
```

```csharp
public sealed class CitySearchViewModel : INotifyPropertyChanged
{
    private static readonly City[] AllCities = { new City("Manila"), new City("Madrid"), new City("Montreal") };
    private string _cityQuery = string.Empty;

    public ObservableCollection<City> CitySuggestions { get; } = new ObservableCollection<City>();

    public string CityQuery
    {
        get => _cityQuery;
        set
        {
            _cityQuery = value ?? string.Empty;
            CitySuggestions.Clear();
            foreach (City city in AllCities.Where(c => c.Name.StartsWith(_cityQuery, StringComparison.OrdinalIgnoreCase)))
            {
                CitySuggestions.Add(city);
            }
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CityQuery)));
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;
}

public sealed class City
{
    public City(string name)
    {
        Name = name;
    }

    public string Name { get; }
}
```

### Handling the events in code-behind

`TextChanged`, `SuggestionChosen` and `QuerySubmitted` are bubbling routed events. `QuerySubmitted` fires for Enter, the query button and a clicked suggestion; `ChosenSuggestion` is null when the user submitted the typed text.

```xml
<urban:AutoSuggestBox x:Name="Search" PlaceholderText="Search the docs" UpdateTextOnSelect="False"/>
```

```csharp
private void OnSearchTextChanged(object sender, AutoSuggestBoxTextChangedEventArgs e)
{
    if (e.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
    {
        Search.ItemsSource = FindTopics(Search.Text);
    }
}

private void OnSearchSubmitted(object sender, AutoSuggestBoxQuerySubmittedEventArgs e)
{
    OpenTopic(e.ChosenSuggestion ?? e.QueryText);
}
```

Hook them in the constructor with `Search.TextChanged += OnSearchTextChanged;` and `Search.QuerySubmitted += OnSearchSubmitted;`.

### Rich suggestions and restyling

Use `ItemTemplate` for rows with more than text, and `QueryIcon` for another button glyph. Base a style on `UrbanUI.WPF.AutoSuggestBoxStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:AutoSuggestBox}" BasedOn="{StaticResource UrbanUI.WPF.AutoSuggestBoxStyle}">
            <Setter Property="CornerRadius" Value="16"/>
            <Setter Property="MaxSuggestionListHeight" Value="240"/>
        </Style>
    </Grid.Resources>
    <urban:AutoSuggestBox ItemsSource="{Binding People}" QueryIcon="{x:Static urban:UrbanIcons.Person}">
        <urban:AutoSuggestBox.ItemTemplate>
            <DataTemplate>
                <StackPanel Orientation="Horizontal">
                    <urban:Avatar DisplayName="{Binding Name}" Size="24" Margin="0,0,8,0"/>
                    <TextBlock Text="{Binding Name}" VerticalAlignment="Center"/>
                </StackPanel>
            </DataTemplate>
        </urban:AutoSuggestBox.ItemTemplate>
    </urban:AutoSuggestBox>
</Grid>
```

## AutoSuggestBox

A `Control` with a text box, a query button and a popup list.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Text` | `string` | empty | Text in the box. Never null. Binds two-way by default |
| `PlaceholderText` | `string` | `null` | Hint shown while the box is empty |
| `Header` | `object` | `null` | Content above the box |
| `ItemsSource` | `IEnumerable` | `null` | The suggestions. An `INotifyCollectionChanged` source is observed |
| `DisplayMemberPath` | `string` | `null` | Property shown for a suggestion and copied into the text |
| `ItemTemplate` | `DataTemplate` | `null` | Template of one suggestion |
| `IsSuggestionListOpen` | `bool` | `false` | Whether the list is shown. Binds two-way by default |
| `QueryIcon` | `Geometry` | `UrbanIcons.Search` | Icon of the query button |
| `MaxSuggestionListHeight` | `double` | `320` | Tallest the list can grow |
| `UpdateTextOnSelect` | `bool` | `true` | Whether choosing a suggestion copies its display text into the box |
| `CornerRadius` | `CornerRadius` | `4` | Corners of the box |

### Events

| Event | Arguments | Description |
|---|---|---|
| `TextChanged` | `AutoSuggestBoxTextChangedEventArgs` | The text changed. Update the suggestions when `Reason` is `UserInput` |
| `SuggestionChosen` | `AutoSuggestBoxSuggestionChosenEventArgs` | The user chose a suggestion with the keyboard or the mouse |
| `QuerySubmitted` | `AutoSuggestBoxQuerySubmittedEventArgs` | The user submitted with Enter, the query button or a click on a suggestion |

## AutoSuggestionBoxTextChangeReason

| Value | Description |
|---|---|
| `UserInput` | The user typed or edited the text |
| `ProgrammaticChange` | Code set `Text` |
| `SuggestionChosen` | The text was replaced because the user chose a suggestion |

## AutoSuggestBoxTextChangedEventArgs

| Property | Type | Description |
|---|---|---|
| `Reason` | `AutoSuggestionBoxTextChangeReason` | Why the text changed |

## AutoSuggestBoxSuggestionChosenEventArgs

| Property | Type | Description |
|---|---|---|
| `SelectedItem` | `object` | The suggestion the user chose |

## AutoSuggestBoxQuerySubmittedEventArgs

| Property | Type | Description |
|---|---|---|
| `QueryText` | `string` | The submitted text |
| `ChosenSuggestion` | `object` | The highlighted or clicked suggestion, or null for typed text |

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Control.Fill`, `.Fill.Hover`, `.Fill.Pressed`, `.Fill.Disabled` | Box fill |
| `UrbanUI.Brush.Control.StrokeStrong`, `UrbanUI.Brush.Accent` | Outline and the focus underline |
| `UrbanUI.Brush.Surface.Overlay`, `UrbanUI.Brush.Control.Stroke` | Suggestion popup |
| `UrbanUI.Brush.Accent.Subtle` | Highlighted suggestion |
| `UrbanUI.Brush.Text.Primary`, `.Text.Secondary`, `.Text.Disabled` | Text, placeholder and disabled text |
| `UrbanUI.Color.Shadow`, `UrbanUI.CornerRadius.Overlay` | Popup shadow and corners |
| `UrbanUI.Size.ControlHeight` | Box height |
| `UrbanUI.Style.ScrollViewer` | Text area and the suggestion list |
| `UrbanUI.String.Search` | Accessible name of the query button |

Styles: `UrbanUI.WPF.AutoSuggestBoxStyle`, `UrbanUI.WPF.AutoSuggestBoxTemplate` and `UrbanUI.WPF.AutoSuggestBoxItemStyle`. Template parts: `PART_TextBox`, `PART_Popup`, `PART_SuggestionsList` and `PART_QueryButton`.

## Keyboard and accessibility

- Down and Up move the highlight through the open list. Enter submits the highlighted suggestion, or the typed text when nothing is highlighted.
- Escape closes the list (a second Escape is left to the page). Tab closes the list and moves on.
- The automation peer exposes the box with its `Header` as the name.

## Obsolete aliases

None.

## Related controls

- [TextField](../TextField/README.md) for plain text input.
- [CommandPalette](../CommandPalette/README.md) for search-and-run over the whole app.
- [Avatar](../Avatar/README.md) for people suggestions.
