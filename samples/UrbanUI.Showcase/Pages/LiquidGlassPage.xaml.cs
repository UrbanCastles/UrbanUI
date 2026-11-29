using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Themes;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>A draggable refraction lens, a glass dock, a property playground and a glass header over a scrolling feed.</summary>
   public partial class LiquidGlassPage : UserControl
   {
      private const double KeyStep = 8;
      private const int FeedCount = 24;
      private const byte SwatchAlpha = 0xA6;
      private static readonly Color[] TintSwatches =
      {
         Color.FromRgb(0x20, 0x20, 0x20), Color.FromRgb(0x0B, 0x1A, 0x2E), Color.FromRgb(0xF3, 0xF3, 0xF3),
         Color.FromRgb(0x0B, 0x3D, 0x5C), Color.FromRgb(0x3B, 0x1F, 0x4A), Color.FromRgb(0x4A, 0x1F, 0x14)
      };
      private static readonly Color[] FeedHues =
      {
         Color.FromRgb(0x00, 0x78, 0xD4), Color.FromRgb(0x6B, 0x69, 0xD6), Color.FromRgb(0xC2, 0x39, 0xB3),
         Color.FromRgb(0xF7, 0x63, 0x0C), Color.FromRgb(0x00, 0x99, 0xBC), Color.FromRgb(0xFF, 0xB9, 0x00)
      };
      private static readonly string[] FeedTitles =
      {
         "Harbor lights", "Night market", "Glass tower", "Rooftop garden", "Tram line 7", "River walk",
         "Old station", "Sky bridge", "Neon alley", "Morning ferry", "Clock square", "Hill district"
      };
      private Point _dragOffset;
      private bool _dragging;
      /// <summary>Creates the page.</summary>
      public LiquidGlassPage()
      {
         InitializeComponent();
         RenderTier.Text = "Render tier " + (RenderCapability.Tier >> 16) + ". Tier 2 draws the glass on the GPU.";
         var swatches = new List<Color>(TintSwatches) { ThemeManager.Accent };
         TintPicker.Swatches = swatches;
         TintPicker.SelectedColor = swatches[0];
         BuildFeed();
         Lens.MouseLeftButtonDown += OnLensMouseDown;
         Lens.MouseMove += OnLensMouseMove;
         Lens.MouseLeftButtonUp += OnLensMouseUp;
         Lens.LostMouseCapture += OnLensLostMouseCapture;
         Lens.KeyDown += OnLensKeyDown;
         CornerSlider.ValueChanged += OnCornerChanged;
         ThemeTint.Click += OnTintSourceChanged;
         TintPicker.SelectedColorChanged += OnTintSourceChanged;
      }
      /// <summary>Moves the lens by the offset, kept inside the stage.</summary>
      internal void MoveLensBy(double dx, double dy)
      {
         MoveLensTo(Position(Canvas.GetLeft(Lens)) + dx, Position(Canvas.GetTop(Lens)) + dy);
      }
      private void MoveLensTo(double x, double y)
      {
         double width = Lens.ActualWidth > 0 ? Lens.ActualWidth : Lens.Width;
         double height = Lens.ActualHeight > 0 ? Lens.ActualHeight : Lens.Height;
         double maxX = Math.Max(0, LensLayer.ActualWidth - width);
         double maxY = Math.Max(0, LensLayer.ActualHeight - height);
         Canvas.SetLeft(Lens, Math.Max(0, Math.Min(x, maxX)));
         Canvas.SetTop(Lens, Math.Max(0, Math.Min(y, maxY)));
      }
      private static double Position(double value)
      {
         return double.IsNaN(value) ? 0 : value;
      }
      private void OnLensMouseDown(object sender, MouseButtonEventArgs e)
      {
         _dragOffset = e.GetPosition(Lens);
         Lens.Focus();
         if (Lens.CaptureMouse())
         {
            _dragging = true;
            e.Handled = true;
         }
      }
      private void OnLensMouseMove(object sender, MouseEventArgs e)
      {
         if (!_dragging)
         {
            return;
         }
         Point position = e.GetPosition(LensLayer);
         MoveLensTo(position.X - _dragOffset.X, position.Y - _dragOffset.Y);
      }
      private void OnLensMouseUp(object sender, MouseButtonEventArgs e)
      {
         if (_dragging)
         {
            Lens.ReleaseMouseCapture();
            e.Handled = true;
         }
      }
      private void OnLensLostMouseCapture(object sender, MouseEventArgs e)
      {
         _dragging = false;
      }
      private void OnLensKeyDown(object sender, KeyEventArgs e)
      {
         switch (e.Key)
         {
            case Key.Left:
               MoveLensBy(-KeyStep, 0);
               break;
            case Key.Right:
               MoveLensBy(KeyStep, 0);
               break;
            case Key.Up:
               MoveLensBy(0, -KeyStep);
               break;
            case Key.Down:
               MoveLensBy(0, KeyStep);
               break;
            default:
               return;
         }
         e.Handled = true;
      }
      private void OnCornerChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
      {
         Lens.CornerRadius = new CornerRadius(Math.Round(e.NewValue));
      }
      private void OnTintSourceChanged(object sender, EventArgs e)
      {
         bool theme = ThemeTint.IsChecked == true;
         TintPicker.IsEnabled = !theme;
         if (theme)
         {
            Lens.ClearValue(LiquidGlass.TintProperty);
            return;
         }
         Color color = TintPicker.SelectedColor;
         var brush = new SolidColorBrush(Color.FromArgb(SwatchAlpha, color.R, color.G, color.B));
         brush.Freeze();
         Lens.Tint = brush;
      }
      private void BuildFeed()
      {
         bool plain = ThemeManager.ActualMode == UrbanThemeMode.HighContrast;
         Color accent = ThemeManager.Accent;
         for (int i = 0; i < FeedCount; i++)
         {
            var thumbnail = new Border { Height = 72, CornerRadius = new CornerRadius(6) };
            if (plain)
            {
               thumbnail.SetResourceReference(Border.BackgroundProperty, UrbanResourceKeys.SurfaceLayerAltBrush);
            }
            else
            {
               var gradient = new LinearGradientBrush(accent, FeedHues[i % FeedHues.Length], 25 + (i % 4) * 30);
               gradient.Freeze();
               thumbnail.Background = gradient;
            }
            var title = new TextBlock { Text = FeedTitles[i % FeedTitles.Length], Margin = new Thickness(0, 10, 0, 0) };
            title.SetResourceReference(StyleProperty, UrbanResourceKeys.TextBodyStrong);
            var subtitle = new TextBlock { Text = "District " + (i % 6 + 1) + ", " + (2 + i % 5) + " min read", Margin = new Thickness(0, 2, 0, 0) };
            subtitle.SetResourceReference(StyleProperty, UrbanResourceKeys.TextCaption);
            subtitle.SetResourceReference(TextBlock.ForegroundProperty, UrbanResourceKeys.TextSecondaryBrush);
            var content = new StackPanel();
            content.Children.Add(thumbnail);
            content.Children.Add(title);
            content.Children.Add(subtitle);
            var card = new Border
            {
               Width = 220,
               Margin = new Thickness(0, 0, 12, 12),
               Padding = new Thickness(10),
               BorderThickness = new Thickness(1),
               CornerRadius = new CornerRadius(8),
               Child = content
            };
            card.SetResourceReference(Border.BackgroundProperty, UrbanResourceKeys.SurfaceLayerBrush);
            card.SetResourceReference(Border.BorderBrushProperty, UrbanResourceKeys.DividerBrush);
            FeedPanel.Children.Add(card);
         }
      }
   }
}
