using System;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Controls
{
   /// <summary>Data for <see cref="TabView.TabCloseRequested"/>.</summary>
   public sealed class TabViewTabCloseRequestedEventArgs : RoutedEventArgs
   {
      internal TabViewTabCloseRequestedEventArgs(RoutedEvent routedEvent, object source, object item, TabViewItem tab)
         : base(routedEvent, source)
      {
         Item = item;
         Tab = tab;
      }
      /// <summary>Gets the item of the tab that should close.</summary>
      public object Item { get; }
      /// <summary>Gets the tab that should close.</summary>
      public TabViewItem Tab { get; }
      /// <summary>Gets or sets whether the close request is cancelled.</summary>
      public bool Cancel { get; set; }
   }
   /// <summary>A tab control with closable tabs and an add button. Closing removes the tab unless <see cref="ItemsControl.ItemsSource"/> is bound.</summary>
   [TemplatePart(Name = PartAddButton, Type = typeof(ButtonBase))]
   [TemplatePart(Name = PartTabStrip, Type = typeof(Panel))]
   public class TabView : TabControl
   {
      private const string PartAddButton = "PART_AddButton";
      private const string PartTabStrip = "PART_TabStrip";
      private ButtonBase _addButton;
      private TabStripPanel _strip;
      /// <summary>Does what the add button does: raises <see cref="AddTabButtonClick"/> and runs <see cref="AddTabButtonCommand"/>.</summary>
      public static readonly RoutedCommand AddTabCommand = new RoutedCommand("AddTab", typeof(TabView));
      /// <summary>Closes the tab given as the parameter (a <see cref="TabViewItem"/> or an item), or the selected tab when it is null.</summary>
      public static readonly RoutedCommand CloseTabCommand = new RoutedCommand("CloseTab", typeof(TabView));
      /// <summary>Selects the next enabled tab, wrapping around to the first.</summary>
      public static readonly RoutedCommand SelectNextTabCommand = new RoutedCommand("SelectNextTab", typeof(TabView));
      /// <summary>Selects the previous enabled tab, wrapping around to the last.</summary>
      public static readonly RoutedCommand SelectPreviousTabCommand = new RoutedCommand("SelectPreviousTab", typeof(TabView));
      static TabView()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(TabView), new FrameworkPropertyMetadata(typeof(TabView)));
         CommandManager.RegisterClassCommandBinding(typeof(TabView), new CommandBinding(AddTabCommand, OnAddTabExecuted, OnAddTabCanExecute));
         CommandManager.RegisterClassCommandBinding(typeof(TabView), new CommandBinding(CloseTabCommand, OnCloseTabExecuted, OnCloseTabCanExecute));
         CommandManager.RegisterClassCommandBinding(typeof(TabView), new CommandBinding(SelectNextTabCommand, OnSelectNextExecuted, OnSelectStepCanExecute));
         CommandManager.RegisterClassCommandBinding(typeof(TabView), new CommandBinding(SelectPreviousTabCommand, OnSelectPreviousExecuted, OnSelectStepCanExecute));
      }
      #region DP: IsAddTabButtonVisible
      /// <summary>Identifies the <see cref="IsAddTabButtonVisible"/> dependency property.</summary>
      public static readonly DependencyProperty IsAddTabButtonVisibleProperty =
         DependencyProperty.Register(nameof(IsAddTabButtonVisible), typeof(bool), typeof(TabView), new PropertyMetadata(true));
      /// <summary>Gets or sets whether the add button is shown after the last tab.</summary>
      public bool IsAddTabButtonVisible
      {
         get => (bool)GetValue(IsAddTabButtonVisibleProperty);
         set => SetValue(IsAddTabButtonVisibleProperty, value);
      }
      #endregion DP: IsAddTabButtonVisible
      #region DP: AddTabButtonCommand
      /// <summary>Identifies the <see cref="AddTabButtonCommand"/> dependency property.</summary>
      public static readonly DependencyProperty AddTabButtonCommandProperty =
         DependencyProperty.Register(nameof(AddTabButtonCommand), typeof(ICommand), typeof(TabView), new PropertyMetadata(null));
      /// <summary>Gets or sets the command that runs when the add button is used.</summary>
      public ICommand AddTabButtonCommand
      {
         get => (ICommand)GetValue(AddTabButtonCommandProperty);
         set => SetValue(AddTabButtonCommandProperty, value);
      }
      #endregion DP: AddTabButtonCommand
      #region DP: TabStripHeader
      /// <summary>Identifies the <see cref="TabStripHeader"/> dependency property.</summary>
      public static readonly DependencyProperty TabStripHeaderProperty =
         DependencyProperty.Register(nameof(TabStripHeader), typeof(object), typeof(TabView), new PropertyMetadata(null));
      /// <summary>Gets or sets the content before the first tab.</summary>
      public object TabStripHeader
      {
         get => GetValue(TabStripHeaderProperty);
         set => SetValue(TabStripHeaderProperty, value);
      }
      #endregion DP: TabStripHeader
      #region DP: TabStripFooter
      /// <summary>Identifies the <see cref="TabStripFooter"/> dependency property.</summary>
      public static readonly DependencyProperty TabStripFooterProperty =
         DependencyProperty.Register(nameof(TabStripFooter), typeof(object), typeof(TabView), new PropertyMetadata(null));
      /// <summary>Gets or sets the content after the add button.</summary>
      public object TabStripFooter
      {
         get => GetValue(TabStripFooterProperty);
         set => SetValue(TabStripFooterProperty, value);
      }
      #endregion DP: TabStripFooter
      /// <summary>Identifies the <see cref="AddTabButtonClick"/> routed event.</summary>
      public static readonly RoutedEvent AddTabButtonClickEvent =
         EventManager.RegisterRoutedEvent(nameof(AddTabButtonClick), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(TabView));
      /// <summary>Occurs when the add button is used.</summary>
      public event RoutedEventHandler AddTabButtonClick
      {
         add => AddHandler(AddTabButtonClickEvent, value);
         remove => RemoveHandler(AddTabButtonClickEvent, value);
      }
      /// <summary>Identifies the <see cref="TabCloseRequested"/> routed event.</summary>
      public static readonly RoutedEvent TabCloseRequestedEvent =
         EventManager.RegisterRoutedEvent(nameof(TabCloseRequested), RoutingStrategy.Bubble, typeof(EventHandler<TabViewTabCloseRequestedEventArgs>), typeof(TabView));
      /// <summary>Occurs when the user asks to close a tab. Set <see cref="TabViewTabCloseRequestedEventArgs.Cancel"/> to keep it.</summary>
      public event EventHandler<TabViewTabCloseRequestedEventArgs> TabCloseRequested
      {
         add => AddHandler(TabCloseRequestedEvent, value);
         remove => RemoveHandler(TabCloseRequestedEvent, value);
      }
      /// <inheritdoc />
      protected override DependencyObject GetContainerForItemOverride()
      {
         return new TabViewItem();
      }
      /// <inheritdoc />
      protected override bool IsItemItsOwnContainerOverride(object item)
      {
         return item is TabViewItem;
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         if (_addButton != null)
         {
            _addButton.Click -= OnAddButtonClick;
         }
         base.OnApplyTemplate();
         _addButton = GetTemplateChild(PartAddButton) as ButtonBase;
         if (_addButton != null)
         {
            _addButton.Click += OnAddButtonClick;
         }
         else
         {
            UrbanTrace.Verbose("TabView", "Template is missing PART_AddButton.");
         }
         _strip = GetTemplateChild(PartTabStrip) as TabStripPanel;
      }
      /// <inheritdoc />
      protected override void OnSelectionChanged(SelectionChangedEventArgs e)
      {
         base.OnSelectionChanged(e);
         if (_strip == null)
         {
            return;
         }
         TabViewItem tab = SelectedTab;
         if (tab != null)
         {
            _strip.ScrollIntoView(tab);
         }
         else
         {
            // A tab that was just added has no container until the next layout pass.
            Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Loaded, new Action(() => _strip?.ScrollIntoView(SelectedTab)));
         }
      }
      #region Commands
      private static void OnAddTabCanExecute(object sender, CanExecuteRoutedEventArgs e)
      {
         e.CanExecute = sender is TabView view && view.IsEnabled && view.IsAddTabButtonVisible;
         e.Handled = true;
      }
      private static void OnAddTabExecuted(object sender, ExecutedRoutedEventArgs e)
      {
         if (sender is TabView view && view.IsEnabled && view.IsAddTabButtonVisible)
         {
            view.RequestAddTab();
            e.Handled = true;
         }
      }
      private static void OnCloseTabCanExecute(object sender, CanExecuteRoutedEventArgs e)
      {
         TabViewItem tab = (sender as TabView)?.ResolveTab(e.Parameter);
         e.CanExecute = tab != null && tab.IsClosable;
         e.Handled = true;
      }
      private static void OnCloseTabExecuted(object sender, ExecutedRoutedEventArgs e)
      {
         if (sender is TabView view)
         {
            TabViewItem tab = view.ResolveTab(e.Parameter);
            if (tab != null && tab.IsClosable)
            {
               view.RequestClose(tab);
               e.Handled = true;
            }
         }
      }
      private static void OnSelectStepCanExecute(object sender, CanExecuteRoutedEventArgs e)
      {
         e.CanExecute = sender is TabView view && view.SelectableIndexes().Count > 1;
         e.Handled = true;
      }
      private static void OnSelectNextExecuted(object sender, ExecutedRoutedEventArgs e)
      {
         if (sender is TabView view && view.SelectStep(1))
         {
            e.Handled = true;
         }
      }
      private static void OnSelectPreviousExecuted(object sender, ExecutedRoutedEventArgs e)
      {
         if (sender is TabView view && view.SelectStep(-1))
         {
            e.Handled = true;
         }
      }
      /// <summary>Finds the tab for a command parameter: null is the selected tab, otherwise a tab or an item of this view.</summary>
      private TabViewItem ResolveTab(object parameter)
      {
         if (parameter == null)
         {
            return SelectedTab;
         }
         if (parameter is TabViewItem tab)
         {
            return ReferenceEquals(ItemsControlFromItemContainer(tab), this) ? tab : null;
         }
         return Items.Contains(parameter) ? ItemContainerGenerator.ContainerFromItem(parameter) as TabViewItem : null;
      }
      private System.Collections.Generic.List<int> SelectableIndexes()
      {
         var indexes = new System.Collections.Generic.List<int>();
         for (int i = 0; i < Items.Count; i++)
         {
            if (ItemContainerGenerator.ContainerFromIndex(i) is UIElement container && container.IsEnabled && container.Visibility == Visibility.Visible)
            {
               indexes.Add(i);
            }
         }
         return indexes;
      }
      private bool SelectStep(int step)
      {
         System.Collections.Generic.List<int> indexes = SelectableIndexes();
         if (indexes.Count < 2)
         {
            return false;
         }
         int position = indexes.IndexOf(SelectedIndex);
         int next = position < 0 ? 0 : (position + step + indexes.Count) % indexes.Count;
         SelectedIndex = indexes[next];
         return true;
      }
      #endregion Commands
      /// <inheritdoc />
      protected override AutomationPeer OnCreateAutomationPeer()
      {
         return new TabViewAutomationPeer(this);
      }
      /// <summary>
      /// Raises <see cref="TabCloseRequested"/> for a tab. When it is not cancelled and <see cref="ItemsControl.ItemsSource"/> is null,
      /// the item is removed from <see cref="ItemsControl.Items"/>.
      /// </summary>
      internal bool RequestClose(TabViewItem tab)
      {
         if (tab == null || !tab.IsClosable)
         {
            return false;
         }
         object item = ItemContainerGenerator.ItemFromContainer(tab);
         if (item == DependencyProperty.UnsetValue)
         {
            item = tab;
         }
         var args = new TabViewTabCloseRequestedEventArgs(TabCloseRequestedEvent, this, item, tab);
         RaiseEvent(args);
         if (args.Cancel)
         {
            return false;
         }
         if (ItemsSource == null)
         {
            Items.Remove(item);
         }
         return true;
      }
      internal void RequestAddTab()
      {
         RaiseEvent(new RoutedEventArgs(AddTabButtonClickEvent, this));
         ICommand command = AddTabButtonCommand;
         if (command != null && command.CanExecute(null))
         {
            command.Execute(null);
         }
      }
      internal TabViewItem SelectedTab
      {
         get
         {
            object selected = SelectedItem;
            if (selected == null)
            {
               return null;
            }
            return selected as TabViewItem ?? ItemContainerGenerator.ContainerFromItem(selected) as TabViewItem;
         }
      }
      internal bool HandleKey(Key key, ModifierKeys modifiers)
      {
         if ((modifiers & ModifierKeys.Control) == 0)
         {
            return false;
         }
         switch (key)
         {
            case Key.W:
            case Key.F4:
               TabViewItem tab = SelectedTab;
               return tab != null && tab.IsClosable && RequestClose(tab);
            case Key.T:
               if (!IsAddTabButtonVisible)
               {
                  return false;
               }
               RequestAddTab();
               return true;
            default:
               return false;
         }
      }
      /// <inheritdoc />
      protected override void OnKeyDown(KeyEventArgs e)
      {
         if (HandleKey(e.Key, Keyboard.Modifiers))
         {
            e.Handled = true;
            return;
         }
         base.OnKeyDown(e);
      }
      private void OnAddButtonClick(object sender, RoutedEventArgs e)
      {
         RequestAddTab();
         e.Handled = true;
      }
   }
   /// <summary>One tab of a <see cref="TabView"/>.</summary>
   [TemplatePart(Name = PartCloseButton, Type = typeof(ButtonBase))]
   public class TabViewItem : TabItem
   {
      private const string PartCloseButton = "PART_CloseButton";
      private ButtonBase _closeButton;
      static TabViewItem()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(TabViewItem), new FrameworkPropertyMetadata(typeof(TabViewItem)));
      }
      #region DP: IsClosable
      /// <summary>Identifies the <see cref="IsClosable"/> dependency property.</summary>
      public static readonly DependencyProperty IsClosableProperty =
         DependencyProperty.Register(nameof(IsClosable), typeof(bool), typeof(TabViewItem), new PropertyMetadata(true));
      /// <summary>Gets or sets whether the tab has a close button and can be closed with the middle mouse button.</summary>
      public bool IsClosable
      {
         get => (bool)GetValue(IsClosableProperty);
         set => SetValue(IsClosableProperty, value);
      }
      #endregion DP: IsClosable
      #region DP: Icon
      /// <summary>Identifies the <see cref="Icon"/> dependency property.</summary>
      public static readonly DependencyProperty IconProperty =
         DependencyProperty.Register(nameof(Icon), typeof(Geometry), typeof(TabViewItem), new PropertyMetadata(null));
      /// <summary>Gets or sets the icon shown before the header.</summary>
      public Geometry Icon
      {
         get => (Geometry)GetValue(IconProperty);
         set => SetValue(IconProperty, value);
      }
      #endregion DP: Icon
      internal bool RequestClose()
      {
         var view = ItemsControl.ItemsControlFromItemContainer(this) as TabView;
         return view != null && view.RequestClose(this);
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         if (_closeButton != null)
         {
            _closeButton.Click -= OnCloseClick;
         }
         base.OnApplyTemplate();
         _closeButton = GetTemplateChild(PartCloseButton) as ButtonBase;
         if (_closeButton != null)
         {
            _closeButton.Click += OnCloseClick;
         }
      }
      /// <inheritdoc />
      protected override void OnMouseUp(MouseButtonEventArgs e)
      {
         base.OnMouseUp(e);
         if (e.ChangedButton == MouseButton.Middle && IsClosable && IsMouseOver)
         {
            RequestClose();
            e.Handled = true;
         }
      }
      private void OnCloseClick(object sender, RoutedEventArgs e)
      {
         RequestClose();
         e.Handled = true;
      }
   }
   internal sealed class TabViewAutomationPeer : TabControlAutomationPeer
   {
      internal TabViewAutomationPeer(TabView owner) : base(owner)
      {
      }
      protected override string GetClassNameCore()
      {
         return nameof(TabView);
      }
   }
}
