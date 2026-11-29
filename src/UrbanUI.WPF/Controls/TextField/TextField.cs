using System;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using UrbanUI.WPF.Diagnostics;
namespace UrbanUI.WPF.Controls
{
   /// <summary>A text box with header, placeholder, helper and error text, a leading icon and a clear button.</summary>
   [TemplatePart(Name = PartContentHost, Type = typeof(ScrollViewer))]
   [TemplatePart(Name = PartClearButton, Type = typeof(ButtonBase))]
   public class TextField : TextBox
   {
      private const string PartContentHost = "PART_ContentHost";
      private const string PartClearButton = "PART_ClearButton";
      private ButtonBase _clearButton;
      static TextField()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(TextField), new FrameworkPropertyMetadata(typeof(TextField)));
      }
      #region DP: Header
      /// <summary>Identifies the <see cref="Header"/> dependency property.</summary>
      public static readonly DependencyProperty HeaderProperty =
         DependencyProperty.Register(nameof(Header), typeof(object), typeof(TextField), new PropertyMetadata(null));
      /// <summary>Gets or sets the content shown above the field.</summary>
      public object Header
      {
         get => GetValue(HeaderProperty);
         set => SetValue(HeaderProperty, value);
      }
      #endregion DP: Header
      #region DP: PlaceholderText
      /// <summary>Identifies the <see cref="PlaceholderText"/> dependency property.</summary>
      public static readonly DependencyProperty PlaceholderTextProperty =
         DependencyProperty.Register(nameof(PlaceholderText), typeof(string), typeof(TextField), new PropertyMetadata(null));
      /// <summary>Gets or sets the hint shown while the field is empty.</summary>
      public string PlaceholderText
      {
         get => (string)GetValue(PlaceholderTextProperty);
         set => SetValue(PlaceholderTextProperty, value);
      }
      #endregion DP: PlaceholderText
      #region DP: HelperText
      /// <summary>Identifies the <see cref="HelperText"/> dependency property.</summary>
      public static readonly DependencyProperty HelperTextProperty =
         DependencyProperty.Register(nameof(HelperText), typeof(string), typeof(TextField), new PropertyMetadata(null));
      /// <summary>Gets or sets the text shown below the field while there is no error.</summary>
      public string HelperText
      {
         get => (string)GetValue(HelperTextProperty);
         set => SetValue(HelperTextProperty, value);
      }
      #endregion DP: HelperText
      #region DP: ErrorText
      /// <summary>Identifies the <see cref="ErrorText"/> dependency property.</summary>
      public static readonly DependencyProperty ErrorTextProperty =
         DependencyProperty.Register(nameof(ErrorText), typeof(string), typeof(TextField), new PropertyMetadata(null, OnErrorStateChanged));
      /// <summary>Gets or sets the error message. A non-empty value puts the field in the error state.</summary>
      public string ErrorText
      {
         get => (string)GetValue(ErrorTextProperty);
         set => SetValue(ErrorTextProperty, value);
      }
      #endregion DP: ErrorText
      #region DP: Icon
      /// <summary>Identifies the <see cref="Icon"/> dependency property.</summary>
      public static readonly DependencyProperty IconProperty =
         DependencyProperty.Register(nameof(Icon), typeof(Geometry), typeof(TextField), new PropertyMetadata(null));
      /// <summary>Gets or sets the geometry drawn at the start of the field.</summary>
      public Geometry Icon
      {
         get => (Geometry)GetValue(IconProperty);
         set => SetValue(IconProperty, value);
      }
      #endregion DP: Icon
      #region DP: IsClearButtonEnabled
      /// <summary>Identifies the <see cref="IsClearButtonEnabled"/> dependency property.</summary>
      public static readonly DependencyProperty IsClearButtonEnabledProperty =
         DependencyProperty.Register(nameof(IsClearButtonEnabled), typeof(bool), typeof(TextField), new PropertyMetadata(true, OnClearStateChanged));
      /// <summary>Gets or sets whether the clear button can appear. The default is true.</summary>
      public bool IsClearButtonEnabled
      {
         get => (bool)GetValue(IsClearButtonEnabledProperty);
         set => SetValue(IsClearButtonEnabledProperty, value);
      }
      #endregion DP: IsClearButtonEnabled
      #region DP: CornerRadius
      /// <summary>Identifies the <see cref="CornerRadius"/> dependency property.</summary>
      public static readonly DependencyProperty CornerRadiusProperty =
         DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(TextField), new PropertyMetadata(new CornerRadius(4)));
      /// <summary>Gets or sets the corner radius of the field.</summary>
      public CornerRadius CornerRadius
      {
         get => (CornerRadius)GetValue(CornerRadiusProperty);
         set => SetValue(CornerRadiusProperty, value);
      }
      #endregion DP: CornerRadius
      #region DP: HasError
      private static readonly DependencyPropertyKey HasErrorPropertyKey =
         DependencyProperty.RegisterReadOnly(nameof(HasError), typeof(bool), typeof(TextField), new PropertyMetadata(false));
      /// <summary>Identifies the <see cref="HasError"/> dependency property.</summary>
      public static readonly DependencyProperty HasErrorProperty = HasErrorPropertyKey.DependencyProperty;
      /// <summary>Gets whether <see cref="ErrorText"/> is set or a binding validation error exists.</summary>
      public bool HasError => (bool)GetValue(HasErrorProperty);
      #endregion DP: HasError
      #region DP: DisplayErrorText
      private static readonly DependencyPropertyKey DisplayErrorTextPropertyKey =
         DependencyProperty.RegisterReadOnly(nameof(DisplayErrorText), typeof(string), typeof(TextField), new PropertyMetadata(string.Empty));
      /// <summary>Identifies the <see cref="DisplayErrorText"/> dependency property.</summary>
      public static readonly DependencyProperty DisplayErrorTextProperty = DisplayErrorTextPropertyKey.DependencyProperty;
      /// <summary>Gets the message shown in the error slot: <see cref="ErrorText"/> or the first validation error.</summary>
      public string DisplayErrorText => (string)GetValue(DisplayErrorTextProperty);
      #endregion DP: DisplayErrorText
      private static void OnErrorStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((TextField)d).UpdateErrorState();
      }
      private static void OnClearStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((TextField)d).UpdateClearButton();
      }
      /// <summary>Gets whether the field currently has keyboard focus. Overridable for tests.</summary>
      internal virtual bool IsFocusWithinField => IsKeyboardFocusWithin;
      internal bool IsClearButtonVisible
      {
         get
         {
            return IsClearButtonEnabled && IsEnabled && !IsReadOnly && !AcceptsReturn
               && !string.IsNullOrEmpty(Text) && IsFocusWithinField;
         }
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         if (_clearButton != null)
         {
            _clearButton.Click -= OnClearClick;
         }
         base.OnApplyTemplate();
         _clearButton = GetTemplateChild(PartClearButton) as ButtonBase;
         if (_clearButton != null)
         {
            _clearButton.Click += OnClearClick;
         }
         else
         {
            UrbanTrace.Verbose("TextField", "Template is missing PART_ClearButton.");
         }
         UpdateErrorState();
         UpdateClearButton();
      }
      /// <inheritdoc />
      protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
      {
         base.OnPropertyChanged(e);
         if (e.Property == Validation.HasErrorProperty)
         {
            UpdateErrorState();
         }
         else if (e.Property == IsKeyboardFocusWithinProperty || e.Property == IsReadOnlyProperty
            || e.Property == AcceptsReturnProperty || e.Property == IsEnabledProperty)
         {
            UpdateClearButton();
         }
      }
      /// <inheritdoc />
      protected override void OnTextChanged(TextChangedEventArgs e)
      {
         base.OnTextChanged(e);
         UpdateClearButton();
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
      internal bool HandleKey(Key key, ModifierKeys modifiers)
      {
         if (key == Key.Escape && IsClearButtonVisible)
         {
            Clear();
            return true;
         }
         return false;
      }
      /// <inheritdoc />
      protected override AutomationPeer OnCreateAutomationPeer()
      {
         return new TextFieldAutomationPeer(this);
      }
      private void OnClearClick(object sender, RoutedEventArgs e)
      {
         Clear();
         Focus();
         e.Handled = true;
      }
      private void UpdateClearButton()
      {
         if (_clearButton != null)
         {
            _clearButton.Visibility = IsClearButtonVisible ? Visibility.Visible : Visibility.Collapsed;
         }
      }
      private void UpdateErrorState()
      {
         string message = ErrorText;
         bool validationError = Validation.GetHasError(this);
         if (string.IsNullOrEmpty(message) && validationError)
         {
            var errors = Validation.GetErrors(this);
            if (errors.Count > 0)
            {
               message = errors[0].ErrorContent?.ToString();
            }
         }
         SetValue(DisplayErrorTextPropertyKey, message ?? string.Empty);
         SetValue(HasErrorPropertyKey, !string.IsNullOrEmpty(ErrorText) || validationError);
      }
   }
   internal sealed class TextFieldAutomationPeer : TextBoxAutomationPeer
   {
      internal TextFieldAutomationPeer(TextField owner) : base(owner)
      {
      }
      protected override string GetClassNameCore()
      {
         return nameof(TextField);
      }
      protected override string GetNameCore()
      {
         string name = base.GetNameCore();
         if (!string.IsNullOrEmpty(name))
         {
            return name;
         }
         return ((TextField)Owner).Header?.ToString() ?? string.Empty;
      }
      protected override string GetHelpTextCore()
      {
         string help = base.GetHelpTextCore();
         if (!string.IsNullOrEmpty(help))
         {
            return help;
         }
         return ((TextField)Owner).PlaceholderText ?? string.Empty;
      }
   }
}
