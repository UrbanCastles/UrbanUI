#nullable disable
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace UrbanUI.Weather.Controls
{
   /// <summary>A semicircular path showing sunrise/sunset with current sun position.</summary>
   [TemplatePart(Name = PartCanvas, Type = typeof(Canvas))]
   [TemplatePart(Name = PartArc, Type = typeof(Path))]
   [TemplatePart(Name = PartSun, Type = typeof(Ellipse))]
   public class SunArc : Control
   {
      private const string PartCanvas = "PART_Canvas";
      private const string PartArc = "PART_Arc";
      private const string PartSun = "PART_Sun";

      private Canvas _canvas;
      private Path _arc;
      private Line _horizon;
      private Ellipse _sun;
      private TextBlock _sunriseLabel, _sunsetLabel;

      static SunArc()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(SunArc), new FrameworkPropertyMetadata(typeof(SunArc)));
      }

      #region DP: Sunrise
      public static readonly DependencyProperty SunriseProperty =
         DependencyProperty.Register(nameof(Sunrise), typeof(TimeSpan), typeof(SunArc),
            new PropertyMetadata(new TimeSpan(6, 0, 0), OnTimeChanged));

      /// <summary>Gets or sets the sunrise time.</summary>
      public TimeSpan Sunrise
      {
         get => (TimeSpan)GetValue(SunriseProperty);
         set => SetValue(SunriseProperty, value);
      }
      
      private static void OnTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is SunArc arc) arc.UpdateLayout();
      }
      #endregion

      #region DP: Sunset
      public static readonly DependencyProperty SunsetProperty =
         DependencyProperty.Register(nameof(Sunset), typeof(TimeSpan), typeof(SunArc),
            new PropertyMetadata(new TimeSpan(18, 0, 0), OnTimeChanged));

      /// <summary>Gets or sets the sunset time.</summary>
      public TimeSpan Sunset
      {
         get => (TimeSpan)GetValue(SunsetProperty);
         set => SetValue(SunsetProperty, value);
      }
      #endregion

      #region DP: CurrentTime
      public static readonly DependencyProperty CurrentTimeProperty =
         DependencyProperty.Register(nameof(CurrentTime), typeof(TimeSpan), typeof(SunArc),
            new PropertyMetadata(new TimeSpan(12, 0, 0), OnTimeChanged));

      /// <summary>Gets or sets the current time for sun position.</summary>
      public TimeSpan CurrentTime
      {
         get => (TimeSpan)GetValue(CurrentTimeProperty);
         set => SetValue(CurrentTimeProperty, value);
      }
      #endregion

      #region DP: ShowLabels
      public static readonly DependencyProperty ShowLabelsProperty =
         DependencyProperty.Register(nameof(ShowLabels), typeof(bool), typeof(SunArc),
            new PropertyMetadata(true));

      /// <summary>Gets or sets whether to show sunrise/sunset labels.</summary>
      public bool ShowLabels
      {
         get => (bool)GetValue(ShowLabelsProperty);
         set => SetValue(ShowLabelsProperty, value);
      }
      #endregion

      #region DP: SunRadius
      public static readonly DependencyProperty SunRadiusProperty =
         DependencyProperty.Register(nameof(SunRadius), typeof(double), typeof(SunArc),
            new PropertyMetadata(8.0));

      /// <summary>Gets or sets the sun circle radius.</summary>
      public double SunRadius
      {
         get => (double)GetValue(SunRadiusProperty);
         set => SetValue(SunRadiusProperty, value);
      }
      #endregion

      #region DP: ArcStroke
      public static readonly DependencyProperty ArcStrokeProperty =
         DependencyProperty.Register(nameof(ArcStroke), typeof(double), typeof(SunArc),
            new PropertyMetadata(2.0));

      /// <summary>Gets or sets the arc path stroke thickness.</summary>
      public double ArcStroke
      {
         get => (double)GetValue(ArcStrokeProperty);
         set => SetValue(ArcStrokeProperty, value);
      }
      #endregion

      #region DP: ArcBrush
      public static readonly DependencyProperty ArcBrushProperty =
         DependencyProperty.Register(nameof(ArcBrush), typeof(Brush), typeof(SunArc),
            new PropertyMetadata(null));

      /// <summary>Gets or sets the arc path brush. Null uses a sunrise-to-sunset gradient.</summary>
      public Brush ArcBrush
      {
         get => (Brush)GetValue(ArcBrushProperty);
         set => SetValue(ArcBrushProperty, value);
      }
      #endregion

      #region DP: SunBrush
      public static readonly DependencyProperty SunBrushProperty =
         DependencyProperty.Register(nameof(SunBrush), typeof(Brush), typeof(SunArc),
            new PropertyMetadata(null));

      /// <summary>Gets or sets the sun marker brush. Null uses Accent.</summary>
      public Brush SunBrush
      {
         get => (Brush)GetValue(SunBrushProperty);
         set => SetValue(SunBrushProperty, value);
      }
      #endregion

      #region DP: HorizonBrush
      public static readonly DependencyProperty HorizonBrushProperty =
         DependencyProperty.Register(nameof(HorizonBrush), typeof(Brush), typeof(SunArc),
            new PropertyMetadata(null));

      /// <summary>Gets or sets the horizon line brush. Null uses Divider.</summary>
      public Brush HorizonBrush
      {
         get => (Brush)GetValue(HorizonBrushProperty);
         set => SetValue(HorizonBrushProperty, value);
      }
      #endregion

      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         _canvas = GetTemplateChild(PartCanvas) as Canvas;
         _arc = GetTemplateChild(PartArc) as Path;
         _horizon = GetTemplateChild("PART_Horizon") as Line;
         _sun = GetTemplateChild(PartSun) as Ellipse;
         _sunriseLabel = GetTemplateChild("PART_SunriseLabel") as TextBlock;
         _sunsetLabel = GetTemplateChild("PART_SunsetLabel") as TextBlock;
         UpdateLayout();
      }

      protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
      {
         base.OnRenderSizeChanged(sizeInfo);
         UpdateLayout();
      }

      private new void UpdateLayout()
      {
         if (_canvas == null || ActualWidth <= 0 || ActualHeight <= 0)
            return;

         double width = ActualWidth;
         double height = ActualHeight;
         double radius = Math.Min(width / 2 - 10, height - 10);
         double centerX = width / 2;
         double centerY = height;

         // Draw horizon line
         if (_horizon != null)
         {
            _horizon.X1 = 5;
            _horizon.Y1 = centerY - 2;
            _horizon.X2 = width - 5;
            _horizon.Y2 = centerY - 2;
            _horizon.Stroke = HorizonBrush ?? (Brush)FindResource("UrbanUI.Brush.Divider");
         }

         // Draw arc
         if (_arc != null)
         {
            var arcBrush = ArcBrush ?? new LinearGradientBrush(
               Color.FromRgb(255, 180, 60),
               Color.FromRgb(255, 100, 50),
               0);
            
            var geometry = new PathGeometry();
            var figure = new PathFigure { StartPoint = new Point(centerX - radius, centerY - 2), IsClosed = false };
            figure.Segments.Add(new ArcSegment(
               new Point(centerX + radius, centerY - 2),
               new Size(radius, radius),
               0, false, SweepDirection.Counterclockwise, true));
            geometry.Figures.Add(figure);
            
            _arc.Data = geometry;
            _arc.Stroke = arcBrush;
            _arc.StrokeThickness = ArcStroke;
         }

         // Position sun
         if (_sun != null)
         {
            double dayLength = (Sunset - Sunrise).TotalMinutes;
            double currentMinutes = (CurrentTime - Sunrise).TotalMinutes;
            double ratio = dayLength > 0 ? Math.Max(0, Math.Min(1, currentMinutes / dayLength)) : 0.5;
            
            double angle = Math.PI * (1 - ratio);
            double sunX = centerX + radius * Math.Cos(angle);
            double sunY = centerY - 2 - radius * Math.Sin(angle);
            
            _sun.Width = SunRadius * 2;
            _sun.Height = SunRadius * 2;
            _sun.Fill = SunBrush ?? (Brush)FindResource("UrbanUI.Brush.Accent");
            Canvas.SetLeft(_sun, sunX - SunRadius);
            Canvas.SetTop(_sun, sunY - SunRadius);
         }

         // Position labels
         if (_sunriseLabel != null && ShowLabels)
         {
            _sunriseLabel.Text = $"{Sunrise.Hours:D2}:{Sunrise.Minutes:D2}";
            _sunriseLabel.Foreground = (Brush)FindResource("UrbanUI.Brush.Text.Secondary");
            Canvas.SetLeft(_sunriseLabel, 5);
            Canvas.SetTop(_sunriseLabel, centerY + 2);
         }
         if (_sunsetLabel != null && ShowLabels)
         {
            _sunsetLabel.Text = $"{Sunset.Hours:D2}:{Sunset.Minutes:D2}";
            _sunsetLabel.Foreground = (Brush)FindResource("UrbanUI.Brush.Text.Secondary");
            _sunsetLabel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(_sunsetLabel, width - _sunsetLabel.DesiredSize.Width - 5);
            Canvas.SetTop(_sunsetLabel, centerY + 2);
         }
      }
   }
}
