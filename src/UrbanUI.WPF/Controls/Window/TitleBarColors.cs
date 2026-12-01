using System.Windows.Media;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Controls.Window
{
   /// <summary>
   /// Picks title bar text colors that read on a given background, and converts colors for the native frame.
   /// </summary>
   internal static class TitleBarColors
   {
      /// <summary>Text for dark title bars.</summary>
      internal static readonly Color LightText = Color.FromArgb(0xFF, 0xFF, 0xFF, 0xFF);

      /// <summary>Text for light title bars (the Light theme's primary text).</summary>
      internal static readonly Color DarkText = Color.FromArgb(0xFF, 0x1B, 0x1B, 0x1B);

      /// <summary>Alpha of the caption button hover overlay.</summary>
      internal const byte HoverAlpha = 0x33;

      /// <summary>Alpha of the caption button pressed overlay.</summary>
      internal const byte PressedAlpha = 0x26;

      /// <summary>
      /// Returns <see cref="LightText"/> or <see cref="DarkText"/>, whichever has the better worst-case contrast against every
      /// color of the brush, or null when the brush has no color to measure (null, an image or visual brush, fully transparent).
      /// </summary>
      internal static Color? PickForeground(Brush background)
      {
         if (background == null || background.Opacity <= 0)
         {
            return null;
         }
         double worstLight = double.MaxValue;
         double worstDark = double.MaxValue;
         bool any = false;
         if (background is SolidColorBrush solid)
         {
            if (solid.Color.A > 0)
            {
               Measure(solid.Color, ref worstLight, ref worstDark);
               any = true;
            }
         }
         else if (background is GradientBrush gradient && gradient.GradientStops != null)
         {
            foreach (GradientStop stop in gradient.GradientStops)
            {
               if (stop.Color.A > 0)
               {
                  Measure(stop.Color, ref worstLight, ref worstDark);
                  any = true;
               }
            }
         }
         if (!any)
         {
            return null;
         }
         return worstDark > worstLight ? DarkText : LightText;
      }

      /// <summary>Returns the color with its alpha replaced.</summary>
      internal static Color Overlay(Color foreground, byte alpha)
      {
         return Color.FromArgb(alpha, foreground.R, foreground.G, foreground.B);
      }

      /// <summary>Converts a color to a Win32 COLORREF: red in the low byte, alpha ignored.</summary>
      internal static int ToColorRef(Color color)
      {
         return color.R | (color.G << 8) | (color.B << 16);
      }

      private static void Measure(Color color, ref double worstLight, ref double worstDark)
      {
         Color opaque = Color.FromRgb(color.R, color.G, color.B);
         double light = ColorMath.ContrastRatio(opaque, LightText);
         double dark = ColorMath.ContrastRatio(opaque, DarkText);
         if (light < worstLight)
         {
            worstLight = light;
         }
         if (dark < worstDark)
         {
            worstDark = dark;
         }
      }
   }

   /// <summary>How a point in the title bar is treated by <see cref="UrbanUI.WPF.Controls.UrbanWindow"/>.</summary>
   internal enum TitleBarHit
   {
      /// <summary>Not title bar space this window owns; WPF answers the hit test.</summary>
      None,
      /// <summary>Empty title bar space: Windows moves the window.</summary>
      Caption,
      /// <summary>Something clickable in the title bar.</summary>
      Client
   }
}
