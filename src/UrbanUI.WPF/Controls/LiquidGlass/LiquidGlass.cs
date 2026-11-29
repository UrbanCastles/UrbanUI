using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using System.Windows.Threading;
using UrbanUI.WPF.Diagnostics;
namespace UrbanUI.WPF.Controls
{
   /// <summary>
   /// A glass panel that shows its content over a blurred view of <see cref="BackdropSource"/>, bent near the edge like a lens,
   /// with a tint and a light rim. The source is a separate layer behind the glass, for example a sibling in the same Grid.
   /// In high contrast or with transparency effects off the glass becomes an opaque surface. With software rendering, or
   /// without a valid source, it draws a tinted panel without a backdrop.
   /// </summary>
   [TemplatePart(Name = PartRoot, Type = typeof(FrameworkElement))]
   [TemplatePart(Name = PartHitArea, Type = typeof(FrameworkElement))]
   [TemplatePart(Name = PartBackdropHost, Type = typeof(FrameworkElement))]
   [TemplatePart(Name = PartRefraction, Type = typeof(FrameworkElement))]
   [TemplatePart(Name = PartBackdropClip, Type = typeof(FrameworkElement))]
   [TemplatePart(Name = PartBackdrop, Type = typeof(Shape))]
   [TemplatePart(Name = PartTint, Type = typeof(UIElement))]
   [TemplatePart(Name = PartSolid, Type = typeof(UIElement))]
   [TemplatePart(Name = PartRim, Type = typeof(UIElement))]
   public class LiquidGlass : ContentControl
   {
      private const string PartRoot = "PART_Root";
      private const string PartHitArea = "PART_HitArea";
      private const string PartBackdropHost = "PART_BackdropHost";
      private const string PartRefraction = "PART_Refraction";
      private const string PartBackdropClip = "PART_BackdropClip";
      private const string PartBackdrop = "PART_Backdrop";
      private const string PartTint = "PART_Tint";
      private const string PartSolid = "PART_Solid";
      private const string PartRim = "PART_Rim";
      private const double ViewboxEpsilon = 0.01;
      private enum HostState
      {
         NotLoaded,
         Loaded,
         Unloaded
      }
      private enum SourceState
      {
         None,
         Valid,
         Cycle,
         Waiting
      }
      private FrameworkElement _backdropHost;
      private FrameworkElement _refraction;
      private Shape _backdrop;
      private UIElement _tint;
      private UIElement _solid;
      private UIElement _rim;
      private BlurEffect _blur;
      private LiquidGlassEffect _shaderEffect;
      private VisualBrush _brush;
      private HostState _hostState = HostState.NotLoaded;
      private bool _registered;
      private bool _trackingLayout;
      private bool _waitingForSource;
      private int _refreshQueued;
      private LiquidGlassRenderMode _mode = LiquidGlassRenderMode.Flat;
      private bool _hasArea;
      private bool _sourceValid;
      private bool _highContrast;
      private bool _transparency = true;
      private bool _software;
      private Size _clipSize = Size.Empty;
      private CornerRadius _clipRadius;
      private int _viewboxUpdateCount;
      static LiquidGlass()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(LiquidGlass), new FrameworkPropertyMetadata(typeof(LiquidGlass)));
      }
      /// <summary>Creates a glass panel without a source. Set <see cref="BackdropSource"/> to show a backdrop.</summary>
      public LiquidGlass()
      {
         Loaded += OnLoaded;
         Unloaded += OnUnloaded;
         IsVisibleChanged += OnIsVisibleChanged;
      }
      #region DP: BackdropSource
      /// <summary>Identifies the <see cref="BackdropSource"/> dependency property.</summary>
      public static readonly DependencyProperty BackdropSourceProperty =
         DependencyProperty.Register(nameof(BackdropSource), typeof(UIElement), typeof(LiquidGlass), new PropertyMetadata(null, OnBackdropSourceChanged));
      /// <summary>
      /// Gets or sets the element drawn behind the glass, usually a sibling layer bound with <c>ElementName</c>. It must not be the
      /// glass, an ancestor of it or a descendant of it. Without a valid source the glass draws a tinted panel only.
      /// </summary>
      public UIElement BackdropSource
      {
         get => (UIElement)GetValue(BackdropSourceProperty);
         set => SetValue(BackdropSourceProperty, value);
      }
      private static void OnBackdropSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((LiquidGlass)d).RefreshMode();
      }
      #endregion DP: BackdropSource
      #region DP: BlurRadius
      /// <summary>Identifies the <see cref="BlurRadius"/> dependency property.</summary>
      public static readonly DependencyProperty BlurRadiusProperty =
         DependencyProperty.Register(nameof(BlurRadius), typeof(double), typeof(LiquidGlass),
            new PropertyMetadata(12.0, OnBlurRadiusChanged, (d, value) => Clamp(value, 0, 64)), IsFinite);
      /// <summary>Gets or sets the Gaussian blur radius of the backdrop in DIPs, from 0 to 64. 0 turns the blur off. The default is 12.</summary>
      public double BlurRadius
      {
         get => (double)GetValue(BlurRadiusProperty);
         set => SetValue(BlurRadiusProperty, value);
      }
      private static void OnBlurRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((LiquidGlass)d).OnBlurChanged();
      }
      #endregion DP: BlurRadius
      #region DP: RefractionDepth
      /// <summary>Identifies the <see cref="RefractionDepth"/> dependency property.</summary>
      public static readonly DependencyProperty RefractionDepthProperty =
         DependencyProperty.Register(nameof(RefractionDepth), typeof(double), typeof(LiquidGlass),
            new PropertyMetadata(10.0, OnShaderInputChanged, (d, value) => Clamp(value, 0, 64)), IsFinite);
      /// <summary>Gets or sets how far the backdrop bends at the outer edge, in DIPs, from 0 to 64. The default is 10.</summary>
      public double RefractionDepth
      {
         get => (double)GetValue(RefractionDepthProperty);
         set => SetValue(RefractionDepthProperty, value);
      }
      #endregion DP: RefractionDepth
      #region DP: BezelWidth
      /// <summary>Identifies the <see cref="BezelWidth"/> dependency property.</summary>
      public static readonly DependencyProperty BezelWidthProperty =
         DependencyProperty.Register(nameof(BezelWidth), typeof(double), typeof(LiquidGlass),
            new PropertyMetadata(16.0, OnShaderInputChanged, (d, value) => Clamp(value, 0, 128)), IsFinite);
      /// <summary>Gets or sets the width of the curved edge band where the backdrop bends and the rim shines, in DIPs, from 0 to 128. 0 turns refraction off. The default is 16.</summary>
      public double BezelWidth
      {
         get => (double)GetValue(BezelWidthProperty);
         set => SetValue(BezelWidthProperty, value);
      }
      #endregion DP: BezelWidth
      #region DP: RimIntensity
      /// <summary>Identifies the <see cref="RimIntensity"/> dependency property.</summary>
      public static readonly DependencyProperty RimIntensityProperty =
         DependencyProperty.Register(nameof(RimIntensity), typeof(double), typeof(LiquidGlass),
            new PropertyMetadata(0.6, OnShaderInputChanged, (d, value) => Clamp(value, 0, 1)), IsFinite);
      /// <summary>Gets or sets the strength of the light sheen on the bezel, from 0 to 1. The default is 0.6.</summary>
      public double RimIntensity
      {
         get => (double)GetValue(RimIntensityProperty);
         set => SetValue(RimIntensityProperty, value);
      }
      #endregion DP: RimIntensity
      #region DP: Tint
      /// <summary>Identifies the <see cref="Tint"/> dependency property.</summary>
      public static readonly DependencyProperty TintProperty =
         DependencyProperty.Register(nameof(Tint), typeof(Brush), typeof(LiquidGlass), new PropertyMetadata(null));
      /// <summary>Gets or sets the brush laid over the backdrop. The default style uses <c>UrbanUI.Brush.Glass.Tint</c>.</summary>
      public Brush Tint
      {
         get => (Brush)GetValue(TintProperty);
         set => SetValue(TintProperty, value);
      }
      #endregion DP: Tint
      #region DP: TintOpacity
      /// <summary>Identifies the <see cref="TintOpacity"/> dependency property.</summary>
      public static readonly DependencyProperty TintOpacityProperty =
         DependencyProperty.Register(nameof(TintOpacity), typeof(double), typeof(LiquidGlass),
            new PropertyMetadata(1.0, null, (d, value) => Clamp(value, 0, 1)), IsFinite);
      /// <summary>Gets or sets the opacity of the tint layer, from 0 to 1. The tint brush carries its own alpha as well. The default is 1.</summary>
      public double TintOpacity
      {
         get => (double)GetValue(TintOpacityProperty);
         set => SetValue(TintOpacityProperty, value);
      }
      #endregion DP: TintOpacity
      #region DP: CornerRadius
      /// <summary>Identifies the <see cref="CornerRadius"/> dependency property.</summary>
      public static readonly DependencyProperty CornerRadiusProperty =
         DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(LiquidGlass),
            new PropertyMetadata(new CornerRadius(0), OnCornerRadiusChanged), IsValidCornerRadius);
      /// <summary>Gets or sets the radius of each corner. Negative or non-finite values are rejected. The default style uses <c>UrbanUI.CornerRadius.Glass</c>.</summary>
      public CornerRadius CornerRadius
      {
         get => (CornerRadius)GetValue(CornerRadiusProperty);
         set => SetValue(CornerRadiusProperty, value);
      }
      private static void OnCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((LiquidGlass)d).UpdateGeometry();
      }
      #endregion DP: CornerRadius
      /// <summary>Gets the mode the glass renders in now.</summary>
      internal LiquidGlassRenderMode ActualMode => _mode;
      /// <summary>Gets whether the glass listens to layout passes, to follow its source or to wait for it.</summary>
      internal bool IsTrackingLayout => _trackingLayout;
      /// <summary>Gets how many times the backdrop viewbox was moved.</summary>
      internal int ViewboxUpdateCount => _viewboxUpdateCount;
      /// <summary>
      /// Re-reads the position of the glass relative to its source. Moves through layout are followed on their own; call this
      /// after moving the glass or its source with a render transform alone.
      /// </summary>
      public void RefreshBackdrop()
      {
         UpdateViewbox();
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         Detach();
         base.OnApplyTemplate();
         Part<FrameworkElement>(PartRoot);
         Part<FrameworkElement>(PartHitArea);
         _backdropHost = Part<FrameworkElement>(PartBackdropHost);
         _refraction = Part<FrameworkElement>(PartRefraction);
         Part<FrameworkElement>(PartBackdropClip);
         _backdrop = Part<Shape>(PartBackdrop);
         _tint = Part<UIElement>(PartTint);
         _solid = Part<UIElement>(PartSolid);
         _rim = Part<UIElement>(PartRim);
         if (_blur == null)
         {
            _blur = new BlurEffect { KernelType = KernelType.Gaussian, RenderingBias = RenderingBias.Performance, Radius = BlurRadius };
         }
         if (_shaderEffect == null)
         {
            _shaderEffect = new LiquidGlassEffect();
         }
         _clipSize = Size.Empty;
         UpdateGeometry();
         RefreshMode();
      }
      /// <inheritdoc />
      protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
      {
         base.OnRenderSizeChanged(sizeInfo);
         UpdateGeometry();
         if (LiquidGlassModeResolver.HasArea(ActualWidth, ActualHeight) != _hasArea)
         {
            RefreshMode();
         }
      }
      /// <inheritdoc />
      protected override void OnDpiChanged(DpiScale oldDpi, DpiScale newDpi)
      {
         base.OnDpiChanged(oldDpi, newDpi);
         UpdateShaderConstants();
      }
      /// <summary>Marks the glass as loaded: registers it with <see cref="GlassEnvironment"/> and picks the mode.</summary>
      internal void OnHostLoaded()
      {
         _hostState = HostState.Loaded;
         if (!_registered)
         {
            GlassEnvironment.Register(this);
            _registered = true;
         }
         RefreshMode();
      }
      /// <summary>Marks the glass as unloaded: unregisters it and drops the brush, the effects and the layout subscription.</summary>
      internal void OnHostUnloaded()
      {
         _hostState = HostState.Unloaded;
         if (_registered)
         {
            GlassEnvironment.Unregister(this);
            _registered = false;
         }
         Detach();
      }
      /// <summary>Queues one <see cref="RefreshMode"/> at background priority. Further calls before it runs are merged into it.</summary>
      internal void QueueModeRefresh()
      {
         Dispatcher dispatcher = Dispatcher;
         if (dispatcher == null || dispatcher.HasShutdownStarted)
         {
            return;
         }
         if (Interlocked.Exchange(ref _refreshQueued, 1) == 1)
         {
            return;
         }
         dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(RefreshMode));
      }
      /// <summary>Reads the environment and the source, picks the mode, shows the parts it needs and attaches or detaches the backdrop.</summary>
      internal void RefreshMode()
      {
         Interlocked.Exchange(ref _refreshQueued, 0);
         _highContrast = GlassEnvironment.HighContrastReader();
         _transparency = GlassEnvironment.TransparencyReader();
         _software = GlassEnvironment.SoftwareRenderingReader();
         SourceState source = ValidateSource();
         _sourceValid = source == SourceState.Valid && _backdrop != null;
         _hasArea = LiquidGlassModeResolver.HasArea(ActualWidth, ActualHeight);
         _mode = ResolveMode();
         ApplyPartVisibility();
         bool canAttach = CanAttach;
         if ((_mode == LiquidGlassRenderMode.Full || _mode == LiquidGlassRenderMode.Frosted) && canAttach)
         {
            Attach();
            return;
         }
         Detach();
         if (source == SourceState.Waiting && canAttach && _mode != LiquidGlassRenderMode.Solid)
         {
            _waitingForSource = true;
            SubscribeLayout();
         }
      }
      private bool CanAttach => _hostState != HostState.Unloaded && Visibility == Visibility.Visible && (_hostState == HostState.NotLoaded || IsVisible);
      private bool ShaderAvailable => _shaderEffect != null && _refraction != null && LiquidGlassEffect.IsAvailable;
      private LiquidGlassRenderMode ResolveMode()
      {
         return LiquidGlassModeResolver.Resolve(_highContrast, _transparency, _software, _sourceValid, _hasArea, ShaderAvailable,
            RefractionDepth, BezelWidth, RimIntensity);
      }
      private SourceState ValidateSource()
      {
         UIElement source = BackdropSource;
         if (source == null)
         {
            return SourceState.None;
         }
         if (ReferenceEquals(source, this) || source.IsAncestorOf(this) || IsAncestorOf(source))
         {
            UrbanTrace.WarnOnce(this, "LiquidGlass.Source", "BackdropSource must be a separate layer behind the glass, not one that contains it.");
            return SourceState.Cycle;
         }
         if (FindCommonVisualAncestor(source) == null)
         {
            UrbanTrace.VerboseOnce(this, "LiquidGlass.SourceWaiting", "BackdropSource is not in the same visual tree yet. The glass waits for it.");
            return SourceState.Waiting;
         }
         return SourceState.Valid;
      }
      private void Attach()
      {
         if (_brush == null)
         {
            _brush = new VisualBrush
            {
               ViewboxUnits = BrushMappingMode.Absolute,
               ViewportUnits = BrushMappingMode.RelativeToBoundingBox,
               Viewport = new Rect(0, 0, 1, 1),
               Stretch = Stretch.Fill,
               TileMode = TileMode.None,
               AutoLayoutContent = false
            };
            RenderOptions.SetCachingHint(_brush, CachingHint.Cache);
            RenderOptions.SetCacheInvalidationThresholdMinimum(_brush, 0.5);
            RenderOptions.SetCacheInvalidationThresholdMaximum(_brush, 2.0);
         }
         UIElement source = BackdropSource;
         if (!ReferenceEquals(_brush.Visual, source))
         {
            _brush.Visual = source;
         }
         if (!ReferenceEquals(_backdrop.Fill, _brush))
         {
            _backdrop.Fill = _brush;
         }
         ApplyEffects();
         _waitingForSource = false;
         SubscribeLayout();
         UpdateViewbox();
      }
      private void Detach()
      {
         if (_backdrop != null)
         {
            if (_backdrop.Fill != null)
            {
               _backdrop.Fill = null;
            }
            if (_backdrop.Effect != null)
            {
               _backdrop.Effect = null;
            }
         }
         if (_refraction != null && _refraction.Effect != null)
         {
            _refraction.Effect = null;
         }
         if (_brush != null && _brush.Visual != null)
         {
            _brush.Visual = null;
         }
         _waitingForSource = false;
         UnsubscribeLayout();
      }
      private void ApplyEffects()
      {
         if (_backdrop != null)
         {
            Effect blur = BlurRadius > 0 ? _blur : null;
            if (!ReferenceEquals(_backdrop.Effect, blur))
            {
               _backdrop.Effect = blur;
            }
         }
         if (_refraction != null)
         {
            Effect shader = _mode == LiquidGlassRenderMode.Full ? _shaderEffect : null;
            if (!ReferenceEquals(_refraction.Effect, shader))
            {
               _refraction.Effect = shader;
            }
         }
      }
      private void ApplyPartVisibility()
      {
         bool solid = _mode == LiquidGlassRenderMode.Solid;
         SetVisible(_backdropHost, _mode == LiquidGlassRenderMode.Full || _mode == LiquidGlassRenderMode.Frosted);
         SetVisible(_tint, !solid);
         SetVisible(_rim, !solid);
         SetVisible(_solid, solid);
      }
      private void SubscribeLayout()
      {
         if (!_trackingLayout)
         {
            LayoutUpdated += OnLayoutUpdated;
            _trackingLayout = true;
         }
      }
      private void UnsubscribeLayout()
      {
         if (_trackingLayout)
         {
            LayoutUpdated -= OnLayoutUpdated;
            _trackingLayout = false;
         }
      }
      private void OnLayoutUpdated(object sender, EventArgs e)
      {
         if (_waitingForSource)
         {
            UIElement source = BackdropSource;
            if (source != null && FindCommonVisualAncestor(source) != null)
            {
               RefreshMode();
            }
            return;
         }
         UpdateViewbox();
      }
      private void UpdateViewbox()
      {
         UIElement source = BackdropSource;
         if (_brush == null || source == null || !ReferenceEquals(_brush.Visual, source))
         {
            return;
         }
         double pad = LiquidGlassLayout.Padding(BlurRadius);
         Rect viewbox;
         try
         {
            viewbox = TransformToVisual(source).TransformBounds(new Rect(-pad, -pad, ActualWidth + 2 * pad, ActualHeight + 2 * pad));
         }
         catch (InvalidOperationException ex)
         {
            UrbanTrace.VerboseOnce(this, "LiquidGlass.Transform", "The glass could not be placed over its source this time: " + ex.Message);
            return;
         }
         if (LiquidGlassLayout.NearlyEqual(viewbox, _brush.Viewbox, ViewboxEpsilon))
         {
            return;
         }
         _brush.Viewbox = viewbox;
         _viewboxUpdateCount++;
      }
      private void OnBlurChanged()
      {
         double radius = BlurRadius;
         if (_blur != null && _blur.Radius != radius)
         {
            _blur.Radius = radius;
         }
         UpdateGeometry();
         if (_brush != null && _brush.Visual != null)
         {
            ApplyEffects();
            UpdateViewbox();
         }
      }
      private static void OnShaderInputChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         var glass = (LiquidGlass)d;
         glass.UpdateShaderConstants();
         if (glass._mode != glass.ResolveMode())
         {
            glass.RefreshMode();
         }
      }
      private void UpdateGeometry()
      {
         Size size = RenderSize;
         CornerRadius radius = CornerRadius;
         if (_backdropHost != null && (_clipSize != size || _clipRadius != radius))
         {
            _backdropHost.Clip = RoundedRectGeometry.Create(size, radius);
            _clipSize = size;
            _clipRadius = radius;
         }
         if (_refraction != null)
         {
            var margin = new Thickness(-LiquidGlassLayout.Padding(BlurRadius));
            if (_refraction.Margin != margin)
            {
               _refraction.Margin = margin;
            }
         }
         UpdateShaderConstants();
      }
      private void UpdateShaderConstants()
      {
         if (_shaderEffect == null)
         {
            return;
         }
         Size size = RenderSize;
         LiquidGlassShape shape = LiquidGlassLayout.ClampShape(size, CornerRadius, BezelWidth, RefractionDepth);
         Point4D geometry = LiquidGlassLayout.GeometryConstant(size, LiquidGlassLayout.Padding(BlurRadius));
         Point4D shapeConstant = LiquidGlassLayout.ShapeConstant(shape, VisualTreeHelper.GetDpi(this).DpiScaleX, RimIntensity);
         Point4D radii = LiquidGlassLayout.RadiiConstant(shape);
         if (_shaderEffect.Geometry != geometry)
         {
            _shaderEffect.Geometry = geometry;
         }
         if (_shaderEffect.Shape != shapeConstant)
         {
            _shaderEffect.Shape = shapeConstant;
         }
         if (_shaderEffect.Radii != radii)
         {
            _shaderEffect.Radii = radii;
         }
      }
      private void OnLoaded(object sender, RoutedEventArgs e)
      {
         OnHostLoaded();
      }
      private void OnUnloaded(object sender, RoutedEventArgs e)
      {
         OnHostUnloaded();
      }
      private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
      {
         if (_hostState != HostState.Loaded)
         {
            return;
         }
         if ((bool)e.NewValue)
         {
            RefreshMode();
         }
         else
         {
            Detach();
         }
      }
      private T Part<T>(string name) where T : class
      {
         var part = GetTemplateChild(name) as T;
         if (part == null)
         {
            UrbanTrace.VerboseOnce(this, "LiquidGlass.Part." + name, "The template has no " + name + ". The feature that needs it is off.");
         }
         return part;
      }
      private static void SetVisible(UIElement element, bool visible)
      {
         if (element == null)
         {
            return;
         }
         Visibility value = visible ? Visibility.Visible : Visibility.Collapsed;
         if (element.Visibility != value)
         {
            element.Visibility = value;
         }
      }
      private static bool IsFinite(object value)
      {
         return value is double number && !double.IsNaN(number) && !double.IsInfinity(number);
      }
      private static object Clamp(object value, double min, double max)
      {
         double number = (double)value;
         return number < min ? min : number > max ? max : number;
      }
      private static bool IsValidCornerRadius(object value)
      {
         var radius = (CornerRadius)value;
         return IsValidLength(radius.TopLeft) && IsValidLength(radius.TopRight) && IsValidLength(radius.BottomRight) && IsValidLength(radius.BottomLeft);
      }
      private static bool IsValidLength(double value)
      {
         return !double.IsNaN(value) && !double.IsInfinity(value) && value >= 0;
      }
   }
}
