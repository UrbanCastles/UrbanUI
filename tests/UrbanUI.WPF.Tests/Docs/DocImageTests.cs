using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Tests.Visual;
using UrbanUI.WPF.Tests.Windowing;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Docs
{
   /// <summary>
   /// Renders each minimal example of <c>DocSamples.xaml</c> in Dark and Light at 192 DPI and compares it with
   /// <c>docs\images\&lt;name&gt;-dark.png</c> and <c>-light.png</c>. The app draws its own visuals with RenderTargetBitmap; nothing
   /// reads the screen. Set <c>URBANUI_UPDATE_DOC_IMAGES=1</c> to write the images instead; those runs report Inconclusive.
   /// </summary>
   [TestClass]
   [TestCategory("Docs")]
   public class DocImageTests
   {
      private const double Dpi = 192;
      private const string SamplePrefix = "Sample_";
      private const string WindowSample = "Sample_Window";
      private static readonly Regex SampleName = new Regex("x:Name=\"" + SamplePrefix + "(?<name>\\w+)\"");
      // The palette draws only in a popup, which a render of the page cannot show, so its sample is compiled but not pictured.
      private static readonly string[] NoImage = { "CommandPalette" };
      private GlassReaders _readers;
      public TestContext TestContext { get; set; }
      private static IEnumerable<object[]> SampleRows
      {
         get
         {
            string xaml = File.ReadAllText(Path.Combine(DocMarkdown.DocTestsFolder(), "DocSamples.xaml"));
            foreach (Match match in SampleName.Matches(xaml))
            {
               if (NoImage.Contains(match.Groups["name"].Value))
               {
                  continue;
               }
               yield return new object[] { match.Groups["name"].Value, UrbanThemeMode.Dark };
               yield return new object[] { match.Groups["name"].Value, UrbanThemeMode.Light };
            }
         }
      }
      private static IEnumerable<object[]> ModeRows
      {
         get
         {
            yield return new object[] { UrbanThemeMode.Dark };
            yield return new object[] { UrbanThemeMode.Light };
         }
      }
      [TestInitialize]
      public void Initialize()
      {
         // Glass samples must not depend on the transparency and high contrast settings of the machine.
         WpfTestHost.Run(() => _readers = GlassReaders.Force());
      }
      [TestCleanup]
      public void Cleanup()
      {
         WpfTestHost.Run(() => _readers.Restore());
         ThemeTestSupport.Reset();
      }
      [DataTestMethod]
      [DynamicData(nameof(SampleRows))]
      public void SampleMatchesItsImage(string name, UrbanThemeMode mode)
      {
         DocImageSupport.Compare(TestContext, name.ToLowerInvariant() + "-" + DocImageSupport.Suffix(mode), () =>
         {
            BitmapSource bitmap = null;
            ThemeScope.Apply(mode, ThemeTestSupport.DefaultAccent, () =>
            {
               var samples = new DocSamples();
               var target = (FrameworkElement)samples.FindName(SamplePrefix + name);
               Assert.IsNotNull(target, "DocSamples.xaml has no " + SamplePrefix + name);
               foreach (UIElement child in samples.SamplesPanel.Children)
               {
                  child.Visibility = ReferenceEquals(child, target) ? Visibility.Visible : Visibility.Collapsed;
               }
               Border host = ThemeScope.CreateHost(samples);
               host.Padding = new Thickness(24);
               host.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
               double width = Math.Ceiling(host.DesiredSize.Width);
               using (PageRenderer.Host(host, width))
               {
                  bitmap = PageRenderer.Snapshot(host, null, Dpi);
               }
            });
            return bitmap;
         });
      }
      [DataTestMethod]
      [DynamicData(nameof(ModeRows))]
      public void WindowSampleMatchesItsImage(UrbanThemeMode mode)
      {
         if (TestWindow.IsHeadless)
         {
            Assert.Inconclusive("The window image needs a shown window; it is skipped with " + TestWindow.HeadlessVariable + "=1.");
         }
         DocImageSupport.Compare(TestContext, "window-" + DocImageSupport.Suffix(mode), () =>
         {
            BitmapSource bitmap = null;
            ThemeScope.Apply(mode, ThemeTestSupport.DefaultAccent, () =>
            {
               var template = (DataTemplate)new DocSamples().Resources[WindowSample];
               var window = (UrbanWindow)template.LoadContent();
               try
               {
                  DocImageSupport.UseFixedBackdropEnvironment(window);
                  TestWindow.ShowWindow(window);
                  TestWindow.Pump();
                  bitmap = PageRenderer.Snapshot(window, null, Dpi);
               }
               finally
               {
                  WpfTestHost.CloseWindow(window);
               }
            });
            return bitmap;
         });
      }
   }
   /// <summary>Writes or compares the doc images with the rule of the golden image tests.</summary>
   internal static class DocImageSupport
   {
      internal const string UpdateVariable = "URBANUI_UPDATE_DOC_IMAGES";
      private const int ChannelTolerance = 24;
      private const double MaxChangedFraction = 0.005;
      /// <summary>Gets docs\images under the repository root.</summary>
      internal static string ImagesFolder()
      {
         return Path.Combine(DocMarkdown.RepositoryRoot(), "docs", "images");
      }
      internal static string Suffix(UrbanThemeMode mode)
      {
         return mode.ToString().ToLowerInvariant();
      }
      /// <summary>
      /// Lets a window apply its backdrop against a fixed Windows 11 22H2 environment with transparency on, through a recording
      /// composition API, so renders do not depend on the machine and never change the real window frame.
      /// </summary>
      internal static void UseFixedBackdropEnvironment(UrbanWindow window)
      {
         window.DwmApi = new RecordingDwmApi();
         window.EnvironmentReader = w => new BackdropEnvironment(new Version(10, 0, 22621), true, false, false);
      }
      /// <summary>Renders on the test thread, then writes the image when updating or compares it with the committed one.</summary>
      internal static void Compare(TestContext context, string name, Func<BitmapSource> render)
      {
         WpfTestHost.Run(() =>
         {
            BitmapSource actual = render();
            string path = Path.Combine(ImagesFolder(), name + ".png");
            if (Environment.GetEnvironmentVariable(UpdateVariable) == "1")
            {
               PageRenderer.SavePng(actual, ImagesFolder(), name);
               Assert.Inconclusive("Doc image written: " + path);
            }
            if (!File.Exists(path))
            {
               Assert.Fail("No doc image " + path + ". Set " + UpdateVariable + "=1 to create it.");
            }
            BitmapSource expected = Load(path);
            int changed = CountChanged(expected, actual, out BitmapSource diff);
            long total = (long)Math.Max(expected.PixelWidth, actual.PixelWidth) * Math.Max(expected.PixelHeight, actual.PixelHeight);
            double fraction = (double)changed / total;
            string summary = name + ": " + changed + " of " + total + " pixels changed (" + (fraction * 100).ToString("0.000") + " %), image "
               + expected.PixelWidth + "x" + expected.PixelHeight + ", render " + actual.PixelWidth + "x" + actual.PixelHeight + ".";
            context.WriteLine(summary);
            if (fraction > MaxChangedFraction)
            {
               string diffPath = PageRenderer.SavePng(diff, Path.Combine(context.TestResultsDirectory, "doc-images"), name + "-diff");
               Assert.Fail(summary + " Limit " + (MaxChangedFraction * 100).ToString("0.0") + " %. Diff: " + diffPath + ". After an intended change, set "
                  + UpdateVariable + "=1 once and commit the new images.");
            }
         });
      }
      private static int CountChanged(BitmapSource expected, BitmapSource actual, out BitmapSource diff)
      {
         int width = Math.Max(expected.PixelWidth, actual.PixelWidth);
         int height = Math.Max(expected.PixelHeight, actual.PixelHeight);
         byte[] a = PageRenderer.Pixels(expected, out int strideA);
         byte[] b = PageRenderer.Pixels(actual, out int strideB);
         int stride = width * 4;
         var output = new byte[stride * height];
         int changed = 0;
         for (int y = 0; y < height; y++)
         {
            for (int x = 0; x < width; x++)
            {
               int o = y * stride + x * 4;
               bool inA = x < expected.PixelWidth && y < expected.PixelHeight;
               bool inB = x < actual.PixelWidth && y < actual.PixelHeight;
               bool different = !inA || !inB;
               if (!different)
               {
                  int ia = y * strideA + x * 4;
                  int ib = y * strideB + x * 4;
                  for (int c = 0; c < 4 && !different; c++)
                  {
                     different = Math.Abs(a[ia + c] - b[ib + c]) > ChannelTolerance;
                  }
                  output[o] = (byte)(b[ib] / 4);
                  output[o + 1] = (byte)(b[ib + 1] / 4);
                  output[o + 2] = (byte)(b[ib + 2] / 4);
               }
               if (different)
               {
                  changed++;
                  output[o] = 0;
                  output[o + 1] = 0;
                  output[o + 2] = 255;
               }
               output[o + 3] = 255;
            }
         }
         var bitmap = BitmapSource.Create(width, height, 96, 96, PixelFormats.Pbgra32, null, output, stride);
         bitmap.Freeze();
         diff = bitmap;
         return changed;
      }
      private static BitmapSource Load(string path)
      {
         using (FileStream stream = File.OpenRead(path))
         {
            BitmapFrame frame = BitmapDecoder.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad).Frames[0];
            var converted = new FormatConvertedBitmap(frame, PixelFormats.Pbgra32, null, 0);
            converted.Freeze();
            return converted;
         }
      }
   }
}
