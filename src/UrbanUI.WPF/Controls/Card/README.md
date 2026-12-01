# Card

A clickable content card with an image area, a title, a sub text, a message and an optional icon. One of the original UrbanUI controls.

## Purpose and when to use it

Use `Card` for tiles that open something: a report, a project, a theme. The whole card is a button and raises `Click`. Its colors come from the theme tokens, so it follows `ThemeManager` at run time (see [docs/theming.md](../../../../docs/theming.md)). A color you set on the card wins over the theme.

For a settings row, use [SettingsCard](../SettingsCard/README.md). For a plain surface, a `Border` with `UrbanUI.Brush.Surface.Layer` is enough.

## Namespace and minimal example

`Card` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:Card TitleText="Quarterly report" SubText="Finance" MessageText="Revenue grew 12% over the previous quarter." Width="320" Height="150"/>
```

<img src="../../../../docs/images/card-light.png" alt="Card in the Light theme" width="368"> <img src="../../../../docs/images/card-dark.png" alt="Card in the Dark theme" width="368">

## Scenarios

### Cards from data

```xml
<ItemsControl ItemsSource="{Binding Reports}">
    <ItemsControl.ItemsPanel>
        <ItemsPanelTemplate>
            <WrapPanel/>
        </ItemsPanelTemplate>
    </ItemsControl.ItemsPanel>
    <ItemsControl.ItemTemplate>
        <DataTemplate>
            <urban:Card TitleText="{Binding Title}" SubText="{Binding Department}" MessageText="{Binding Summary}"
                        ImageSource="{Binding Thumbnail}" Width="240" Height="160" Margin="0,0,12,12"/>
        </DataTemplate>
    </ItemsControl.ItemTemplate>
</ItemsControl>
```

### Handling the click

`Click` is a bubbling routed event, so one handler on the list can serve every card.

```csharp
private void OnCardClick(object sender, RoutedEventArgs e)
{
    var card = (Card)e.OriginalSource;
    OpenReport(card.DataContext);
}
```

Hook it with `ReportList.AddHandler(Card.ClickEvent, new RoutedEventHandler(OnCardClick));`.

### An icon card, restyled

`IconPath` draws an icon in the image area. Base a style on `UrbanUI.WPF.CardDefaultStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:Card}" BasedOn="{StaticResource UrbanUI.WPF.CardDefaultStyle}">
            <Setter Property="CornerRadius" Value="8"/>
            <Setter Property="ImageBorderCornerRadius" Value="8"/>
        </Style>
    </Grid.Resources>
    <urban:Card TitleText="Settings" SubText="App" IconPath="{x:Static urban:UrbanIcons.Settings}" IconColor="{DynamicResource UrbanUI.Brush.Accent.Text}"
                IconBorderMinWidth="48" IconBorderMinHeight="48" Width="200" Height="140"/>
</Grid>
```

## Card

A `Control` whose default style sets `Background`, `Foreground` and the hover, pressed and disabled brushes from the theme tokens.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `TitleText` | `string` | `null` | Title |
| `SubText` | `string` | `null` | Line below the title |
| `MessageText` | `string` | `null` | Small text at the bottom |
| `ImageSource` | `ImageSource` | `null` | Picture in the image area |
| `ImageOpacity` | `double` | `1` | Opacity of the picture |
| `ImageBackgroundColor` | `Brush` | Transparent | Fill behind the picture |
| `ImageMargin` | `Thickness` | `0` | Space around the image area |
| `ImageBorderCornerRadius` | `CornerRadius` | `10` | Corners of the image area |
| `IconPath` | `Geometry` | `null` | Icon in the image area |
| `IconColor` | `Brush` | White | Icon fill |
| `IconBorderMinWidth` | `double` | `0` | Smallest width of the icon area |
| `IconBorderMinHeight` | `double` | `0` | Smallest height of the icon area |
| `CornerRadius` | `CornerRadius` | `10` | Corners of the card |
| `MouseHoverBackground` | `Brush` | LightGray | Background under the pointer (default style: `UrbanUI.Brush.Control.Fill.Hover`) |
| `MouseHoverForeground` | `Brush` | White | Foreground under the pointer |
| `PressedBackground` | `Brush` | Gray | Background while pressed |
| `PressedForeground` | `Brush` | White | Foreground while pressed |
| `DisabledBackground` | `Brush` | Gray | Background while disabled |
| `DisabledForeground` | `Brush` | LightGray | Foreground while disabled |
| `SubTextFontSize` | `double` | `12` | Size of `SubText` |
| `SubTextFontWeight` | `FontWeight` | `Normal` | Weight of `SubText` |
| `SubTextFontStyle` | `FontStyle` | `Normal` | Style of `SubText` |
| `MessageTextFontSize` | `double` | `10` | Size of `MessageText` |
| `MessageTextFontWeight` | `FontWeight` | `Light` | Weight of `MessageText` |
| `MessageTextFontStyle` | `FontStyle` | `Italic` | Style of `MessageText` |

### Events

| Event | Arguments | Description |
|---|---|---|
| `Click` | `RoutedEventArgs` | Bubbling routed event raised when the card is clicked |

## Theme tokens and restyling

The default style sets the card colors from tokens: `Background` from `UrbanUI.Brush.Surface.Layer`, `Foreground` and `MouseHoverForeground` from `Text.Primary`, `MouseHoverBackground` from `Control.Fill.Hover`, `PressedBackground` from `Control.Fill.Pressed`, `PressedForeground` from `Accent.Text`, and `DisabledBackground` and `DisabledForeground` from `Control.Fill.Disabled` and `Text.Disabled`. The focus ring uses `UrbanUI.Style.FocusVisual`. Style `UrbanUI.WPF.CardDefaultStyle`, template `CardControlTemplateStyle`.

## Keyboard and accessibility

- The card is one tab stop (its inner button). Space and Enter click it, and the focus ring shows on keyboard focus.
- Screen readers read it as a button; set `AutomationProperties.Name` when the title alone does not describe the action.

## Obsolete aliases

None.

## Related controls

- [SettingsCard](../SettingsCard/README.md) for settings rows.
- [Jumbotron](../Jumbotron/README.md) for a large banner.
- [ClipBorder](../ClipBorder/README.md) for rounded image clipping.
