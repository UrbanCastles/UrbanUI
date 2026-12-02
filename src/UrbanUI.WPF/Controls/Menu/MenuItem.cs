
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;

namespace UrbanUI.WPF.Controls
{
   public partial class MenuItem : System.Windows.Controls.MenuItem
   {
      #region Dependency Properties

      #region DP: CornerRadius
      public CornerRadius CornerRadius
      {
         get { return (CornerRadius)GetValue(CornerRadiusProperty); }
         set { SetValue(CornerRadiusProperty, value); }
      }

      public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(MenuItem), new PropertyMetadata(new CornerRadius(0)));
      #endregion DP: CornerRadius

      #region DP: FocusMarkerColor
      public Brush FocusMarkerColor
      {
         get { return (Brush)GetValue(FocusMarkerColorProperty); }
         set { SetValue(FocusMarkerColorProperty, value); }
      }
      public static readonly DependencyProperty FocusMarkerColorProperty = DependencyProperty.Register(nameof(FocusMarkerColor), typeof(Brush), typeof(MenuItem), new PropertyMetadata(null));
      #endregion DP: FocusMarkerColor

      #region DP: IconPath
      public Geometry IconPath
      {
         get { return (Geometry)GetValue(IconPathProperty); }
         set { SetValue(IconPathProperty, value); }
      }
      public static readonly DependencyProperty IconPathProperty = DependencyProperty.Register(nameof(IconPath), typeof(Geometry), typeof(MenuItem), new PropertyMetadata(null));
      #endregion DP: IconPath

      #region DP: PressedIconPath
      public Geometry PressedIconPath
      {
         get { return (Geometry)GetValue(PressedIconPathProperty); }
         set { SetValue(PressedIconPathProperty, value); }
      }
      public static readonly DependencyProperty PressedIconPathProperty = DependencyProperty.Register(nameof(PressedIconPath), typeof(Geometry), typeof(MenuItem), new PropertyMetadata(null));
      #endregion DP: PressedIconPath

      #region DP: CheckedIconPath
      public Geometry CheckedIconPath
      {
         get { return (Geometry)GetValue(CheckedIconPathProperty); }
         set { SetValue(CheckedIconPathProperty, value); }
      }

      public static readonly DependencyProperty CheckedIconPathProperty = DependencyProperty.Register(nameof(CheckedIconPath), typeof(Geometry), typeof(MenuItem), new PropertyMetadata(null));
      #endregion DP: CheckedIconPath

      #region DP: IconColor
      public Brush IconColor
      {
         get { return (Brush)GetValue(IconColorProperty); }
         set { SetValue(IconColorProperty, value); }
      }
      public static readonly DependencyProperty IconColorProperty = DependencyProperty.Register(nameof(IconColor), typeof(Brush), typeof(MenuItem), new PropertyMetadata(null));
      #endregion DP: IconColor

      #region DP: TextStyle
      public TextDecorationCollection TextStyle
      {
         get { return (TextDecorationCollection)GetValue(TextStyleProperty); }
         set { SetValue(TextStyleProperty, value); }
      }
      public static readonly DependencyProperty TextStyleProperty = DependencyProperty.Register(nameof(TextStyle), typeof(TextDecorationCollection), typeof(MenuItem), new PropertyMetadata(null));
      #endregion DP: TextStyle

      #region DP: IconMargin
      public Thickness IconMargin
      {
         get { return (Thickness)GetValue(IconMarginProperty); }
         set { SetValue(IconMarginProperty, value); }
      }
      public static readonly DependencyProperty IconMarginProperty = DependencyProperty.Register(nameof(IconMargin), typeof(Thickness), typeof(MenuItem), new PropertyMetadata(new Thickness(4)));
      #endregion DP: IconMargin

      #region DP: HideIconWhenNull
      public bool HideIconWhenNull
      {
         get { return (bool)GetValue(HideIconWhenNullProperty); }
         set { SetValue(HideIconWhenNullProperty, value); }
      }
      public static readonly DependencyProperty HideIconWhenNullProperty = DependencyProperty.Register(nameof(HideIconWhenNull), typeof(bool), typeof(MenuItem), new PropertyMetadata(true));
      #endregion DP: HideIconWhenNull

      #region DP: PathIconWidth
      public double PathIconWidth
      {
         get { return (double)GetValue(PathIconWidthProperty); }
         set { SetValue(PathIconWidthProperty, value); }
      }
      public static readonly DependencyProperty PathIconWidthProperty = DependencyProperty.Register(nameof(PathIconWidth), typeof(double), typeof(MenuItem), new PropertyMetadata(12.0));
      #endregion DP: PathIconWidth

      #region DP: PathIconHeight
      public double PathIconHeight
      {
         get { return (double)GetValue(PathIconHeightProperty); }
         set { SetValue(PathIconHeightProperty, value); }
      }
      public static readonly DependencyProperty PathIconHeightProperty = DependencyProperty.Register(nameof(PathIconHeight), typeof(double), typeof(MenuItem), new PropertyMetadata(12.0));
      #endregion DP: PathIconHeight

      #region DP: FocusMarkerCornerRadius
      public CornerRadius FocusMarkerCornerRadius
      {
         get { return (CornerRadius)GetValue(FocusMarkerCornerRadiusProperty); }
         set { SetValue(FocusMarkerCornerRadiusProperty, value); }
      }
      public static readonly DependencyProperty FocusMarkerCornerRadiusProperty = DependencyProperty.Register(nameof(FocusMarkerCornerRadius), typeof(CornerRadius), typeof(MenuItem), new PropertyMetadata(new CornerRadius(4)));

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

      #region DP: ShowTopLevelHeaderArrow
      public bool ShowTopLevelHeaderArrow
      {
         get { return (bool)GetValue(ShowTopLevelHeaderArrowProperty); }
         set { SetValue(ShowTopLevelHeaderArrowProperty, value); }
      }
      public static readonly DependencyProperty ShowTopLevelHeaderArrowProperty = DependencyProperty.Register(nameof(ShowTopLevelHeaderArrow), typeof(bool), typeof(MenuItem), new PropertyMetadata(true));
      #endregion DP: ShowTopLevelHeaderArrow

      #region DP: PopupBackground
      public Brush PopupBackground
      {
         get { return (Brush)GetValue(PopupBackgroundProperty); }
         set { SetValue(PopupBackgroundProperty, value); }
      }
      public static readonly DependencyProperty PopupBackgroundProperty = DependencyProperty.Register(nameof(PopupBackground), typeof(Brush), typeof(MenuItem), new PropertyMetadata(null));
      #endregion DP: PopupBackground

      #region DP: PopupBorderBrush
      public Brush PopupBorderBrush
      {
         get { return (Brush)GetValue(PopupBorderBrushProperty); }
         set { SetValue(PopupBorderBrushProperty, value); }
      }
      public static readonly DependencyProperty PopupBorderBrushProperty = DependencyProperty.Register(nameof(PopupBorderBrush), typeof(Brush), typeof(MenuItem), new PropertyMetadata(null));
      #endregion DP: PopupBorderBrush

      #region DP: PopupBorderThickness
      public Thickness PopupBorderThickness
      {
         get { return (Thickness)GetValue(PopupBorderThicknessProperty); }
         set { SetValue(PopupBorderThicknessProperty, value); }
      }
      public static readonly DependencyProperty PopupBorderThicknessProperty = DependencyProperty.Register(nameof(PopupBorderThickness), typeof(Thickness), typeof(MenuItem), new PropertyMetadata(new Thickness(1)));
      #endregion DP: PopupBorderThickness

      #region DP: PopupCornerRadius
      public CornerRadius PopupCornerRadius
      {
         get { return (CornerRadius)GetValue(PopupCornerRadiusProperty); }
         set { SetValue(PopupCornerRadiusProperty, value); }
      }
      public static readonly DependencyProperty PopupCornerRadiusProperty = DependencyProperty.Register(nameof(PopupCornerRadius), typeof(CornerRadius), typeof(MenuItem), new PropertyMetadata(new CornerRadius(2)));
      #endregion DP: PopupCornerRadius

      #region DP: CheckedType
      public MenuItemCheckedType CheckedType
      {
         get { return (MenuItemCheckedType)GetValue(CheckedTypeProperty); }
         set { SetValue(CheckedTypeProperty, value); }
      }
      public static readonly DependencyProperty CheckedTypeProperty = DependencyProperty.Register(nameof(CheckedType), typeof(MenuItemCheckedType), typeof(MenuItem), new PropertyMetadata(MenuItemCheckedType.Check));
      #endregion DP: CheckedType

      #region DP: HoldUncheckingWhenGrouped
      public bool HoldUncheckingWhenGrouped
      {
         get { return (bool)GetValue(HoldUncheckingWhenGroupedProperty); }
         set { SetValue(HoldUncheckingWhenGroupedProperty, value); }
      }
      public static readonly DependencyProperty HoldUncheckingWhenGroupedProperty = DependencyProperty.Register(nameof(HoldUncheckingWhenGrouped), typeof(bool), typeof(MenuItem), new PropertyMetadata(false));
      #endregion DP: HoldUncheckingWhenGrouped

      #endregion Dependency Properties

      public MenuItem() { }



      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         CheckedIconPath = CheckedIconPath ?? IconPath;
      }

   }
}
