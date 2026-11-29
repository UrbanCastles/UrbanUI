using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Visual
{
   /// <summary>
   /// Applies a theme the way the showcase app does: the palette and accent, the sky dictionary picked like
   /// <c>App.SwapShowcaseDictionary</c> (Light uses ShowcaseLight, Dark and HighContrast use ShowcaseDark), and the
   /// styled stock controls that <c>App.xaml</c> turns on with <c>StyleNativeControls</c>.
   /// </summary>
   internal static class ThemeScope
   {
      private const string ShowcaseBase = "pack://application:,,,/UrbanUI.Showcase;component/Themes/";
      private static ResourceDictionary _light;
      private static ResourceDictionary _dark;
      private static ResourceDictionary _native;
      /// <summary>Applies the theme and the showcase dictionaries while the action runs, then removes the dictionaries. Call on the UI thread.</summary>
      internal static void Apply(UrbanThemeMode mode, Color accent, Action action)
      {
         ThemeManager.ApplyTheme(mode, accent);
         Collection<ResourceDictionary> merged = Application.Current.Resources.MergedDictionaries;
         ResourceDictionary native = Native();
         ResourceDictionary sky = Sky(ThemeManager.ActualMode);
         merged.Add(native);
         merged.Add(sky);
         try
         {
            action();
         }
         finally
         {
            merged.Remove(sky);
            merged.Remove(native);
         }
      }
      /// <summary>
      /// Wraps an element in a border that stands in for the showcase window: the window surface, the text defaults and
      /// the legacy theme that <c>UrbanWindow</c> pushes when <c>SyncLegacyControls</c> is on (as in the showcase).
      /// </summary>
      internal static Border CreateHost(UIElement child, double surfaceOpacity = 1.0)
      {
         var host = new Border();
         var surface = (SolidColorBrush)Application.Current.FindResource(UrbanResourceKeys.SurfaceWindowBrush);
         host.Background = new SolidColorBrush(surface.Color) { Opacity = surfaceOpacity };
         host.SetResourceReference(TextElement.ForegroundProperty, UrbanResourceKeys.TextPrimaryBrush);
         host.SetResourceReference(TextElement.FontFamilyProperty, UrbanResourceKeys.FontFamilyText);
         host.SetResourceReference(TextElement.FontSizeProperty, UrbanResourceKeys.FontSizeBody);
         ThemeManager.SetTheme(host, ThemeManager.CreateLegacyTheme());
         host.Child = child;
         return host;
      }
      private static ResourceDictionary Sky(UrbanThemeMode actual)
      {
         if (actual == UrbanThemeMode.Light)
         {
            return _light ?? (_light = Load(ShowcaseBase + "ShowcaseLight.xaml"));
         }
         return _dark ?? (_dark = Load(ShowcaseBase + "ShowcaseDark.xaml"));
      }
      private static ResourceDictionary Native()
      {
         return _native ?? (_native = Load("pack://application:,,,/UrbanUI.WPF;component/Themes/NativeControls.Implicit.xaml"));
      }
      private static ResourceDictionary Load(string uri)
      {
         return new ResourceDictionary { Source = new Uri(uri, UriKind.Absolute) };
      }
   }
}
