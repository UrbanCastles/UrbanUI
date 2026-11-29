using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using UrbanUI.Showcase.Infrastructure;
using UrbanUI.Showcase.Pages;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Themes;
using UrbanUI.WPF.Tools;
namespace UrbanUI.Showcase
{
   /// <summary>The showcase shell: navigation, search, command palette and overlays.</summary>
   public partial class MainWindow : UrbanWindow
   {
      private readonly Dictionary<string, UserControl> _pages = new Dictionary<string, UserControl>();
      private readonly Dictionary<string, NavigationViewItem> _items = new Dictionary<string, NavigationViewItem>();
      private bool _navigating;
      /// <summary>Creates the window.</summary>
      public MainWindow()
      {
         InitializeComponent();
         Backdrop = ShowcaseSettings.Current.Backdrop;
         BackdropTintOpacity = ShowcaseSettings.Current.BackdropTintOpacity ?? double.NaN;
         ApplyGlassShell();
         BuildNavigation();
         BuildPalette();
         ConfigureSearch();
         InputBindings.Add(new KeyBinding(new RelayCommand(_ => Palette.IsOpen = !Palette.IsOpen), Key.K, ModifierKeys.Control));
         InputBindings.Add(new KeyBinding(new RelayCommand(_ => NavigateTo("settings")), Key.OemComma, ModifierKeys.Control));
         InputBindings.Add(new KeyBinding(new RelayCommand(_ => ExportRenders()), Key.F12, ModifierKeys.Control | ModifierKeys.Shift));
         ThemeManager.ThemeChanged += OnThemeChanged;
         Closed += (s, e) => ThemeManager.ThemeChanged -= OnThemeChanged;
         UpdateThemeButton();
         Navigation.SelectionChanged += OnSelectionChanged;
         NavigateTo("home");
      }
      private void BuildNavigation()
      {
         foreach (CatalogEntry entry in ControlCatalog.Entries)
         {
            var item = new NavigationViewItem { Content = entry.Title, Icon = entry.Icon, Tag = entry };
            if (entry.Category == "Controls")
            {
               item.InfoBadge = new Badge { Value = entry.Covers.Length, Appearance = BadgeAppearance.Neutral };
            }
            _items[entry.Id] = item;
            (entry.IsFooter ? Navigation.FooterMenuItems : Navigation.MenuItems).Add(item);
         }
      }
      private void BuildPalette()
      {
         var items = new List<CommandPaletteItem>();
         foreach (CatalogEntry entry in ControlCatalog.Entries)
         {
            string id = entry.Id;
            items.Add(new CommandPaletteItem
            {
               Title = entry.Title,
               Subtitle = entry.Summary,
               Category = "Go to",
               Icon = entry.Icon,
               Keywords = string.Join(" ", entry.Keywords),
               Command = new RelayCommand(_ => NavigateTo(id))
            });
         }
         items.Add(new CommandPaletteItem { Title = "Switch theme", Category = "Command", Icon = UrbanIcons.Sun, Keywords = "dark light mode", Command = new RelayCommand(_ => ToggleTheme()) });
         items.Add(new CommandPaletteItem { Title = "Switch backdrop", Category = "Command", Icon = UrbanIcons.Glass, Keywords = "mica acrylic tabbed material blur transparent glass", Command = new RelayCommand(_ => CycleBackdrop()) });
         items.Add(new CommandPaletteItem { Title = "Open Glass Studio", Category = "Command", Icon = UrbanIcons.Window, Command = new RelayCommand(_ => NavigateTo("glass-studio")) });
         items.Add(new CommandPaletteItem { Title = "Copy accent color", Category = "Command", Icon = UrbanIcons.Copy, Keywords = "hex", Command = new RelayCommand(_ => CopyAccent()) });
         items.Add(new CommandPaletteItem { Title = "Export page renders", Subtitle = "Ctrl+Shift+F12", Category = "Command", Icon = UrbanIcons.Copy, Keywords = "png image snapshot review", Command = new RelayCommand(_ => ExportRenders()) });
         Palette.ItemsSource = items;
      }
      private void ConfigureSearch()
      {
         SearchBox.ItemsSource = ControlCatalog.Entries;
         SearchBox.TextChanged += OnSearchTextChanged;
         SearchBox.SuggestionChosen += (s, e) => OpenEntry(e.SelectedItem as CatalogEntry);
         SearchBox.QuerySubmitted += OnSearchSubmitted;
      }
      private static IEnumerable<CatalogEntry> Match(string query)
      {
         if (string.IsNullOrWhiteSpace(query))
         {
            return ControlCatalog.Entries;
         }
         return ControlCatalog.Entries
            .Select(entry => new { Entry = entry, Score = FuzzyMatcher.Score(query, entry.Title + " " + string.Join(" ", entry.Keywords)) })
            .Where(match => match.Score > 0)
            .OrderByDescending(match => match.Score)
            .Select(match => match.Entry)
            .ToList();
      }
      private void OnSearchTextChanged(object sender, AutoSuggestBoxTextChangedEventArgs e)
      {
         if (e.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
         {
            SearchBox.ItemsSource = Match(SearchBox.Text);
         }
      }
      private void OnSearchSubmitted(object sender, AutoSuggestBoxQuerySubmittedEventArgs e)
      {
         CatalogEntry entry = e.ChosenSuggestion as CatalogEntry ?? Match(e.QueryText).FirstOrDefault();
         OpenEntry(entry);
      }
      private void OpenEntry(CatalogEntry entry)
      {
         if (entry != null)
         {
            NavigateTo(entry.Id);
            SearchBox.Text = string.Empty;
         }
      }
      private void OnSelectionChanged(object sender, NavigationViewSelectionChangedEventArgs e)
      {
         if (!_navigating && e.SelectedItem is NavigationViewItem item && item.Tag is CatalogEntry entry)
         {
            ShowPage(entry);
         }
      }
      /// <summary>Selects the page with the given catalog identifier.</summary>
      public void NavigateTo(string id)
      {
         CatalogEntry entry = ControlCatalog.Find(id);
         if (entry == null)
         {
            return;
         }
         _navigating = true;
         try
         {
            Navigation.SelectedItem = _items[id];
         }
         finally
         {
            _navigating = false;
         }
         ShowPage(entry);
      }
      private void ShowPage(CatalogEntry entry)
      {
         if (!_pages.TryGetValue(entry.Id, out UserControl page))
         {
            page = (UserControl)Activator.CreateInstance(entry.PageType);
            if (page is HomePage home)
            {
               home.NavigateRequested += (s, id) => NavigateTo(id);
            }
            _pages[entry.Id] = page;
         }
         PageHost.Content = page;
      }
      private void OnThemeButtonClick(object sender, RoutedEventArgs e)
      {
         ToggleTheme();
      }
      private void ToggleTheme()
      {
         UrbanThemeMode next = ThemeManager.ActualMode == UrbanThemeMode.Light ? UrbanThemeMode.Dark : UrbanThemeMode.Light;
         ThemeManager.ApplyTheme(next, ThemeManager.Accent);
         ShowcaseSettings.Current.ThemeMode = next;
         ShowcaseSettings.Current.Save();
      }
      private void CycleBackdrop()
      {
         WindowBackdropType[] order =
         {
            WindowBackdropType.None, WindowBackdropType.Mica, WindowBackdropType.Acrylic, WindowBackdropType.Tabbed,
            WindowBackdropType.AcrylicBlur, WindowBackdropType.Blur, WindowBackdropType.Transparent
         };
         int index = Array.IndexOf(order, Backdrop);
         Backdrop = order[(index + 1) % order.Length];
         ShowcaseSettings.Current.Backdrop = Backdrop;
         ShowcaseSettings.Current.Save();
         Snacks.Show("Backdrop", Backdrop + " requested, " + ActualBackdrop + " in effect.", InfoBarSeverity.Informational);
      }
      private void CopyAccent()
      {
         string hex = ThemeManager.Accent.ToString();
         try
         {
            Clipboard.SetText(hex);
            Snacks.Show("Copied", hex + " is on the clipboard.", InfoBarSeverity.Success);
         }
         catch (ExternalException ex)
         {
            Trace.TraceWarning("UrbanUI.Showcase: the clipboard is busy: " + ex.Message);
            Snacks.Show("Not copied", "The clipboard is busy.", InfoBarSeverity.Warning);
         }
      }
      private void ExportRenders()
      {
         string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "UrbanUI.Showcase", "renders", DateTime.Now.ToString("yyyyMMdd-HHmmss"));
         try
         {
            RenderSetExporter.Export(folder, new[] { UrbanThemeMode.Dark, UrbanThemeMode.Light, UrbanThemeMode.HighContrast });
            Snacks.Show("Renders exported", folder, InfoBarSeverity.Success);
         }
         catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
         {
            Trace.TraceWarning("UrbanUI.Showcase: page renders could not be written: " + ex.Message);
            Snacks.Show("Not exported", ex.Message, InfoBarSeverity.Warning);
         }
      }
      private void OnThemeChanged(object sender, ThemeChangedEventArgs e)
      {
         UpdateThemeButton();
         ApplyGlassShell();
      }
      /// <summary>In Glass mode the whole window is acrylic glass: the Glass tint gradient, the light outline and no opaque surface. Other modes keep the saved backdrop.</summary>
      private void ApplyGlassShell()
      {
         if (ThemeManager.ActualMode == UrbanThemeMode.Glass)
         {
            Backdrop = WindowBackdropType.AcrylicBlur;
            BackdropTintOpacity = 0.4;
            SetResourceReference(BackdropTintProperty, "UrbanUI.Brush.Surface.Window");
            SetResourceReference(BackdropTintEndProperty, "UrbanUI.Brush.Glass.TintEnd");
            SetResourceReference(BorderBrushProperty, "UrbanUI.Brush.Glass.Stroke");
            BorderThickness = new Thickness(1);
         }
         else
         {
            Backdrop = ShowcaseSettings.Current.Backdrop;
            BackdropTintOpacity = ShowcaseSettings.Current.BackdropTintOpacity ?? double.NaN;
            ClearValue(BackdropTintProperty);
            ClearValue(BackdropTintEndProperty);
            BorderBrush = System.Windows.Media.Brushes.Transparent;
            BorderThickness = new Thickness(0);
         }
      }
      private void UpdateThemeButton()
      {
         ThemeButton.IconPath = ThemeManager.ActualMode == UrbanThemeMode.Light ? UrbanIcons.Moon : UrbanIcons.Sun;
      }
   }
}
