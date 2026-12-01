# Glass in UrbanUI

UrbanUI has two kinds of glass:

- **Window materials.** `UrbanWindow.Backdrop` lets the desktop and the windows behind your app show through the window, blurred or clear, with a tint on top.
- **LiquidGlass.** A control that bends and blurs your own content behind a rounded glass panel, with a light sheen on its edge.

They work independently. A window material shows what is behind the window. A `LiquidGlass` only ever shows content from inside your app.

## 1. Choosing a window material

Set `Backdrop` on an `UrbanWindow`:

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Title="Contoso" Width="1100" Height="700"
                   Backdrop="AcrylicBlur"/>
```

| Material | Look | When the window is inactive | Needs |
|---|---|---|---|
| `None` | The solid `Background` (the default) | No change | Any Windows |
| `Auto` | Mica where Windows supports it, solid elsewhere | Mica turns flat | Windows 11 for Mica |
| `Mica` | Opaque material tinted by the wallpaper | Turns flat | Windows 11 |
| `Tabbed` | Mica Alt, a stronger wallpaper tint for tab and title-bar heavy layouts | Turns flat | Windows 11 22H2 (Mica on 21H2) |
| `Acrylic` | Blurred see-through glass. The system material on Windows 11 22H2 and later, a plain blur before that | The system material turns flat; the blur stays | Windows 10 |
| `AcrylicBlur` | Blurred see-through glass with the acrylic noise texture, drawn by the window itself. A lighter blur shows while you move or resize the window | Stays glass | Windows 10 1803 (a plain blur on older Windows 10) |
| `Blur` | A plain blur of what is behind the window, no noise | Stays glass | Windows 10 |
| `Transparent` | A clear view of what is behind the window, no blur | Stays glass | Windows 10 |

`Acrylic` and `AcrylicBlur` look alike but come from different places. `Acrylic` asks Windows for its system material, so it follows the system look and goes flat when the window loses focus. `AcrylicBlur` uses the window's own accent policy. It keeps the glass when the window is inactive and lets you pick the tint color. Pick `Acrylic` if you want to match other Windows 11 apps, and `AcrylicBlur` if you want glass all the time.

`Transparent` only changes how the window looks. The window still gets every click, including over the see-through areas.

Read `ActualBackdrop` to see what is in effect after a fallback, and `IsBackdropActive` to know whether any material is showing.

## 2. Tint color and opacity

The window draws a tint layer between the material and your content.

| Property | Type | Default | Meaning |
|---|---|---|---|
| `BackdropTint` | `Brush` | `null` | Tint over an active material. `null` uses `Background` |
| `BackdropTintOpacity` | `double` | `NaN` | Opacity of the tint. `NaN` picks a value for the material |
| `ActualBackdropTint` | `Brush` | read-only | `BackdropTint` while a material is active, otherwise `Background` |
| `ActualBackdropTintOpacity` | `double` | read-only | The opacity in effect |

The automatic opacities are 0.5 for `AcrylicBlur`, 0.6 for `Blur` (and for `Acrylic` when it falls back to a blur) and 0.3 for `Transparent`. System materials such as Mica carry their own tint, so their automatic opacity is 0.

```xml
<urban:UrbanWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:urban="https://github.com/UrbanCastles/UrbanUI"
                   Backdrop="AcrylicBlur" BackdropTint="#0B1A2E" BackdropTintOpacity="0.4"/>
```

```csharp
window.Backdrop = WindowBackdropType.AcrylicBlur;
window.BackdropTint = new SolidColorBrush(Color.FromRgb(0x0B, 0x1A, 0x2E));
window.BackdropTintOpacity = double.NaN; // back to 0.5 for AcrylicBlur
```

`BackdropTint` is kept separate from `Background` on purpose. When the material cannot be shown (high contrast, transparency effects turned off, an old Windows), the window goes back to its normal `Background`, not to the tint color.

A low tint is more see-through and less readable. Below about 0.4, text can be hard to read when a bright window sits behind yours. Keep the tint at the automatic value for content-heavy windows and lower it only for small, decorative ones.

If you replace the `UrbanWindow` template, bind `PART_BackdropTint` to `ActualBackdropTint`. Templates that still bind `Background` keep working, but they ignore `BackdropTint`.

## 3. Moving and resizing

Acrylic blur is expensive to redraw. With `AcrylicBlur`, Windows would recompute it for every frame of a drag, and on many Windows 10 and 11 builds the window then lags behind the mouse. `UrbanWindow` switches to the lighter plain blur when a move or resize starts (`WM_ENTERSIZEMOVE`) and back to acrylic when it ends (`WM_EXITSIZEMOVE`). The tint is drawn by WPF and stays the same, so the only visible change is the noise texture fading out while you drag. No timers are involved.

Dragging by the title bar, drag-to-restore and resizing from the edges all use the switch. Snapping with the keyboard and the maximize button change the window once and do not need it.

Resizing pays one more cost that this does not remove: WPF redraws the window frame on every `WM_SIZE`, so a large window with heavy content can still feel slower to resize than to move.

## 4. Fallback matrix

Which material each Windows version can show, and what it falls back to, is in the [fallback matrix of the UrbanWindow guide](urbanwindow.md#fallback-matrix). That guide also covers title bar content and corners. In short: high contrast, transparency effects turned off and `AllowsTransparency=true` always give a solid window, the Windows 11 materials need Windows 11, and the accent-based materials (`AcrylicBlur`, `Blur`, `Transparent`) work from Windows 10 on.

## 5. LiquidGlass basics

`LiquidGlass` is a content control. Put it over a layer of your own content and point `BackdropSource` at that layer:

```xml
<Grid>
    <Grid x:Name="Scene">
        <Image Source="city.jpg" Stretch="UniformToFill"/>
    </Grid>
    <urban:LiquidGlass BackdropSource="{Binding ElementName=Scene}"
                       Width="320" Height="160" CornerRadius="32"
                       BlurRadius="14" RefractionDepth="12">
        <TextBlock Text="Liquid glass" Style="{DynamicResource UrbanUI.Text.Subtitle}"
                   HorizontalAlignment="Center" VerticalAlignment="Center"/>
    </urban:LiquidGlass>
</Grid>
```

| Property | Type | Default | Range | Effect |
|---|---|---|---|---|
| `BackdropSource` | `UIElement` | `null` | A separate element behind the glass | What the glass shows |
| `BlurRadius` | `double` | 12 | 0 to 64 | Gaussian blur in DIPs. 0 turns the blur off |
| `RefractionDepth` | `double` | 10 | 0 to 64 | How far the backdrop bends at the outer edge, in DIPs |
| `BezelWidth` | `double` | 16 | 0 to 128 | Width of the curved edge band. 0 turns refraction off |
| `RimIntensity` | `double` | 0.6 | 0 to 1 | Strength of the light sheen on the edge |
| `Tint` | `Brush` | `UrbanUI.Brush.Glass.Tint` | Any brush | Color laid over the backdrop |
| `TintOpacity` | `double` | 1 | 0 to 1 | Opacity of the tint layer. The tint token already carries its own alpha |
| `CornerRadius` | `CornerRadius` | `UrbanUI.CornerRadius.Glass` (16) | Not negative | Shape of the glass. Each corner can differ |

Values outside a range are clamped. `NaN` and infinity are rejected with an `ArgumentException`, and so are negative corner radii. `Background` is the hit-test fill (transparent by default; set it to `null` to let clicks through), `BorderBrush` and `BorderThickness` draw the rim, and `Padding` (16) sits around the content.

**Text on glass.** Use `UrbanUI.Brush.Text.Primary`, which is the default `Foreground` of the control. The default tint is chosen so that primary text stays readable even when the content behind the glass is pure white or pure black. Lowering `TintOpacity` or using a lighter tint trades that readability for transparency, so check the text against the real content behind it when you do.

## 6. How the glass sees the content behind it

The glass paints `BackdropSource` with a `VisualBrush`, cropped to its own bounds, so it shows content from your own app only.

The source must be a separate layer. It must not be the glass itself, one of its ancestors or one of its descendants, because then the glass would have to draw itself. In that case the glass shows only its tint and rim and writes a warning to `UrbanDiagnostics.Source`.

Structures that work:

- the source and the glass as siblings in the same `Grid`, with the glass on top;
- a `ScrollViewer` as the source and a glass header next to it, so the list scrolls under the header;
- a `Canvas` overlay with a movable glass above a scene.

If the source is not in the same visual tree yet, the glass waits and picks it up on a later layout pass.

Limits:

- **Native child windows.** A `VisualBrush` cannot draw an `HwndHost`, so WebView2, WinForms hosts and other native child windows show up empty behind the glass.
- **Axis-aligned only.** The glass follows its source through layout, offsets and scaling, but not through rotation. Keep both unrotated.
- **Render transforms.** The glass tracks its position on layout passes. If the glass or its source moves only through a `RenderTransform`, no layout pass runs; call `RefreshBackdrop()` after the move.

## 7. Performance

The glass costs nothing while nothing changes. It has no timer and no per-frame handler. It redraws only when its source, its own content, its size or position, or one of its properties changes. While it redraws, it runs one blur and one shader pass over its own area plus a small margin for the blur.

- A glass that is hidden or unloaded holds no brush, no effects and no subscriptions.
- An animated source makes the glass redraw at the animation's frame rate. Keep animations under glass slow. The showcase skyline runs its twinkle at 20 frames per second with `Timeline.SetDesiredFrameRate`.
- A large glass with a large `BlurRadius` over an animated source is the expensive case. Prefer a smaller blur or a smaller panel there.

## 8. Fallback modes

The glass picks one of four modes on its own:

| Mode | When | What you see |
|---|---|---|
| Full | The normal case | Blur, edge refraction, tint and rim |
| Frosted | The shader is not available, or refraction and the rim are both off | Blur, tint and rim, no bending |
| Flat | Software rendering, no valid source, or the glass is smaller than 2 DIPs | Tint and rim only |
| Solid | High contrast, or transparency effects turned off in Windows | An opaque theme surface with a strong outline |

The glass follows changes to high contrast, the transparency setting and the render tier while it runs, without a restart. Software rendering, which some remote desktop sessions fall back to, gives the Flat mode.

## 9. Theme tokens

| Key | Dark | Light | High contrast |
|---|---|---|---|
| `UrbanUI.Color.Glass.Tint` / `UrbanUI.Brush.Glass.Tint` | `#A6202020` | `#8CFFFFFF` | Window color |
| `UrbanUI.Color.Glass.Stroke` / `UrbanUI.Brush.Glass.Stroke` | `#33FFFFFF` | `#B3FFFFFF` | Window text color |
| `UrbanUI.CornerRadius.Glass` | 16 | 16 | 16 |

The Solid mode uses `UrbanUI.Brush.Surface.Layer` and `UrbanUI.Brush.Control.StrokeStrong`. The keys are also available as constants on `UrbanResourceKeys` (`GlassTintBrush`, `GlassTintColor`, `GlassStrokeBrush`, `GlassStrokeColor`, `CornerRadiusGlass`). Override them in your own resources to restyle every glass at once.

## 10. Rebuilding the shader

The refraction shader is compiled ahead of time and committed as `src\UrbanUI.WPF\Controls\LiquidGlass\Shaders\LiquidGlass.ps`, so normal builds need no shader compiler. It targets `ps_2_0`, which WPF's software renderer and `RenderTargetBitmap` can run. That keeps the shader covered by the pixel tests and working on a broad range of hardware.

After you change `LiquidGlass.hlsl`, rebuild it from the repository root:

```bash
dotnet run --project tools\ShaderBuild -- src\UrbanUI.WPF\Controls\LiquidGlass\Shaders\LiquidGlass.hlsl
```

The tool loads `d3dcompiler_47.dll` from System32, which ships with Windows. It writes `LiquidGlass.ps` and `LiquidGlass.hlsl.sha256` next to the source. Commit both. The hash file holds the SHA-256 of the HLSL text with LF line endings, and a unit test fails when the source changes without a rebuild.

With the Windows SDK installed you can use fxc instead, then write the hash file by the same rule:

```bash
fxc /T ps_2_0 /E main /O3 /Fo LiquidGlass.ps LiquidGlass.hlsl
```

## 11. Why there is no desktop refraction

`LiquidGlass` bends only content from your own app, not the desktop or other windows behind it. Refracting the desktop would mean copying the screen on every frame, which is too slow for a UI control. For see-through windows, use the window materials above, which Windows composes itself.
## 6. The Glass preset
`UrbanThemeMode.Glass` is a palette for a whole app drawn on an `AcrylicBlur` window. It is the dark palette with translucent surfaces: layers, control fills and strokes are white at low alpha, dividers are 1 px lines at about 12% white, and secondary text is 78% white. Apply it like any other mode with `ThemeManager.ApplyTheme(UrbanThemeMode.Glass)`, or set `Theme="Glass"` on the `ControlsDictionary`.
The window side is the style `UrbanUI.Style.GlassWindow`. It sets `Backdrop` to `AcrylicBlur`, `BackdropTintOpacity` to 0.4, a 1 px `BorderBrush` from `UrbanUI.Brush.Glass.Stroke` (about 20% white) and round corners. It also sets `BackdropTintEnd` to `UrbanUI.Brush.Glass.TintEnd`.

The GlassWindow style works with `TitleBarStyle="Immersive"` for a full-bleed glass window where content runs under a transparent title row. The blur shows through behind the title bar, with only the icon, title and caption buttons drawn over it. Bind `TitleBarInset` to keep content below the title row. See [Immersive with glass](urbanwindow.md#immersive-with-glass) for the pattern and the Window Styles page in the Showcase for a sample.

| Property | Type | Default | Meaning |
|---|---|---|---|
| `BackdropTintEnd` | `Brush` | `null` | When set, the tint runs diagonally from `BackdropTint` at the top left to this brush at the bottom right. The start is drawn at 60% of its alpha, so the corner is lighter and more see-through. Only solid color brushes are used. |
The tint is drawn by WPF over the blur that Windows makes, so the wallpaper stays visible. `AcrylicBlur` keeps the glass when the window is inactive. The drop shadow and the rounded corners come from Windows 11. On Windows 10 the corners are square.
Contrast is checked over dark wallpapers (black, deep blue, mid blue) at 4.5:1 for primary and secondary text, and for the code block tokens. Over a pure white wallpaper primary text reaches about 2.5:1, so use a darker `BackdropTint` or a higher `BackdropTintOpacity` for apps that run over bright backgrounds.
The showcase switches its whole shell to glass when you pick Glass in Settings. Glass Studio also opens a sample window, "the glass app sample", that uses only UrbanUI controls: a title bar with a device chip, a nav rail, a side column, a search field and a file transfer table with progress bars.
![The glass app sample over a stand-in wallpaper (illustrative)](images/readme-glass-sample.png)
The image is rendered in-process over a stand-in wallpaper. It does not show the real blur. To see the real thing, turn Transparency effects on in Windows Settings under Personalization, Colors, then open Glass Studio and the glass app sample.
