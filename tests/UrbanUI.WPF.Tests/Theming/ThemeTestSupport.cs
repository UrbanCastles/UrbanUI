using System.Windows.Media;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.Theming
{
   internal static class ThemeTestSupport
   {
      internal static readonly Color DefaultAccent = Color.FromRgb(0x1A, 0xA8, 0x4E);

      internal static readonly string[] Palettes = { "Dark", "Light", "HighContrast" };

      internal static void Reset()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.SyncLegacyControls = false;
            ThemeManager.ApplyTheme(UrbanThemeMode.Dark, DefaultAccent);
         });
      }

      internal static System.Windows.ResourceDictionary LoadPalette(string name)
      {
         var dictionary = new System.Windows.ResourceDictionary();
         dictionary.MergedDictionaries.Add(new System.Windows.ResourceDictionary { Source = new System.Uri("pack://application:,,,/UrbanUI.WPF;component/Themes/Tokens.xaml", System.UriKind.Absolute) });
         dictionary.MergedDictionaries.Add(new System.Windows.ResourceDictionary { Source = new System.Uri("pack://application:,,,/UrbanUI.WPF;component/Themes/Palettes/" + name + ".xaml", System.UriKind.Absolute) });
         return dictionary;
      }

      internal static Color GetColor(System.Windows.ResourceDictionary dictionary, string key)
      {
         return (Color)dictionary[key];
      }
   }
}
