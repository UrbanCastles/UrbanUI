using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace UrbanUI.WPF.Controls
{
   /// <summary>
   /// Lays tabs out in one row of equal width between <see cref="MinTabWidth"/> and <see cref="MaxTabWidth"/>, like a browser tab strip.
   /// When even the narrowest tabs don't fit, the row scrolls horizontally and the selected tab is kept in view.
   /// </summary>
   internal sealed class TabStripPanel : Panel
   {
      #region DP: MinTabWidth
      /// <summary>Identifies the <see cref="MinTabWidth"/> dependency property.</summary>
      public static readonly DependencyProperty MinTabWidthProperty = DependencyProperty.Register(
                                                                                              nameof(MinTabWidth),
                                                                                              typeof(double),
                                                                                              typeof(TabStripPanel),
                                                                                              new FrameworkPropertyMetadata(72.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                                                                                              IsValidLength);

      /// <summary>Gets or sets the narrowest a tab gets before the strip scrolls.</summary>
      public double MinTabWidth
      {
         get => (double)GetValue(MinTabWidthProperty);
         set => SetValue(MinTabWidthProperty, value);
      }
      #endregion DP: MinTabWidth

      #region DP: MaxTabWidth
      /// <summary>Identifies the <see cref="MaxTabWidth"/> dependency property.</summary>
      public static readonly DependencyProperty MaxTabWidthProperty = DependencyProperty.Register(
                                                                                              nameof(MaxTabWidth),
                                                                                              typeof(double),
                                                                                              typeof(TabStripPanel),
                                                                                              new FrameworkPropertyMetadata(240.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                                                                                              IsValidLength);

      /// <summary>Gets or sets the widest a tab gets. Values below <see cref="MinTabWidth"/> count as <see cref="MinTabWidth"/>.</summary>
      public double MaxTabWidth
      {
         get => (double)GetValue(MaxTabWidthProperty);
         set => SetValue(MaxTabWidthProperty, value);
      }
      #endregion DP: MaxTabWidth

      #region DP: TrailingReserve
      /// <summary>Identifies the <see cref="TrailingReserve"/> dependency property.</summary>
      public static readonly DependencyProperty TrailingReserveProperty = DependencyProperty.Register(
                                                                                                  nameof(TrailingReserve),
                                                                                                  typeof(double),
                                                                                                  typeof(TabStripPanel),
                                                                                                  new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsMeasure),
                                                                                                  IsValidLength);

      /// <summary>Gets or sets the width kept free after the tabs, for the add button that follows the panel.</summary>
      public double TrailingReserve
      {
         get => (double)GetValue(TrailingReserveProperty);
         set => SetValue(TrailingReserveProperty, value);
      }
      #endregion DP: TrailingReserve

      private UIElement _pendingScrollTarget;

      /// <summary>Creates the panel.</summary>
      public TabStripPanel()
      {
         ClipToBounds = true;
         AddHandler(FrameworkElement.RequestBringIntoViewEvent, new RequestBringIntoViewEventHandler(OnRequestBringIntoView));
      }

      /// <summary>Gets how far the tabs are scrolled to the left.</summary>
      internal double HorizontalOffset { get; private set; }

      /// <summary>Gets the total width of the tabs.</summary>
      internal double ExtentWidth { get; private set; }

      /// <summary>Gets the width available for tabs.</summary>
      internal double ViewportWidth { get; private set; }

      /// <summary>Gets the width each tab gets.</summary>
      internal double TabWidth { get; private set; }

      /// <summary>Gets whether the tabs are wider than the strip, so it scrolls.</summary>
      internal bool IsOverflowing => ExtentWidth > ViewportWidth + 0.5;

      private static bool IsValidLength(object value)
      {
         return value is double length && !double.IsNaN(length) && !double.IsInfinity(length) && length >= 0;
      }

      /// <summary>Scrolls by <paramref name="delta"/>, kept within the scrollable range.</summary>
      internal void ScrollBy(double delta)
      {
         HorizontalOffset = ClampOffset(HorizontalOffset + delta);
         InvalidateArrange();
      }

      /// <summary>Scrolls so the given tab is fully visible once the strip is arranged.</summary>
      internal void ScrollIntoView(UIElement child)
      {
         if (child == null)
         {
            return;
         }
         _pendingScrollTarget = child;
         InvalidateArrange();
      }

      /// <summary>Scrolls one tab per wheel notch while the strip overflows. Returns whether it scrolled.</summary>
      internal bool ScrollByWheel(int delta)
      {
         if (!IsOverflowing || delta == 0)
         {
            return false;
         }
         ScrollBy(-Math.Sign(delta) * TabWidth);
         return true;
      }

      /// <inheritdoc />
      protected override void OnMouseWheel(MouseWheelEventArgs e)
      {
         base.OnMouseWheel(e);
         if (!e.Handled)
         {
            e.Handled = ScrollByWheel(e.Delta);
         }
      }

      /// <inheritdoc />
      protected override Size MeasureOverride(Size availableSize)
      {
         int count = VisibleCount();
         double min = MinTabWidth;
         double max = Math.Max(min, MaxTabWidth);
         double tab;
         double viewport;
         if (double.IsInfinity(availableSize.Width))
         {
            tab = max;
            viewport = count * tab;
         }
         else
         {
            viewport = Math.Max(0, availableSize.Width - TrailingReserve);
            tab = count == 0 ? 0 : Math.Min(max, Math.Max(min, viewport / count));
         }
         double height = 0;
         var childSize = new Size(tab, availableSize.Height);
         foreach (UIElement child in InternalChildren)
         {
            if (child == null || child.Visibility == Visibility.Collapsed)
            {
               continue;
            }
            child.Measure(childSize);
            height = Math.Max(height, child.DesiredSize.Height);
         }
         TabWidth = tab;
         ExtentWidth = count * tab;
         ViewportWidth = viewport;
         HorizontalOffset = ClampOffset(HorizontalOffset);
         return new Size(Math.Min(ExtentWidth, viewport), height);
      }

      /// <inheritdoc />
      protected override Size ArrangeOverride(Size finalSize)
      {
         ViewportWidth = Math.Min(ViewportWidth, finalSize.Width);
         HorizontalOffset = ClampOffset(HorizontalOffset);
         if (_pendingScrollTarget != null)
         {
            int index = VisibleIndexOf(_pendingScrollTarget);
            _pendingScrollTarget = null;
            if (index >= 0)
            {
               double left = index * TabWidth;
               double right = left + TabWidth;
               if (left < HorizontalOffset)
               {
                  HorizontalOffset = left;
               }
               else if (right > HorizontalOffset + ViewportWidth)
               {
                  HorizontalOffset = right - ViewportWidth;
               }
               HorizontalOffset = ClampOffset(HorizontalOffset);
            }
         }
         int i = 0;
         foreach (UIElement child in InternalChildren)
         {
            if (child == null || child.Visibility == Visibility.Collapsed)
            {
               continue;
            }
            child.Arrange(new Rect(i * TabWidth - HorizontalOffset, 0, TabWidth, finalSize.Height));
            i++;
         }
         return finalSize;
      }

      private double ClampOffset(double offset)
      {
         double maximum = Math.Max(0, ExtentWidth - ViewportWidth);
         return Math.Min(maximum, Math.Max(0, offset));
      }

      private int VisibleCount()
      {
         int count = 0;
         foreach (UIElement child in InternalChildren)
         {
            if (child != null && child.Visibility != Visibility.Collapsed)
            {
               count++;
            }
         }
         return count;
      }

      private int VisibleIndexOf(UIElement target)
      {
         int i = 0;
         foreach (UIElement child in InternalChildren)
         {
            if (child == null || child.Visibility == Visibility.Collapsed)
            {
               continue;
            }
            if (ReferenceEquals(child, target))
            {
               return i;
            }
            i++;
         }
         return -1;
      }

      private void OnRequestBringIntoView(object sender, RequestBringIntoViewEventArgs e)
      {
         DependencyObject node = e.TargetObject;
         while (node != null)
         {
            if (node is UIElement element && ReferenceEquals(VisualTreeHelper.GetParent(element), this))
            {
               ScrollIntoView(element);
               e.Handled = true;
               return;
            }
            node = node is Visual ? VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node);
         }
      }
   }
}
