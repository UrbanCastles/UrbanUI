using System.Windows.Controls;
using System.Windows.Input;
using UrbanUI.WPF.Themes;
using UrbanUI.WPF.Win32.Interop.Methods;
using Icon = UrbanUI.WPF.Themes.Icon;
using System.Windows.Media;
using static UrbanUI.WPF.Win32.Interop.Structs.InteropStructs;
using System.Windows.Controls.Primitives;
using System.Windows;
using System;
using UrbanUI.WPF.Win32.Interop.Values;
using System.Windows.Interop;
using System.Windows.Threading;
using UrbanUI.WPF.Win32.WinApi;
using UrbanUI.WPF.Behaviors;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Win32;
namespace UrbanUI.WPF.Controls
{
   [System.Windows.TemplatePart(Name = "PART_minimizeButton", Type = typeof(Button))]
   [System.Windows.TemplatePart(Name = "PART_maximizeButton", Type = typeof(Button))]
   [System.Windows.TemplatePart(Name = "PART_restoreButton", Type = typeof(Button))]
   [System.Windows.TemplatePart(Name = "PART_closeButton", Type = typeof(Button))]
   [System.Windows.TemplatePart(Name = "PART_dragGrid", Type = typeof(Grid))]
   [System.Windows.TemplatePart(Name = "PART_MainGridContainer", Type = typeof(ClipBorder))]
   [System.Windows.TemplatePart(Name = "PART_BackdropTint", Type = typeof(Border))]
   [System.Windows.TemplatePart(Name = "PART_TitleBarContent", Type = typeof(ContentPresenter))]
   [System.Windows.TemplatePart(Name = "PART_windowIcon", Type = typeof(System.Windows.Controls.Image))]
   [System.Windows.TemplatePart(Name = "PART_windowTitle", Type = typeof(TextBlock))]
   [System.Windows.TemplatePart(Name = "PART_ContentPresenter", Type = typeof(ContentPresenter))]
   [System.Windows.TemplatePart(Name = "PART_WindowResizeGrip", Type = typeof(ResizeGrip))]
   [System.Windows.TemplatePart(Name = "PART_DialogHost", Type = typeof(ContentDialogHost))]
   [System.Windows.TemplatePart(Name = "PART_TopBarGrid", Type = typeof(Grid))]
   [System.Windows.TemplatePart(Name = "PART_TitleBarBackground", Type = typeof(Border))]
   [System.Windows.TemplatePart(Name = "PART_CaptionButtons", Type = typeof(Panel))]
   [System.Windows.TemplatePart(Name = "PART_WindowBorder", Type = typeof(Border))]
   public partial class UrbanWindow : System.Windows.Window
   {
      #region Dependency Properties
      #region DP: CornerPreference
      public static readonly DependencyProperty CornerPreferenceProperty = DependencyProperty.Register(
                                                                                                     nameof(CornerPreference),
                                                                                                     typeof(WindowCornerPreference),
                                                                                                     typeof(UrbanWindow),
                                                                                                     new PropertyMetadata(WindowCornerPreference.Default, OnWindowCornerPreferenceChanged));
      public WindowCornerPreference CornerPreference
      {
         get => (WindowCornerPreference)GetValue(CornerPreferenceProperty);
         set => SetValue(CornerPreferenceProperty, value);
      }
      #endregion DP: CornerPreference

      #region DP: Backdrop
      /// <summary>Identifies the <see cref="Backdrop"/> dependency property.</summary>
      public static readonly DependencyProperty BackdropProperty = DependencyProperty.Register(
                                                                                             nameof(Backdrop),
                                                                                             typeof(WindowBackdropType),
                                                                                             typeof(UrbanWindow),
                                                                                             new PropertyMetadata(WindowBackdropType.None, OnBackdropChanged),
                                                                                             IsValidBackdrop);

      /// <summary>
      /// Gets or sets the material requested behind the window. The window falls back to a solid
      /// <see cref="Control.Background"/> when the system cannot provide it; see <see cref="ActualBackdrop"/>.
      /// </summary>
      public WindowBackdropType Backdrop
      {
         get => (WindowBackdropType)GetValue(BackdropProperty);
         set => SetValue(BackdropProperty, value);
      }
      #endregion DP: Backdrop

      #region DP: BackdropTintOpacity
      /// <summary>Identifies the <see cref="BackdropTintOpacity"/> dependency property.</summary>
      public static readonly DependencyProperty BackdropTintOpacityProperty = DependencyProperty.Register(
                                                                                                        nameof(BackdropTintOpacity),
                                                                                                        typeof(double),
                                                                                                        typeof(UrbanWindow),
                                                                                                        new PropertyMetadata(double.NaN, OnBackdropTintOpacityChanged, CoerceBackdropTintOpacity),
                                                                                                        IsValidBackdropTintOpacity);

      /// <summary>
      /// Gets or sets the opacity of the <see cref="Control.Background"/> tint layer while a backdrop is active.
      /// <see cref="double.NaN"/> selects an automatic value. Other values are limited to the range 0 to 1.
      /// </summary>
      public double BackdropTintOpacity
      {
         get => (double)GetValue(BackdropTintOpacityProperty);
         set => SetValue(BackdropTintOpacityProperty, value);
      }
      #endregion DP: BackdropTintOpacity

      #region DP: BackdropTint
      /// <summary>Identifies the <see cref="BackdropTint"/> dependency property.</summary>
      public static readonly DependencyProperty BackdropTintProperty = DependencyProperty.Register(
                                                                                                 nameof(BackdropTint),
                                                                                                 typeof(Brush),
                                                                                                 typeof(UrbanWindow),
                                                                                                 new PropertyMetadata(null, OnBackdropTintChanged));

      /// <summary>
      /// Gets or sets the tint drawn over an active backdrop. Null uses <see cref="Control.Background"/>.
      /// It is ignored while the window is solid; see <see cref="ActualBackdropTint"/>.
      /// </summary>
      public Brush BackdropTint
      {
         get => (Brush)GetValue(BackdropTintProperty);
         set => SetValue(BackdropTintProperty, value);
      }
      #endregion DP: BackdropTint

      #region DP: BackdropTintEnd
      /// <summary>Identifies the <see cref="BackdropTintEnd"/> dependency property.</summary>
      public static readonly DependencyProperty BackdropTintEndProperty = DependencyProperty.Register(
                                                                                                    nameof(BackdropTintEnd),
                                                                                                    typeof(Brush),
                                                                                                    typeof(UrbanWindow),
                                                                                                    new PropertyMetadata(null, OnBackdropTintChanged));
      /// <summary>
      /// Gets or sets the brush the tint fades to at the bottom right while a backdrop is active. The tint then runs diagonally from
      /// <see cref="BackdropTint"/> (lighter and more see-through at the top left) to this brush. Only solid color brushes are used.
      /// Null keeps a flat tint.
      /// </summary>
      public Brush BackdropTintEnd
      {
         get => (Brush)GetValue(BackdropTintEndProperty);
         set => SetValue(BackdropTintEndProperty, value);
      }
      #endregion DP: BackdropTintEnd
      #region DP: ActualBackdrop
      private static readonly DependencyPropertyKey ActualBackdropPropertyKey = DependencyProperty.RegisterReadOnly(
                                                                                                                  nameof(ActualBackdrop),
                                                                                                                  typeof(WindowBackdropType),
                                                                                                                  typeof(UrbanWindow),
                                                                                                                  new PropertyMetadata(WindowBackdropType.None));

      /// <summary>Identifies the <see cref="ActualBackdrop"/> dependency property.</summary>
      public static readonly DependencyProperty ActualBackdropProperty = ActualBackdropPropertyKey.DependencyProperty;

      /// <summary>
      /// Gets the backdrop in effect after fallback. It is <see cref="WindowBackdropType.None"/> until the window handle exists.
      /// </summary>
      public WindowBackdropType ActualBackdrop => (WindowBackdropType)GetValue(ActualBackdropProperty);
      #endregion DP: ActualBackdrop

      #region DP: ActualBackdropTintOpacity
      private static readonly DependencyPropertyKey ActualBackdropTintOpacityPropertyKey = DependencyProperty.RegisterReadOnly(
                                                                                                                             nameof(ActualBackdropTintOpacity),
                                                                                                                             typeof(double),
                                                                                                                             typeof(UrbanWindow),
                                                                                                                             new PropertyMetadata(1.0));

      /// <summary>Identifies the <see cref="ActualBackdropTintOpacity"/> dependency property.</summary>
      public static readonly DependencyProperty ActualBackdropTintOpacityProperty = ActualBackdropTintOpacityPropertyKey.DependencyProperty;

      /// <summary>Gets the tint opacity the template uses for the <see cref="Control.Background"/> layer.</summary>
      public double ActualBackdropTintOpacity => (double)GetValue(ActualBackdropTintOpacityProperty);
      #endregion DP: ActualBackdropTintOpacity

      #region DP: ActualBackdropTint
      private static readonly DependencyPropertyKey ActualBackdropTintPropertyKey = DependencyProperty.RegisterReadOnly(
                                                                                                                      nameof(ActualBackdropTint),
                                                                                                                      typeof(Brush),
                                                                                                                      typeof(UrbanWindow),
                                                                                                                      new PropertyMetadata(null));

      /// <summary>Identifies the <see cref="ActualBackdropTint"/> dependency property.</summary>
      public static readonly DependencyProperty ActualBackdropTintProperty = ActualBackdropTintPropertyKey.DependencyProperty;

      /// <summary>
      /// Gets the brush the template draws as the tint layer: <see cref="BackdropTint"/> while a backdrop is active and a tint is set,
      /// otherwise <see cref="Control.Background"/>.
      /// </summary>
      public Brush ActualBackdropTint => (Brush)GetValue(ActualBackdropTintProperty);
      #endregion DP: ActualBackdropTint

      #region DP: IsBackdropActive
      private static readonly DependencyPropertyKey IsBackdropActivePropertyKey = DependencyProperty.RegisterReadOnly(
                                                                                                                    nameof(IsBackdropActive),
                                                                                                                    typeof(bool),
                                                                                                                    typeof(UrbanWindow),
                                                                                                                    new PropertyMetadata(false));

      /// <summary>Identifies the <see cref="IsBackdropActive"/> dependency property.</summary>
      public static readonly DependencyProperty IsBackdropActiveProperty = IsBackdropActivePropertyKey.DependencyProperty;

      /// <summary>Gets whether a backdrop material is currently applied.</summary>
      public bool IsBackdropActive => (bool)GetValue(IsBackdropActiveProperty);
      #endregion DP: IsBackdropActive

      #region DP: TitleBarContent
      /// <summary>Identifies the <see cref="TitleBarContent"/> dependency property.</summary>
      public static readonly DependencyProperty TitleBarContentProperty = DependencyProperty.Register(
                                                                                                    nameof(TitleBarContent),
                                                                                                    typeof(object),
                                                                                                    typeof(UrbanWindow),
                                                                                                    new PropertyMetadata(null));

      /// <summary>
      /// Gets or sets content shown in the title bar between the title and the caption buttons. Empty areas still drag the window.
      /// </summary>
      public object TitleBarContent
      {
         get => GetValue(TitleBarContentProperty);
         set => SetValue(TitleBarContentProperty, value);
      }
      #endregion DP: TitleBarContent

      #region DP: UseModernScrollBars
      /// <summary>Identifies the <see cref="UseModernScrollBars"/> dependency property.</summary>
      public static readonly DependencyProperty UseModernScrollBarsProperty = DependencyProperty.Register(
                                                                                                    nameof(UseModernScrollBars),
                                                                                                    typeof(bool),
                                                                                                    typeof(UrbanWindow),
                                                                                                    new PropertyMetadata(true, OnUseModernScrollBarsChanged));

      /// <summary>
      /// Gets or sets whether stock <c>ScrollViewer</c> and <c>ScrollBar</c> controls in this window use the thin UrbanUI scroll bars
      /// (<c>UrbanUI.Style.ScrollViewer</c> and <c>UrbanUI.Style.ScrollBar</c>). The default is true. Controls with a style of their
      /// own keep it. Needs a <c>ControlsDictionary</c> in the application resources.
      /// </summary>
      public bool UseModernScrollBars
      {
         get => (bool)GetValue(UseModernScrollBarsProperty);
         set => SetValue(UseModernScrollBarsProperty, value);
      }
      #endregion DP: UseModernScrollBars
      #endregion Dependency Properties

      #region Dependency Callbacks
      private static void OnWindowCornerPreferenceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is UrbanWindow window && e.NewValue is WindowCornerPreference newPref)
         {
            window._chrome?.SetCornerPreference(newPref);
            window.UpdateWindowBorderVisual();
         }
      }

      private static bool IsValidBackdrop(object value)
      {
         return value is WindowBackdropType type && Enum.IsDefined(typeof(WindowBackdropType), type);
      }

      private static void OnBackdropChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is UrbanWindow window && window._chrome != null)
         {
            window.ApplyBackdrop();
         }
      }

      private static bool IsValidBackdropTintOpacity(object value)
      {
         return value is double opacity && !double.IsInfinity(opacity);
      }

      private static object CoerceBackdropTintOpacity(DependencyObject d, object baseValue)
      {
         double opacity = (double)baseValue;
         if (double.IsNaN(opacity))
         {
            return opacity;
         }
         return Math.Min(1.0, Math.Max(0.0, opacity));
      }

      private static void OnBackdropTintOpacityChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is UrbanWindow window)
         {
            window.UpdateTint();
         }
      }

      private static void OnBackdropTintChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is UrbanWindow window)
         {
            window.UpdateTint();
         }
      }

      private static void OnUseModernScrollBarsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         if (d is UrbanWindow window && window.IsInitialized)
         {
            window.UpdateScrollBarStyles();
         }
      }
      #endregion Dependency Callbacks

      #region Initializations
      private bool mRestoreIfMove = false;
      internal Button minimizeButton, maximizeButton, restoreButton, closeButton;
      private ResizeGrip windowResizeGrip;
      private Grid dragGrid;
      private ClipBorder MainGridContainer;
      private System.Windows.Controls.Image windowIcon;
      private TextBlock windowTitle;
      private bool _templateApplied = false;
      private bool _internalTreatAsGrip = false;
      private NativeWindowInterop nativeWindowInterop;
      private WindowChromeHelper _chrome;
      private bool _defaultIconLoaded;
      private bool _frameExtensionFailed;
      private bool _backdropRefreshPending;
      private BackdropMechanism _backdropMechanism = BackdropMechanism.None;
      private double _autoTintOpacity = 1.0;
      private Color? _originalCompositionColor;
      private BackdropStep _activeStep;
      private bool _inSizeMove;
      private bool _clientAlphaEnabled;
      #endregion Initializations

      static UrbanWindow()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(UrbanWindow), new FrameworkPropertyMetadata(typeof(UrbanWindow)));
      }

      public UrbanWindow()
      {
         #region Setups
         this.SetResourceReference(StyleProperty, typeof(UrbanWindow));
         #endregion Setups
         #region On Loaded Setups
         this.Loaded += delegate
         {
            LoadDefaultIcon();
         };
         #endregion On Loaded Setups
         this.Closed += delegate
         {
            if (nativeWindowInterop != null)
            {
               nativeWindowInterop.Dispose();
               nativeWindowInterop = null;
            }
            UnsubscribeFromThemeChanges();
            _chrome = null;
            _inSizeMove = false;
            _clientAlphaEnabled = false;
            ResetWindowFrame();
         };
      }

      /// <summary>Gets the per-window chrome helper. Null before the handle exists and after the window closed.</summary>
      internal WindowChromeHelper ChromeHelper => _chrome;
      /// <summary>The native composition calls used by this window. Tests replace it before the handle exists.</summary>
      internal IDwmApi DwmApi { get; set; } = NativeDwmApi.Instance;
      /// <summary>Reads the backdrop environment for this window. Tests replace it before the handle exists.</summary>
      internal Func<System.Windows.Window, BackdropEnvironment> EnvironmentReader { get; set; } = BackdropEnvironment.Capture;
      /// <summary>Gets the message hook owner. Null before the handle exists and after the window closed.</summary>
      internal NativeWindowInterop NativeInterop => nativeWindowInterop;
      internal ContentDialogHost DialogHost => GetTemplateChild("PART_DialogHost") as ContentDialogHost;

      #region Default Icon
      private void LoadDefaultIcon()
      {
         if (_defaultIconLoaded)
         {
            return;
         }
         _defaultIconLoaded = true;
         if (this.Icon != null)
         {
            return;
         }
         // The vector mark is drawn at the monitor's DPI in the title bar, so it stays sharp at every scale.
         this.Icon = DefaultWindowIcon.Image;
      }
      #endregion Default Icon

      #region Window Lifetime
      protected override void OnSourceInitialized(EventArgs e)
      {
         EnforceWindowAttributes();
         ApplyTemplate();
         nativeWindowInterop = new NativeWindowInterop(this);
         IntPtr hwnd = nativeWindowInterop.Hwnd;
         WindowChromeHelper.InitializeWindowChrome(this);
         _chrome = new WindowChromeHelper(hwnd, DwmApi);
         int hr = ScreenHelper.ExtendFrameIntoClientArea(hwnd, this, DwmApi);
         if (hr != 0)
         {
            _frameExtensionFailed = true;
            UrbanTrace.WarnOnce(this, "Window.ExtendFrame", "DwmExtendFrameIntoClientArea failed with HRESULT 0x" + hr.ToString("X8") + "; the backdrop is disabled for this window.");
         }
         _chrome.SetCornerPreference(CornerPreference);
         ApplyBackdrop();
         UpdateScrollBarStyles();
         nativeWindowInterop.AddContextMenuHook(minimizeButton, maximizeButton, restoreButton, closeButton);
         base.OnSourceInitialized(e);
      }

      protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
      {
         base.OnPropertyChanged(e);
         if (e.Property == BackgroundProperty)
         {
            UpdateTint();
            ApplyFrameColors();
            UpdateTitleBarColors();
         }
      }

      protected override void OnStateChanged(EventArgs e)
      {
         base.OnStateChanged(e);
         SetWindowButtonsStateVisibility();
         UpdateMaximizedPadding();
         UpdateWindowBorderVisual();
      }

      protected override void OnDpiChanged(DpiScale oldDpi, DpiScale newDpi)
      {
         base.OnDpiChanged(oldDpi, newDpi);
         UpdateMaximizedPadding();
      }
      #endregion Window Lifetime

      #region On Apply Template
      public override void OnApplyTemplate()
      {
         DetachTemplateParts();
         DetachTitleBarParts();
         base.OnApplyTemplate();
         if (DependencyPropertyHelper.GetValueSource(this, BorderBrushProperty).BaseValueSource == BaseValueSource.Default)
         {
            BorderBrush = Brushes.Transparent;
         }
         windowResizeGrip = GetTemplateChild("PART_WindowResizeGrip") as ResizeGrip;
         if (windowResizeGrip != null)
            windowResizeGrip.Visibility = _internalTreatAsGrip ? Visibility.Visible : Visibility.Collapsed;
         minimizeButton = GetTemplateChild("PART_minimizeButton") as Button;
         if (minimizeButton != null)
            minimizeButton.Click += MinimizeButton_Click;
         maximizeButton = GetTemplateChild("PART_maximizeButton") as Button;
         if (maximizeButton != null)
            maximizeButton.Click += MaximizeAndRestoreButton_Click;
         restoreButton = GetTemplateChild("PART_restoreButton") as Button;
         if (restoreButton != null)
            restoreButton.Click += MaximizeAndRestoreButton_Click;
         closeButton = GetTemplateChild("PART_closeButton") as Button;
         if (closeButton != null)
            closeButton.Click += CloseButton_Click;
         dragGrid = GetTemplateChild("PART_dragGrid") as Grid;
         if (dragGrid != null)
         {
            dragGrid.MouseLeftButtonDown += Grid_MouseLeftButtonDown;
            dragGrid.MouseLeftButtonUp += Grid_MouseLeftButtonUp;
            dragGrid.MouseRightButtonUp += Grid_MouseRightButtonUp;
            dragGrid.MouseMove += Grid_MouseMove;
         }
         MainGridContainer = GetTemplateChild("PART_MainGridContainer") as ClipBorder;
         windowIcon = GetTemplateChild("PART_windowIcon") as System.Windows.Controls.Image;
         windowTitle = GetTemplateChild("PART_windowTitle") as TextBlock;
         AttachTitleBarParts();
         UpdateTitleBarMetrics();
         UpdateWindowBorderVisual();
         _templateApplied = true;
         SetWindowButtonsStateVisibility();
         AddPressedAndHoveredFunctions();
         ApplyThemeCaptionColors();
         _chrome?.SetDarkMode(ThemeManager.IsActualModeDark);
         UpdateTitleBarColors();
         SubscribeToThemeChanges();
      }

      private void DetachTemplateParts()
      {
         if (minimizeButton != null)
            minimizeButton.Click -= MinimizeButton_Click;
         if (maximizeButton != null)
            maximizeButton.Click -= MaximizeAndRestoreButton_Click;
         if (restoreButton != null)
            restoreButton.Click -= MaximizeAndRestoreButton_Click;
         if (closeButton != null)
            closeButton.Click -= CloseButton_Click;
         if (dragGrid != null)
         {
            dragGrid.MouseLeftButtonDown -= Grid_MouseLeftButtonDown;
            dragGrid.MouseLeftButtonUp -= Grid_MouseLeftButtonUp;
            dragGrid.MouseRightButtonUp -= Grid_MouseRightButtonUp;
            dragGrid.MouseMove -= Grid_MouseMove;
         }
      }
      #endregion On Apply Template

      #region On Initialized
      protected override void OnInitialized(EventArgs e)
      {
         base.OnInitialized(e);
         UpdateScrollBarStyles();
      }
      #endregion On Initialized

      #region Scroll Bar Styles
      private const string ScrollViewerStyleKey = "UrbanUI.Style.ScrollViewer";
      private const string ScrollBarStyleKey = "UrbanUI.Style.ScrollBar";
      private ResourceDictionary _scrollBarStyles;

      /// <summary>Gets the dictionary with the implicit scroll bar styles while it is merged into the window resources.</summary>
      internal ResourceDictionary ScrollBarStyles => _scrollBarStyles != null && Resources.MergedDictionaries.Contains(_scrollBarStyles) ? _scrollBarStyles : null;

      // Runs after XAML has set the window's own Resources, so the styles are merged into the dictionary the window ends up with.
      private void UpdateScrollBarStyles()
      {
         if (!UseModernScrollBars)
         {
            if (_scrollBarStyles != null)
            {
               Resources.MergedDictionaries.Remove(_scrollBarStyles);
            }
            return;
         }
         if (_scrollBarStyles == null)
         {
            if (!(TryFindResource(ScrollViewerStyleKey) is Style viewer) || !(TryFindResource(ScrollBarStyleKey) is Style bar))
            {
               UrbanTrace.Verbose("Window", "The UrbanUI scroll bar styles were not found; merge a ControlsDictionary into the application resources.");
               return;
            }
            _scrollBarStyles = new ResourceDictionary();
            _scrollBarStyles[typeof(System.Windows.Controls.ScrollViewer)] = new Style(typeof(System.Windows.Controls.ScrollViewer), viewer);
            _scrollBarStyles[typeof(ScrollBar)] = new Style(typeof(ScrollBar), bar);
         }
         if (!Resources.MergedDictionaries.Contains(_scrollBarStyles))
         {
            Resources.MergedDictionaries.Add(_scrollBarStyles);
         }
      }
      #endregion Scroll Bar Styles

      #region Window Attribute Forcing
      private void EnforceWindowAttributes()
      {
         if (this.ResizeMode == ResizeMode.CanResizeWithGrip) //to avoid my control template to not work
         {
            _internalTreatAsGrip = true;
            this.ResizeMode = ResizeMode.CanResize; // force template to be used
         }
      }
      #endregion Window Attribute Forcing

      #region Manual Hover and Pressed Triggering
      /// <summary>
      /// Enables manual hover and pressed state handling for caption buttons. WPF's IsMouseOver triggers
      /// don't work for caption buttons because Win32 intercepts the mouse events for non-client area handling.
      /// NativeWindowInterop raises Mouse.MouseEnterEvent on the buttons, and this mode makes Button respond
      /// to those events by updating its background from local Resources.
      /// </summary>
      private void AddPressedAndHoveredFunctions()
      {
         minimizeButton?.EnableCaptionButtonMode();
         maximizeButton?.EnableCaptionButtonMode();
         restoreButton?.EnableCaptionButtonMode();
         closeButton?.EnableCaptionButtonMode();
      }
      #endregion Manual Hover and Pressed Triggering

      #region Backdrop
      private void ApplyBackdrop()
      {
         if (_chrome == null || _chrome.Hwnd == IntPtr.Zero)
         {
            return;
         }
         IntPtr hwnd = _chrome.Hwnd;
         BackdropPlan plan;
         if (_frameExtensionFailed)
         {
            plan = new BackdropPlan(null, "FrameExtensionFailed");
         }
         else
         {
            BackdropEnvironment env = EnvironmentReader(this);
            plan = BackdropResolver.Resolve(Backdrop, env);
         }
         if (plan.FallbackReason != null)
         {
            UrbanTrace.Info("Backdrop", "Requested " + Backdrop + " is not fully available: " + plan.FallbackReason + ".");
         }
         BackdropMechanism previous = _backdropMechanism;
         if (previous == BackdropMechanism.AccentBlur && (plan.Steps.Count == 0 || plan.Steps[0].Mechanism != BackdropMechanism.AccentBlur))
         {
            // Leaving the accent materials: drop the accent state, the blur-behind opt-in and the glass frame before the new material is set.
            BackdropApplier.Release(hwnd, previous, DwmApi);
            UpdateClientTransparency(hwnd, BackdropMechanism.None);
            previous = BackdropMechanism.None;
         }
         BackdropResult result = BackdropApplier.Apply(hwnd, plan, previous, DwmApi, this);
         _backdropMechanism = result.Mechanism;
         _activeStep = result.Step;
         if (_inSizeMove)
         {
            BackdropApplier.ApplyMotionState(hwnd, _activeStep, true, DwmApi, this);
         }
         UpdateClientTransparency(hwnd, result.Mechanism);
         HwndSource source = HwndSource.FromHwnd(hwnd);
         if (source?.CompositionTarget != null)
         {
            if (result.Actual != WindowBackdropType.None)
            {
               if (_originalCompositionColor == null)
               {
                  _originalCompositionColor = source.CompositionTarget.BackgroundColor;
               }
               source.CompositionTarget.BackgroundColor = Colors.Transparent;
            }
            else if (_originalCompositionColor != null)
            {
               source.CompositionTarget.BackgroundColor = _originalCompositionColor.Value;
               _originalCompositionColor = null;
            }
         }
         _autoTintOpacity = result.AutoTintOpacity;
         SetValue(ActualBackdropPropertyKey, result.Actual);
         SetValue(IsBackdropActivePropertyKey, result.Actual != WindowBackdropType.None);
         UpdateTint();
         ApplyFrameColors();
         ApplyWindowFrame(true);
         UpdateTitleBarColors();
         _chrome.SetDarkMode(ThemeManager.IsActualModeDark);
      }

      /// <summary>
      /// Lets the accent materials show through the window. Windows draws them behind the window, but the window frame is
      /// opaque on Windows 10 and 11, so for them the frame shrinks to a 1 px strip at the bottom edge and DWM is asked to
      /// use the alpha of the window's own pixels. The system materials are drawn as the frame, so they keep it over the
      /// whole window. The opt-in is sent again on every accent update, so it comes back after DWM restarts.
      /// </summary>
      private void UpdateClientTransparency(IntPtr hwnd, BackdropMechanism mechanism)
      {
         bool accent = mechanism == BackdropMechanism.AccentBlur;
         WindowChromeHelper.SetGlassFrameThickness(this, accent ? WindowChromeHelper.AccentGlassFrame : WindowChromeHelper.SheetGlassFrame);
         if (!accent && !_clientAlphaEnabled)
         {
            return;
         }
         int hr = DwmApi.EnableBlurBehind(hwnd, accent);
         if (hr != 0)
         {
            UrbanTrace.WarnOnce(this, "Backdrop.ClientAlpha." + accent, "DwmEnableBlurBehindWindow failed with HRESULT 0x" + hr.ToString("X8") + "; the material may not show through the window.");
            return;
         }
         _clientAlphaEnabled = accent;
      }

      /// <summary>
      /// Called when the Win32 move or size loop starts or ends. Swaps an acrylic blur for the lighter blur while the window moves.
      /// </summary>
      internal void OnSizeMoveChanged(bool moving)
      {
         if (_inSizeMove == moving)
         {
            return;
         }
         _inSizeMove = moving;
         if (_chrome == null)
         {
            return;
         }
         BackdropApplier.ApplyMotionState(_chrome.Hwnd, _activeStep, moving, DwmApi, this);
      }

      private void UpdateTint()
      {
         double tint;
         if (ActualBackdrop == WindowBackdropType.None)
         {
            tint = 1.0;
         }
         else
         {
            double requested = BackdropTintOpacity;
            if (double.IsNaN(requested))
            {
               // Auto tint: use higher opacity in Light mode so text remains readable
               tint = _autoTintOpacity;
               if (!ThemeManager.IsActualModeDark && tint < 0.85 && _backdropMechanism == BackdropMechanism.AccentBlur)
               {
                  tint = 0.85;
               }
            }
            else
            {
               tint = requested;
            }
         }
         SetValue(ActualBackdropTintOpacityPropertyKey, tint);
         Brush backdropTint = BackdropTint;
         Brush actual = IsBackdropActive && backdropTint != null ? backdropTint : Background;
         if (IsBackdropActive && BackdropTintEnd != null && BrushColor.TryGetColor(actual, out Color startColor) && BrushColor.TryGetColor(BackdropTintEnd, out Color endColor))
         {
            startColor.A = (byte)(startColor.A * 0.6);
            var gradient = new LinearGradientBrush(startColor, endColor, new Point(0, 0), new Point(1, 1));
            gradient.Freeze();
            actual = gradient;
         }
         SetValue(ActualBackdropTintPropertyKey, actual);
      }

      private void ApplyFrameColors()
      {
         if (_chrome == null)
         {
            return;
         }
         if (IsBackdropActive)
         {
            _chrome.SetCaptionColor(null);
         }
         else if (BrushColor.TryGetColor(Background, out Color color))
         {
            _chrome.SetCaptionColor(color);
         }
      }

      /// <summary>Re-evaluates the backdrop once on the next background dispatch. Repeated calls before then are coalesced.</summary>
      internal void QueueBackdropRefresh()
      {
         if (_backdropRefreshPending || _chrome == null)
         {
            return;
         }
         _backdropRefreshPending = true;
         Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
         {
            _backdropRefreshPending = false;
            if (_chrome != null)
            {
               ApplyBackdrop();
            }
         }));
      }
      #endregion Backdrop

      #region Themeing
      private bool _themeSubscribed;

      /// <summary>
      /// Colors the title and the caption buttons from the UrbanUI tokens, so they follow <see cref="ThemeManager"/> changes without
      /// further calls. The close button uses a special style with red hover colors.
      /// </summary>
      private void ApplyThemeCaptionColors()
      {
         // Set up hover/pressed brushes from theme tokens for the manual hover handling
         var hoverBrush = TryFindResource(UrbanResourceKeys.ControlSubtleHoverBrush) as Brush;
         var pressedBrush = TryFindResource(UrbanResourceKeys.ControlSubtlePressedBrush) as Brush;
         var closeHoverBrush = TryFindResource(UrbanResourceKeys.CaptionCloseHoverBrush) as Brush;
         var closePressedBrush = closeHoverBrush; // Close uses same color for hover and pressed
         var closeIconBrush = TryFindResource(UrbanResourceKeys.CaptionCloseForegroundBrush) as Brush;

         foreach (Button winButton in new[] { minimizeButton, maximizeButton, restoreButton })
         {
            if (winButton == null)
            {
               continue;
            }
            // Clear any locally set colors so the style's setters take effect
            winButton.ClearValue(Button.BackgroundProperty);
            winButton.ClearValue(Button.IconColorProperty);
            // Set hover/pressed brushes for manual caption button handling
            if (hoverBrush != null)
               winButton.Resources[UrbanResourceKeys.ControlSubtleHoverBrush] = hoverBrush;
            if (pressedBrush != null)
               winButton.Resources[UrbanResourceKeys.ControlSubtlePressedBrush] = pressedBrush;
            winButton.SetResourceReference(FrameworkElement.StyleProperty, "UrbanUI.Style.CaptionButton");
            // Refresh visual state to pick up the new theme colors
            winButton.RefreshCaptionButtonVisuals();
         }
         if (closeButton != null)
         {
            closeButton.ClearValue(Button.BackgroundProperty);
            closeButton.ClearValue(Button.IconColorProperty);
            // Close button uses red hover colors and white icon
            if (closeHoverBrush != null)
               closeButton.Resources[UrbanResourceKeys.ControlSubtleHoverBrush] = closeHoverBrush;
            if (closePressedBrush != null)
               closeButton.Resources[UrbanResourceKeys.ControlSubtlePressedBrush] = closePressedBrush;
            if (closeIconBrush != null)
               closeButton.Resources[UrbanResourceKeys.CaptionCloseForegroundBrush] = closeIconBrush;
            closeButton.SetResourceReference(FrameworkElement.StyleProperty, "UrbanUI.Style.CaptionCloseButton");
            // Refresh visual state to pick up the new theme colors
            closeButton.RefreshCaptionButtonVisuals();
         }
         if (windowTitle != null)
         {
            windowTitle.SetResourceReference(TextBlock.ForegroundProperty, UrbanResourceKeys.TextPrimaryBrush);
         }
      }

      private void SubscribeToThemeChanges()
      {
         if (!_themeSubscribed)
         {
            _themeSubscribed = true;
            ThemeManager.ThemeChanged += OnThemeManagerChanged;
         }
      }

      private void UnsubscribeFromThemeChanges()
      {
         if (_themeSubscribed)
         {
            _themeSubscribed = false;
            ThemeManager.ThemeChanged -= OnThemeManagerChanged;
         }
      }

      private void OnThemeManagerChanged(object sender, ThemeChangedEventArgs e)
      {
         _chrome?.SetDarkMode(ThemeManager.IsActualModeDark);
         ApplyThemeCaptionColors();
         UpdateTitleBarColors();
         UpdateTint();
      }
      #endregion Themeing

      #region Window Styling Functions
      private void MinimizeButton_Click(object sender, RoutedEventArgs e)
      {
         WindowState = WindowState.Minimized;
      }

      private void MaximizeAndRestoreButton_Click(object sender, RoutedEventArgs e)
      {
         SwitchWindowState();
      }

      private void CloseButton_Click(object sender, RoutedEventArgs e)
      {
         Close();
      }

      private void Grid_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
      {
         if (nativeWindowInterop != null && InteropMethods.GetCursorPos(out POINT cursor))
         {
            nativeWindowInterop.ShowSystemMenu(cursor);
         }
         e.Handled = true;
      }

      private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
      {
         if(this.WindowStyle != WindowStyle.None)
         {
            if (e.ClickCount == 2)
            {
               if (ResizeMode == ResizeMode.CanResize || ResizeMode == ResizeMode.CanResizeWithGrip)
               {
                  SwitchWindowState();
               }
               return;
            }
            else if (WindowState == WindowState.Maximized)
            {
               mRestoreIfMove = true;
               return;
            }
            DragMove();
         }
      }

      private void Grid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
      {
         mRestoreIfMove = false;
      }

      private void Grid_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
      {
         if (!mRestoreIfMove || this.WindowStyle == WindowStyle.None)
         {
            return;
         }
         if (e.LeftButton != MouseButtonState.Pressed)
         {
            mRestoreIfMove = false;
            return;
         }
         mRestoreIfMove = false;
         Point cursorInWindow = e.GetPosition(this);
         double maximizedWidth = ActualWidth;
         DpiScale dpi = VisualTreeHelper.GetDpi(this);
         if (!InteropMethods.GetCursorPos(out POINT cursor))
         {
            return;
         }
         if (this.WindowState != WindowState.Normal)
            this.WindowState = WindowState.Normal;
         POINT target = WindowGeometry.ComputeRestorePosition(cursor, cursorInWindow, maximizedWidth, RestoreBounds.Size, dpi);
         IntPtr hwnd = new WindowInteropHelper(this).Handle;
         if (hwnd != IntPtr.Zero)
         {
            InteropMethods.SetWindowPos(hwnd, IntPtr.Zero, target.X, target.Y, 0, 0, InteropValues.SWP_NOSIZE | InteropValues.SWP_NOZORDER | InteropValues.SWP_NOACTIVATE);
         }
         DragMove();
      }

      private void SwitchWindowState()
      {
         this.WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
      }

      private void SetWindowButtonsStateVisibility()
      {
         var isNoneStyle = this.WindowStyle == WindowStyle.None;
         var isToolWindow = this.WindowStyle == WindowStyle.ToolWindow;
         if (minimizeButton != null && maximizeButton != null && restoreButton != null && closeButton != null)
         {
            var canMinimize = this.ResizeMode != ResizeMode.NoResize;
            var canResize = this.ResizeMode == ResizeMode.CanResize || this.ResizeMode == ResizeMode.CanResizeWithGrip;
            minimizeButton.Visibility = canMinimize && !isNoneStyle && !isToolWindow ? Visibility.Visible : Visibility.Collapsed;
            maximizeButton.Visibility = canResize && this.WindowState != WindowState.Maximized && !isNoneStyle && !isToolWindow ? Visibility.Visible : Visibility.Collapsed;
            restoreButton.Visibility = canResize && this.WindowState == WindowState.Maximized && !isNoneStyle && !isToolWindow ? Visibility.Visible : Visibility.Collapsed;
            closeButton.Visibility = !isNoneStyle ? Visibility.Visible : Visibility.Collapsed;
         }
         if (MainGridContainer != null && windowResizeGrip != null && this._internalTreatAsGrip)
         {
            windowResizeGrip.Visibility = (this.WindowState == WindowState.Maximized) ? Visibility.Collapsed : Visibility.Visible;
         }
      }

      /// <summary>
      /// Pads the content by the amount the maximized window extends beyond the monitor work area, so content is never clipped.
      /// </summary>
      internal void UpdateMaximizedPadding()
      {
         if (MainGridContainer == null)
         {
            return;
         }
         Thickness padding = new Thickness(0);
         bool hasBorder = this.WindowStyle == WindowStyle.SingleBorderWindow || this.WindowStyle == WindowStyle.ThreeDBorderWindow;
         IntPtr hwnd = new WindowInteropHelper(this).Handle;
         if (this.WindowState == WindowState.Maximized && hasBorder && hwnd != IntPtr.Zero && InteropMethods.GetWindowRect(hwnd, out RECT windowRect))
         {
            IntPtr monitor = InteropMethods.MonitorFromWindow(hwnd, InteropValues.MONITOR_DEFAULTTONEAREST);
            var info = new MONITORINFO();
            info.cbSize = System.Runtime.InteropServices.Marshal.SizeOf(typeof(MONITORINFO));
            if (monitor != IntPtr.Zero && InteropMethods.GetMonitorInfo(monitor, ref info))
            {
               padding = WindowGeometry.ComputeMaximizedPadding(windowRect, info.rcWork, VisualTreeHelper.GetDpi(this));
            }
         }
         MainGridContainer.Padding = padding;
      }
      #endregion Window Styling Functions
   }
}
