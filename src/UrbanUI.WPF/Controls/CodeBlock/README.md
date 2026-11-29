# CodeBlock
A read-only, selectable code view with syntax highlighting for XAML, XML, JSON and YAML, optional line numbers, line wrapping and a copy button.
## Purpose and when to use it
Use `CodeBlock` to show code, configuration or logs in your app: a snippet next to a sample, a JSON response, a YAML file. It does not edit text; use a [TextField](../TextField/README.md) or the [RichTextBox](../RichTextBox/README.md) for that. The code is split into colored spans once per change by a small lexer, so changing the theme only swaps brushes. Only the lines in view are drawn, which keeps long text fast (see Performance below).
## Namespace and minimal example
`CodeBlock` lives in `UrbanUI.WPF.Controls`; lexers and token kinds live in `UrbanUI.WPF.Controls.Code`. Map `xmlns:urban="https://github.com/UrbanCastles/UrbanUI"` and merge `ControlsDictionary` into your application resources ([Getting started](../../../../docs/getting-started.md)).
```xml
<urban:CodeBlock Header="Window.xaml" Language="Xaml" ShowLineNumbers="True" Width="420"
                 Code="&lt;Button Content=&quot;{Binding Title}&quot; IsDefault=&quot;True&quot;/&gt;"/>
```
<img src="../../../../docs/images/codeblock-light.png" alt="CodeBlock in the Light theme" width="326"> <img src="../../../../docs/images/codeblock-dark.png" alt="CodeBlock in the Dark theme" width="326">
## Scenarios
### Languages
`Language` is a name looked up in `CodeLexers`: `Auto` (the default, picks a language from the first characters of the text), `PlainText`, `Xaml`, `Xml`, `Json`, `Yaml`, or a name you registered. The names are not case sensitive, and a few aliases work (`yml`, `jsonc`, `svg`, `csproj`). An unknown name shows plain text. `ResolvedLanguage` tells which one is in use.
- `Xaml` colors element names, namespace prefixes (`x:`, `urban:`), attribute names (including `Grid.Row`), values, markup extensions (`{Binding Path=Name, Mode=TwoWay}` with the extension name, argument names and values told apart), comments, CDATA, processing instructions and entities.
- `Xml` is the same without markup extensions.
- `Json` tells keys from values and colors numbers, `true`, `false` and `null`. Comments (JSONC) are accepted.
- `Yaml` colors keys, plain and quoted scalars, numbers, comments, anchors, aliases and tags, document markers, list dashes, and shows block scalars (`|` and `>`) as strings.
```xml
<urban:CodeBlock Language="Json" WrapLines="True" Width="320">
    <urban:CodeBlock.Code>{ "name": "UrbanUI", "preview": true, "targets": ["net462", "net8.0-windows"] }</urban:CodeBlock.Code>
</urban:CodeBlock>
```
### Copy, selection and the clipboard
The header holds the `Header` content, the language name and a Copy button. The button runs `CodeBlock.CopyCommand`, which puts the whole `Code` on the clipboard and sets `IsCopied` for a moment. Nothing touches the clipboard until the user clicks the button or presses Ctrl+C on a selection. Hide the button with `IsCopyButtonVisible="False"`. With no `Header` and no button, the header row is hidden too.
### Register your own language
Write a lexer that reports spans in order, then register it. A lexer reads the text once, must not throw, and must not keep state between calls. The writer fills gaps with plain text and clips overlaps, so a lexer cannot break the round trip of the text.
```csharp
using UrbanUI.WPF.Controls.Code;

public sealed class IniLexer : ICodeLexer
{
    public void Tokenize(string text, CodeSpanWriter output)
    {
        int position = 0;
        foreach (string line in text.Split('\n'))
        {
            CodeTokenKind kind = line.StartsWith(";") ? CodeTokenKind.Comment : line.StartsWith("[") ? CodeTokenKind.Keyword : CodeTokenKind.Plain;
            output.Add(kind, position, line.Length);
            position += line.Length + 1;
        }
    }
}
```
```csharp
using UrbanUI.WPF.Controls.Code;

CodeLexers.Register("Ini", new IniLexer(), "cfg");
```
After this, `Language="Ini"` works anywhere. To use a lexer for a single block, set `Lexer` instead; it wins over `Language`.
### Change the colors
Every color is a theme token, so the block follows `ThemeManager.ApplyTheme`, accent changes and high contrast without tokenizing again. To change a color for the whole app, define the token in your own dictionary:
```xml
<Grid>
    <Grid.Resources>
        <SolidColorBrush x:Key="UrbanUI.Brush.Code.Element" Color="#FFE5A00D"/>
    </Grid.Resources>
</Grid>
```
Your override stays when the theme changes. To change one block only, give it a `ColorScheme`. A brush left null keeps following the theme.
```csharp
using System.Windows.Media;
using UrbanUI.WPF.Controls.Code;

codeBlock.ColorScheme = new CodeColorScheme
{
    Element = new SolidColorBrush(Colors.Orange),
    Comment = Brushes.Gray
};
```
Assign the scheme again after you change one of its brushes.
### Performance
- The lexers are hand-written, single-pass scanners over the string: no regular expressions, no backtracking, no per-token strings. A span is 12 bytes (start, length, kind).
- Only the visible rows are formatted and drawn, and scrolling moves an offset; there is no element per token or per line. Opening 100,000 lines costs one pass over the text for the line table.
- Code longer than 50,000 characters shows as plain text at once and is highlighted on a worker thread after a short pause. A newer `Code` value cancels the work in flight, so typing into a large text does not queue passes.
- `MaxHighlightLength` (default 1,000,000 characters) limits the highlighted part. The rest shows as plain text and still scrolls and selects.
- A theme change only swaps brushes. The spans are kept.
Measured on the development machine (Release is faster): 1 MB of XAML in about 20 ms, 1 MB of JSON in about 25 ms, 10,000 lines of YAML in under 10 ms. The `Perf` tests keep generous upper bounds so a regression shows up.
## CodeBlock
A `Control`. The code is drawn by an internal surface that scrolls itself, inside a `ScrollViewer` that uses the thin overlay scroll bars.
### Properties
| Property | Type | Default | Description |
|---|---|---|---|
| `Code` | `string` | empty | The text to show |
| `Language` | `string` | `Auto` | Language name or alias looked up in `CodeLexers`. Unknown names show plain text |
| `Lexer` | `ICodeLexer` | `null` | A lexer for this block. It wins over `Language` |
| `ResolvedLanguage` | `string` | `PlainText` | The language in use. Empty with a `Lexer` (read-only) |
| `MaxHighlightLength` | `int` | `1000000` | Characters to highlight. Zero or less means all |
| `ShowLineNumbers` | `bool` | `false` | Shows a line number gutter. Numbers are not copied |
| `WrapLines` | `bool` | `false` | Wraps long lines at the width of the block instead of scrolling sideways |
| `IsCopyButtonVisible` | `bool` | `true` | Shows the Copy button in the header |
| `IsCopied` | `bool` | `false` | Whether the code was copied a moment ago (read-only) |
| `Header` | `object` | `null` | Content of the header slot, for example a file name |
| `ColorScheme` | `CodeColorScheme` | `null` | Colors for this block that win over the theme tokens |
### Events
None.
### Commands
| Command | Description |
|---|---|
| `CopyCommand` | Copies `Code` to the clipboard. The Copy button runs it |
## Theme tokens and restyling
| Key | Used for |
|---|---|
| `UrbanUI.Brush.Code.Background`, `.Foreground` | Background and plain text |
| `UrbanUI.Brush.Code.LineNumber` | Line numbers |
| `UrbanUI.Brush.Code.Selection` | Selection (drawn with part transparency over the text) |
| `UrbanUI.Brush.Code.Element`, `.Attribute`, `.String`, `.MarkupExtension` | Element names, attribute names, strings and values, markup extension names |
| `UrbanUI.Brush.Code.Property`, `.Keyword`, `.Number`, `.Operator`, `.Type`, `.Entity` | Keys and argument names, keywords and literals, numbers, operators, prefixes, anchors and tags, entities |
| `UrbanUI.Brush.Code.Comment`, `.Punctuation` | Comments and punctuation |
| `UrbanUI.FontFamily.Mono`, `UrbanUI.FontSize.Caption` | Font |
| `UrbanUI.String.Copy`, `UrbanUI.String.Copied` | Button labels (change them to localize) |
Dark and Light colors are chosen for at least 4.5:1 contrast on the code background. High contrast uses the system colors. Style `UrbanUI.WPF.CodeBlockStyle`, template `UrbanUI.WPF.CodeBlockTemplate`; the template parts are `PART_Header`, `PART_CopyButton`, `PART_Scroll` and `PART_Surface`.
## Keyboard and accessibility
- Click the code to focus it. Ctrl+A selects all, Ctrl+C (or Ctrl+Insert) copies the selection, double-click selects a word and triple-click a line.
- Arrow keys, Page Up, Page Down and Ctrl+Home or Ctrl+End scroll. The mouse wheel scrolls too.
- The automation peer is a `Document` that exposes the code as a read-only value. Its name is the `Header` text, or "Code".
## Obsolete aliases
None.
## Related controls
- [TextField](../TextField/README.md), [RichTextBox](../RichTextBox/README.md) and [ScrollViewer](../ScrollViewer/README.md).