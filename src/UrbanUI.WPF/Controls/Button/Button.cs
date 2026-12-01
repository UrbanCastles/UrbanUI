using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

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

      static Button()
      {
         //DefaultStyleKeyProperty.OverrideMetadata(typeof(FlatButton), new FrameworkPropertyMetadata(typeof(FlatButton)));
      }

      #region On Apply Template
      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
      }
      #endregion On Apply Template
   }
}
