# TextField

A text box with a header, placeholder, helper text, error text, a leading icon and a clear button.

## Purpose and when to use it

Use `TextField` for form inputs. It is a `TextBox`, so `Text`, `MaxLength`, `AcceptsReturn` and validation work as usual; it adds the parts a form needs around the box. It shows `ErrorText`, or the first validation error of a binding, under the box in the danger color.

For search with suggestions, use [AutoSuggestBox](../AutoSuggestBox/README.md). For numbers, use [NumberBox](../NumberBox/README.md).

## Namespace and minimal example

`TextField` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:TextField Header="Name" PlaceholderText="Type a name" HelperText="Shown on your profile" Width="280"/>
```

<img src="../../../../docs/images/textfield-light.png" alt="TextField in the Light theme" width="328"> <img src="../../../../docs/images/textfield-dark.png" alt="TextField in the Dark theme" width="328">

## Scenarios

### Binding with validation

Errors from the binding (`ValidatesOnDataErrors`, `ValidatesOnNotifyDataErrors` or a validation rule) show the same way as `ErrorText`.

```xml
<urban:TextField Header="Email"
                 Icon="{x:Static urban:UrbanIcons.Person}"
                 Text="{Binding Email, UpdateSourceTrigger=PropertyChanged, ValidatesOnNotifyDataErrors=True}"
                 PlaceholderText="name@example.com"/>
```

### An error from the view model

```xml
<urban:TextField Header="User name" Text="{Binding UserName, UpdateSourceTrigger=PropertyChanged}" ErrorText="{Binding UserNameError}"/>
```

```csharp
public sealed class SignUpViewModel : INotifyPropertyChanged
{
    private string _userName = string.Empty;

    public string UserName
    {
        get => _userName;
        set
        {
            _userName = value ?? string.Empty;
            UserNameError = _userName.Length < 3 ? "Use at least 3 characters." : null;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(UserName)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(UserNameError)));
        }
    }

    public string UserNameError { get; private set; }

    public event PropertyChangedEventHandler PropertyChanged;
}
```

### Multi-line notes and restyling

Base a style on `UrbanUI.WPF.TextFieldStyle`.

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:TextField}" BasedOn="{StaticResource UrbanUI.WPF.TextFieldStyle}">
            <Setter Property="CornerRadius" Value="8"/>
        </Style>
    </Grid.Resources>
    <urban:TextField Header="Notes" AcceptsReturn="True" TextWrapping="Wrap" Height="120" IsClearButtonEnabled="False"/>
</Grid>
```

## TextField

A `TextBox`.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Header` | `object` | `null` | Content above the field |
| `PlaceholderText` | `string` | `null` | Hint shown while the field is empty |
| `HelperText` | `string` | `null` | Text below the field while there is no error |
| `ErrorText` | `string` | `null` | Error message. A non-empty value puts the field in the error state |
| `Icon` | `Geometry` | `null` | Geometry drawn at the start of the field |
| `IsClearButtonEnabled` | `bool` | `true` | Whether the clear button can appear. It shows while an editable, single-line field has focus and text |
| `CornerRadius` | `CornerRadius` | `4` | Corners of the field |
| `HasError` | `bool` | `false` | Whether `ErrorText` is set or a binding validation error exists (read-only) |
| `DisplayErrorText` | `string` | empty | The message in the error slot: `ErrorText` or the first validation error (read-only) |

### Events

None beyond those of `TextBox`.

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Control.Fill`, `.Fill.Hover`, `.Fill.Pressed`, `.Fill.Disabled` | Field fill |
| `UrbanUI.Brush.Control.StrokeStrong`, `UrbanUI.Brush.Accent` | Outline and the focus underline |
| `UrbanUI.Brush.Status.Danger.Foreground` | Error outline and error text |
| `UrbanUI.Brush.Text.Primary`, `.Text.Secondary`, `.Text.Disabled` | Text, header, helper and placeholder |
| `UrbanUI.Size.ControlHeight`, `UrbanUI.FontSize.Caption` | Height and the helper text size |
| `UrbanUI.Style.ScrollViewer` | Text area |
| `UrbanUI.String.ClearText` | Accessible name of the clear button |

Style `UrbanUI.WPF.TextFieldStyle`, template `UrbanUI.WPF.TextFieldTemplate`, template parts `PART_ContentHost` and `PART_ClearButton`.

## Keyboard and accessibility

- Escape clears the text while the clear button is visible.
- The clear button is not a tab stop, so Tab moves straight to the next field.
- The automation peer uses the `Header` as the name and the `PlaceholderText` as the help text.

## Obsolete aliases

None.

## Related controls

- [NumberBox](../NumberBox/README.md), [AutoSuggestBox](../AutoSuggestBox/README.md) and [RichTextBox](../RichTextBox/README.md) for other inputs.
- [ContentDialog](../ContentDialog/README.md) for forms in a dialog.
