using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Diagnostics;
using System.Threading;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Controls
{
   /// <summary>Why a <see cref="Snackbar"/> closed.</summary>
   public enum SnackbarCloseReason
   {
      /// <summary>The display time ran out.</summary>
      Timeout = 0,
      /// <summary>The user pressed the close button.</summary>
      CloseButton = 1,
      /// <summary>The user pressed the action button.</summary>
      Action = 2,
      /// <summary>Code closed it through <see cref="Snackbar.Close"/> or <see cref="SnackbarHost.CloseAll"/>.</summary>
      Programmatic = 3
   }
   /// <summary>Where a <see cref="SnackbarHost"/> stacks its snackbars.</summary>
   public enum SnackbarPlacement
   {
      /// <summary>Bottom edge, centered.</summary>
      BottomCenter = 0,
      /// <summary>Bottom right corner.</summary>
      BottomRight = 1,
      /// <summary>Top edge, centered.</summary>
      TopCenter = 2,
      /// <summary>Top right corner.</summary>
      TopRight = 3
   }
   /// <summary>Data for <see cref="Snackbar.Closed"/>.</summary>
   public sealed class SnackbarClosedEventArgs : EventArgs
   {
      internal SnackbarClosedEventArgs(SnackbarCloseReason reason)
      {
         Reason = reason;
      }
      /// <summary>Gets why the snackbar closed.</summary>
      public SnackbarCloseReason Reason { get; }
   }
   /// <summary>A short-lived message that appears over the content and disappears by itself. Show it through a <see cref="SnackbarHost"/>.</summary>
   [TemplatePart(Name = PartCloseButton, Type = typeof(ButtonBase))]
   [TemplatePart(Name = PartActionButton, Type = typeof(ButtonBase))]
   public class Snackbar : ContentControl
   {
      private const string PartCloseButton = "PART_CloseButton";
      private const string PartActionButton = "PART_ActionButton";
      private ButtonBase _closeButton;
      private ButtonBase _actionButton;
      private DispatcherTimer _timer;
      private readonly Stopwatch _clock = new Stopwatch();
      private TimeSpan _remaining;
      private bool _timerStarted;
      private bool _isClosed;
      private SnackbarHost _host;
      static Snackbar()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(Snackbar), new FrameworkPropertyMetadata(typeof(Snackbar)));
      }
      /// <summary>Creates an informational snackbar that closes after five seconds.</summary>
      public Snackbar()
      {
#if NET
         AutomationProperties.SetLiveSetting(this, AutomationLiveSetting.Polite);
#endif
      }
      #region DP: Title
      /// <summary>Identifies the <see cref="Title"/> dependency property.</summary>
      public static readonly DependencyProperty TitleProperty =
         DependencyProperty.Register(nameof(Title), typeof(string), typeof(Snackbar), new PropertyMetadata(null));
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
         DependencyProperty.Register(nameof(Message), typeof(string), typeof(Snackbar), new PropertyMetadata(null));
      /// <summary>Gets or sets the message text.</summary>
      public string Message
      {
         get => (string)GetValue(MessageProperty);
         set => SetValue(MessageProperty, value);
      }
      #endregion DP: Message
      #region DP: Severity
      /// <summary>Identifies the <see cref="Severity"/> dependency property.</summary>
      public static readonly DependencyProperty SeverityProperty =
         DependencyProperty.Register(nameof(Severity), typeof(InfoBarSeverity), typeof(Snackbar),
            new PropertyMetadata(InfoBarSeverity.Informational), value => Enum.IsDefined(typeof(InfoBarSeverity), value));
      /// <summary>Gets or sets the severity that selects the icon and colors.</summary>
      public InfoBarSeverity Severity
      {
         get => (InfoBarSeverity)GetValue(SeverityProperty);
         set => SetValue(SeverityProperty, value);
      }
      #endregion DP: Severity
      #region DP: ActionContent
      /// <summary>Identifies the <see cref="ActionContent"/> dependency property.</summary>
      public static readonly DependencyProperty ActionContentProperty =
         DependencyProperty.Register(nameof(ActionContent), typeof(object), typeof(Snackbar), new PropertyMetadata(null));
      /// <summary>Gets or sets the content of the action button. The button is hidden when this is null.</summary>
      public object ActionContent
      {
         get => GetValue(ActionContentProperty);
         set => SetValue(ActionContentProperty, value);
      }
      #endregion DP: ActionContent
      #region DP: ActionCommand
      /// <summary>Identifies the <see cref="ActionCommand"/> dependency property.</summary>
      public static readonly DependencyProperty ActionCommandProperty =
         DependencyProperty.Register(nameof(ActionCommand), typeof(ICommand), typeof(Snackbar), new PropertyMetadata(null));
      /// <summary>Gets or sets the command the action button runs.</summary>
      public ICommand ActionCommand
      {
         get => (ICommand)GetValue(ActionCommandProperty);
         set => SetValue(ActionCommandProperty, value);
      }
      #endregion DP: ActionCommand
      #region DP: ActionCommandParameter
      /// <summary>Identifies the <see cref="ActionCommandParameter"/> dependency property.</summary>
      public static readonly DependencyProperty ActionCommandParameterProperty =
         DependencyProperty.Register(nameof(ActionCommandParameter), typeof(object), typeof(Snackbar), new PropertyMetadata(null));
      /// <summary>Gets or sets the parameter passed to <see cref="ActionCommand"/>.</summary>
      public object ActionCommandParameter
      {
         get => GetValue(ActionCommandParameterProperty);
         set => SetValue(ActionCommandParameterProperty, value);
      }
      #endregion DP: ActionCommandParameter
      #region DP: IsClosable
      /// <summary>Identifies the <see cref="IsClosable"/> dependency property.</summary>
      public static readonly DependencyProperty IsClosableProperty =
         DependencyProperty.Register(nameof(IsClosable), typeof(bool), typeof(Snackbar), new PropertyMetadata(true));
      /// <summary>Gets or sets whether the close button is shown.</summary>
      public bool IsClosable
      {
         get => (bool)GetValue(IsClosableProperty);
         set => SetValue(IsClosableProperty, value);
      }
      #endregion DP: IsClosable
      #region DP: Duration
      /// <summary>Identifies the <see cref="Duration"/> dependency property.</summary>
      public static readonly DependencyProperty DurationProperty =
         DependencyProperty.Register(nameof(Duration), typeof(TimeSpan), typeof(Snackbar), new PropertyMetadata(TimeSpan.FromSeconds(5)), ValidateDuration);
      /// <summary>Gets or sets how long the snackbar stays. Use <see cref="Timeout.InfiniteTimeSpan"/> to keep it until closed.</summary>
      /// <exception cref="ArgumentOutOfRangeException">The value is zero or negative and not <see cref="Timeout.InfiniteTimeSpan"/>.</exception>
      public TimeSpan Duration
      {
         get => (TimeSpan)GetValue(DurationProperty);
         set => SetValue(DurationProperty, value);
      }
      #endregion DP: Duration
      /// <summary>Occurs after the snackbar closed.</summary>
      public event EventHandler<SnackbarClosedEventArgs> Closed;
      private static bool ValidateDuration(object value)
      {
         var duration = (TimeSpan)value;
         if (duration != Timeout.InfiniteTimeSpan && duration <= TimeSpan.Zero)
         {
            throw new ArgumentOutOfRangeException(nameof(Duration), duration, "Duration must be positive or Timeout.InfiniteTimeSpan.");
         }
         return true;
      }
      /// <summary>Closes the snackbar.</summary>
      public void Close()
      {
         CloseCore(SnackbarCloseReason.Programmatic);
      }
      internal bool IsClosed => _isClosed;
      internal bool IsTimerRunning => _timer != null && _timer.IsEnabled;
      internal void AttachHost(SnackbarHost host)
      {
         _host = host;
      }
      internal void CloseCore(SnackbarCloseReason reason)
      {
         if (_isClosed)
         {
            return;
         }
         _isClosed = true;
         StopTimer();
         if (_host != null)
         {
            _host.Remove(this, reason);
         }
         else
         {
            Closed?.Invoke(this, new SnackbarClosedEventArgs(reason));
         }
      }
      internal void RaiseClosed(SnackbarCloseReason reason)
      {
         Closed?.Invoke(this, new SnackbarClosedEventArgs(reason));
      }
      /// <summary>Tick handler of the display timer.</summary>
      internal void OnTimeout()
      {
         CloseCore(SnackbarCloseReason.Timeout);
      }
      internal void InvokeAction()
      {
         ICommand command = ActionCommand;
         object parameter = ActionCommandParameter;
         if (command != null && command.CanExecute(parameter))
         {
            command.Execute(parameter);
         }
         CloseCore(SnackbarCloseReason.Action);
      }
      internal void StartTimer()
      {
         if (_isClosed || _timerStarted)
         {
            return;
         }
         _timerStarted = true;
         TimeSpan duration = Duration;
         if (duration == Timeout.InfiniteTimeSpan)
         {
            return;
         }
         _remaining = duration;
         if (!IsPaused())
         {
            ResumeTimer();
         }
      }
      internal void UpdatePause()
      {
         if (!_timerStarted || _isClosed || Duration == Timeout.InfiniteTimeSpan)
         {
            return;
         }
         if (IsPaused())
         {
            if (_timer != null && _timer.IsEnabled)
            {
               _timer.Stop();
               _clock.Stop();
               _remaining -= _clock.Elapsed;
               if (_remaining < TimeSpan.Zero)
               {
                  _remaining = TimeSpan.Zero;
               }
            }
         }
         else if (_timer == null || !_timer.IsEnabled)
         {
            ResumeTimer();
         }
      }
      private bool IsPaused()
      {
         return IsMouseOver || IsKeyboardFocusWithin;
      }
      private void ResumeTimer()
      {
         if (_timer == null)
         {
            _timer = new DispatcherTimer(DispatcherPriority.Normal, Dispatcher);
            _timer.Tick += OnTimerTick;
         }
         _timer.Interval = _remaining;
         _clock.Reset();
         _clock.Start();
         _timer.Start();
      }
      private void StopTimer()
      {
         if (_timer != null)
         {
            _timer.Stop();
            _timer.Tick -= OnTimerTick;
            _timer = null;
         }
         _clock.Stop();
      }
      private void OnTimerTick(object sender, EventArgs e)
      {
         _timer.Stop();
         OnTimeout();
      }
      /// <inheritdoc />
      protected override void OnMouseEnter(MouseEventArgs e)
      {
         base.OnMouseEnter(e);
         UpdatePause();
      }
      /// <inheritdoc />
      protected override void OnMouseLeave(MouseEventArgs e)
      {
         base.OnMouseLeave(e);
         UpdatePause();
      }
      /// <inheritdoc />
      protected override void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
      {
         base.OnIsKeyboardFocusWithinChanged(e);
         UpdatePause();
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         if (_closeButton != null)
         {
            _closeButton.Click -= OnCloseClick;
         }
         if (_actionButton != null)
         {
            _actionButton.Click -= OnActionClick;
         }
         base.OnApplyTemplate();
         _closeButton = GetTemplateChild(PartCloseButton) as ButtonBase;
         _actionButton = GetTemplateChild(PartActionButton) as ButtonBase;
         if (_closeButton != null)
         {
            _closeButton.Click += OnCloseClick;
         }
         else
         {
            UrbanTrace.Verbose("Snackbar", "Template is missing PART_CloseButton.");
         }
         if (_actionButton != null)
         {
            _actionButton.Click += OnActionClick;
         }
      }
      /// <inheritdoc />
      protected override AutomationPeer OnCreateAutomationPeer()
      {
         return new SnackbarAutomationPeer(this);
      }
      internal string GetAnnouncement()
      {
         return (Title ?? string.Empty) + ": " + (Message ?? string.Empty);
      }
      private void OnCloseClick(object sender, RoutedEventArgs e)
      {
         CloseCore(SnackbarCloseReason.CloseButton);
         e.Handled = true;
      }
      private void OnActionClick(object sender, RoutedEventArgs e)
      {
         InvokeAction();
         e.Handled = true;
      }
   }
   internal sealed class SnackbarAutomationPeer : FrameworkElementAutomationPeer
   {
      internal SnackbarAutomationPeer(Snackbar owner) : base(owner)
      {
      }
      protected override string GetClassNameCore()
      {
         return nameof(Snackbar);
      }
      protected override AutomationControlType GetAutomationControlTypeCore()
      {
         return AutomationControlType.StatusBar;
      }
      protected override string GetNameCore()
      {
         string name = base.GetNameCore();
         if (!string.IsNullOrEmpty(name))
         {
            return name;
         }
         return ((Snackbar)Owner).GetAnnouncement();
      }
   }
}
