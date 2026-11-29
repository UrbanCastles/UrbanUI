# Avatar

A round user picture with an initials fallback and a stable color per name.

## Purpose and when to use it

Use `Avatar` wherever a person appears: a signed-in user, a contact list, comment authors. Without a picture it shows up to two initials from `DisplayName` on one of eight theme colors, picked from the name so the same person always gets the same color. Without a name it shows a person icon.

## Namespace and minimal example

`Avatar` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<StackPanel Orientation="Horizontal">
    <urban:Avatar DisplayName="Rey Urbano" Margin="0,0,8,0"/>
    <urban:Avatar DisplayName="Ada Lovelace" Size="32" Margin="0,0,8,0" VerticalAlignment="Center"/>
    <urban:Avatar Size="48"/>
</StackPanel>
```

<img src="../../../../docs/images/avatar-light.png" alt="Avatar in the Light theme" width="184"> <img src="../../../../docs/images/avatar-dark.png" alt="Avatar in the Dark theme" width="184">

## Scenarios

### A picture with a fallback

`ImageSource` replaces the initials when set. Bind both, so the initials show until the picture arrives.

```xml
<urban:Avatar DisplayName="{Binding Name}" ImageSource="{Binding Photo}" Size="56"/>
```

### Your own initials

`Initials` replaces the computed ones, for names where the first letters are not what people use.

```xml
<urban:Avatar DisplayName="Grace Brewster Murray Hopper" Initials="GH"/>
```

### Restyling

Base a style on `UrbanUI.WPF.AvatarStyle`. Override the `UrbanUI.Brush.Avatar.0` to `.7` tokens to change the eight colors.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:Avatar}" BasedOn="{StaticResource UrbanUI.WPF.AvatarStyle}">
            <Setter Property="FontWeight" Value="Bold"/>
        </Style>
    </Grid.Resources>
</Grid>
```

## Avatar

A `Control`, not focusable.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `DisplayName` | `string` | `null` | Person's name. Drives the initials and the color |
| `Initials` | `string` | `null` | Initials that replace the computed ones |
| `ImageSource` | `ImageSource` | `null` | Picture. When set it replaces the initials |
| `Size` | `double` | `40` | Diameter. Must be greater than zero |
| `DisplayInitials` | `string` | empty | Initials drawn when there is no picture (read-only) |
| `ColorIndex` | `int` | `0` | Palette slot, 0 to 7, that selects the background (read-only) |

### Events

None.

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Avatar.0` to `UrbanUI.Brush.Avatar.7` | Background colors |
| `UrbanUI.Brush.Avatar.Foreground` | Initials and the person icon (white in every theme, for contrast on the avatar colors) |

Style `UrbanUI.WPF.AvatarStyle`, template `UrbanUI.WPF.AvatarTemplate`, template parts `PART_Image`, `PART_Initials` and `PART_Person`.

## Keyboard and accessibility

- Not focusable.
- The automation peer is an `Image` named after `DisplayName`.

## Obsolete aliases

None.

## Related controls

- [Badge](../Badge/README.md) for a presence dot.
- [NavigationView](../NavigationView/README.md) (`PaneFooter`) for the signed-in user.
