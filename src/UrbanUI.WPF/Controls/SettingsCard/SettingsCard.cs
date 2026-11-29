using System;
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
   /// <summary>How the content of a <see cref="SettingsCard"/> is placed.</summary>
   public enum SettingsCardContentAlignment
   {
      /// <summary>The content sits at the right edge, beside the header.</summary>
      Right = 0,
      /// <summary>The content sits next to the header, left aligned.</summary>
      Left = 1,
      /// <summary>The content is stacked below the header.</summary>
      Vertical = 2
   }
   /// <summary>A row for one setting: icon, header, description and a control on the right. It can act as a button.</summary>
   public class SettingsCard : ContentControl
   {
      private bool _isPressing;
      static SettingsCard()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(SettingsCard), new FrameworkPropertyMetadata(typeof(SettingsCard)));
         FocusableProperty.OverrideMetadata(typeof(SettingsCard), new FrameworkPropertyMetadata(false, null, CoerceFocusable));
      }
      #region DP: Header
      /// <summary>Identifies the <see cref="Header"/> dependency property.</summary>
      public static readonly DependencyProperty HeaderProperty =
         DependencyProperty.Register(nameof(Header), typeof(object), typeof(SettingsCard), new PropertyMetadata(null));
      /// <summary>Gets or sets the setting's title.</summary>
      public object Header
      {
         get => GetValue(HeaderProperty);
         set => SetValue(HeaderProperty, value);
      }
      #endregion DP: Header
      #region DP: Description
      /// <summary>Identifies the <see cref="Description"/> dependency property.</summary>
      public static readonly DependencyProperty DescriptionProperty =
         DependencyProperty.Register(nameof(Description), typeof(object), typeof(SettingsCard), new PropertyMetadata(null));
      /// <summary>Gets or sets the explanation shown below the header.</summary>
      public object Description
      {
         get => GetValue(DescriptionProperty);
         set => SetValue(DescriptionProperty, value);
      }
      #endregion DP: Description
      #region DP: HeaderIcon
      /// <summary>Identifies the <see cref="HeaderIcon"/> dependency property.</summary>
      public static readonly DependencyProperty HeaderIconProperty =
         DependencyProperty.Register(nameof(HeaderIcon), typeof(Geometry), typeof(SettingsCard), new PropertyMetadata(null));
      /// <summary>Gets or sets the icon shown before the header.</summary>
      public Geometry HeaderIcon
      {
         get => (Geometry)GetValue(HeaderIconProperty);
         set => SetValue(HeaderIconProperty, value);
      }
      #endregion DP: HeaderIcon
      #region DP: IsClickEnabled
      /// <summary>Identifies the <see cref="IsClickEnabled"/> dependency property.</summary>
      public static readonly DependencyProperty IsClickEnabledProperty =
         DependencyProperty.Register(nameof(IsClickEnabled), typeof(bool), typeof(SettingsCard), new PropertyMetadata(false, OnIsClickEnabledChanged));
      /// <summary>Gets or sets whether the whole card acts as a button. This also makes the card focusable.</summary>
      public bool IsClickEnabled
      {
         get => (bool)GetValue(IsClickEnabledProperty);
         set => SetValue(IsClickEnabledProperty, value);
      }
      #endregion DP: IsClickEnabled
      #region DP: ActionIcon
      /// <summary>Identifies the <see cref="ActionIcon"/> dependency property.</summary>
      public static readonly DependencyProperty ActionIconProperty =
         DependencyProperty.Register(nameof(ActionIcon), typeof(Geometry), typeof(SettingsCard), new PropertyMetadata(UrbanIcons.ChevronRight));
      /// <summary>Gets or sets the icon at the end of a clickable card.</summary>
      public Geometry ActionIcon
      {
         get => (Geometry)GetValue(ActionIconProperty);
         set => SetValue(ActionIconProperty, value);
      }
      #endregion DP: ActionIcon
      #region DP: IsActionIconVisible
      /// <summary>Identifies the <see cref="IsActionIconVisible"/> dependency property.</summary>
      public static readonly DependencyProperty IsActionIconVisibleProperty =
         DependencyProperty.Register(nameof(IsActionIconVisible), typeof(bool), typeof(SettingsCard), new PropertyMetadata(true));
      /// <summary>Gets or sets whether the action icon is shown on a clickable card.</summary>
      public bool IsActionIconVisible
      {
         get => (bool)GetValue(IsActionIconVisibleProperty);
         set => SetValue(IsActionIconVisibleProperty, value);
      }
      #endregion DP: IsActionIconVisible
      #region DP: Command
      /// <summary>Identifies the <see cref="Command"/> dependency property.</summary>
      public static readonly DependencyProperty CommandProperty =
         DependencyProperty.Register(nameof(Command), typeof(ICommand), typeof(SettingsCard), new PropertyMetadata(null));
      /// <summary>Gets or sets the command that runs when a clickable card is invoked.</summary>
      public ICommand Command
      {
         get => (ICommand)GetValue(CommandProperty);
         set => SetValue(CommandProperty, value);
      }
      #endregion DP: Command
      #region DP: CommandParameter
      /// <summary>Identifies the <see cref="CommandParameter"/> dependency property.</summary>
      public static readonly DependencyProperty CommandParameterProperty =
         DependencyProperty.Register(nameof(CommandParameter), typeof(object), typeof(SettingsCard), new PropertyMetadata(null));
      /// <summary>Gets or sets the parameter passed to <see cref="Command"/>.</summary>
      public object CommandParameter
      {
         get => GetValue(CommandParameterProperty);
         set => SetValue(CommandParameterProperty, value);
      }
      #endregion DP: CommandParameter
      #region DP: ContentAlignment
      /// <summary>Identifies the <see cref="ContentAlignment"/> dependency property.</summary>
      public static readonly DependencyProperty ContentAlignmentProperty =
         DependencyProperty.Register(nameof(ContentAlignment), typeof(SettingsCardContentAlignment), typeof(SettingsCard),
            new PropertyMetadata(SettingsCardContentAlignment.Right, OnLayoutRuleChanged), value => Enum.IsDefined(typeof(SettingsCardContentAlignment), value));
      /// <summary>Gets or sets where the content goes.</summary>
      public SettingsCardContentAlignment ContentAlignment
      {
         get => (SettingsCardContentAlignment)GetValue(ContentAlignmentProperty);
         set => SetValue(ContentAlignmentProperty, value);
      }
      #endregion DP: ContentAlignment
      #region DP: WrapThreshold
      /// <summary>Identifies the <see cref="WrapThreshold"/> dependency property.</summary>
      public static readonly DependencyProperty WrapThresholdProperty =
         DependencyProperty.Register(nameof(WrapThreshold), typeof(double), typeof(SettingsCard), new PropertyMetadata(476.0, OnLayoutRuleChanged));
      /// <summary>Gets or sets the width below which a right-aligned content moves below the header.</summary>
      public double WrapThreshold
      {
         get => (double)GetValue(WrapThresholdProperty);
         set => SetValue(WrapThresholdProperty, value);
      }
      #endregion DP: WrapThreshold
      #region DP: IsWrapped
      private static readonly DependencyPropertyKey IsWrappedPropertyKey =
         DependencyProperty.RegisterReadOnly(nameof(IsWrapped), typeof(bool), typeof(SettingsCard), new PropertyMetadata(false));
      /// <summary>Identifies the <see cref="IsWrapped"/> dependency property.</summary>
      public static readonly DependencyProperty IsWrappedProperty = IsWrappedPropertyKey.DependencyProperty;
      /// <summary>Gets whether the content is currently stacked below the header.</summary>
      public bool IsWrapped => (bool)GetValue(IsWrappedProperty);
      #endregion DP: IsWrapped
      #region DP: IsPressed
      private static readonly DependencyPropertyKey IsPressedPropertyKey =
         DependencyProperty.RegisterReadOnly(nameof(IsPressed), typeof(bool), typeof(SettingsCard), new PropertyMetadata(false));
      /// <summary>Identifies the <see cref="IsPressed"/> dependency property.</summary>
      public static readonly DependencyProperty IsPressedProperty = IsPressedPropertyKey.DependencyProperty;
      /// <summary>Gets whether a clickable card is being pressed.</summary>
      public bool IsPressed => (bool)GetValue(IsPressedProperty);
      #endregion DP: IsPressed
      /// <summary>Identifies the <see cref="Click"/> routed event.</summary>
      public static readonly RoutedEvent ClickEvent =
         EventManager.RegisterRoutedEvent(nameof(Click), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(SettingsCard));
      /// <summary>Occurs when a clickable card is invoked.</summary>
      public event RoutedEventHandler Click
      {
         add => AddHandler(ClickEvent, value);
         remove => RemoveHandler(ClickEvent, value);
      }
      private static object CoerceFocusable(DependencyObject d, object baseValue)
      {
         return ((SettingsCard)d).IsClickEnabled;
      }
      private static void OnIsClickEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         d.CoerceValue(FocusableProperty);
      }
      private static void OnLayoutRuleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((SettingsCard)d).UpdateIsWrapped();
      }
      /// <inheritdoc />
      protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
      {
         base.OnRenderSizeChanged(sizeInfo);
         UpdateIsWrapped();
      }
      private void UpdateIsWrapped()
      {
         bool wrapped;
         switch (ContentAlignment)
         {
            case SettingsCardContentAlignment.Vertical:
               wrapped = true;
               break;
            case SettingsCardContentAlignment.Right:
               wrapped = ActualWidth > 0 && ActualWidth < WrapThreshold;
               break;
            default:
               wrapped = false;
               break;
         }
         SetValue(IsWrappedPropertyKey, wrapped);
      }
      internal void Invoke()
      {
         if (!IsClickEnabled || !IsEnabled)
         {
            return;
         }
         RaiseEvent(new RoutedEventArgs(ClickEvent, this));
         ICommand command = Command;
         object parameter = CommandParameter;
         if (command != null && command.CanExecute(parameter))
         {
            command.Execute(parameter);
         }
      }
      internal bool HandleKey(Key key, ModifierKeys modifiers)
      {
         if (!IsClickEnabled || (key != Key.Enter && key != Key.Space))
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
         if (!IsClickEnabled || e.Handled)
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
         return new SettingsCardAutomationPeer(this);
      }
   }
   internal sealed class SettingsCardAutomationPeer : FrameworkElementAutomationPeer, IInvokeProvider
   {
      internal SettingsCardAutomationPeer(SettingsCard owner) : base(owner)
      {
      }
      private SettingsCard Card => (SettingsCard)Owner;
      protected override string GetClassNameCore()
      {
         return nameof(SettingsCard);
      }
      protected override AutomationControlType GetAutomationControlTypeCore()
      {
         return Card.IsClickEnabled ? AutomationControlType.Button : AutomationControlType.Group;
      }
      protected override string GetNameCore()
      {
         string name = base.GetNameCore();
         if (!string.IsNullOrEmpty(name))
         {
            return name;
         }
         return Card.Header?.ToString() ?? string.Empty;
      }
      public override object GetPattern(PatternInterface patternInterface)
      {
         if (patternInterface == PatternInterface.Invoke && Card.IsClickEnabled)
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
         Card.Dispatcher.BeginInvoke(new Action(Card.Invoke));
      }
   }
}
