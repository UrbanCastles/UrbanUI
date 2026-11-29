using System;
using System.Windows;
using System.Windows.Media;
namespace UrbanUI.WPF.Controls
{
   /// <summary>Builds frozen rounded rectangles with a separate radius per corner.</summary>
   internal static class RoundedRectGeometry
   {
      /// <summary>
      /// Creates a rectangle at the origin with the given size. Each radius is limited to half the shorter side. When every
      /// radius is 0 the result is a plain <see cref="RectangleGeometry"/>.
      /// </summary>
      internal static Geometry Create(Size size, CornerRadius radius)
      {
         double width = NonNegative(size.Width);
         double height = NonNegative(size.Height);
         double limit = Math.Min(width, height) / 2;
         double topLeft = Clamp(radius.TopLeft, limit);
         double topRight = Clamp(radius.TopRight, limit);
         double bottomRight = Clamp(radius.BottomRight, limit);
         double bottomLeft = Clamp(radius.BottomLeft, limit);
         Geometry result;
         if (topLeft == 0 && topRight == 0 && bottomRight == 0 && bottomLeft == 0)
         {
            result = new RectangleGeometry(new Rect(0, 0, width, height));
         }
         else
         {
            var geometry = new StreamGeometry();
            using (StreamGeometryContext context = geometry.Open())
            {
               context.BeginFigure(new Point(topLeft, 0), true, true);
               context.LineTo(new Point(width - topRight, 0), true, false);
               Corner(context, new Point(width, topRight), topRight);
               context.LineTo(new Point(width, height - bottomRight), true, false);
               Corner(context, new Point(width - bottomRight, height), bottomRight);
               context.LineTo(new Point(bottomLeft, height), true, false);
               Corner(context, new Point(0, height - bottomLeft), bottomLeft);
               context.LineTo(new Point(0, topLeft), true, false);
               Corner(context, new Point(topLeft, 0), topLeft);
            }
            result = geometry;
         }
         result.Freeze();
         return result;
      }
      private static void Corner(StreamGeometryContext context, Point end, double radius)
      {
         if (radius > 0)
         {
            context.ArcTo(end, new Size(radius, radius), 0, false, SweepDirection.Clockwise, true, false);
         }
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
