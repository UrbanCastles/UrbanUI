using System;
using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using UrbanUI.WPF.Diagnostics;
namespace UrbanUI.WPF.Controls
{
   /// <summary>Where the spin buttons of a <see cref="NumberBox"/> are shown.</summary>
   public enum NumberBoxSpinButtonPlacement
   {
      /// <summary>No spin buttons.</summary>
      Hidden = 0,
      /// <summary>Spin buttons inside the box, at its end.</summary>
      Inline = 1
   }
   /// <summary>A numeric input with optional spin buttons, range limits and keyboard stepping.</summary>
   [TemplatePart(Name = PartTextBox, Type = typeof(TextBox))]
   [TemplatePart(Name = PartUpButton, Type = typeof(RepeatButton))]
   [TemplatePart(Name = PartDownButton, Type = typeof(RepeatButton))]
   public class NumberBox : Control
   {
      private const string PartTextBox = "PART_TextBox";
      private const string PartUpButton = "PART_UpButton";
      private const string PartDownButton = "PART_DownButton";
      private TextBox _textBox;
      private RepeatButton _upButton;
      private RepeatButton _downButton;
      private bool _updatingText;
      static NumberBox()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(NumberBox), new FrameworkPropertyMetadata(typeof(NumberBox)));
      }
      #region DP: Value
      /// <summary>Identifies the <see cref="Value"/> dependency property.</summary>
      public static readonly DependencyProperty ValueProperty =
         DependencyProperty.Register(nameof(Value), typeof(double), typeof(NumberBox),
            new FrameworkPropertyMetadata(double.NaN, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged, CoerceValue));
      /// <summary>Gets or sets the value. NaN means no value. The value is kept between <see cref="Minimum"/> and <see cref="Maximum"/>.</summary>
      public double Value
      {
         get => (double)GetValue(ValueProperty);
         set => SetValue(ValueProperty, value);
      }
      #endregion DP: Value
      #region DP: Minimum
      /// <summary>Identifies the <see cref="Minimum"/> dependency property.</summary>
      public static readonly DependencyProperty MinimumProperty =
         DependencyProperty.Register(nameof(Minimum), typeof(double), typeof(NumberBox),
            new PropertyMetadata(double.NegativeInfinity, OnMinimumChanged), IsNotNaN);
      /// <summary>Gets or sets the lowest allowed value. The default is negative infinity; NaN is rejected.</summary>
      public double Minimum
      {
         get => (double)GetValue(MinimumProperty);
         set => SetValue(MinimumProperty, value);
      }
      #endregion DP: Minimum
      #region DP: Maximum
      /// <summary>Identifies the <see cref="Maximum"/> dependency property.</summary>
      public static readonly DependencyProperty MaximumProperty =
         DependencyProperty.Register(nameof(Maximum), typeof(double), typeof(NumberBox),
            new PropertyMetadata(double.PositiveInfinity, OnMaximumChanged, CoerceMaximum), IsNotNaN);
      /// <summary>Gets or sets the highest allowed value. It is raised to <see cref="Minimum"/> when lower; NaN is rejected.</summary>
      public double Maximum
      {
         get => (double)GetValue(MaximumProperty);
         set => SetValue(MaximumProperty, value);
      }
      #endregion DP: Maximum
      #region DP: SmallChange
      /// <summary>Identifies the <see cref="SmallChange"/> dependency property.</summary>
      public static readonly DependencyProperty SmallChangeProperty =
         DependencyProperty.Register(nameof(SmallChange), typeof(double), typeof(NumberBox), new PropertyMetadata(1.0), IsPositiveFinite);
      /// <summary>Gets or sets the step of the arrow keys and spin buttons. It must be greater than zero.</summary>
      public double SmallChange
      {
         get => (double)GetValue(SmallChangeProperty);
         set => SetValue(SmallChangeProperty, value);
      }
      #endregion DP: SmallChange
      #region DP: LargeChange
      /// <summary>Identifies the <see cref="LargeChange"/> dependency property.</summary>
      public static readonly DependencyProperty LargeChangeProperty =
         DependencyProperty.Register(nameof(LargeChange), typeof(double), typeof(NumberBox), new PropertyMetadata(10.0), IsPositiveFinite);
      /// <summary>Gets or sets the step of the Page Up and Page Down keys. It must be greater than zero.</summary>
      public double LargeChange
      {
         get => (double)GetValue(LargeChangeProperty);
         set => SetValue(LargeChangeProperty, value);
      }
      #endregion DP: LargeChange
      #region DP: NumberFormat
      /// <summary>Identifies the <see cref="NumberFormat"/> dependency property.</summary>
      public static readonly DependencyProperty NumberFormatProperty =
         DependencyProperty.Register(nameof(NumberFormat), typeof(string), typeof(NumberBox), new PropertyMetadata("G", OnDisplayChanged));
      /// <summary>Gets or sets the .NET numeric format string used to display the value. The default is "G".</summary>
      public string NumberFormat
      {
         get => (string)GetValue(NumberFormatProperty);
         set => SetValue(NumberFormatProperty, value);
      }
      #endregion DP: NumberFormat
      #region DP: IsWrapEnabled
      /// <summary>Identifies the <see cref="IsWrapEnabled"/> dependency property.</summary>
      public static readonly DependencyProperty IsWrapEnabledProperty =
         DependencyProperty.Register(nameof(IsWrapEnabled), typeof(bool), typeof(NumberBox), new PropertyMetadata(false));
      /// <summary>Gets or sets whether stepping past a limit jumps to the other limit. Needs finite limits.</summary>
      public bool IsWrapEnabled
      {
         get => (bool)GetValue(IsWrapEnabledProperty);
         set => SetValue(IsWrapEnabledProperty, value);
      }
      #endregion DP: IsWrapEnabled
      #region DP: SpinButtonPlacement
      /// <summary>Identifies the <see cref="SpinButtonPlacement"/> dependency property.</summary>
      public static readonly DependencyProperty SpinButtonPlacementProperty =
         DependencyProperty.Register(nameof(SpinButtonPlacement), typeof(NumberBoxSpinButtonPlacement), typeof(NumberBox),
            new PropertyMetadata(NumberBoxSpinButtonPlacement.Inline), IsDefinedPlacement);
      /// <summary>Gets or sets where the spin buttons appear. The default is Inline.</summary>
      public NumberBoxSpinButtonPlacement SpinButtonPlacement
      {
         get => (NumberBoxSpinButtonPlacement)GetValue(SpinButtonPlacementProperty);
         set => SetValue(SpinButtonPlacementProperty, value);
      }
      #endregion DP: SpinButtonPlacement
      #region DP: Header
      /// <summary>Identifies the <see cref="Header"/> dependency property.</summary>
      public static readonly DependencyProperty HeaderProperty =
         DependencyProperty.Register(nameof(Header), typeof(object), typeof(NumberBox), new PropertyMetadata(null));
      /// <summary>Gets or sets the content shown above the box.</summary>
      public object Header
      {
         get => GetValue(HeaderProperty);
         set => SetValue(HeaderProperty, value);
      }
      #endregion DP: Header
      #region DP: PlaceholderText
      /// <summary>Identifies the <see cref="PlaceholderText"/> dependency property.</summary>
      public static readonly DependencyProperty PlaceholderTextProperty =
         DependencyProperty.Register(nameof(PlaceholderText), typeof(string), typeof(NumberBox), new PropertyMetadata(null));
      /// <summary>Gets or sets the hint shown while the box is empty.</summary>
      public string PlaceholderText
      {
         get => (string)GetValue(PlaceholderTextProperty);
         set => SetValue(PlaceholderTextProperty, value);
      }
      #endregion DP: PlaceholderText
      #region DP: CornerRadius
      /// <summary>Identifies the <see cref="CornerRadius"/> dependency property.</summary>
      public static readonly DependencyProperty CornerRadiusProperty =
         DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(NumberBox), new PropertyMetadata(new CornerRadius(4)));
      /// <summary>Gets or sets the corner radius of the box.</summary>
      public CornerRadius CornerRadius
      {
         get => (CornerRadius)GetValue(CornerRadiusProperty);
         set => SetValue(CornerRadiusProperty, value);
      }
      #endregion DP: CornerRadius
      /// <summary>Identifies the <see cref="ValueChanged"/> routed event.</summary>
      public static readonly RoutedEvent ValueChangedEvent =
         EventManager.RegisterRoutedEvent(nameof(ValueChanged), RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<double>), typeof(NumberBox));
      /// <summary>Occurs when <see cref="Value"/> changes.</summary>
      public event RoutedPropertyChangedEventHandler<double> ValueChanged
      {
         add => AddHandler(ValueChangedEvent, value);
         remove => RemoveHandler(ValueChangedEvent, value);
      }
      private static bool IsNotNaN(object value)
      {
         return !double.IsNaN((double)value);
      }
      private static bool IsPositiveFinite(object value)
      {
         double number = (double)value;
         return !double.IsNaN(number) && !double.IsInfinity(number) && number > 0;
      }
      private static bool IsDefinedPlacement(object value)
      {
         return Enum.IsDefined(typeof(NumberBoxSpinButtonPlacement), value);
      }
      private static object CoerceValue(DependencyObject d, object baseValue)
      {
         var box = (NumberBox)d;
         return NumberBoxMath.Clamp((double)baseValue, box.Minimum, box.Maximum);
      }
      private static object CoerceMaximum(DependencyObject d, object baseValue)
      {
         double min = ((NumberBox)d).Minimum;
         return (double)baseValue < min ? min : baseValue;
      }
      private static void OnMinimumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         d.CoerceValue(MaximumProperty);
         d.CoerceValue(ValueProperty);
      }
      private static void OnMaximumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         d.CoerceValue(ValueProperty);
      }
      private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         var box = (NumberBox)d;
         box.UpdateText();
         box.RaiseEvent(new RoutedPropertyChangedEventArgs<double>((double)e.OldValue, (double)e.NewValue, ValueChangedEvent));
      }
      private static void OnDisplayChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((NumberBox)d).UpdateText();
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         if (_textBox != null)
         {
            _textBox.PreviewKeyDown -= OnTextBoxPreviewKeyDown;
            _textBox.LostKeyboardFocus -= OnTextBoxLostKeyboardFocus;
         }
         if (_upButton != null)
         {
            _upButton.Click -= OnUpClick;
         }
         if (_downButton != null)
         {
            _downButton.Click -= OnDownClick;
         }
         base.OnApplyTemplate();
         _textBox = GetTemplateChild(PartTextBox) as TextBox;
         _upButton = GetTemplateChild(PartUpButton) as RepeatButton;
         _downButton = GetTemplateChild(PartDownButton) as RepeatButton;
         if (_textBox != null)
         {
            _textBox.PreviewKeyDown += OnTextBoxPreviewKeyDown;
            _textBox.LostKeyboardFocus += OnTextBoxLostKeyboardFocus;
         }
         else
         {
            UrbanTrace.Verbose("NumberBox", "Template is missing PART_TextBox.");
         }
         if (_upButton != null)
         {
            _upButton.Click += OnUpClick;
         }
         if (_downButton != null)
         {
            _downButton.Click += OnDownClick;
         }
         UpdateText();
      }
      /// <inheritdoc />
      protected override AutomationPeer OnCreateAutomationPeer()
      {
         return new NumberBoxAutomationPeer(this);
      }
      internal TextBox InputTextBox => _textBox;
      internal bool HandleKey(Key key, ModifierKeys modifiers)
      {
         switch (key)
         {
            case Key.Up:
               StepBy(SmallChange);
               return true;
            case Key.Down:
               StepBy(-SmallChange);
               return true;
            case Key.PageUp:
               StepBy(LargeChange);
               return true;
            case Key.PageDown:
               StepBy(-LargeChange);
               return true;
            case Key.Enter:
               CommitText();
               return true;
            case Key.Escape:
               UpdateText();
               return true;
            default:
               return false;
         }
      }
      internal void StepBy(double delta)
      {
         CommitText();
         Value = NumberBoxMath.Step(Value, delta, Minimum, Maximum, IsWrapEnabled);
      }
      internal void CommitText()
      {
         if (_textBox == null)
         {
            return;
         }
         if (NumberBoxMath.TryParse(_textBox.Text, CultureInfo.CurrentCulture, out double parsed))
         {
            Value = parsed;
         }
         UpdateText();
      }
      private void UpdateText()
      {
         if (_textBox == null || _updatingText)
         {
            return;
         }
         _updatingText = true;
         try
         {
            _textBox.Text = NumberBoxMath.Format(Value, NumberFormat, CultureInfo.CurrentCulture);
         }
         finally
         {
            _updatingText = false;
         }
      }
      private void OnTextBoxPreviewKeyDown(object sender, KeyEventArgs e)
      {
         if (HandleKey(e.Key, Keyboard.Modifiers))
         {
            e.Handled = true;
         }
      }
      private void OnTextBoxLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
      {
         CommitText();
      }
      private void OnUpClick(object sender, RoutedEventArgs e)
      {
         StepBy(SmallChange);
      }
      private void OnDownClick(object sender, RoutedEventArgs e)
      {
         StepBy(-SmallChange);
      }
   }
   internal sealed class NumberBoxAutomationPeer : FrameworkElementAutomationPeer, IRangeValueProvider
   {
      internal NumberBoxAutomationPeer(NumberBox owner) : base(owner)
      {
      }
      private NumberBox Box => (NumberBox)Owner;
      protected override string GetClassNameCore()
      {
         return nameof(NumberBox);
      }
      protected override AutomationControlType GetAutomationControlTypeCore()
      {
         return AutomationControlType.Spinner;
      }
      protected override string GetNameCore()
      {
         string name = base.GetNameCore();
         if (!string.IsNullOrEmpty(name))
         {
            return name;
         }
         return Box.Header?.ToString() ?? string.Empty;
      }
      public override object GetPattern(PatternInterface patternInterface)
      {
         return patternInterface == PatternInterface.RangeValue ? this : base.GetPattern(patternInterface);
      }
      double IRangeValueProvider.Value => double.IsNaN(Box.Value) ? 0 : Box.Value;
      bool IRangeValueProvider.IsReadOnly => !IsEnabled();
      double IRangeValueProvider.Maximum => Box.Maximum;
      double IRangeValueProvider.Minimum => Box.Minimum;
      double IRangeValueProvider.LargeChange => Box.LargeChange;
      double IRangeValueProvider.SmallChange => Box.SmallChange;
      void IRangeValueProvider.SetValue(double value)
      {
         if (!IsEnabled())
         {
            throw new ElementNotEnabledException();
         }
         Box.Value = value;
      }
   }
}
