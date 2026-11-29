# Snackbar

A short message that floats over the content and goes away by itself, with an optional action such as Undo. A `SnackbarHost` stacks and queues them.

## Purpose and when to use it

Use a snackbar to confirm something the user just did ("Saved", "Message sent") or to offer a quick undo. It does not block and needs no answer. Place one `SnackbarHost` over the page content and call `Show` on it.

For a message that must stay until it is handled, use an [InfoBar](../InfoBar/README.md). For a question, use a [ContentDialog](../ContentDialog/README.md).

## Namespace and minimal example

`Snackbar` and `SnackbarHost` live in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:Snackbar Title="Saved" Message="All changes were stored." Severity="Success" ActionContent="Undo" Width="380"/>
```

<img src="../../../../docs/images/snackbar-light.png" alt="Snackbar in the Light theme" width="428"> <img src="../../../../docs/images/snackbar-dark.png" alt="Snackbar in the Dark theme" width="428">

That is what one snackbar looks like. In an app you create them through a host, as below.

## Scenarios

### A host over the page

Put the host in the same grid cell as the page, after it, so it draws on top.

```xml
<Grid>
    <ContentControl Content="{Binding CurrentPage}"/>
    <urban:SnackbarHost x:Name="Snacks" Placement="BottomCenter" MaxVisible="3"/>
</Grid>
```

```csharp
private void OnSaved()
{
    Snacks.Show("Saved", "All changes were stored.", InfoBarSeverity.Success);
}
```

### Undo with a command

Build the snackbar yourself to add an action. The action button closes the snackbar with the `Action` reason and runs `ActionCommand`.

```csharp
private void OnDeleted(string fileName)
{
    var snackbar = new Snackbar
    {
        Title = "Deleted",
        Message = fileName,
        ActionContent = "Undo",
        ActionCommand = UndoDeleteCommand,
        ActionCommandParameter = fileName,
        Duration = TimeSpan.FromSeconds(8)
    };
    snackbar.Closed += (s, e) =>
    {
        if (e.Reason == SnackbarCloseReason.Timeout)
        {
            DeleteForGood(fileName);
        }
    };
    Snacks.Show(snackbar);
}
```

### Messages that stay, and restyling

`Timeout.InfiniteTimeSpan` keeps a snackbar until the user or code closes it. Base styles on `UrbanUI.WPF.SnackbarStyle` and `UrbanUI.WPF.SnackbarHostStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:SnackbarHost}" BasedOn="{StaticResource UrbanUI.WPF.SnackbarHostStyle}">
            <Setter Property="Placement" Value="TopRight"/>
            <Setter Property="Margin" Value="0,48,0,0"/>
        </Style>
    </Grid.Resources>
</Grid>
```

## Snackbar

A `ContentControl`. Its `Content` shows below the message. A new snackbar is informational and closes after five seconds.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Title` | `string` | `null` | Bold title |
| `Message` | `string` | `null` | Message text |
| `Severity` | `InfoBarSeverity` | `Informational` | Selects the icon and its color |
| `ActionContent` | `object` | `null` | Content of the action button. Null hides the button |
| `ActionCommand` | `ICommand` | `null` | Command the action button runs |
| `ActionCommandParameter` | `object` | `null` | Parameter passed to `ActionCommand` |
| `IsClosable` | `bool` | `true` | Whether the close button is shown |
| `Duration` | `TimeSpan` | 5 seconds | How long it stays. `Timeout.InfiniteTimeSpan` keeps it; zero and negative values are rejected |

### Methods

| Method | Description |
|---|---|
| `Close()` | Closes the snackbar with the `Programmatic` reason |

### Events

| Event | Arguments | Description |
|---|---|---|
| `Closed` | `SnackbarClosedEventArgs` | After the snackbar closed |

## SnackbarHost

A `Control` that stacks snackbars over its area and queues the extra ones. It is not focusable and does not block clicks where no snackbar is shown.

| Property | Type | Default | Description |
|---|---|---|---|
| `MaxVisible` | `int` | `3` | How many show at once. Values below 1 become 1 |
| `Placement` | `SnackbarPlacement` | `BottomCenter` | Where the stack sits |
| `DefaultDuration` | `TimeSpan` | 5 seconds | Duration used by `Show(title, message, ...)` when none is passed |

| Method | Description |
|---|---|
| `Show(Snackbar snackbar)` | Shows the snackbar, or queues it when `MaxVisible` are showing. Returns the same snackbar |
| `Show(string title, string message, InfoBarSeverity severity = Informational, TimeSpan? duration = null)` | Creates, shows and returns a snackbar |
| `CloseAll()` | Closes every visible and queued snackbar |

Template part: `PART_ItemsHost`.

## SnackbarCloseReason

| Value | Description |
|---|---|
| `Timeout` | The display time ran out |
| `CloseButton` | The user pressed the close button |
| `Action` | The user pressed the action button |
| `Programmatic` | Code called `Close()` or `CloseAll()` |

## SnackbarPlacement

| Value | Description |
|---|---|
| `BottomCenter` | Bottom edge, centered |
| `BottomRight` | Bottom right corner |
| `TopCenter` | Top edge, centered |
| `TopRight` | Top right corner |

## SnackbarClosedEventArgs

| Property | Type | Description |
|---|---|---|
| `Reason` | `SnackbarCloseReason` | Why the snackbar closed |

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Surface.Overlay` | Snackbar surface |
| `UrbanUI.Brush.Status.Info.Foreground`, `.Success.Foreground`, `.Warning.Foreground`, `.Danger.Foreground` | Severity icon |
| `UrbanUI.Brush.Text.Primary`, `UrbanUI.Brush.Text.Secondary` | Title and message |
| `UrbanUI.Brush.Accent.Text` | Action button text |
| `UrbanUI.Brush.Control.Fill.Hover`, `UrbanUI.Brush.Control.Fill.Pressed` | Buttons |
| `UrbanUI.Color.Shadow`, `UrbanUI.CornerRadius.Overlay` | Shadow and corners |
| `UrbanUI.String.Dismiss` | Accessible name of the close button |

Styles: `UrbanUI.WPF.SnackbarStyle` and `UrbanUI.WPF.SnackbarHostStyle`. Template parts of a snackbar: `PART_CloseButton` and `PART_ActionButton`.

## Keyboard and accessibility

- Snackbars do not take focus when they appear; their buttons are normal tab stops while they are shown.
- The automation peer is a `StatusBar` with a polite live setting, so screen readers announce the title and message.
- With animations turned off (`ThemeManager.AnimationsEnabled`), snackbars appear and leave without motion.

## Obsolete aliases

None.

## Related controls

- [InfoBar](../InfoBar/README.md) for messages that stay in the page.
- [ContentDialog](../ContentDialog/README.md) for questions.
- [Window](../Window/README.md): a good place for one host per window.
