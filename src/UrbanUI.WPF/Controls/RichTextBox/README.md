# RichTextBox

A themed `RichTextBox` with the UrbanUI field look, the thin scroll bars and a read-only "selectable text" mode.

## Purpose and when to use it

Use it for formatted text editing, or with `TextSelectionEnabled="True"` to show formatted text that users can select and copy but not edit (logs, build output, release notes). It is a `System.Windows.Controls.RichTextBox`, so `Document`, `FlowDocument` and the editing commands work as usual.

## Namespace and minimal example

`RichTextBox` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:RichTextBox Height="90" Width="420">
    <FlowDocument>
        <Paragraph>Rich text with <Bold>bold</Bold> and <Italic>italic</Italic> runs.</Paragraph>
    </FlowDocument>
</urban:RichTextBox>
```

<img src="../../../../docs/images/richtextbox-light.png" alt="RichTextBox in the Light theme" width="468"> <img src="../../../../docs/images/richtextbox-dark.png" alt="RichTextBox in the Dark theme" width="468">

## Scenarios

### Selectable, read-only text

```xml
<urban:RichTextBox TextSelectionEnabled="True" Height="120">
    <FlowDocument>
        <Paragraph>Selectable output that users can copy.</Paragraph>
    </FlowDocument>
</urban:RichTextBox>
```

`TextSelectionEnabled` makes the box read-only and removes its fill, padding and border.

### Loading text from code

```csharp
private void ShowLog(string text)
{
    LogBox.Document = new FlowDocument(new Paragraph(new Run(text)));
}
```

### Restyling

Base a style on `UrbanUI.WPF.ScrollBar.RichTextBoxStyle` (the name is historical; it is the rich text box style).

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type urban:RichTextBox}" BasedOn="{StaticResource UrbanUI.WPF.ScrollBar.RichTextBoxStyle}">
            <Setter Property="FontFamily" Value="Cascadia Mono, Consolas"/>
            <Setter Property="FontSize" Value="13"/>
        </Style>
    </Grid.Resources>
</Grid>
```

## RichTextBox

A `System.Windows.Controls.RichTextBox` that implements the legacy `ITheme` interface (`SetThemeUI`, `GetTheme`).

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `TextSelectionEnabled` | `bool` | `false` | Read-only display mode without fill, padding and border |
| `ScrollBrush` | `Brush` | `null` | Thumb color of the scroll bars. Null uses `UrbanUI.Brush.ScrollBar.Thumb` |
| `ScrollTrackBrush` | `Brush` | `null` | Track color of the expanded scroll bars. Null uses `UrbanUI.Brush.ScrollBar.Track` |

### Events

None of its own.

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Brush.Control.Fill`, `UrbanUI.Brush.Control.Fill.Hover` | Fill, and the fill under the pointer |
| `UrbanUI.Brush.Control.StrokeStrong` | Outline |
| `UrbanUI.Brush.Text.Primary` | Text and caret |
| `UrbanUI.FontFamily.Text` | Font |
| `UrbanUI.Brush.ScrollBar.*` | Scroll bars, through its UrbanUI [ScrollViewer](../ScrollViewer/README.md) |

Styles: `UrbanUI.WPF.ScrollBar.RichTextBoxStyle` (implicit) and `DefaultRichTextBoxStyle`, template `RTBContentTemplateStyle` with the part `PART_ContentHost` (an UrbanUI `ScrollViewer`).

## Keyboard and accessibility

The keys and the automation peer of the stock `RichTextBox`: Tab moves focus unless `AcceptsTab` is true, and the text pattern lets screen readers read the document.

## Obsolete aliases

None.

## Related controls

- [TextField](../TextField/README.md) for plain text.
- [ScrollViewer](../ScrollViewer/README.md) and [ScrollBar](../ScrollBar/README.md).
