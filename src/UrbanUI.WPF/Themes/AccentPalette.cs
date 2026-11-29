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
      private const double TextOnAccentMinimum = 4.5;
      private const double StateStep = 0.01;

      /// <summary>
      /// How far toward the primary text color the window surface is moved to get the most raised surface that accent text has to
      /// read on: hover fills, layers and cards. 0.12 turns the dark window #202020 into #3B3B3B and the light one #F3F3F3 into #D9D9D9.
      /// </summary>
      private const double RaisedSurfaceBlend = 0.12;

      /// <summary>
      /// Derives the accent family for the given accent, mode (Dark or Light), window surface and primary text color.
      /// </summary>
      internal static AccentColors Generate(Color accent, bool dark, Color surface, Color textPrimary)
      {
         accent.A = 255;
         ColorMath.ToHsl(accent, out double h, out double s, out double l);
         Color white = Colors.White;
         Color black = Color.FromRgb(0, 0, 0);
         Color foreground = ColorMath.ContrastRatio(accent, white) >= ColorMath.ContrastRatio(accent, black) ? white : black;
         // Hover and pressed fills carry the same foreground as the accent, so each one moves away from the accent only
         // as far as that foreground still reads at 4.5:1, and the order stays (dark: pressed < accent < hover,
         // light: pressed < hover < accent).
         double hover;
         double pressed;
         if (dark)
         {
            hover = Farthest(h, s, l, l + 0.08, foreground);
            if (hover <= l)
            {
               hover = l + StateStep;
            }
            pressed = Farthest(h, s, l, l - 0.08, foreground);
            if (pressed >= l)
            {
               pressed = l - StateStep;
            }
         }
         else
         {
            pressed = Farthest(h, s, l, l - 0.16, foreground);
            if (pressed > l - 2 * StateStep)
            {
               pressed = l - 2 * StateStep;
            }
            hover = System.Math.Max(l - 0.08, pressed + StateStep);
         }
         var result = new AccentColors
         {
            Accent = accent,
            Hover = ColorMath.FromHsl(h, s, hover),
            Pressed = ColorMath.FromHsl(h, s, pressed),
            Subtle = Color.FromArgb(0x26, accent.R, accent.G, accent.B),
            Foreground = foreground
         };
         result.Text = ComputeText(accent, h, s, l, dark, Raise(surface, textPrimary), textPrimary);
         return result;
      }

      /// <summary>
      /// Walks the lightness from <paramref name="from"/> toward <paramref name="to"/> in small steps and returns the farthest value on
      /// which the foreground still reads at 4.5:1; <paramref name="to"/> itself when every step reads.
      /// </summary>
      private static double Farthest(double h, double s, double from, double to, Color foreground)
      {
         double direction = to > from ? 1 : -1;
         int steps = (int)System.Math.Round(System.Math.Abs(to - from) / StateStep);
         double best = from;
         for (int i = 1; i <= steps; i++)
         {
            double lightness = i == steps ? to : from + i * StateStep * direction;
            if (ColorMath.ContrastRatio(ColorMath.FromHsl(h, s, lightness), foreground) < TextOnAccentMinimum)
            {
               return best;
            }
            best = lightness;
         }
         return best;
      }

      private static Color Raise(Color surface, Color textPrimary)
      {
         return Color.FromRgb(
            (byte)System.Math.Round(surface.R + (textPrimary.R - surface.R) * RaisedSurfaceBlend),
            (byte)System.Math.Round(surface.G + (textPrimary.G - surface.G) * RaisedSurfaceBlend),
            (byte)System.Math.Round(surface.B + (textPrimary.B - surface.B) * RaisedSurfaceBlend));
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
