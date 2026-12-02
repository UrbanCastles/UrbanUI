#nullable disable
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace UrbanUI.Weather.Controls
{
   /// <summary>A compass showing wind direction with speed in center.</summary>
   [TemplatePart(Name = PartCanvas, Type = typeof(Canvas))]
   [TemplatePart(Name = PartArrow, Type = typeof(Path))]
   public class WindCompass : Control
   {
      private const string PartCanvas = "PART_Canvas";
      private const string PartArrow = "PART_Arrow";
      
      private Canvas _canvas;
      private Path _arrow;
      private Ellipse _ring;
      private TextBlock _north, _east, _south, _west;
      private StackPanel _center;
      
      static WindCompass()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(WindCompass), new FrameworkPropertyMetadata(typeof(WindCompass)));
      }

      #region DP: Direction
      public static readonly DependencyProperty DirectionProperty =
         DependencyProperty.Register(nameof(Direction), typeof(double), typeof(WindCompass),
            new PropertyMetadata(0.0, OnDirectionChanged));

      /// <summary>Gets or sets the wind direction in degrees (0 = N).</summary>
      public double Direction
      {
         get => (double)GetValue(DirectionProperty);
         set => SetValue(DirectionProperty, value);
      }
      
      private static void OnDirectionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is WindCompass compass) compass.UpdateLayout();
      }
      #endregion

      #region DP: Speed
      public static readonly DependencyProperty SpeedProperty =
         DependencyProperty.Register(nameof(Speed), typeof(double), typeof(WindCompass),
            new PropertyMetadata(0.0));

      /// <summary>Gets or sets the wind speed value.</summary>
      public double Speed
      {
         get => (double)GetValue(SpeedProperty);
         set => SetValue(SpeedProperty, value);
      }
      #endregion

      #region DP: Unit
      public static readonly DependencyProperty UnitProperty =
         DependencyProperty.Register(nameof(Unit), typeof(string), typeof(WindCompass),
            new PropertyMetadata("km/h"));

      /// <summary>Gets or sets the speed unit label.</summary>
      public string Unit
      {
         get => (string)GetValue(UnitProperty);
         set => SetValue(UnitProperty, value);
      }
      #endregion

      #region DP: ShowCardinals
      public static readonly DependencyProperty ShowCardinalsProperty =
         DependencyProperty.Register(nameof(ShowCardinals), typeof(bool), typeof(WindCompass),
            new PropertyMetadata(true));

      /// <summary>Gets or sets whether to show N/E/S/W labels.</summary>
      public bool ShowCardinals
      {
         get => (bool)GetValue(ShowCardinalsProperty);
         set => SetValue(ShowCardinalsProperty, value);
      }
      #endregion

      #region DP: ArrowLength
      public static readonly DependencyProperty ArrowLengthProperty =
         DependencyProperty.Register(nameof(ArrowLength), typeof(double), typeof(WindCompass),
            new PropertyMetadata(24.0));

      /// <summary>Gets or sets the direction arrow length.</summary>
      public double ArrowLength
      {
         get => (double)GetValue(ArrowLengthProperty);
         set => SetValue(ArrowLengthProperty, value);
      }
      #endregion

      #region DP: CompassRadius
      public static readonly DependencyProperty CompassRadiusProperty =
         DependencyProperty.Register(nameof(CompassRadius), typeof(double), typeof(WindCompass),
            new PropertyMetadata(40.0));

      /// <summary>Gets or sets the outer circle radius.</summary>
      public double CompassRadius
      {
         get => (double)GetValue(CompassRadiusProperty);
         set => SetValue(CompassRadiusProperty, value);
      }
      #endregion

      #region DP: ArrowBrush
      public static readonly DependencyProperty ArrowBrushProperty =
         DependencyProperty.Register(nameof(ArrowBrush), typeof(Brush), typeof(WindCompass),
            new PropertyMetadata(null));

      /// <summary>Gets or sets the arrow fill. Null uses Accent.</summary>
      public Brush ArrowBrush
      {
         get => (Brush)GetValue(ArrowBrushProperty);
         set => SetValue(ArrowBrushProperty, value);
      }
      #endregion

      #region DP: CompassBrush
      public static readonly DependencyProperty CompassBrushProperty =
         DependencyProperty.Register(nameof(CompassBrush), typeof(Brush), typeof(WindCompass),
            new PropertyMetadata(null));

      /// <summary>Gets or sets the circle stroke. Null uses Divider.</summary>
      public Brush CompassBrush
      {
         get => (Brush)GetValue(CompassBrushProperty);
         set => SetValue(CompassBrushProperty, value);
      }
      #endregion

      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         _canvas = GetTemplateChild(PartCanvas) as Canvas;
         _arrow = GetTemplateChild(PartArrow) as Path;
         _ring = GetTemplateChild("PART_Ring") as Ellipse;
         _north = GetTemplateChild("PART_North") as TextBlock;
         _east = GetTemplateChild("PART_East") as TextBlock;
         _south = GetTemplateChild("PART_South") as TextBlock;
         _west = GetTemplateChild("PART_West") as TextBlock;
         _center = GetTemplateChild("PART_Center") as StackPanel;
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

         double size = Math.Min(ActualWidth, ActualHeight);
         double radius = size / 2 - 2;
         double centerX = ActualWidth / 2;
         double centerY = ActualHeight / 2;

         if (_ring != null)
         {
            _ring.Width = size - 4;
            _ring.Height = size - 4;
            Canvas.SetLeft(_ring, (ActualWidth - _ring.Width) / 2);
            Canvas.SetTop(_ring, (ActualHeight - _ring.Height) / 2);
         }

         if (_north != null)
         {
            _north.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(_north, centerX - _north.DesiredSize.Width / 2);
            Canvas.SetTop(_north, 2);
         }
         if (_south != null)
         {
            _south.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(_south, centerX - _south.DesiredSize.Width / 2);
            Canvas.SetTop(_south, ActualHeight - _south.DesiredSize.Height - 2);
         }
         if (_east != null)
         {
            _east.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(_east, ActualWidth - _east.DesiredSize.Width - 2);
            Canvas.SetTop(_east, centerY - _east.DesiredSize.Height / 2);
         }
         if (_west != null)
         {
            _west.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(_west, 2);
            Canvas.SetTop(_west, centerY - _west.DesiredSize.Height / 2);
         }

         if (_arrow != null)
         {
            double arrowLen = ArrowLength;
            double angleRad = (Direction - 90) * Math.PI / 180;
            
            var geometry = new PathGeometry();
            var figure = new PathFigure { StartPoint = new Point(centerX, centerY), IsClosed = true, IsFilled = true };
            
            double tipX = centerX + arrowLen * Math.Cos(angleRad);
            double tipY = centerY + arrowLen * Math.Sin(angleRad);
            double baseAngle = 140 * Math.PI / 180;
            double baseLen = arrowLen * 0.4;
            double left1X = centerX + baseLen * Math.Cos(angleRad - baseAngle);
            double left1Y = centerY + baseLen * Math.Sin(angleRad - baseAngle);
            double right1X = centerX + baseLen * Math.Cos(angleRad + baseAngle);
            double right1Y = centerY + baseLen * Math.Sin(angleRad + baseAngle);
            
            figure.Segments.Add(new LineSegment(new Point(tipX, tipY), true));
            figure.Segments.Add(new LineSegment(new Point(left1X, left1Y), true));
            figure.Segments.Add(new LineSegment(new Point(centerX, centerY), true));
            figure.Segments.Add(new LineSegment(new Point(right1X, right1Y), true));
            geometry.Figures.Add(figure);
            
            _arrow.Data = geometry;
         }

         if (_center != null)
         {
            _center.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(_center, centerX - _center.DesiredSize.Width / 2);
            Canvas.SetTop(_center, centerY - _center.DesiredSize.Height / 2);
         }
      }
   }
}
