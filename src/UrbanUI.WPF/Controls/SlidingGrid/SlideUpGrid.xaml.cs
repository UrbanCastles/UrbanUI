
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Controls
{

   public partial class SlideUpGrid : UserControl, ITheme
   {
      private Theme _theme;


      #region Dependency Properties

      #region Properties
      /// <summary>Identifies the <see cref="Direction"/> dependency property.</summary>
      public static readonly DependencyProperty DirectionProperty =
         DependencyProperty.Register(nameof(Direction), typeof(SlideDirection), typeof(SlideUpGrid), new PropertyMetadata(SlideDirection.Up));

      /// <summary>Gets or sets the direction the content slides in from.</summary>
      public SlideDirection Direction
      {
         get { return (SlideDirection)GetValue(DirectionProperty); }
         set { SetValue(DirectionProperty, value); }
      }

      /// <summary>Identifies the <see cref="OpacityOnSlide"/> dependency property.</summary>
      public static readonly DependencyProperty OpacityOnSlideProperty =
         DependencyProperty.Register(nameof(OpacityOnSlide), typeof(bool), typeof(SlideUpGrid), new PropertyMetadata(true));

      /// <summary>Gets or sets whether the content fades in while it slides.</summary>
      public bool OpacityOnSlide
      {
         get { return (bool)GetValue(OpacityOnSlideProperty); }
         set { SetValue(OpacityOnSlideProperty, value); }
      }

      /// <summary>Identifies the <see cref="AnimationSpeed"/> dependency property.</summary>
      public static readonly DependencyProperty AnimationSpeedProperty =
         DependencyProperty.Register(nameof(AnimationSpeed), typeof(double), typeof(SlideUpGrid), new PropertyMetadata(350.0, null, CoerceAnimationSpeed));

      /// <summary>Gets or sets the slide duration in milliseconds. Negative and non-finite values become 0.</summary>
      public double AnimationSpeed
      {
         get { return (double)GetValue(AnimationSpeedProperty); }
         set { SetValue(AnimationSpeedProperty, value); }
      }

      private static object CoerceAnimationSpeed(DependencyObject d, object baseValue)
      {
         double value = (double)baseValue;
         return double.IsNaN(value) || double.IsInfinity(value) || value < 0 ? 0.0 : value;
      }
      #endregion Properties

      #endregion Dependency Properties


      public SlideUpGrid()
      {
         InitializeComponent();
      }
      public SlideUpGrid(Theme theme)
      {
         InitializeComponent();
         SetThemeUI(theme, true);
      }

      #region Interface Methods
      public Theme GetTheme()
      {
         return _theme;
      }

      public void SetThemeUI(Theme theme, bool UpdateContentThemes = false)
      {
         _theme = theme;
      }
      #endregion Interface Methods

      private void contentPresenter_ContentChanged(object sender, DependencyPropertyChangedEventArgs e)
      {
         SlideAnimate();
      }

      #region Animations
      internal double ComputeSlideDistance(bool vertical)
      {
         double size = vertical ? ActualHeight : ActualWidth;
         if (size <= 0)
         {
            var window = System.Windows.Window.GetWindow(this);
            if (window != null)
            {
               size = vertical ? window.ActualHeight : window.ActualWidth;
               if (size <= 0)
               {
                  size = vertical ? window.Height : window.Width;
               }
            }
         }

         if (double.IsNaN(size) || double.IsInfinity(size) || size <= 0)
         {
            return 40.0;
         }

         return size / 2;
      }
      private void SlideAnimate()
      {
         var contentElement = this.Content as FrameworkElement;

         if (contentElement != null)
         {
            if (!UrbanMotion.IsEnabled)
            {
               return;
            }

            bool vertical = Direction == SlideDirection.Down || Direction == SlideDirection.Up;
            double distance = ComputeSlideDistance(vertical);
            TranslateTransform translateTransform = new TranslateTransform();
            contentElement.RenderTransform = translateTransform;

            DoubleAnimation slideAnimation = new DoubleAnimation()
            {
               Duration = TimeSpan.FromMilliseconds(AnimationSpeed),
               EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut },
               FillBehavior = FillBehavior.Stop
            };

            var axisOfSlide = string.Empty;
            if (vertical)
            {
               slideAnimation.From = Direction == SlideDirection.Down ? 0 - distance : distance;
               slideAnimation.To = 0;
               axisOfSlide = "Y";
            }
            else
            {
               slideAnimation.From = Direction == SlideDirection.Right ? 0 - distance : distance;
               slideAnimation.To = 0;
               axisOfSlide = "X";
            }

            DoubleAnimation fadeInAnimation = new DoubleAnimation()
            {
               From = 0,
               To = 1,
               Duration = TimeSpan.FromMilliseconds(AnimationSpeed),
               EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut },
               FillBehavior = FillBehavior.Stop
            };

            Storyboard storyboard = new Storyboard();

            Storyboard.SetTarget(slideAnimation, contentElement);
            Storyboard.SetTargetProperty(slideAnimation, new PropertyPath($"(FrameworkElement.RenderTransform).(TranslateTransform.{axisOfSlide})"));
            storyboard.Children.Add(slideAnimation);

            if(OpacityOnSlide)
            {
               Storyboard.SetTarget(fadeInAnimation, contentElement);
               Storyboard.SetTargetProperty(fadeInAnimation, new PropertyPath(FrameworkElement.OpacityProperty));
               storyboard.Children.Add(fadeInAnimation);
            }

            storyboard.Completed += delegate
            {
               contentElement.BeginAnimation((FrameworkElement.RenderTransformProperty as DependencyProperty), null);
               if(OpacityOnSlide)
               {
                  contentElement.BeginAnimation(FrameworkElement.OpacityProperty, null);
               }
            };

            storyboard.Begin();
         }
      }

      #endregion Animations
   }
}
