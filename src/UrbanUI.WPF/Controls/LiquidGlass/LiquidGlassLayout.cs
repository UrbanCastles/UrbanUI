using System;
using System.Windows;
using System.Windows.Media.Media3D;
namespace UrbanUI.WPF.Controls
{
   /// <summary>The shape values the refraction shader works with, in DIPs, already clamped to the glass size.</summary>
   internal struct LiquidGlassShape
   {
      internal double HalfWidth;
      internal double HalfHeight;
      internal double TopLeft;
      internal double TopRight;
      internal double BottomRight;
      internal double BottomLeft;
      internal double Bezel;
      internal double Depth;
   }
   /// <summary>Layout math of <see cref="LiquidGlass"/>: backdrop padding, shape clamping, viewbox comparison and shader constants.</summary>
   internal static class LiquidGlassLayout
   {
      /// <summary>The smallest bezel passed to the shader, so it never divides by zero.</summary>
      internal const double MinBezel = 0.5;
      /// <summary>Gets how far the backdrop layer reaches past the glass on every side, so the blur near the edge has pixels to read.</summary>
      internal static double Padding(double blurRadius)
      {
         return Math.Ceiling(Math.Max(0, blurRadius)) + 2;
      }
      /// <summary>Limits the radii and the bezel to half the shorter side, and turns the refraction off when there is no bezel.</summary>
      internal static LiquidGlassShape ClampShape(Size size, CornerRadius radius, double bezelWidth, double refractionDepth)
      {
         double width = NonNegative(size.Width);
         double height = NonNegative(size.Height);
         double limit = Math.Min(width, height) / 2;
         return new LiquidGlassShape
         {
            HalfWidth = width / 2,
            HalfHeight = height / 2,
            TopLeft = Clamp(radius.TopLeft, limit),
            TopRight = Clamp(radius.TopRight, limit),
            BottomRight = Clamp(radius.BottomRight, limit),
            BottomLeft = Clamp(radius.BottomLeft, limit),
            Bezel = Math.Max(MinBezel, Math.Min(bezelWidth, limit)),
            Depth = bezelWidth == 0 ? 0 : Clamp(refractionDepth, limit)
         };
      }
      /// <summary>Gets whether two rectangles match within <paramref name="epsilon"/> on every edge. Two empty rectangles match.</summary>
      internal static bool NearlyEqual(Rect a, Rect b, double epsilon)
      {
         if (a.IsEmpty || b.IsEmpty)
         {
            return a.IsEmpty && b.IsEmpty;
         }
         return Math.Abs(a.X - b.X) <= epsilon
            && Math.Abs(a.Y - b.Y) <= epsilon
            && Math.Abs(a.Width - b.Width) <= epsilon
            && Math.Abs(a.Height - b.Height) <= epsilon;
      }
      /// <summary>Gets register c0: the layer width and height (glass plus padding) and the glass half width and half height.</summary>
      internal static Point4D GeometryConstant(Size size, double padding)
      {
         double width = NonNegative(size.Width);
         double height = NonNegative(size.Height);
         return new Point4D(width + 2 * padding, height + 2 * padding, width / 2, height / 2);
      }
      /// <summary>Gets register c1: the bezel, the refraction depth, the size of one device pixel in DIPs and the rim intensity.</summary>
      internal static Point4D ShapeConstant(LiquidGlassShape shape, double dpiScaleX, double rimIntensity)
      {
         double pixelSize = dpiScaleX > 0 ? 1 / dpiScaleX : 1;
         return new Point4D(shape.Bezel, shape.Depth, pixelSize, rimIntensity);
      }
      /// <summary>Gets register c2: the corner radii in the order top left, top right, bottom right, bottom left.</summary>
      internal static Point4D RadiiConstant(LiquidGlassShape shape)
      {
         return new Point4D(shape.TopLeft, shape.TopRight, shape.BottomRight, shape.BottomLeft);
      }
      private static double Clamp(double value, double max)
      {
         return Math.Max(0, Math.Min(value, max));
      }
      private static double NonNegative(double value)
      {
         return double.IsNaN(value) || value < 0 ? 0 : value;
      }
   }
}
