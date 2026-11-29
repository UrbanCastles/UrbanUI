using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using System.Threading;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Controls
{
   /// <summary>Stacks <see cref="Snackbar"/> messages over its area. Place one over the page content, usually in the same grid cell.</summary>
   [TemplatePart(Name = PartItemsHost, Type = typeof(Panel))]
   public class SnackbarHost : Control
   {
      private const string PartItemsHost = "PART_ItemsHost";
      private const double SlideDistance = 16;
      private readonly List<Snackbar> _visible = new List<Snackbar>();
      private readonly Queue<Snackbar> _queue = new Queue<Snackbar>();
      private Panel _itemsHost;
      static SnackbarHost()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(SnackbarHost), new FrameworkPropertyMetadata(typeof(SnackbarHost)));
         FocusableProperty.OverrideMetadata(typeof(SnackbarHost), new FrameworkPropertyMetadata(false));
      }
      #region DP: MaxVisible
      /// <summary>Identifies the <see cref="MaxVisible"/> dependency property.</summary>
      public static readonly DependencyProperty MaxVisibleProperty =
         DependencyProperty.Register(nameof(MaxVisible), typeof(int), typeof(SnackbarHost),
            new PropertyMetadata(3, OnMaxVisibleChanged, CoerceMaxVisible));
      /// <summary>Gets or sets how many snackbars show at once. Extra ones wait in a queue. Values below 1 become 1.</summary>
      public int MaxVisible
      {
         get => (int)GetValue(MaxVisibleProperty);
         set => SetValue(MaxVisibleProperty, value);
      }
      #endregion DP: MaxVisible
      #region DP: Placement
      /// <summary>Identifies the <see cref="Placement"/> dependency property.</summary>
      public static readonly DependencyProperty PlacementProperty =
         DependencyProperty.Register(nameof(Placement), typeof(SnackbarPlacement), typeof(SnackbarHost),
            new PropertyMetadata(SnackbarPlacement.BottomCenter), value => Enum.IsDefined(typeof(SnackbarPlacement), value));
      /// <summary>Gets or sets where the snackbars are stacked.</summary>
      public SnackbarPlacement Placement
      {
         get => (SnackbarPlacement)GetValue(PlacementProperty);
         set => SetValue(PlacementProperty, value);
      }
      #endregion DP: Placement
      #region DP: DefaultDuration
      /// <summary>Identifies the <see cref="DefaultDuration"/> dependency property.</summary>
      public static readonly DependencyProperty DefaultDurationProperty =
         DependencyProperty.Register(nameof(DefaultDuration), typeof(TimeSpan), typeof(SnackbarHost),
            new PropertyMetadata(TimeSpan.FromSeconds(5)), ValidateDuration);
      /// <summary>Gets or sets the duration used by <see cref="Show(string, string, InfoBarSeverity, TimeSpan?)"/> when none is passed.</summary>
      public TimeSpan DefaultDuration
      {
         get => (TimeSpan)GetValue(DefaultDurationProperty);
         set => SetValue(DefaultDurationProperty, value);
      }
      #endregion DP: DefaultDuration
      private static bool ValidateDuration(object value)
      {
         var duration = (TimeSpan)value;
         if (duration != Timeout.InfiniteTimeSpan && duration <= TimeSpan.Zero)
         {
            throw new ArgumentOutOfRangeException(nameof(DefaultDuration), duration, "Duration must be positive or Timeout.InfiniteTimeSpan.");
         }
         return true;
      }
      private static object CoerceMaxVisible(DependencyObject d, object baseValue)
      {
         return (int)baseValue < 1 ? 1 : baseValue;
      }
      private static void OnMaxVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((SnackbarHost)d).PumpQueue();
      }
      /// <summary>Shows a snackbar, or queues it when <see cref="MaxVisible"/> snackbars are already showing.</summary>
      /// <param name="snackbar">The snackbar to show.</param>
      /// <returns>The same snackbar.</returns>
      /// <exception cref="ArgumentNullException"><paramref name="snackbar"/> is null.</exception>
      /// <exception cref="InvalidOperationException">The snackbar is already shown or queued.</exception>
      public Snackbar Show(Snackbar snackbar)
      {
         if (snackbar == null)
         {
            throw new ArgumentNullException(nameof(snackbar));
         }
         if (_visible.Contains(snackbar) || _queue.Contains(snackbar) || snackbar.IsClosed)
         {
            throw new InvalidOperationException("The snackbar has already been shown.");
         }
         snackbar.AttachHost(this);
         if (_visible.Count < MaxVisible)
         {
            Display(snackbar);
         }
         else
         {
            _queue.Enqueue(snackbar);
         }
         return snackbar;
      }
      /// <summary>Creates and shows a snackbar.</summary>
      /// <param name="title">The bold title.</param>
      /// <param name="message">The message text.</param>
      /// <param name="severity">The severity.</param>
      /// <param name="duration">How long it stays, or null for <see cref="DefaultDuration"/>.</param>
      /// <returns>The created snackbar.</returns>
      /// <exception cref="ArgumentException">Both <paramref name="title"/> and <paramref name="message"/> are null or empty.</exception>
      public Snackbar Show(string title, string message, InfoBarSeverity severity = InfoBarSeverity.Informational, TimeSpan? duration = null)
      {
         if (string.IsNullOrEmpty(title) && string.IsNullOrEmpty(message))
         {
            throw new ArgumentException("Either title or message must be set.", nameof(title));
         }
         var snackbar = new Snackbar
         {
            Title = title,
            Message = message,
            Severity = severity,
            Duration = duration ?? DefaultDuration
         };
         return Show(snackbar);
      }
      /// <summary>Closes every visible and queued snackbar.</summary>
      public void CloseAll()
      {
         while (_queue.Count > 0)
         {
            Snackbar queued = _queue.Dequeue();
            queued.AttachHost(null);
            queued.CloseCore(SnackbarCloseReason.Programmatic);
         }
         foreach (Snackbar snackbar in _visible.ToArray())
         {
            snackbar.CloseCore(SnackbarCloseReason.Programmatic);
         }
      }
      internal int VisibleCount => _visible.Count;
      internal int QueuedCount => _queue.Count;
      internal IList<Snackbar> VisibleSnackbars => _visible;
      internal Snackbar[] QueuedSnackbars => _queue.ToArray();
      internal void Remove(Snackbar snackbar, SnackbarCloseReason reason)
      {
         if (_visible.Remove(snackbar))
         {
            snackbar.AttachHost(null);
            Panel host = _itemsHost;
            if (host != null && host.Children.Contains(snackbar))
            {
               AnimateOut(snackbar, () =>
               {
                  host.Children.Remove(snackbar);
                  snackbar.RaiseClosed(reason);
               });
            }
            else
            {
               snackbar.RaiseClosed(reason);
            }
            PumpQueue();
            return;
         }
         if (RemoveFromQueue(snackbar))
         {
            snackbar.AttachHost(null);
            snackbar.RaiseClosed(reason);
            return;
         }
         snackbar.RaiseClosed(reason);
      }
      private bool RemoveFromQueue(Snackbar snackbar)
      {
         if (!_queue.Contains(snackbar))
         {
            return false;
         }
         var remaining = new List<Snackbar>(_queue);
         remaining.Remove(snackbar);
         _queue.Clear();
         foreach (Snackbar item in remaining)
         {
            _queue.Enqueue(item);
         }
         return true;
      }
      private void PumpQueue()
      {
         while (_queue.Count > 0 && _visible.Count < MaxVisible)
         {
            Display(_queue.Dequeue());
         }
      }
      private void Display(Snackbar snackbar)
      {
         _visible.Add(snackbar);
         if (_itemsHost != null)
         {
            AddToPanel(snackbar);
         }
         snackbar.StartTimer();
         RaiseNotification(snackbar);
      }
      private bool IsTopPlacement => Placement == SnackbarPlacement.TopCenter || Placement == SnackbarPlacement.TopRight;
      private void AddToPanel(Snackbar snackbar)
      {
         var transform = new TranslateTransform(0, IsTopPlacement ? -SlideDistance : SlideDistance);
         snackbar.RenderTransform = transform;
         snackbar.Opacity = 0;
         _itemsHost.Children.Add(snackbar);
         Duration duration = UrbanMotion.ResolveDuration(this, "UrbanUI.Duration.Normal", 167);
         UrbanMotion.Animate(snackbar, OpacityProperty, 1, duration);
         UrbanMotion.Animate(transform, TranslateTransform.YProperty, 0, duration);
      }
      private void AnimateOut(Snackbar snackbar, Action completed)
      {
         var transform = snackbar.RenderTransform as TranslateTransform;
         Duration duration = UrbanMotion.ResolveDuration(this, "UrbanUI.Duration.Normal", 167);
         if (transform != null)
         {
            UrbanMotion.Animate(transform, TranslateTransform.YProperty, IsTopPlacement ? -SlideDistance : SlideDistance, duration);
         }
         UrbanMotion.Animate(snackbar, OpacityProperty, 0, duration, null, completed);
      }
      private void RaiseNotification(Snackbar snackbar)
      {
#if NET
         if (AutomationPeer.ListenerExists(AutomationEvents.LiveRegionChanged))
         {
            AutomationPeer peer = UIElementAutomationPeer.CreatePeerForElement(snackbar);
            peer?.RaiseNotificationEvent(AutomationNotificationKind.Other, AutomationNotificationProcessing.ImportantMostRecent, snackbar.GetAnnouncement(), "UrbanUI.Snackbar");
         }
#endif
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         if (_itemsHost != null)
         {
            _itemsHost.Children.Clear();
         }
         base.OnApplyTemplate();
         _itemsHost = GetTemplateChild(PartItemsHost) as Panel;
         if (_itemsHost != null)
         {
            foreach (Snackbar snackbar in _visible)
            {
               AddToPanel(snackbar);
            }
         }
         else
         {
            UrbanTrace.Verbose("SnackbarHost", "Template is missing PART_ItemsHost.");
         }
      }
   }
}
