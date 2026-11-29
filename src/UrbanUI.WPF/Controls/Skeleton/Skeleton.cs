using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Controls
{
   /// <summary>The outline of a <see cref="Skeleton"/> placeholder.</summary>
   public enum SkeletonShape
   {
      /// <summary>A rectangle with the control's corner radius.</summary>
      Rectangle = 0,
      /// <summary>A circle or pill, as round as the size allows.</summary>
      Circle = 1,
      /// <summary>A short, low bar that stands for a line of text.</summary>
      TextLine = 2
   }
   /// <summary>A loading placeholder with an optional shimmer.</summary>
   [TemplatePart(Name = PartFill, Type = typeof(Border))]
   public class Skeleton : Control
   {
      private const string PartFill = "PART_Fill";
      private Border _fill;
      private LinearGradientBrush _brush;
      private TranslateTransform _shift;
      private GradientStop _stopStart;
      private GradientStop _stopMiddle;
      private GradientStop _stopEnd;
      static Skeleton()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(Skeleton), new FrameworkPropertyMetadata(typeof(Skeleton)));
         FocusableProperty.OverrideMetadata(typeof(Skeleton), new FrameworkPropertyMetadata(false));
      }
      /// <summary>Creates an active rectangular skeleton.</summary>
      public Skeleton()
      {
         Loaded += OnLoaded;
         Unloaded += OnUnloaded;
         IsVisibleChanged += (s, e) => UpdateAnimation();
      }
      #region DP: IsActive
      /// <summary>Identifies the <see cref="IsActive"/> dependency property.</summary>
      public static readonly DependencyProperty IsActiveProperty =
         DependencyProperty.Register(nameof(IsActive), typeof(bool), typeof(Skeleton), new PropertyMetadata(true, OnStateChanged));
      /// <summary>Gets or sets whether the shimmer runs.</summary>
      public bool IsActive
      {
         get => (bool)GetValue(IsActiveProperty);
         set => SetValue(IsActiveProperty, value);
      }
      #endregion DP: IsActive
      #region DP: Shape
      /// <summary>Identifies the <see cref="Shape"/> dependency property.</summary>
      public static readonly DependencyProperty ShapeProperty =
         DependencyProperty.Register(nameof(Shape), typeof(SkeletonShape), typeof(Skeleton),
            new PropertyMetadata(SkeletonShape.Rectangle, OnShapeChanged), value => Enum.IsDefined(typeof(SkeletonShape), value));
      /// <summary>Gets or sets the outline.</summary>
      public SkeletonShape Shape
      {
         get => (SkeletonShape)GetValue(ShapeProperty);
         set => SetValue(ShapeProperty, value);
      }
      #endregion DP: Shape
      #region DP: CornerRadius
      /// <summary>Identifies the <see cref="CornerRadius"/> dependency property.</summary>
      public static readonly DependencyProperty CornerRadiusProperty =
         DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(Skeleton), new PropertyMetadata(new CornerRadius(4), OnShapeChanged));
      /// <summary>Gets or sets the corner radius used by the rectangle and text line shapes.</summary>
      public CornerRadius CornerRadius
      {
         get => (CornerRadius)GetValue(CornerRadiusProperty);
         set => SetValue(CornerRadiusProperty, value);
      }
      #endregion DP: CornerRadius
      private static void OnStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((Skeleton)d).UpdateAnimation();
      }
      private static void OnShapeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((Skeleton)d).UpdateShape();
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         StopAnimation();
         _fill = GetTemplateChild(PartFill) as Border;
         _brush = null;
         _shift = null;
         if (_fill == null)
         {
            UrbanTrace.Verbose("Skeleton", "Template is missing PART_Fill.");
            return;
         }
         _shift = new TranslateTransform(-1, 0);
         _stopStart = new GradientStop(Colors.Transparent, 0);
         _stopMiddle = new GradientStop(Colors.Transparent, 0.5);
         _stopEnd = new GradientStop(Colors.Transparent, 1);
         _brush = new LinearGradientBrush
         {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(1, 0),
            RelativeTransform = _shift
         };
         _brush.GradientStops.Add(_stopStart);
         _brush.GradientStops.Add(_stopMiddle);
         _brush.GradientStops.Add(_stopEnd);
         _fill.Background = _brush;
         UpdateColors();
         UpdateShape();
         UpdateAnimation();
      }
      /// <inheritdoc />
      protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
      {
         base.OnRenderSizeChanged(sizeInfo);
         UpdateShape();
      }
      /// <inheritdoc />
      protected override AutomationPeer OnCreateAutomationPeer()
      {
         return new SkeletonAutomationPeer(this);
      }
      private void OnLoaded(object sender, RoutedEventArgs e)
      {
         ThemeManager.ThemeChanged -= OnThemeChanged;
         ThemeManager.ThemeChanged += OnThemeChanged;
         UpdateColors();
         UpdateAnimation();
      }
      private void OnUnloaded(object sender, RoutedEventArgs e)
      {
         ThemeManager.ThemeChanged -= OnThemeChanged;
         UpdateAnimation();
      }
      private void OnThemeChanged(object sender, ThemeChangedEventArgs e)
      {
         if (Dispatcher.CheckAccess())
         {
            UpdateColors();
         }
         else
         {
            Dispatcher.BeginInvoke(new Action(UpdateColors));
         }
      }
      private Color ResolveColor(string key, Color fallback)
      {
         return TryFindResource(key) is Color color ? color : fallback;
      }
      private void UpdateColors()
      {
         if (_brush == null)
         {
            return;
         }
         Color baseColor = ResolveColor("UrbanUI.Color.Skeleton.Base", Color.FromRgb(0x2E, 0x2E, 0x2E));
         Color highlight = ResolveColor("UrbanUI.Color.Skeleton.Highlight", Color.FromRgb(0x3A, 0x3A, 0x3A));
         _stopStart.Color = baseColor;
         _stopMiddle.Color = IsActive ? highlight : baseColor;
         _stopEnd.Color = baseColor;
      }
      private void UpdateShape()
      {
         if (_fill == null)
         {
            return;
         }
         if (Shape == SkeletonShape.Circle)
         {
            double side = Math.Min(ActualWidth, ActualHeight);
            _fill.CornerRadius = new CornerRadius(side > 0 ? side / 2 : 0);
         }
         else
         {
            _fill.CornerRadius = CornerRadius;
         }
      }
      private bool ShouldAnimate => _shift != null && IsLoaded && IsVisible && IsActive && UrbanMotion.IsEnabled;
      private void UpdateAnimation()
      {
         UpdateColors();
         if (!ShouldAnimate)
         {
            StopAnimation();
            return;
         }
         var sweep = new DoubleAnimation(-1, 1, new Duration(TimeSpan.FromSeconds(1.4)))
         {
            RepeatBehavior = RepeatBehavior.Forever
         };
         _shift.BeginAnimation(TranslateTransform.XProperty, sweep);
      }
      private void StopAnimation()
      {
         if (_shift != null)
         {
            _shift.BeginAnimation(TranslateTransform.XProperty, null);
            _shift.X = -1;
         }
      }
   }
   internal sealed class SkeletonAutomationPeer : FrameworkElementAutomationPeer
   {
      internal SkeletonAutomationPeer(Skeleton owner) : base(owner)
      {
      }
      protected override string GetClassNameCore()
      {
         return nameof(Skeleton);
      }
      protected override AutomationControlType GetAutomationControlTypeCore()
      {
         return AutomationControlType.Custom;
      }
      protected override string GetNameCore()
      {
         string name = base.GetNameCore();
         if (!string.IsNullOrEmpty(name))
         {
            return name;
         }
         return ((Skeleton)Owner).TryFindResource("UrbanUI.String.Loading") as string ?? "Loading";
      }
      protected override bool IsKeyboardFocusableCore()
      {
         return false;
      }
   }
}
