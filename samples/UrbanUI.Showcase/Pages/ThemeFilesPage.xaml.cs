using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using UrbanUI.Showcase.Controls;
using UrbanUI.WPF.Themes;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>Lists built-in and file-based themes as cards and applies the selected one.</summary>
   public partial class ThemeFilesPage : UserControl
   {
      private ThemeDefinition _selected;
      /// <summary>Creates the page.</summary>
      public ThemeFilesPage()
      {
         InitializeComponent();
         string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Themes");
         ThemeManager.LoadThemesFromDirectory(folder);
         foreach (ThemeDefinition definition in ThemeManager.AvailableThemes)
         {
            var card = new ThemeCard(definition);
            card.Click += OnCardClick;
            ThemeCards.Children.Add(card);
         }
         EmptyText.Visibility = ThemeManager.AvailableThemes.Count > 3 ? Visibility.Collapsed : Visibility.Visible;
         UpdateCurrentText();
         Loaded += (s, e) => ThemeManager.ThemeChanged += OnThemeChanged;
         Unloaded += (s, e) => ThemeManager.ThemeChanged -= OnThemeChanged;
      }
      private void OnCardClick(object sender, RoutedEventArgs e)
      {
         _selected = ((ThemeCard)sender).Definition;
         ApplyButton.IsEnabled = true;
         CurrentText.Text = "Selected: " + _selected.Name;
      }
      private void OnApply(object sender, RoutedEventArgs e)
      {
         if (_selected != null)
         {
            ThemeManager.ApplyTheme(_selected);
         }
      }
      private void OnReset(object sender, RoutedEventArgs e)
      {
         ThemeManager.ApplyTheme(UrbanThemeMode.Dark);
      }
      private void OnThemeChanged(object sender, ThemeChangedEventArgs e)
      {
         UpdateCurrentText();
      }
      private void UpdateCurrentText()
      {
         ThemeDefinition current = ThemeManager.CurrentDefinition;
         CurrentText.Text = current == null ? "Current: plain " + ThemeManager.ActualMode + " mode" : "Current: " + current.Name + " (" + current.Key + ")";
      }
   }
}