using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.Snapshots
{
   /// <summary>Renders an element with <see cref="RenderTargetBitmap"/> to a PNG under the test results folder.</summary>
   internal static class SnapshotWriter
   {
      /// <summary>
      /// Shows the element in a test window at the given size (headed, the default; an element already in a window is
      /// laid out where it is), renders it at 96 DPI, saves it and asserts that the image is not a single color.
      /// With <c>URBANUI_TESTS_HEADLESS=1</c> the element is only laid out.
      /// </summary>
      /// <returns>The path of the written PNG.</returns>
      internal static string Save(FrameworkElement element, string name, TestContext context, double width = 1280, double height = 800)
      {
         if (TestWindow.IsHeadless || PresentationSource.FromVisual(element) != null)
         {
            WpfTestHost.Layout(element, width, height);
            return Write(element, name, context, width, height);
         }
         using (TestWindow.Show(element, width, height))
         {
            return Write(element, name, context, width, height);
         }
      }
      private static string Write(FrameworkElement element, string name, TestContext context, double width, double height)
      {
         var bitmap = new RenderTargetBitmap((int)width, (int)height, 96, 96, PixelFormats.Pbgra32);
         bitmap.Render(element);
         bitmap.Freeze();
         string folder = Path.Combine(context.TestResultsDirectory, "snapshots");
         Directory.CreateDirectory(folder);
         string path = Path.Combine(folder, name + ".png");
         var encoder = new PngBitmapEncoder();
         encoder.Frames.Add(BitmapFrame.Create(bitmap));
         using (FileStream stream = File.Create(path))
         {
            encoder.Save(stream);
         }
         context.WriteLine("Snapshot written: " + path);
         Assert.IsTrue(CountDistinctColors(bitmap, 2) > 1, "The snapshot " + name + " is a single color.");
         return path;
      }
      private static int CountDistinctColors(BitmapSource bitmap, int stopAt)
      {
         int stride = bitmap.PixelWidth * 4;
         var pixels = new byte[stride * bitmap.PixelHeight];
         bitmap.CopyPixels(pixels, stride, 0);
         var colors = new HashSet<int>();
         for (int i = 0; i + 3 < pixels.Length; i += 4)
         {
            colors.Add(pixels[i] | (pixels[i + 1] << 8) | (pixels[i + 2] << 16) | (pixels[i + 3] << 24));
            if (colors.Count >= stopAt)
            {
               break;
            }
         }
         return colors.Count;
      }
   }
}
