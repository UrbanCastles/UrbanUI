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
      static SunArc()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(SunArc), new FrameworkPropertyMetadata(typeof(SunArc)));
      }

      #region DP: Sunrise
      public static readonly DependencyProperty SunriseProperty =
         DependencyProperty.Register(nameof(Sunrise), typeof(TimeSpan), typeof(SunArc),
            new PropertyMetadata(new TimeSpan(6, 0, 0)));

      /// <summary>Gets or sets the sunrise time.</summary>
      public TimeSpan Sunrise
      {
         get => (TimeSpan)GetValue(SunriseProperty);
         set => SetValue(SunriseProperty, value);
      }
      #endregion

      #region DP: Sunset
      public static readonly DependencyProperty SunsetProperty =
         DependencyProperty.Register(nameof(Sunset), typeof(TimeSpan), typeof(SunArc),
            new PropertyMetadata(new TimeSpan(18, 0, 0)));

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
            new PropertyMetadata(new TimeSpan(12, 0, 0)));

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
   }
}
