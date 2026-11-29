using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace UrbanUI.WPF.Themes
{
   internal static class Defaults
   {
      internal static Theme getDefaultThemeSetups()
      {
         return new Theme
         {
            Key = "defaultdark",
            Name = "Default Dark",
            Details = "Default Dark",
            IsDarkTheme = true,
            ThemeBackground = BrushCache.Frozen("#19212e"),
            ThemeForeground = BrushCache.Frozen("#ffffff"),
            MenuBackground = BrushCache.Frozen("#19212e"),
            MenuForeground = BrushCache.Frozen("#e5dfe8"),
            MenuFocusBackground = BrushCache.Frozen("#352738"),
            MenuFocusForeground = BrushCache.Frozen("#1aa84e"),
            MenuHighlightBackground = BrushCache.Frozen("#352738"),
            MenuHighlightForeground = BrushCache.Frozen("#ffffff"),
            MenuFocusMarkerColor = BrushCache.Frozen("#1aa84e"),
            MenuFocusIconColor = BrushCache.Frozen("#1aa84e"),
            ItemBackground = BrushCache.Frozen("#2a3139"),
            ItemForeground = BrushCache.Frozen("#e5dfe8"),
            ItemFocusBackground = BrushCache.Frozen("#62686D"),
            ItemFocusForeground = BrushCache.Frozen("#1aa84e"),
            ItemHighlightBackground = BrushCache.Frozen("#62686D"),
            ItemHighlightForeground = BrushCache.Frozen("#e5dfe8"),
            DisabledBackground = BrushCache.Frozen("#2a3139"),
            DisabledForeground = BrushCache.Frozen("#8e8e8e")
         };
      }
   }
}
