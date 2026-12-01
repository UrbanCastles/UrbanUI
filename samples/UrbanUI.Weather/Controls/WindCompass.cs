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
      static WindCompass()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(WindCompass), new FrameworkPropertyMetadata(typeof(WindCompass)));
      }

      #region DP: Direction
      public static readonly DependencyProperty DirectionProperty =
         DependencyProperty.Register(nameof(Direction), typeof(double), typeof(WindCompass),
            new PropertyMetadata(0.0));

      /// <summary>Gets or sets the wind direction in degrees (0 = N).</summary>
      public double Direction
      {
         get => (double)GetValue(DirectionProperty);
         set => SetValue(DirectionProperty, value);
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
   }
}
