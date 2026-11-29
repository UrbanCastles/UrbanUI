using System;
using System.Windows;
using System.Windows.Media;
namespace UrbanUI.WPF.Controls
{
   internal static class ArcGeometryBuilder
   {
      /// <summary>
      /// Builds the stroke path of a ring inside a square of <paramref name="diameter"/>, starting at 12 o'clock and
      /// running clockwise for <paramref name="fraction"/> of the circle.
      /// </summary>
      internal static Geometry Build(double diameter, double thickness, double fraction)
      {
         if (double.IsNaN(fraction) || fraction < 0)
         {
            fraction = 0;
         }
         else if (fraction > 1)
         {
            fraction = 1;
         }
         if (double.IsNaN(thickness) || thickness < 0)
         {
            thickness = 0;
         }
         if (double.IsNaN(diameter) || double.IsInfinity(diameter) || diameter <= 0)
         {
            return Geometry.Empty;
         }
         thickness = Math.Min(thickness, diameter / 2);
         double radius = (diameter - thickness) / 2;
         if (fraction <= 0 || radius <= 0)
         {
            return Geometry.Empty;
         }
         double center = diameter / 2;
         Geometry result;
         if (fraction >= 1)
         {
            result = new EllipseGeometry(new Point(center, center), radius, radius);
         }
         else
         {
            double angle = fraction * 2 * Math.PI;
            var end = new Point(center + radius * Math.Sin(angle), center - radius * Math.Cos(angle));
            var figure = new PathFigure { StartPoint = new Point(center, center - radius), IsClosed = false, IsFilled = false };
            figure.Segments.Add(new ArcSegment(end, new Size(radius, radius), 0, fraction > 0.5, SweepDirection.Clockwise, true));
            var path = new PathGeometry();
            path.Figures.Add(figure);
            result = path;
         }
         result.Freeze();
         return result;
      }
   }
}
