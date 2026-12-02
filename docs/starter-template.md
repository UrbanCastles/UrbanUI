# Starter template

The `urbanui-app` template creates a WPF app with UrbanUI already set up: an `UrbanWindow`, a `NavigationView` with two pages, and a settings page with theme and accent switching.

## Install from the repo

The template is in `templates/UrbanUI.App`. Install it with `dotnet new`:

```bash
dotnet new install templates/UrbanUI.App
```

Then create a new project:

```bash
dotnet new urbanui-app -n MyApp
cd MyApp
dotnet run
```

To uninstall:

```bash
dotnet new uninstall templates/UrbanUI.App
```

## Parameters

| Parameter | Default | Description |
|---|---|---|
| `--UrbanUIVersion` | `0.12.0` | The UrbanUI.WPF NuGet package version |

For example, to use a specific version:

```bash
dotnet new urbanui-app -n MyApp --UrbanUIVersion 0.11.0
```

## What you get

- **App.xaml**: merges `ControlsDictionary` with `Theme="System"` and `StyleNativeControls="True"`.
- **MainWindow.xaml**: an `UrbanWindow` with a `NavigationView` containing Home, Dashboard and Settings pages.
- **Pages/HomePage.xaml**: a welcome page with cards.
- **Pages/DashboardPage.xaml**: a sample dashboard page.
- **Pages/SettingsPage.xaml**: theme mode and accent color switching through `ThemeManager`.

The window uses `Backdrop="Auto"`, which shows Mica on Windows 11 and a solid background elsewhere.

## Open point: NuGet packaging

The template is currently available from the repository only. The options for shipping it as a NuGet package are:

1. **Bundle in UrbanUI.WPF**: add the template content to the main library package. Simpler for users, but increases package size and mixes concerns.
2. **Separate UrbanUI.Templates package**: a dedicated template pack published to nuget.org. Users install it once with `dotnet new install UrbanUI.Templates`. This keeps the library lean but adds another package to maintain.
3. **Repository only**: document the `dotnet new install templates/UrbanUI.App` path for users who clone the repo. No NuGet overhead, but less discoverable.

The current implementation is option 3 (repository only). The `templates/UrbanUI.Templates` project is ready to pack and publish if you want to go with option 2.

## See also

- [Getting started](getting-started.md): manual setup without the template.
- [UrbanWindow](urbanwindow.md): window materials and title bar.
- [Theming](theming.md): tokens, accents and custom themes.
