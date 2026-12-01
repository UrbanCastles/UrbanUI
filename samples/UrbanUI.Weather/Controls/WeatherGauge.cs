#nullable disable
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace UrbanUI.Weather.Controls
{
   /// <summary>A circular gauge for weather values like UV index, humidity, or pressure.</summary>
   [TemplatePart(Name = PartCanvas, Type = typeof(Canvas))]
   [TemplatePart(Name = PartTrack, Type = typeof(Path))]
   [TemplatePart(Name = PartValue, Type = typeof(Path))]
   public class WeatherGauge : Control
   {
      private const string PartCanvas = "PART_Canvas";
      private const string PartTrack = "PART_Track";
      private const string PartValue = "PART_Value";
      
      private Path _trackPath;
      private Path _valuePath;
      
      static WeatherGauge()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(WeatherGauge), new FrameworkPropertyMetadata(typeof(WeatherGauge)));
      }

      #region DP: Value
      public static readonly DependencyProperty ValueProperty =
         DependencyProperty.Register(nameof(Value), typeof(double), typeof(WeatherGauge),
            new PropertyMetadata(0.0, OnValueChanged));

      /// <summary>Gets or sets the current value.</summary>
      public double Value
      {
         get => (double)GetValue(ValueProperty);
         set => SetValue(ValueProperty, value);
      }
      
      private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is WeatherGauge gauge) gauge.UpdateArc();
      }
      #endregion

      #region DP: Minimum
      public static readonly DependencyProperty MinimumProperty =
         DependencyProperty.Register(nameof(Minimum), typeof(double), typeof(WeatherGauge),
            new PropertyMetadata(0.0, OnRangeChanged));

      /// <summary>Gets or sets the scale minimum.</summary>
      public double Minimum
      {
         get => (double)GetValue(MinimumProperty);
         set => SetValue(MinimumProperty, value);
      }
      
      private static void OnRangeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is WeatherGauge gauge) gauge.UpdateArc();
      }
      #endregion

      #region DP: Maximum
      public static readonly DependencyProperty MaximumProperty =
         DependencyProperty.Register(nameof(Maximum), typeof(double), typeof(WeatherGauge),
            new PropertyMetadata(100.0, OnRangeChanged));

      /// <summary>Gets or sets the scale maximum.</summary>
      public double Maximum
      {
         get => (double)GetValue(MaximumProperty);
         set => SetValue(MaximumProperty, value);
      }
      #endregion

      #region DP: Label
      public static readonly DependencyProperty LabelProperty =
         DependencyProperty.Register(nameof(Label), typeof(string), typeof(WeatherGauge),
            new PropertyMetadata(""));

      /// <summary>Gets or sets the center label (e.g., "UV").</summary>
      public string Label
      {
         get => (string)GetValue(LabelProperty);
         set => SetValue(LabelProperty, value);
      }
      #endregion

      #region DP: Unit
      public static readonly DependencyProperty UnitProperty =
         DependencyProperty.Register(nameof(Unit), typeof(string), typeof(WeatherGauge),
            new PropertyMetadata(""));

      /// <summary>Gets or sets the unit suffix (e.g., "%" or "hPa").</summary>
      public string Unit
      {
         get => (string)GetValue(UnitProperty);
         set => SetValue(UnitProperty, value);
      }
      #endregion

      #region DP: StartAngle
      public static readonly DependencyProperty StartAngleProperty =
         DependencyProperty.Register(nameof(StartAngle), typeof(double), typeof(WeatherGauge),
            new PropertyMetadata(135.0, OnRangeChanged));

      /// <summary>Gets or sets the arc start angle in degrees.</summary>
      public double StartAngle
      {
         get => (double)GetValue(StartAngleProperty);
         set => SetValue(StartAngleProperty, value);
      }
      #endregion

      #region DP: SweepAngle
      public static readonly DependencyProperty SweepAngleProperty =
         DependencyProperty.Register(nameof(SweepAngle), typeof(double), typeof(WeatherGauge),
            new PropertyMetadata(270.0, OnRangeChanged));

      /// <summary>Gets or sets the arc sweep angle in degrees.</summary>
      public double SweepAngle
      {
         get => (double)GetValue(SweepAngleProperty);
         set => SetValue(SweepAngleProperty, value);
      }
      #endregion

      #region DP: RingThickness
      public static readonly DependencyProperty RingThicknessProperty =
         DependencyProperty.Register(nameof(RingThickness), typeof(double), typeof(WeatherGauge),
            new PropertyMetadata(8.0, OnRangeChanged));

      /// <summary>Gets or sets the gauge ring stroke thickness.</summary>
      public double RingThickness
      {
         get => (double)GetValue(RingThicknessProperty);
         set => SetValue(RingThicknessProperty, value);
      }
      #endregion

      #region DP: ValueBrush
      public static readonly DependencyProperty ValueBrushProperty =
         DependencyProperty.Register(nameof(ValueBrush), typeof(Brush), typeof(WeatherGauge),
            new PropertyMetadata(null));

      /// <summary>Gets or sets the value arc brush. Null uses Accent.</summary>
      public Brush ValueBrush
      {
         get => (Brush)GetValue(ValueBrushProperty);
         set => SetValue(ValueBrushProperty, value);
      }
      #endregion

      #region DP: TrackBrush
      public static readonly DependencyProperty TrackBrushProperty =
         DependencyProperty.Register(nameof(TrackBrush), typeof(Brush), typeof(WeatherGauge),
            new PropertyMetadata(null));

      /// <summary>Gets or sets the track arc brush. Null uses Control.Fill.</summary>
      public Brush TrackBrush
      {
         get => (Brush)GetValue(TrackBrushProperty);
         set => SetValue(TrackBrushProperty, value);
      }
      #endregion

      #region DP: Segments
      public static readonly DependencyProperty SegmentsProperty =
         DependencyProperty.Register(nameof(Segments), typeof(int), typeof(WeatherGauge),
            new PropertyMetadata(0));

      /// <summary>Gets or sets the number of segments. 0 for continuous arc.</summary>
      public int Segments
      {
         get => (int)GetValue(SegmentsProperty);
         set => SetValue(SegmentsProperty, value);
      }
      #endregion

      #region DP: SegmentGap
      public static readonly DependencyProperty SegmentGapProperty =
         DependencyProperty.Register(nameof(SegmentGap), typeof(double), typeof(WeatherGauge),
            new PropertyMetadata(4.0));

      /// <summary>Gets or sets the gap between segments in degrees.</summary>
      public double SegmentGap
      {
         get => (double)GetValue(SegmentGapProperty);
         set => SetValue(SegmentGapProperty, value);
      }
      #endregion

      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         _trackPath = GetTemplateChild(PartTrack) as Path;
         _valuePath = GetTemplateChild(PartValue) as Path;
         UpdateArc();
      }

      protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
      {
         base.OnRenderSizeChanged(sizeInfo);
         UpdateArc();
      }

      private void UpdateArc()
      {
         if (_trackPath == null || _valuePath == null || ActualWidth <= 0 || ActualHeight <= 0)
            return;

         double size = Math.Min(ActualWidth, ActualHeight);
         double radius = (size - RingThickness) / 2;
         double centerX = ActualWidth / 2;
         double centerY = ActualHeight / 2;

         _trackPath.Data = CreateArcGeometry(centerX, centerY, radius, StartAngle, SweepAngle);
         
         double range = Maximum - Minimum;
         double valueRatio = range > 0 ? Math.Max(0, Math.Min(1, (Value - Minimum) / range)) : 0;
         double valueSweep = SweepAngle * valueRatio;
         
         _valuePath.Data = valueSweep > 0.5 
            ? CreateArcGeometry(centerX, centerY, radius, StartAngle, valueSweep)
            : Geometry.Empty;
      }

      private static Geometry CreateArcGeometry(double cx, double cy, double r, double startAngle, double sweepAngle)
      {
         double startRad = startAngle * Math.PI / 180;
         double endRad = (startAngle + sweepAngle) * Math.PI / 180;
         
         Point start = new Point(cx + r * Math.Cos(startRad), cy + r * Math.Sin(startRad));
         Point end = new Point(cx + r * Math.Cos(endRad), cy + r * Math.Sin(endRad));
         
         bool largeArc = sweepAngle > 180;
         
         var figure = new PathFigure { StartPoint = start, IsClosed = false };
         figure.Segments.Add(new ArcSegment(end, new Size(r, r), 0, largeArc, SweepDirection.Clockwise, true));
         
         var geometry = new PathGeometry();
         geometry.Figures.Add(figure);
         return geometry;
      }
   }
}
