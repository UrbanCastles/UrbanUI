using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Showcase;
using UrbanUI.WPF.Tests.Snapshots;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Visual
{
   /// <summary>
   /// Compares a curated set of renders with the PNGs committed under <c>Visual\Baselines</c>. A pixel counts as changed when
   /// one of its channels differs by more than <see cref="ChannelTolerance"/>, and a render fails when more than
   /// <see cref="MaxChangedFraction"/> of its pixels changed. On failure a diff image goes to the test results folder.
   /// Set <c>URBANUI_UPDATE_BASELINES=1</c> to write the baselines instead; those runs report Inconclusive.
   /// </summary>
   [TestClass]
   [TestCategory("VisualAudit")]
   public class GoldenImageTests
   {
      internal const string UpdateVariable = "URBANUI_UPDATE_BASELINES";
      private const double Width = 1024;
      private const double Dpi = 96;
      private const int ChannelTolerance = 24;
      private const double MaxChangedFraction = 0.005;
      private static readonly string[] Pages = { "home", "glass-studio", "liquid-glass", "actions", "inputs", "navigation", "feedback", "surfaces" };
      private GlassReaders _readers;
      public TestContext TestContext { get; set; }
      private static IEnumerable<object[]> PageRows
      {
         get
         {
            foreach (string id in Pages)
            {
               yield return new object[] { id, UrbanThemeMode.Dark };
               yield return new object[] { id, UrbanThemeMode.Light };
            }
         }
      }
      private static IEnumerable<object[]> GalleryRows
      {
         get
         {
            yield return new object[] { UrbanThemeMode.Dark };
            yield return new object[] { UrbanThemeMode.Light };
            yield return new object[] { UrbanThemeMode.HighContrast };
         }
      }
      [TestInitialize]
      public void Initialize()
      {
         // Glass renders must not depend on the transparency and high contrast settings of the machine.
         WpfTestHost.Run(() => _readers = GlassReaders.Force());
      }
      [TestCleanup]
      public void Cleanup()
      {
         WpfTestHost.Run(() => _readers.Restore());
         ThemeTestSupport.Reset();
      }
      [DataTestMethod]
      [DynamicData(nameof(PageRows))]
      public void PageMatchesBaseline(string id, UrbanThemeMode mode)
      {
         Compare(id + "-" + Name(mode), () =>
         {
            BitmapSource bitmap = null;
            ThemeScope.Apply(mode, ThemeTestSupport.DefaultAccent, () =>
            {
               Border host = ThemeScope.CreateHost(ShowcaseTestSupport.CreatePage(id));
               using (PageRenderer.Host(host, Width))
               {
                  bitmap = PageRenderer.Snapshot(host, null, Dpi);
               }
            });
            return bitmap;
         });
      }
      [DataTestMethod]
      [DynamicData(nameof(GalleryRows))]
      public void GalleryMatchesBaseline(UrbanThemeMode mode)
      {
         Compare("gallery-" + Name(mode), () =>
         {
            ThemeManager.ApplyTheme(mode, ThemeTestSupport.DefaultAccent);
            FrameworkElement gallery = SnapshotTests.BuildGallery();
            using (PageRenderer.Host(gallery, Width))
            {
               return PageRenderer.Snapshot(gallery, null, Dpi);
            }
         });
      }
      private void Compare(string name, Func<BitmapSource> render)
      {
         WpfTestHost.Run(() =>
         {
            BitmapSource actual = render();
            string baselinePath = Path.Combine(BaselineFolder(), name + ".png");
            if (Environment.GetEnvironmentVariable(UpdateVariable) == "1")
            {
               PageRenderer.SavePng(actual, BaselineFolder(), name);
               Assert.Inconclusive("Baseline written: " + baselinePath);
            }
            if (!File.Exists(baselinePath))
            {
               Assert.Fail("No baseline " + baselinePath + ". Set " + UpdateVariable + "=1 to create it.");
            }
            BitmapSource expected = Load(baselinePath);
            int changed = CountChanged(expected, actual, out BitmapSource diff);
            long total = (long)Math.Max(expected.PixelWidth, actual.PixelWidth) * Math.Max(expected.PixelHeight, actual.PixelHeight);
            double fraction = (double)changed / total;
            string summary = name + ": " + changed + " of " + total + " pixels changed (" + (fraction * 100).ToString("0.000") + " %), baseline "
               + expected.PixelWidth + "x" + expected.PixelHeight + ", render " + actual.PixelWidth + "x" + actual.PixelHeight + ".";
            TestContext.WriteLine(summary);
            if (fraction > MaxChangedFraction)
            {
               string diffPath = PageRenderer.SavePng(diff, Path.Combine(TestContext.TestResultsDirectory, "golden"), name + "-diff");
               Assert.Fail(summary + " Limit " + (MaxChangedFraction * 100).ToString("0.0") + " %. Diff: " + diffPath);
            }
         });
      }
      /// <summary>Counts the changed pixels and builds a diff image: the render dimmed, changed pixels in red.</summary>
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
         var bitmap = BitmapSource.Create(width, height, Dpi, Dpi, PixelFormats.Pbgra32, null, output, stride);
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
      private static string Name(UrbanThemeMode mode)
      {
         return mode.ToString().ToLowerInvariant();
      }
      private static string BaselineFolder([CallerFilePath] string sourceFile = "")
      {
         return Path.Combine(Path.GetDirectoryName(sourceFile), "Baselines");
      }
   }
}
