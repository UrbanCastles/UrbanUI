using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Showcase;
using UrbanUI.Showcase.Pages;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Tests.Visual;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Docs
{
   /// <summary>
   /// Renders the showcase window on a page, in Dark and Light, for the README: the real <c>MainWindow</c> shown by the headed test
   /// host and drawn with RenderTargetBitmap over a stand-in wallpaper, because a render cannot see what Windows composes behind a
   /// glass window. The images are illustrative for the glass. Compared with <c>docs\images\readme-&lt;page&gt;-&lt;theme&gt;.png</c>;
   /// regenerate with <c>URBANUI_UPDATE_DOC_IMAGES=1</c> and <c>--filter TestCategory=ReadmeImages</c>.
   /// </summary>
   [TestClass]
   [TestCategory("Docs")]
   [TestCategory("ReadmeImages")]
   public class ReadmeImageTests
   {
      private const double Width = 1200;
      private const double Height = 750;
      private const double HeroDpi = 144;
      private const double PageDpi = 96;
      private const string HeroPage = "home";
      private static readonly string[] Pages = { HeroPage, "glass-studio", "liquid-glass", "inputs", "navigation", "feedback", "overlays", "settings", "window-styles" };
      private GlassReaders _readers;
      public TestContext TestContext { get; set; }
      private static IEnumerable<object[]> PageRows
      {
         get
         {
            foreach (string page in Pages)
            {
               yield return new object[] { page, UrbanThemeMode.Dark };
               yield return new object[] { page, UrbanThemeMode.Light };
            }
         }
      }
      [TestInitialize]
      public void Initialize()
      {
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
      public void ShowcasePageMatchesItsImage(string page, UrbanThemeMode mode)
      {
         if (TestWindow.IsHeadless)
         {
            Assert.Inconclusive("README images need a shown window; they are skipped with " + TestWindow.HeadlessVariable + "=1.");
         }
         DocImageSupport.Compare(TestContext, "readme-" + page + "-" + DocImageSupport.Suffix(mode), () =>
         {
            BitmapSource bitmap = null;
            ThemeScope.Apply(mode, ThemeTestSupport.DefaultAccent, () =>
            {
               ThemeManager.SyncLegacyControls = true;
               var window = new MainWindow { Width = Width, Height = Height };
               try
               {
                  DocImageSupport.UseFixedBackdropEnvironment(window);
                  window.NavigateTo(page);
                  TestWindow.ShowWindow(window);
                  TestWindow.Pump();
                  bitmap = PageRenderer.Snapshot(window, Wallpaper(mode), page == HeroPage ? HeroDpi : PageDpi);
               }
               finally
               {
                  WpfTestHost.CloseWindow(window);
                  ThemeManager.SyncLegacyControls = false;
               }
            });
            return bitmap;
         });
      }
      [TestMethod]
      public void GlassSampleMatchesItsImage()
      {
         if (TestWindow.IsHeadless)
         {
            Assert.Inconclusive("README images need a shown window; they are skipped with " + TestWindow.HeadlessVariable + "=1.");
         }
         DocImageSupport.Compare(TestContext, "readme-glass-sample", () =>
         {
            BitmapSource bitmap = null;
            ThemeScope.Apply(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent, () =>
            {
               var window = new GlassSampleWindow { Width = Width, Height = Height };
               try
               {
                  DocImageSupport.UseFixedBackdropEnvironment(window);
                  TestWindow.ShowWindow(window);
                  TestWindow.Pump();
                  bitmap = PageRenderer.Snapshot(window, Wallpaper(UrbanThemeMode.Dark), PageDpi);
               }
               finally
               {
                  WpfTestHost.CloseWindow(window);
               }
            });
            return bitmap;
         });
      }
      [TestMethod]
      public void TabbedSampleMatchesItsImage()
      {
         CompareSampleWindow("readme-tabbed-sample", () => new TabbedSampleWindow { Width = Width, Height = Height });
      }
      [TestMethod]
      public void ImmersiveSampleMatchesItsImage()
      {
         CompareSampleWindow("readme-immersive-sample", () => new ImmersiveSampleWindow { Width = Width, Height = Height });
      }
      /// <summary>Renders a sample window in the Dark theme with the showcase tokens over the stand-in wallpaper.</summary>
      private void CompareSampleWindow(string name, System.Func<UrbanUI.WPF.Controls.UrbanWindow> create)
      {
         if (TestWindow.IsHeadless)
         {
            Assert.Inconclusive("README images need a shown window; they are skipped with " + TestWindow.HeadlessVariable + "=1.");
         }
         DocImageSupport.Compare(TestContext, name, () =>
         {
            BitmapSource bitmap = null;
            ThemeScope.Apply(UrbanThemeMode.Dark, ThemeTestSupport.DefaultAccent, () =>
            {
               var tokens = new ResourceDictionary { Source = new System.Uri("pack://application:,,,/UrbanUI.Showcase;component/Themes/ShowcaseDark.xaml", System.UriKind.Absolute) };
               Application.Current.Resources.MergedDictionaries.Add(tokens);
               UrbanUI.WPF.Controls.UrbanWindow window = null;
               try
               {
                  window = create();
                  DocImageSupport.UseFixedBackdropEnvironment(window);
                  TestWindow.ShowWindow(window);
                  TestWindow.Pump();
                  bitmap = PageRenderer.Snapshot(window, Wallpaper(UrbanThemeMode.Dark), PageDpi);
               }
               finally
               {
                  WpfTestHost.CloseWindow(window);
                  Application.Current.Resources.MergedDictionaries.Remove(tokens);
               }
            });
            return bitmap;
         });
      }
      /// <summary>A soft stand-in for a desktop wallpaper, so the see-through window material reads as glass in a render.</summary>
      private static Brush Wallpaper(UrbanThemeMode mode)
      {
         bool dark = mode == UrbanThemeMode.Dark;
         var background = new LinearGradientBrush(
            dark ? Color.FromRgb(0x14, 0x1E, 0x3C) : Color.FromRgb(0xCF, 0xDD, 0xF2),
            dark ? Color.FromRgb(0x3A, 0x1D, 0x4A) : Color.FromRgb(0xF4, 0xDD, 0xE4),
            new Point(0, 0), new Point(1, 1));
         var glow = new RadialGradientBrush(
            dark ? Color.FromArgb(0x99, 0x1A, 0xA8, 0x4E) : Color.FromArgb(0x80, 0x9F, 0xE0, 0xB8),
            Color.FromArgb(0x00, 0x00, 0x00, 0x00));
         // The clip keeps the drawing to the unit square, so the glow cannot stretch the background away from the edges.
         var group = new DrawingGroup { ClipGeometry = new RectangleGeometry(new Rect(0, 0, 1, 1)) };
         group.Children.Add(new GeometryDrawing(background, null, new RectangleGeometry(new Rect(0, 0, 1, 1))));
         group.Children.Add(new GeometryDrawing(glow, null, new EllipseGeometry(new Point(0.78, 0.25), 0.45, 0.55)));
         var brush = new DrawingBrush(group) { Stretch = Stretch.Fill };
         brush.Freeze();
         return brush;
      }
   }
}
