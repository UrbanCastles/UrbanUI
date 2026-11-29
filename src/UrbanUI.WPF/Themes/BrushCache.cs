using System.Collections.Generic;
using System.Windows.Media;

namespace UrbanUI.WPF.Themes
{
   internal static class BrushCache
   {
      private static readonly Dictionary<string, SolidColorBrush> _brushes = new Dictionary<string, SolidColorBrush>();

      /// <summary>Returns a shared frozen brush for a hex color such as "#1AA84E".</summary>
      internal static SolidColorBrush Frozen(string hex)
      {
         lock (_brushes)
         {
            if (!_brushes.TryGetValue(hex, out SolidColorBrush brush))
            {
               brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
               brush.Freeze();
               _brushes[hex] = brush;
            }
            return brush;
         }
      }
   }
}
