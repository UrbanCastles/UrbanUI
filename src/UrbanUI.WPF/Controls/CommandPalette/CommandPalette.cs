using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Tools;
namespace UrbanUI.WPF.Controls
{
   /// <summary>Data for <see cref="CommandPalette.ItemInvoked"/>.</summary>
   public sealed class CommandPaletteItemInvokedEventArgs : RoutedEventArgs
   {
      internal CommandPaletteItemInvokedEventArgs(RoutedEvent routedEvent, object source, CommandPaletteItem item)
         : base(routedEvent, source)
      {
         Item = item;
      }
      /// <summary>Gets the invoked item.</summary>
      public CommandPaletteItem Item { get; }
   }
   /// <summary>A search box with a result list that opens over the window, to find and run commands by typing. The app decides the shortcut that opens it.</summary>
   [TemplatePart(Name = PartPopup, Type = typeof(Popup))]
   [TemplatePart(Name = PartSearchBox, Type = typeof(TextBox))]
   [TemplatePart(Name = PartResultsList, Type = typeof(ListBox))]
   public class CommandPalette : Control
   {
      private const string PartPopup = "PART_Popup";
      private const string PartSearchBox = "PART_SearchBox";
      private const string PartResultsList = "PART_ResultsList";
      private const int PageSize = 8;
      private const double TopOffset = 72;
      private readonly ObservableCollection<CommandPaletteItem> _results = new ObservableCollection<CommandPaletteItem>();
      private Popup _popup;
      private TextBox _searchBox;
      private ListBox _resultsList;
      private INotifyCollectionChanged _observedSource;
      private IInputElement _savedFocus;
      private int _highlightedIndex = -1;
      private bool _syncingSearchText;
      static CommandPalette()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(CommandPalette), new FrameworkPropertyMetadata(typeof(CommandPalette)));
         FocusableProperty.OverrideMetadata(typeof(CommandPalette), new FrameworkPropertyMetadata(false));
      }
      /// <summary>Creates a closed palette.</summary>
      public CommandPalette()
      {
         SetValue(ResultsPropertyKey, new ReadOnlyObservableCollection<CommandPaletteItem>(_results));
         GetFocusedElement = () => Keyboard.FocusedElement;
         RestoreFocus = element => (element as UIElement)?.Focus();
      }
      #region DP: IsOpen
      /// <summary>Identifies the <see cref="IsOpen"/> dependency property.</summary>
      public static readonly DependencyProperty IsOpenProperty =
         DependencyProperty.Register(nameof(IsOpen), typeof(bool), typeof(CommandPalette),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsOpenChanged));
      /// <summary>Gets or sets whether the palette is shown.</summary>
      public bool IsOpen
      {
         get => (bool)GetValue(IsOpenProperty);
         set => SetValue(IsOpenProperty, value);
      }
      #endregion DP: IsOpen
      #region DP: ItemsSource
      /// <summary>Identifies the <see cref="ItemsSource"/> dependency property.</summary>
      public static readonly DependencyProperty ItemsSourceProperty =
         DependencyProperty.Register(nameof(ItemsSource), typeof(IEnumerable), typeof(CommandPalette), new PropertyMetadata(null, OnItemsSourceChanged));
      /// <summary>Gets or sets the commands to search, as <see cref="CommandPaletteItem"/> objects.</summary>
      public IEnumerable ItemsSource
      {
         get => (IEnumerable)GetValue(ItemsSourceProperty);
         set => SetValue(ItemsSourceProperty, value);
      }
      #endregion DP: ItemsSource
      #region DP: PlaceholderText
      /// <summary>Identifies the <see cref="PlaceholderText"/> dependency property.</summary>
      public static readonly DependencyProperty PlaceholderTextProperty =
         DependencyProperty.Register(nameof(PlaceholderText), typeof(string), typeof(CommandPalette), new PropertyMetadata(null));
      /// <summary>Gets or sets the hint shown while the search box is empty. The default is the localized "Search" string.</summary>
      public string PlaceholderText
      {
         get => (string)GetValue(PlaceholderTextProperty);
         set => SetValue(PlaceholderTextProperty, value);
      }
      #endregion DP: PlaceholderText
      #region DP: MaxResults
      /// <summary>Identifies the <see cref="MaxResults"/> dependency property.</summary>
      public static readonly DependencyProperty MaxResultsProperty =
         DependencyProperty.Register(nameof(MaxResults), typeof(int), typeof(CommandPalette), new PropertyMetadata(50, OnMaxResultsChanged, CoerceMaxResults));
      /// <summary>Gets or sets how many results are listed. The value is kept between 1 and 500.</summary>
      public int MaxResults
      {
         get => (int)GetValue(MaxResultsProperty);
         set => SetValue(MaxResultsProperty, value);
      }
      #endregion DP: MaxResults
      #region DP: Results
      private static readonly DependencyPropertyKey ResultsPropertyKey =
         DependencyProperty.RegisterReadOnly(nameof(Results), typeof(ReadOnlyObservableCollection<CommandPaletteItem>), typeof(CommandPalette), new PropertyMetadata(null));
      /// <summary>Identifies the <see cref="Results"/> dependency property.</summary>
      public static readonly DependencyProperty ResultsProperty = ResultsPropertyKey.DependencyProperty;
      /// <summary>Gets the items that match the current query, best match first.</summary>
      public ReadOnlyObservableCollection<CommandPaletteItem> Results => (ReadOnlyObservableCollection<CommandPaletteItem>)GetValue(ResultsProperty);
      #endregion DP: Results
      #region DP: QueryText
      private static readonly DependencyPropertyKey QueryTextPropertyKey =
         DependencyProperty.RegisterReadOnly(nameof(QueryText), typeof(string), typeof(CommandPalette), new PropertyMetadata(string.Empty));
      /// <summary>Identifies the <see cref="QueryText"/> dependency property.</summary>
      public static readonly DependencyProperty QueryTextProperty = QueryTextPropertyKey.DependencyProperty;
      /// <summary>Gets the text typed in the search box.</summary>
      public string QueryText => (string)GetValue(QueryTextProperty);
      #endregion DP: QueryText
      /// <summary>Identifies the <see cref="ItemInvoked"/> routed event.</summary>
      public static readonly RoutedEvent ItemInvokedEvent =
         EventManager.RegisterRoutedEvent(nameof(ItemInvoked), RoutingStrategy.Bubble, typeof(EventHandler<CommandPaletteItemInvokedEventArgs>), typeof(CommandPalette));
      /// <summary>Occurs when the user invokes an item. The palette is already closed when this is raised.</summary>
      public event EventHandler<CommandPaletteItemInvokedEventArgs> ItemInvoked
      {
         add => AddHandler(ItemInvokedEvent, value);
         remove => RemoveHandler(ItemInvokedEvent, value);
      }
      /// <summary>Reads the element that has keyboard focus. Replaced in tests.</summary>
      internal Func<IInputElement> GetFocusedElement { get; set; }
      /// <summary>Gives focus back to an element. Replaced in tests.</summary>
      internal Action<IInputElement> RestoreFocus { get; set; }
      internal int HighlightedIndex => _highlightedIndex;
      internal IInputElement SavedFocus => _savedFocus;
      internal TextBox SearchBox => _searchBox;
      private static object CoerceMaxResults(DependencyObject d, object baseValue)
      {
         int value = (int)baseValue;
         return value < 1 ? 1 : value > 500 ? 500 : value;
      }
      private static void OnMaxResultsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((CommandPalette)d).Refresh();
      }
      private static void OnItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         var palette = (CommandPalette)d;
         palette.Observe(e.NewValue as IEnumerable);
         palette.Refresh();
      }
      private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         var palette = (CommandPalette)d;
         if ((bool)e.NewValue)
         {
            palette.OnOpened();
         }
         else
         {
            palette.OnClosed();
         }
      }
      private void Observe(IEnumerable source)
      {
         if (_observedSource != null)
         {
            _observedSource.CollectionChanged -= OnSourceCollectionChanged;
            _observedSource = null;
         }
         if (source is INotifyCollectionChanged notify)
         {
            _observedSource = notify;
            notify.CollectionChanged += OnSourceCollectionChanged;
         }
      }
      private void OnSourceCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
      {
         Refresh();
      }
      private void OnOpened()
      {
         _savedFocus = GetFocusedElement?.Invoke();
         SetSearchText(string.Empty);
         SetQuery(string.Empty);
         if (_popup != null)
         {
            _popup.PlacementTarget = ResolvePlacementTarget();
         }
         if (_searchBox != null)
         {
            _searchBox.Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
            {
               if (IsOpen)
               {
                  _searchBox.Focus();
               }
            }));
         }
      }
      private void OnClosed()
      {
         IInputElement saved = _savedFocus;
         _savedFocus = null;
         if (saved != null)
         {
            RestoreFocus?.Invoke(saved);
         }
      }
      private UIElement ResolvePlacementTarget()
      {
         System.Windows.Window window = System.Windows.Window.GetWindow(this);
         return window?.Content as UIElement ?? this;
      }
      /// <summary>Computes the popup position: horizontally centered on the target, 72 DIP below its top edge.</summary>
      internal static CustomPopupPlacement[] ComputePlacement(Size popupSize, Size targetSize, Point offset)
      {
         double x = (targetSize.Width - popupSize.Width) / 2;
         return new[] { new CustomPopupPlacement(new Point(x + offset.X, TopOffset + offset.Y), PopupPrimaryAxis.None) };
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         if (_searchBox != null)
         {
            _searchBox.TextChanged -= OnSearchTextChanged;
            _searchBox.PreviewKeyDown -= OnSearchPreviewKeyDown;
         }
         if (_resultsList != null)
         {
            _resultsList.PreviewMouseLeftButtonUp -= OnResultsPreviewMouseLeftButtonUp;
         }
         base.OnApplyTemplate();
         _popup = GetTemplateChild(PartPopup) as Popup;
         _searchBox = GetTemplateChild(PartSearchBox) as TextBox;
         _resultsList = GetTemplateChild(PartResultsList) as ListBox;
         if (_popup != null)
         {
            _popup.Placement = PlacementMode.Custom;
            _popup.CustomPopupPlacementCallback = ComputePlacement;
         }
         else
         {
            UrbanTrace.Verbose("CommandPalette", "Template is missing PART_Popup.");
         }
         if (_searchBox != null)
         {
            _searchBox.TextChanged += OnSearchTextChanged;
            _searchBox.PreviewKeyDown += OnSearchPreviewKeyDown;
         }
         else
         {
            UrbanTrace.Verbose("CommandPalette", "Template is missing PART_SearchBox.");
         }
         if (_resultsList != null)
         {
            _resultsList.PreviewMouseLeftButtonUp += OnResultsPreviewMouseLeftButtonUp;
         }
         SetHighlight(_highlightedIndex);
      }
      /// <inheritdoc />
      protected override AutomationPeer OnCreateAutomationPeer()
      {
         return new CommandPaletteAutomationPeer(this);
      }
      /// <summary>Sets the query text and rebuilds <see cref="Results"/>.</summary>
      internal void SetQuery(string text)
      {
         SetValue(QueryTextPropertyKey, text ?? string.Empty);
         Refresh();
      }
      private void SetSearchText(string text)
      {
         if (_searchBox == null || _searchBox.Text == text)
         {
            return;
         }
         _syncingSearchText = true;
         try
         {
            _searchBox.Text = text;
         }
         finally
         {
            _syncingSearchText = false;
         }
      }
      private void Refresh()
      {
         string query = QueryText;
         int max = MaxResults;
         var matches = new List<KeyValuePair<int, CommandPaletteItem>>();
         IEnumerable source = ItemsSource;
         if (source != null)
         {
            foreach (object candidate in source)
            {
               var item = candidate as CommandPaletteItem;
               if (item == null)
               {
                  continue;
               }
               if (string.IsNullOrEmpty(query))
               {
                  matches.Add(new KeyValuePair<int, CommandPaletteItem>(1, item));
                  if (matches.Count >= max)
                  {
                     break;
                  }
                  continue;
               }
               int score = FuzzyMatcher.Score(query, (item.Title ?? string.Empty) + " " + (item.Keywords ?? string.Empty));
               if (score > 0)
               {
                  matches.Add(new KeyValuePair<int, CommandPaletteItem>(score, item));
               }
            }
         }
         if (!string.IsNullOrEmpty(query))
         {
            var indexed = new List<KeyValuePair<int, KeyValuePair<int, CommandPaletteItem>>>();
            for (int i = 0; i < matches.Count; i++)
            {
               indexed.Add(new KeyValuePair<int, KeyValuePair<int, CommandPaletteItem>>(i, matches[i]));
            }
            indexed.Sort((a, b) =>
            {
               int byScore = b.Value.Key.CompareTo(a.Value.Key);
               return byScore != 0 ? byScore : a.Key.CompareTo(b.Key);
            });
            matches.Clear();
            foreach (KeyValuePair<int, KeyValuePair<int, CommandPaletteItem>> entry in indexed)
            {
               matches.Add(entry.Value);
            }
         }
         _results.Clear();
         for (int i = 0; i < matches.Count && i < max; i++)
         {
            _results.Add(matches[i].Value);
         }
         SetHighlight(_results.Count > 0 ? 0 : -1);
      }
      private void SetHighlight(int index)
      {
         _highlightedIndex = index;
         if (_resultsList != null)
         {
            _resultsList.SelectedIndex = index;
            if (index >= 0 && _resultsList.SelectedItem != null)
            {
               _resultsList.ScrollIntoView(_resultsList.SelectedItem);
            }
         }
      }
      internal bool HandleKey(Key key, ModifierKeys modifiers)
      {
         int count = _results.Count;
         switch (key)
         {
            case Key.Down:
               if (count > 0)
               {
                  SetHighlight((_highlightedIndex + 1) % count);
               }
               return true;
            case Key.Up:
               if (count > 0)
               {
                  SetHighlight(_highlightedIndex <= 0 ? count - 1 : _highlightedIndex - 1);
               }
               return true;
            case Key.PageDown:
               if (count > 0)
               {
                  SetHighlight(Math.Min(count - 1, Math.Max(0, _highlightedIndex) + PageSize));
               }
               return true;
            case Key.PageUp:
               if (count > 0)
               {
                  SetHighlight(Math.Max(0, _highlightedIndex - PageSize));
               }
               return true;
            case Key.Enter:
               if (_highlightedIndex >= 0 && _highlightedIndex < count)
               {
                  Invoke(_results[_highlightedIndex]);
               }
               return true;
            case Key.Escape:
               IsOpen = false;
               return true;
            default:
               return false;
         }
      }
      internal void Invoke(CommandPaletteItem item)
      {
         if (item == null)
         {
            return;
         }
         IsOpen = false;
         RaiseEvent(new CommandPaletteItemInvokedEventArgs(ItemInvokedEvent, this, item));
         ICommand command = item.Command;
         if (command != null && command.CanExecute(item.CommandParameter))
         {
            command.Execute(item.CommandParameter);
         }
      }
      private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
      {
         if (_syncingSearchText)
         {
            return;
         }
         SetQuery(_searchBox.Text);
      }
      private void OnSearchPreviewKeyDown(object sender, KeyEventArgs e)
      {
         if (HandleKey(e.Key, Keyboard.Modifiers))
         {
            e.Handled = true;
         }
      }
      private void OnResultsPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
      {
         var container = ItemsControl.ContainerFromElement(_resultsList, e.OriginalSource as DependencyObject) as ListBoxItem;
         if (container == null)
         {
            return;
         }
         var item = _resultsList.ItemContainerGenerator.ItemFromContainer(container) as CommandPaletteItem;
         if (item != null)
         {
            Invoke(item);
            e.Handled = true;
         }
      }
   }
   internal sealed class CommandPaletteAutomationPeer : FrameworkElementAutomationPeer
   {
      internal CommandPaletteAutomationPeer(CommandPalette owner) : base(owner)
      {
      }
      protected override string GetClassNameCore()
      {
         return nameof(CommandPalette);
      }
      protected override AutomationControlType GetAutomationControlTypeCore()
      {
         return AutomationControlType.Window;
      }
      protected override string GetNameCore()
      {
         string name = base.GetNameCore();
         return string.IsNullOrEmpty(name) ? ((CommandPalette)Owner).PlaceholderText ?? string.Empty : name;
      }
   }
}
