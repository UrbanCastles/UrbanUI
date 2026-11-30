using System.Windows;
using System.Windows.Media;

namespace UrbanUI.WPF.Controls.Window
{
   /// <summary>
   /// The default window icon, a rounded green tile with a bold "U", as vector art on a 256 x 256 canvas. The title bar draws it
   /// at the monitor's DPI, so it stays sharp at 125% and 150%, and Windows gets taskbar and Alt+Tab icons rendered from it at the
   /// sizes it asks for. <c>Themes\default_icon.ico</c> holds the same mark rendered at fixed sizes.
   /// </summary>
   internal static class DefaultWindowIcon
   {
      private static readonly object Gate = new object();
      private static DrawingImage _image;

      /// <summary>Gets the shared, frozen image of the mark.</summary>
      internal static DrawingImage Image
      {
         get
         {
            lock (Gate)
            {
               if (_image == null)
               {
                  var image = new DrawingImage(BuildMark());
                  image.Freeze();
                  _image = image;
               }
               return _image;
            }
         }
      }

      /// <summary>Builds the mark on a 256 x 256 canvas. The transparent square keeps the canvas size when the mark is scaled.</summary>
      internal static Drawing BuildMark()
      {
         var tile = new LinearGradientBrush(Color.FromRgb(0x2B, 0xC4, 0x66), Color.FromRgb(0x10, 0x7C, 0x3E), new Point(0, 0), new Point(1, 1));
         var letter = new Pen(Brushes.White, 36) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
         var group = new DrawingGroup();
         group.Children.Add(new GeometryDrawing(Brushes.Transparent, null, new RectangleGeometry(new Rect(0, 0, 256, 256))));
         group.Children.Add(new GeometryDrawing(tile, null, new RectangleGeometry(new Rect(12, 12, 232, 232), 56, 56)));
         group.Children.Add(new GeometryDrawing(null, letter, Geometry.Parse("M80,70 L80,134 A48,48 0 0 0 176,134 L176,70")));
         group.Freeze();
         return group;
      }
   }
}
