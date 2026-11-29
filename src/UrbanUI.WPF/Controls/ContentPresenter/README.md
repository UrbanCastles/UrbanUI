# ContentPresenter

A `ContentPresenter` that raises `ContentChanged` when its content is replaced.

## Purpose and when to use it

Use it inside your own templates when you need to react to a content swap, for example to start a transition. [SlideUpGrid](../SlidingGrid/README.md) uses it for its slide-in animation. Anywhere else, the stock `ContentPresenter` is the better choice.

## Namespace and minimal example

`ContentPresenter` lives in `UrbanUI.WPF.Controls`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).

```xml
<urban:ContentPresenter Content="Presented content"/>
```

<img src="../../../../docs/images/contentpresenter-light.png" alt="ContentPresenter in the Light theme" width="161"> <img src="../../../../docs/images/contentpresenter-dark.png" alt="ContentPresenter in the Dark theme" width="161">

## Scenarios

### Reacting to a swap in a template

```xml
<Grid>
    <Grid.Resources>
        <ControlTemplate x:Key="FadingHostTemplate" TargetType="{x:Type ContentControl}">
            <urban:ContentPresenter x:Name="Presenter" Content="{TemplateBinding Content}"/>
        </ControlTemplate>
    </Grid.Resources>
    <ContentControl Template="{StaticResource FadingHostTemplate}" Content="{Binding CurrentPage}"/>
</Grid>
```

```csharp
private void OnPresenterContentChanged(object sender, DependencyPropertyChangedEventArgs e)
{
    var presenter = (UIElement)sender;
    presenter.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(200)));
}
```

Find the presenter after `OnApplyTemplate` and hook `ContentChanged` there.

## ContentPresenter

A `System.Windows.Controls.ContentPresenter`.

### Properties

None of its own.

### Events

| Event | Arguments | Description |
|---|---|---|
| `ContentChanged` | `DependencyPropertyChangedEventArgs` | Raised after `Content` changed, with the old and new content |

## Theme tokens and restyling

None. It has no template of its own.

## Keyboard and accessibility

A layout element: its content carries the keyboard and screen reader behavior.

## Obsolete aliases

None.

## Related controls

- [SlideUpGrid](../SlidingGrid/README.md).
