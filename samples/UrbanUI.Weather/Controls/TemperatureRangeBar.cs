#nullable disable
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace UrbanUI.Weather.Controls
{
   /// <summary>A horizontal bar showing high/low temperature range with optional current position marker.</summary>
   [TemplatePart(Name = PartTrack, Type = typeof(Border))]
   [TemplatePart(Name = PartRange, Type = typeof(Border))]
   [TemplatePart(Name = PartCurrentMarker, Type = typeof(Ellipse))]
   public class TemperatureRangeBar : Control
   {
      private const string PartTrack = "PART_Track";
      private const string PartRange = "PART_Range";
      private const string PartCurrentMarker = "PART_CurrentMarker";

      private Border _track;
      private Border _range;
      private Ellipse _currentMarker;
      static TemperatureRangeBar()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(TemperatureRangeBar), new FrameworkPropertyMetadata(typeof(TemperatureRangeBar)));
      }

      public TemperatureRangeBar()
      {
         SizeChanged += (s, e) => UpdatePositions();
      }

      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         _track = GetTemplateChild(PartTrack) as Border;
         _range = GetTemplateChild(PartRange) as Border;
         _currentMarker = GetTemplateChild(PartCurrentMarker) as Ellipse;
         UpdatePositions();
      }

      #region DP: Minimum
      /// <summary>Identifies the <see cref="Minimum"/> dependency property.</summary>
      public static readonly DependencyProperty MinimumProperty =
         DependencyProperty.Register(nameof(Minimum), typeof(double), typeof(TemperatureRangeBar),
            new PropertyMetadata(0.0, OnRangeChanged));

      /// <summary>Gets or sets the range floor (coldest temperature).</summary>
      public double Minimum
      {
         get => (double)GetValue(MinimumProperty);
         set => SetValue(MinimumProperty, value);
      }
      #endregion

      #region DP: Maximum
      /// <summary>Identifies the <see cref="Maximum"/> dependency property.</summary>
      public static readonly DependencyProperty MaximumProperty =
         DependencyProperty.Register(nameof(Maximum), typeof(double), typeof(TemperatureRangeBar),
            new PropertyMetadata(40.0, OnRangeChanged));

      /// <summary>Gets or sets the range ceiling (warmest temperature).</summary>
      public double Maximum
      {
         get => (double)GetValue(MaximumProperty);
         set => SetValue(MaximumProperty, value);
      }
      #endregion

      #region DP: LowValue
      /// <summary>Identifies the <see cref="LowValue"/> dependency property.</summary>
      public static readonly DependencyProperty LowValueProperty =
         DependencyProperty.Register(nameof(LowValue), typeof(double), typeof(TemperatureRangeBar),
            new PropertyMetadata(10.0, OnRangeChanged));

      /// <summary>Gets or sets the day's low temperature.</summary>
      public double LowValue
      {
         get => (double)GetValue(LowValueProperty);
         set => SetValue(LowValueProperty, value);
      }
      #endregion

      #region DP: HighValue
      /// <summary>Identifies the <see cref="HighValue"/> dependency property.</summary>
      public static readonly DependencyProperty HighValueProperty =
         DependencyProperty.Register(nameof(HighValue), typeof(double), typeof(TemperatureRangeBar),
            new PropertyMetadata(20.0, OnRangeChanged));

      /// <summary>Gets or sets the day's high temperature.</summary>
      public double HighValue
      {
         get => (double)GetValue(HighValueProperty);
         set => SetValue(HighValueProperty, value);
      }
      #endregion

      #region DP: CurrentValue
      /// <summary>Identifies the <see cref="CurrentValue"/> dependency property.</summary>
      public static readonly DependencyProperty CurrentValueProperty =
         DependencyProperty.Register(nameof(CurrentValue), typeof(double?), typeof(TemperatureRangeBar),
            new PropertyMetadata(null, OnRangeChanged));

      /// <summary>Gets or sets the optional current temperature marker.</summary>
      public double? CurrentValue
      {
         get => (double?)GetValue(CurrentValueProperty);
         set => SetValue(CurrentValueProperty, value);
      }
      #endregion

      #region DP: ShowCurrent
      /// <summary>Identifies the <see cref="ShowCurrent"/> dependency property.</summary>
      public static readonly DependencyProperty ShowCurrentProperty =
         DependencyProperty.Register(nameof(ShowCurrent), typeof(bool), typeof(TemperatureRangeBar),
            new PropertyMetadata(false, OnRangeChanged));

      /// <summary>Gets or sets whether to show the current temperature marker.</summary>
      public bool ShowCurrent
      {
         get => (bool)GetValue(ShowCurrentProperty);
         set => SetValue(ShowCurrentProperty, value);
      }
      #endregion

      #region DP: BarHeight
      /// <summary>Identifies the <see cref="BarHeight"/> dependency property.</summary>
      public static readonly DependencyProperty BarHeightProperty =
         DependencyProperty.Register(nameof(BarHeight), typeof(double), typeof(TemperatureRangeBar),
            new PropertyMetadata(6.0));

      /// <summary>Gets or sets the height of the range bar.</summary>
      public double BarHeight
      {
         get => (double)GetValue(BarHeightProperty);
         set => SetValue(BarHeightProperty, value);
      }
      #endregion

      #region DP: CornerRadius
      /// <summary>Identifies the <see cref="CornerRadius"/> dependency property.</summary>
      public static readonly DependencyProperty CornerRadiusProperty =
         DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(TemperatureRangeBar),
            new PropertyMetadata(new CornerRadius(3)));

      /// <summary>Gets or sets the bar corner radius.</summary>
      public CornerRadius CornerRadius
      {
         get => (CornerRadius)GetValue(CornerRadiusProperty);
         set => SetValue(CornerRadiusProperty, value);
      }
      #endregion

      #region DP: RangeBrush
      /// <summary>Identifies the <see cref="RangeBrush"/> dependency property.</summary>
      public static readonly DependencyProperty RangeBrushProperty =
         DependencyProperty.Register(nameof(RangeBrush), typeof(Brush), typeof(TemperatureRangeBar),
            new PropertyMetadata(null));

      /// <summary>Gets or sets the active range fill. Null uses a gradient from cold to warm tokens.</summary>
      public Brush RangeBrush
      {
         get => (Brush)GetValue(RangeBrushProperty);
         set => SetValue(RangeBrushProperty, value);
      }
      #endregion

      #region DP: TrackBrush
      /// <summary>Identifies the <see cref="TrackBrush"/> dependency property.</summary>
      public static readonly DependencyProperty TrackBrushProperty =
         DependencyProperty.Register(nameof(TrackBrush), typeof(Brush), typeof(TemperatureRangeBar),
            new PropertyMetadata(null));

      /// <summary>Gets or sets the track fill. Null uses UrbanUI.Brush.Control.Fill.</summary>
      public Brush TrackBrush
      {
         get => (Brush)GetValue(TrackBrushProperty);
         set => SetValue(TrackBrushProperty, value);
      }
      #endregion

      #region DP: CurrentMarkerBrush
      /// <summary>Identifies the <see cref="CurrentMarkerBrush"/> dependency property.</summary>
      public static readonly DependencyProperty CurrentMarkerBrushProperty =
         DependencyProperty.Register(nameof(CurrentMarkerBrush), typeof(Brush), typeof(TemperatureRangeBar),
            new PropertyMetadata(null));

      /// <summary>Gets or sets the current marker fill. Null uses UrbanUI.Brush.Text.Primary.</summary>
      public Brush CurrentMarkerBrush
      {
         get => (Brush)GetValue(CurrentMarkerBrushProperty);
         set => SetValue(CurrentMarkerBrushProperty, value);
      }
      #endregion

      private static void OnRangeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is TemperatureRangeBar bar)
         {
            bar.UpdatePositions();
         }
      }

      private void UpdatePositions()
      {
         if (_track == null || _range == null || _currentMarker == null)
            return;

         double totalRange = Maximum - Minimum;
         if (totalRange <= 0)
            return;

         // Position range bar (low to high)
         double lowFraction = (LowValue - Minimum) / totalRange;
         double highFraction = (HighValue - Minimum) / totalRange;
         double rangeFraction = highFraction - lowFraction;

         _range.Margin = new Thickness(ActualWidth * lowFraction, 0, 0, 0);
         _range.Width = ActualWidth * rangeFraction;

         // Position current marker if shown
         if (ShowCurrent && CurrentValue.HasValue)
         {
            double currentFraction = (CurrentValue.Value - Minimum) / totalRange;
            _currentMarker.Margin = new Thickness(ActualWidth * currentFraction - 6, -3, 0, 0);
            _currentMarker.Visibility = Visibility.Visible;
         }
         else
         {
            _currentMarker.Visibility = Visibility.Collapsed;
         }
      }
   }
}
