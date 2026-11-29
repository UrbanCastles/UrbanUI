using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Controls
{
   /// <summary>A circular progress indicator, determinate or indeterminate.</summary>
   [TemplatePart(Name = PartArc, Type = typeof(Path))]
   public class ProgressRing : RangeBase
   {
      private const string PartArc = "PART_Arc";
      private Path _arc;
      private RotateTransform _rotation;
      static ProgressRing()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(ProgressRing), new FrameworkPropertyMetadata(typeof(ProgressRing)));
         MaximumProperty.OverrideMetadata(typeof(ProgressRing), new FrameworkPropertyMetadata(100.0));
         WidthProperty.OverrideMetadata(typeof(ProgressRing), new FrameworkPropertyMetadata(32.0));
         HeightProperty.OverrideMetadata(typeof(ProgressRing), new FrameworkPropertyMetadata(32.0));
         FocusableProperty.OverrideMetadata(typeof(ProgressRing), new FrameworkPropertyMetadata(false));
      }
      /// <summary>Creates an indeterminate ring.</summary>
      public ProgressRing()
      {
         Loaded += (s, e) => UpdateAnimation();
         Unloaded += (s, e) => UpdateAnimation();
         IsVisibleChanged += (s, e) => UpdateAnimation();
      }
      #region DP: IsIndeterminate
      /// <summary>Identifies the <see cref="IsIndeterminate"/> dependency property.</summary>
      public static readonly DependencyProperty IsIndeterminateProperty =
         DependencyProperty.Register(nameof(IsIndeterminate), typeof(bool), typeof(ProgressRing), new PropertyMetadata(true, OnModeChanged));
      /// <summary>Gets or sets whether the ring spins without showing a value. The default is true.</summary>
      public bool IsIndeterminate
      {
         get => (bool)GetValue(IsIndeterminateProperty);
         set => SetValue(IsIndeterminateProperty, value);
      }
      #endregion DP: IsIndeterminate
      #region DP: IsActive
      /// <summary>Identifies the <see cref="IsActive"/> dependency property.</summary>
      public static readonly DependencyProperty IsActiveProperty =
         DependencyProperty.Register(nameof(IsActive), typeof(bool), typeof(ProgressRing), new PropertyMetadata(true, OnModeChanged));
      /// <summary>Gets or sets whether the ring is shown and animating. When false the ring is collapsed.</summary>
      public bool IsActive
      {
         get => (bool)GetValue(IsActiveProperty);
         set => SetValue(IsActiveProperty, value);
      }
      #endregion DP: IsActive
      #region DP: RingThickness
      /// <summary>Identifies the <see cref="RingThickness"/> dependency property.</summary>
      public static readonly DependencyProperty RingThicknessProperty =
         DependencyProperty.Register(nameof(RingThickness), typeof(double), typeof(ProgressRing), new PropertyMetadata(4.0, OnModeChanged), IsValidThickness);
      /// <summary>Gets or sets the stroke thickness. It is drawn at most half the diameter.</summary>
      public double RingThickness
      {
         get => (double)GetValue(RingThicknessProperty);
         set => SetValue(RingThicknessProperty, value);
      }
      #endregion DP: RingThickness
      private static bool IsValidThickness(object value)
      {
         double thickness = (double)value;
         return !double.IsNaN(thickness) && !double.IsInfinity(thickness) && thickness >= 0;
      }
      private static void OnModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         var ring = (ProgressRing)d;
         ring.UpdateArc();
         ring.UpdateAnimation();
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         StopAnimation();
         _arc = GetTemplateChild(PartArc) as Path;
         _rotation = null;
         if (_arc != null)
         {
            _rotation = new RotateTransform(0);
            _arc.RenderTransformOrigin = new Point(0.5, 0.5);
            _arc.RenderTransform = _rotation;
         }
         else
         {
            UrbanTrace.Verbose("ProgressRing", "Template is missing PART_Arc.");
         }
         UpdateArc();
         UpdateAnimation();
      }
      /// <inheritdoc />
      protected override void OnValueChanged(double oldValue, double newValue)
      {
         base.OnValueChanged(oldValue, newValue);
         UpdateArc();
      }
      /// <inheritdoc />
      protected override void OnMinimumChanged(double oldMinimum, double newMinimum)
      {
         base.OnMinimumChanged(oldMinimum, newMinimum);
         UpdateArc();
      }
      /// <inheritdoc />
      protected override void OnMaximumChanged(double oldMaximum, double newMaximum)
      {
         base.OnMaximumChanged(oldMaximum, newMaximum);
         UpdateArc();
      }
      /// <inheritdoc />
      protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
      {
         base.OnRenderSizeChanged(sizeInfo);
         UpdateArc();
      }
      /// <inheritdoc />
      protected override AutomationPeer OnCreateAutomationPeer()
      {
         return new ProgressRingAutomationPeer(this);
      }
      internal double Fraction
      {
         get
         {
            if (IsIndeterminate)
            {
               return 0.25;
            }
            double range = Maximum - Minimum;
            return range <= 0 ? 0 : (Value - Minimum) / range;
         }
      }
      private void UpdateArc()
      {
         if (_arc == null)
         {
            return;
         }
         double diameter = Math.Min(double.IsNaN(Width) ? ActualWidth : Width, double.IsNaN(Height) ? ActualHeight : Height);
         _arc.StrokeThickness = RingThickness;
         _arc.Data = ArcGeometryBuilder.Build(diameter, RingThickness, Fraction);
      }
      private bool ShouldAnimate => IsLoaded && IsVisible && IsActive && IsIndeterminate && UrbanMotion.IsEnabled;
      private void UpdateAnimation()
      {
         if (_rotation == null)
         {
            return;
         }
         if (!ShouldAnimate)
         {
            StopAnimation();
            return;
         }
         var spin = new DoubleAnimation(0, 360, new Duration(TimeSpan.FromSeconds(1.2)))
         {
            RepeatBehavior = RepeatBehavior.Forever
         };
         _rotation.BeginAnimation(RotateTransform.AngleProperty, spin);
      }
      private void StopAnimation()
      {
         if (_rotation != null)
         {
            _rotation.BeginAnimation(RotateTransform.AngleProperty, null);
            _rotation.Angle = 0;
         }
      }
   }
   internal sealed class ProgressRingAutomationPeer : RangeBaseAutomationPeer, IRangeValueProvider
   {
      internal ProgressRingAutomationPeer(ProgressRing owner) : base(owner)
      {
      }
      protected override string GetClassNameCore()
      {
         return nameof(ProgressRing);
      }
      protected override AutomationControlType GetAutomationControlTypeCore()
      {
         return AutomationControlType.ProgressBar;
      }
      public override object GetPattern(PatternInterface patternInterface)
      {
         return patternInterface == PatternInterface.RangeValue ? this : base.GetPattern(patternInterface);
      }
      private ProgressRing Ring => (ProgressRing)Owner;
      double IRangeValueProvider.Value => Ring.Value;
      bool IRangeValueProvider.IsReadOnly => true;
      double IRangeValueProvider.Maximum => Ring.Maximum;
      double IRangeValueProvider.Minimum => Ring.Minimum;
      double IRangeValueProvider.LargeChange => double.NaN;
      double IRangeValueProvider.SmallChange => double.NaN;
      void IRangeValueProvider.SetValue(double value)
      {
         throw new InvalidOperationException("A ProgressRing is read-only.");
      }
   }
}
