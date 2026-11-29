# Hyperlink

A link-styled UrbanUI [Button](../Button/README.md) that opens a web or mail address in the default app.

## Purpose and when to use it

Use `Hyperlink` for "Learn more", "View on GitHub" and support links. It opens only absolute `http`, `https` and `mailto` addresses; anything else is ignored and logged to `UrbanDiagnostics.Source`, so a bound value cannot start a program. For a link inside running text, the stock `System.Windows.Documents.Hyperlink` element still works.

## Namespace and minimal example

`Hyperlink` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:Hyperlink Content="UrbanUI on GitHub" Link="https://github.com/UrbanCastles/UrbanUI"/>
```

<img src="../../../../docs/images/hyperlink-light.png" alt="Hyperlink in the Light theme" width="205"> <img src="../../../../docs/images/hyperlink-dark.png" alt="Hyperlink in the Dark theme" width="205">

## Scenarios

### A bound address

```xml
<urban:Hyperlink Content="{Binding SupportLabel}" Link="{Binding SupportUrl}"/>
```

### A command instead of a link

Leave `Link` empty and use `Command` to navigate inside the app.

```xml
<urban:Hyperlink Content="Open settings" Command="{Binding OpenSettingsCommand}"/>
```

### Appearances and restyling

`Hyperlink` takes the `ButtonAppearance` values of [Button](../Button/README.md); its style sets `Secondary` (accent-colored text on a transparent background), a link icon and semibold text. Base a style on `UrbanUI.WPF.HyperlinkUIStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:Hyperlink}" BasedOn="{StaticResource UrbanUI.WPF.HyperlinkUIStyle}">
            <Setter Property="FontSize" Value="13"/>
        </Style>
    </Grid.Resources>
    <urban:Hyperlink Content="Privacy statement" Link="https://example.com/privacy" ButtonAppearance="Transparent"/>
</Grid>
```

## Hyperlink

A `Button` (the UrbanUI one), so every `Button` property applies.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Link` | `string` | empty | Address opened on click. Only absolute `http`, `https` and `mailto` addresses are opened |

### Events

None of its own; `Click` is raised before the link opens.

## LinkAppearance

An older set of link looks. No property uses it any more; use `ButtonAppearance` instead.

| Value | Description |
|---|---|
| `Default` | Kept for source compatibility |
| `Transparent` | Kept for source compatibility |
| `Dark` | Kept for source compatibility |
| `Light` | Kept for source compatibility |

## Theme tokens and restyling

The `ButtonAppearance` tokens of [Button](../Button/README.md); the default `Secondary` look uses `UrbanUI.Brush.Accent.Text` for the text and the icon and `UrbanUI.Brush.Control.Subtle.Hover` and `.Pressed` for the fills. `TextStyle` (from `Button`) underlines the text when set to `TextDecorations.Underline`. Style `UrbanUI.WPF.HyperlinkUIStyle`, template `HyperlinkControlTemplateStyle`.

## Keyboard and accessibility

- Space and Enter open the link. The focus ring shows on keyboard focus.
- The automation peer is the button peer, named after the content.

## Obsolete aliases

None.

## Related controls

- [Button](../Button/README.md) and [BreadcrumbBar](../BreadcrumbBar/README.md).
