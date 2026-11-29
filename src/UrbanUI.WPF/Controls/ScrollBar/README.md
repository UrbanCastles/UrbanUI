# ScrollBar

The thin overlay scroll bar of UrbanUI: a slim rounded thumb at rest that grows under the pointer or while it is dragged, with the track and small line arrows fading in. This folder holds styles only.

## Purpose and when to use it

You rarely set this style yourself. Every UrbanUI template that scrolls uses it through `UrbanUI.Style.ScrollViewer`, every `UrbanWindow` applies it to stock scroll viewers and scroll bars (`UseModernScrollBars`), and `StyleNativeControls="True"` applies it app-wide. Use the keyed `UrbanUI.Style.ScrollBar` for a standalone `ScrollBar`, or in a scroll viewer template of your own.

The bar is 12 DIP wide (or high). At rest the thumb is 3 DIP thick; under the pointer or while dragged it grows to 6 DIP, and the track and arrows fade in. Colors, sizes, corner radius and timing all come from theme tokens, so it reads in Dark, Light and High Contrast and over glass.

## Namespace and minimal example

The styles are resources of `ControlsDictionary`; no namespace mapping is needed for a stock `ScrollBar`.

```xml
<ScrollBar Style="{StaticResource UrbanUI.Style.ScrollBar}" Orientation="Horizontal" Width="240" Minimum="0" Maximum="100" ViewportSize="40" Value="30"/>
```

<img src="../../../../docs/images/scrollbar-light.png" alt="ScrollBar in the Light theme" width="288"> <img src="../../../../docs/images/scrollbar-dark.png" alt="ScrollBar in the Dark theme" width="288">

## Scenarios

### Every stock scroll bar in a plain window

`UrbanWindow` does this for you. In another window, add the implicit styles:

```xml
<Grid>
    <Grid.Resources>
        <Style TargetType="{x:Type ScrollViewer}" BasedOn="{StaticResource UrbanUI.Style.ScrollViewer}"/>
        <Style TargetType="{x:Type ScrollBar}" BasedOn="{StaticResource UrbanUI.Style.ScrollBar}"/>
    </Grid.Resources>
</Grid>
```

### Opting an UrbanWindow out

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   UseModernScrollBars="False"/>
```

### Thicker bars and other colors

Override the tokens, here for one area:

```xml
<Grid>
    <Grid.Resources>
        <sys:Double x:Key="UrbanUI.Size.ScrollBar">16</sys:Double>
        <sys:Double x:Key="UrbanUI.Size.ScrollBar.Thumb.Expanded">10</sys:Double>
        <SolidColorBrush x:Key="UrbanUI.Brush.ScrollBar.Thumb" Color="#FF5A8DEE"/>
    </Grid.Resources>
    <ScrollViewer Style="{StaticResource UrbanUI.Style.ScrollViewer}" Height="200"/>
</Grid>
```

A thumb color must keep at least 3:1 contrast with the track and the surfaces it sits on.

## Theme tokens and restyling

| Key | Type | Default | Used for |
|---|---|---|---|
| `UrbanUI.Brush.ScrollBar.Thumb` | `Brush` | Dark `#9A9A9A`, Light `#7C7C7C`, High Contrast window text | Thumb and arrows at rest |
| `UrbanUI.Brush.ScrollBar.Thumb.Hover` | `Brush` | Dark `#C2C2C2`, Light `#5C5C5C`, High Contrast highlight | Thumb and arrows under the pointer |
| `UrbanUI.Brush.ScrollBar.Thumb.Pressed` | `Brush` | Dark `#ADADAD`, Light `#6E6E6E`, High Contrast highlight | Thumb while dragged, pressed arrow |
| `UrbanUI.Brush.ScrollBar.Track` | `Brush` | Dark `#D9202020`, Light `#D9F9F9F9`, High Contrast window | Track while expanded |
| `UrbanUI.Size.ScrollBar` | `double` | 12 | Width of a vertical bar, height of a horizontal one, and the arrow button length |
| `UrbanUI.Size.ScrollBar.Thumb` | `double` | 3 | Thumb thickness at rest |
| `UrbanUI.Size.ScrollBar.Thumb.Expanded` | `double` | 6 | Thumb thickness while expanded |
| `UrbanUI.Size.ScrollBar.Arrow` | `double` | 8 | Arrow glyph size |
| `UrbanUI.CornerRadius.ScrollBar` | `CornerRadius` | 3 | Thumb and track corners |
| `UrbanUI.Duration.ScrollBar.Expand` | `Duration` | 0.167 s | Expand animation |
| `UrbanUI.Duration.ScrollBar.Collapse` | `Duration` | 0.333 s | Collapse animation |

Each color key has a `UrbanUI.Color.*` twin, and all keys are constants on `UrbanResourceKeys` (`ScrollBarThumbBrush`, `SizeScrollBar`, `DurationScrollBarExpand` and so on).

Keys in this folder:

- `UrbanUI.Style.ScrollBar`: the style. `UrbanUI.WPF.ScrollBar.ScrollBarStyle` is the original key and is based on it.
- `UrbanUI.WPF.ScrollBar.VerticalScrollBar` and `UrbanUI.WPF.ScrollBar.HorizontalScrollBar`: the templates. Their parts are `PART_Track`, `TrackBackground`, `DecreaseButton` and `IncreaseButton`.
- `UrbanUI.WPF.ScrollBar.ScrollBarThumb`, `UrbanUI.WPF.ScrollBar.ScrollBarLineButton` and `UrbanUI.WPF.ScrollBar.ScrollBarPageButton`: the thumb, arrow and page area styles.
- `UrbanUI.WPF.ScrollBar.ArrowUp`, `.ArrowDown`, `.ArrowLeft` and `.ArrowRight`: the arrow geometries.

In the templates, the thumb takes the scroll bar's `Foreground` and the track its `Background`, which is how `ScrollViewer.ScrollBrush` overrides them. A template of your own keeps the motion as long as it names the same parts.

## Keyboard and accessibility

- Scrolling with the keyboard and the mouse wheel is done by the scroll viewer and is unchanged.
- The thumb, arrows and page areas are not tab stops, as with the stock bar. The stock scroll bar automation peer is kept.
- With animations turned off (`ThemeManager.AnimationsEnabled`), the bar expands and collapses at once.

## Obsolete aliases

None. `UrbanUI.WPF.ScrollBar.ScrollBarStyle` still works.

## Related controls

- [ScrollViewer](../ScrollViewer/README.md) and [Window](../Window/README.md) (`UseModernScrollBars`).
- [docs/theming.md](../../../../docs/theming.md) for overriding tokens.
