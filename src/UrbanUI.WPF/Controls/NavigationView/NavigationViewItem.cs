using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Controls
{
   /// <summary>One entry of a <see cref="NavigationView"/>.</summary>
   [TemplatePart(Name = PartSelectionIndicator, Type = typeof(FrameworkElement))]
   public class NavigationViewItem : ListBoxItem
   {
      private const string PartSelectionIndicator = "PART_SelectionIndicator";
      private FrameworkElement _indicator;
      private ScaleTransform _indicatorScale;
      private bool _autoToolTip;
      private bool _isPressing;
      static NavigationViewItem()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(NavigationViewItem), new FrameworkPropertyMetadata(typeof(NavigationViewItem)));
      }
      #region DP: Icon
      /// <summary>Identifies the <see cref="Icon"/> dependency property.</summary>
      public static readonly DependencyProperty IconProperty =
         DependencyProperty.Register(nameof(Icon), typeof(Geometry), typeof(NavigationViewItem), new PropertyMetadata(null));
      /// <summary>Gets or sets the icon geometry, drawn with a stroke like <see cref="UrbanIcons"/>.</summary>
      public Geometry Icon
      {
         get => (Geometry)GetValue(IconProperty);
         set => SetValue(IconProperty, value);
      }
      #endregion DP: Icon
      #region DP: InfoBadge
      /// <summary>Identifies the <see cref="InfoBadge"/> dependency property.</summary>
      public static readonly DependencyProperty InfoBadgeProperty =
         DependencyProperty.Register(nameof(InfoBadge), typeof(object), typeof(NavigationViewItem), new PropertyMetadata(null));
      /// <summary>Gets or sets a badge shown at the end of the item, usually a <see cref="Badge"/>.</summary>
      public object InfoBadge
      {
         get => GetValue(InfoBadgeProperty);
         set => SetValue(InfoBadgeProperty, value);
      }
      #endregion DP: InfoBadge
      #region DP: SelectsOnInvoked
      /// <summary>Identifies the <see cref="SelectsOnInvoked"/> dependency property.</summary>
      public static readonly DependencyProperty SelectsOnInvokedProperty =
         DependencyProperty.Register(nameof(SelectsOnInvoked), typeof(bool), typeof(NavigationViewItem), new PropertyMetadata(true));
      /// <summary>Gets or sets whether invoking the item selects it. Turn this off for items that only run an action.</summary>
      public bool SelectsOnInvoked
      {
         get => (bool)GetValue(SelectsOnInvokedProperty);
         set => SetValue(SelectsOnInvokedProperty, value);
      }
      #endregion DP: SelectsOnInvoked
      #region DP: IsCompact
      /// <summary>Identifies the IsCompact attached property. It is true on the pane of a <see cref="NavigationView"/> that shows only icons.</summary>
      public static readonly DependencyProperty IsCompactProperty =
         DependencyProperty.RegisterAttached("IsCompact", typeof(bool), typeof(NavigationViewItem),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits, OnIsCompactChanged));
      /// <summary>Gets whether the pane that contains the element shows only icons.</summary>
      /// <param name="element">The element to read.</param>
      /// <returns>True for the compact icon rail.</returns>
      public static bool GetIsCompact(DependencyObject element)
      {
         return (bool)element.GetValue(IsCompactProperty);
      }
      /// <summary>Sets whether the pane that contains the element shows only icons.</summary>
      /// <param name="element">The element to change.</param>
      /// <param name="value">True for the compact icon rail.</param>
      public static void SetIsCompact(DependencyObject element, bool value)
      {
         element.SetValue(IsCompactProperty, value);
      }
      #endregion DP: IsCompact
      private static void OnIsCompactChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         (d as NavigationViewItem)?.UpdateToolTip();
      }
      internal NavigationViewList OwnerList => ItemsControl.ItemsControlFromItemContainer(this) as NavigationViewList;
      internal bool HasAutomaticToolTip => _autoToolTip;
      internal void Invoke()
      {
         if (IsEnabled)
         {
            OwnerList?.Invoke(this);
         }
      }
      private void UpdateToolTip()
      {
         if (GetIsCompact(this))
         {
            if (ReadLocalValue(ToolTipProperty) == DependencyProperty.UnsetValue && Content != null)
            {
               ToolTip = Content.ToString();
               _autoToolTip = true;
            }
         }
         else if (_autoToolTip)
         {
            ClearValue(ToolTipProperty);
            _autoToolTip = false;
         }
      }
      /// <inheritdoc />
      protected override void OnContentChanged(object oldContent, object newContent)
      {
         base.OnContentChanged(oldContent, newContent);
         if (_autoToolTip)
         {
            ClearValue(ToolTipProperty);
            _autoToolTip = false;
         }
         UpdateToolTip();
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         _indicator = GetTemplateChild(PartSelectionIndicator) as FrameworkElement;
         _indicatorScale = null;
         if (_indicator != null)
         {
            _indicatorScale = new ScaleTransform(1, IsSelected ? 1 : 0);
            _indicator.RenderTransform = _indicatorScale;
         }
         else
         {
            UrbanTrace.Verbose("NavigationViewItem", "Template is missing PART_SelectionIndicator.");
         }
         UpdateToolTip();
      }
      /// <inheritdoc />
      protected override void OnSelected(RoutedEventArgs e)
      {
         base.OnSelected(e);
         AnimateIndicator(1);
      }
      /// <inheritdoc />
      protected override void OnUnselected(RoutedEventArgs e)
      {
         base.OnUnselected(e);
         AnimateIndicator(0);
      }
      private void AnimateIndicator(double scale)
      {
         if (_indicatorScale != null)
         {
            UrbanMotion.Animate(_indicatorScale, ScaleTransform.ScaleYProperty, scale, UrbanMotion.ResolveDuration(this, "UrbanUI.Duration.Fast", 83));
         }
      }
      internal double IndicatorScale => _indicatorScale?.ScaleY ?? double.NaN;
      /// <inheritdoc />
      protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
      {
         base.OnGotKeyboardFocus(e);
         NavigationViewList list = OwnerList;
         if (list != null && ReferenceEquals(e.NewFocus, this))
         {
            int index = list.IndexOfContainer(this);
            if (index >= 0)
            {
               list.CurrentIndex = index;
            }
         }
      }
      /// <inheritdoc />
      protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
      {
         if (!IsEnabled)
         {
            return;
         }
         _isPressing = true;
         Focus();
         CaptureMouse();
         e.Handled = true;
      }
      /// <inheritdoc />
      protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
      {
         if (!_isPressing)
         {
            return;
         }
         _isPressing = false;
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
         _isPressing = false;
      }
   }
}
