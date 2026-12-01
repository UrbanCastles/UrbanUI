using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace UrbanUI.WPF.Controls
{
   /// <summary>
   /// Specifies how a <see cref="PathIconer"/> renders its geometry.
   /// </summary>
   public enum IconRenderMode
   {
      /// <summary>
      /// Automatically selects stroke or fill based on the geometry. Line-based icons (open figures, negligible fill area)
      /// use stroke; filled icons use fill. This is the default.
      /// </summary>
      Auto,

      /// <summary>
      /// Always use fill to render the geometry. Original behavior before stroke support was added.
      /// </summary>
      Fill,

      /// <summary>
      /// Always use stroke to render the geometry with round caps and joins.
      /// </summary>
      Stroke
   }

   public partial class PathIconer : Control
   {
      #region DP: DataPath
      public Geometry DataPath
      {
         get { return (Geometry)GetValue(DataPathProperty); }
         set { SetValue(DataPathProperty, value); }
      }
      public static readonly DependencyProperty DataPathProperty = DependencyProperty.Register(nameof(DataPath), typeof(Geometry), typeof(PathIconer), new PropertyMetadata(null, OnDataPathChanged));

      private static void OnDataPathChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is PathIconer icon)
         {
            icon.UpdateEffectiveRenderMode();
         }
      }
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
      /// <summary>Gets or sets the stroke brush for line-based icons. When set and RenderMode is Auto or Stroke, the icon uses this brush for stroking.</summary>
      public Brush Stroke
      {
         get { return (Brush)GetValue(StrokeProperty); }
         set { SetValue(StrokeProperty, value); }
      }
      public static readonly DependencyProperty StrokeProperty = DependencyProperty.Register(nameof(Stroke), typeof(Brush), typeof(PathIconer), new PropertyMetadata(null));
      #endregion DP: Stroke

      #region DP: StrokeThickness
      /// <summary>Gets or sets the stroke thickness for line-based icons. The default is 1.5.</summary>
      public double StrokeThickness
      {
         get { return (double)GetValue(StrokeThicknessProperty); }
         set { SetValue(StrokeThicknessProperty, value); }
      }
      public static readonly DependencyProperty StrokeThicknessProperty = DependencyProperty.Register(nameof(StrokeThickness), typeof(double), typeof(PathIconer), new PropertyMetadata(1.5));
      #endregion DP: StrokeThickness

      #region DP: RenderMode
      /// <summary>
      /// Gets or sets how the icon geometry is rendered. The default is <see cref="IconRenderMode.Auto"/>,
      /// which uses stroke for line-based icons and fill for filled icons.
      /// </summary>
      public IconRenderMode RenderMode
      {
         get { return (IconRenderMode)GetValue(RenderModeProperty); }
         set { SetValue(RenderModeProperty, value); }
      }
      public static readonly DependencyProperty RenderModeProperty = DependencyProperty.Register(
         nameof(RenderMode), typeof(IconRenderMode), typeof(PathIconer),
         new PropertyMetadata(IconRenderMode.Auto, OnRenderModeChanged));

      private static void OnRenderModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is PathIconer icon)
         {
            icon.UpdateEffectiveRenderMode();
         }
      }
      #endregion DP: RenderMode

      #region DP: EffectiveUseStroke (read-only)
      /// <summary>
      /// Gets whether the icon is currently rendered using stroke. This is computed from <see cref="RenderMode"/> and the geometry.
      /// </summary>
      public bool EffectiveUseStroke
      {
         get { return (bool)GetValue(EffectiveUseStrokeProperty); }
         private set { SetValue(EffectiveUseStrokePropertyKey, value); }
      }
      private static readonly DependencyPropertyKey EffectiveUseStrokePropertyKey = DependencyProperty.RegisterReadOnly(
         nameof(EffectiveUseStroke), typeof(bool), typeof(PathIconer), new PropertyMetadata(false));
      public static readonly DependencyProperty EffectiveUseStrokeProperty = EffectiveUseStrokePropertyKey.DependencyProperty;
      #endregion DP: EffectiveUseStroke

      #region DP: UseStroke (obsolete compatibility)
      /// <summary>
      /// Gets or sets whether to render using stroke instead of fill. Use <see cref="RenderMode"/> instead.
      /// Setting this to true sets RenderMode to Stroke; false sets it to Fill.
      /// </summary>
      [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
      public bool UseStroke
      {
         get { return RenderMode == IconRenderMode.Stroke; }
         set { RenderMode = value ? IconRenderMode.Stroke : IconRenderMode.Fill; }
      }
      #endregion DP: UseStroke

      private void UpdateEffectiveRenderMode()
      {
         bool useStroke;
         switch (RenderMode)
         {
            case IconRenderMode.Fill:
               useStroke = false;
               break;
            case IconRenderMode.Stroke:
               useStroke = true;
               break;
            default: // Auto
               useStroke = IsLineBasedGeometry(DataPath);
               break;
         }
         EffectiveUseStroke = useStroke;
      }

      /// <summary>
      /// Determines if a geometry is line-based (open figures or negligible fill area) and should use stroke rendering.
      /// UrbanIcons are designed as outline shapes meant to be drawn with stroke.
      /// </summary>
      private static bool IsLineBasedGeometry(Geometry geometry)
      {
         if (geometry == null)
            return false;

         // Check if the geometry has negligible fill area - this catches pure line geometries
         double area = geometry.GetArea();
         if (area < 1.0)
            return true;

         // Convert to PathGeometry to inspect figures
         PathGeometry pathGeometry = geometry as PathGeometry;
         if (pathGeometry == null)
         {
            // StreamGeometry and other types: convert to PathGeometry
            pathGeometry = PathGeometry.CreateFromGeometry(geometry);
         }

         if (pathGeometry != null && pathGeometry.Figures.Count > 0)
         {
            // If ANY figure is open, it's meant for stroke rendering
            foreach (var figure in pathGeometry.Figures)
            {
               if (!figure.IsClosed)
                  return true;
            }
         }

         return false;
      }

      static PathIconer()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(PathIconer), new FrameworkPropertyMetadata(typeof(PathIconer)));
      }

      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         UpdateEffectiveRenderMode();
      }
   }
}