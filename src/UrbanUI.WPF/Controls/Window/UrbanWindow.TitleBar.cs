using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shell;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Themes;
using UrbanUI.WPF.Win32;
using UrbanUI.WPF.Win32.Helper;
using UrbanUI.WPF.Win32.Interop.Values;

namespace UrbanUI.WPF.Controls
{
   public partial class UrbanWindow
   {
      #region DP: TitleBarStyle
      /// <summary>Identifies the <see cref="TitleBarStyle"/> dependency property.</summary>
      public static readonly DependencyProperty TitleBarStyleProperty = DependencyProperty.Register(
                                                                                                nameof(TitleBarStyle),
                                                                                                typeof(WindowTitleBarStyle),
                                                                                                typeof(UrbanWindow),
                                                                                                new PropertyMetadata(WindowTitleBarStyle.Standard, OnTitleBarStyleChanged),
                                                                                                IsValidTitleBarStyle);

      /// <summary>
      /// Gets or sets the layout and input model of the title bar. <see cref="WindowTitleBarStyle.Immersive"/> and
      /// <see cref="WindowTitleBarStyle.Tabs"/> start the content at the top edge, under a transparent title row.
      /// </summary>
      public WindowTitleBarStyle TitleBarStyle
      {
         get => (WindowTitleBarStyle)GetValue(TitleBarStyleProperty);
         set => SetValue(TitleBarStyleProperty, value);
      }
      #endregion DP: TitleBarStyle

      #region DP: TitleBarBackground
      /// <summary>Identifies the <see cref="TitleBarBackground"/> dependency property.</summary>
      public static readonly DependencyProperty TitleBarBackgroundProperty = DependencyProperty.Register(
                                                                                                     nameof(TitleBarBackground),
                                                                                                     typeof(Brush),
                                                                                                     typeof(UrbanWindow),
                                                                                                     new PropertyMetadata(null, OnTitleBarColorsChanged));

      /// <summary>Gets or sets the brush painted behind the title row. Null paints nothing.</summary>
      public Brush TitleBarBackground
      {
         get => (Brush)GetValue(TitleBarBackgroundProperty);
         set => SetValue(TitleBarBackgroundProperty, value);
      }
      #endregion DP: TitleBarBackground

      #region DP: TitleBarForeground
      /// <summary>Identifies the <see cref="TitleBarForeground"/> dependency property.</summary>
      public static readonly DependencyProperty TitleBarForegroundProperty = DependencyProperty.Register(
                                                                                                     nameof(TitleBarForeground),
                                                                                                     typeof(Brush),
                                                                                                     typeof(UrbanWindow),
                                                                                                     new PropertyMetadata(null, OnTitleBarColorsChanged));

      /// <summary>
      /// Gets or sets the brush of the title and the caption button glyphs. Null picks white or near-black text for contrast with
      /// <see cref="TitleBarBackground"/> or, in the immersive styles, the window background.
      /// </summary>
      public Brush TitleBarForeground
      {
         get => (Brush)GetValue(TitleBarForegroundProperty);
         set => SetValue(TitleBarForegroundProperty, value);
      }
      #endregion DP: TitleBarForeground

      #region DP: TitleBarHeight
      /// <summary>Identifies the <see cref="TitleBarHeight"/> dependency property.</summary>
      public static readonly DependencyProperty TitleBarHeightProperty = DependencyProperty.Register(
                                                                                                 nameof(TitleBarHeight),
                                                                                                 typeof(double),
                                                                                                 typeof(UrbanWindow),
                                                                                                 new PropertyMetadata(35.0),
                                                                                                 IsValidTitleBarHeight);

      /// <summary>Gets or sets the minimum height of the title row. The default is 35.</summary>
      public double TitleBarHeight
      {
         get => (double)GetValue(TitleBarHeightProperty);
         set => SetValue(TitleBarHeightProperty, value);
      }
      #endregion DP: TitleBarHeight

      #region DP: TitleBarInset
      private static readonly DependencyPropertyKey TitleBarInsetPropertyKey = DependencyProperty.RegisterReadOnly(
                                                                                                                nameof(TitleBarInset),
                                                                                                                typeof(Thickness),
                                                                                                                typeof(UrbanWindow),
                                                                                                                new PropertyMetadata(default(Thickness)));

      /// <summary>Identifies the <see cref="TitleBarInset"/> dependency property.</summary>
      public static readonly DependencyProperty TitleBarInsetProperty = TitleBarInsetPropertyKey.DependencyProperty;

      /// <summary>
      /// Gets the margin content needs to stay clear of the title row: 0 in <see cref="WindowTitleBarStyle.Standard"/>, and the
      /// height of the title row at the top in the other styles.
      /// </summary>
      public Thickness TitleBarInset => (Thickness)GetValue(TitleBarInsetProperty);
      #endregion DP: TitleBarInset

      #region DP: CaptionButtonsWidth
      private static readonly DependencyPropertyKey CaptionButtonsWidthPropertyKey = DependencyProperty.RegisterReadOnly(
                                                                                                                      nameof(CaptionButtonsWidth),
                                                                                                                      typeof(double),
                                                                                                                      typeof(UrbanWindow),
                                                                                                                      new PropertyMetadata(0.0));

      /// <summary>Identifies the <see cref="CaptionButtonsWidth"/> dependency property.</summary>
      public static readonly DependencyProperty CaptionButtonsWidthProperty = CaptionButtonsWidthPropertyKey.DependencyProperty;

      /// <summary>Gets the width of the visible caption buttons, or 0 when they are hidden.</summary>
      public double CaptionButtonsWidth => (double)GetValue(CaptionButtonsWidthProperty);
      #endregion DP: CaptionButtonsWidth

      #region Title Bar
      private Grid _topBarGrid;
      private Panel _captionButtons;
      private Border _titleBarBackground;
      private FrameworkElement _titleBarContentPresenter;
      private int? _sentTextColor;

      private static bool IsValidTitleBarStyle(object value)
      {
         return value is WindowTitleBarStyle style && Enum.IsDefined(typeof(WindowTitleBarStyle), style);
      }

      private static bool IsValidTitleBarHeight(object value)
      {
         return value is double height && !double.IsNaN(height) && !double.IsInfinity(height) && height >= 0;
      }

      private static void OnTitleBarStyleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is UrbanWindow window)
         {
            window.UpdateTitleBarMetrics();
            window.UpdateTitleBarColors();
            window.WarnAboutHiddenTitleBarContent();
         }
      }

      private static void OnTitleBarColorsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is UrbanWindow window)
         {
            window.UpdateTitleBarColors();
         }
      }

      private bool IsHighContrastForTitleBar => _frameEnvironment?.HighContrast ?? SystemParameters.HighContrast;

      private void WarnAboutHiddenTitleBarContent()
      {
         if (TitleBarStyle == WindowTitleBarStyle.Tabs && TitleBarContent != null)
         {
            UrbanTrace.WarnOnce(this, "Window.Tabs.TitleBarContent", "TitleBarContent is hidden when TitleBarStyle is Tabs; put strip content in TabView.TabStripFooter.");
         }
      }

      private void AttachTitleBarParts()
      {
         _topBarGrid = GetTemplateChild("PART_TopBarGrid") as Grid;
         _captionButtons = GetTemplateChild("PART_CaptionButtons") as Panel;
         _titleBarBackground = GetTemplateChild("PART_TitleBarBackground") as Border;
         _titleBarContentPresenter = GetTemplateChild("PART_TitleBarContent") as FrameworkElement;
         _windowBorder = GetTemplateChild("PART_WindowBorder") as Border;
         if (_topBarGrid != null)
         {
            _topBarGrid.SizeChanged += TitleBarPart_SizeChanged;
            _topBarGrid.IsVisibleChanged += TitleBarPart_IsVisibleChanged;
         }
         if (_captionButtons != null)
         {
            _captionButtons.SizeChanged += TitleBarPart_SizeChanged;
            _captionButtons.IsVisibleChanged += TitleBarPart_IsVisibleChanged;
         }
         if (_topBarGrid == null || _captionButtons == null || _titleBarBackground == null)
         {
            UrbanTrace.VerboseOnce(this, "Window.TitleBarParts", "The window template has no PART_TopBarGrid, PART_CaptionButtons or PART_TitleBarBackground; the title bar styles and colors are limited.");
         }
         WarnAboutHiddenTitleBarContent();
      }

      private void DetachTitleBarParts()
      {
         if (_topBarGrid != null)
         {
            _topBarGrid.SizeChanged -= TitleBarPart_SizeChanged;
            _topBarGrid.IsVisibleChanged -= TitleBarPart_IsVisibleChanged;
         }
         if (_captionButtons != null)
         {
            _captionButtons.SizeChanged -= TitleBarPart_SizeChanged;
            _captionButtons.IsVisibleChanged -= TitleBarPart_IsVisibleChanged;
         }
         _topBarGrid = null;
         _captionButtons = null;
         _titleBarBackground = null;
         _titleBarContentPresenter = null;
         _windowBorder = null;
      }

      private void TitleBarPart_SizeChanged(object sender, SizeChangedEventArgs e)
      {
         UpdateTitleBarMetrics();
      }

      private void TitleBarPart_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
      {
         UpdateTitleBarMetrics();
      }

      /// <summary>Updates <see cref="TitleBarInset"/> and <see cref="CaptionButtonsWidth"/> from the template parts.</summary>
      private void UpdateTitleBarMetrics()
      {
         double row = _topBarGrid != null && _topBarGrid.IsVisible ? _topBarGrid.ActualHeight : 0;
         Thickness inset = TitleBarStyle == WindowTitleBarStyle.Standard ? new Thickness(0) : new Thickness(0, row, 0, 0);
         if (TitleBarInset != inset)
         {
            SetValue(TitleBarInsetPropertyKey, inset);
         }
         double width = _captionButtons != null && _captionButtons.IsVisible ? _captionButtons.ActualWidth : 0;
         if (CaptionButtonsWidth != width)
         {
            SetValue(CaptionButtonsWidthPropertyKey, width);
         }
      }

      /// <summary>
      /// Colors the title and the caption buttons: the theme colors in high contrast and for a default window, otherwise
      /// <see cref="TitleBarForeground"/> or a color picked for contrast with the title bar background.
      /// </summary>
      private void UpdateTitleBarColors()
      {
         if (!_templateApplied)
         {
            return;
         }
         bool highContrast = IsHighContrastForTitleBar;
         if (_titleBarBackground != null)
         {
            _titleBarBackground.Visibility = highContrast ? Visibility.Collapsed : Visibility.Visible;
         }
         Brush foreground = ResolveTitleBarForeground(highContrast);
         if (foreground == null)
         {
            if (_theme != null)
            {
               ApplyThemeCaptionColors(_theme);
            }
         }
         else
         {
            ApplyCaptionColors(foreground);
         }
         ApplyCaptionTextColor(foreground);
      }

      private Brush ResolveTitleBarForeground(bool highContrast)
      {
         if (highContrast)
         {
            return null;
         }
         if (TitleBarForeground != null)
         {
            return TitleBarForeground;
         }
         if (TitleBarStyle == WindowTitleBarStyle.Standard && TitleBarBackground == null)
         {
            return null;
         }
         Color? picked = TitleBarColors.PickForeground(TitleBarBackground ?? (IsBackdropActive ? null : Background));
         if (picked == null)
         {
            return null;
         }
         var brush = new SolidColorBrush(picked.Value);
         brush.Freeze();
         return brush;
      }

      private void ApplyCaptionColors(Brush foreground)
      {
         Color baseColor = BrushColor.TryGetColor(foreground, out Color color) ? color : TitleBarColors.LightText;
         var hover = new SolidColorBrush(TitleBarColors.Overlay(baseColor, TitleBarColors.HoverAlpha));
         hover.Freeze();
         var pressed = new SolidColorBrush(TitleBarColors.Overlay(baseColor, TitleBarColors.PressedAlpha));
         pressed.Freeze();
         foreach (Button button in new[] { minimizeButton, maximizeButton, restoreButton })
         {
            if (button == null)
            {
               continue;
            }
            button.Background = Brushes.Transparent;
            button.IconColor = foreground;
            button.MouseEnterIconColor = foreground;
            button.PressedIconColor = foreground;
            button.MouseEnterBackground = hover;
            button.MousePressedBackground = pressed;
         }
         if (closeButton != null)
         {
            closeButton.Background = Brushes.Transparent;
            closeButton.IconColor = foreground;
            closeButton.PressedIconColor = foreground;
            closeButton.SetResourceReference(Button.MouseEnterBackgroundProperty, UrbanResourceKeys.CaptionCloseHoverBrush);
            closeButton.SetResourceReference(Button.MousePressedBackgroundProperty, UrbanResourceKeys.CaptionCloseHoverBrush);
            closeButton.SetResourceReference(Button.MouseEnterIconColorProperty, UrbanResourceKeys.CaptionCloseForegroundBrush);
         }
         if (windowTitle != null)
         {
            windowTitle.Foreground = foreground;
         }
      }

      /// <summary>
      /// Sends the custom title color to the native caption on Windows 11 while no material shows, and gives the text color
      /// back to Windows once when that stops.
      /// </summary>
      private void ApplyCaptionTextColor(Brush customForeground)
      {
         if (_chrome == null)
         {
            return;
         }
         bool wanted = customForeground != null
            && BrushColor.TryGetColor(customForeground, out Color color)
            && _frameEnvironment.HasValue
            && OSVersionHelper.IsWin11OrGreater(_frameEnvironment.Value.OsVersion)
            && !_frameEnvironment.Value.HighContrast
            && !IsBackdropActive;
         if (wanted)
         {
            BrushColor.TryGetColor(customForeground, out Color textColor);
            int value = TitleBarColors.ToColorRef(textColor);
            if (_sentTextColor != value && _chrome.SetTextColor(value))
            {
               _sentTextColor = value;
            }
         }
         else if (_sentTextColor != null && _chrome.SetTextColor(InteropValues.DWMWA_COLOR_DEFAULT))
         {
            _sentTextColor = null;
         }
      }

      /// <summary>Classifies a screen point packed into a WM_NCHITTEST lParam. Standard windows always get <see cref="TitleBarHit.None"/>.</summary>
      internal TitleBarHit HitTestTitleBarAtScreenPoint(IntPtr lParam)
      {
         if (TitleBarStyle == WindowTitleBarStyle.Standard || PresentationSource.FromVisual(this) == null)
         {
            return TitleBarHit.None;
         }
         return HitTestTitleBar(PointFromScreen(WindowGeometry.DecodeScreenPoint(lParam)));
      }

      /// <summary>
      /// Classifies a point in window coordinates in the immersive and tab styles: resize borders and points outside the title row
      /// are left to WPF, the title bar content, the caption buttons and anything marked with
      /// <see cref="WindowChrome.IsHitTestVisibleInChromeProperty"/> are clickable, and everything else moves the window.
      /// </summary>
      internal TitleBarHit HitTestTitleBar(Point point)
      {
         if (TitleBarStyle == WindowTitleBarStyle.Standard || WindowStyle == WindowStyle.None || _topBarGrid == null || !_topBarGrid.IsVisible)
         {
            return TitleBarHit.None;
         }
         var band = new Rect(_topBarGrid.TranslatePoint(new Point(0, 0), this), _topBarGrid.RenderSize);
         if (!band.Contains(point))
         {
            return TitleBarHit.None;
         }
         bool canResize = WindowState == WindowState.Normal && (ResizeMode == ResizeMode.CanResize || ResizeMode == ResizeMode.CanResizeWithGrip);
         Thickness border = WindowChrome.GetWindowChrome(this)?.ResizeBorderThickness ?? default(Thickness);
         if (WindowGeometry.IsInResizeBorder(point, RenderSize, border, canResize))
         {
            return TitleBarHit.None;
         }
         var hit = InputHitTest(point) as DependencyObject;
         if (hit == null)
         {
            return TitleBarHit.Caption;
         }
         if (IsWithin(hit, _titleBarContentPresenter) || IsWithin(hit, _captionButtons))
         {
            return TitleBarHit.Client;
         }
         if (hit is IInputElement && WindowChrome.GetIsHitTestVisibleInChrome((IInputElement)hit))
         {
            return TitleBarHit.Client;
         }
         return TitleBarHit.Caption;
      }

      private static bool IsWithin(DependencyObject element, DependencyObject ancestor)
      {
         if (ancestor == null)
         {
            return false;
         }
         while (element != null)
         {
            if (ReferenceEquals(element, ancestor))
            {
               return true;
            }
            element = element is Visual || element is Visual3D
               ? VisualTreeHelper.GetParent(element)
               : LogicalTreeHelper.GetParent(element);
         }
         return false;
      }
      #endregion Title Bar
   }
}
