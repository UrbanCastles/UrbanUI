using System;
using System.Windows.Media;

namespace UrbanUI.WPF.Themes
{
   internal static class ColorMath
   {
      private static double Linear(byte channel)
      {
         double c = channel / 255.0;
         return c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
      }

      /// <summary>WCAG 2.x relative luminance of an sRGB color (alpha ignored).</summary>
      internal static double RelativeLuminance(Color color)
      {
         return 0.2126 * Linear(color.R) + 0.7152 * Linear(color.G) + 0.0722 * Linear(color.B);
      }

      /// <summary>WCAG 2.x contrast ratio between two colors (alpha ignored), from 1 to 21.</summary>
      internal static double ContrastRatio(Color a, Color b)
      {
         double la = RelativeLuminance(a);
         double lb = RelativeLuminance(b);
         double hi = Math.Max(la, lb);
         double lo = Math.Min(la, lb);
         return (hi + 0.05) / (lo + 0.05);
      }

      /// <summary>Converts to HSL: hue in degrees [0, 360), saturation and lightness in [0, 1].</summary>
      internal static void ToHsl(Color color, out double h, out double s, out double l)
      {
         double r = color.R / 255.0;
         double g = color.G / 255.0;
         double b = color.B / 255.0;
         double max = Math.Max(r, Math.Max(g, b));
         double min = Math.Min(r, Math.Min(g, b));
         double delta = max - min;
         l = (max + min) / 2.0;
         if (delta < 1e-12)
         {
            h = 0;
            s = 0;
            return;
         }
         s = l > 0.5 ? delta / (2.0 - max - min) : delta / (max + min);
         if (max == r)
         {
            h = (g - b) / delta + (g < b ? 6 : 0);
         }
         else if (max == g)
         {
            h = (b - r) / delta + 2;
         }
         else
         {
            h = (r - g) / delta + 4;
         }
         h *= 60.0;
      }

      /// <summary>Converts HSL back to an opaque (or given alpha) color.</summary>
      internal static Color FromHsl(double h, double s, double l, byte alpha = 255)
      {
         s = Clamp01(s);
         l = Clamp01(l);
         h = ((h % 360.0) + 360.0) % 360.0;
         double c = (1 - Math.Abs(2 * l - 1)) * s;
         double x = c * (1 - Math.Abs((h / 60.0) % 2 - 1));
         double m = l - c / 2;
         double r, g, b;
         if (h < 60) { r = c; g = x; b = 0; }
         else if (h < 120) { r = x; g = c; b = 0; }
         else if (h < 180) { r = 0; g = c; b = x; }
         else if (h < 240) { r = 0; g = x; b = c; }
         else if (h < 300) { r = x; g = 0; b = c; }
         else { r = c; g = 0; b = x; }
         return Color.FromArgb(alpha, ToByte(r + m), ToByte(g + m), ToByte(b + m));
      }

      internal static double Clamp01(double value)
      {
         return value < 0 ? 0 : (value > 1 ? 1 : value);
      }

      private static byte ToByte(double v)
      {
         return (byte)Math.Round(Clamp01(v) * 255.0);
      }
   }

   internal static class BrushColor
   {
      /// <summary>
      /// Reads a representative color: a solid brush color, or the first stop of a gradient brush.
      /// </summary>
      internal static bool TryGetColor(Brush brush, out Color color)
      {
         if (brush is SolidColorBrush solid)
         {
            color = solid.Color;
            return true;
         }
         if (brush is GradientBrush gradient && gradient.GradientStops != null && gradient.GradientStops.Count > 0)
         {
            color = gradient.GradientStops[0].Color;
            return true;
         }
         color = default(Color);
         return false;
      }
   }
}
