using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Controls
{
   /// <summary>The button of a <see cref="ContentDialog"/>.</summary>
   public enum ContentDialogButton
   {
      /// <summary>No button.</summary>
      None = 0,
      /// <summary>The primary button.</summary>
      Primary = 1,
      /// <summary>The secondary button.</summary>
      Secondary = 2,
      /// <summary>The close button.</summary>
      Close = 3
   }
   /// <summary>How a <see cref="ContentDialog"/> was closed.</summary>
   public enum ContentDialogResult
   {
      /// <summary>Closed with the close button, Escape or <see cref="ContentDialog.Hide"/>.</summary>
      None = 0,
      /// <summary>Closed with the primary button.</summary>
      Primary = 1,
      /// <summary>Closed with the secondary button.</summary>
      Secondary = 2
   }
   /// <summary>Data for <see cref="ContentDialog.Closing"/>.</summary>
   public sealed class ContentDialogClosingEventArgs : EventArgs
   {
      internal ContentDialogClosingEventArgs(ContentDialogResult result)
      {
         Result = result;
      }
      /// <summary>Gets the result the dialog is about to close with.</summary>
      public ContentDialogResult Result { get; }
      /// <summary>Gets or sets whether closing is cancelled and the dialog stays open.</summary>
      public bool Cancel { get; set; }
   }
   /// <summary>Data for <see cref="ContentDialog.Closed"/>.</summary>
   public sealed class ContentDialogClosedEventArgs : EventArgs
   {
      internal ContentDialogClosedEventArgs(ContentDialogResult result)
      {
         Result = result;
      }
      /// <summary>Gets the result the dialog closed with.</summary>
      public ContentDialogResult Result { get; }
   }
   /// <summary>Data for the button click events of a <see cref="ContentDialog"/>.</summary>
   public sealed class ContentDialogButtonClickEventArgs : EventArgs
   {
      /// <summary>Gets or sets whether the click is cancelled and the dialog stays open.</summary>
      public bool Cancel { get; set; }
   }
   /// <summary>A modal dialog shown inside a window, on top of its content. Show it with <see cref="ShowAsync()"/>.</summary>
   [TemplatePart(Name = PartPrimaryButton, Type = typeof(ButtonBase))]
   [TemplatePart(Name = PartSecondaryButton, Type = typeof(ButtonBase))]
   [TemplatePart(Name = PartCloseButton, Type = typeof(ButtonBase))]
   public class ContentDialog : ContentControl
   {
      private const string PartPrimaryButton = "PART_PrimaryButton";
      private const string PartSecondaryButton = "PART_SecondaryButton";
      private const string PartCloseButton = "PART_CloseButton";
      private ButtonBase _primaryButton;
      private ButtonBase _secondaryButton;
      private ButtonBase _closeButton;
      private ContentDialogHost _host;
      static ContentDialog()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(ContentDialog), new FrameworkPropertyMetadata(typeof(ContentDialog)));
      }
      /// <summary>Creates a dialog with no buttons.</summary>
      public ContentDialog()
      {
#if NET
         AutomationProperties.SetIsDialog(this, true);
#endif
      }
      #region DP: Title
      /// <summary>Identifies the <see cref="Title"/> dependency property.</summary>
      public static readonly DependencyProperty TitleProperty =
         DependencyProperty.Register(nameof(Title), typeof(object), typeof(ContentDialog), new PropertyMetadata(null));
      /// <summary>Gets or sets the title.</summary>
      public object Title
      {
         get => GetValue(TitleProperty);
         set => SetValue(TitleProperty, value);
      }
      #endregion DP: Title
      #region DP: PrimaryButtonText
      /// <summary>Identifies the <see cref="PrimaryButtonText"/> dependency property.</summary>
      public static readonly DependencyProperty PrimaryButtonTextProperty =
         DependencyProperty.Register(nameof(PrimaryButtonText), typeof(string), typeof(ContentDialog), new PropertyMetadata(string.Empty));
      /// <summary>Gets or sets the text of the primary button. An empty text hides the button.</summary>
      public string PrimaryButtonText
      {
         get => (string)GetValue(PrimaryButtonTextProperty);
         set => SetValue(PrimaryButtonTextProperty, value);
      }
      #endregion DP: PrimaryButtonText
      #region DP: SecondaryButtonText
      /// <summary>Identifies the <see cref="SecondaryButtonText"/> dependency property.</summary>
      public static readonly DependencyProperty SecondaryButtonTextProperty =
         DependencyProperty.Register(nameof(SecondaryButtonText), typeof(string), typeof(ContentDialog), new PropertyMetadata(string.Empty));
      /// <summary>Gets or sets the text of the secondary button. An empty text hides the button.</summary>
      public string SecondaryButtonText
      {
         get => (string)GetValue(SecondaryButtonTextProperty);
         set => SetValue(SecondaryButtonTextProperty, value);
      }
      #endregion DP: SecondaryButtonText
      #region DP: CloseButtonText
      /// <summary>Identifies the <see cref="CloseButtonText"/> dependency property.</summary>
      public static readonly DependencyProperty CloseButtonTextProperty =
         DependencyProperty.Register(nameof(CloseButtonText), typeof(string), typeof(ContentDialog), new PropertyMetadata(string.Empty));
      /// <summary>Gets or sets the text of the close button. An empty text hides the button.</summary>
      public string CloseButtonText
      {
         get => (string)GetValue(CloseButtonTextProperty);
         set => SetValue(CloseButtonTextProperty, value);
      }
      #endregion DP: CloseButtonText
      #region DP: DefaultButton
      /// <summary>Identifies the <see cref="DefaultButton"/> dependency property.</summary>
      public static readonly DependencyProperty DefaultButtonProperty =
         DependencyProperty.Register(nameof(DefaultButton), typeof(ContentDialogButton), typeof(ContentDialog),
            new PropertyMetadata(ContentDialogButton.None), value => Enum.IsDefined(typeof(ContentDialogButton), value));
      /// <summary>Gets or sets the button that gets focus when the dialog opens and runs on Enter.</summary>
      public ContentDialogButton DefaultButton
      {
         get => (ContentDialogButton)GetValue(DefaultButtonProperty);
         set => SetValue(DefaultButtonProperty, value);
      }
      #endregion DP: DefaultButton
      #region DP: IsPrimaryButtonEnabled
      /// <summary>Identifies the <see cref="IsPrimaryButtonEnabled"/> dependency property.</summary>
      public static readonly DependencyProperty IsPrimaryButtonEnabledProperty =
         DependencyProperty.Register(nameof(IsPrimaryButtonEnabled), typeof(bool), typeof(ContentDialog), new PropertyMetadata(true));
      /// <summary>Gets or sets whether the primary button can be used.</summary>
      public bool IsPrimaryButtonEnabled
      {
         get => (bool)GetValue(IsPrimaryButtonEnabledProperty);
         set => SetValue(IsPrimaryButtonEnabledProperty, value);
      }
      #endregion DP: IsPrimaryButtonEnabled
      #region DP: IsSecondaryButtonEnabled
      /// <summary>Identifies the <see cref="IsSecondaryButtonEnabled"/> dependency property.</summary>
      public static readonly DependencyProperty IsSecondaryButtonEnabledProperty =
         DependencyProperty.Register(nameof(IsSecondaryButtonEnabled), typeof(bool), typeof(ContentDialog), new PropertyMetadata(true));
      /// <summary>Gets or sets whether the secondary button can be used.</summary>
      public bool IsSecondaryButtonEnabled
      {
         get => (bool)GetValue(IsSecondaryButtonEnabledProperty);
         set => SetValue(IsSecondaryButtonEnabledProperty, value);
      }
      #endregion DP: IsSecondaryButtonEnabled
      #region DP: DialogMaxWidth
      /// <summary>Identifies the <see cref="DialogMaxWidth"/> dependency property.</summary>
      public static readonly DependencyProperty DialogMaxWidthProperty =
         DependencyProperty.Register(nameof(DialogMaxWidth), typeof(double), typeof(ContentDialog), new PropertyMetadata(548.0));
      /// <summary>Gets or sets the widest the dialog can be.</summary>
      public double DialogMaxWidth
      {
         get => (double)GetValue(DialogMaxWidthProperty);
         set => SetValue(DialogMaxWidthProperty, value);
      }
      #endregion DP: DialogMaxWidth
      #region DP: DialogMinWidth
      /// <summary>Identifies the <see cref="DialogMinWidth"/> dependency property.</summary>
      public static readonly DependencyProperty DialogMinWidthProperty =
         DependencyProperty.Register(nameof(DialogMinWidth), typeof(double), typeof(ContentDialog), new PropertyMetadata(320.0));
      /// <summary>Gets or sets the narrowest the dialog can be.</summary>
      public double DialogMinWidth
      {
         get => (double)GetValue(DialogMinWidthProperty);
         set => SetValue(DialogMinWidthProperty, value);
      }
      #endregion DP: DialogMinWidth
      #region DP: IsOpen
      private static readonly DependencyPropertyKey IsOpenPropertyKey =
         DependencyProperty.RegisterReadOnly(nameof(IsOpen), typeof(bool), typeof(ContentDialog), new PropertyMetadata(false));
      /// <summary>Identifies the <see cref="IsOpen"/> dependency property.</summary>
      public static readonly DependencyProperty IsOpenProperty = IsOpenPropertyKey.DependencyProperty;
      /// <summary>Gets whether the dialog is currently shown.</summary>
      public bool IsOpen => (bool)GetValue(IsOpenProperty);
      #endregion DP: IsOpen
      /// <summary>Occurs after the dialog is shown.</summary>
      public event EventHandler Opened;
      /// <summary>Occurs before the dialog closes. Set <see cref="ContentDialogClosingEventArgs.Cancel"/> to keep it open.</summary>
      public event EventHandler<ContentDialogClosingEventArgs> Closing;
      /// <summary>Occurs after the dialog closed.</summary>
      public event EventHandler<ContentDialogClosedEventArgs> Closed;
      /// <summary>Occurs when the primary button is clicked. Set <see cref="ContentDialogButtonClickEventArgs.Cancel"/> to keep the dialog open.</summary>
      public event EventHandler<ContentDialogButtonClickEventArgs> PrimaryButtonClick;
      /// <summary>Occurs when the secondary button is clicked. Set <see cref="ContentDialogButtonClickEventArgs.Cancel"/> to keep the dialog open.</summary>
      public event EventHandler<ContentDialogButtonClickEventArgs> SecondaryButtonClick;
      /// <summary>Occurs when the close button is clicked. Set <see cref="ContentDialogButtonClickEventArgs.Cancel"/> to keep the dialog open.</summary>
      public event EventHandler<ContentDialogButtonClickEventArgs> CloseButtonClick;
      /// <summary>
      /// Shows the dialog in the host of the active window: the <c>PART_DialogHost</c> of an <see cref="UrbanWindow"/>,
      /// or the first <see cref="ContentDialogHost"/> in the window's content.
      /// </summary>
      /// <returns>A task that completes with the dialog result.</returns>
      /// <exception cref="InvalidOperationException">No host was found, or the host already shows a dialog.</exception>
      public Task<ContentDialogResult> ShowAsync()
      {
         Application app = Application.Current;
         System.Windows.Window window = null;
         if (app != null)
         {
            foreach (System.Windows.Window candidate in app.Windows)
            {
               if (candidate.IsActive)
               {
                  window = candidate;
                  break;
               }
            }
            if (window == null)
            {
               window = app.MainWindow;
            }
         }
         ContentDialogHost host = window == null ? null : FindHost(window);
         if (host == null)
         {
            throw new InvalidOperationException("No ContentDialogHost found. Use an UrbanWindow or place a ContentDialogHost in the window content.");
         }
         return host.OpenDialog(this);
      }
      /// <summary>Shows the dialog in the given host.</summary>
      /// <param name="host">The host that shows the dialog.</param>
      /// <returns>A task that completes with the dialog result.</returns>
      /// <exception cref="ArgumentNullException"><paramref name="host"/> is null.</exception>
      /// <exception cref="InvalidOperationException">The host already shows a dialog.</exception>
      public Task<ContentDialogResult> ShowAsync(ContentDialogHost host)
      {
         if (host == null)
         {
            throw new ArgumentNullException(nameof(host));
         }
         return host.OpenDialog(this);
      }
      /// <summary>Shows the dialog in the host of the given window.</summary>
      /// <param name="owner">The window that contains the host.</param>
      /// <returns>A task that completes with the dialog result.</returns>
      /// <exception cref="ArgumentNullException"><paramref name="owner"/> is null.</exception>
      /// <exception cref="InvalidOperationException">The window has no host, or the host already shows a dialog.</exception>
      public Task<ContentDialogResult> ShowAsync(System.Windows.Window owner)
      {
         if (owner == null)
         {
            throw new ArgumentNullException(nameof(owner));
         }
         ContentDialogHost host = FindHost(owner);
         if (host == null)
         {
            throw new InvalidOperationException("No ContentDialogHost found in the window.");
         }
         return host.OpenDialog(this);
      }
      /// <summary>Closes the dialog and completes the task with <see cref="ContentDialogResult.None"/>. <see cref="Closing"/> is raised but cannot cancel it.</summary>
      public void Hide()
      {
         if (_host == null)
         {
            return;
         }
         Closing?.Invoke(this, new ContentDialogClosingEventArgs(ContentDialogResult.None));
         _host.CloseDialog(this, ContentDialogResult.None);
      }
      private static ContentDialogHost FindHost(System.Windows.Window window)
      {
         window.ApplyTemplate();
         if (window is UrbanWindow urbanWindow && urbanWindow.DialogHost != null)
         {
            return urbanWindow.DialogHost;
         }
         ContentDialogHost host = FindVisual(window);
         if (host != null)
         {
            return host;
         }
         return FindLogical(window.Content as DependencyObject);
      }
      private static ContentDialogHost FindVisual(DependencyObject root)
      {
         if (root == null)
         {
            return null;
         }
         if (root is ContentDialogHost found)
         {
            return found;
         }
         int count = root is Visual || root is System.Windows.Media.Media3D.Visual3D ? VisualTreeHelper.GetChildrenCount(root) : 0;
         for (int i = 0; i < count; i++)
         {
            ContentDialogHost host = FindVisual(VisualTreeHelper.GetChild(root, i));
            if (host != null)
            {
               return host;
            }
         }
         return null;
      }
      private static ContentDialogHost FindLogical(DependencyObject root)
      {
         if (root == null)
         {
            return null;
         }
         if (root is ContentDialogHost found)
         {
            return found;
         }
         foreach (object child in LogicalTreeHelper.GetChildren(root))
         {
            ContentDialogHost host = FindLogical(child as DependencyObject);
            if (host != null)
            {
               return host;
            }
         }
         return null;
      }
      internal void Attach(ContentDialogHost host)
      {
         _host = host;
         SetValue(IsOpenPropertyKey, true);
      }
      internal void Detach()
      {
         _host = null;
         SetValue(IsOpenPropertyKey, false);
      }
      internal void RaiseOpened()
      {
         Opened?.Invoke(this, EventArgs.Empty);
      }
      internal void RaiseClosed(ContentDialogResult result)
      {
         Closed?.Invoke(this, new ContentDialogClosedEventArgs(result));
      }
      /// <summary>Raises <see cref="Closing"/> and closes the dialog unless it was cancelled.</summary>
      internal bool TryClose(ContentDialogResult result)
      {
         if (_host == null)
         {
            return false;
         }
         var args = new ContentDialogClosingEventArgs(result);
         Closing?.Invoke(this, args);
         if (args.Cancel)
         {
            return false;
         }
         _host.CloseDialog(this, result);
         return true;
      }
      internal void InvokePrimary()
      {
         var args = new ContentDialogButtonClickEventArgs();
         PrimaryButtonClick?.Invoke(this, args);
         if (!args.Cancel)
         {
            TryClose(ContentDialogResult.Primary);
         }
      }
      internal void InvokeSecondary()
      {
         var args = new ContentDialogButtonClickEventArgs();
         SecondaryButtonClick?.Invoke(this, args);
         if (!args.Cancel)
         {
            TryClose(ContentDialogResult.Secondary);
         }
      }
      internal void InvokeClose()
      {
         var args = new ContentDialogButtonClickEventArgs();
         CloseButtonClick?.Invoke(this, args);
         if (!args.Cancel)
         {
            TryClose(ContentDialogResult.None);
         }
      }
      internal bool InvokeDefaultButton()
      {
         switch (DefaultButton)
         {
            case ContentDialogButton.Primary:
               if (string.IsNullOrEmpty(PrimaryButtonText) || !IsPrimaryButtonEnabled)
               {
                  return false;
               }
               InvokePrimary();
               return true;
            case ContentDialogButton.Secondary:
               if (string.IsNullOrEmpty(SecondaryButtonText) || !IsSecondaryButtonEnabled)
               {
                  return false;
               }
               InvokeSecondary();
               return true;
            case ContentDialogButton.Close:
               if (string.IsNullOrEmpty(CloseButtonText))
               {
                  return false;
               }
               InvokeClose();
               return true;
            default:
               return false;
         }
      }
      internal bool HandleKey(Key key, ModifierKeys modifiers)
      {
         switch (key)
         {
            case Key.Escape:
               TryClose(ContentDialogResult.None);
               return true;
            case Key.Enter:
               IInputElement focused = Keyboard.FocusedElement;
               if (focused is ButtonBase)
               {
                  return false;
               }
               if (focused is TextBox box && box.AcceptsReturn)
               {
                  return false;
               }
               return InvokeDefaultButton();
            default:
               return false;
         }
      }
      internal void FocusDefault()
      {
         ApplyTemplate();
         ButtonBase target = null;
         switch (DefaultButton)
         {
            case ContentDialogButton.Primary:
               target = _primaryButton;
               break;
            case ContentDialogButton.Secondary:
               target = _secondaryButton;
               break;
            case ContentDialogButton.Close:
               target = _closeButton;
               break;
         }
         if (target != null && target.IsVisible && target.IsEnabled && target.Focus())
         {
            return;
         }
         MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
      }
      /// <inheritdoc />
      protected override void OnPreviewKeyDown(KeyEventArgs e)
      {
         base.OnPreviewKeyDown(e);
         if (!e.Handled && HandleKey(e.Key, Keyboard.Modifiers))
         {
            e.Handled = true;
         }
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         if (_primaryButton != null)
         {
            _primaryButton.Click -= OnPrimaryClick;
         }
         if (_secondaryButton != null)
         {
            _secondaryButton.Click -= OnSecondaryClick;
         }
         if (_closeButton != null)
         {
            _closeButton.Click -= OnCloseClick;
         }
         base.OnApplyTemplate();
         _primaryButton = GetTemplateChild(PartPrimaryButton) as ButtonBase;
         _secondaryButton = GetTemplateChild(PartSecondaryButton) as ButtonBase;
         _closeButton = GetTemplateChild(PartCloseButton) as ButtonBase;
         if (_primaryButton != null)
         {
            _primaryButton.Click += OnPrimaryClick;
         }
         if (_secondaryButton != null)
         {
            _secondaryButton.Click += OnSecondaryClick;
         }
         if (_closeButton != null)
         {
            _closeButton.Click += OnCloseClick;
         }
         if (_primaryButton == null && _secondaryButton == null && _closeButton == null)
         {
            UrbanTrace.Verbose("ContentDialog", "Template has no dialog buttons.");
         }
      }
      /// <inheritdoc />
      protected override AutomationPeer OnCreateAutomationPeer()
      {
         return new ContentDialogAutomationPeer(this);
      }
      private void OnPrimaryClick(object sender, RoutedEventArgs e)
      {
         InvokePrimary();
         e.Handled = true;
      }
      private void OnSecondaryClick(object sender, RoutedEventArgs e)
      {
         InvokeSecondary();
         e.Handled = true;
      }
      private void OnCloseClick(object sender, RoutedEventArgs e)
      {
         InvokeClose();
         e.Handled = true;
      }
   }
   internal sealed class ContentDialogAutomationPeer : FrameworkElementAutomationPeer
   {
      internal ContentDialogAutomationPeer(ContentDialog owner) : base(owner)
      {
      }
      protected override string GetClassNameCore()
      {
         return nameof(ContentDialog);
      }
      protected override AutomationControlType GetAutomationControlTypeCore()
      {
         return AutomationControlType.Window;
      }
      protected override string GetNameCore()
      {
         string name = base.GetNameCore();
         if (!string.IsNullOrEmpty(name))
         {
            return name;
         }
         return ((ContentDialog)Owner).Title?.ToString() ?? string.Empty;
      }
   }
}
