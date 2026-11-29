using System.Windows.Media;

namespace UrbanUI.WPF.Themes
{
   internal sealed class AccentColors
   {
      internal Color Accent;
      internal Color Hover;
      internal Color Pressed;
      internal Color Foreground;
      internal Color Text;
      internal Color Subtle;
   }

   internal static class AccentPalette
   {
      private const int MaxTextSteps = 50;

      /// <summary>
      /// Derives the accent family for the given accent, mode (Dark or Light), window surface and primary text color.
      /// </summary>
      internal static AccentColors Generate(Color accent, bool dark, Color surface, Color textPrimary)
      {
         accent.A = 255;
         ColorMath.ToHsl(accent, out double h, out double s, out double l);
         var result = new AccentColors
         {
            Accent = accent,
            Hover = ColorMath.FromHsl(h, s, l + (dark ? 0.08 : -0.08)),
            Pressed = ColorMath.FromHsl(h, s, l + (dark ? -0.08 : -0.16)),
            Subtle = Color.FromArgb(0x26, accent.R, accent.G, accent.B)
         };
         Color white = Colors.White;
         Color black = Color.FromRgb(0, 0, 0);
         result.Foreground = ColorMath.ContrastRatio(accent, white) >= ColorMath.ContrastRatio(accent, black) ? white : black;
         result.Text = ComputeText(accent, h, s, l, dark, surface, textPrimary);
         return result;
      }

      private static Color ComputeText(Color accent, double h, double s, double l, bool dark, Color surface, Color textPrimary)
      {
         Color candidate = accent;
         for (int i = 0; i <= MaxTextSteps; i++)
         {
            if (ColorMath.ContrastRatio(candidate, surface) >= 4.5)
            {
               return candidate;
            }
            l = ColorMath.Clamp01(l + (dark ? 0.02 : -0.02));
            candidate = ColorMath.FromHsl(h, s, l);
         }
         return textPrimary;
      }

      /// <summary>Writes the accent family into a dictionary under the UrbanUI.Color.* and UrbanUI.Brush.* keys.</summary>
      internal static void Fill(System.Windows.ResourceDictionary target, AccentColors colors)
      {
         Add(target, "Accent", colors.Accent);
         Add(target, "Accent.Hover", colors.Hover);
         Add(target, "Accent.Pressed", colors.Pressed);
         Add(target, "Accent.Foreground", colors.Foreground);
         Add(target, "Accent.Text", colors.Text);
         Add(target, "Accent.Subtle", colors.Subtle);
      }

      private static void Add(System.Windows.ResourceDictionary target, string suffix, Color color)
      {
         var brush = new SolidColorBrush(color);
         brush.Freeze();
         target["UrbanUI.Color." + suffix] = color;
         target["UrbanUI.Brush." + suffix] = brush;
      }
   }
}
