# ScrollViewer

The UrbanUI scroll viewer, and the keyed `UrbanUI.Style.ScrollViewer` style for the stock one: thin overlay scroll bars that grow under the pointer.

## Purpose and when to use it

Every UrbanUI control that scrolls already uses this look. For your own scrolling areas you have three options:

- use `urban:ScrollViewer` (this control) where you want it;
- set `Style="{StaticResource UrbanUI.Style.ScrollViewer}"` on a stock `ScrollViewer`;
- style every stock `ScrollViewer` and `ScrollBar`: in an [UrbanWindow](../Window/README.md) this is on by default (`UseModernScrollBars`), and app-wide it comes with `StyleNativeControls="True"` on `ControlsDictionary`.

The bars lie over the right and bottom edge of the content instead of taking a column of their own; leave about 12 DIP of margin when content must never sit under them. See [ScrollBar](../ScrollBar/README.md) for the bar itself.

## Namespace and minimal example

`ScrollViewer` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:ScrollViewer Height="110" Width="240" VerticalScrollBarVisibility="Auto">
    <TextBlock TextWrapping="Wrap" Margin="0,0,12,0"
               Text="UrbanUI scroll bars are slim until you reach for them. This text is long enough to scroll inside the frame, so the bar appears and grows when the pointer moves over it, then shrinks back when it leaves."/>
</urban:ScrollViewer>
```

<img src="../../../../docs/images/scrollviewer-light.png" alt="ScrollViewer in the Light theme" width="288"> <img src="../../../../docs/images/scrollviewer-dark.png" alt="ScrollViewer in the Dark theme" width="288">

## Scenarios

### The keyed style on a stock viewer

```xml
<ScrollViewer Style="{StaticResource UrbanUI.Style.ScrollViewer}" HorizontalScrollBarVisibility="Auto" Height="200">
    <ItemsControl ItemsSource="{Binding Rows}"/>
</ScrollViewer>
```

### One window only

To give a plain `Window` the thin bars without `StyleNativeControls`, add the implicit styles to its resources:

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type ScrollViewer}" BasedOn="{StaticResource UrbanUI.Style.ScrollViewer}"/>
        <Style TargetType="{x:Type ScrollBar}" BasedOn="{StaticResource UrbanUI.Style.ScrollBar}"/>
    </Grid.Resources>
</Grid>
```

### A custom thumb color

```xml
<urban:ScrollViewer ScrollBrush="{DynamicResource UrbanUI.Brush.Accent}" Height="160">
    <StackPanel/>
</urban:ScrollViewer>
```

Prefer overriding the `UrbanUI.Brush.ScrollBar.*` tokens to change every scroll bar at once.

## ScrollViewer

A `System.Windows.Controls.ScrollViewer` that implements the legacy `ITheme` interface (`SetThemeUI`, `GetTheme`). The legacy theme no longer colors the bars.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `ScrollBrush` | `Brush` | `null` | Thumb color. Null uses `UrbanUI.Brush.ScrollBar.Thumb` |
| `ScrollTrackBrush` | `Brush` | `null` | Track color shown while a bar is expanded. Null uses `UrbanUI.Brush.ScrollBar.Track` |

### Events

None of its own.

## Theme tokens and restyling

| Key | Used for |
|---|---|
| `UrbanUI.Style.ScrollBar` | Both scroll bars (see [ScrollBar](../ScrollBar/README.md) for its tokens) |

The template is `UrbanUI.WPF.ScrollViewerTemplate`, shared by `UrbanUI.Style.ScrollViewer` and the implicit style of this control. Its parts are the stock ones: `PART_ScrollContentPresenter`, `PART_VerticalScrollBar` and `PART_HorizontalScrollBar`.

## Keyboard and accessibility

Unchanged from the stock viewer: arrow keys, Page Up, Page Down, Home and End scroll when the viewer has focus, the mouse wheel scrolls, and the scroll pattern is exposed to screen readers.

## Obsolete aliases

None.

## Related controls

- [ScrollBar](../ScrollBar/README.md) for the bar, its tokens and its motion.
- [RichTextBox](../RichTextBox/README.md), which hosts this viewer.
