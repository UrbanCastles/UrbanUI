using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Tests.Docs;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.Windowing
{
   /// <summary>
   /// The default window icon: a rounded green tile with a bold "U". This class holds its vector source and writes
   /// src\UrbanUI.WPF\Themes\default_icon.ico from it when URBANUI_UPDATE_ICON=1 is set.
   /// </summary>
   [TestClass]
   [TestCategory("Hwnd")]
   public class WindowIconTests
   {
      private const string UpdateVariable = "URBANUI_UPDATE_ICON";
      private const string IconUri = "/UrbanUI.WPF;component/Themes/default_icon.ico";
      private static readonly int[] FrameSizes = { 16, 20, 24, 32, 40, 48, 64, 256 };

      private const int WM_GETICON = 0x007F;
      private const int ICON_SMALL = 0;
      private const int ICON_BIG = 1;
      [System.Runtime.InteropServices.DllImport("user32.dll")]
      private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

      /// <summary>Builds the mark on a 256 x 256 canvas. The vector source lives in the library, which draws it in the title bar.</summary>
      internal static Drawing BuildMark()
      {
         return DefaultWindowIcon.BuildMark();
      }

      private static BitmapSource Render(int size)
      {
         var visual = new DrawingVisual();
         using (DrawingContext context = visual.RenderOpen())
         {
            context.PushTransform(new ScaleTransform(size / 256.0, size / 256.0));
            context.DrawDrawing(BuildMark());
            context.Pop();
         }
         RenderOptions.SetEdgeMode(visual, EdgeMode.Unspecified);
         var bitmap = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
         bitmap.Render(visual);
         bitmap.Freeze();
         return bitmap;
      }

      /// <summary>Writes an .ico with 32-bit frames: BMP below 256 px and PNG at 256 px.</summary>
      private static byte[] BuildIco()
      {
         var images = new List<byte[]>();
         foreach (int size in FrameSizes)
         {
            BitmapSource frame = Render(size);
            images.Add(size >= 256 ? Png(frame) : Dib(frame));
         }
         using (var stream = new MemoryStream())
         using (var writer = new BinaryWriter(stream))
         {
            writer.Write((short)0);
            writer.Write((short)1);
            writer.Write((short)FrameSizes.Length);
            int offset = 6 + 16 * FrameSizes.Length;
            for (int i = 0; i < FrameSizes.Length; i++)
            {
               int size = FrameSizes[i];
               writer.Write((byte)(size >= 256 ? 0 : size));
               writer.Write((byte)(size >= 256 ? 0 : size));
               writer.Write((byte)0);
               writer.Write((byte)0);
               writer.Write((short)1);
               writer.Write((short)32);
               writer.Write(images[i].Length);
               writer.Write(offset);
               offset += images[i].Length;
            }
            foreach (byte[] image in images)
            {
               writer.Write(image);
            }
            writer.Flush();
            return stream.ToArray();
         }
      }

      private static byte[] Png(BitmapSource frame)
      {
         var encoder = new PngBitmapEncoder();
         encoder.Frames.Add(BitmapFrame.Create(frame));
         using (var stream = new MemoryStream())
         {
            encoder.Save(stream);
            return stream.ToArray();
         }
      }

      private static byte[] Dib(BitmapSource frame)
      {
         int size = frame.PixelWidth;
         var straight = new FormatConvertedBitmap(frame, PixelFormats.Bgra32, null, 0);
         var pixels = new byte[size * size * 4];
         straight.CopyPixels(pixels, size * 4, 0);
         int maskStride = ((size + 31) / 32) * 4;
         using (var stream = new MemoryStream())
         using (var writer = new BinaryWriter(stream))
         {
            writer.Write(40);
            writer.Write(size);
            writer.Write(size * 2);
            writer.Write((short)1);
            writer.Write((short)32);
            writer.Write(0);
            writer.Write(pixels.Length + maskStride * size);
            writer.Write(0);
            writer.Write(0);
            writer.Write(0);
            writer.Write(0);
            for (int row = size - 1; row >= 0; row--)
            {
               writer.Write(pixels, row * size * 4, size * 4);
            }
            writer.Write(new byte[maskStride * size]);
            writer.Flush();
            return stream.ToArray();
         }
      }

      private static byte[] ReadIconResource()
      {
         var resource = Application.GetResourceStream(new Uri(IconUri, UriKind.Relative));
         Assert.IsNotNull(resource, "the icon resource loads");
         using (Stream stream = resource.Stream)
         using (var copy = new MemoryStream())
         {
            stream.CopyTo(copy);
            return copy.ToArray();
         }
      }

      [TestMethod]
      public void DefaultIconHasEveryFrameSize()
      {
         WpfTestHost.Run(() =>
         {
            if (Environment.GetEnvironmentVariable(UpdateVariable) == "1")
            {
               string target = Path.Combine(DocMarkdown.RepositoryRoot(), "src", "UrbanUI.WPF", "Themes", "default_icon.ico");
               File.WriteAllBytes(target, BuildIco());
               Assert.Inconclusive("Wrote " + target + ". Rebuild and run again without " + UpdateVariable + ".");
            }
            byte[] bytes = ReadIconResource();
            using (var stream = new MemoryStream(bytes))
            {
               var decoder = new IconBitmapDecoder(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
               CollectionAssert.AreEquivalent(FrameSizes, decoder.Frames.Select(f => f.PixelWidth).ToArray(), "frame sizes");
            }
            int count = BitConverter.ToInt16(bytes, 4);
            for (int i = 0; i < count; i++)
            {
               int entry = 6 + 16 * i;
               int width = bytes[entry] == 0 ? 256 : bytes[entry];
               int offset = BitConverter.ToInt32(bytes, entry + 12);
               bool png = bytes[offset] == 0x89 && bytes[offset + 1] == (byte)'P' && bytes[offset + 2] == (byte)'N' && bytes[offset + 3] == (byte)'G';
               Assert.AreEqual(width == 256, png, width + " px frame: PNG only at 256");
            }
            CollectionAssert.AreEqual(BuildIco(), bytes, "the icon matches its vector source; set " + UpdateVariable + "=1 to write it again");
         });
      }

      [TestMethod]
      public void TitleBarShowsTheDefaultIconUnlessTheAppSetsOne()
      {
         if (TestWindow.IsHeadless)
            Assert.Inconclusive("The default icon is loaded when the window is shown; it is skipped with " + TestWindow.HeadlessVariable + "=1.");
         WpfTestHost.Run(() =>
         {
            var plain = new UrbanWindow { Content = new System.Windows.Controls.Grid() };
            BitmapSource own = Render(32);
            var custom = new UrbanWindow { Content = new System.Windows.Controls.Grid(), Icon = own };
            try
            {
               foreach (UrbanWindow window in new[] { plain, custom })
               {
                  window.DwmApi = new RecordingDwmApi();
                  var environment = new BackdropEnvironment(Version.Parse("10.0.22621"), true, false, false);
                  window.EnvironmentReader = w => environment;
                  TestWindow.ShowWindow(window);
                  TestWindow.Pump();
               }
               var plainImage = (System.Windows.Controls.Image)plain.Template.FindName("PART_windowIcon", plain);
               Assert.IsNotNull(plain.Icon, "the default icon is loaded");
               Assert.AreSame(plain.Icon, plainImage.Source);
               var customImage = (System.Windows.Controls.Image)custom.Template.FindName("PART_windowIcon", custom);
               Assert.AreSame(own, custom.Icon, "an app icon wins");
               Assert.AreSame(own, customImage.Source);
            }
            finally
            {
               WpfTestHost.CloseWindow(plain);
               WpfTestHost.CloseWindow(custom);
            }
         });
      }

      private static UrbanWindow ShowPlainWindow(out IntPtr hwnd)
      {
         var window = new UrbanWindow { Content = new System.Windows.Controls.Grid() };
         window.DwmApi = new RecordingDwmApi();
         var environment = new BackdropEnvironment(Version.Parse("10.0.22621"), true, false, false);
         window.EnvironmentReader = w => environment;
         try
         {
            hwnd = TestWindow.ShowWindow(window);
            TestWindow.Pump();
         }
         catch
         {
            WpfTestHost.CloseWindow(window);
            throw;
         }
         return window;
      }

      [TestMethod]
      public void DefaultIconIsTheVectorMark()
      {
         if (TestWindow.IsHeadless)
            Assert.Inconclusive("The default icon is loaded when the window is shown; it is skipped with " + TestWindow.HeadlessVariable + "=1.");
         WpfTestHost.Run(() =>
         {
            UrbanWindow window = ShowPlainWindow(out IntPtr hwnd);
            try
            {
               Assert.IsInstanceOfType(window.Icon, typeof(DrawingImage), "the default icon is vector art");
               Assert.AreSame(DefaultWindowIcon.Image, window.Icon, "every window shares one frozen image");
               Assert.IsTrue(window.Icon.IsFrozen);
               Assert.AreEqual(256.0, window.Icon.Width, 0.01);
               Assert.AreEqual(256.0, window.Icon.Height, 0.01);
               var image = (System.Windows.Controls.Image)window.Template.FindName("PART_windowIcon", window);
               Assert.AreSame(window.Icon, image.Source);
               Assert.AreNotEqual(IntPtr.Zero, SendMessage(hwnd, WM_GETICON, new IntPtr(ICON_SMALL), IntPtr.Zero), "Windows has a small icon");
               Assert.AreNotEqual(IntPtr.Zero, SendMessage(hwnd, WM_GETICON, new IntPtr(ICON_BIG), IntPtr.Zero), "Windows has a large icon");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }

      [DataTestMethod]
      [DataRow(120)]
      [DataRow(144)]
      [DataRow(192)]
      public void TitleBarIconIsDrawnAtTheMonitorScale(int dpi)
      {
         if (TestWindow.IsHeadless)
            Assert.Inconclusive("The default icon is loaded when the window is shown; it is skipped with " + TestWindow.HeadlessVariable + "=1.");
         WpfTestHost.Run(() =>
         {
            UrbanWindow window = ShowPlainWindow(out _);
            try
            {
               var image = (System.Windows.Controls.Image)window.Template.FindName("PART_windowIcon", window);
               Assert.AreEqual(16.0, image.ActualWidth, 0.01);
               int size = 16 * dpi / 96;
               BitmapSource titleBar = RenderElement(image, size, dpi);
               double toVector = MeanDifference(titleBar, Render(size));
               double toUpscaled = MeanDifference(titleBar, UpscaleSmallestFrame(size));
               Assert.IsTrue(toVector < 1.0, "the title bar icon is the vector drawn at " + size + " px (mean difference " + toVector + ")");
               Assert.IsTrue(toVector * 4 < toUpscaled, "it is sharper than the 16 px frame scaled up (" + toVector + " against " + toUpscaled + ")");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }

      /// <summary>Renders an element of the window as it is drawn on a monitor at the given DPI.</summary>
      private static BitmapSource RenderElement(FrameworkElement element, int size, int dpi)
      {
         var visual = new DrawingVisual();
         using (DrawingContext context = visual.RenderOpen())
         {
            context.DrawRectangle(new VisualBrush(element), null, new Rect(0, 0, element.ActualWidth, element.ActualHeight));
         }
         var bitmap = new RenderTargetBitmap(size, size, dpi, dpi, PixelFormats.Pbgra32);
         bitmap.Render(visual);
         bitmap.Freeze();
         return bitmap;
      }

      /// <summary>The 16 px frame of the .ico scaled up, which is how a bitmap icon looks in a 16 DIP title bar slot at this scale.</summary>
      private static BitmapSource UpscaleSmallestFrame(int size)
      {
         BitmapSource small;
         using (var stream = new MemoryStream(ReadIconResource()))
         {
            var decoder = new IconBitmapDecoder(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
            small = decoder.Frames.First(f => f.PixelWidth == 16);
         }
         var visual = new DrawingVisual();
         RenderOptions.SetBitmapScalingMode(visual, BitmapScalingMode.Linear);
         using (DrawingContext context = visual.RenderOpen())
         {
            context.DrawImage(small, new Rect(0, 0, size, size));
         }
         var bitmap = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
         bitmap.Render(visual);
         bitmap.Freeze();
         return bitmap;
      }

      private static double MeanDifference(BitmapSource first, BitmapSource second)
      {
         Assert.AreEqual(first.PixelWidth, second.PixelWidth);
         Assert.AreEqual(first.PixelHeight, second.PixelHeight);
         int stride = first.PixelWidth * 4;
         var a = new byte[stride * first.PixelHeight];
         var b = new byte[a.Length];
         new FormatConvertedBitmap(first, PixelFormats.Pbgra32, null, 0).CopyPixels(a, stride, 0);
         new FormatConvertedBitmap(second, PixelFormats.Pbgra32, null, 0).CopyPixels(b, stride, 0);
         long total = 0;
         for (int i = 0; i < a.Length; i++)
         {
            total += Math.Abs(a[i] - b[i]);
         }
         return (double)total / a.Length;
      }
   }
}
