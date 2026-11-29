using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Controls
{
   /// <summary>The importance of an <see cref="InfoBar"/> message.</summary>
   public enum InfoBarSeverity
   {
      /// <summary>Neutral information.</summary>
      Informational = 0,
      /// <summary>An operation succeeded.</summary>
      Success = 1,
      /// <summary>Something needs attention.</summary>
      Warning = 2,
      /// <summary>An operation failed.</summary>
      Error = 3
   }
   /// <summary>Why an <see cref="InfoBar"/> is closing.</summary>
   public enum InfoBarCloseReason
   {
      /// <summary>The user pressed the close button.</summary>
      CloseButton = 0,
      /// <summary>Code set <see cref="InfoBar.IsOpen"/> to false.</summary>
      Programmatic = 1
   }
   /// <summary>Data for <see cref="InfoBar.Closing"/>.</summary>
   public sealed class InfoBarClosingEventArgs : EventArgs
   {
      internal InfoBarClosingEventArgs(InfoBarCloseReason reason)
      {
         Reason = reason;
      }
      /// <summary>Gets why the bar is closing.</summary>
      public InfoBarCloseReason Reason { get; }
      /// <summary>Gets or sets whether the close is cancelled.</summary>
      public bool Cancel { get; set; }
   }
   /// <summary>Data for <see cref="InfoBar.Closed"/>.</summary>
   public sealed class InfoBarClosedEventArgs : EventArgs
   {
      internal InfoBarClosedEventArgs(InfoBarCloseReason reason)
      {
         Reason = reason;
      }
      /// <summary>Gets why the bar closed.</summary>
      public InfoBarCloseReason Reason { get; }
   }
   /// <summary>An inline status message with a severity icon, optional action and close button.</summary>
   [TemplatePart(Name = PartCloseButton, Type = typeof(ButtonBase))]
   public class InfoBar : ContentControl
   {
      private const string PartCloseButton = "PART_CloseButton";
      private ButtonBase _closeButton;
      private bool _isOpenState = true;
      private bool _closing;
      private InfoBarCloseReason _pendingReason = InfoBarCloseReason.Programmatic;
      static InfoBar()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(InfoBar), new FrameworkPropertyMetadata(typeof(InfoBar)));
      }
      /// <summary>Creates an open informational bar.</summary>
      public InfoBar()
      {
#if NET
         AutomationProperties.SetLiveSetting(this, AutomationLiveSetting.Polite);
#endif
      }
      #region DP: IsOpen
      /// <summary>Identifies the <see cref="IsOpen"/> dependency property.</summary>
      public static readonly DependencyProperty IsOpenProperty =
         DependencyProperty.Register(nameof(IsOpen), typeof(bool), typeof(InfoBar),
            new PropertyMetadata(true, OnIsOpenChanged, CoerceIsOpen));
      /// <summary>Gets or sets whether the bar is shown. Closing can be cancelled in <see cref="Closing"/>.</summary>
      public bool IsOpen
      {
         get => (bool)GetValue(IsOpenProperty);
         set => SetValue(IsOpenProperty, value);
      }
      #endregion DP: IsOpen
      #region DP: Severity
      /// <summary>Identifies the <see cref="Severity"/> dependency property.</summary>
      public static readonly DependencyProperty SeverityProperty =
         DependencyProperty.Register(nameof(Severity), typeof(InfoBarSeverity), typeof(InfoBar),
            new PropertyMetadata(InfoBarSeverity.Informational), value => Enum.IsDefined(typeof(InfoBarSeverity), value));
      /// <summary>Gets or sets the severity that selects the icon and colors.</summary>
      public InfoBarSeverity Severity
      {
         get => (InfoBarSeverity)GetValue(SeverityProperty);
         set => SetValue(SeverityProperty, value);
      }
      #endregion DP: Severity
      #region DP: Title
      /// <summary>Identifies the <see cref="Title"/> dependency property.</summary>
      public static readonly DependencyProperty TitleProperty =
         DependencyProperty.Register(nameof(Title), typeof(string), typeof(InfoBar), new PropertyMetadata(null));
      /// <summary>Gets or sets the bold title.</summary>
      public string Title
      {
         get => (string)GetValue(TitleProperty);
         set => SetValue(TitleProperty, value);
      }
      #endregion DP: Title
      #region DP: Message
      /// <summary>Identifies the <see cref="Message"/> dependency property.</summary>
      public static readonly DependencyProperty MessageProperty =
         DependencyProperty.Register(nameof(Message), typeof(string), typeof(InfoBar), new PropertyMetadata(null));
      /// <summary>Gets or sets the message text.</summary>
      public string Message
      {
         get => (string)GetValue(MessageProperty);
         set => SetValue(MessageProperty, value);
      }
      #endregion DP: Message
      #region DP: IsClosable
      /// <summary>Identifies the <see cref="IsClosable"/> dependency property.</summary>
      public static readonly DependencyProperty IsClosableProperty =
         DependencyProperty.Register(nameof(IsClosable), typeof(bool), typeof(InfoBar), new PropertyMetadata(true));
      /// <summary>Gets or sets whether the close button is shown.</summary>
      public bool IsClosable
      {
         get => (bool)GetValue(IsClosableProperty);
         set => SetValue(IsClosableProperty, value);
      }
      #endregion DP: IsClosable
      #region DP: IsIconVisible
      /// <summary>Identifies the <see cref="IsIconVisible"/> dependency property.</summary>
      public static readonly DependencyProperty IsIconVisibleProperty =
         DependencyProperty.Register(nameof(IsIconVisible), typeof(bool), typeof(InfoBar), new PropertyMetadata(true));
      /// <summary>Gets or sets whether the severity icon is shown.</summary>
      public bool IsIconVisible
      {
         get => (bool)GetValue(IsIconVisibleProperty);
         set => SetValue(IsIconVisibleProperty, value);
      }
      #endregion DP: IsIconVisible
      #region DP: ActionContent
      /// <summary>Identifies the <see cref="ActionContent"/> dependency property.</summary>
      public static readonly DependencyProperty ActionContentProperty =
         DependencyProperty.Register(nameof(ActionContent), typeof(object), typeof(InfoBar), new PropertyMetadata(null));
      /// <summary>Gets or sets an action element, usually a button, shown at the end of the bar.</summary>
      public object ActionContent
      {
         get => GetValue(ActionContentProperty);
         set => SetValue(ActionContentProperty, value);
      }
      #endregion DP: ActionContent
      /// <summary>Occurs before the bar closes. Set <see cref="InfoBarClosingEventArgs.Cancel"/> to keep it open.</summary>
      public event EventHandler<InfoBarClosingEventArgs> Closing;
      /// <summary>Occurs after the bar closed.</summary>
      public event EventHandler<InfoBarClosedEventArgs> Closed;
      private static object CoerceIsOpen(DependencyObject d, object baseValue)
      {
         var bar = (InfoBar)d;
         if (!(bool)baseValue && bar._isOpenState && !bar._closing)
         {
            var args = new InfoBarClosingEventArgs(InfoBarCloseReason.Programmatic);
            bar.Closing?.Invoke(bar, args);
            if (args.Cancel)
            {
               return true;
            }
            bar._pendingReason = InfoBarCloseReason.Programmatic;
         }
         return baseValue;
      }
      private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         var bar = (InfoBar)d;
         bool open = (bool)e.NewValue;
         bar._isOpenState = open;
         bar.AnimateVisibility(open);
         if (!open)
         {
            bar.Closed?.Invoke(bar, new InfoBarClosedEventArgs(bar._pendingReason));
         }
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
         else
         {
            UrbanTrace.Verbose("InfoBar", "Template is missing PART_CloseButton.");
         }
      }
      /// <inheritdoc />
      protected override AutomationPeer OnCreateAutomationPeer()
      {
         return new InfoBarAutomationPeer(this);
      }
      internal void RequestClose()
      {
         var args = new InfoBarClosingEventArgs(InfoBarCloseReason.CloseButton);
         Closing?.Invoke(this, args);
         if (args.Cancel)
         {
            return;
         }
         _pendingReason = InfoBarCloseReason.CloseButton;
         _closing = true;
         try
         {
            IsOpen = false;
         }
         finally
         {
            _closing = false;
         }
      }
      private void OnCloseClick(object sender, RoutedEventArgs e)
      {
         RequestClose();
         e.Handled = true;
      }
      private void AnimateVisibility(bool open)
      {
         if (open)
         {
            Visibility = Visibility.Visible;
            UrbanMotion.Animate(this, OpacityProperty, 1, UrbanMotion.ResolveDuration(this, "UrbanUI.Duration.Normal", 167));
         }
         else
         {
            UrbanMotion.Animate(this, OpacityProperty, 0, UrbanMotion.ResolveDuration(this, "UrbanUI.Duration.Normal", 167), null, () =>
            {
               if (!IsOpen)
               {
                  Visibility = Visibility.Collapsed;
               }
            });
         }
      }
   }
   internal sealed class InfoBarAutomationPeer : FrameworkElementAutomationPeer
   {
      internal InfoBarAutomationPeer(InfoBar owner) : base(owner)
      {
      }
      protected override string GetClassNameCore()
      {
         return nameof(InfoBar);
      }
      protected override AutomationControlType GetAutomationControlTypeCore()
      {
         return AutomationControlType.StatusBar;
      }
      protected override string GetNameCore()
      {
         var bar = (InfoBar)Owner;
         string name = base.GetNameCore();
         if (!string.IsNullOrEmpty(name))
         {
            return name;
         }
         return (bar.Title ?? string.Empty) + ": " + (bar.Message ?? string.Empty);
      }
   }
}
