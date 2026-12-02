using UrbanUI.WPF.Themes;
using UrbanUI.WPF.Tools;
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace UrbanUI.WPF.Controls
{
   /// <summary>
   /// A single icon-and-text button for a side bar.
   /// </summary>
   /// <remarks>
   /// Deprecated since 0.12. Use NavigationView instead. This control will be removed in 1.0.
   /// See migration-0.12.md.
   /// </remarks>
   [System.Obsolete("SideBarMenuItem is deprecated and will be removed in 1.0. Use NavigationView instead.")]
   public partial class SideBarMenuItem : UserControl
   {
      #region Custom Properties
      private bool IsMouseEntered { get; set; } = false;
      public bool IsSubMenuItem { get; set; } = false;
      public bool IsActiveFocusableMenu { get; set; } = true;
      public bool MenuTriggerFocusAlreadyAdded { get; set; } = false;
      public bool IsToggling { get; set; } = false;
      public bool DisableClickEvents { get; set; } = false;
      #endregion Custom Properties 

      #region Dependency Properties

      #region DP: ShowMarker
      public bool ShowMarker
      {
         get { return (bool)GetValue(ShowMarkerProperty); }
         set { SetValue(ShowMarkerProperty, value); }
      }

      // Using a DependencyProperty as the backing store for IsActiveSelected.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty ShowMarkerProperty =
          DependencyProperty.Register("ShowMarker", typeof(bool), typeof(SideBarMenuItem), new PropertyMetadata(true, new PropertyChangedCallback((d, t) =>
          {
             var sidebarMenuTtem = (SideBarMenuItem)d;
             sidebarMenuTtem.selectionMarkerBorder.Visibility = sidebarMenuTtem.ShowMarker ? Visibility.Visible : Visibility.Collapsed;
          })));
      #endregion DP: ShowMarker

      #region DP: IsActiveSelected
      public bool IsActiveSelected
      {
         get { return (bool)GetValue(IsActiveSelectedProperty); }
         set { SetValue(IsActiveSelectedProperty, value); }
      }

      // Using a DependencyProperty as the backing store for IsActiveSelected.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty IsActiveSelectedProperty =
          DependencyProperty.Register("IsActiveSelected", typeof(bool), typeof(SideBarMenuItem), new PropertyMetadata(false, new PropertyChangedCallback((d, t) =>
          {
             var sidebarMenuTtem = (SideBarMenuItem)d;

             if(sidebarMenuTtem.ShowMarker)
             {
                if (sidebarMenuTtem.IsActiveSelected)
                   sidebarMenuTtem.selectionMarkerBorder.ToggleOn();
                else
                   sidebarMenuTtem.selectionMarkerBorder.ToggleOff();
             }

             sidebarMenuTtem.UpdateVisualState();
             sidebarMenuTtem.RaiseCustomEvent();
          })));
      #endregion DP: IsActiveSelected

      #region DP: FocusMarkerColor
      public Brush FocusMarkerColor
      {
         get { return (Brush)GetValue(FocusMarkerColorProperty); }
         set { SetValue(FocusMarkerColorProperty, value); }
      }

      // Using a DependencyProperty as the backing store for FocusMarkerColor.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty FocusMarkerColorProperty =
          DependencyProperty.Register("FocusMarkerColor", typeof(Brush), typeof(SideBarMenuItem), new PropertyMetadata(null));
      #endregion DP: FocusMarkerColor

      #region DP: FocusMarkerCornerRadius
      public CornerRadius FocusMarkerCornerRadius
      {
         get { return (CornerRadius)GetValue(FocusMarkerCornerRadiusProperty); }
         set { SetValue(FocusMarkerCornerRadiusProperty, value); }
      }

      // Using a DependencyProperty as the backing store for FocusMarkerCornerRadius.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty FocusMarkerCornerRadiusProperty =
          DependencyProperty.Register("FocusMarkerCornerRadius", typeof(CornerRadius), typeof(SideBarMenuItem), new PropertyMetadata(new CornerRadius(4)));



      [Obsolete("Use FocusMarkerCornerRadiusProperty.")]
      public static readonly DependencyProperty FocusMarkerCorderRadiusProperty = FocusMarkerCornerRadiusProperty;

      [Obsolete("Use FocusMarkerCornerRadius.")]
      [EditorBrowsable(EditorBrowsableState.Never)]
      public CornerRadius FocusMarkerCorderRadius
      {
         get { return FocusMarkerCornerRadius; }
         set { FocusMarkerCornerRadius = value; }
      }
      #endregion DP: FocusMarkerCornerRadius

      #region DP: IconPath
      public string IconPath
      {
         get { return (string)GetValue(IconPathProperty); }
         set { SetValue(IconPathProperty, value); }
      }
      public static readonly DependencyProperty IconPathProperty =
            DependencyProperty.Register("IconPath", typeof(string), typeof(SideBarMenuItem), new PropertyMetadata(string.Empty,
               new PropertyChangedCallback((d, t) =>
               {
                  var sideBarMenuItem = (SideBarMenuItem)d;
                  sideBarMenuItem.SetIconDetails();
               })));
      #endregion DP: IconPath

      #region DP: FocusedIconPath
      public string FocusedIconPath
      {
         get { return (string)GetValue(FocusedIconPathProperty); }
         set { SetValue(FocusedIconPathProperty, value); }
      }
      public static readonly DependencyProperty FocusedIconPathProperty =
            DependencyProperty.Register("FocusedIconPath", typeof(string), typeof(SideBarMenuItem), new PropertyMetadata(string.Empty,
               new PropertyChangedCallback((d, t) =>
               {
                  var sideBarMenuItem = (SideBarMenuItem)d;
               })));
      #endregion DP: FocusedIconPath

      #region DP: IconColor
      public Brush IconColor
      {
         get { return (Brush)GetValue(IconColorProperty); }
         set { SetValue(IconColorProperty, value); }
      }

      // Using a DependencyProperty as the backing store for Color.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty IconColorProperty =
          DependencyProperty.Register("IconColor", typeof(Brush), typeof(SideBarMenuItem), new PropertyMetadata(null, new PropertyChangedCallback((d, t) =>
          {
             var sideBarMenuItem = (SideBarMenuItem)d;
             sideBarMenuItem.SetIconDetails();
          })));


      #endregion DP:IconColor

      #region DP: FocusIconColor
      public Brush FocusIconColor
      {
         get { return (Brush)GetValue(FocusIconColorProperty); }
         set { SetValue(FocusIconColorProperty, value); }
      }

      public static readonly DependencyProperty FocusIconColorProperty =
          DependencyProperty.Register("FocusIconColor", typeof(Brush), typeof(SideBarMenuItem), new PropertyMetadata(null));


      #endregion DP:FocusIconColor

      #region DP: MouseHighlightColor
      public Brush MouseHighlightColor
      {
         get { return (Brush)GetValue(MouseHighlightColorProperty); }
         set { SetValue(MouseHighlightColorProperty, value); }
      }

      public static readonly DependencyProperty MouseHighlightColorProperty = DependencyProperty.Register("MouseHighlightColor", typeof(Brush), typeof(SideBarMenuItem), new PropertyMetadata(null));

      [Obsolete("Use MouseHighlightColorProperty.")]
      public static readonly DependencyProperty MouseHightlightColorProperty = MouseHighlightColorProperty;

      [Obsolete("Use MouseHighlightColor.")]
      [EditorBrowsable(EditorBrowsableState.Never)]
      public Brush MouseHightlightColor
      {
         get { return MouseHighlightColor; }
         set { MouseHighlightColor = value; }
      }
      #endregion DP: MouseHighlightColor

      #region DP: IconHighlightColor
      public Brush IconHighlightColor
      {
         get { return (Brush)GetValue(IconHighlightColorProperty); }
         set { SetValue(IconHighlightColorProperty, value); }
      }

      public static readonly DependencyProperty IconHighlightColorProperty = DependencyProperty.Register("IconHighlightColor", typeof(Brush), typeof(SideBarMenuItem), new PropertyMetadata(null));

      [Obsolete("Use IconHighlightColorProperty.")]
      public static readonly DependencyProperty IconHightlightColorProperty = IconHighlightColorProperty;

      [Obsolete("Use IconHighlightColor.")]
      [EditorBrowsable(EditorBrowsableState.Never)]
      public Brush IconHightlightColor
      {
         get { return IconHighlightColor; }
         set { IconHighlightColor = value; }
      }
      #endregion DP: IconHighlightColor

      #region DP: TextHighlightColor
      public Brush TextHighlightColor
      {
         get { return (Brush)GetValue(TextHighlightColorProperty); }
         set { SetValue(TextHighlightColorProperty, value); }
      }

      public static readonly DependencyProperty TextHighlightColorProperty = DependencyProperty.Register("TextHighlightColor", typeof(Brush), typeof(SideBarMenuItem), new PropertyMetadata(null));

      [Obsolete("Use TextHighlightColorProperty.")]
      public static readonly DependencyProperty TextHightlightColorProperty = TextHighlightColorProperty;

      [Obsolete("Use TextHighlightColor.")]
      [EditorBrowsable(EditorBrowsableState.Never)]
      public Brush TextHightlightColor
      {
         get { return TextHighlightColor; }
         set { TextHighlightColor = value; }
      }
      #endregion DP: TextHighlightColor

      #region DP: FocusTextColor
      public Brush FocusTextColor
      {
         get { return (Brush)GetValue(FocusTextColorProperty); }
         set { SetValue(FocusTextColorProperty, value); }
      }

      public static readonly DependencyProperty FocusTextColorProperty = DependencyProperty.Register("FocusTextColor", typeof(Brush), typeof(SideBarMenuItem), new PropertyMetadata(null));
      #endregion DP: FocusTextColor

      #region DP: ItemBackground
      public Brush ItemBackground
      {
         get { return (Brush)GetValue(ItemBackgroundProperty); }
         set { SetValue(ItemBackgroundProperty, value); }
      }

      public static readonly DependencyProperty ItemBackgroundProperty = DependencyProperty.Register("ItemBackground", typeof(Brush), typeof(SideBarMenuItem), new PropertyMetadata(null, new PropertyChangedCallback((d, t) =>
      {
         var sideBarMenuItem = (SideBarMenuItem)d;
         sideBarMenuItem.UpdateVisualState();
      })));
      #endregion DP: ItemBackground

      #region DP: TextForeground
      public Brush TextForeground
      {
         get { return (Brush)GetValue(TextForegroundProperty); }
         set { SetValue(TextForegroundProperty, value); }
      }

      public static readonly DependencyProperty TextForegroundProperty = DependencyProperty.Register("TextForeground", typeof(Brush), typeof(SideBarMenuItem), new PropertyMetadata(null, new PropertyChangedCallback((d, t) =>
      {
         var sideBarMenuItem = (SideBarMenuItem)d;
         sideBarMenuItem.UpdateVisualState();
      })));
      #endregion DP: TextForeground

      #region DP: ItemRadius
      public CornerRadius ItemRadius
      {
         get { return (CornerRadius)GetValue(ItemRadiusProperty); }
         set { SetValue(ItemRadiusProperty, value); }
      }

      public static readonly DependencyProperty ItemRadiusProperty =
          DependencyProperty.Register("ItemRadius", typeof(CornerRadius), typeof(SideBarMenuItem), new PropertyMetadata(new CornerRadius(4)));
      #endregion DP: ItemRadius

      #region DP: MenuText
      public string Text
      {
         get { return (string)GetValue(TextProperty); }
         set { SetValue(TextProperty, value); }
      }

      // Using a DependencyProperty as the backing store for Text.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty TextProperty =
          DependencyProperty.Register("Text", typeof(string), typeof(SideBarMenuItem), new PropertyMetadata(string.Empty, (d, t) =>
          {
             var sideBarMenuItem = d as SideBarMenuItem;
             if (string.IsNullOrEmpty(sideBarMenuItem.Text))
             {
                sideBarMenuItem.menuTextBlock.Visibility = Visibility.Collapsed;
             }
             else
             {
                sideBarMenuItem.menuTextBlock.Text = sideBarMenuItem.Text;

                if (sideBarMenuItem.menuTextBlock.Visibility != Visibility.Visible)
                   sideBarMenuItem.menuTextBlock.Visibility = Visibility.Visible;
             }
          }));


      #endregion DP: MenuText

      #region DP: FlipIconVertically
      public bool FlipIconVertically
      {
         get { return (bool)GetValue(FlipIconVerticallyProperty); }
         set { SetValue(FlipIconVerticallyProperty, value); }
      }

      // Using a DependencyProperty as the backing store for FlipIconVertically.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty FlipIconVerticallyProperty =
          DependencyProperty.Register("FlipIconVertically", typeof(bool), typeof(SideBarMenuItem), new PropertyMetadata(false, (d, t) =>
          {
             var sideBarMenuItem = (SideBarMenuItem)d;
             sideBarMenuItem.SetIconDetails();

          }));
      #endregion DP:FlipIconVertically

      #region DP: FlipIconHorizontally
      public bool FlipIconHorizontally
      {
         get { return (bool)GetValue(FlipIconHorizontallyProperty); }
         set { SetValue(FlipIconHorizontallyProperty, value); }
      }

      // Using a DependencyProperty as the backing store for FlipIconVertically.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty FlipIconHorizontallyProperty =
          DependencyProperty.Register("FlipIconHorizontally", typeof(bool), typeof(SideBarMenuItem), new PropertyMetadata(false, (d, t) =>
          {
             var sideBarMenuItem = (SideBarMenuItem)d;
             sideBarMenuItem.SetIconDetails();

          }));
      #endregion DP:FlipIconHorizontally

      #region DP: IconTextOrientation
      public Orientation IconTextOrientation
      {
         get { return (Orientation)GetValue(IconTextOrientationProperty); }
         set { SetValue(IconTextOrientationProperty, value); }
      }

      // Using a DependencyProperty as the backing store for IconTextOrientation.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty IconTextOrientationProperty =
          DependencyProperty.Register("IconTextOrientation", typeof(Orientation), typeof(SideBarMenuItem), new PropertyMetadata(Orientation.Vertical));


      #endregion DP: IconTextOrientation

      #region DP: IconMargin
      public Thickness IconMargin
      {
         get { return (Thickness)GetValue(IconMarginProperty); }
         set { SetValue(IconMarginProperty, value); }
      }

      // Using a DependencyProperty as the backing store for IconMargin.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty IconMarginProperty =
          DependencyProperty.Register("IconMargin", typeof(Thickness), typeof(SideBarMenuItem), new PropertyMetadata(new Thickness(0)));
      #endregion DP: IconMargin

      #region DP: TextMargin
      public Thickness TextMargin
      {
         get { return (Thickness)GetValue(TextMarginProperty); }
         set { SetValue(TextMarginProperty, value); }
      }

      // Using a DependencyProperty as the backing store for TextMargin.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty TextMarginProperty =
          DependencyProperty.Register("TextMargin", typeof(Thickness), typeof(SideBarMenuItem), new PropertyMetadata(new Thickness(0)));
      #endregion DP: TextMargin

      #region DP: IconWidth
      public double IconWidth
      {
         get { return (double)GetValue(IconWidthProperty); }
         set { SetValue(IconWidthProperty, value); }
      }

      // Using a DependencyProperty as the backing store for IconWidth.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty IconWidthProperty =
          DependencyProperty.Register("IconWidth", typeof(double), typeof(SideBarMenuItem), new PropertyMetadata(22.0));
      #endregion DP: IconWidth

      #region DP: IconHeight
      public double IconHeight
      {
         get { return (double)GetValue(IconHeightProperty); }
         set { SetValue(IconHeightProperty, value); }
      }

      // Using a DependencyProperty as the backing store for IconHeight.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty IconHeightProperty =
          DependencyProperty.Register("IconHeight", typeof(double), typeof(SideBarMenuItem), new PropertyMetadata(22.0));
      #endregion DP: IconHeight

      #region DP: IconHorizontalAlignment
      public HorizontalAlignment IconHorizontalAlignment
      {
         get { return (HorizontalAlignment)GetValue(IconHorizontalAlignmentProperty); }
         set { SetValue(IconHorizontalAlignmentProperty, value); }
      }

      // Using a DependencyProperty as the backing store for IconHorizontalAlignment.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty IconHorizontalAlignmentProperty =
          DependencyProperty.Register("IconHorizontalAlignment", typeof(HorizontalAlignment), typeof(SideBarMenuItem), new PropertyMetadata(HorizontalAlignment.Center));
      #endregion DP: IconHorizontalAlignment

      #region DP: TextHorizontalAlignment
      public HorizontalAlignment TextHorizontalAlignment
      {
         get { return (HorizontalAlignment)GetValue(TextHorizontalAlignmentProperty); }
         set { SetValue(TextHorizontalAlignmentProperty, value); }
      }

      public static readonly DependencyProperty TextHorizontalAlignmentProperty =
          DependencyProperty.Register("TextHorizontalAlignment", typeof(HorizontalAlignment), typeof(SideBarMenuItem), new PropertyMetadata(HorizontalAlignment.Center));
      #endregion DP: TextHorizontalAlignment
      #endregion Dependency Properties

      #region Routing Events
      private void RaiseCustomEvent()
      {

         if (this.IsToggling)
         {
            var eventArgs = new MenuItemToggledEventArgs(ToggledEvent, this, this.IsActiveSelected);
            this.RaiseEvent(eventArgs);
         }
         else
         {
            if (IsActiveSelected)
            {
               RaiseEvent(new RoutedEventArgs(SelectedEvent, this));
            }
         }
      }

      #region RE: Toggled
      public static readonly RoutedEvent ToggledEvent =
          EventManager.RegisterRoutedEvent("Toggled", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(SideBarMenuItem));

      public event RoutedEventHandler Toggled
      {
         add { AddHandler(ToggledEvent, value); }
         remove { RemoveHandler(ToggledEvent, value); }
      }
      #endregion RE: Toggled

      #region RE: Selected
      public static readonly RoutedEvent SelectedEvent =
          EventManager.RegisterRoutedEvent("Selected", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(SideBarMenuItem));

      public event RoutedEventHandler Selected
      {
         add { AddHandler(SelectedEvent, value); }
         remove { RemoveHandler(SelectedEvent, value); }
      }
      #endregion RE: Selected

      #endregion Routing Events

      public SideBarMenuItem()
      {
         InitializeComponent();

         SetResourceReference(ItemBackgroundProperty, UrbanResourceKeys.SurfacePaneBrush);
         SetResourceReference(MouseHighlightColorProperty, UrbanResourceKeys.ControlFillHoverBrush);
         SetResourceReference(FocusMarkerColorProperty, UrbanResourceKeys.AccentBrush);
         SetResourceReference(IconColorProperty, UrbanResourceKeys.TextSecondaryBrush);
         SetResourceReference(FocusIconColorProperty, UrbanResourceKeys.AccentTextBrush);
         SetResourceReference(IconHighlightColorProperty, UrbanResourceKeys.TextPrimaryBrush);
         SetResourceReference(TextForegroundProperty, UrbanResourceKeys.TextSecondaryBrush);
         SetResourceReference(FocusTextColorProperty, UrbanResourceKeys.AccentTextBrush);
         SetResourceReference(TextHighlightColorProperty, UrbanResourceKeys.TextPrimaryBrush);
      }

      private Brush ResolveThemeBrush(string key)
      {
         return TryFindResource(key) as Brush;
      }

      private void UpdateVisualState()
      {
         if (IsActiveSelected)
         {
            mainBorder.Background = MouseHighlightColor ?? ResolveThemeBrush(UrbanResourceKeys.ControlFillHoverBrush);
            SetIconDetails(FocusedIconPath, FocusIconColor ?? ResolveThemeBrush(UrbanResourceKeys.AccentTextBrush));
            menuTextBlock.Foreground = FocusTextColor ?? ResolveThemeBrush(UrbanResourceKeys.AccentTextBrush);
         }
         else if (IsMouseEntered)
         {
            mainBorder.Background = MouseHighlightColor ?? ResolveThemeBrush(UrbanResourceKeys.ControlFillHoverBrush);
            SetIconDetails(string.Empty, IconHighlightColor ?? ResolveThemeBrush(UrbanResourceKeys.TextPrimaryBrush));
            menuTextBlock.Foreground = TextHighlightColor ?? ResolveThemeBrush(UrbanResourceKeys.TextPrimaryBrush);
         }
         else
         {
            mainBorder.Background = ItemBackground ?? ResolveThemeBrush(UrbanResourceKeys.SurfacePaneBrush);
            SetIconDetails(string.Empty, IconColor ?? ResolveThemeBrush(UrbanResourceKeys.TextSecondaryBrush));
            menuTextBlock.Foreground = TextForeground ?? ResolveThemeBrush(UrbanResourceKeys.TextSecondaryBrush);
         }
      }




      #region Animations
      private void AnimateGrowShrink(object obj, bool IsGrow)
      {
         DoubleAnimation heightAnimation = new DoubleAnimation();
         heightAnimation.From = IsGrow ? 0 : 100;
         heightAnimation.To = IsGrow ? 100 : 0;
         heightAnimation.Duration = TimeSpan.FromMilliseconds(200);
         //MessageBox.Show(heightAnimation.From + "\n" + heightAnimation.To);

         Storyboard storyboard = new Storyboard();
         storyboard.Children.Add(heightAnimation);

         Storyboard.SetTargetProperty(heightAnimation, new PropertyPath(Border.HeightProperty));
         Storyboard.SetTarget(heightAnimation, ((FrameworkElement)obj));

         storyboard.Begin();
      }

      public void RotateIcon(double milliseconds, double rotationAngle)
      {


         RotateTransform rotateTransform = new RotateTransform();
         double currentRotAngle = 0;

         if(iconControl.RenderTransform is RotateTransform rotTransform)
         {
            currentRotAngle = rotTransform.Angle;
         }
         else
         {
            currentRotAngle = 0;
         }

         iconControl.RenderTransformOrigin = new Point(0.5, 0.5);
         iconControl.RenderTransform = rotateTransform;

         DoubleAnimation rotateAnimation = new DoubleAnimation
         {
            From = currentRotAngle,
            To = currentRotAngle + rotationAngle,
            Duration = TimeSpan.FromMilliseconds(milliseconds),
            FillBehavior = FillBehavior.HoldEnd
         };

         rotateTransform.BeginAnimation(RotateTransform.AngleProperty, rotateAnimation);
      }
      #endregion


      private void SetIconDetails(string iconPath = null, Brush iconColor = null, bool? FlipVertically = null, bool? FlipHorizontally = null)
      {
         this.iconControl.DataPath = PathGeometryTool.TryParse(string.IsNullOrWhiteSpace(iconPath) ? IconPath : iconPath);
         this.iconControl.Fill = iconColor ?? IconColor ?? ResolveThemeBrush(UrbanResourceKeys.TextSecondaryBrush);
         //this.iconControl.FlipVertically = FlipVertically == null ? FlipIconVertically : FlipVertically.Value;
         //this.iconControl.FlipHorizontally = FlipVertically == null ? FlipIconHorizontally : FlipVertically.Value;
      }


      #region Default Events
      private void ImageButton_Click(object sender, RoutedEventArgs e)
      {
         if(!DisableClickEvents)
         {
            if (IsActiveFocusableMenu && !IsToggling)
            {
               IsActiveSelected = true;
            }
            else if (IsToggling)
            {
               IsActiveSelected = !IsActiveSelected;
            }
            else if (!IsToggling)
            {
               RaiseEvent(new RoutedEventArgs(SelectedEvent, this));
            }
         }
      }

      private void sideBarMenuItem_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
      {
         this.IsMouseEntered = true;
         UpdateVisualState();
      }

      private void sideBarMenuItem_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
      {
         this.IsMouseEntered = false;
         UpdateVisualState();
      }
      #endregion Default Events

   }
}
