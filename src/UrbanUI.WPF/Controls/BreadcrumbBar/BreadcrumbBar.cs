using System;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Controls
{
   /// <summary>Data for <see cref="BreadcrumbBar.ItemClicked"/>.</summary>
   public sealed class BreadcrumbBarItemClickedEventArgs : RoutedEventArgs
   {
      internal BreadcrumbBarItemClickedEventArgs(RoutedEvent routedEvent, object source, int index, object item)
         : base(routedEvent, source)
      {
         Index = index;
         Item = item;
      }
      /// <summary>Gets the zero-based position of the clicked item.</summary>
      public int Index { get; }
      /// <summary>Gets the clicked item.</summary>
      public object Item { get; }
   }
   /// <summary>Shows the path to the current location as a row of clickable items separated by chevrons.</summary>
   public class BreadcrumbBar : ItemsControl
   {
      static BreadcrumbBar()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(BreadcrumbBar), new FrameworkPropertyMetadata(typeof(BreadcrumbBar)));
         KeyboardNavigation.TabNavigationProperty.OverrideMetadata(typeof(BreadcrumbBar), new FrameworkPropertyMetadata(KeyboardNavigationMode.Once));
      }
      /// <summary>Identifies the <see cref="ItemClicked"/> routed event.</summary>
      public static readonly RoutedEvent ItemClickedEvent =
         EventManager.RegisterRoutedEvent(nameof(ItemClicked), RoutingStrategy.Bubble, typeof(EventHandler<BreadcrumbBarItemClickedEventArgs>), typeof(BreadcrumbBar));
      /// <summary>Occurs when the user clicks an item that is not the last one.</summary>
      public event EventHandler<BreadcrumbBarItemClickedEventArgs> ItemClicked
      {
         add => AddHandler(ItemClickedEvent, value);
         remove => RemoveHandler(ItemClickedEvent, value);
      }
      /// <inheritdoc />
      protected override DependencyObject GetContainerForItemOverride()
      {
         return new BreadcrumbBarItem();
      }
      /// <inheritdoc />
      protected override bool IsItemItsOwnContainerOverride(object item)
      {
         return item is BreadcrumbBarItem;
      }
      /// <inheritdoc />
      protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
      {
         base.PrepareContainerForItemOverride(element, item);
         if (element is BreadcrumbBarItem container)
         {
            int index = Items.IndexOf(item);
            container.SetIsLastItem(index >= 0 && index == Items.Count - 1);
         }
      }
      /// <inheritdoc />
      protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
      {
         base.OnItemsChanged(e);
         UpdateLastItem();
      }
      /// <inheritdoc />
      protected override void OnKeyDown(KeyEventArgs e)
      {
         base.OnKeyDown(e);
         if (!e.Handled && HandleKey(e.Key, Keyboard.Modifiers))
         {
            e.Handled = true;
         }
      }
      /// <inheritdoc />
      protected override AutomationPeer OnCreateAutomationPeer()
      {
         return new BreadcrumbBarAutomationPeer(this);
      }
      internal void UpdateLastItem()
      {
         int count = Items.Count;
         for (int i = 0; i < count; i++)
         {
            var container = ItemContainerGenerator.ContainerFromIndex(i) as BreadcrumbBarItem;
            container?.SetIsLastItem(i == count - 1);
         }
      }
      internal int IndexOfContainer(BreadcrumbBarItem container)
      {
         int index = ItemContainerGenerator.IndexFromContainer(container);
         if (index < 0)
         {
            index = Items.IndexOf(container);
         }
         return index;
      }
      internal void NotifyItemClicked(BreadcrumbBarItem container)
      {
         int index = IndexOfContainer(container);
         if (index < 0)
         {
            return;
         }
         RaiseEvent(new BreadcrumbBarItemClickedEventArgs(ItemClickedEvent, this, index, Items[index]));
      }
      internal int FocusedIndex
      {
         get
         {
            DependencyObject current = Keyboard.FocusedElement as DependencyObject;
            while (current != null)
            {
               if (current is BreadcrumbBarItem item && ReferenceEquals(ItemsControlFromItemContainer(item), this))
               {
                  return IndexOfContainer(item);
               }
               current = current is Visual || current is System.Windows.Media.Media3D.Visual3D ? VisualTreeHelper.GetParent(current) : LogicalTreeHelper.GetParent(current);
            }
            return -1;
         }
      }
      /// <summary>Moves focus to the next focusable item in the given direction and returns its index, or -1 when there is none.</summary>
      internal int MoveFocus(int fromIndex, int delta)
      {
         int count = Items.Count;
         int start = fromIndex < 0 ? (delta > 0 ? -1 : count) : fromIndex;
         for (int i = start + delta; i >= 0 && i < count; i += delta)
         {
            var container = ItemContainerGenerator.ContainerFromIndex(i) as BreadcrumbBarItem;
            if (container != null && container.Focusable)
            {
               container.Focus();
               return i;
            }
         }
         return -1;
      }
      internal bool HandleKey(Key key, ModifierKeys modifiers)
      {
         switch (key)
         {
            case Key.Left:
               return MoveFocus(FocusedIndex, -1) >= 0;
            case Key.Right:
               return MoveFocus(FocusedIndex, 1) >= 0;
            default:
               return false;
         }
      }
   }
   /// <summary>One entry of a <see cref="BreadcrumbBar"/>.</summary>
   public class BreadcrumbBarItem : ContentControl
   {
      private bool _isPressing;
      static BreadcrumbBarItem()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(BreadcrumbBarItem), new FrameworkPropertyMetadata(typeof(BreadcrumbBarItem)));
         FocusableProperty.OverrideMetadata(typeof(BreadcrumbBarItem), new FrameworkPropertyMetadata(true, null, CoerceFocusable));
      }
      #region DP: IsLastItem
      private static readonly DependencyPropertyKey IsLastItemPropertyKey =
         DependencyProperty.RegisterReadOnly(nameof(IsLastItem), typeof(bool), typeof(BreadcrumbBarItem), new PropertyMetadata(false, OnIsLastItemChanged));
      /// <summary>Identifies the <see cref="IsLastItem"/> dependency property.</summary>
      public static readonly DependencyProperty IsLastItemProperty = IsLastItemPropertyKey.DependencyProperty;
      /// <summary>Gets whether this is the last item of its bar. The last item is the current location and cannot be clicked.</summary>
      public bool IsLastItem => (bool)GetValue(IsLastItemProperty);
      #endregion DP: IsLastItem
      #region DP: IsPressed
      private static readonly DependencyPropertyKey IsPressedPropertyKey =
         DependencyProperty.RegisterReadOnly(nameof(IsPressed), typeof(bool), typeof(BreadcrumbBarItem), new PropertyMetadata(false));
      /// <summary>Identifies the <see cref="IsPressed"/> dependency property.</summary>
      public static readonly DependencyProperty IsPressedProperty = IsPressedPropertyKey.DependencyProperty;
      /// <summary>Gets whether the item is being pressed.</summary>
      public bool IsPressed => (bool)GetValue(IsPressedProperty);
      #endregion DP: IsPressed
      private static object CoerceFocusable(DependencyObject d, object baseValue)
      {
         return !((BreadcrumbBarItem)d).IsLastItem && (bool)baseValue;
      }
      private static void OnIsLastItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         d.CoerceValue(FocusableProperty);
      }
      internal void SetIsLastItem(bool value)
      {
         SetValue(IsLastItemPropertyKey, value);
      }
      internal void Invoke()
      {
         if (IsLastItem || !IsEnabled)
         {
            return;
         }
         var bar = ItemsControl.ItemsControlFromItemContainer(this) as BreadcrumbBar;
         bar?.NotifyItemClicked(this);
      }
      internal bool HandleKey(Key key, ModifierKeys modifiers)
      {
         if (key != Key.Enter && key != Key.Space)
         {
            return false;
         }
         Invoke();
         return true;
      }
      /// <inheritdoc />
      protected override void OnKeyDown(KeyEventArgs e)
      {
         base.OnKeyDown(e);
         if (!e.Handled && HandleKey(e.Key, Keyboard.Modifiers))
         {
            e.Handled = true;
         }
      }
      /// <inheritdoc />
      protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
      {
         base.OnMouseLeftButtonDown(e);
         if (IsLastItem || e.Handled)
         {
            return;
         }
         _isPressing = true;
         SetValue(IsPressedPropertyKey, true);
         Focus();
         CaptureMouse();
         e.Handled = true;
      }
      /// <inheritdoc />
      protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
      {
         base.OnMouseLeftButtonUp(e);
         if (!_isPressing)
         {
            return;
         }
         _isPressing = false;
         SetValue(IsPressedPropertyKey, false);
         ReleaseMouseCapture();
         if (IsMouseOver)
         {
            Invoke();
         }
         e.Handled = true;
      }
      /// <inheritdoc />
      protected override void OnLostMouseCapture(MouseEventArgs e)
      {
         base.OnLostMouseCapture(e);
         if (_isPressing)
         {
            _isPressing = false;
            SetValue(IsPressedPropertyKey, false);
         }
      }
      /// <inheritdoc />
      protected override AutomationPeer OnCreateAutomationPeer()
      {
         return new BreadcrumbBarItemAutomationPeer(this);
      }
   }
   internal sealed class BreadcrumbBarAutomationPeer : FrameworkElementAutomationPeer
   {
      internal BreadcrumbBarAutomationPeer(BreadcrumbBar owner) : base(owner)
      {
      }
      protected override string GetClassNameCore()
      {
         return nameof(BreadcrumbBar);
      }
      protected override AutomationControlType GetAutomationControlTypeCore()
      {
         return AutomationControlType.Group;
      }
   }
   internal sealed class BreadcrumbBarItemAutomationPeer : FrameworkElementAutomationPeer, IInvokeProvider
   {
      internal BreadcrumbBarItemAutomationPeer(BreadcrumbBarItem owner) : base(owner)
      {
      }
      private BreadcrumbBarItem Item => (BreadcrumbBarItem)Owner;
      protected override string GetClassNameCore()
      {
         return nameof(BreadcrumbBarItem);
      }
      protected override AutomationControlType GetAutomationControlTypeCore()
      {
         return Item.IsLastItem ? AutomationControlType.Text : AutomationControlType.Button;
      }
      protected override string GetNameCore()
      {
         string name = base.GetNameCore();
         if (!string.IsNullOrEmpty(name))
         {
            return name;
         }
         return Item.Content?.ToString() ?? string.Empty;
      }
      public override object GetPattern(PatternInterface patternInterface)
      {
         if (patternInterface == PatternInterface.Invoke && !Item.IsLastItem)
         {
            return this;
         }
         return base.GetPattern(patternInterface);
      }
      void IInvokeProvider.Invoke()
      {
         if (!IsEnabled())
         {
            throw new ElementNotEnabledException();
         }
         Item.Dispatcher.BeginInvoke(new Action(Item.Invoke));
      }
   }
}
