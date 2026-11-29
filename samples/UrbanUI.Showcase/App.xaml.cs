using System;
using System.Windows;
using UrbanUI.Showcase.Infrastructure;
using UrbanUI.WPF.Themes;
namespace UrbanUI.Showcase
{
   /// <summary>The showcase application.</summary>
   public partial class App : Application
   {
      /// <inheritdoc />
      protected override void OnStartup(StartupEventArgs e)
      {
         base.OnStartup(e);
         ShowcaseSettings settings = ShowcaseSettings.Load();
         ShowcaseSettings.Current = settings;
         ThemeManager.AnimationsEnabled = settings.AnimationsEnabled;
         ThemeManager.ApplyTheme(settings.ThemeMode, settings.GetAccentColor());
         ThemeManager.ThemeChanged += OnThemeChanged;
         SwapShowcaseDictionary();
         MainWindow = new MainWindow();
         MainWindow.Show();
      }
      private void OnThemeChanged(object sender, ThemeChangedEventArgs e)
      {
         SwapShowcaseDictionary();
      }
      private void SwapShowcaseDictionary()
      {
         string name = ThemeManager.ActualMode == UrbanThemeMode.Light ? "ShowcaseLight" : "ShowcaseDark";
         foreach (ResourceDictionary dictionary in Resources.MergedDictionaries)
         {
            if (dictionary.Source != null && dictionary.Source.OriginalString.IndexOf("Themes/Showcase", StringComparison.OrdinalIgnoreCase) >= 0
               && dictionary.Source.OriginalString.IndexOf(name, StringComparison.OrdinalIgnoreCase) < 0)
            {
               dictionary.Source = new Uri("Themes/" + name + ".xaml", UriKind.Relative);
            }
         }
      }
   }
}
