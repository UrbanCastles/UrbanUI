using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using UrbanUI.WPF.ControlGenerators;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Themes;
using UrbanUI.WPF.Tools;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>Loads legacy themes from JSON and applies them to the legacy controls.</summary>
   public partial class LegacyThemesPage : UserControl
   {
      private readonly List<Theme> _themes = new List<Theme>();
      private Theme _selected;
      /// <summary>Creates the page.</summary>
      public LegacyThemesPage()
      {
         InitializeComponent();
         LoadThemes();
         foreach (Theme theme in _themes)
         {
            Card card = ControlGenerator.GenerateThemeCard(theme, theme.IsDarkTheme);
            card.Width = 220;
            card.Height = 140;
            card.Margin = new Thickness(0, 0, 12, 12);
            card.Tag = theme;
            card.Click += OnCardClick;
            ThemeCards.Children.Add(card);
         }
         EmptyText.Visibility = _themes.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
      }
      private void LoadThemes()
      {
         try
         {
            var tool = new ThemesTool(new Uri("Assets/themes.json", UriKind.Relative));
            _themes.AddRange(tool.GetThemes());
         }
         catch (IOException ex)
         {
            Trace.TraceWarning("UrbanUI.Showcase: the themes file could not be read: " + ex.Message);
         }
      }
      private void OnCardClick(object sender, RoutedEventArgs e)
      {
         _selected = (Theme)((FrameworkElement)sender).Tag;
         ThemeManager.SetTheme(PreviewHost, _selected);
         PreviewTitle.Text = _selected.Name;
         ApplyButton.IsEnabled = true;
      }
      private void OnApply(object sender, RoutedEventArgs e)
      {
         if (_selected != null)
         {
            ThemeManager.ApplyLegacyTheme(_selected);
         }
      }
      private void OnReset(object sender, RoutedEventArgs e)
      {
         ThemeManager.ApplyTheme(ThemeManager.Mode, ThemeManager.Accent);
      }
   }
}
