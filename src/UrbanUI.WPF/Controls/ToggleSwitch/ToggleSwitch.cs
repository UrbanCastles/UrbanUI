using System;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Controls
{
   /// <summary>A two-state switch with an animated knob. Based on <see cref="ToggleButton"/>.</summary>
   [TemplatePart(Name = PartTrack, Type = typeof(FrameworkElement))]
   [TemplatePart(Name = PartKnob, Type = typeof(FrameworkElement))]
   public class ToggleSwitch : ToggleButton
   {
      private const string PartTrack = "PART_Track";
      private const string PartKnob = "PART_Knob";
      private const double KnobTravel = 20;
      private FrameworkElement _track;
      private FrameworkElement _knob;
      private TranslateTransform _knobTransform;
      static ToggleSwitch()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(ToggleSwitch), new FrameworkPropertyMetadata(typeof(ToggleSwitch)));
         IsThreeStateProperty.OverrideMetadata(typeof(ToggleSwitch), new FrameworkPropertyMetadata(false, null, (d, value) => false));
      }
      /// <summary>Creates a switch in the off state.</summary>
      public ToggleSwitch()
      {
         UpdateStateContent();
      }
      #region DP: Header
      /// <summary>Identifies the <see cref="Header"/> dependency property.</summary>
      public static readonly DependencyProperty HeaderProperty =
         DependencyProperty.Register(nameof(Header), typeof(object), typeof(ToggleSwitch), new PropertyMetadata(null));
      /// <summary>Gets or sets the content shown above the switch.</summary>
      public object Header
      {
         get => GetValue(HeaderProperty);
         set => SetValue(HeaderProperty, value);
      }
      #endregion DP: Header
      #region DP: OnContent
      /// <summary>Identifies the <see cref="OnContent"/> dependency property.</summary>
      public static readonly DependencyProperty OnContentProperty =
         DependencyProperty.Register(nameof(OnContent), typeof(object), typeof(ToggleSwitch), new PropertyMetadata(null, OnStateContentChanged));
      /// <summary>Gets or sets the content shown while the switch is on. When null the localized "On" string is used.</summary>
      public object OnContent
      {
         get => GetValue(OnContentProperty);
         set => SetValue(OnContentProperty, value);
      }
      #endregion DP: OnContent
      #region DP: OffContent
      /// <summary>Identifies the <see cref="OffContent"/> dependency property.</summary>
      public static readonly DependencyProperty OffContentProperty =
         DependencyProperty.Register(nameof(OffContent), typeof(object), typeof(ToggleSwitch), new PropertyMetadata(null, OnStateContentChanged));
      /// <summary>Gets or sets the content shown while the switch is off. When null the localized "Off" string is used.</summary>
      public object OffContent
      {
         get => GetValue(OffContentProperty);
         set => SetValue(OffContentProperty, value);
      }
      #endregion DP: OffContent
      #region DP: CornerRadius
      /// <summary>Identifies the <see cref="CornerRadius"/> dependency property.</summary>
      public static readonly DependencyProperty CornerRadiusProperty =
         DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(ToggleSwitch), new PropertyMetadata(new CornerRadius(8)));
      /// <summary>Gets or sets the corner radius of the track.</summary>
      public CornerRadius CornerRadius
      {
         get => (CornerRadius)GetValue(CornerRadiusProperty);
         set => SetValue(CornerRadiusProperty, value);
      }
      #endregion DP: CornerRadius
      #region DP: StateContent
      private static readonly DependencyPropertyKey StateContentPropertyKey =
         DependencyProperty.RegisterReadOnly(nameof(StateContent), typeof(object), typeof(ToggleSwitch), new PropertyMetadata(null));
      /// <summary>Identifies the <see cref="StateContent"/> dependency property.</summary>
      public static readonly DependencyProperty StateContentProperty = StateContentPropertyKey.DependencyProperty;
      /// <summary>Gets the content that matches the current state: <see cref="OnContent"/> or <see cref="OffContent"/>.</summary>
      public object StateContent => GetValue(StateContentProperty);
      #endregion DP: StateContent
      private static void OnStateContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((ToggleSwitch)d).UpdateStateContent();
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         _track = GetTemplateChild(PartTrack) as FrameworkElement;
         _knob = GetTemplateChild(PartKnob) as FrameworkElement;
         if (_track == null || _knob == null)
         {
            UrbanTrace.Verbose("ToggleSwitch", "Template is missing PART_Track or PART_Knob.");
         }
         _knobTransform = null;
         if (_knob != null)
         {
            _knobTransform = new TranslateTransform(IsChecked == true ? KnobTravel : 0, 0);
            _knob.RenderTransform = _knobTransform;
         }
         UpdateStateContent();
      }
      /// <inheritdoc />
      protected override void OnChecked(RoutedEventArgs e)
      {
         base.OnChecked(e);
         MoveKnob(true);
      }
      /// <inheritdoc />
      protected override void OnUnchecked(RoutedEventArgs e)
      {
         base.OnUnchecked(e);
         MoveKnob(false);
      }
      /// <inheritdoc />
      protected override void OnToggle()
      {
         IsChecked = IsChecked != true;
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
         if (key == Key.Enter && IsEnabled)
         {
            OnToggle();
            return true;
         }
         return false;
      }
      /// <inheritdoc />
      protected override AutomationPeer OnCreateAutomationPeer()
      {
         return new ToggleSwitchAutomationPeer(this);
      }
      private void MoveKnob(bool on)
      {
         UpdateStateContent();
         if (_knobTransform == null)
         {
            return;
         }
         Duration duration = UrbanMotion.ResolveDuration(this, "UrbanUI.Duration.Fast", 83);
         UrbanMotion.Animate(_knobTransform, TranslateTransform.XProperty, on ? KnobTravel : 0, duration);
      }
      private void UpdateStateContent()
      {
         object content = IsChecked == true ? OnContent : OffContent;
         if (content == null)
         {
            string key = IsChecked == true ? "UrbanUI.String.On" : "UrbanUI.String.Off";
            content = TryFindResource(key) ?? (IsChecked == true ? "On" : "Off");
         }
         SetValue(StateContentPropertyKey, content);
      }
   }
   internal sealed class ToggleSwitchAutomationPeer : ToggleButtonAutomationPeer
   {
      internal ToggleSwitchAutomationPeer(ToggleSwitch owner) : base(owner)
      {
      }
      protected override string GetClassNameCore()
      {
         return nameof(ToggleSwitch);
      }
      protected override string GetNameCore()
      {
         string name = base.GetNameCore();
         if (!string.IsNullOrEmpty(name))
         {
            return name;
         }
         return ((ToggleSwitch)Owner).Header?.ToString() ?? string.Empty;
      }
   }
}
