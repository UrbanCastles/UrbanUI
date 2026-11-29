# InfoBar

An inline status message with a severity icon, an optional action and a close button.

## Purpose and when to use it

Use `InfoBar` for a message that belongs to a page and should stay until it is handled or dismissed: "An update is ready", "Sync failed", "You are offline". It sits in the layout and pushes content down, unlike a [Snackbar](../Snackbar/README.md), which floats and goes away by itself.

## Namespace and minimal example

`InfoBar` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:InfoBar Title="Update available" Message="Restart to finish installing." Severity="Warning" Width="420"/>
```

<img src="../../../../docs/images/infobar-light.png" alt="InfoBar in the Light theme" width="468"> <img src="../../../../docs/images/infobar-dark.png" alt="InfoBar in the Dark theme" width="468">

## Scenarios

### Showing it from a view model

Bind `IsOpen` and the texts. The close button sets `IsOpen` to false, which flows back through the binding.

```xml
<urban:InfoBar IsOpen="{Binding IsSyncErrorVisible, Mode=TwoWay}"
               Severity="Error"
               Title="Sync failed"
               Message="{Binding SyncError}"/>
```

### An action button

`ActionContent` takes any element; a button with a command keeps the view model in charge.

```xml
<urban:InfoBar Title="You are offline" Message="Changes are saved on this device." Severity="Informational" IsClosable="False">
    <urban:InfoBar.ActionContent>
        <urban:Button Content="Retry" ButtonAppearance="Secondary" Command="{Binding RetryCommand}"/>
    </urban:InfoBar.ActionContent>
</urban:InfoBar>
```

### Keeping it open

`Closing` can cancel a close; `Closed` reports why the bar closed.

```csharp
private void OnBarClosing(object sender, InfoBarClosingEventArgs e)
{
    if (e.Reason == InfoBarCloseReason.CloseButton && UploadIsRunning)
    {
        e.Cancel = true;
    }
}
```

### Extra content and restyling

The control's `Content` shows below the message. Base a style on `UrbanUI.WPF.InfoBarStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:InfoBar}" BasedOn="{StaticResource UrbanUI.WPF.InfoBarStyle}">
            <Setter Property="Margin" Value="0,0,0,12"/>
        </Style>
    </Grid.Resources>
    <urban:InfoBar Title="Storage almost full" Severity="Warning" IsIconVisible="True">
        <ProgressBar Value="92" Height="4" Margin="0,8,0,0"/>
    </urban:InfoBar>
</Grid>
```

## InfoBar

A `ContentControl`.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `IsOpen` | `bool` | `true` | Whether the bar is shown. A close can be cancelled in `Closing` |
| `Severity` | `InfoBarSeverity` | `Informational` | Selects the icon and colors |
| `Title` | `string` | `null` | Bold title |
| `Message` | `string` | `null` | Message text |
| `IsClosable` | `bool` | `true` | Whether the close button is shown |
| `IsIconVisible` | `bool` | `true` | Whether the severity icon is shown |
| `ActionContent` | `object` | `null` | An action element, usually a button, at the end of the bar |

### Events

| Event | Arguments | Description |
|---|---|---|
| `Closing` | `InfoBarClosingEventArgs` | Before the bar closes. Set `Cancel` to keep it open |
| `Closed` | `InfoBarClosedEventArgs` | After the bar closed |

## InfoBarSeverity

Also used by `Snackbar` and `SnackbarHost.Show`.

| Value | Description |
|---|---|
| `Informational` | Neutral information |
| `Success` | An operation succeeded |
| `Warning` | Something needs attention |
| `Error` | An operation failed |

## InfoBarCloseReason

| Value | Description |
|---|---|
| `CloseButton` | The user pressed the close button |
| `Programmatic` | Code set `IsOpen` to false |

## InfoBarClosingEventArgs

| Property | Type | Description |
|---|---|---|
| `Reason` | `InfoBarCloseReason` | Why the bar is closing |
| `Cancel` | `bool` | Set to true to keep the bar open |

## InfoBarClosedEventArgs

| Property | Type | Description |
|---|---|---|
| `Reason` | `InfoBarCloseReason` | Why the bar closed |

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Status.Info.Background`, `.Info.Foreground` | `Informational` fill and icon |
| `UrbanUI.Brush.Status.Success.Background`, `.Success.Foreground` | `Success` |
| `UrbanUI.Brush.Status.Warning.Background`, `.Warning.Foreground` | `Warning` |
| `UrbanUI.Brush.Status.Danger.Background`, `.Danger.Foreground` | `Error` |
| `UrbanUI.Brush.Text.Primary` | Title and message |
| `UrbanUI.Brush.Control.Fill.Hover`, `UrbanUI.Brush.Control.Fill.Pressed` | Close button |
| `UrbanUI.CornerRadius.Control` | Corners |
| `UrbanUI.String.Dismiss` | Accessible name of the close button |

Style `UrbanUI.WPF.InfoBarStyle`, template `UrbanUI.WPF.InfoBarTemplate`, template part `PART_CloseButton`.

## Keyboard and accessibility

- The close button and the action content are normal tab stops.
- The automation peer is a `StatusBar` with a polite live setting, named "Title: Message", so screen readers announce the bar when it appears.

## Obsolete aliases

None.

## Related controls

- [Snackbar](../Snackbar/README.md) for messages that disappear on their own.
- [ContentDialog](../ContentDialog/README.md) for a message that needs an answer.
- [ProgressRing](../ProgressRing/README.md) for work in progress.
