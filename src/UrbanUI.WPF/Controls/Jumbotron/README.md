# Jumbotron

A large banner with a background picture, a header, an intro line, a title, a message and one call-to-action button. One of the original UrbanUI controls.

## Purpose and when to use it

Use `Jumbotron` at the top of a start page or a landing view. The button raises `Click`. Text and button colors come from the legacy `Theme`; set `SyncLegacyControls="True"` on `ControlsDictionary` so they follow the token theme (see [docs/theming.md](../../../../docs/theming.md)).

## Namespace and minimal example

`Jumbotron` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:Jumbotron HeaderText="Welcome" IntroText="Build something sleek" TitleText="UrbanUI" MessageText="Modern controls for WPF." ButtonText="Get started" Width="560" Height="220"/>
```

<img src="../../../../docs/images/jumbotron-light.png" alt="Jumbotron in the Light theme" width="608"> <img src="../../../../docs/images/jumbotron-dark.png" alt="Jumbotron in the Dark theme" width="608">

## Scenarios

### A banner with a picture

```xml
<urban:Jumbotron HeaderText="{Binding Greeting}" TitleText="Contoso Tools" MessageText="Everything for the night shift."
                 ButtonText="Open the dashboard" ImageSource="{Binding BannerImage}" ImageOpacity="0.6" Height="240"/>
```

### Handling the button

```csharp
private void OnJumbotronClick(object sender, RoutedEventArgs e)
{
    NavigateTo("dashboard");
}
```

Hook it with `Banner.Click += OnJumbotronClick;`. `Click` is a bubbling routed event.

### Custom button colors

```xml
<urban:Jumbotron TitleText="Release 0.9" ButtonText="Read the notes"
                 ButtonBackground="{DynamicResource UrbanUI.Brush.Accent}" ButtonForeground="{DynamicResource UrbanUI.Brush.Accent.Foreground}"
                 ButtonHighlightBackground="{DynamicResource UrbanUI.Brush.Accent.Hover}" ButtonPressedBackground="{DynamicResource UrbanUI.Brush.Accent.Pressed}"/>
```

A legacy theme sets these brushes again when it is applied, so set them after theme changes or leave them to the theme.

## Jumbotron

A `UserControl` that implements the legacy `ITheme` interface (`SetThemeUI`, `GetTheme`). `SetThemeUI` sets `Foreground` and the button brushes from the theme's menu colors.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `HeaderText` | `string` | empty | Bold header at the top |
| `IntroText` | `string` | empty | Light line above the title |
| `TitleText` | `string` | empty | Bold title |
| `MessageText` | `string` | empty | Message below the title |
| `ButtonText` | `string` | empty | Text of the button |
| `ImageSource` | `ImageSource` | `null` | Background picture, filled to the banner |
| `ImageOpacity` | `double` | `1` | Opacity of the picture |
| `ButtonBackground` | `Brush` | White | Button background (set by the legacy theme) |
| `ButtonForeground` | `Brush` | White | Button text |
| `ButtonHighlightBackground` | `Brush` | White | Button background under the pointer |
| `ButtonHighlightForeground` | `Brush` | White | Button text under the pointer |
| `ButtonPressedBackground` | `Brush` | Gray | Button background while pressed |
| `ButtonPressedForeground` | `Brush` | White | Button text while pressed |

### Events

| Event | Arguments | Description |
|---|---|---|
| `Click` | `RoutedEventArgs` | Bubbling routed event raised when the button is clicked |

## Theme tokens and restyling

The colors come from the legacy theme (`ThemeForeground`, `MenuBackground`, `MenuForeground`, `MenuHighlightBackground`, `MenuFocusBackground` and the matching foregrounds), which `SyncLegacyControls` fills from the token palette. There is no keyed style; the control uses its own XAML.

## Keyboard and accessibility

- The button is a normal tab stop; Space and Enter click it.
- The texts are plain text blocks that screen readers read in order.

## Obsolete aliases

None.

## Related controls

- [Card](../Card/README.md) for tiles under the banner.
- [LiquidGlass](../LiquidGlass/README.md) for a glass panel over a picture.
