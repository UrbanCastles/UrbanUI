using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Showcase;
using UrbanUI.Showcase.Pages;
using UrbanUI.Weather.Models;
using UrbanUI.Weather.Services;
using UrbanUI.Weather.ViewModels;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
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
      [TestMethod]
      public void WeatherDarkMatchesItsImage()
      {
         if (TestWindow.IsHeadless)
         {
            Assert.Inconclusive("README images need a shown window; they are skipped with " + TestWindow.HeadlessVariable + "=1.");
         }
         CompareWeatherWindow("readme-weather-dark", UrbanThemeMode.Glass, Color.FromRgb(0xFF, 0xFF, 0xFF));
      }

      [TestMethod]
      public void WeatherLightMatchesItsImage()
      {
         if (TestWindow.IsHeadless)
         {
            Assert.Inconclusive("README images need a shown window; they are skipped with " + TestWindow.HeadlessVariable + "=1.");
         }
         CompareWeatherWindow("readme-weather-light", UrbanThemeMode.Light, Color.FromRgb(0x1F, 0x1F, 0x1F));
      }

      /// <summary>Renders the Weather sample window with injected fixture data using the real MainWindow.</summary>
      private void CompareWeatherWindow(string name, UrbanThemeMode mode, Color accent)
      {
         const double WeatherWidth = 1100;
         const double WeatherHeight = 720;
         const double WeatherDpi = 96;
         var loadTimeout = TimeSpan.FromSeconds(20);

         DocImageSupport.Compare(TestContext, name, () =>
         {
            BitmapSource bitmap = null;
            ThemeScope.Apply(mode, accent, () =>
            {
               // Add the Weather app's resources (converters and control styles like HourlyStrip)
               if (Application.Current?.Resources["BoolToVisibilityConverter"] == null)
               {
                  Application.Current.Resources.Add("BoolToVisibilityConverter", new BooleanToVisibilityConverter());
               }
               var weatherResources = new ResourceDictionary { Source = new Uri("pack://application:,,,/UrbanUI.Weather;component/Themes/WeatherResources.xaml", UriKind.Absolute) };
               Application.Current.Resources.MergedDictionaries.Add(weatherResources);

               ResourceDictionary resourcesToRemove = weatherResources;

               // Create services with mock HTTP that returns fixture data
               var tempDir = Path.Combine(Path.GetTempPath(), "UrbanUI.Weather.Tests", Guid.NewGuid().ToString());
               Directory.CreateDirectory(tempDir);
               var mockCache = new TempFolderCacheService(tempDir);
               // Map the theme mode to the settings string so ApplyThemeFromSettings matches
               var settingsTheme = mode == UrbanThemeMode.Light ? "Light" : "Dark";
               var mockSettings = new TempFolderSettingsService(tempDir, settingsTheme);
               var fixtureHandler = new FixtureHttpMessageHandler();
               var httpClient = new HttpClient(fixtureHandler) { BaseAddress = new Uri("https://api.open-meteo.com/") };
               httpClient.DefaultRequestHeaders.Add("User-Agent", "UrbanUI.Weather/1.0 (Educational sample app)");
               var fixtureClient = new OpenMeteoClient(mockCache, httpClient);

               // Fixed clock at 2pm for daytime sky
               Func<DateTime> fixedClock = () => new DateTime(2024, 1, 15, 14, 0, 0);

               // Create the real MainWindow with injected services
               var window = new UrbanUI.Weather.MainWindow(fixtureClient, mockCache, mockSettings, fixedClock);
               window.Width = WeatherWidth;
               window.Height = WeatherHeight;

               try
               {
                  DocImageSupport.UseFixedBackdropEnvironment(window);
                  
                  // Turn off animations for deterministic rendering
                  window.SkyBackgroundControl.AnimationsEnabled = false;

                  TestWindow.ShowWindow(window);

                  // Pump the dispatcher until the view model finishes loading or timeout
                  bool loaded = PumpUntilLoaded(window.WeatherViewModel, loadTimeout);
                  if (!loaded)
                  {
                     Assert.Fail("Weather data did not load within " + loadTimeout.TotalSeconds + " seconds.");
                  }

                  // Extra layout passes to ensure all controls are rendered
                  window.UpdateLayout();
                  TestWindow.Pump();
                  window.UpdateLayout();
                  TestWindow.Pump();

                  bitmap = PageRenderer.Snapshot(window, Wallpaper(mode == UrbanThemeMode.Light ? UrbanThemeMode.Light : UrbanThemeMode.Dark), WeatherDpi);
               }
               finally
               {
                  WpfTestHost.CloseWindow(window);
                  Application.Current.Resources.MergedDictionaries.Remove(resourcesToRemove);
                  try { Directory.Delete(tempDir, true); } catch { }
               }
            });
            return bitmap;
         });
      }

      /// <summary>Pumps the dispatcher until the view model reports loaded (IsLoading == false and data present), or timeout.</summary>
      private static bool PumpUntilLoaded(WeatherViewModel viewModel, TimeSpan timeout)
      {
         var frame = new System.Windows.Threading.DispatcherFrame();
         bool completed = false;
         var timer = new System.Windows.Threading.DispatcherTimer
         {
            Interval = TimeSpan.FromMilliseconds(50)
         };
         var stopwatch = System.Diagnostics.Stopwatch.StartNew();

         timer.Tick += (s, e) =>
         {
            // Check if loaded (not loading and has data)
            if (!viewModel.IsLoading && viewModel.HourlyForecast.Count > 0)
            {
               completed = true;
               timer.Stop();
               frame.Continue = false;
            }
            else if (stopwatch.Elapsed > timeout)
            {
               timer.Stop();
               frame.Continue = false;
            }
         };

         timer.Start();
         System.Windows.Threading.Dispatcher.PushFrame(frame);
         return completed;
      }

      /// <summary>Finds a child element by name in the visual tree.</summary>
      private static T FindChild<T>(DependencyObject parent, string name) where T : FrameworkElement
      {
         if (parent == null) return null;
         int count = VisualTreeHelper.GetChildrenCount(parent);
         for (int i = 0; i < count; i++)
         {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T element && element.Name == name)
               return element;
            var result = FindChild<T>(child, name);
            if (result != null)
               return result;
         }
         return null;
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

   /// <summary>Returns fixture data as a mock settings service for Weather tests, using a temp folder.</summary>
   internal class TempFolderSettingsService : SettingsService
   {
      private readonly string _settingsPath;
      private WeatherSettings _settings;

      public TempFolderSettingsService(string tempDir, string themeMode = "Auto")
      {
         _settingsPath = Path.Combine(tempDir, "settings.json");
         _settings = new WeatherSettings
         {
            LastCity = new CityInfo { Name = "Manila", Latitude = 14.5995, Longitude = 120.9842, Country = "Philippines", Admin1 = "Metro Manila" },
            TemperatureUnit = "Celsius",
            TimeFormat = "24h",
            ThemeMode = themeMode
         };
         _settings.SavedCities.Add(_settings.LastCity);
      }

      public override WeatherSettings Load() => _settings;
      public override void Save(WeatherSettings settings) => _settings = settings;
   }

   /// <summary>Cache service that uses a temp folder instead of the user's %LOCALAPPDATA%.</summary>
   internal class TempFolderCacheService : CacheService
   {
      public TempFolderCacheService(string tempDir)
      {
         // CacheService will use temporary in-memory cache; we just need an instance
      }

      public override WeatherData GetWeatherData(string key) => null;
      public override void SetWeatherData(string key, WeatherData data) { }
      public override AirQualityData GetAirQualityData(string key) => null;
      public override void SetAirQualityData(string key, AirQualityData data) { }
   }

   /// <summary>HTTP message handler that returns fixture JSON by URL pattern.</summary>
   internal class FixtureHttpMessageHandler : HttpMessageHandler
   {
      private readonly string _forecastJson;
      private readonly string _airQualityJson;
      private readonly string _geocodingJson;

      public FixtureHttpMessageHandler()
      {
         _forecastJson = LoadFixture("forecast_response.json");
         _airQualityJson = LoadFixture("airquality_response.json");
         _geocodingJson = LoadFixture("geocoding_response.json");
      }

      private static string LoadFixture(string filename)
      {
         var assembly = Assembly.GetExecutingAssembly();
         var location = Path.GetDirectoryName(assembly.Location)!;
         var testsRoot = Path.GetFullPath(Path.Combine(location, "..", "..", ".."));
         var path = Path.Combine(testsRoot, "Weather", "Fixtures", filename);
         return File.ReadAllText(path);
      }

      protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
      {
         string json;
         var url = request.RequestUri?.ToString() ?? "";

         if (url.Contains("air-quality"))
            json = _airQualityJson;
         else if (url.Contains("geocoding") || url.Contains("search"))
            json = _geocodingJson;
         else
            json = _forecastJson;

         return Task.FromResult(new HttpResponseMessage
         {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
         });
      }
   }
}
