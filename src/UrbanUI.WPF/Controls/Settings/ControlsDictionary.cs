using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Controls
{
   /// <summary>
   /// Resource dictionary that carries the UrbanUI styles and the active palette. Merge it into
   /// <c>Application.Resources</c>; use <see cref="ThemeManager"/> to change it at runtime.
   /// </summary>
   [Localizability(LocalizationCategory.Ignore)]
   public class ControlsDictionary : ResourceDictionary
   {
      private const string BaseUri = "pack://application:,,,/UrbanUI.WPF;component/";
      private const int PaletteSlot = 1;
      private const int AccentSlot = 2;
      private const int LegacyIndex = 3;
      private const int NativeSlot = 4;
      private const int OverrideSlot = 5;

      private UrbanThemeMode _theme = UrbanThemeMode.Dark;
      private Color _accent = Color.FromRgb(0x1A, 0xA8, 0x4E);
      private bool _styleNativeControls;

      /// <summary>Creates the dictionary with the dark palette and the default green accent.</summary>
      public ControlsDictionary()
      {
         MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(BaseUri + "Themes/Generic.xaml", UriKind.Absolute) });
         MergedDictionaries.Add(new ResourceDictionary());
         MergedDictionaries.Add(new ResourceDictionary());
         MergedDictionaries.Add(new ResourceDictionary());
         MergedDictionaries.Add(new ResourceDictionary());
         MergedDictionaries.Add(new ResourceDictionary());
         Apply(_theme, UrbanThemeMode.Dark, _accent);
         ThemeManager.Register(this);
      }

      /// <summary>Gets or sets the requested color mode. The default is Dark.</summary>
      public UrbanThemeMode Theme
      {
         get => _theme;
         set
         {
            UrbanThemeMode actual = ThemeManager.SyncFromDictionary(value, _accent);
            Apply(value, actual, _accent);
         }
      }

      /// <summary>Gets or sets the accent color. The alpha channel is forced to 255. The default is #1AA84E.</summary>
      public Color Accent
      {
         get => _accent;
         set
         {
            value.A = 255;
            UrbanThemeMode actual = ThemeManager.SyncFromDictionary(_theme, value);
            Apply(_theme, actual, value);
         }
      }

      /// <summary>Gets or sets whether stock WPF controls are styled too. The default is false.</summary>
      public bool StyleNativeControls
      {
         get => _styleNativeControls;
         set
         {
            _styleNativeControls = value;
            MergedDictionaries[NativeSlot] = value
               ? new ResourceDictionary { Source = new Uri(BaseUri + "Themes/NativeControls.Implicit.xaml", UriKind.Absolute) }
               : new ResourceDictionary();
         }
      }

      /// <summary>Gets or sets whether theme changes are also pushed to windows as a legacy theme. The default is false.</summary>
      public bool SyncLegacyControls
      {
         get => ThemeManager.SyncLegacyControls;
         set => ThemeManager.SyncLegacyControls = value;
      }

      internal ResourceDictionary LegacySlot => MergedDictionaries[LegacyIndex];

      /// <summary>
      /// Rebuilds the palette, accent and override slots. Returns the override names that are not UrbanUI colors, or null.
      /// </summary>
      internal IReadOnlyList<string> Apply(UrbanThemeMode requested, UrbanThemeMode actual, Color accent, IReadOnlyDictionary<string, Color> overrides = null)
      {
         _theme = requested;
         _accent = accent;
         string palette = actual == UrbanThemeMode.Light ? "Light" : (actual == UrbanThemeMode.HighContrast ? "HighContrast" : (actual == UrbanThemeMode.Glass ? "Glass" : "Dark"));
         var paletteDictionary = new ResourceDictionary { Source = new Uri(BaseUri + "Themes/Palettes/" + palette + ".xaml", UriKind.Absolute) };
         var accentDictionary = new ResourceDictionary();
         if (actual != UrbanThemeMode.HighContrast)
         {
            Color surface = (Color)paletteDictionary["UrbanUI.Color.Surface.Window"];
            surface.A = 255;
            Color text = (Color)paletteDictionary["UrbanUI.Color.Text.Primary"];
            AccentPalette.Fill(accentDictionary, AccentPalette.Generate(accent, actual == UrbanThemeMode.Dark || actual == UrbanThemeMode.Glass, surface, text));
         }
         MergedDictionaries[PaletteSlot] = paletteDictionary;
         MergedDictionaries[AccentSlot] = accentDictionary;
         MergedDictionaries[LegacyIndex] = new ResourceDictionary();
         var overrideDictionary = new ResourceDictionary();
         List<string> unknown = null;
         if (overrides != null && actual != UrbanThemeMode.HighContrast)
         {
            foreach (KeyValuePair<string, Color> pair in overrides)
            {
               string colorKey = "UrbanUI.Color." + pair.Key;
               if (!(paletteDictionary[colorKey] is Color))
               {
                  (unknown ?? (unknown = new List<string>())).Add(pair.Key);
                  continue;
               }
               var brush = new SolidColorBrush(pair.Value);
               brush.Freeze();
               overrideDictionary[colorKey] = pair.Value;
               overrideDictionary["UrbanUI.Brush." + pair.Key] = brush;
            }
         }
         MergedDictionaries[OverrideSlot] = overrideDictionary;
         return unknown;
      }
   }
}
