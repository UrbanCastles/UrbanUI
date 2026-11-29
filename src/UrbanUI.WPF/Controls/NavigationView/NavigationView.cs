using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Controls
{
   /// <summary>How the pane of a <see cref="NavigationView"/> is shown.</summary>
   public enum NavigationViewPaneDisplayMode
   {
      /// <summary>The pane is shown beside the content. It switches to <see cref="LeftCompact"/> when the view is narrower than <see cref="NavigationView.CompactModeThresholdWidth"/>.</summary>
      Left = 0,
      /// <summary>The pane is a narrow rail with icons only. Opening it overlays the content.</summary>
      LeftCompact = 1
   }
   /// <summary>Data for <see cref="NavigationView.SelectionChanged"/>.</summary>
   public sealed class NavigationViewSelectionChangedEventArgs : EventArgs
   {
      internal NavigationViewSelectionChangedEventArgs(object selectedItem, NavigationViewItem container, bool isFooterItem)
      {
         SelectedItem = selectedItem;
         SelectedItemContainer = container;
         IsFooterItem = isFooterItem;
      }
      /// <summary>Gets the selected item, or null when the selection was cleared.</summary>
      public object SelectedItem { get; }
      /// <summary>Gets the container of the selected item, or null when it is not generated yet.</summary>
      public NavigationViewItem SelectedItemContainer { get; }
      /// <summary>Gets whether the selected item is in the footer list.</summary>
      public bool IsFooterItem { get; }
   }
   /// <summary>Data for <see cref="NavigationView.ItemInvoked"/>.</summary>
   public sealed class NavigationViewItemInvokedEventArgs : EventArgs
   {
      internal NavigationViewItemInvokedEventArgs(object invokedItem, NavigationViewItem container)
      {
         InvokedItem = invokedItem;
         InvokedItemContainer = container;
      }
      /// <summary>Gets the item that was invoked.</summary>
      public object InvokedItem { get; }
      /// <summary>Gets the container of the invoked item.</summary>
      public NavigationViewItem InvokedItemContainer { get; }
   }
   /// <summary>A left navigation pane with a menu list, a footer list and a content area. It collapses to an icon rail on narrow windows.</summary>
   [ContentProperty(nameof(Content))]
   [TemplatePart(Name = PartPaneRoot, Type = typeof(FrameworkElement))]
   [TemplatePart(Name = PartPaneSlot, Type = typeof(FrameworkElement))]
   [TemplatePart(Name = PartPaneToggleButton, Type = typeof(ButtonBase))]
   [TemplatePart(Name = PartMenuItemsHost, Type = typeof(NavigationViewList))]
   [TemplatePart(Name = PartFooterMenuItemsHost, Type = typeof(NavigationViewList))]
   public class NavigationView : Control
   {
      private const string PartPaneRoot = "PART_PaneRoot";
      private const string PartPaneSlot = "PART_PaneSlot";
      private const string PartPaneToggleButton = "PART_PaneToggleButton";
      private const string PartMenuItemsHost = "PART_MenuItemsHost";
      private const string PartFooterMenuItemsHost = "PART_FooterMenuItemsHost";
      private FrameworkElement _paneRoot;
      private FrameworkElement _paneSlot;
      private ButtonBase _toggleButton;
      private NavigationViewList _menuList;
      private NavigationViewList _footerList;
      private bool _applyingSelection;
      static NavigationView()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(NavigationView), new FrameworkPropertyMetadata(typeof(NavigationView)));
      }
      /// <summary>Creates an empty navigation view.</summary>
      public NavigationView()
      {
         MenuItems = new ObservableCollection<object>();
         FooterMenuItems = new ObservableCollection<object>();
         ((ObservableCollection<object>)MenuItems).CollectionChanged += (s, e) => OnItemsListChanged(false);
         ((ObservableCollection<object>)FooterMenuItems).CollectionChanged += (s, e) => OnItemsListChanged(true);
      }
      #region DP: MenuItemsSource
      /// <summary>Identifies the <see cref="MenuItemsSource"/> dependency property.</summary>
      public static readonly DependencyProperty MenuItemsSourceProperty =
         DependencyProperty.Register(nameof(MenuItemsSource), typeof(IEnumerable), typeof(NavigationView), new PropertyMetadata(null, OnSourceChanged));
      /// <summary>Gets or sets the items of the menu list. When null, <see cref="MenuItems"/> is used.</summary>
      public IEnumerable MenuItemsSource
      {
         get => (IEnumerable)GetValue(MenuItemsSourceProperty);
         set => SetValue(MenuItemsSourceProperty, value);
      }
      #endregion DP: MenuItemsSource
      #region DP: FooterMenuItemsSource
      /// <summary>Identifies the <see cref="FooterMenuItemsSource"/> dependency property.</summary>
      public static readonly DependencyProperty FooterMenuItemsSourceProperty =
         DependencyProperty.Register(nameof(FooterMenuItemsSource), typeof(IEnumerable), typeof(NavigationView), new PropertyMetadata(null, OnSourceChanged));
      /// <summary>Gets or sets the items of the footer list. When null, <see cref="FooterMenuItems"/> is used.</summary>
      public IEnumerable FooterMenuItemsSource
      {
         get => (IEnumerable)GetValue(FooterMenuItemsSourceProperty);
         set => SetValue(FooterMenuItemsSourceProperty, value);
      }
      #endregion DP: FooterMenuItemsSource
      #region DP: SelectedItem
      /// <summary>Identifies the <see cref="SelectedItem"/> dependency property.</summary>
      public static readonly DependencyProperty SelectedItemProperty =
         DependencyProperty.Register(nameof(SelectedItem), typeof(object), typeof(NavigationView),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedItemChanged));
      /// <summary>Gets or sets the selected item. It is the only selection state: the menu and footer lists follow it.</summary>
      public object SelectedItem
      {
         get => GetValue(SelectedItemProperty);
         set => SetValue(SelectedItemProperty, value);
      }
      #endregion DP: SelectedItem
      #region DP: IsPaneOpen
      /// <summary>Identifies the <see cref="IsPaneOpen"/> dependency property.</summary>
      public static readonly DependencyProperty IsPaneOpenProperty =
         DependencyProperty.Register(nameof(IsPaneOpen), typeof(bool), typeof(NavigationView),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPaneStateChanged));
      /// <summary>Gets or sets whether the pane is open. A closed pane shows only the icon rail.</summary>
      public bool IsPaneOpen
      {
         get => (bool)GetValue(IsPaneOpenProperty);
         set => SetValue(IsPaneOpenProperty, value);
      }
      #endregion DP: IsPaneOpen
      #region DP: PaneDisplayMode
      /// <summary>Identifies the <see cref="PaneDisplayMode"/> dependency property.</summary>
      public static readonly DependencyProperty PaneDisplayModeProperty =
         DependencyProperty.Register(nameof(PaneDisplayMode), typeof(NavigationViewPaneDisplayMode), typeof(NavigationView),
            new PropertyMetadata(NavigationViewPaneDisplayMode.Left, OnDisplayModeInputChanged), value => Enum.IsDefined(typeof(NavigationViewPaneDisplayMode), value));
      /// <summary>Gets or sets the requested pane display mode.</summary>
      public NavigationViewPaneDisplayMode PaneDisplayMode
      {
         get => (NavigationViewPaneDisplayMode)GetValue(PaneDisplayModeProperty);
         set => SetValue(PaneDisplayModeProperty, value);
      }
      #endregion DP: PaneDisplayMode
      #region DP: ActualPaneDisplayMode
      private static readonly DependencyPropertyKey ActualPaneDisplayModePropertyKey =
         DependencyProperty.RegisterReadOnly(nameof(ActualPaneDisplayMode), typeof(NavigationViewPaneDisplayMode), typeof(NavigationView),
            new PropertyMetadata(NavigationViewPaneDisplayMode.Left, OnPaneStateChanged));
      /// <summary>Identifies the <see cref="ActualPaneDisplayMode"/> dependency property.</summary>
      public static readonly DependencyProperty ActualPaneDisplayModeProperty = ActualPaneDisplayModePropertyKey.DependencyProperty;
      /// <summary>Gets the pane display mode in effect after applying the width threshold.</summary>
      public NavigationViewPaneDisplayMode ActualPaneDisplayMode => (NavigationViewPaneDisplayMode)GetValue(ActualPaneDisplayModeProperty);
      #endregion DP: ActualPaneDisplayMode
      #region DP: CompactModeThresholdWidth
      /// <summary>Identifies the <see cref="CompactModeThresholdWidth"/> dependency property.</summary>
      public static readonly DependencyProperty CompactModeThresholdWidthProperty =
         DependencyProperty.Register(nameof(CompactModeThresholdWidth), typeof(double), typeof(NavigationView),
            new PropertyMetadata(640.0, OnDisplayModeInputChanged), IsValidLength);
      /// <summary>Gets or sets the width below which the pane switches to the compact rail.</summary>
      public double CompactModeThresholdWidth
      {
         get => (double)GetValue(CompactModeThresholdWidthProperty);
         set => SetValue(CompactModeThresholdWidthProperty, value);
      }
      #endregion DP: CompactModeThresholdWidth
      #region DP: OpenPaneLength
      /// <summary>Identifies the <see cref="OpenPaneLength"/> dependency property.</summary>
      public static readonly DependencyProperty OpenPaneLengthProperty =
         DependencyProperty.Register(nameof(OpenPaneLength), typeof(double), typeof(NavigationView), new PropertyMetadata(280.0, OnPaneStateChanged), IsValidLength);
      /// <summary>Gets or sets the width of the open pane.</summary>
      public double OpenPaneLength
      {
         get => (double)GetValue(OpenPaneLengthProperty);
         set => SetValue(OpenPaneLengthProperty, value);
      }
      #endregion DP: OpenPaneLength
      #region DP: CompactPaneLength
      /// <summary>Identifies the <see cref="CompactPaneLength"/> dependency property.</summary>
      public static readonly DependencyProperty CompactPaneLengthProperty =
         DependencyProperty.Register(nameof(CompactPaneLength), typeof(double), typeof(NavigationView), new PropertyMetadata(48.0, OnPaneStateChanged), IsValidLength);
      /// <summary>Gets or sets the width of the icon rail.</summary>
      public double CompactPaneLength
      {
         get => (double)GetValue(CompactPaneLengthProperty);
         set => SetValue(CompactPaneLengthProperty, value);
      }
      #endregion DP: CompactPaneLength
      #region DP: IsPaneToggleButtonVisible
      /// <summary>Identifies the <see cref="IsPaneToggleButtonVisible"/> dependency property.</summary>
      public static readonly DependencyProperty IsPaneToggleButtonVisibleProperty =
         DependencyProperty.Register(nameof(IsPaneToggleButtonVisible), typeof(bool), typeof(NavigationView), new PropertyMetadata(true));
      /// <summary>Gets or sets whether the button that opens and closes the pane is shown.</summary>
      public bool IsPaneToggleButtonVisible
      {
         get => (bool)GetValue(IsPaneToggleButtonVisibleProperty);
         set => SetValue(IsPaneToggleButtonVisibleProperty, value);
      }
      #endregion DP: IsPaneToggleButtonVisible
      #region DP: PaneHeader
      /// <summary>Identifies the <see cref="PaneHeader"/> dependency property.</summary>
      public static readonly DependencyProperty PaneHeaderProperty =
         DependencyProperty.Register(nameof(PaneHeader), typeof(object), typeof(NavigationView), new PropertyMetadata(null));
      /// <summary>Gets or sets the content above the menu list.</summary>
      public object PaneHeader
      {
         get => GetValue(PaneHeaderProperty);
         set => SetValue(PaneHeaderProperty, value);
      }
      #endregion DP: PaneHeader
      #region DP: PaneFooter
      /// <summary>Identifies the <see cref="PaneFooter"/> dependency property.</summary>
      public static readonly DependencyProperty PaneFooterProperty =
         DependencyProperty.Register(nameof(PaneFooter), typeof(object), typeof(NavigationView), new PropertyMetadata(null));
      /// <summary>Gets or sets the content below the footer list.</summary>
      public object PaneFooter
      {
         get => GetValue(PaneFooterProperty);
         set => SetValue(PaneFooterProperty, value);
      }
      #endregion DP: PaneFooter
      #region DP: Header
      /// <summary>Identifies the <see cref="Header"/> dependency property.</summary>
      public static readonly DependencyProperty HeaderProperty =
         DependencyProperty.Register(nameof(Header), typeof(object), typeof(NavigationView), new PropertyMetadata(null));
      /// <summary>Gets or sets the header shown above the content.</summary>
      public object Header
      {
         get => GetValue(HeaderProperty);
         set => SetValue(HeaderProperty, value);
      }
      #endregion DP: Header
      #region DP: Content
      /// <summary>Identifies the <see cref="Content"/> dependency property.</summary>
      public static readonly DependencyProperty ContentProperty =
         DependencyProperty.Register(nameof(Content), typeof(object), typeof(NavigationView), new PropertyMetadata(null, OnContentChanged));
      /// <summary>Gets or sets the content of the current page.</summary>
      public object Content
      {
         get => GetValue(ContentProperty);
         set => SetValue(ContentProperty, value);
      }
      #endregion DP: Content
      #region DP: MenuItemTemplate
      /// <summary>Identifies the <see cref="MenuItemTemplate"/> dependency property.</summary>
      public static readonly DependencyProperty MenuItemTemplateProperty =
         DependencyProperty.Register(nameof(MenuItemTemplate), typeof(DataTemplate), typeof(NavigationView), new PropertyMetadata(null, OnSourceChanged));
      /// <summary>Gets or sets the template used for items that are not <see cref="NavigationViewItem"/> containers.</summary>
      public DataTemplate MenuItemTemplate
      {
         get => (DataTemplate)GetValue(MenuItemTemplateProperty);
         set => SetValue(MenuItemTemplateProperty, value);
      }
      #endregion DP: MenuItemTemplate
      /// <summary>Gets the items of the menu list, used when <see cref="MenuItemsSource"/> is null.</summary>
      public IList MenuItems { get; }
      /// <summary>Gets the items of the footer list, used when <see cref="FooterMenuItemsSource"/> is null.</summary>
      public IList FooterMenuItems { get; }
      /// <summary>Occurs when the selected item changed.</summary>
      public event EventHandler<NavigationViewSelectionChangedEventArgs> SelectionChanged;
      /// <summary>Occurs when the user invokes an item, even when it is already selected.</summary>
      public event EventHandler<NavigationViewItemInvokedEventArgs> ItemInvoked;
      private static bool IsValidLength(object value)
      {
         double length = (double)value;
         return length >= 0 && !double.IsNaN(length) && !double.IsInfinity(length);
      }
      private static void OnSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         var view = (NavigationView)d;
         view.UpdateListSources();
         view.ApplySelectionToLists();
      }
      private static void OnContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (e.OldValue is DependencyObject oldContent)
         {
            ((NavigationView)d).RemoveLogicalChild(oldContent);
         }
         if (e.NewValue is DependencyObject newContent)
         {
            ((NavigationView)d).AddLogicalChild(newContent);
         }
      }
      private static void OnSelectedItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         var view = (NavigationView)d;
         view.ApplySelectionToLists();
         NavigationViewList list = view.ListContaining(e.NewValue);
         object item = e.NewValue;
         var container = list != null && item != null ? list.ContainerFor(item) : null;
         view.SelectionChanged?.Invoke(view, new NavigationViewSelectionChangedEventArgs(item, container, view.IsFooterItem(item)));
      }
      private static void OnDisplayModeInputChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((NavigationView)d).UpdateActualPaneDisplayMode();
      }
      private static void OnPaneStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((NavigationView)d).UpdatePane();
      }
      /// <inheritdoc />
      protected override IEnumerator LogicalChildren
      {
         get
         {
            object content = Content;
            if (content is DependencyObject)
            {
               return new object[] { content }.GetEnumerator();
            }
            return base.LogicalChildren;
         }
      }
      private void OnItemsListChanged(bool footer)
      {
         if (footer ? FooterMenuItemsSource == null : MenuItemsSource == null)
         {
            ApplySelectionToLists();
         }
      }
      private IEnumerable ActiveMenuSource => MenuItemsSource ?? MenuItems;
      private IEnumerable ActiveFooterSource => FooterMenuItemsSource ?? FooterMenuItems;
      private static bool SourceContains(IEnumerable source, object item)
      {
         if (source == null || item == null)
         {
            return false;
         }
         foreach (object candidate in source)
         {
            if (Equals(candidate, item))
            {
               return true;
            }
         }
         return false;
      }
      private NavigationViewList ListContaining(object item)
      {
         if (SourceContains(ActiveMenuSource, item))
         {
            return _menuList;
         }
         if (SourceContains(ActiveFooterSource, item))
         {
            return _footerList;
         }
         return null;
      }
      /// <summary>Returns true when the item belongs to the footer source (independent of the template).</summary>
      internal bool IsFooterItem(object item)
      {
         return !SourceContains(ActiveMenuSource, item) && SourceContains(ActiveFooterSource, item);
      }
      internal NavigationViewList MenuList => _menuList;
      internal NavigationViewList FooterList => _footerList;
      internal FrameworkElement PaneRoot => _paneRoot;
      private void UpdateListSources()
      {
         if (_menuList != null)
         {
            _menuList.ItemsSource = ActiveMenuSource;
            _menuList.ItemTemplate = MenuItemTemplate;
         }
         if (_footerList != null)
         {
            _footerList.ItemsSource = ActiveFooterSource;
            _footerList.ItemTemplate = MenuItemTemplate;
         }
      }
      /// <summary>Makes the lists mirror <see cref="SelectedItem"/>: the list that holds it selects it, the other one clears.</summary>
      private void ApplySelectionToLists()
      {
         if (_applyingSelection)
         {
            return;
         }
         _applyingSelection = true;
         try
         {
            object item = SelectedItem;
            bool inMenu = SourceContains(ActiveMenuSource, item);
            bool inFooter = !inMenu && SourceContains(ActiveFooterSource, item);
            if (_menuList != null)
            {
               _menuList.SelectedItem = inMenu ? item : null;
            }
            if (_footerList != null)
            {
               _footerList.SelectedItem = inFooter ? item : null;
            }
         }
         finally
         {
            _applyingSelection = false;
         }
      }
      internal void OnListItemInvoked(NavigationViewList list, NavigationViewItem container)
      {
         object item = list.ItemFromContainerOrSelf(container);
         ItemInvoked?.Invoke(this, new NavigationViewItemInvokedEventArgs(item, container));
         if (container.SelectsOnInvoked)
         {
            if (!Equals(SelectedItem, item))
            {
               SetCurrentValue(SelectedItemProperty, item);
            }
            else
            {
               ApplySelectionToLists();
            }
         }
         else
         {
            ApplySelectionToLists();
         }
         if (ActualPaneDisplayMode == NavigationViewPaneDisplayMode.LeftCompact && IsPaneOpen)
         {
            SetCurrentValue(IsPaneOpenProperty, false);
         }
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         if (_toggleButton != null)
         {
            _toggleButton.Click -= OnToggleClick;
         }
         if (_menuList != null)
         {
            _menuList.Owner = null;
         }
         if (_footerList != null)
         {
            _footerList.Owner = null;
         }
         base.OnApplyTemplate();
         _paneRoot = GetTemplateChild(PartPaneRoot) as FrameworkElement;
         _paneSlot = GetTemplateChild(PartPaneSlot) as FrameworkElement;
         _toggleButton = GetTemplateChild(PartPaneToggleButton) as ButtonBase;
         _menuList = GetTemplateChild(PartMenuItemsHost) as NavigationViewList;
         _footerList = GetTemplateChild(PartFooterMenuItemsHost) as NavigationViewList;
         if (_toggleButton != null)
         {
            _toggleButton.Click += OnToggleClick;
         }
         if (_menuList != null)
         {
            _menuList.Owner = this;
         }
         if (_footerList != null)
         {
            _footerList.Owner = this;
         }
         if (_paneRoot == null)
         {
            UrbanTrace.Verbose("NavigationView", "Template is missing PART_PaneRoot.");
         }
         UpdateListSources();
         ApplySelectionToLists();
         UpdateActualPaneDisplayMode();
         UpdatePane(false);
      }
      /// <inheritdoc />
      protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
      {
         base.OnRenderSizeChanged(sizeInfo);
         UpdateActualPaneDisplayMode();
      }
      /// <inheritdoc />
      protected override AutomationPeer OnCreateAutomationPeer()
      {
         return new NavigationViewAutomationPeer(this);
      }
      private void UpdateActualPaneDisplayMode()
      {
         bool compact = PaneDisplayMode == NavigationViewPaneDisplayMode.LeftCompact
            || (ActualWidth > 0 && ActualWidth < CompactModeThresholdWidth);
         NavigationViewPaneDisplayMode actual = compact ? NavigationViewPaneDisplayMode.LeftCompact : NavigationViewPaneDisplayMode.Left;
         NavigationViewPaneDisplayMode previous = ActualPaneDisplayMode;
         if (previous == actual)
         {
            return;
         }
         SetValue(ActualPaneDisplayModePropertyKey, actual);
         if (actual == NavigationViewPaneDisplayMode.LeftCompact)
         {
            SetCurrentValue(IsPaneOpenProperty, false);
         }
         else if (PaneDisplayMode == NavigationViewPaneDisplayMode.Left)
         {
            SetCurrentValue(IsPaneOpenProperty, true);
         }
      }
      private void UpdatePane()
      {
         UpdatePane(true);
      }
      private void UpdatePane(bool animate)
      {
         bool overlay = ActualPaneDisplayMode == NavigationViewPaneDisplayMode.LeftCompact && IsPaneOpen;
         bool compactItems = !IsPaneOpen;
         double target = IsPaneOpen ? OpenPaneLength : CompactPaneLength;
         if (_paneRoot != null)
         {
            _paneRoot.SetValue(NavigationViewItem.IsCompactProperty, compactItems);
            if (animate && IsLoaded)
            {
               UrbanMotion.Animate(_paneRoot, WidthProperty, target, UrbanMotion.ResolveDuration(this, "UrbanUI.Duration.Normal", 167));
            }
            else
            {
               _paneRoot.BeginAnimation(WidthProperty, null);
               _paneRoot.Width = target;
            }
         }
         if (_paneSlot != null)
         {
            if (overlay)
            {
               _paneSlot.Width = CompactPaneLength;
            }
            else
            {
               _paneSlot.ClearValue(WidthProperty);
            }
         }
         if (_toggleButton != null)
         {
            string key = IsPaneOpen ? "UrbanUI.String.CloseNavigation" : "UrbanUI.String.OpenNavigation";
            object name = TryFindResource(key) ?? (IsPaneOpen ? "Close navigation" : "Open navigation");
            System.Windows.Automation.AutomationProperties.SetName(_toggleButton, name as string);
         }
      }
      private void OnToggleClick(object sender, RoutedEventArgs e)
      {
         SetCurrentValue(IsPaneOpenProperty, !IsPaneOpen);
         e.Handled = true;
      }
   }
   internal sealed class NavigationViewAutomationPeer : FrameworkElementAutomationPeer
   {
      internal NavigationViewAutomationPeer(NavigationView owner) : base(owner)
      {
      }
      protected override string GetClassNameCore()
      {
         return nameof(NavigationView);
      }
      protected override AutomationControlType GetAutomationControlTypeCore()
      {
         return AutomationControlType.Pane;
      }
   }
}
