# Badge

A small count or status marker. With no text or value it shows as a dot.

## Purpose and when to use it

Use `Badge` next to a navigation item, a tab, an avatar or an icon to show "new", a count of unread items, or a status. Numbers above `MaxValue` show as "99+" (or your limit). Keep badges short; for a message, use an [InfoBar](../InfoBar/README.md).

## Namespace and minimal example

`Badge` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<StackPanel Orientation="Horizontal">
    <urban:Badge Value="7" Appearance="Danger" Margin="0,0,8,0"/>
    <urban:Badge Value="120" Margin="0,0,8,0"/>
    <urban:Badge Text="New" Appearance="Success" Margin="0,0,8,0"/>
    <urban:Badge Appearance="Warning" VerticalAlignment="Center"/>
</StackPanel>
```

<img src="../../../../docs/images/badge-light.png" alt="Badge in the Light theme" width="163"> <img src="../../../../docs/images/badge-dark.png" alt="Badge in the Dark theme" width="163">

## Scenarios

### A bound count

`Value` is an `int?`; null with no `Text` shows the dot.

```xml
<urban:Badge Value="{Binding UnreadCount}" MaxValue="9" Appearance="Accent"/>
```

### On a navigation item or an avatar

```xml
<Grid Width="40" Height="40">
    <urban:Avatar DisplayName="Rey Urbano" Size="40"/>
    <urban:Badge Appearance="Success" HorizontalAlignment="Right" VerticalAlignment="Bottom"/>
</Grid>
```

[NavigationViewItem](../NavigationView/README.md) has an `InfoBadge` slot for this.

### Restyling

Base a style on `UrbanUI.WPF.BadgeStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:Badge}" BasedOn="{StaticResource UrbanUI.WPF.BadgeStyle}">
            <Setter Property="FontSize" Value="11"/>
        </Style>
    </Grid.Resources>
</Grid>
```

## Badge

A `Control`, not focusable.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Value` | `int?` | `null` | Number shown. Values above `MaxValue` show as "MaxValue+" |
| `MaxValue` | `int` | `99` | Largest number shown in full. Values below 1 become 1 |
| `Text` | `string` | `null` | Free text. It wins over `Value` |
| `Appearance` | `BadgeAppearance` | `Accent` | Color family |
| `DisplayText` | `string` | empty | Text drawn in the badge (read-only) |
| `IsDot` | `bool` | `true` | Whether the badge has no text or value and shows as a dot (read-only) |

### Events

None.

## BadgeAppearance

| Value | Description |
|---|---|
| `Accent` | Accent color |
| `Neutral` | Neutral gray |
| `Success` | Success status colors |
| `Warning` | Warning status colors |
| `Danger` | Danger status colors |
| `Informational` | Informational status colors |

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Accent`, `UrbanUI.Brush.Accent.Foreground` | `Accent` |
| `UrbanUI.Brush.Control.Fill.Pressed`, `UrbanUI.Brush.Text.Primary` | `Neutral` |
| `UrbanUI.Brush.Status.Success.*`, `.Warning.*`, `.Danger.*`, `.Info.*` (`Background` and `Foreground`) | Status appearances |
| `UrbanUI.FontSize.Caption` | Text size |

Style `UrbanUI.WPF.BadgeStyle`, template `UrbanUI.WPF.BadgeTemplate`.

## Keyboard and accessibility

- Not focusable.
- The automation peer is a `Text` element named after `DisplayText` (a bullet for a dot). Give the owner a name that explains the count, for example `AutomationProperties.Name="Inbox, 4 unread"`.

## Obsolete aliases

None.

## Related controls

- [NavigationView](../NavigationView/README.md) (`InfoBadge`), [Avatar](../Avatar/README.md) and [TabView](../TabView/README.md).
