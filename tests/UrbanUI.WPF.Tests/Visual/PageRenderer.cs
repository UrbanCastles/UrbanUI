using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.Visual
{
   /// <summary>Lays out and renders elements in-process with <see cref="RenderTargetBitmap"/>, the app drawing its own visuals (never a screen capture).</summary>
   internal static class PageRenderer
   {
      /// <summary>The tallest render, in DIP. Longer pages are cut here.</summary>
      internal const double MaxHeight = 8000;
      /// <summary>Measures at the width with unlimited height (or the given height) and arranges at the desired height, capped at <see cref="MaxHeight"/>.</summary>
      internal static void LayOut(FrameworkElement root, double width, double height = double.NaN)
      {
         bool fixedHeight = !double.IsNaN(height);
         root.Measure(new Size(width, fixedHeight ? height : double.PositiveInfinity));
         double arranged = fixedHeight ? height : Math.Min(root.DesiredSize.Height, MaxHeight);
         root.Arrange(new Rect(0, 0, width, Math.Max(1, arranged)));
         root.UpdateLayout();
      }
      /// <summary>
      /// Lays the root out like <see cref="LayOut"/> and shows it in a test window at that size (headed, the default), so the
      /// render, Loaded and visibility paths run. With <c>URBANUI_TESTS_HEADLESS=1</c> it is only laid out. Dispose closes the
      /// window; use it in a <c>using</c> block.
      /// </summary>
      internal static IDisposable Host(FrameworkElement root, double width, double height = double.NaN)
      {
         LayOut(root, width, height);
         if (TestWindow.IsHeadless)
         {
            return NoWindow.Instance;
         }
         return TestWindow.Show(root, width, root.RenderSize.Height);
      }
      /// <summary>Lays the root out at the width (unlimited height) and renders it at the DPI.</summary>
      internal static RenderTargetBitmap Render(FrameworkElement root, double width, double dpi)
      {
         LayOut(root, width);
         return Snapshot(root, null, dpi);
      }
      /// <summary>Lays the root out at the width (unlimited height) and renders it over a full-size underlay.</summary>
      internal static RenderTargetBitmap RenderOver(FrameworkElement root, Brush underlay, double width, double dpi)
      {
         LayOut(root, width);
         return Snapshot(root, underlay, dpi);
      }
      /// <summary>Renders the root as it is laid out now, optionally over a full-size underlay rectangle.</summary>
      internal static RenderTargetBitmap Snapshot(FrameworkElement root, Brush underlay, double dpi)
      {
         Size size = root.RenderSize;
         int pixelWidth = Math.Max(1, (int)Math.Ceiling(size.Width * dpi / 96.0));
         int pixelHeight = Math.Max(1, (int)Math.Ceiling(size.Height * dpi / 96.0));
         var bitmap = new RenderTargetBitmap(pixelWidth, pixelHeight, dpi, dpi, PixelFormats.Pbgra32);
         if (underlay != null)
         {
            var rectangle = new Rectangle { Fill = underlay, Width = size.Width, Height = size.Height };
            rectangle.Measure(size);
            rectangle.Arrange(new Rect(size));
            bitmap.Render(rectangle);
         }
         bitmap.Render(root);
         bitmap.Freeze();
         return bitmap;
      }
      /// <summary>Saves the bitmap as a PNG and returns its path.</summary>
      internal static string SavePng(BitmapSource bitmap, string folder, string name)
      {
         Directory.CreateDirectory(folder);
         string path = System.IO.Path.Combine(folder, name + ".png");
         var encoder = new PngBitmapEncoder();
         encoder.Frames.Add(BitmapFrame.Create(bitmap));
         using (FileStream stream = File.Create(path))
         {
            encoder.Save(stream);
         }
         return path;
      }
      /// <summary>Copies the pixels of a Pbgra32 bitmap.</summary>
      internal static byte[] Pixels(BitmapSource bitmap, out int stride)
      {
         stride = bitmap.PixelWidth * 4;
         var pixels = new byte[stride * bitmap.PixelHeight];
         bitmap.CopyPixels(pixels, stride, 0);
         return pixels;
      }
      private sealed class NoWindow : IDisposable
      {
         internal static readonly NoWindow Instance = new NoWindow();
         public void Dispose()
         {
         }
      }
   }
}
