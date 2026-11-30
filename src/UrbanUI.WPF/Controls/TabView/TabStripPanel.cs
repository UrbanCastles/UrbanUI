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
      private UIElement _pressChild;
      private Point _pressPoint;
      private UIElement _dragChild;
      private double _dragLeft;
      private double _grabOffset;
      private object _dragChildZIndex;

      /// <summary>Creates the panel.</summary>
      public TabStripPanel()
      {
         ClipToBounds = true;
         AddHandler(FrameworkElement.RequestBringIntoViewEvent, new RequestBringIntoViewEventHandler(OnRequestBringIntoView));
      }

      /// <summary>Gets whether a tab is being dragged to a new place.</summary>
      internal bool IsReordering => _dragChild != null;

      /// <summary>Gets the left edge of the dragged tab in strip coordinates, before scrolling.</summary>
      internal double ReorderLeft => _dragLeft;

      /// <summary>Gets the place, counted in visible tabs, the dragged tab would drop into.</summary>
      internal int ReorderTargetSlot
      {
         get
         {
            int count = VisibleCount();
            if (_dragChild == null || count == 0 || TabWidth <= 0)
            {
               return -1;
            }
            return Math.Min(count - 1, Math.Max(0, (int)Math.Round(_dragLeft / TabWidth)));
         }
      }

      private TabView Owner => ItemsControl.GetItemsOwner(this) as TabView;

      private bool CanReorder
      {
         get
         {
            TabView owner = Owner;
            return owner != null && owner.CanReorderTabs && owner.IsEnabled && IsEnabled && VisibleCount() > 1;
         }
      }

      /// <summary>
      /// Starts dragging <paramref name="child"/>, grabbed at <paramref name="pointerX"/> in panel coordinates. Returns false when the
      /// owning <see cref="TabView"/> does not allow reordering or the child is not a visible tab of this panel.
      /// </summary>
      internal bool BeginReorder(UIElement child, double pointerX)
      {
         if (_dragChild != null || child == null || !CanReorder)
         {
            return false;
         }
         int slot = VisibleIndexOf(child);
         if (slot < 0)
         {
            return false;
         }
         _dragChild = child;
         _dragLeft = slot * TabWidth;
         _grabOffset = pointerX + HorizontalOffset - _dragLeft;
         // The dragged tab is drawn above its neighbors while it moves.
         _dragChildZIndex = child.ReadLocalValue(ZIndexProperty);
         SetZIndex(child, int.MaxValue);
         InvalidateArrange();
         return true;
      }

      /// <summary>
      /// Moves the dragged tab with the pointer, kept within the strip. An overflowing strip scrolls so the dragged tab stays in view.
      /// </summary>
      internal void UpdateReorder(double pointerX)
      {
         if (_dragChild == null)
         {
            return;
         }
         double farthest = Math.Max(0, ExtentWidth - TabWidth);
         _dragLeft = Math.Min(farthest, Math.Max(0, pointerX + HorizontalOffset - _grabOffset));
         if (_dragLeft < HorizontalOffset)
         {
            HorizontalOffset = _dragLeft;
         }
         else if (_dragLeft + TabWidth > HorizontalOffset + ViewportWidth)
         {
            HorizontalOffset = _dragLeft + TabWidth - ViewportWidth;
         }
         HorizontalOffset = ClampOffset(HorizontalOffset);
         InvalidateArrange();
      }

      /// <summary>
      /// Ends the drag. With <paramref name="commit"/> the owning <see cref="TabView"/> is asked to move the tab to the place it was
      /// dropped on; otherwise every tab goes back. Returns whether a move was requested and not cancelled.
      /// </summary>
      internal bool EndReorder(bool commit)
      {
         UIElement child = _dragChild;
         if (child == null)
         {
            return false;
         }
         int from = VisibleIndexOf(child);
         int target = ReorderTargetSlot;
         _dragChild = null;
         if (_dragChildZIndex == DependencyProperty.UnsetValue)
         {
            child.ClearValue(ZIndexProperty);
         }
         else
         {
            child.SetValue(ZIndexProperty, _dragChildZIndex);
         }
         _dragChildZIndex = null;
         InvalidateArrange();
         if (IsMouseCaptured)
         {
            ReleaseMouseCapture();
         }
         if (!commit || from < 0 || target < 0 || target == from)
         {
            return false;
         }
         TabView owner = Owner;
         UIElement drop = VisibleChildAt(target);
         if (owner == null || drop == null)
         {
            return false;
         }
         return owner.RequestReorder(child as TabViewItem, owner.ItemContainerGenerator.IndexFromContainer(drop));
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
         if (!e.Handled && !IsReordering)
         {
            e.Handled = ScrollByWheel(e.Delta);
         }
      }

      /// <inheritdoc />
      protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
      {
         base.OnPreviewMouseLeftButtonDown(e);
         _pressChild = null;
         if (IsReordering || e.ClickCount != 1 || !CanReorder)
         {
            return;
         }
         // A press on the close button never starts a drag.
         UIElement child = TabFromSource(e.OriginalSource as DependencyObject, out bool onButton);
         if (child != null && !onButton)
         {
            _pressChild = child;
            _pressPoint = e.GetPosition(this);
         }
      }

      /// <inheritdoc />
      protected override void OnPreviewMouseMove(MouseEventArgs e)
      {
         base.OnPreviewMouseMove(e);
         if (IsReordering)
         {
            UpdateReorder(e.GetPosition(this).X);
            e.Handled = true;
            return;
         }
         UIElement child = _pressChild;
         if (child == null)
         {
            return;
         }
         if (e.LeftButton != MouseButtonState.Pressed)
         {
            _pressChild = null;
            return;
         }
         Point point = e.GetPosition(this);
         if (Math.Abs(point.X - _pressPoint.X) < SystemParameters.MinimumHorizontalDragDistance)
         {
            return;
         }
         _pressChild = null;
         if (BeginReorder(child, _pressPoint.X))
         {
            if (CaptureMouse())
            {
               UpdateReorder(point.X);
               e.Handled = true;
            }
            else
            {
               EndReorder(false);
            }
         }
      }

      /// <inheritdoc />
      protected override void OnPreviewMouseLeftButtonUp(MouseButtonEventArgs e)
      {
         base.OnPreviewMouseLeftButtonUp(e);
         _pressChild = null;
         if (IsReordering)
         {
            e.Handled = true;
            EndReorder(true);
         }
      }

      /// <inheritdoc />
      protected override void OnLostMouseCapture(MouseEventArgs e)
      {
         base.OnLostMouseCapture(e);
         if (IsReordering && !IsMouseCaptured)
         {
            // Another window took the mouse (Alt+Tab, a popup): the tabs go back.
            EndReorder(false);
         }
      }

      /// <inheritdoc />
      protected override void OnPreviewKeyDown(KeyEventArgs e)
      {
         base.OnPreviewKeyDown(e);
         if (IsReordering && e.Key == Key.Escape)
         {
            EndReorder(false);
            e.Handled = true;
         }
      }

      /// <inheritdoc />
      protected override void OnVisualChildrenChanged(DependencyObject visualAdded, DependencyObject visualRemoved)
      {
         base.OnVisualChildrenChanged(visualAdded, visualRemoved);
         if (visualRemoved != null && ReferenceEquals(visualRemoved, _dragChild))
         {
            EndReorder(false);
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
         // While a tab is dragged it follows the pointer, and the tabs between its place and the drop place move over by one.
         int from = _dragChild == null ? -1 : VisibleIndexOf(_dragChild);
         int target = from < 0 ? -1 : ReorderTargetSlot;
         if (from >= 0)
         {
            _dragLeft = Math.Min(_dragLeft, Math.Max(0, ExtentWidth - TabWidth));
         }
         int i = 0;
         foreach (UIElement child in InternalChildren)
         {
            if (child == null || child.Visibility == Visibility.Collapsed)
            {
               continue;
            }
            double left = i * TabWidth;
            if (i == from)
            {
               left = _dragLeft;
            }
            else if (from >= 0 && from < target && i > from && i <= target)
            {
               left = (i - 1) * TabWidth;
            }
            else if (from >= 0 && target < from && i >= target && i < from)
            {
               left = (i + 1) * TabWidth;
            }
            child.Arrange(new Rect(left - HorizontalOffset, 0, TabWidth, finalSize.Height));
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

      private UIElement VisibleChildAt(int slot)
      {
         int i = 0;
         foreach (UIElement child in InternalChildren)
         {
            if (child == null || child.Visibility == Visibility.Collapsed)
            {
               continue;
            }
            if (i == slot)
            {
               return child;
            }
            i++;
         }
         return null;
      }

      /// <summary>Finds the tab of this panel that holds <paramref name="source"/>, and whether a button inside the tab was hit.</summary>
      private UIElement TabFromSource(DependencyObject source, out bool onButton)
      {
         onButton = false;
         DependencyObject node = source;
         while (node != null)
         {
            if (node is UIElement element && ReferenceEquals(VisualTreeHelper.GetParent(element), this))
            {
               return element.Visibility == Visibility.Collapsed ? null : element;
            }
            if (node is System.Windows.Controls.Primitives.ButtonBase)
            {
               onButton = true;
            }
            node = node is Visual ? VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node);
         }
         return null;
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
