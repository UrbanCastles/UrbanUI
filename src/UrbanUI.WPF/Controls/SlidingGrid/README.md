# SlidingGrid

`SlideUpGrid`: a content host that slides and fades its new content in whenever the content changes. One of the original UrbanUI controls.

## Purpose and when to use it

Use `SlideUpGrid` as the page host of a simple app: set its `Content` to the next page and it slides in from the chosen side. The showcase uses it under its navigation view. With animations turned off (`ThemeManager.AnimationsEnabled`), the content simply changes.

## Namespace and minimal example

`SlideUpGrid` and `SlideDirection` live in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:SlideUpGrid Direction="Up" AnimationSpeed="300" Width="360" Height="120">
    <Border BorderBrush="{DynamicResource UrbanUI.Brush.Control.Stroke}" BorderThickness="1" CornerRadius="4" Padding="16">
        <TextBlock Text="Page 1" FontSize="20"/>
    </Border>
</urban:SlideUpGrid>
```

<img src="../../../../docs/images/slidinggrid-light.png" alt="SlideUpGrid in the Light theme" width="408"> <img src="../../../../docs/images/slidinggrid-dark.png" alt="SlideUpGrid in the Dark theme" width="408">

## Scenarios

### A page host bound to the current page

```xml
<urban:SlideUpGrid Content="{Binding CurrentPage}" Direction="Left" AnimationSpeed="260" OpacityOnSlide="True"/>
```

### Swapping pages in code

```csharp
private void ShowPage(UserControl page)
{
    PageHost.Content = page;
}
```

The slide distance is half the host's height (or width), so it looks the same in small and large hosts.

## SlideUpGrid

A `UserControl` that implements the legacy `ITheme` interface (`SetThemeUI`, `GetTheme`; the theme does not change its look). A second constructor, `SlideUpGrid(Theme theme)`, takes a legacy theme.

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Direction` | `SlideDirection` | `Up` | Side the new content slides in from |
| `OpacityOnSlide` | `bool` | `true` | Whether the content fades in while it slides |
| `AnimationSpeed` | `double` | `350` | Slide duration in milliseconds. Negative and non-finite values become 0 |

### Events

None of its own.

## SlideDirection

| Value | Description |
|---|---|
| `Up` | The content moves up into place, coming from below |
| `Down` | The content moves down into place, coming from above |
| `Left` | The content moves left into place, coming from the right |
| `Right` | The content moves right into place, coming from the left |

## Theme tokens and restyling

None. The control uses an UrbanUI [ContentPresenter](../ContentPresenter/README.md) in its own template to notice content changes.

## Keyboard and accessibility

A layout host: the content keeps its own keys and automation. Moving to a new page does not move focus; set focus on the new page when it matters.

## Obsolete aliases

None.

## Related controls

- [NavigationView](../NavigationView/README.md) to pick the page.
- [ContentPresenter](../ContentPresenter/README.md).
