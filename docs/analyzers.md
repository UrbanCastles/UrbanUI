# Build-time analyzers

UrbanUI includes a build-time check that catches typos and uses of undefined resource keys before you run the app. WPF silently ignores a missing `DynamicResource` at run time, so a misspelled key like `UrbanUI.Brush.Acent` just returns null and your control gets no brush. The analyzer flags it at build time.

## Resource key checker

The UrbanUI.WPF NuGet package ships an MSBuild target that scans your XAML files for `{DynamicResource UrbanUI.*}`, `{StaticResource UrbanUI.*}` and `BasedOn="{DynamicResource UrbanUI.*}"` references. When a key is not in the library's key list, the build produces a warning:

```text
UUI0001: 'UrbanUI.Style.DoesNotExist' is not an UrbanUI resource key. Check for typos or see docs/theming.md for valid keys.
```

The check runs before XAML precompile, so you see the warning on each build. It has no effect on the resulting binary or on run time.

### Disabling the check

Set `UrbanUICheckResourceKeys` to `false` in your project file or on the command line:

```text
<PropertyGroup>
  <UrbanUICheckResourceKeys>false</UrbanUICheckResourceKeys>
</PropertyGroup>
```

```bash
dotnet build -p:UrbanUICheckResourceKeys=false
```

### What the check covers

The check looks for keys that start with `UrbanUI.` and are referenced with `DynamicResource`, `StaticResource` or `BasedOn`. It compares them against a list generated from the library at pack time (see `build/UrbanUI.ResourceKeys.txt` in the package). The check does not look at:

- Keys that do not start with `UrbanUI.`
- Internal `UrbanUI.WPF.*` keys used in the library itself
- Keys defined with `x:Key` (you can define your own `UrbanUI.`-prefixed keys if you override a token)
- Code-behind references (`SetResourceReference`, `FindResource`)

The list includes every key from [theming.md](theming.md): brushes, colors, corner radii, sizes, durations, strings, font families, text styles, control styles and templates.

### How it works

The package contains two files in the `build` folder:

- `UrbanUI.WPF.targets` – an MSBuild target with an inline C# task that reads the key list and scans each `<Page>` item
- `UrbanUI.ResourceKeys.txt` – a plain text file with one key per line, generated from the library source

The `.targets` file is imported automatically when you reference the package (NuGet convention). The task uses only BCL types, so it works on .NET Framework 4.6.2 and later, and on .NET 6+ without extra dependencies.

## Future analyzers

More checks are planned:

- Key shadowing (warning when a project-local key shadows a library key)
- Deprecated key use (the library could mark keys as obsolete in the list)

Suggestions welcome in the issues.
