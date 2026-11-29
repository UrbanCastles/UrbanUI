using System.Collections.Generic;
using UrbanUI.WPF.Tests.Showcase;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Snapshots
{
   [TestClass]
   [TestCategory("Snapshot")]
   public class SnapshotTests
   {
      public TestContext TestContext { get; set; }
      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }
      [TestMethod]
      public void ControlsGallery_Dark()
      {
         Render(UrbanThemeMode.Dark, "controls-gallery-dark");
      }
      [TestMethod]
      public void ControlsGallery_Light()
      {
         Render(UrbanThemeMode.Light, "controls-gallery-light");
      }
      [DataTestMethod]
      [DynamicData(nameof(CatalogRows))]
      public void CatalogPage(string id, UrbanThemeMode mode)
      {
         ShowcaseTestSupport.WithShowcaseResources(mode, () =>
         {
            var host = new Border { Child = ShowcaseTestSupport.CreatePage(id) };
            host.SetResourceReference(Border.BackgroundProperty, UrbanResourceKeys.SurfaceWindowBrush);
            host.SetResourceReference(System.Windows.Documents.TextElement.ForegroundProperty, UrbanResourceKeys.TextPrimaryBrush);
            host.SetResourceReference(System.Windows.Documents.TextElement.FontFamilyProperty, UrbanResourceKeys.FontFamilyText);
            host.SetResourceReference(System.Windows.Documents.TextElement.FontSizeProperty, UrbanResourceKeys.FontSizeBody);
            SnapshotWriter.Save(host, id + "-" + (mode == UrbanThemeMode.Dark ? "dark" : "light"), TestContext);
         });
      }
      private static IEnumerable<object[]> CatalogRows => ShowcaseTestSupport.EntriesAndModes;      private void Render(UrbanThemeMode mode, string name)
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(mode);
            FrameworkElement gallery = BuildGallery();
            SnapshotWriter.Save(gallery, name, TestContext);
         });
      }
      private static FrameworkElement Card(FrameworkElement control, double width)
      {
         control.Width = width;
         control.Margin = new Thickness(12);
         control.VerticalAlignment = VerticalAlignment.Top;
         return control;
      }
      internal static FrameworkElement BuildGallery()
      {
         var panel = new WrapPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(12) };
         var root = new Border { Child = panel };
         root.SetResourceReference(Border.BackgroundProperty, UrbanResourceKeys.SurfaceWindowBrush);
         root.SetResourceReference(System.Windows.Documents.TextElement.ForegroundProperty, UrbanResourceKeys.TextPrimaryBrush);
         root.SetResourceReference(System.Windows.Documents.TextElement.FontFamilyProperty, UrbanResourceKeys.FontFamilyText);
         root.SetResourceReference(System.Windows.Documents.TextElement.FontSizeProperty, UrbanResourceKeys.FontSizeBody);
         panel.Children.Add(Card(new ToggleSwitch { Header = "Notifications", IsChecked = true }, 280));
         panel.Children.Add(Card(new TextField { Header = "Name", PlaceholderText = "Type a name", HelperText = "Shown on your profile" }, 280));
         panel.Children.Add(Card(new NumberBox { Header = "Quantity", Value = 12, Minimum = 0, Maximum = 99 }, 200));
         panel.Children.Add(Card(new AutoSuggestBox { Header = "Search", PlaceholderText = "Search settings" }, 280));
         panel.Children.Add(Card(new InfoBar { Title = "Update available", Message = "Restart to finish installing.", Severity = InfoBarSeverity.Warning }, 380));
         panel.Children.Add(Card(new ProgressRing { Width = 40, Height = 40, IsIndeterminate = false, Value = 65 }, 40));
         panel.Children.Add(Card(new Badge { Value = 7, Appearance = BadgeAppearance.Danger, HorizontalAlignment = HorizontalAlignment.Left }, double.NaN));
         panel.Children.Add(Card(new Avatar { DisplayName = "Rey Urbano", Size = 48 }, 48));
         panel.Children.Add(Card(new Skeleton { Shape = SkeletonShape.TextLine, IsActive = false }, 220));
         panel.Children.Add(Card(new Snackbar { Title = "Saved", Message = "All changes were stored.", Severity = InfoBarSeverity.Success, ActionContent = "Undo" }, 380));
         panel.Children.Add(Card(new ContentDialog
         {
            Title = "Delete this file?",
            Content = "This action cannot be undone.",
            PrimaryButtonText = "Delete",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary,
            DialogMinWidth = 300,
            HorizontalAlignment = HorizontalAlignment.Left
         }, double.NaN));
         panel.Children.Add(Card(BuildNavigation(), 420));
         panel.Children.Add(Card(BuildTabs(), 420));
         panel.Children.Add(Card(new BreadcrumbBar { ItemsSource = new List<string> { "Home", "Library", "Settings" } }, double.NaN));
         panel.Children.Add(Card(new SettingsCard
         {
            Header = "Theme",
            Description = "Choose how the app looks",
            HeaderIcon = UrbanIcons.Palette,
            IsClickEnabled = true,
            Content = new ToggleSwitch { IsChecked = true }
         }, 420));
         panel.Children.Add(Card(new CommandPalette { ItemsSource = new List<CommandPaletteItem> { new CommandPaletteItem { Title = "Open settings" } } }, 40));
         return root;
      }
      private static NavigationView BuildNavigation()
      {
         var view = new NavigationView { Height = 240, Header = "Home", Content = new TextBlock { Text = "Page content", Margin = new Thickness(32, 8, 0, 0) } };
         view.CompactModeThresholdWidth = 300;
         view.OpenPaneLength = 160;
         view.MenuItems.Add(new NavigationViewItem { Content = "Home", Icon = UrbanIcons.Home, InfoBadge = new Badge { Value = 3 } });
         view.MenuItems.Add(new NavigationViewItem { Content = "Documents", Icon = UrbanIcons.Document });
         view.MenuItems.Add(new NavigationViewItem { Content = "Gallery", Icon = UrbanIcons.Grid });
         view.FooterMenuItems.Add(new NavigationViewItem { Content = "Settings", Icon = UrbanIcons.Settings });
         view.SelectedItem = view.MenuItems[0];
         return view;
      }
      private static TabView BuildTabs()
      {
         var view = new TabView { Height = 160 };
         view.Items.Add(new TabViewItem { Header = "Overview", Icon = UrbanIcons.Home, Content = new TextBlock { Text = "Overview page", Margin = new Thickness(16) } });
         view.Items.Add(new TabViewItem { Header = "Notes", Icon = UrbanIcons.Document, Content = new TextBlock { Text = "Notes page", Margin = new Thickness(16) } });
         view.Items.Add(new TabViewItem { Header = "Pinned", IsClosable = false, Content = new TextBlock { Text = "Pinned page", Margin = new Thickness(16) } });
         view.SelectedIndex = 0;
         return view;
      }
   }
}

