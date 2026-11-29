using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Controls
{
   /// <summary>
   /// Expands an UrbanUI scroll bar while the pointer is over it or its thumb is dragged, and collapses it afterwards. The thumb
   /// grows from <c>UrbanUI.Size.ScrollBar.Thumb</c> to <c>UrbanUI.Size.ScrollBar.Thumb.Expanded</c>, and the track and the line
   /// arrows fade in. Motion follows <see cref="ThemeManager.AnimationsEnabled"/>; with it off the bar changes at once.
   /// The <c>UrbanUI.Style.ScrollBar</c> style turns it on.
   /// </summary>
   internal static class ScrollBarMotion
   {
      internal const string TrackBackgroundPart = "TrackBackground";
      internal const string DecreaseButtonPart = "DecreaseButton";
      internal const string IncreaseButtonPart = "IncreaseButton";
      private const string ThumbSizeKey = "UrbanUI.Size.ScrollBar.Thumb";
      private const string ExpandedThumbSizeKey = "UrbanUI.Size.ScrollBar.Thumb.Expanded";
      private const string ExpandDurationKey = "UrbanUI.Duration.ScrollBar.Expand";
      private const string CollapseDurationKey = "UrbanUI.Duration.ScrollBar.Collapse";
      private static readonly string[] FadingParts = { TrackBackgroundPart, DecreaseButtonPart, IncreaseButtonPart };
      #region DP: IsEnabled
      /// <summary>Identifies the IsEnabled attached property.</summary>
      public static readonly DependencyProperty IsEnabledProperty = DependencyProperty.RegisterAttached(
         "IsEnabled",
         typeof(bool),
         typeof(ScrollBarMotion),
         new PropertyMetadata(false, OnIsEnabledChanged));
      /// <summary>Gets whether the scroll bar expands under the pointer.</summary>
      public static bool GetIsEnabled(DependencyObject element)
      {
         return (bool)element.GetValue(IsEnabledProperty);
      }
      /// <summary>Sets whether the scroll bar expands under the pointer.</summary>
      public static void SetIsEnabled(DependencyObject element, bool value)
      {
         element.SetValue(IsEnabledProperty, value);
      }
      #endregion DP: IsEnabled
      private static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (!(d is ScrollBar bar))
         {
            return;
         }
         bar.MouseEnter -= OnPointerChanged;
         bar.MouseLeave -= OnPointerChanged;
         bar.RemoveHandler(Thumb.DragStartedEvent, (DragStartedEventHandler)OnDragStarted);
         bar.RemoveHandler(Thumb.DragCompletedEvent, (DragCompletedEventHandler)OnDragCompleted);
         if ((bool)e.NewValue)
         {
            bar.MouseEnter += OnPointerChanged;
            bar.MouseLeave += OnPointerChanged;
            bar.AddHandler(Thumb.DragStartedEvent, (DragStartedEventHandler)OnDragStarted, true);
            bar.AddHandler(Thumb.DragCompletedEvent, (DragCompletedEventHandler)OnDragCompleted, true);
         }
         else if (bar.IsInitialized)
         {
            SetExpanded(bar, false);
         }
      }
      private static void OnPointerChanged(object sender, MouseEventArgs e)
      {
         Update((ScrollBar)sender);
      }
      private static void OnDragStarted(object sender, DragStartedEventArgs e)
      {
         SetExpanded((ScrollBar)sender, true);
      }
      private static void OnDragCompleted(object sender, DragCompletedEventArgs e)
      {
         Update((ScrollBar)sender);
      }
      private static void Update(ScrollBar bar)
      {
         Thumb thumb = bar.Track?.Thumb;
         SetExpanded(bar, bar.IsMouseOver || (thumb != null && thumb.IsDragging));
      }
      /// <summary>Expands or collapses the scroll bar. Tests call it directly, since they never send input.</summary>
      internal static void SetExpanded(ScrollBar bar, bool expanded)
      {
         bar.ApplyTemplate();
         double size = ResolveSize(bar, expanded ? ExpandedThumbSizeKey : ThumbSizeKey, expanded ? 6 : 3);
         Duration duration = UrbanMotion.ResolveDuration(bar, expanded ? ExpandDurationKey : CollapseDurationKey, expanded ? 167 : 333);
         Thumb thumb = bar.Track?.Thumb;
         if (thumb != null)
         {
            DependencyProperty thickness = bar.Orientation == Orientation.Vertical ? FrameworkElement.WidthProperty : FrameworkElement.HeightProperty;
            UrbanMotion.Animate(thumb, thickness, size, duration);
         }
         ControlTemplate template = bar.Template;
         if (template == null)
         {
            return;
         }
         foreach (string part in FadingParts)
         {
            if (template.FindName(part, bar) is UIElement element)
            {
               UrbanMotion.Animate(element, UIElement.OpacityProperty, expanded ? 1.0 : 0.0, duration);
            }
         }
      }
      private static double ResolveSize(FrameworkElement owner, string key, double fallback)
      {
         return owner.TryFindResource(key) is double size ? size : fallback;
      }
   }
}
