# ContentDialog

A modal dialog drawn inside the window, over a dimmed copy of the page, with up to three buttons and an awaitable result.

## Purpose and when to use it

Use `ContentDialog` to confirm a destructive action, ask for a short input, or show a blocking message. It stays inside the window (no second top-level window), follows the theme, and returns a `ContentDialogResult` from `ShowAsync()`.

Keep dialogs short. For a message that needs no answer, use an [InfoBar](../InfoBar/README.md) in the page or a [Snackbar](../Snackbar/README.md). For search-and-run, use the [CommandPalette](../CommandPalette/README.md).

## Namespace and minimal example

`ContentDialog` and `ContentDialogHost` live in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:ContentDialog Title="Delete this file?"
                     Content="This action cannot be undone."
                     PrimaryButtonText="Delete"
                     CloseButtonText="Cancel"
                     DefaultButton="Primary"
                     DialogMinWidth="300"/>
```

<img src="../../../../docs/images/contentdialog-light.png" alt="ContentDialog in the Light theme" width="396"> <img src="../../../../docs/images/contentdialog-dark.png" alt="ContentDialog in the Dark theme" width="396">

A dialog is usually created in code and shown with `ShowAsync()`, as below. The XAML form is handy in a resource or a design view.

## Scenarios

### Confirm from code-behind

`ShowAsync()` finds the host of the active window: the built-in `PART_DialogHost` of an `UrbanWindow`, or the first `ContentDialogHost` in the window's content. It completes when the dialog closes.

```csharp
private async void OnDeleteClick(object sender, RoutedEventArgs e)
{
    var dialog = new ContentDialog
    {
        Title = "Delete this file?",
        Content = "This action cannot be undone.",
        PrimaryButtonText = "Delete",
        CloseButtonText = "Cancel",
        DefaultButton = ContentDialogButton.Primary
    };
    ContentDialogResult result = await dialog.ShowAsync(this);
    if (result == ContentDialogResult.Primary)
    {
        DeleteFile();
    }
}
```

### Validate before closing

The button click events and `Closing` can cancel the close. Here the primary button stays disabled until the name is filled in, and the click is cancelled when the name is taken.

```xml
<urban:ContentDialog x:Name="RenameDialog" Title="Rename" PrimaryButtonText="Save" CloseButtonText="Cancel"
                     IsPrimaryButtonEnabled="{Binding CanSave}">
    <urban:TextField Header="New name" Text="{Binding NewName, UpdateSourceTrigger=PropertyChanged}"
                     ErrorText="{Binding NameError}"/>
</urban:ContentDialog>
```

```csharp
private void OnRenamePrimaryClick(object sender, ContentDialogButtonClickEventArgs e)
{
    if (NameIsTaken(RenameDialog.Content))
    {
        e.Cancel = true;
    }
}
```

`Closing` fires for every close path (buttons, Escape and `Hide()`); `Hide()` closes with `ContentDialogResult.None` and cannot be cancelled.

### A host in a plain Window

`UrbanWindow` already contains a host. In a standard `Window`, wrap the page in a `ContentDialogHost` and pass it, or the window, to `ShowAsync`.

```xml
<urban:ContentDialogHost x:Name="DialogHost">
    <Grid>
        <TextBlock Text="Page content"/>
    </Grid>
</urban:ContentDialogHost>
```

### Restyling

Base a style on `UrbanUI.WPF.ContentDialogStyle`. The buttons use `UrbanUI.WPF.ContentDialogButtonStyle` and `UrbanUI.WPF.ContentDialogPrimaryButtonStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:ContentDialog}" BasedOn="{StaticResource UrbanUI.WPF.ContentDialogStyle}">
            <Setter Property="DialogMaxWidth" Value="640"/>
        </Style>
    </Grid.Resources>
</Grid>
```

## ContentDialog

A `ContentControl`. `Content` is the body.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Title` | `object` | `null` | Title above the body |
| `PrimaryButtonText` | `string` | empty | Text of the primary button. Empty hides the button |
| `SecondaryButtonText` | `string` | empty | Text of the secondary button. Empty hides the button |
| `CloseButtonText` | `string` | empty | Text of the close button. Empty hides the button |
| `DefaultButton` | `ContentDialogButton` | `None` | Button that gets focus when the dialog opens and runs on Enter |
| `IsPrimaryButtonEnabled` | `bool` | `true` | Whether the primary button can be used |
| `IsSecondaryButtonEnabled` | `bool` | `true` | Whether the secondary button can be used |
| `DialogMaxWidth` | `double` | `548` | Widest the dialog can be |
| `DialogMinWidth` | `double` | `320` | Narrowest the dialog can be |
| `IsOpen` | `bool` | `false` | Whether the dialog is shown (read-only) |

### Methods

| Method | Description |
|---|---|
| `ShowAsync()` | Shows the dialog in the host of the active window. Throws `InvalidOperationException` when there is no host or the host already shows a dialog |
| `ShowAsync(ContentDialogHost host)` | Shows the dialog in the given host |
| `ShowAsync(Window owner)` | Shows the dialog in the host of the given window |
| `Hide()` | Closes the dialog with `ContentDialogResult.None` |

### Events

| Event | Arguments | Description |
|---|---|---|
| `Opened` | `EventArgs` | After the dialog is shown |
| `Closing` | `ContentDialogClosingEventArgs` | Before it closes. Set `Cancel` to keep it open |
| `Closed` | `ContentDialogClosedEventArgs` | After it closed |
| `PrimaryButtonClick` | `ContentDialogButtonClickEventArgs` | The primary button was clicked. Set `Cancel` to keep the dialog open |
| `SecondaryButtonClick` | `ContentDialogButtonClickEventArgs` | The secondary button was clicked |
| `CloseButtonClick` | `ContentDialogButtonClickEventArgs` | The close button was clicked |

## ContentDialogHost

A `ContentControl` that shows the page (its content) and, above it, the layer for one open dialog. `UrbanWindow` contains one named `PART_DialogHost`. It is not focusable.

| Property | Type | Default | Description |
|---|---|---|---|
| `IsDialogOpen` | `bool` | `false` | Whether a dialog is shown in this host (read-only) |

Template parts: `PART_DialogLayer` (a `Grid`) and `PART_ContentHost`. While a dialog is open, the page under it ignores the mouse, and Tab and the arrow keys cycle inside the dialog. When it closes, focus goes back to the element that had it before.

## ContentDialogButton

| Value | Description |
|---|---|
| `None` | No button |
| `Primary` | The primary button |
| `Secondary` | The secondary button |
| `Close` | The close button |

## ContentDialogResult

| Value | Description |
|---|---|
| `None` | Closed with the close button, Escape or `Hide()` |
| `Primary` | Closed with the primary button |
| `Secondary` | Closed with the secondary button |

## ContentDialogClosingEventArgs

| Property | Type | Description |
|---|---|---|
| `Result` | `ContentDialogResult` | Result the dialog is about to close with |
| `Cancel` | `bool` | Set to true to keep the dialog open |

## ContentDialogClosedEventArgs

| Property | Type | Description |
|---|---|---|
| `Result` | `ContentDialogResult` | Result the dialog closed with |

## ContentDialogButtonClickEventArgs

| Property | Type | Description |
|---|---|---|
| `Cancel` | `bool` | Set to true to keep the dialog open after the click |

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Surface.Smoke` | Dimmed layer over the page |
| `UrbanUI.Brush.Surface.Overlay`, `UrbanUI.Brush.Surface.Layer` | Dialog body and button bar |
| `UrbanUI.Brush.Control.Stroke`, `UrbanUI.Brush.Divider` | Outline and the line above the buttons |
| `UrbanUI.Brush.Accent`, `.Accent.Hover`, `.Accent.Pressed`, `.Accent.Foreground` | Primary button |
| `UrbanUI.Brush.Control.Fill`, `.Fill.Hover`, `.Fill.Pressed`, `.Fill.Disabled` | Other buttons |
| `UrbanUI.Color.Shadow`, `UrbanUI.CornerRadius.Overlay` | Shadow and corners |
| `UrbanUI.FontSize.Subtitle` | Title |

Styles: `UrbanUI.WPF.ContentDialogStyle`, `UrbanUI.WPF.ContentDialogHostStyle`, `UrbanUI.WPF.ContentDialogButtonStyle` and `UrbanUI.WPF.ContentDialogPrimaryButtonStyle`. Template parts of the dialog: `PART_PrimaryButton`, `PART_SecondaryButton` and `PART_CloseButton`.

## Keyboard and accessibility

- Opening moves focus to the `DefaultButton`, or to the first focusable element. Tab, Ctrl+Tab and the arrow keys cycle inside the dialog.
- Escape closes with `ContentDialogResult.None`. Enter runs the `DefaultButton`, unless a button or a multi-line text box has focus.
- The automation peer reports a `Window` marked as a dialog, named after the `Title`.

## Obsolete aliases

None.

## Related controls

- [Window](../Window/README.md): `UrbanWindow` hosts dialogs out of the box.
- [InfoBar](../InfoBar/README.md) and [Snackbar](../Snackbar/README.md) for messages that need no answer.
- [TextField](../TextField/README.md) for inputs inside a dialog.
