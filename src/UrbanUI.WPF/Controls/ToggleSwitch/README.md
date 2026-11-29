# ToggleSwitch

An on and off switch with a header and on and off labels, based on `ToggleButton`.

## Purpose and when to use it

Use `ToggleSwitch` for a setting that takes effect at once: Wi-Fi, notifications, dark mode. For a choice that is applied later with a Save button, a check box reads better (see [native controls](../../../../docs/native-controls.md)).

`IsChecked` is the state. Three-state mode is turned off, so the value is always `true` or `false`.

## Namespace and minimal example

`ToggleSwitch` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:ToggleSwitch Header="Notifications" IsChecked="True"/>
```

<img src="../../../../docs/images/toggleswitch-light.png" alt="ToggleSwitch in the Light theme" width="127"> <img src="../../../../docs/images/toggleswitch-dark.png" alt="ToggleSwitch in the Dark theme" width="127">

## Scenarios

### Binding and commands

`IsChecked` binds two-way by default (it is the `ToggleButton` property). `Command` runs on every toggle, after the state changed.

```xml
<urban:ToggleSwitch Header="Sync over metered connections"
                    IsChecked="{Binding SyncOnMetered}"
                    Command="{Binding SaveSettingsCommand}"/>
```

### Custom labels

`OnContent` and `OffContent` replace the localized "On" and "Off" strings and can be any content. `StateContent` holds the one in effect, for templates and tests.

```xml
<urban:ToggleSwitch Header="Visibility" OnContent="Public" OffContent="Private"/>
```

### Restyling

Base a style on `UrbanUI.WPF.ToggleSwitchStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:ToggleSwitch}" BasedOn="{StaticResource UrbanUI.WPF.ToggleSwitchStyle}">
            <Setter Property="CornerRadius" Value="4"/>
            <Setter Property="Margin" Value="0,0,0,12"/>
        </Style>
    </Grid.Resources>
</Grid>
```

## ToggleSwitch

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Header` | `object` | `null` | Content above the switch |
| `OnContent` | `object` | `null` | Label while on. Null uses the `UrbanUI.String.On` text |
| `OffContent` | `object` | `null` | Label while off. Null uses the `UrbanUI.String.Off` text |
| `CornerRadius` | `CornerRadius` | `8` | Corners of the track |
| `StateContent` | `object` | "Off" | The label in effect: `OnContent` or `OffContent` (read-only) |

`IsChecked`, `Command`, `CommandParameter` and the `Checked`, `Unchecked` and `Click` events come from `ToggleButton`. `IsThreeState` is always false.

### Events

None of its own.

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Control.StrokeStrong` | Track outline and knob while off |
| `UrbanUI.Brush.Control.Fill.Hover` | Track fill under the pointer while off |
| `UrbanUI.Brush.Accent`, `UrbanUI.Brush.Accent.Hover` | Track while on |
| `UrbanUI.Brush.Accent.Foreground` | Knob while on |
| `UrbanUI.Brush.Text.Primary` | Header and label |
| `UrbanUI.String.On`, `UrbanUI.String.Off` | Default labels |
| `UrbanUI.Duration.Fast` | Knob animation |

Style `UrbanUI.WPF.ToggleSwitchStyle`, template `UrbanUI.WPF.ToggleSwitchTemplate`, template parts `PART_Track` and `PART_Knob`.

## Keyboard and accessibility

- Space and Enter toggle the switch.
- The automation peer is the toggle button peer with the class name `ToggleSwitch`, named after the `Header`, and supports the toggle pattern.
- With animations turned off, the knob jumps instead of sliding.

## Obsolete aliases

None.

## Related controls

- [SettingsCard](../SettingsCard/README.md): the usual home of a switch in a settings page.
- [Button](../Button/README.md) for actions.
