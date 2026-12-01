using System;
using System.Windows.Media;
using static UrbanUI.WPF.Win32.Interop.Structs.InteropStructs;

namespace UrbanUI.WPF.Controls.Window
{
   /// <summary>
   /// The geometry and the pixels of the shadow an <see cref="UrbanUI.WPF.Controls.UrbanWindow"/> draws itself. Pure functions on
   /// screen pixels, with no window handles, so they can be checked on their own.
   /// </summary>
   internal static class WindowShadowRenderer
   {
      /// <summary>The edge above the window, corners included.</summary>
      internal const int Top = 0;
      /// <summary>The edge below the window, corners included.</summary>
      internal const int Bottom = 1;
      /// <summary>The edge left of the window, between the corners.</summary>
      internal const int Left = 2;
      /// <summary>The edge right of the window, between the corners.</summary>
      internal const int Right = 3;
      /// <summary>The number of edges.</summary>
      internal const int EdgeCount = 4;

      private static readonly double Sqrt2 = Math.Sqrt(2);

      /// <summary>Gets how far the shadow reaches past the window, in device pixels, for a blur radius in DIPs.</summary>
      internal static int Extent(double blurRadius, double scale)
      {
         if (!(blurRadius > 0) || !(scale > 0) || double.IsInfinity(blurRadius) || double.IsInfinity(scale))
         {
            return 0;
         }
         // Rounded first, so 16 at 125% is 20 px and not 21 because of a floating point tail.
         return (int)Math.Ceiling(Math.Round(blurRadius * scale, 6));
      }

      /// <summary>
      /// Gets the four edge rectangles around a window. The top and bottom edges span the corners; the left and right edges cover
      /// only the sides, so the edges never overlap each other or the window.
      /// </summary>
      internal static RECT[] Layout(RECT window, int extent)
      {
         var edges = new RECT[EdgeCount];
         edges[Top] = new RECT { Left = window.Left - extent, Top = window.Top - extent, Right = window.Right + extent, Bottom = window.Top };
         edges[Bottom] = new RECT { Left = window.Left - extent, Top = window.Bottom, Right = window.Right + extent, Bottom = window.Bottom + extent };
         edges[Left] = new RECT { Left = window.Left - extent, Top = window.Top, Right = window.Left, Bottom = window.Bottom };
         edges[Right] = new RECT { Left = window.Right, Top = window.Top, Right = window.Right + extent, Bottom = window.Bottom };
         return edges;
      }

      /// <summary>
      /// Fills <paramref name="pixels"/> (row by row, <paramref name="area"/> wide) with premultiplied BGRA pixels of the shadow inside
      /// <paramref name="area"/>. The shadow is the window rectangle blurred with a Gaussian that reaches <paramref name="extent"/>
      /// pixels (three standard deviations), scaled so a pixel next to the middle of an edge has the opacity. A square corner of a
      /// blurred rectangle is half as dark as its edges, and so is this one. The color's own alpha scales the opacity.
      /// </summary>
      internal static void Fill(int[] pixels, RECT area, RECT window, int extent, Color color, double opacity)
      {
         int width = Math.Max(0, area.Right - area.Left);
         int height = Math.Max(0, area.Bottom - area.Top);
         double strength = Math.Min(1, Math.Max(0, opacity)) * color.A / 255.0;
         if (extent <= 0 || !(strength > 0))
         {
            Array.Clear(pixels, 0, width * height);
            return;
         }
         double sigma = extent / 3.0;
         var columns = new double[width];
         for (int x = 0; x < width; x++)
         {
            columns[x] = Coverage(area.Left + x + 0.5, window.Left, window.Right, sigma);
         }
         for (int y = 0; y < height; y++)
         {
            double row = 2 * strength * Coverage(area.Top + y + 0.5, window.Top, window.Bottom, sigma);
            int offset = y * width;
            for (int x = 0; x < width; x++)
            {
               pixels[offset + x] = Premultiply(color, Math.Min(1, row * columns[x]));
            }
         }
      }

      /// <summary>
      /// Gets how much of the span from <paramref name="start"/> to <paramref name="end"/> covers <paramref name="point"/> once the
      /// span is blurred: the chance that the point moved by a normal offset with deviation <paramref name="sigma"/> lands inside.
      /// </summary>
      internal static double Coverage(double point, double start, double end, double sigma)
      {
         return Math.Max(0, NormalBelow((end - point) / sigma) - NormalBelow((start - point) / sigma));
      }

      /// <summary>Gets a premultiplied BGRA pixel of <paramref name="color"/> at <paramref name="alpha"/> (0 to 1).</summary>
      internal static int Premultiply(Color color, double alpha)
      {
         int a = (int)Math.Round(alpha * 255);
         if (a <= 0)
         {
            return 0;
         }
         int r = (int)Math.Round(color.R * alpha);
         int g = (int)Math.Round(color.G * alpha);
         int b = (int)Math.Round(color.B * alpha);
         return (a << 24) | (r << 16) | (g << 8) | b;
      }

      /// <summary>The standard normal distribution: the chance that a normal value is below <paramref name="z"/>.</summary>
      private static double NormalBelow(double z)
      {
         double tail = 0.5 * Erfc(Math.Abs(z) / Sqrt2);
         return z >= 0 ? 1 - tail : tail;
      }

      /// <summary>The complementary error function for x of 0 or more (Abramowitz and Stegun 7.1.26, error below 1.5e-7).</summary>
      private static double Erfc(double x)
      {
         double t = 1 / (1 + 0.3275911 * x);
         double poly = t * (0.254829592 + t * (-0.284496736 + t * (1.421413741 + t * (-1.453152027 + t * 1.061405429))));
         return poly * Math.Exp(-x * x);
      }
   }
}
