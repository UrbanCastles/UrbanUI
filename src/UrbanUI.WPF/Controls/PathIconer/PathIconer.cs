using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace UrbanUI.WPF.Controls
{
   public partial class PathIconer : Control
   {
      #region DP: DataPath
      public Geometry DataPath
      {
         get { return (Geometry)GetValue(DataPathProperty); }
         set { SetValue(DataPathProperty, value); }
      }
      public static readonly DependencyProperty DataPathProperty = DependencyProperty.Register(nameof(DataPath), typeof(Geometry), typeof(PathIconer), new PropertyMetadata(null));
      #endregion DP: DataPath

      #region DP: Fill
      public Brush Fill
      {
         get { return (Brush)GetValue(FillProperty); }
         set { SetValue(FillProperty, value); }
      }
      public static readonly DependencyProperty FillProperty = DependencyProperty.Register(nameof(Fill), typeof(Brush), typeof(PathIconer), new PropertyMetadata(null));
      #endregion DP:Fill

      #region DP: Stroke
      /// <summary>Gets or sets the stroke brush for line-based icons. When set, the icon is drawn with Stroke instead of Fill.</summary>
      public Brush Stroke
      {
         get { return (Brush)GetValue(StrokeProperty); }
         set { SetValue(StrokeProperty, value); }
      }
      public static readonly DependencyProperty StrokeProperty = DependencyProperty.Register(nameof(Stroke), typeof(Brush), typeof(PathIconer), new PropertyMetadata(null));
      #endregion DP: Stroke

      #region DP: StrokeThickness
      /// <summary>Gets or sets the stroke thickness for line-based icons. The default is 1.4.</summary>
      public double StrokeThickness
      {
         get { return (double)GetValue(StrokeThicknessProperty); }
         set { SetValue(StrokeThicknessProperty, value); }
      }
      public static readonly DependencyProperty StrokeThicknessProperty = DependencyProperty.Register(nameof(StrokeThickness), typeof(double), typeof(PathIconer), new PropertyMetadata(1.4));
      #endregion DP: StrokeThickness

      #region DP: UseStroke
      /// <summary>Gets or sets whether to render using stroke instead of fill. When true, the icon uses Stroke (or Fill as fallback) with round caps.</summary>
      public bool UseStroke
      {
         get { return (bool)GetValue(UseStrokeProperty); }
         set { SetValue(UseStrokeProperty, value); }
      }
      public static readonly DependencyProperty UseStrokeProperty = DependencyProperty.Register(nameof(UseStroke), typeof(bool), typeof(PathIconer), new PropertyMetadata(true));
      #endregion DP: UseStroke
   }
}