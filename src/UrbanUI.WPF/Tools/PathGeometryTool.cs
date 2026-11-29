using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Shapes;
using UrbanUI.WPF.Diagnostics;

namespace UrbanUI.WPF.Tools
{
   public class PathGeometryTool
   {



      public static Geometry FlipPG(Geometry src, bool flipX = false, bool flipY = false)
      {
         Geometry dst = src.Clone();

         ScaleTransform flipTrans = new ScaleTransform()
         {
            ScaleX = flipX ? -1 : 1,
            ScaleY = flipY ? -1 : 1,
            CenterX = 0.5,
            CenterY = 0.5
         };
         dst.Transform = flipTrans;

         return dst;
      }




      /// <summary>
      /// Parses path mini-language data into a geometry. Returns null for empty or malformed data.
      /// </summary>
      /// <param name="path">The path data to parse.</param>
      /// <returns>The parsed geometry, or null when <paramref name="path"/> is empty or invalid.</returns>
      internal static Geometry TryParse(string path)
      {
         if (string.IsNullOrWhiteSpace(path))
         {
            return null;
         }

         try
         {
            return Geometry.Parse(path);
         }
         catch (FormatException ex)
         {
            UrbanTrace.Verbose("PathGeometryTool", "Invalid path data ignored: " + ex.Message);
            return null;
         }
      }

      public static void SetIconDetails(Path iconControl, string path, Brush color, bool flipHorizontally = false, bool flipVertically = false)
      {
         if (!string.IsNullOrEmpty(path))
         {
            try
            {
               Geometry geometry = Geometry.Parse(path);
               iconControl.Data = PathGeometryTool.FlipPG(geometry, flipHorizontally, flipVertically);
               iconControl.Fill = color;
            }
            catch (FormatException) { }
         }
         else
         {
            iconControl.Data = null;
         }
      }
   }
}
