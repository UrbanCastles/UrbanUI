using UrbanUI.WPF.Themes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace UrbanUI.WPF.Controls
{
   /// <summary>
   /// A large banner with a background picture, a header, an intro line, a title, a message and one call-to-action button.
   /// </summary>
   /// <remarks>
   /// Deprecated since 0.12. Use a Card or a Grid with UrbanUI.Text.* styles instead. This control will be removed in 1.0.
   /// See migration-0.12.md.
   /// </remarks>
   [System.Obsolete("Jumbotron is deprecated and will be removed in 1.0. Use a Card or a Grid with UrbanUI.Text.* styles instead.")]
   public partial class Jumbotron : UserControl
   {
      #region Dependency Properties

      #region DP: ImageSource

      public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register( "ImageSource", typeof(ImageSource), typeof(Jumbotron), new FrameworkPropertyMetadata(null,
            FrameworkPropertyMetadataOptions.AffectsRender,
            OnImageSourcePropertyChanged));

      public ImageSource ImageSource
      {
         get { return (ImageSource)GetValue(ImageSourceProperty); }
         set { SetValue(ImageSourceProperty, value); }
      }

      private static void OnImageSourcePropertyChanged(
          DependencyObject d,
          DependencyPropertyChangedEventArgs e)
      {
         if (d is Jumbotron jumbotron)
         {
            jumbotron.jumbotronBackground.Source = e.NewValue as ImageSource;
         }
      }
      #endregion DP: ImageSource

      #region DP: ImageOpacity
      public double ImageOpacity
      {
         get { return (double)GetValue(ImageOpacityProperty); }
         set { SetValue(ImageOpacityProperty, value); }
      }

      // Using a DependencyProperty as the backing store for ImageOpacity.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty ImageOpacityProperty =
          DependencyProperty.Register("ImageOpacity", typeof(double), typeof(Jumbotron), new PropertyMetadata(1.0));
      #endregion DP: ImageOpacity

      #region DP: HeaderText
      public string HeaderText
      {
         get { return (string)GetValue(HeaderTextProperty); }
         set { SetValue(HeaderTextProperty, value); }
      }

      // Using a DependencyProperty as the backing store for IntroText.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty HeaderTextProperty =
          DependencyProperty.Register("HeaderText", typeof(string), typeof(Jumbotron), new PropertyMetadata(string.Empty));
      #endregion DP: HeaderText

      #region DP: IntroText
      public string IntroText
      {
         get { return (string)GetValue(IntroTextProperty); }
         set { SetValue(IntroTextProperty, value); }
      }

      // Using a DependencyProperty as the backing store for IntroText.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty IntroTextProperty =
          DependencyProperty.Register("IntroText", typeof(string), typeof(Jumbotron), new PropertyMetadata(string.Empty));
      #endregion DP: IntroText

      #region DP: TitleText
      public string TitleText
      {
         get { return (string)GetValue(TitleTextProperty); }
         set { SetValue(TitleTextProperty, value); }
      }

      // Using a DependencyProperty as the backing store for IntroText.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty TitleTextProperty =
          DependencyProperty.Register("TitleText", typeof(string), typeof(Jumbotron), new PropertyMetadata(string.Empty));
      #endregion DP: TitleText

      #region DP: MessageText
      public string MessageText
      {
         get { return (string)GetValue(MessageTextProperty); }
         set { SetValue(MessageTextProperty, value); }
      }

      // Using a DependencyProperty as the backing store for IntroText.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty MessageTextProperty =
          DependencyProperty.Register("MessageText", typeof(string), typeof(Jumbotron), new PropertyMetadata(string.Empty));
      #endregion DP: MessageText

      #region DP: ButtonText
      public string ButtonText
      {
         get { return (string)GetValue(ButtonTextProperty); }
         set { SetValue(ButtonTextProperty, value); }
      }

      // Using a DependencyProperty as the backing store for IntroText.  This enables animation, styling, binding, etc...
      public static readonly DependencyProperty ButtonTextProperty =
          DependencyProperty.Register("ButtonText", typeof(string), typeof(Jumbotron), new PropertyMetadata(string.Empty));
      #endregion DP: ButtonText

      #endregion Dependency Properties

      #region Routing Events
      private void RaiseClickEvent()
      {
         RaiseEvent(new RoutedEventArgs(ClickEvent, this));
      }

      #region RE: Click
      public static readonly RoutedEvent ClickEvent =
          EventManager.RegisterRoutedEvent("Click", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Jumbotron));

      public event RoutedEventHandler Click
      {
         add { AddHandler(ClickEvent, value); }
         remove { RemoveHandler(ClickEvent, value); }
      }
      #endregion RE: Click

      #endregion Routing Events

      public Jumbotron()
      {
         InitializeComponent();

         SetResourceReference(ForegroundProperty, UrbanResourceKeys.TextPrimaryBrush);
      }


      private void mainButton_Click(object sender, RoutedEventArgs e)
      {
         RaiseClickEvent();
      }
   }
}
