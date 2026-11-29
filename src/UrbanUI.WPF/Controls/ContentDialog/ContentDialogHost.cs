using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Controls
{
   /// <summary>
   /// Hosts the page content and the layer that shows a <see cref="ContentDialog"/> above it. <see cref="UrbanWindow"/> contains one
   /// named <c>PART_DialogHost</c>. Only one dialog is open per host.
   /// </summary>
   [TemplatePart(Name = PartDialogLayer, Type = typeof(Grid))]
   [TemplatePart(Name = PartContentHost, Type = typeof(FrameworkElement))]
   public class ContentDialogHost : ContentControl
   {
      private const string PartDialogLayer = "PART_DialogLayer";
      private const string PartContentHost = "PART_ContentHost";
      private Grid _layer;
      private FrameworkElement _contentHost;
      private ContentDialog _dialog;
      private TaskCompletionSource<ContentDialogResult> _completion;
      private IInputElement _savedFocus;
      private bool _closing;
      static ContentDialogHost()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(ContentDialogHost), new FrameworkPropertyMetadata(typeof(ContentDialogHost)));
         FocusableProperty.OverrideMetadata(typeof(ContentDialogHost), new FrameworkPropertyMetadata(false));
      }
      #region DP: IsDialogOpen
      private static readonly DependencyPropertyKey IsDialogOpenPropertyKey =
         DependencyProperty.RegisterReadOnly(nameof(IsDialogOpen), typeof(bool), typeof(ContentDialogHost), new PropertyMetadata(false));
      /// <summary>Identifies the <see cref="IsDialogOpen"/> dependency property.</summary>
      public static readonly DependencyProperty IsDialogOpenProperty = IsDialogOpenPropertyKey.DependencyProperty;
      /// <summary>Gets whether a dialog is currently shown in this host.</summary>
      public bool IsDialogOpen => (bool)GetValue(IsDialogOpenProperty);
      #endregion DP: IsDialogOpen
      internal ContentDialog CurrentDialog => _dialog;
      internal FrameworkElement ContentHost => _contentHost;
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         _layer = GetTemplateChild(PartDialogLayer) as Grid;
         _contentHost = GetTemplateChild(PartContentHost) as FrameworkElement;
         if (_layer == null)
         {
            UrbanTrace.Verbose("ContentDialogHost", "Template is missing PART_DialogLayer.");
         }
      }
      internal Task<ContentDialogResult> OpenDialog(ContentDialog dialog)
      {
         if (dialog == null)
         {
            throw new ArgumentNullException(nameof(dialog));
         }
         if (_dialog != null)
         {
            throw new InvalidOperationException("This ContentDialogHost already shows a dialog.");
         }
         if (dialog.IsOpen)
         {
            throw new InvalidOperationException("The dialog is already open.");
         }
         ApplyTemplate();
         if (_layer == null)
         {
            throw new InvalidOperationException("The ContentDialogHost template has no PART_DialogLayer.");
         }
         _completion = new TaskCompletionSource<ContentDialogResult>(TaskCreationOptions.RunContinuationsAsynchronously);
         _dialog = dialog;
         _closing = false;
         _savedFocus = Keyboard.FocusedElement;
         dialog.Attach(this);
         SetValue(IsDialogOpenPropertyKey, true);
         if (_contentHost != null)
         {
            _contentHost.IsHitTestVisible = false;
         }
         KeyboardNavigation.SetTabNavigation(dialog, KeyboardNavigationMode.Cycle);
         KeyboardNavigation.SetControlTabNavigation(dialog, KeyboardNavigationMode.Cycle);
         KeyboardNavigation.SetDirectionalNavigation(dialog, KeyboardNavigationMode.Cycle);
         var scale = new ScaleTransform(1.05, 1.05);
         dialog.RenderTransformOrigin = new Point(0.5, 0.5);
         dialog.RenderTransform = scale;
         dialog.HorizontalAlignment = HorizontalAlignment.Center;
         dialog.VerticalAlignment = VerticalAlignment.Center;
         dialog.Opacity = 0;
         _layer.Opacity = 0;
         _layer.Children.Add(dialog);
         _layer.Visibility = Visibility.Visible;
         Duration duration = UrbanMotion.ResolveDuration(this, "UrbanUI.Duration.Normal", 167);
         UrbanMotion.Animate(_layer, OpacityProperty, 1, duration);
         UrbanMotion.Animate(dialog, OpacityProperty, 1, duration);
         UrbanMotion.Animate(scale, ScaleTransform.ScaleXProperty, 1, duration);
         UrbanMotion.Animate(scale, ScaleTransform.ScaleYProperty, 1, duration);
         dialog.ApplyTemplate();
         dialog.UpdateLayout();
         dialog.FocusDefault();
         dialog.RaiseOpened();
         return _completion.Task;
      }
      internal void CloseDialog(ContentDialog dialog, ContentDialogResult result)
      {
         if (!ReferenceEquals(_dialog, dialog) || _closing)
         {
            return;
         }
         _closing = true;
         Duration duration = UrbanMotion.ResolveDuration(this, "UrbanUI.Duration.Normal", 167);
         var scale = dialog.RenderTransform as ScaleTransform;
         if (scale != null)
         {
            UrbanMotion.Animate(scale, ScaleTransform.ScaleXProperty, 1.05, duration);
            UrbanMotion.Animate(scale, ScaleTransform.ScaleYProperty, 1.05, duration);
         }
         UrbanMotion.Animate(dialog, OpacityProperty, 0, duration);
         UrbanMotion.Animate(_layer, OpacityProperty, 0, duration, null, () => FinishClose(dialog, result));
      }
      private void FinishClose(ContentDialog dialog, ContentDialogResult result)
      {
         TaskCompletionSource<ContentDialogResult> completion = _completion;
         IInputElement saved = _savedFocus;
         _layer.Children.Remove(dialog);
         _layer.Visibility = Visibility.Collapsed;
         dialog.BeginAnimation(OpacityProperty, null);
         _layer.BeginAnimation(OpacityProperty, null);
         if (_contentHost != null)
         {
            _contentHost.IsHitTestVisible = true;
         }
         _dialog = null;
         _completion = null;
         _savedFocus = null;
         _closing = false;
         dialog.Detach();
         SetValue(IsDialogOpenPropertyKey, false);
         if (saved is UIElement element && element.IsVisible)
         {
            element.Focus();
         }
         dialog.RaiseClosed(result);
         completion?.TrySetResult(result);
      }
   }
}
