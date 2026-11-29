using System;
using System.Collections.Generic;
using System.Windows.Media;

namespace UrbanUI.WPF.Themes
{
   internal sealed class LegacyThemeEntry
   {
      internal LegacyThemeEntry(string name, string suffix, Func<Theme, Brush> getter, Action<Theme, Brush> setter)
      {
         Name = name;
         Suffix = suffix;
         Get = getter;
         Set = setter;
      }

      internal string Name { get; }
      internal string Suffix { get; }
      internal Func<Theme, Brush> Get { get; }
      internal Action<Theme, Brush> Set { get; }
      internal string BrushKey => "UrbanUI.Brush." + Suffix;
      internal string ColorKey => "UrbanUI.Color." + Suffix;
   }

   /// <summary>Single mapping table between the legacy <see cref="Theme"/> properties and the semantic keys.</summary>
   internal static class LegacyThemeMap
   {
      internal static readonly IReadOnlyList<LegacyThemeEntry> Entries = new List<LegacyThemeEntry>
      {
         new LegacyThemeEntry(nameof(Theme.ThemeBackground), "Surface.Window", t => t.ThemeBackground, (t, b) => t.ThemeBackground = b),
         new LegacyThemeEntry(nameof(Theme.ThemeForeground), "Text.Primary", t => t.ThemeForeground, (t, b) => t.ThemeForeground = b),
         new LegacyThemeEntry(nameof(Theme.MenuBackground), "Surface.Pane", t => t.MenuBackground, (t, b) => t.MenuBackground = b),
         new LegacyThemeEntry(nameof(Theme.MenuForeground), "Text.Secondary", t => t.MenuForeground, (t, b) => t.MenuForeground = b),
         new LegacyThemeEntry(nameof(Theme.MenuFocusBackground), "Accent.Subtle", t => t.MenuFocusBackground, (t, b) => t.MenuFocusBackground = b),
         new LegacyThemeEntry(nameof(Theme.MenuFocusForeground), "Accent.Text", t => t.MenuFocusForeground, (t, b) => t.MenuFocusForeground = b),
         new LegacyThemeEntry(nameof(Theme.MenuHighlightBackground), "Control.Fill.Hover", t => t.MenuHighlightBackground, (t, b) => t.MenuHighlightBackground = b),
         new LegacyThemeEntry(nameof(Theme.MenuHighlightForeground), "Text.Primary", t => t.MenuHighlightForeground, (t, b) => t.MenuHighlightForeground = b),
         new LegacyThemeEntry(nameof(Theme.MenuFocusMarkerColor), "Accent", t => t.MenuFocusMarkerColor, (t, b) => t.MenuFocusMarkerColor = b),
         new LegacyThemeEntry(nameof(Theme.MenuFocusIconColor), "Accent.Text", t => t.MenuFocusIconColor, (t, b) => t.MenuFocusIconColor = b),
         new LegacyThemeEntry(nameof(Theme.ItemBackground), "Surface.Layer", t => t.ItemBackground, (t, b) => t.ItemBackground = b),
         new LegacyThemeEntry(nameof(Theme.ItemForeground), "Text.Primary", t => t.ItemForeground, (t, b) => t.ItemForeground = b),
         new LegacyThemeEntry(nameof(Theme.ItemFocusBackground), "Control.Fill.Pressed", t => t.ItemFocusBackground, (t, b) => t.ItemFocusBackground = b),
         new LegacyThemeEntry(nameof(Theme.ItemFocusForeground), "Accent.Text", t => t.ItemFocusForeground, (t, b) => t.ItemFocusForeground = b),
         new LegacyThemeEntry(nameof(Theme.ItemHighlightBackground), "Control.Fill.Hover", t => t.ItemHighlightBackground, (t, b) => t.ItemHighlightBackground = b),
         new LegacyThemeEntry(nameof(Theme.ItemHighlightForeground), "Text.Primary", t => t.ItemHighlightForeground, (t, b) => t.ItemHighlightForeground = b),
         new LegacyThemeEntry(nameof(Theme.DisabledBackground), "Control.Fill.Disabled", t => t.DisabledBackground, (t, b) => t.DisabledBackground = b),
         new LegacyThemeEntry(nameof(Theme.DisabledForeground), "Text.Disabled", t => t.DisabledForeground, (t, b) => t.DisabledForeground = b),
      };
   }
}
