using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Controls
{
   /// <summary>
   /// An expander with a themed header, an arrow that can sit on either side, customizable brushes, padding and corner radius,
   /// and an animated expand and collapse. It derives from <see cref="System.Windows.Controls.Expander"/>, so <c>IsExpanded</c>,
   /// <c>Header</c>, <c>ExpandDirection</c> and the <c>Expanded</c> and <c>Collapsed</c> events work as usual. Unset appearance
   /// properties resolve to theme tokens. The animation follows <see cref="ThemeManager.AnimationsEnabled"/>.
   /// </summary>
   public class Expander : System.Windows.Controls.Expander
   {
      /// <summary>The name of the header toggle button in the template.</summary>
      internal const string HeaderTogglePart = "PART_HeaderToggle";
      /// <summary>The name of the element that is clipped and animated in the template.</summary>
      internal const string ExpandHostPart = "PART_ExpandHost";
      private FrameworkElement _headerToggle;
      private FrameworkElement _expandHost;
      private int _animationVersion;
      static Expander()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(Expander), new FrameworkPropertyMetadata(typeof(Expander)));
      }
      #region DP: HeaderBackground
      /// <summary>Identifies the <see cref="HeaderBackground"/> dependency property.</summary>
      public static readonly DependencyProperty HeaderBackgroundProperty = ExpanderAssist.HeaderBackgroundProperty.AddOwner(typeof(Expander));
      /// <summary>Gets or sets the background of the header row.</summary>
      public Brush HeaderBackground
      {
         get => (Brush)GetValue(HeaderBackgroundProperty);
         set => SetValue(HeaderBackgroundProperty, value);
      }
      #endregion DP: HeaderBackground
      #region DP: HeaderForeground
      /// <summary>Identifies the <see cref="HeaderForeground"/> dependency property.</summary>
      public static readonly DependencyProperty HeaderForegroundProperty = ExpanderAssist.HeaderForegroundProperty.AddOwner(typeof(Expander));
      /// <summary>Gets or sets the foreground of the header content.</summary>
      public Brush HeaderForeground
      {
         get => (Brush)GetValue(HeaderForegroundProperty);
         set => SetValue(HeaderForegroundProperty, value);
      }
      #endregion DP: HeaderForeground
      #region DP: HeaderHoverBackground
      /// <summary>Identifies the <see cref="HeaderHoverBackground"/> dependency property.</summary>
      public static readonly DependencyProperty HeaderHoverBackgroundProperty = ExpanderAssist.HeaderHoverBackgroundProperty.AddOwner(typeof(Expander));
      /// <summary>Gets or sets the header background while the pointer is over it.</summary>
      public Brush HeaderHoverBackground
      {
         get => (Brush)GetValue(HeaderHoverBackgroundProperty);
         set => SetValue(HeaderHoverBackgroundProperty, value);
      }
      #endregion DP: HeaderHoverBackground
      #region DP: HeaderPressedBackground
      /// <summary>Identifies the <see cref="HeaderPressedBackground"/> dependency property.</summary>
      public static readonly DependencyProperty HeaderPressedBackgroundProperty = ExpanderAssist.HeaderPressedBackgroundProperty.AddOwner(typeof(Expander));
      /// <summary>Gets or sets the header background while it is pressed.</summary>
      public Brush HeaderPressedBackground
      {
         get => (Brush)GetValue(HeaderPressedBackgroundProperty);
         set => SetValue(HeaderPressedBackgroundProperty, value);
      }
      #endregion DP: HeaderPressedBackground
      #region DP: ArrowBrush
      /// <summary>Identifies the <see cref="ArrowBrush"/> dependency property.</summary>
      public static readonly DependencyProperty ArrowBrushProperty = ExpanderAssist.ArrowBrushProperty.AddOwner(typeof(Expander));
      /// <summary>Gets or sets the brush of the arrow.</summary>
      public Brush ArrowBrush
      {
         get => (Brush)GetValue(ArrowBrushProperty);
         set => SetValue(ArrowBrushProperty, value);
      }
      #endregion DP: ArrowBrush
      #region DP: ArrowPosition
      /// <summary>Identifies the <see cref="ArrowPosition"/> dependency property.</summary>
      public static readonly DependencyProperty ArrowPositionProperty = ExpanderAssist.ArrowPositionProperty.AddOwner(typeof(Expander));
      /// <summary>Gets or sets the side of the header that holds the arrow.</summary>
      public ExpanderArrowPosition ArrowPosition
      {
         get => (ExpanderArrowPosition)GetValue(ArrowPositionProperty);
         set => SetValue(ArrowPositionProperty, value);
      }
      #endregion DP: ArrowPosition
      #region DP: ContentBackground
      /// <summary>Identifies the <see cref="ContentBackground"/> dependency property.</summary>
      public static readonly DependencyProperty ContentBackgroundProperty = ExpanderAssist.ContentBackgroundProperty.AddOwner(typeof(Expander));
      /// <summary>Gets or sets the background behind the expanded content.</summary>
      public Brush ContentBackground
      {
         get => (Brush)GetValue(ContentBackgroundProperty);
         set => SetValue(ContentBackgroundProperty, value);
      }
      #endregion DP: ContentBackground
      #region DP: CornerRadius
      /// <summary>Identifies the <see cref="CornerRadius"/> dependency property.</summary>
      public static readonly DependencyProperty CornerRadiusProperty = ExpanderAssist.CornerRadiusProperty.AddOwner(typeof(Expander));
      /// <summary>Gets or sets the corner radius of the border and the header.</summary>
      public CornerRadius CornerRadius
      {
         get => (CornerRadius)GetValue(CornerRadiusProperty);
         set => SetValue(CornerRadiusProperty, value);
      }
      #endregion DP: CornerRadius
      #region DP: HeaderPadding
      /// <summary>Identifies the <see cref="HeaderPadding"/> dependency property.</summary>
      public static readonly DependencyProperty HeaderPaddingProperty = ExpanderAssist.HeaderPaddingProperty.AddOwner(typeof(Expander));
      /// <summary>Gets or sets the padding of the header row.</summary>
      public Thickness HeaderPadding
      {
         get => (Thickness)GetValue(HeaderPaddingProperty);
         set => SetValue(HeaderPaddingProperty, value);
      }
      #endregion DP: HeaderPadding
      #region DP: ContentPadding
      /// <summary>Identifies the <see cref="ContentPadding"/> dependency property.</summary>
      public static readonly DependencyProperty ContentPaddingProperty = ExpanderAssist.ContentPaddingProperty.AddOwner(typeof(Expander));
      /// <summary>Gets or sets the padding around the expanded content.</summary>
      public Thickness ContentPadding
      {
         get => (Thickness)GetValue(ContentPaddingProperty);
         set => SetValue(ContentPaddingProperty, value);
      }
      #endregion DP: ContentPadding
      #region DP: IsAnimated
      /// <summary>Identifies the <see cref="IsAnimated"/> dependency property.</summary>
      public static readonly DependencyProperty IsAnimatedProperty = ExpanderAssist.IsAnimatedProperty.AddOwner(typeof(Expander));
      /// <summary>Gets or sets whether expanding and collapsing is animated. Only <see cref="Expander"/> animates; a stock expander ignores it.</summary>
      public bool IsAnimated
      {
         get => (bool)GetValue(IsAnimatedProperty);
         set => SetValue(IsAnimatedProperty, value);
      }
      #endregion DP: IsAnimated
      #region DP: AnimationDuration
      /// <summary>Identifies the <see cref="AnimationDuration"/> dependency property.</summary>
      public static readonly DependencyProperty AnimationDurationProperty = ExpanderAssist.AnimationDurationProperty.AddOwner(typeof(Expander));
      /// <summary>Gets or sets the duration of the expand and collapse animation. Only <see cref="Expander"/> animates; a stock expander ignores it.</summary>
      public Duration AnimationDuration
      {
         get => (Duration)GetValue(AnimationDurationProperty);
         set => SetValue(AnimationDurationProperty, value);
      }
      #endregion DP: AnimationDuration
      /// <summary>Gets whether an expand or collapse animation is running.</summary>
      internal bool IsAnimating { get; private set; }
      /// <summary>Gets whether a key toggles the expander when its header has the focus.</summary>
      internal static bool IsToggleKey(Key key)
      {
         return key == Key.Enter || key == Key.Space;
      }
      /// <inheritdoc/>
      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         _headerToggle = GetTemplateChild(HeaderTogglePart) as FrameworkElement;
         _expandHost = GetTemplateChild(ExpandHostPart) as FrameworkElement;
      }
      /// <inheritdoc/>
      protected override void OnKeyDown(KeyEventArgs e)
      {
         base.OnKeyDown(e);
         // Space is handled by the header toggle button itself; Enter is added here.
         if (!e.Handled && e.Key == Key.Enter && _headerToggle != null && ReferenceEquals(e.OriginalSource, _headerToggle))
         {
            IsExpanded = !IsExpanded;
            e.Handled = true;
         }
      }
      /// <inheritdoc/>
      protected override void OnExpanded()
      {
         base.OnExpanded();
         Run(true);
      }
      /// <inheritdoc/>
      protected override void OnCollapsed()
      {
         base.OnCollapsed();
         Run(false);
      }
      private bool IsHorizontalAxis => ExpandDirection == ExpandDirection.Left || ExpandDirection == ExpandDirection.Right;
      private void Run(bool expanding)
      {
         FrameworkElement host = _expandHost;
         if (host == null || !IsLoaded || !IsAnimated)
         {
            Cancel(host);
            return;
         }
         DependencyProperty sizeProperty = IsHorizontalAxis ? WidthProperty : HeightProperty;
         Cancel(host);
         int version = _animationVersion;
         double from;
         double to;
         // The template trigger shows the host on expand and hides it on collapse. A local value keeps it visible while it moves.
         host.Visibility = Visibility.Visible;
         if (expanding)
         {
            host.ClearValue(sizeProperty);
            host.Measure(new Size(
               IsHorizontalAxis || ActualWidth <= 0 ? double.PositiveInfinity : ActualWidth,
               IsHorizontalAxis && ActualHeight > 0 ? ActualHeight : double.PositiveInfinity));
            from = 0;
            to = IsHorizontalAxis ? host.DesiredSize.Width : host.DesiredSize.Height;
         }
         else
         {
            from = IsHorizontalAxis ? host.ActualWidth : host.ActualHeight;
            to = 0;
         }
         IsAnimating = true;
         host.SetValue(sizeProperty, from);
         UrbanMotion.Animate(host, sizeProperty, to, AnimationDuration, null, () =>
         {
            if (version != _animationVersion)
            {
               return;
            }
            Cancel(host);
         });
      }
      private void Cancel(FrameworkElement host)
      {
         _animationVersion++;
         IsAnimating = false;
         if (host == null)
         {
            return;
         }
         host.BeginAnimation(WidthProperty, null);
         host.BeginAnimation(HeightProperty, null);
         host.ClearValue(WidthProperty);
         host.ClearValue(HeightProperty);
         host.ClearValue(VisibilityProperty);
      }
   }
}
