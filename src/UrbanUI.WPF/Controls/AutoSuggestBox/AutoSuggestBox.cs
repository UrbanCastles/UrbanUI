using System;
using System.Collections;
using System.Collections.Specialized;
using System.Reflection;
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
   /// <summary>A text box that shows a list of suggestions while the user types. Filtering is done by the consumer in <see cref="TextChanged"/>.</summary>
   [TemplatePart(Name = PartTextBox, Type = typeof(TextBox))]
   [TemplatePart(Name = PartPopup, Type = typeof(Popup))]
   [TemplatePart(Name = PartSuggestionsList, Type = typeof(ListBox))]
   [TemplatePart(Name = PartQueryButton, Type = typeof(ButtonBase))]
   public class AutoSuggestBox : Control
   {
      private const string PartTextBox = "PART_TextBox";
      private const string PartPopup = "PART_Popup";
      private const string PartSuggestionsList = "PART_SuggestionsList";
      private const string PartQueryButton = "PART_QueryButton";
      private TextBox _textBox;
      private ListBox _list;
      private ButtonBase _queryButton;
      private AutoSuggestionBoxTextChangeReason _lastReason = AutoSuggestionBoxTextChangeReason.ProgrammaticChange;
      private AutoSuggestionBoxTextChangeReason _changeReason = AutoSuggestionBoxTextChangeReason.ProgrammaticChange;
      private bool _syncingText;
      private bool _textBoxFocused;
      private int _highlightedIndex = -1;
      private INotifyCollectionChanged _observedSource;
      static AutoSuggestBox()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(AutoSuggestBox), new FrameworkPropertyMetadata(typeof(AutoSuggestBox)));
      }
      #region DP: Text
      /// <summary>Identifies the <see cref="Text"/> dependency property.</summary>
      public static readonly DependencyProperty TextProperty =
         DependencyProperty.Register(nameof(Text), typeof(string), typeof(AutoSuggestBox),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnTextChanged, CoerceText));
      /// <summary>Gets or sets the text in the box.</summary>
      public string Text
      {
         get => (string)GetValue(TextProperty);
         set => SetValue(TextProperty, value);
      }
      #endregion DP: Text
      #region DP: PlaceholderText
      /// <summary>Identifies the <see cref="PlaceholderText"/> dependency property.</summary>
      public static readonly DependencyProperty PlaceholderTextProperty =
         DependencyProperty.Register(nameof(PlaceholderText), typeof(string), typeof(AutoSuggestBox), new PropertyMetadata(null));
      /// <summary>Gets or sets the hint shown while the box is empty.</summary>
      public string PlaceholderText
      {
         get => (string)GetValue(PlaceholderTextProperty);
         set => SetValue(PlaceholderTextProperty, value);
      }
      #endregion DP: PlaceholderText
      #region DP: Header
      /// <summary>Identifies the <see cref="Header"/> dependency property.</summary>
      public static readonly DependencyProperty HeaderProperty =
         DependencyProperty.Register(nameof(Header), typeof(object), typeof(AutoSuggestBox), new PropertyMetadata(null));
      /// <summary>Gets or sets the content shown above the box.</summary>
      public object Header
      {
         get => GetValue(HeaderProperty);
         set => SetValue(HeaderProperty, value);
      }
      #endregion DP: Header
      #region DP: ItemsSource
      /// <summary>Identifies the <see cref="ItemsSource"/> dependency property.</summary>
      public static readonly DependencyProperty ItemsSourceProperty =
         DependencyProperty.Register(nameof(ItemsSource), typeof(IEnumerable), typeof(AutoSuggestBox), new PropertyMetadata(null, OnItemsSourceChanged));
      /// <summary>Gets or sets the suggestions to show.</summary>
      public IEnumerable ItemsSource
      {
         get => (IEnumerable)GetValue(ItemsSourceProperty);
         set => SetValue(ItemsSourceProperty, value);
      }
      #endregion DP: ItemsSource
      #region DP: DisplayMemberPath
      /// <summary>Identifies the <see cref="DisplayMemberPath"/> dependency property.</summary>
      public static readonly DependencyProperty DisplayMemberPathProperty =
         DependencyProperty.Register(nameof(DisplayMemberPath), typeof(string), typeof(AutoSuggestBox), new PropertyMetadata(null));
      /// <summary>Gets or sets the property path used to show and to copy a suggestion into the text.</summary>
      public string DisplayMemberPath
      {
         get => (string)GetValue(DisplayMemberPathProperty);
         set => SetValue(DisplayMemberPathProperty, value);
      }
      #endregion DP: DisplayMemberPath
      #region DP: ItemTemplate
      /// <summary>Identifies the <see cref="ItemTemplate"/> dependency property.</summary>
      public static readonly DependencyProperty ItemTemplateProperty =
         DependencyProperty.Register(nameof(ItemTemplate), typeof(DataTemplate), typeof(AutoSuggestBox), new PropertyMetadata(null));
      /// <summary>Gets or sets the template of one suggestion.</summary>
      public DataTemplate ItemTemplate
      {
         get => (DataTemplate)GetValue(ItemTemplateProperty);
         set => SetValue(ItemTemplateProperty, value);
      }
      #endregion DP: ItemTemplate
      #region DP: IsSuggestionListOpen
      /// <summary>Identifies the <see cref="IsSuggestionListOpen"/> dependency property.</summary>
      public static readonly DependencyProperty IsSuggestionListOpenProperty =
         DependencyProperty.Register(nameof(IsSuggestionListOpen), typeof(bool), typeof(AutoSuggestBox),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsSuggestionListOpenChanged));
      /// <summary>Gets or sets whether the suggestion list is shown.</summary>
      public bool IsSuggestionListOpen
      {
         get => (bool)GetValue(IsSuggestionListOpenProperty);
         set => SetValue(IsSuggestionListOpenProperty, value);
      }
      #endregion DP: IsSuggestionListOpen
      #region DP: QueryIcon
      /// <summary>Identifies the <see cref="QueryIcon"/> dependency property.</summary>
      public static readonly DependencyProperty QueryIconProperty =
         DependencyProperty.Register(nameof(QueryIcon), typeof(Geometry), typeof(AutoSuggestBox), new PropertyMetadata(UrbanIcons.Search));
      /// <summary>Gets or sets the icon of the query button.</summary>
      public Geometry QueryIcon
      {
         get => (Geometry)GetValue(QueryIconProperty);
         set => SetValue(QueryIconProperty, value);
      }
      #endregion DP: QueryIcon
      #region DP: MaxSuggestionListHeight
      /// <summary>Identifies the <see cref="MaxSuggestionListHeight"/> dependency property.</summary>
      public static readonly DependencyProperty MaxSuggestionListHeightProperty =
         DependencyProperty.Register(nameof(MaxSuggestionListHeight), typeof(double), typeof(AutoSuggestBox), new PropertyMetadata(320.0));
      /// <summary>Gets or sets the tallest the suggestion list can grow.</summary>
      public double MaxSuggestionListHeight
      {
         get => (double)GetValue(MaxSuggestionListHeightProperty);
         set => SetValue(MaxSuggestionListHeightProperty, value);
      }
      #endregion DP: MaxSuggestionListHeight
      #region DP: UpdateTextOnSelect
      /// <summary>Identifies the <see cref="UpdateTextOnSelect"/> dependency property.</summary>
      public static readonly DependencyProperty UpdateTextOnSelectProperty =
         DependencyProperty.Register(nameof(UpdateTextOnSelect), typeof(bool), typeof(AutoSuggestBox), new PropertyMetadata(true));
      /// <summary>Gets or sets whether choosing a suggestion copies its display text into the box.</summary>
      public bool UpdateTextOnSelect
      {
         get => (bool)GetValue(UpdateTextOnSelectProperty);
         set => SetValue(UpdateTextOnSelectProperty, value);
      }
      #endregion DP: UpdateTextOnSelect
      #region DP: CornerRadius
      /// <summary>Identifies the <see cref="CornerRadius"/> dependency property.</summary>
      public static readonly DependencyProperty CornerRadiusProperty =
         DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(AutoSuggestBox), new PropertyMetadata(new CornerRadius(4)));
      /// <summary>Gets or sets the corner radius of the box.</summary>
      public CornerRadius CornerRadius
      {
         get => (CornerRadius)GetValue(CornerRadiusProperty);
         set => SetValue(CornerRadiusProperty, value);
      }
      #endregion DP: CornerRadius
      #region Events
      /// <summary>Identifies the <see cref="TextChanged"/> routed event.</summary>
      public static readonly RoutedEvent TextChangedEvent =
         EventManager.RegisterRoutedEvent(nameof(TextChanged), RoutingStrategy.Bubble, typeof(EventHandler<AutoSuggestBoxTextChangedEventArgs>), typeof(AutoSuggestBox));
      /// <summary>Occurs when the text changes. Update <see cref="ItemsSource"/> here when the reason is user input.</summary>
      public event EventHandler<AutoSuggestBoxTextChangedEventArgs> TextChanged
      {
         add => AddHandler(TextChangedEvent, value);
         remove => RemoveHandler(TextChangedEvent, value);
      }
      /// <summary>Identifies the <see cref="SuggestionChosen"/> routed event.</summary>
      public static readonly RoutedEvent SuggestionChosenEvent =
         EventManager.RegisterRoutedEvent(nameof(SuggestionChosen), RoutingStrategy.Bubble, typeof(EventHandler<AutoSuggestBoxSuggestionChosenEventArgs>), typeof(AutoSuggestBox));
      /// <summary>Occurs when the user chooses a suggestion.</summary>
      public event EventHandler<AutoSuggestBoxSuggestionChosenEventArgs> SuggestionChosen
      {
         add => AddHandler(SuggestionChosenEvent, value);
         remove => RemoveHandler(SuggestionChosenEvent, value);
      }
      /// <summary>Identifies the <see cref="QuerySubmitted"/> routed event.</summary>
      public static readonly RoutedEvent QuerySubmittedEvent =
         EventManager.RegisterRoutedEvent(nameof(QuerySubmitted), RoutingStrategy.Bubble, typeof(EventHandler<AutoSuggestBoxQuerySubmittedEventArgs>), typeof(AutoSuggestBox));
      /// <summary>Occurs when the user submits the query with Enter, the query button or by clicking a suggestion.</summary>
      public event EventHandler<AutoSuggestBoxQuerySubmittedEventArgs> QuerySubmitted
      {
         add => AddHandler(QuerySubmittedEvent, value);
         remove => RemoveHandler(QuerySubmittedEvent, value);
      }
      #endregion Events
      private static object CoerceText(DependencyObject d, object baseValue)
      {
         return baseValue ?? string.Empty;
      }
      private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         var box = (AutoSuggestBox)d;
         AutoSuggestionBoxTextChangeReason reason = box._changeReason;
         box._lastReason = reason;
         box.PushTextToTextBox();
         box.RaiseEvent(new AutoSuggestBoxTextChangedEventArgs(TextChangedEvent, box, reason));
         if (reason != AutoSuggestionBoxTextChangeReason.UserInput)
         {
            box.IsSuggestionListOpen = false;
         }
      }
      private static void OnItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         var box = (AutoSuggestBox)d;
         box.ObserveSource(e.NewValue as IEnumerable);
         box._highlightedIndex = -1;
         box.UpdateListOpen();
      }
      private static void OnIsSuggestionListOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         var box = (AutoSuggestBox)d;
         if (!(bool)e.NewValue)
         {
            box.SetHighlight(-1);
         }
      }
      private void ObserveSource(IEnumerable source)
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
         _highlightedIndex = -1;
         UpdateListOpen();
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         if (_textBox != null)
         {
            _textBox.TextChanged -= OnTextBoxTextChanged;
            _textBox.PreviewKeyDown -= OnTextBoxPreviewKeyDown;
            _textBox.GotKeyboardFocus -= OnTextBoxGotKeyboardFocus;
            _textBox.LostKeyboardFocus -= OnTextBoxLostKeyboardFocus;
         }
         if (_list != null)
         {
            _list.PreviewMouseLeftButtonUp -= OnListPreviewMouseLeftButtonUp;
         }
         if (_queryButton != null)
         {
            _queryButton.Click -= OnQueryButtonClick;
         }
         base.OnApplyTemplate();
         _textBox = GetTemplateChild(PartTextBox) as TextBox;
         _list = GetTemplateChild(PartSuggestionsList) as ListBox;
         _queryButton = GetTemplateChild(PartQueryButton) as ButtonBase;
         if (_textBox != null)
         {
            _textBox.TextChanged += OnTextBoxTextChanged;
            _textBox.PreviewKeyDown += OnTextBoxPreviewKeyDown;
            _textBox.GotKeyboardFocus += OnTextBoxGotKeyboardFocus;
            _textBox.LostKeyboardFocus += OnTextBoxLostKeyboardFocus;
            PushTextToTextBox();
         }
         else
         {
            UrbanTrace.Verbose("AutoSuggestBox", "Template is missing PART_TextBox.");
         }
         if (_list != null)
         {
            _list.PreviewMouseLeftButtonUp += OnListPreviewMouseLeftButtonUp;
         }
         else
         {
            UrbanTrace.Verbose("AutoSuggestBox", "Template is missing PART_SuggestionsList.");
         }
         if (_queryButton != null)
         {
            _queryButton.Click += OnQueryButtonClick;
         }
      }
      /// <inheritdoc />
      protected override AutomationPeer OnCreateAutomationPeer()
      {
         return new AutoSuggestBoxAutomationPeer(this);
      }
      internal TextBox InputTextBox => _textBox;
      internal int HighlightedIndex => _highlightedIndex;
      /// <summary>Called by the text box handler: records user input, raises <see cref="TextChanged"/> and updates the list state.</summary>
      internal void NotifyTextBoxTextChanged(string newText, bool hasFocus)
      {
         if (_syncingText)
         {
            return;
         }
         _textBoxFocused = hasFocus;
         SetTextInternal(newText ?? string.Empty, AutoSuggestionBoxTextChangeReason.UserInput);
         UpdateListOpen();
      }
      /// <summary>Called by the focus handlers: opens the list when focus arrives after user input, closes it on focus loss.</summary>
      internal void NotifyTextBoxFocus(bool focused)
      {
         _textBoxFocused = focused;
         if (focused)
         {
            UpdateListOpen();
         }
         else
         {
            IsSuggestionListOpen = false;
         }
      }
      internal void UpdateListOpen()
      {
         bool open = _textBoxFocused && _lastReason == AutoSuggestionBoxTextChangeReason.UserInput && GetItemCount() > 0;
         if (IsSuggestionListOpen != open)
         {
            IsSuggestionListOpen = open;
         }
      }
      internal bool HandleKey(Key key, ModifierKeys modifiers)
      {
         switch (key)
         {
            case Key.Down:
               return MoveHighlight(1);
            case Key.Up:
               return MoveHighlight(-1);
            case Key.Enter:
               SubmitHighlighted();
               return true;
            case Key.Escape:
               bool wasOpen = IsSuggestionListOpen;
               if (wasOpen)
               {
                  IsSuggestionListOpen = false;
               }
               return wasOpen;
            case Key.Tab:
               IsSuggestionListOpen = false;
               return false;
            default:
               return false;
         }
      }
      internal void ChooseSuggestion(object item)
      {
         RaiseEvent(new AutoSuggestBoxSuggestionChosenEventArgs(SuggestionChosenEvent, this, item));
         if (UpdateTextOnSelect)
         {
            SetTextInternal(GetDisplayText(item), AutoSuggestionBoxTextChangeReason.SuggestionChosen);
         }
         IsSuggestionListOpen = false;
         RaiseEvent(new AutoSuggestBoxQuerySubmittedEventArgs(QuerySubmittedEvent, this, Text, item));
      }
      internal void SubmitQuery()
      {
         IsSuggestionListOpen = false;
         RaiseEvent(new AutoSuggestBoxQuerySubmittedEventArgs(QuerySubmittedEvent, this, Text, null));
      }
      private void SubmitHighlighted()
      {
         if (IsSuggestionListOpen && _highlightedIndex >= 0 && TryGetItem(_highlightedIndex, out object item))
         {
            ChooseSuggestion(item);
         }
         else
         {
            SubmitQuery();
         }
      }
      private bool MoveHighlight(int delta)
      {
         int count = GetItemCount();
         if (count == 0)
         {
            return false;
         }
         if (!IsSuggestionListOpen)
         {
            IsSuggestionListOpen = true;
            SetHighlight(delta > 0 ? 0 : count - 1);
            return true;
         }
         int next;
         if (_highlightedIndex < 0)
         {
            next = delta > 0 ? 0 : count - 1;
         }
         else
         {
            next = (_highlightedIndex + delta + count) % count;
         }
         SetHighlight(next);
         return true;
      }
      private void SetHighlight(int index)
      {
         _highlightedIndex = index;
         if (_list != null)
         {
            _list.SelectedIndex = index;
            if (index >= 0)
            {
               _list.ScrollIntoView(_list.SelectedItem);
            }
         }
      }
      private void SetTextInternal(string text, AutoSuggestionBoxTextChangeReason reason)
      {
         AutoSuggestionBoxTextChangeReason previous = _changeReason;
         _changeReason = reason;
         try
         {
            SetCurrentValue(TextProperty, text);
         }
         finally
         {
            _changeReason = previous;
         }
         _lastReason = reason;
      }
      private void PushTextToTextBox()
      {
         if (_textBox == null || _textBox.Text == Text)
         {
            return;
         }
         _syncingText = true;
         try
         {
            _textBox.Text = Text;
            _textBox.CaretIndex = _textBox.Text.Length;
         }
         finally
         {
            _syncingText = false;
         }
      }
      private int GetItemCount()
      {
         IEnumerable source = ItemsSource;
         if (source == null)
         {
            return 0;
         }
         if (source is ICollection collection)
         {
            return collection.Count;
         }
         int count = 0;
         foreach (object unused in source)
         {
            count++;
         }
         return count;
      }
      private bool TryGetItem(int index, out object item)
      {
         item = null;
         IEnumerable source = ItemsSource;
         if (source == null || index < 0)
         {
            return false;
         }
         int i = 0;
         foreach (object candidate in source)
         {
            if (i == index)
            {
               item = candidate;
               return true;
            }
            i++;
         }
         return false;
      }
      private string GetDisplayText(object item)
      {
         if (item == null)
         {
            return string.Empty;
         }
         string path = DisplayMemberPath;
         if (!string.IsNullOrEmpty(path))
         {
            object value = item;
            foreach (string segment in path.Split('.'))
            {
               PropertyInfo property = value?.GetType().GetProperty(segment);
               if (property == null)
               {
                  value = null;
                  break;
               }
               value = property.GetValue(value, null);
            }
            if (value != null)
            {
               return value.ToString();
            }
         }
         return item.ToString();
      }
      private void OnTextBoxTextChanged(object sender, TextChangedEventArgs e)
      {
         NotifyTextBoxTextChanged(_textBox.Text, _textBox.IsKeyboardFocusWithin);
      }
      private void OnTextBoxPreviewKeyDown(object sender, KeyEventArgs e)
      {
         if (HandleKey(e.Key, Keyboard.Modifiers))
         {
            e.Handled = true;
         }
      }
      private void OnTextBoxGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
      {
         NotifyTextBoxFocus(true);
      }
      private void OnTextBoxLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
      {
         NotifyTextBoxFocus(false);
      }
      private void OnQueryButtonClick(object sender, RoutedEventArgs e)
      {
         SubmitQuery();
         e.Handled = true;
      }
      private void OnListPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
      {
         var container = ItemsControl.ContainerFromElement(_list, e.OriginalSource as DependencyObject) as ListBoxItem;
         if (container == null)
         {
            return;
         }
         object item = _list.ItemContainerGenerator.ItemFromContainer(container);
         if (item != DependencyProperty.UnsetValue)
         {
            ChooseSuggestion(item);
            e.Handled = true;
         }
      }
   }
   internal sealed class AutoSuggestBoxAutomationPeer : FrameworkElementAutomationPeer
   {
      internal AutoSuggestBoxAutomationPeer(AutoSuggestBox owner) : base(owner)
      {
      }
      protected override string GetClassNameCore()
      {
         return nameof(AutoSuggestBox);
      }
      protected override System.Windows.Automation.Peers.AutomationControlType GetAutomationControlTypeCore()
      {
         return System.Windows.Automation.Peers.AutomationControlType.Group;
      }
      protected override string GetNameCore()
      {
         string name = base.GetNameCore();
         if (!string.IsNullOrEmpty(name))
         {
            return name;
         }
         var box = (AutoSuggestBox)Owner;
         return box.Header?.ToString() ?? box.PlaceholderText ?? string.Empty;
      }
   }
}
