using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Showcase;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Tests.Visual;
using UrbanUI.WPF.Themes;
using ScrollViewer = System.Windows.Controls.ScrollViewer;
namespace UrbanUI.WPF.Tests.ControlTests
{
   /// <summary>The thin overlay scroll bar: template parts, token sizes and colors, contrast, and where it is applied.</summary>
   [TestClass]
   public class ScrollBarTests
   {
      private const string ViewerTemplateKey = "UrbanUI.WPF.ScrollViewerTemplate";
      private const string VerticalTemplateKey = "UrbanUI.WPF.ScrollBar.VerticalScrollBar";
      private const string HorizontalTemplateKey = "UrbanUI.WPF.ScrollBar.HorizontalScrollBar";
      private const double MinimumContrast = 3.0;
      private static readonly string[] BarParts = { "PART_Track", ScrollBarMotion.TrackBackgroundPart, ScrollBarMotion.DecreaseButtonPart, ScrollBarMotion.IncreaseButtonPart };
      private static readonly string[] Surfaces =
      {
         UrbanResourceKeys.SurfaceWindowColor, UrbanResourceKeys.SurfaceLayerColor, UrbanResourceKeys.SurfaceLayerAltColor,
         UrbanResourceKeys.SurfaceOverlayColor, UrbanResourceKeys.SurfacePaneColor
      };
      private static readonly string[] Thumbs = { UrbanResourceKeys.ScrollBarThumbColor, UrbanResourceKeys.ScrollBarThumbHoverColor, UrbanResourceKeys.ScrollBarThumbPressedColor };
      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }
      private static ScrollViewer CreateViewer()
      {
         var viewer = new ScrollViewer
         {
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = new Border { Width = 600, Height = 600 }
         };
         viewer.SetResourceReference(FrameworkElement.StyleProperty, "UrbanUI.Style.ScrollViewer");
         return viewer;
      }
      private static ScrollBar Bar(System.Windows.Controls.ScrollViewer viewer, Orientation orientation)
      {
         string name = orientation == Orientation.Vertical ? "PART_VerticalScrollBar" : "PART_HorizontalScrollBar";
         return (ScrollBar)viewer.Template.FindName(name, viewer);
      }
      private static double Thickness(FrameworkElement element, Orientation orientation)
      {
         return orientation == Orientation.Vertical ? element.ActualWidth : element.ActualHeight;
      }
      [TestMethod]
      public void TemplatePartsExistInBothOrientationsAndTheBarsLieOverTheContent()
      {
         WpfTestHost.Run(() =>
         {
            ScrollViewer viewer = CreateViewer();
            using (TestWindow.Show(viewer, 200, 120))
            {
               Assert.IsNotNull(viewer.Template.FindName("PART_ScrollContentPresenter", viewer));
               Assert.AreEqual(200, viewer.ViewportWidth, 0.01, "the vertical bar must not take a column of its own");
               Assert.AreEqual(120, viewer.ViewportHeight, 0.01, "the horizontal bar must not take a row of its own");
               foreach (Orientation orientation in new[] { Orientation.Vertical, Orientation.Horizontal })
               {
                  ScrollBar bar = Bar(viewer, orientation);
                  Assert.AreEqual(Visibility.Visible, bar.Visibility, orientation.ToString());
                  Assert.IsTrue(ScrollBarMotion.GetIsEnabled(bar), orientation + " bar has no motion");
                  foreach (string part in BarParts)
                  {
                     Assert.IsNotNull(bar.Template.FindName(part, bar), orientation + " bar misses " + part);
                  }
                  Assert.IsNotNull(bar.Track.Thumb, orientation + " bar has no thumb");
                  Assert.AreEqual(12, Thickness(bar, orientation), 0.01, orientation + " bar size");
                  Assert.AreEqual(3, Thickness(bar.Track.Thumb, orientation), 0.01, orientation + " thumb at rest");
               }
            }
         });
      }
      [TestMethod]
      public void BarExpandsAndCollapsesToTheTokenSizes()
      {
         WpfTestHost.Run(() =>
         {
            ScrollViewer viewer = CreateViewer();
            using (TestWindow.Show(viewer, 200, 120))
            {
               foreach (Orientation orientation in new[] { Orientation.Vertical, Orientation.Horizontal })
               {
                  ScrollBar bar = Bar(viewer, orientation);
                  ScrollBarMotion.SetExpanded(bar, true);
                  viewer.UpdateLayout();
                  Assert.AreEqual(6, Thickness(bar.Track.Thumb, orientation), 0.01, orientation + " expanded thumb");
                  foreach (string part in new[] { ScrollBarMotion.TrackBackgroundPart, ScrollBarMotion.DecreaseButtonPart, ScrollBarMotion.IncreaseButtonPart })
                  {
                     Assert.AreEqual(1.0, ((UIElement)bar.Template.FindName(part, bar)).Opacity, 0.001, orientation + " " + part + " expanded");
                  }
                  ScrollBarMotion.SetExpanded(bar, false);
                  viewer.UpdateLayout();
                  Assert.AreEqual(3, Thickness(bar.Track.Thumb, orientation), 0.01, orientation + " collapsed thumb");
                  Assert.AreEqual(0.0, ((UIElement)bar.Template.FindName(ScrollBarMotion.TrackBackgroundPart, bar)).Opacity, 0.001, orientation + " collapsed track");
               }
            }
         });
      }
      [TestMethod]
      public void ColorsComeFromTheTokensInEveryTheme()
      {
         WpfTestHost.Run(() =>
         {
            foreach (UrbanThemeMode mode in new[] { UrbanThemeMode.Dark, UrbanThemeMode.Light, UrbanThemeMode.HighContrast })
            {
               ThemeManager.ApplyTheme(mode, ThemeTestSupport.DefaultAccent);
               ScrollViewer viewer = CreateViewer();
               using (TestWindow.Show(viewer, 200, 120))
               {
                  ScrollBar bar = Bar(viewer, Orientation.Vertical);
                  var thumb = (Color)Application.Current.FindResource(UrbanResourceKeys.ScrollBarThumbColor);
                  var track = (Color)Application.Current.FindResource(UrbanResourceKeys.ScrollBarTrackColor);
                  Assert.AreEqual(thumb, ((SolidColorBrush)bar.Foreground).Color, mode + " thumb");
                  Assert.AreEqual(track, ((SolidColorBrush)bar.Background).Color, mode + " track");
                  Assert.AreEqual(thumb, ((SolidColorBrush)bar.Track.Thumb.Background).Color, mode + " thumb fill");
               }
            }
         });
      }
      [TestMethod]
      public void ThumbReachesThreeToOneOnTheTrackAndEverySurface()
      {
         WpfTestHost.Run(() =>
         {
            foreach (string palette in ThemeTestSupport.Palettes)
            {
               ResourceDictionary dictionary = ThemeTestSupport.LoadPalette(palette);
               Color track = ThemeTestSupport.GetColor(dictionary, UrbanResourceKeys.ScrollBarTrackColor);
               foreach (string surfaceKey in Surfaces)
               {
                  Color surface = ThemeTestSupport.GetColor(dictionary, surfaceKey);
                  Color expandedTrack = Over(track, surface);
                  foreach (string thumbKey in Thumbs)
                  {
                     Color thumb = ThemeTestSupport.GetColor(dictionary, thumbKey);
                     AssertContrast(thumb, surface, palette + " " + thumbKey + " on " + surfaceKey);
                     AssertContrast(thumb, expandedTrack, palette + " " + thumbKey + " on the track over " + surfaceKey);
                  }
               }
            }
         });
      }
      [TestMethod]
      public void LegacyScrollViewerUsesTheTokensUnlessScrollBrushIsSet()
      {
         WpfTestHost.Run(() =>
         {
            var viewer = new UrbanUI.WPF.Controls.ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Visible, Content = new Border { Height = 600 } };
            using (TestWindow.Show(viewer, 200, 120))
            {
               ScrollBar bar = Bar(viewer, Orientation.Vertical);
               var token = (Color)Application.Current.FindResource(UrbanResourceKeys.ScrollBarThumbColor);
               Assert.IsNull(viewer.ScrollBrush);
               Assert.AreEqual(token, ((SolidColorBrush)bar.Foreground).Color);
               var custom = new SolidColorBrush(Color.FromRgb(0x33, 0x66, 0x99));
               viewer.ScrollBrush = custom;
               Assert.AreSame(custom, bar.Foreground);
               viewer.ScrollBrush = null;
               Assert.AreEqual(token, ((SolidColorBrush)bar.Foreground).Color);
               Assert.AreSame(Application.Current.FindResource(VerticalTemplateKey), bar.Template);
            }
         });
      }
      [TestMethod]
      public void UrbanWindowOptsItsContentIn()
      {
         WpfTestHost.Run(() =>
         {
            var viewer = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = new Border { Height = 900 } };
            var window = new UrbanWindow { Width = 320, Height = 240, Content = viewer };
            try
            {
               TestWindow.ShowWindow(window);
               viewer.ApplyTemplate();
               Assert.IsNotNull(window.ScrollBarStyles, "the scroll bar styles are not merged");
               Assert.AreSame(Application.Current.FindResource(ViewerTemplateKey), viewer.Template);
               window.UseModernScrollBars = false;
               Assert.IsNull(window.ScrollBarStyles);
               Assert.AreNotSame(Application.Current.FindResource(ViewerTemplateKey), viewer.Template);
               window.UseModernScrollBars = true;
               Assert.AreSame(Application.Current.FindResource(ViewerTemplateKey), viewer.Template);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [DataTestMethod]
      [DynamicData(nameof(PageRows))]
      public void ShowcasePageUsesTheUrbanScrollBars(string id)
      {
         WpfTestHost.Run(() =>
         {
            ThemeScope.Apply(UrbanThemeMode.Dark, ThemeTestSupport.DefaultAccent, () =>
            {
               Border host = ThemeScope.CreateHost(ShowcaseTestSupport.CreatePage(id));
               using (PageRenderer.Host(host, 1024, 640))
               {
                  object viewerTemplate = Application.Current.FindResource(ViewerTemplateKey);
                  object vertical = Application.Current.FindResource(VerticalTemplateKey);
                  object horizontal = Application.Current.FindResource(HorizontalTemplateKey);
                  int viewers = 0;
                  foreach (DependencyObject node in Descendants(host))
                  {
                     if (node is System.Windows.Controls.ScrollViewer viewer)
                     {
                        viewers++;
                        Assert.AreSame(viewerTemplate, viewer.Template, id + ": a ScrollViewer keeps the default template (" + Describe(viewer) + ")");
                     }
                     else if (node is ScrollBar bar)
                     {
                        object expected = bar.Orientation == Orientation.Vertical ? vertical : horizontal;
                        Assert.AreSame(expected, bar.Template, id + ": a ScrollBar keeps the default template (" + Describe(bar) + ")");
                        if (bar.IsVisible)
                        {
                           foreach (string part in BarParts)
                           {
                              Assert.IsNotNull(bar.Template.FindName(part, bar), id + ": a shown scroll bar misses " + part);
                           }
                        }
                     }
                  }
                  Assert.IsTrue(viewers > 0, id + ": no ScrollViewer found");
               }
            });
         });
      }
      private static IEnumerable<object[]> PageRows => ShowcaseTestSupport.Entries;
      private static IEnumerable<DependencyObject> Descendants(DependencyObject root)
      {
         int count = VisualTreeHelper.GetChildrenCount(root);
         for (int i = 0; i < count; i++)
         {
            DependencyObject child = VisualTreeHelper.GetChild(root, i);
            yield return child;
            foreach (DependencyObject descendant in Descendants(child))
            {
               yield return descendant;
            }
         }
      }
      private static string Describe(FrameworkElement element)
      {
         var parts = new List<string>();
         for (DependencyObject d = element; d != null && parts.Count < 6; d = VisualTreeHelper.GetParent(d))
         {
            parts.Insert(0, d.GetType().Name + (d is FrameworkElement fe && !string.IsNullOrEmpty(fe.Name) ? "[" + fe.Name + "]" : string.Empty));
         }
         return string.Join("/", parts);
      }
      private static Color Over(Color top, Color bottom)
      {
         double a = top.A / 255.0;
         return Color.FromRgb(
            (byte)System.Math.Round(top.R * a + bottom.R * (1 - a)),
            (byte)System.Math.Round(top.G * a + bottom.G * (1 - a)),
            (byte)System.Math.Round(top.B * a + bottom.B * (1 - a)));
      }
      private static void AssertContrast(Color a, Color b, string what)
      {
         double ratio = ColorMath.ContrastRatio(a, b);
         Assert.IsTrue(ratio >= MinimumContrast, what + " has contrast " + ratio.ToString("F2") + ", needs " + MinimumContrast.ToString("F1"));
      }
   }
}
