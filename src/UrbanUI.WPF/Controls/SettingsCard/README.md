# SettingsCard

A row for one setting: an icon, a header, a description and a control on the right. It can also act as a button that opens a sub-page.

## Purpose and when to use it

Use `SettingsCard` to build settings pages that look like Windows Settings. Put the control that changes the setting (a [ToggleSwitch](../ToggleSwitch/README.md), a `ComboBox`, a [NumberBox](../NumberBox/README.md)) in its content. Set `IsClickEnabled` for rows that navigate somewhere; they get a chevron and behave like a button.

When the card is narrower than `WrapThreshold`, right-aligned content moves under the header, so the text is never cut.

## Namespace and minimal example

`SettingsCard` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:SettingsCard Header="Theme" Description="Choose how the app looks" HeaderIcon="{x:Static urban:UrbanIcons.Palette}" Width="420">
    <urban:ToggleSwitch IsChecked="True"/>
</urban:SettingsCard>
```

<img src="../../../../docs/images/settingscard-light.png" alt="SettingsCard in the Light theme" width="468"> <img src="../../../../docs/images/settingscard-dark.png" alt="SettingsCard in the Dark theme" width="468">

## Scenarios

### Bound settings

```xml
<StackPanel>
    <urban:SettingsCard Header="Notifications" Description="Show a toast when a job finishes" HeaderIcon="{x:Static urban:UrbanIcons.Info}">
        <urban:ToggleSwitch IsChecked="{Binding NotifyOnFinish}"/>
    </urban:SettingsCard>
    <urban:SettingsCard Header="Parallel jobs" Description="How many jobs run at once">
        <urban:NumberBox Value="{Binding ParallelJobs}" Minimum="1" Maximum="16" Width="120"/>
    </urban:SettingsCard>
</StackPanel>
```

### A row that opens a page

`Command` runs and `Click` is raised when the card is invoked by mouse, Enter or Space.

```xml
<urban:SettingsCard Header="Keyboard shortcuts" Description="View every shortcut"
                    HeaderIcon="{x:Static urban:UrbanIcons.Keyboard}"
                    IsClickEnabled="True"
                    Command="{Binding OpenShortcutsCommand}"/>
```

### Stacked content and restyling

`ContentAlignment="Vertical"` always puts the content under the header, which suits wide controls such as a list. Base a style on `UrbanUI.WPF.SettingsCardStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:SettingsCard}" BasedOn="{StaticResource UrbanUI.WPF.SettingsCardStyle}">
            <Setter Property="Margin" Value="0,0,0,4"/>
        </Style>
    </Grid.Resources>
    <urban:SettingsCard Header="Excluded folders" ContentAlignment="Vertical">
        <ListBox ItemsSource="{Binding ExcludedFolders}" Height="96"/>
    </urban:SettingsCard>
</Grid>
```

## SettingsCard

A `ContentControl`. It is focusable only while `IsClickEnabled` is true.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Header` | `object` | `null` | The setting's title |
| `Description` | `object` | `null` | Explanation below the header |
| `HeaderIcon` | `Geometry` | `null` | Icon before the header |
| `IsClickEnabled` | `bool` | `false` | Whether the whole card acts as a button. Also makes it focusable |
| `ActionIcon` | `Geometry` | `UrbanIcons.ChevronRight` | Icon at the end of a clickable card |
| `IsActionIconVisible` | `bool` | `true` | Whether the action icon shows on a clickable card |
| `Command` | `ICommand` | `null` | Runs when a clickable card is invoked |
| `CommandParameter` | `object` | `null` | Parameter passed to `Command` |
| `ContentAlignment` | `SettingsCardContentAlignment` | `Right` | Where the content goes |
| `WrapThreshold` | `double` | `476` | Width below which right-aligned content moves under the header |
| `IsWrapped` | `bool` | `false` | Whether the content is stacked under the header right now (read-only) |
| `IsPressed` | `bool` | `false` | Whether a clickable card is being pressed (read-only) |

### Events

| Event | Arguments | Description |
|---|---|---|
| `Click` | `RoutedEventArgs` | Bubbling routed event raised when a clickable card is invoked |

## SettingsCardContentAlignment

| Value | Description |
|---|---|
| `Right` | Content at the right edge, beside the header |
| `Left` | Content next to the header, left aligned |
| `Vertical` | Content stacked below the header |

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Control.Fill`, `.Fill.Hover`, `.Fill.Pressed`, `.Fill.Disabled` | Card fill and the clickable states |
| `UrbanUI.Brush.Control.Stroke` | Outline |
| `UrbanUI.Brush.Text.Primary`, `.Text.Secondary`, `.Text.Disabled` | Header, description and icons |
| `UrbanUI.FontSize.Body`, `UrbanUI.FontSize.Caption` | Header and description sizes |
| `UrbanUI.CornerRadius.Control` | Corners |

Style `UrbanUI.WPF.SettingsCardStyle`, template `UrbanUI.WPF.SettingsCardTemplate`.

## Keyboard and accessibility

- A clickable card is one tab stop; Enter and Space invoke it, and it shows the focus ring.
- The automation peer is named after the `Header` and offers the invoke pattern on clickable cards.
- A card that is not clickable is not focusable, so Tab goes straight to the control inside it.

## Obsolete aliases

None.

## Related controls

- [ToggleSwitch](../ToggleSwitch/README.md), [NumberBox](../NumberBox/README.md) and [TextField](../TextField/README.md) for the content.
- [Card](../Card/README.md) for content cards.
