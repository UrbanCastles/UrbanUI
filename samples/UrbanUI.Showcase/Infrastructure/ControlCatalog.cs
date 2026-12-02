using System;
using System.Collections.Generic;
using UrbanUI.Showcase.Pages;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Themes;
namespace UrbanUI.Showcase.Infrastructure
{
   /// <summary>The only registry of showcase pages. Navigation, search, the command palette and the coverage test read it.</summary>
   public static class ControlCatalog
   {
      /// <summary>The category that marks footer entries.</summary>
      public const string FooterCategory = "App";
      private static readonly IReadOnlyList<CatalogEntry> _entries = new List<CatalogEntry>
      {
         new CatalogEntry
         {
            Id = "home", Title = "Home", Category = "Overview", Icon = UrbanIcons.Home, PageType = typeof(HomePage),
            Summary = "A glass city that follows the theme, and a map of every district.",
            Covers = new[] { typeof(SettingsCard), typeof(Badge), typeof(Hyperlink) },
            Keywords = new[] { "start", "skyline", "overview" }
         },
         new CatalogEntry
         {
            Id = "glass-studio", Title = "Glass Studio", Category = "Window", Icon = UrbanIcons.Glass, PageType = typeof(GlassStudioPage),
            Summary = "Change the window backdrop, tint and corners live.",
            Covers = new[] { typeof(UrbanWindow) },
            Keywords = new[] { "mica", "acrylic", "backdrop", "transparent", "corners", "window" }
         },
         new CatalogEntry
         {
            Id = "window-styles", Title = "Window Styles", Category = "Window", Icon = UrbanIcons.Window, PageType = typeof(WindowStylesPage),
            Summary = "Tabs in the title bar, content under the title bar, and the window border and shadow.",
            Covers = new[] { typeof(UrbanWindow), typeof(TabView) },
            Keywords = new[] { "tabs", "title bar", "immersive", "border", "shadow", "chrome", "window" }
         },
         new CatalogEntry
         {
            Id = "liquid-glass", Title = "Liquid Glass", Category = "Controls", Icon = UrbanIcons.Drop, PageType = typeof(LiquidGlassPage),
            Summary = "Refract and blur your own content behind a glass panel.",
            Covers = new[] { typeof(LiquidGlass) },
            Keywords = new[] { "glass", "refraction", "lens", "blur", "frosted" }
         },
         new CatalogEntry
         {
            Id = "code-block", Title = "Code Block", Category = "Controls", Icon = UrbanIcons.Document, PageType = typeof(CodeBlockPage),
            Summary = "Highlighted XAML, XML, JSON and YAML with line numbers and a copy button.",
            Covers = new[] { typeof(CodeBlock) },
            Keywords = new[] { "code", "syntax", "highlight", "json", "yaml", "xaml", "copy" }
         },
         new CatalogEntry
         {
            Id = "foundations", Title = "Foundations", Category = "Design", Icon = UrbanIcons.Palette, PageType = typeof(FoundationsPage),
            Summary = "Palette, typography, radii, durations and icons.",
            Covers = new[] { typeof(PathIconer) },
            Keywords = new[] { "color", "typography", "tokens", "icons", "radius" }
         },
         new CatalogEntry
         {
            Id = "actions", Title = "Actions", Category = "Controls", Icon = UrbanIcons.Add, PageType = typeof(ActionsPage),
            Summary = "Buttons, links and switches.",
            Covers = new[] { typeof(WPF.Controls.Button), typeof(Hyperlink), typeof(ToggleSwitch) },
            Keywords = new[] { "button", "toggle", "switch", "link" }
         },
         new CatalogEntry
         {
            Id = "inputs", Title = "Inputs", Category = "Controls", Icon = UrbanIcons.Keyboard, PageType = typeof(InputsPage),
            Summary = "Text, numbers, suggestions and the styled stock inputs.",
            Covers = new[] { typeof(TextField), typeof(NumberBox), typeof(AutoSuggestBox), typeof(WPF.Controls.RichTextBox) },
            Keywords = new[] { "text", "number", "suggest", "checkbox", "combo", "slider", "password" }
         },
         new CatalogEntry
         {
            Id = "navigation", Title = "Navigation", Category = "Controls", Icon = UrbanIcons.Navigation, PageType = typeof(NavigationPage),
            Summary = "Navigation view, tabs, breadcrumbs and menus.",
            Covers = new[]
            {
               typeof(NavigationView), typeof(NavigationViewItem), typeof(NavigationViewList), typeof(TabView), typeof(TabViewItem),
               typeof(BreadcrumbBar), typeof(BreadcrumbBarItem), typeof(WPF.Controls.Menu), typeof(WPF.Controls.MenuItem),
               // SideBarMenuItem is deprecated; kept for catalog coverage until 1.0.
#pragma warning disable CS0618
               typeof(SideBarMenuItem)
#pragma warning restore CS0618
            },
            Keywords = new[] { "tabs", "breadcrumb", "menu", "sidebar", "pane" }
         },
         new CatalogEntry
         {
            Id = "feedback", Title = "Feedback", Category = "Controls", Icon = UrbanIcons.Info, PageType = typeof(FeedbackPage),
            Summary = "Info bars, progress, badges, skeletons and snackbars.",
            Covers = new[] { typeof(InfoBar), typeof(ProgressRing), typeof(Badge), typeof(Skeleton), typeof(Snackbar), typeof(SnackbarHost) },
            Keywords = new[] { "toast", "progress", "loading", "notification", "status" }
         },
         new CatalogEntry
         {
            Id = "overlays", Title = "Overlays", Category = "Controls", Icon = UrbanIcons.Window, PageType = typeof(OverlaysPage),
            Summary = "Dialogs and the command palette.",
            Covers = new[] { typeof(ContentDialog), typeof(ContentDialogHost), typeof(CommandPalette) },
            Keywords = new[] { "dialog", "modal", "palette", "command", "tooltip" }
         },
         new CatalogEntry
         {
            Id = "surfaces", Title = "Surfaces", Category = "Controls", Icon = UrbanIcons.Grid, PageType = typeof(SurfacesPage),
            Summary = "Cards, settings rows, avatars and containers.",
            Covers = new[]
            {
               typeof(Card), typeof(SettingsCard), typeof(Avatar), typeof(WPF.Controls.Expander),
               // Jumbotron is deprecated; kept for catalog coverage until 1.0.
#pragma warning disable CS0618
               typeof(Jumbotron),
#pragma warning restore CS0618
               typeof(SlideUpGrid),
               typeof(ClipBorder), typeof(WPF.Controls.ScrollViewer), typeof(WPF.Controls.ContentPresenter),
               // Listed so the catalog covers the deprecated control until 1.0.
#pragma warning disable CS0618
               typeof(CollapsibleStackPane)
#pragma warning restore CS0618
            },
            Keywords = new[] { "card", "avatar", "expander", "collapse", "accordion", "container", "scroll", "hero" }
         },
         new CatalogEntry
         {
            Id = "theme-files", Title = "Theme Files", Category = FooterCategory, Icon = UrbanIcons.Eye, PageType = typeof(ThemeFilesPage),
            Summary = "Pick a built-in or user theme file and apply it to every control.",
            Covers = new[] { typeof(SettingsCard) },
            Keywords = new[] { "json", "theme", "custom", "file", "token" }
         },
         new CatalogEntry
         {
            Id = "settings", Title = "Settings", Category = FooterCategory, Icon = UrbanIcons.Settings, PageType = typeof(SettingsPage),
            Summary = "Theme, accent, backdrop and motion for this app.",
            Covers = new[] { typeof(SettingsCard), typeof(ToggleSwitch) },
            Keywords = new[] { "accent", "preferences", "about", "license" }
         }
      };
      /// <summary>Gets every page entry in navigation order.</summary>
      public static IReadOnlyList<CatalogEntry> Entries => _entries;
      /// <summary>Gets the entry with the given identifier, or null.</summary>
      public static CatalogEntry Find(string id)
      {
         foreach (CatalogEntry entry in _entries)
         {
            if (string.Equals(entry.Id, id, StringComparison.Ordinal))
            {
               return entry;
            }
         }
         return null;
      }
   }
}
