using System;
using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
namespace UrbanUI.WPF.Controls
{
   /// <summary>The color family of a <see cref="Badge"/>.</summary>
   public enum BadgeAppearance
   {
      /// <summary>Accent color.</summary>
      Accent = 0,
      /// <summary>Neutral gray.</summary>
      Neutral = 1,
      /// <summary>Success status colors.</summary>
      Success = 2,
      /// <summary>Warning status colors.</summary>
      Warning = 3,
      /// <summary>Danger status colors.</summary>
      Danger = 4,
      /// <summary>Informational status colors.</summary>
      Informational = 5
   }
   /// <summary>A small count or status marker. Without text or value it shows as a dot.</summary>
   public class Badge : Control
   {
      static Badge()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(Badge), new FrameworkPropertyMetadata(typeof(Badge)));
         FocusableProperty.OverrideMetadata(typeof(Badge), new FrameworkPropertyMetadata(false));
      }
      /// <summary>Creates a badge that shows as a dot.</summary>
      public Badge()
      {
         UpdateDisplay();
      }
      #region DP: Value
      /// <summary>Identifies the <see cref="Value"/> dependency property.</summary>
      public static readonly DependencyProperty ValueProperty =
         DependencyProperty.Register(nameof(Value), typeof(int?), typeof(Badge), new PropertyMetadata(null, OnContentChanged));
      /// <summary>Gets or sets the number shown. Values above <see cref="MaxValue"/> show as "MaxValue+".</summary>
      public int? Value
      {
         get => (int?)GetValue(ValueProperty);
         set => SetValue(ValueProperty, value);
      }
      #endregion DP: Value
      #region DP: MaxValue
      /// <summary>Identifies the <see cref="MaxValue"/> dependency property.</summary>
      public static readonly DependencyProperty MaxValueProperty =
         DependencyProperty.Register(nameof(MaxValue), typeof(int), typeof(Badge),
            new PropertyMetadata(99, OnContentChanged, (d, value) => (int)value < 1 ? 1 : value));
      /// <summary>Gets or sets the largest number shown in full. Values below 1 are raised to 1.</summary>
      public int MaxValue
      {
         get => (int)GetValue(MaxValueProperty);
         set => SetValue(MaxValueProperty, value);
      }
      #endregion DP: MaxValue
      #region DP: Text
      /// <summary>Identifies the <see cref="Text"/> dependency property.</summary>
      public static readonly DependencyProperty TextProperty =
         DependencyProperty.Register(nameof(Text), typeof(string), typeof(Badge), new PropertyMetadata(null, OnContentChanged));
      /// <summary>Gets or sets free text. It takes precedence over <see cref="Value"/>.</summary>
      public string Text
      {
         get => (string)GetValue(TextProperty);
         set => SetValue(TextProperty, value);
      }
      #endregion DP: Text
      #region DP: Appearance
      /// <summary>Identifies the <see cref="Appearance"/> dependency property.</summary>
      public static readonly DependencyProperty AppearanceProperty =
         DependencyProperty.Register(nameof(Appearance), typeof(BadgeAppearance), typeof(Badge),
            new PropertyMetadata(BadgeAppearance.Accent), value => Enum.IsDefined(typeof(BadgeAppearance), value));
      /// <summary>Gets or sets the color family.</summary>
      public BadgeAppearance Appearance
      {
         get => (BadgeAppearance)GetValue(AppearanceProperty);
         set => SetValue(AppearanceProperty, value);
      }
      #endregion DP: Appearance
      #region DP: DisplayText
      private static readonly DependencyPropertyKey DisplayTextPropertyKey =
         DependencyProperty.RegisterReadOnly(nameof(DisplayText), typeof(string), typeof(Badge), new PropertyMetadata(string.Empty));
      /// <summary>Identifies the <see cref="DisplayText"/> dependency property.</summary>
      public static readonly DependencyProperty DisplayTextProperty = DisplayTextPropertyKey.DependencyProperty;
      /// <summary>Gets the text drawn in the badge.</summary>
      public string DisplayText => (string)GetValue(DisplayTextProperty);
      #endregion DP: DisplayText
      #region DP: IsDot
      private static readonly DependencyPropertyKey IsDotPropertyKey =
         DependencyProperty.RegisterReadOnly(nameof(IsDot), typeof(bool), typeof(Badge), new PropertyMetadata(true));
      /// <summary>Identifies the <see cref="IsDot"/> dependency property.</summary>
      public static readonly DependencyProperty IsDotProperty = IsDotPropertyKey.DependencyProperty;
      /// <summary>Gets whether the badge has no text or value and shows as a dot.</summary>
      public bool IsDot => (bool)GetValue(IsDotProperty);
      #endregion DP: IsDot
      internal static string FormatValue(int value, int max)
      {
         if (value < 0)
         {
            return "0";
         }
         if (value > max)
         {
            return max.ToString(CultureInfo.CurrentCulture) + "+";
         }
         return value.ToString(CultureInfo.CurrentCulture);
      }
      private static void OnContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((Badge)d).UpdateDisplay();
      }
      private void UpdateDisplay()
      {
         string text = Text;
         bool hasText = !string.IsNullOrEmpty(text);
         string display = hasText ? text : (Value.HasValue ? FormatValue(Value.Value, MaxValue) : string.Empty);
         SetValue(DisplayTextPropertyKey, display);
         SetValue(IsDotPropertyKey, !hasText && !Value.HasValue);
      }
      /// <inheritdoc />
      protected override AutomationPeer OnCreateAutomationPeer()
      {
         return new BadgeAutomationPeer(this);
      }
   }
   internal sealed class BadgeAutomationPeer : FrameworkElementAutomationPeer
   {
      internal BadgeAutomationPeer(Badge owner) : base(owner)
      {
      }
      protected override string GetClassNameCore()
      {
         return nameof(Badge);
      }
      protected override AutomationControlType GetAutomationControlTypeCore()
      {
         return AutomationControlType.Text;
      }
      protected override string GetNameCore()
      {
         string name = base.GetNameCore();
         if (!string.IsNullOrEmpty(name))
         {
            return name;
         }
         var badge = (Badge)Owner;
         return badge.IsDot ? "\u2022" : badge.DisplayText;
      }
      protected override bool IsKeyboardFocusableCore()
      {
         return false;
      }
   }
}
