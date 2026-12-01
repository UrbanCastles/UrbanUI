using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Controls
{
   [TemplatePart(Name = "PART_mainBorder", Type = typeof(Border))]
   [TemplatePart(Name = "PART_contentHost", Type = typeof(ContentPresenter))]
   [TemplatePart(Name = "PART_iconControl", Type = typeof(PathIconer))]
   public partial class Button : System.Windows.Controls.Button
   {
      #region Dependency Properties

      #region DP: CornerRadius
      public CornerRadius CornerRadius
      {
         get { return (CornerRadius)GetValue(CornerRadiusProperty); }
         set { SetValue(CornerRadiusProperty, value); }
      }

      public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(Button), new PropertyMetadata(new CornerRadius(0)));
      #endregion DP: CornerRadius

      #region DP: ButtonAppearance
      public ButtonAppearance? ButtonAppearance
      {
         get { return (ButtonAppearance)GetValue(ButtonAppearanceProperty); }
         set { SetValue(ButtonAppearanceProperty, value); }
      }
      public static readonly DependencyProperty ButtonAppearanceProperty = DependencyProperty.Register(nameof(ButtonAppearance), typeof(ButtonAppearance?), typeof(Button), new PropertyMetadata(null));
      #endregion DP: ButtonAppearance

      #region DP: TextStyle
      public TextDecorationCollection TextStyle
      {
         get { return (TextDecorationCollection)GetValue(TextStyleProperty); }
         set { SetValue(TextStyleProperty, value); }
      }
      public static readonly DependencyProperty TextStyleProperty = DependencyProperty.Register(nameof(TextStyle), typeof(TextDecorationCollection), typeof(Button), new PropertyMetadata(null));
      #endregion DP: TextStyle

      #region DP: IconPath
      public Geometry IconPath
      {
         get { return (Geometry)GetValue(IconPathProperty); }
         set { SetValue(IconPathProperty, value); }
      }
      public static readonly DependencyProperty IconPathProperty = DependencyProperty.Register(nameof(IconPath), typeof(Geometry), typeof(Button), new PropertyMetadata(null));
      #endregion DP: IconPath

      #region DP: IconMargin
      public Thickness IconMargin
      {
         get { return (Thickness)GetValue(IconMarginProperty); }
         set { SetValue(IconMarginProperty, value); }
      }
      public static readonly DependencyProperty IconMarginProperty = DependencyProperty.Register(nameof(IconMargin), typeof(Thickness), typeof(Button), new PropertyMetadata(new Thickness(0)));
      #endregion DP: IconMargin

      #region DP: PressedIconPath
      public Geometry PressedIconPath
      {
         get { return (Geometry)GetValue(PressedIconPathProperty); }
         set { SetValue(PressedIconPathProperty, value); }
      }
      public static readonly DependencyProperty PressedIconPathProperty = DependencyProperty.Register(nameof(PressedIconPath), typeof(Geometry), typeof(Button), new PropertyMetadata(null));
      #endregion DP: PressedIconPath

      #region DP: IconColor
      public Brush IconColor
      {
         get { return (Brush)GetValue(IconColorProperty); }
         set { SetValue(IconColorProperty, value); }
      }
      public static readonly DependencyProperty IconColorProperty = DependencyProperty.Register(nameof(IconColor), typeof(Brush), typeof(Button), new PropertyMetadata(null));
      #endregion DP: IconColor

      #region DP: PathIconWidth
      public double PathIconWidth
      {
         get { return (double)GetValue(PathIconWidthProperty); }
         set { SetValue(PathIconWidthProperty, value); }
      }
      public static readonly DependencyProperty PathIconWidthProperty = DependencyProperty.Register(nameof(PathIconWidth), typeof(double), typeof(Button), new PropertyMetadata(12.0));
      #endregion DP: PathIconWidth

      #region DP: PathIconHeight
      public double PathIconHeight
      {
         get { return (double)GetValue(PathIconHeightProperty); }
         set { SetValue(PathIconHeightProperty, value); }
      }
      public static readonly DependencyProperty PathIconHeightProperty = DependencyProperty.Register(nameof(PathIconHeight), typeof(double), typeof(Button), new PropertyMetadata(12.0));
      #endregion DP: PathIconHeight

      #endregion Dependency Properties

      private Border _mainBorder;
      private PathIconer _iconControl;
      private bool _captionButtonMode;
      private bool _isHovered;
      private bool _isPressed;

      static Button()
      {
         //DefaultStyleKeyProperty.OverrideMetadata(typeof(FlatButton), new FrameworkPropertyMetadata(typeof(FlatButton)));
      }

      #region On Apply Template
      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         _mainBorder = GetTemplateChild("PART_mainBorder") as Border;
         _iconControl = GetTemplateChild("PART_iconControl") as PathIconer;
      }
      #endregion On Apply Template

      #region Caption Button Manual Hover
      /// <summary>
      /// Enables manual hover and pressed state handling for caption buttons. When enabled, the button
      /// updates its background from local Resources when mouse events are raised by NativeWindowInterop.
      /// Call this after setting the hover/pressed brushes in button.Resources.
      /// </summary>
      internal void EnableCaptionButtonMode()
      {
         if (_captionButtonMode)
            return;
         _captionButtonMode = true;
         MouseEnter += CaptionButton_MouseEnter;
         MouseLeave += CaptionButton_MouseLeave;
         PreviewMouseLeftButtonDown += CaptionButton_MouseDown;
         PreviewMouseLeftButtonUp += CaptionButton_MouseUp;
      }

      /// <summary>
      /// Disables manual hover handling and restores normal trigger-based behavior.
      /// </summary>
      internal void DisableCaptionButtonMode()
      {
         if (!_captionButtonMode)
            return;
         _captionButtonMode = false;
         MouseEnter -= CaptionButton_MouseEnter;
         MouseLeave -= CaptionButton_MouseLeave;
         PreviewMouseLeftButtonDown -= CaptionButton_MouseDown;
         PreviewMouseLeftButtonUp -= CaptionButton_MouseUp;
         _isHovered = false;
         _isPressed = false;
         UpdateCaptionButtonBackground();
      }

      private void CaptionButton_MouseEnter(object sender, MouseEventArgs e)
      {
         _isHovered = true;
         UpdateCaptionButtonBackground();
      }

      private void CaptionButton_MouseLeave(object sender, MouseEventArgs e)
      {
         _isHovered = false;
         _isPressed = false;
         UpdateCaptionButtonBackground();
      }

      private void CaptionButton_MouseDown(object sender, MouseButtonEventArgs e)
      {
         _isPressed = true;
         UpdateCaptionButtonBackground();
      }

      private void CaptionButton_MouseUp(object sender, MouseButtonEventArgs e)
      {
         _isPressed = false;
         UpdateCaptionButtonBackground();
      }

      private void UpdateCaptionButtonBackground()
      {
         if (_mainBorder == null)
            return;

         // Check if this button has a close icon brush set in its own Resources (only close button has this)
         bool isCloseButton = Resources.Contains(UrbanResourceKeys.CaptionCloseForegroundBrush);
         Brush closeIconBrush = isCloseButton ? Resources[UrbanResourceKeys.CaptionCloseForegroundBrush] as Brush : null;

         if (_isPressed)
         {
            var pressedBrush = TryFindResource(UrbanResourceKeys.ControlSubtlePressedBrush) as Brush;
            _mainBorder.Background = pressedBrush ?? Background;
            // Update icon for pressed state only for close button
            if (closeIconBrush != null && _iconControl != null)
               _iconControl.Fill = closeIconBrush;
         }
         else if (_isHovered)
         {
            var hoverBrush = TryFindResource(UrbanResourceKeys.ControlSubtleHoverBrush) as Brush;
            _mainBorder.Background = hoverBrush ?? Background;
            // Update icon for hover state only for close button
            if (closeIconBrush != null && _iconControl != null)
               _iconControl.Fill = closeIconBrush;
         }
         else
         {
            _mainBorder.Background = Background;
            // Restore original icon color
            if (_iconControl != null)
               _iconControl.Fill = IconColor;
         }
      }

      /// <summary>
      /// Refreshes the caption button's visual state from its current Resources. Called when the
      /// UrbanWindow updates the hover/pressed brushes.
      /// </summary>
      internal void RefreshCaptionButtonVisuals()
      {
         if (_captionButtonMode)
         {
            UpdateCaptionButtonBackground();
         }
      }
      #endregion Caption Button Manual Hover
   }
}
