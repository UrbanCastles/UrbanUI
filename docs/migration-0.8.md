# Migrating from 0.8.x to 0.9.0

0.9.0 keeps the 0.8 API: existing XAML and code build without changes, and the renamed members still work. What changes is mostly how things look, because colors now come from theme tokens. This guide lists every visible or breaking change with a before and an after. The full list is in the [CHANGELOG](../CHANGELOG.md).

## Checklist

1. Update the package: `dotnet add package UrbanUI.WPF`.
2. Keep `ControlsDictionary` in App.xaml. Add `SyncLegacyControls="True"` if you use `Card`, `Menu`, `SideBarMenuItem` or the deprecated JSON themes (see [migration-0.10.md](migration-0.10.md)), so they follow the new palette.
3. Look at screens with `ButtonAppearance`, `PathIconer`, `Card` and custom `UrbanWindow` templates (below).
4. Replace the obsolete names when convenient; the compiler warns about each one.

## Namespace

The single XML namespace is new; the old `clr-namespace` mapping still works, so nothing has to change.

Before:

```text
xmlns:urbanui="clr-namespace:UrbanUI.WPF.Controls;assembly=UrbanUI.WPF"
```

After:

```text
xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
```

## Button and Hyperlink appearances follow the theme

`ButtonAppearance` used fixed Bootstrap colors (Primary `#337AB7`, Success `#5CB85C` with white text, and so on). They now map to tokens: `Primary` uses the accent, `Secondary` and `Transparent` use subtle fills with accent or primary text, the status appearances are tonal (a status background with status text), and `Light` and `Dark` keep their colors in every theme. The mapping is in the [Button README](../src/UrbanUI.WPF/Controls/Button/README.md#buttonappearance).

The XAML stays the same:

```xml
<urban:Button Content="Save" ButtonAppearance="Primary"/>
```

To keep a fixed color, leave `ButtonAppearance` unset and set the brushes:

```xml
<urban:Button Content="Save" Background="#337AB7" Foreground="White"
              MouseEnterBackground="#286090" MousePressedBackground="#204D74"
              MouseEnterForeground="White" MousePressedForeground="White"/>
```

## PathIconer is no longer white by default

`PathIconer.Fill` defaulted to white, which disappeared on light surfaces. It is now `null`, and the style sets `UrbanUI.Brush.Text.Primary`.

Before (white in 0.8, text color now):

```xml
<urban:PathIconer DataPath="M0,0 L10,5 L0,10 Z" Width="16" Height="16"/>
```

After, to keep white:

```xml
<urban:PathIconer DataPath="M0,0 L10,5 L0,10 Z" Width="16" Height="16" Fill="White"/>
```

## Card image background

`Card.ImageBackgroundColor` defaulted to blue; it is now transparent.

```xml
<urban:Card TitleText="Report" ImageBackgroundColor="Blue" Width="240" Height="160"/>
```

## UrbanWindow keeps a Background you set

Applying a legacy theme used to overwrite a `Background` set on the window. A local value now wins.

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Background="#FF101820"/>
```

Remove the `Background` to follow the theme again.

## Custom UrbanWindow templates

`PART_BackdropTint` now binds `ActualBackdropTint` instead of `Background`, so the glass tint can differ from the solid background. A copied 0.8 template keeps working but ignores `BackdropTint`.

Before:

```xml
<Grid>
    <Grid.Resources>
        <ControlTemplate x:Key="MyWindowTemplate" TargetType="{x:Type urban:UrbanWindow}">
            <Grid>
                <Border x:Name="PART_BackdropTint" Background="{TemplateBinding Background}" IsHitTestVisible="False"/>
            </Grid>
        </ControlTemplate>
    </Grid.Resources>
</Grid>
```

After:

```xml
<Grid>
    <Grid.Resources>
        <ControlTemplate x:Key="MyWindowTemplate" TargetType="{x:Type urban:UrbanWindow}">
            <Grid>
                <Border x:Name="PART_BackdropTint" Background="{TemplateBinding ActualBackdropTint}"
                        Opacity="{TemplateBinding ActualBackdropTintOpacity}" IsHitTestVisible="False"/>
            </Grid>
        </ControlTemplate>
    </Grid.Resources>
</Grid>
```

## Scroll bars in UrbanWindow

Every `UrbanWindow` now gives stock `ScrollViewer` and `ScrollBar` controls the thin overlay UrbanUI bars, and content can run under the vertical bar. To keep the stock bars:

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   UseModernScrollBars="False"/>
```

The UrbanUI `ScrollViewer` and `RichTextBox` take their thumb color from the `ScrollBar.*` tokens; `ScrollBrush` and `ScrollTrackBrush` default to `null` and override the tokens only when you set them. The legacy theme no longer writes them.

## Hyperlink opens only web and mail links

`Hyperlink.Link` opens only absolute `http`, `https` and `mailto` addresses. Other schemes (`file:`, custom protocols, relative paths) are ignored and logged to `UrbanDiagnostics.Source`. Open those from a `Command` instead:

```xml
<urban:Hyperlink Content="Open the log folder" Command="{Binding OpenLogFolderCommand}"/>
```

## MenuItemGrouper works per window

Checking an item of a `MenuItemGrouper.GroupName` group used to uncheck items with the same group name in other windows. Groups are now scoped to one window; no change is needed unless you relied on the old behavior.

## ThemeChanger.ChangeThemeOfPages works

It used to do nothing. It now applies the theme to every open window. Remove workarounds that applied the theme window by window.

```csharp
private void ApplyLegacy(Theme theme)
{
    ThemeChanger.ChangeThemeOfPages(theme);
}
```

## Smaller visual changes

| Change | What you notice |
|---|---|
| Keyboard focus shows the UrbanUI focus ring instead of the dotted rectangle on `Button`, `Hyperlink`, `MenuItem` and `Card` | Only when tabbing |
| The close button hover uses `UrbanUI.Brush.Caption.CloseHover` (`#C42B1C`) | A slightly darker red |
| Caption glyphs are 11 px instead of 10 px | Slightly larger glyphs |
| `MenuItem` sub-items use `Text.Primary` and the subtle hover fills | Menus are readable in Dark |
| Input outlines use `Control.StrokeStrong` | Field edges are easier to see |
| Accent shades are computed for contrast (`Accent.Text` and `Accent.Foreground`) | Slightly different accent hover and text colors |
| `Avatar` initials use `Avatar.Foreground` (white) | Initials stay white in Light |

## Obsolete names

These names still work, forward to the new ones and are marked `[Obsolete]`. The matching `...Property` fields are deprecated the same way.

| Old name | Use instead |
|---|---|
| `SideBarMenuItem.MouseHightlightColor` | `MouseHighlightColor` |
| `SideBarMenuItem.IconHightlightColor` | `IconHighlightColor` |
| `SideBarMenuItem.TextHightlightColor` | `TextHighlightColor` |
| `SideBarMenuItem.FocusMarkerCorderRadius` | `FocusMarkerCornerRadius` |
| `MenuItem.FocusMarkerCorderRadius` | `FocusMarkerCornerRadius` |

Before:

```xml
<urban:SideBarMenuItem Text="Home" MouseHightlightColor="#22FFFFFF" FocusMarkerCorderRadius="2"/>
```

After:

```xml
<urban:SideBarMenuItem Text="Home" MouseHighlightColor="#22FFFFFF" FocusMarkerCornerRadius="2"/>
```

## What is new

The new controls, window materials, `LiquidGlass`, the token theme and the styled stock controls need no migration; start with [getting-started.md](getting-started.md), [urbanwindow.md](urbanwindow.md), [glass.md](glass.md) and [theming.md](theming.md).
