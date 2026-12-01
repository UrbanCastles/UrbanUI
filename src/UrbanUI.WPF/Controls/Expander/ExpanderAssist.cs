using System;
using System.Windows;
using System.Windows.Media;
namespace UrbanUI.WPF.Controls
{
   /// <summary>The side of the header that holds the arrow of an <see cref="Expander"/>.</summary>
   public enum ExpanderArrowPosition
   {
      /// <summary>The arrow sits at the right end of the header.</summary>
      Right = 0,
      /// <summary>The arrow sits at the left end of the header.</summary>
      Left = 1
   }
   /// <summary>
   /// Attached properties that restyle an expander. <see cref="Expander"/> exposes them as its own properties; the stock
   /// <see cref="System.Windows.Controls.Expander"/> with the <c>UrbanUI.Style.Expander</c> style accepts them as attached properties.
   /// Unset values resolve to theme tokens.
   /// </summary>
   public static class ExpanderAssist
   {
      #region DP: HeaderBackground
      /// <summary>Identifies the HeaderBackground attached property.</summary>
      public static readonly DependencyProperty HeaderBackgroundProperty = DependencyProperty.RegisterAttached(
         "HeaderBackground",
         typeof(Brush),
         typeof(ExpanderAssist),
         new FrameworkPropertyMetadata(null));
      /// <summary>Gets the background of the header row.</summary>
      public static Brush GetHeaderBackground(DependencyObject element)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         return (Brush)element.GetValue(HeaderBackgroundProperty);
      }
      /// <summary>Sets the background of the header row.</summary>
      public static void SetHeaderBackground(DependencyObject element, Brush value)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         element.SetValue(HeaderBackgroundProperty, value);
      }
      #endregion DP: HeaderBackground
      #region DP: HeaderForeground
      /// <summary>Identifies the HeaderForeground attached property.</summary>
      public static readonly DependencyProperty HeaderForegroundProperty = DependencyProperty.RegisterAttached(
         "HeaderForeground",
         typeof(Brush),
         typeof(ExpanderAssist),
         new FrameworkPropertyMetadata(null));
      /// <summary>Gets the foreground of the header content.</summary>
      public static Brush GetHeaderForeground(DependencyObject element)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         return (Brush)element.GetValue(HeaderForegroundProperty);
      }
      /// <summary>Sets the foreground of the header content.</summary>
      public static void SetHeaderForeground(DependencyObject element, Brush value)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         element.SetValue(HeaderForegroundProperty, value);
      }
      #endregion DP: HeaderForeground
      #region DP: HeaderHoverBackground
      /// <summary>Identifies the HeaderHoverBackground attached property.</summary>
      public static readonly DependencyProperty HeaderHoverBackgroundProperty = DependencyProperty.RegisterAttached(
         "HeaderHoverBackground",
         typeof(Brush),
         typeof(ExpanderAssist),
         new FrameworkPropertyMetadata(null));
      /// <summary>Gets the header background while the pointer is over it.</summary>
      public static Brush GetHeaderHoverBackground(DependencyObject element)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         return (Brush)element.GetValue(HeaderHoverBackgroundProperty);
      }
      /// <summary>Sets the header background while the pointer is over it.</summary>
      public static void SetHeaderHoverBackground(DependencyObject element, Brush value)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         element.SetValue(HeaderHoverBackgroundProperty, value);
      }
      #endregion DP: HeaderHoverBackground
      #region DP: HeaderPressedBackground
      /// <summary>Identifies the HeaderPressedBackground attached property.</summary>
      public static readonly DependencyProperty HeaderPressedBackgroundProperty = DependencyProperty.RegisterAttached(
         "HeaderPressedBackground",
         typeof(Brush),
         typeof(ExpanderAssist),
         new FrameworkPropertyMetadata(null));
      /// <summary>Gets the header background while it is pressed.</summary>
      public static Brush GetHeaderPressedBackground(DependencyObject element)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         return (Brush)element.GetValue(HeaderPressedBackgroundProperty);
      }
      /// <summary>Sets the header background while it is pressed.</summary>
      public static void SetHeaderPressedBackground(DependencyObject element, Brush value)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         element.SetValue(HeaderPressedBackgroundProperty, value);
      }
      #endregion DP: HeaderPressedBackground
      #region DP: ArrowBrush
      /// <summary>Identifies the ArrowBrush attached property.</summary>
      public static readonly DependencyProperty ArrowBrushProperty = DependencyProperty.RegisterAttached(
         "ArrowBrush",
         typeof(Brush),
         typeof(ExpanderAssist),
         new FrameworkPropertyMetadata(null));
      /// <summary>Gets the brush of the arrow.</summary>
      public static Brush GetArrowBrush(DependencyObject element)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         return (Brush)element.GetValue(ArrowBrushProperty);
      }
      /// <summary>Sets the brush of the arrow.</summary>
      public static void SetArrowBrush(DependencyObject element, Brush value)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         element.SetValue(ArrowBrushProperty, value);
      }
      #endregion DP: ArrowBrush
      #region DP: ArrowPosition
      /// <summary>Identifies the ArrowPosition attached property.</summary>
      public static readonly DependencyProperty ArrowPositionProperty = DependencyProperty.RegisterAttached(
         "ArrowPosition",
         typeof(ExpanderArrowPosition),
         typeof(ExpanderAssist),
         new FrameworkPropertyMetadata(ExpanderArrowPosition.Right));
      /// <summary>Gets the side of the header that holds the arrow.</summary>
      public static ExpanderArrowPosition GetArrowPosition(DependencyObject element)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         return (ExpanderArrowPosition)element.GetValue(ArrowPositionProperty);
      }
      /// <summary>Sets the side of the header that holds the arrow.</summary>
      public static void SetArrowPosition(DependencyObject element, ExpanderArrowPosition value)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         element.SetValue(ArrowPositionProperty, value);
      }
      #endregion DP: ArrowPosition
      #region DP: ContentBackground
      /// <summary>Identifies the ContentBackground attached property.</summary>
      public static readonly DependencyProperty ContentBackgroundProperty = DependencyProperty.RegisterAttached(
         "ContentBackground",
         typeof(Brush),
         typeof(ExpanderAssist),
         new FrameworkPropertyMetadata(null));
      /// <summary>Gets the background behind the expanded content.</summary>
      public static Brush GetContentBackground(DependencyObject element)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         return (Brush)element.GetValue(ContentBackgroundProperty);
      }
      /// <summary>Sets the background behind the expanded content.</summary>
      public static void SetContentBackground(DependencyObject element, Brush value)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         element.SetValue(ContentBackgroundProperty, value);
      }
      #endregion DP: ContentBackground
      #region DP: CornerRadius
      /// <summary>Identifies the CornerRadius attached property.</summary>
      public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.RegisterAttached(
         "CornerRadius",
         typeof(CornerRadius),
         typeof(ExpanderAssist),
         new FrameworkPropertyMetadata(new CornerRadius(4)));
      /// <summary>Gets the corner radius of the border and the header.</summary>
      public static CornerRadius GetCornerRadius(DependencyObject element)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         return (CornerRadius)element.GetValue(CornerRadiusProperty);
      }
      /// <summary>Sets the corner radius of the border and the header.</summary>
      public static void SetCornerRadius(DependencyObject element, CornerRadius value)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         element.SetValue(CornerRadiusProperty, value);
      }
      #endregion DP: CornerRadius
      #region DP: HeaderPadding
      /// <summary>Identifies the HeaderPadding attached property.</summary>
      public static readonly DependencyProperty HeaderPaddingProperty = DependencyProperty.RegisterAttached(
         "HeaderPadding",
         typeof(Thickness),
         typeof(ExpanderAssist),
         new FrameworkPropertyMetadata(new Thickness(12, 4, 12, 4)));
      /// <summary>Gets the padding of the header row.</summary>
      public static Thickness GetHeaderPadding(DependencyObject element)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         return (Thickness)element.GetValue(HeaderPaddingProperty);
      }
      /// <summary>Sets the padding of the header row.</summary>
      public static void SetHeaderPadding(DependencyObject element, Thickness value)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         element.SetValue(HeaderPaddingProperty, value);
      }
      #endregion DP: HeaderPadding
      #region DP: ContentPadding
      /// <summary>Identifies the ContentPadding attached property.</summary>
      public static readonly DependencyProperty ContentPaddingProperty = DependencyProperty.RegisterAttached(
         "ContentPadding",
         typeof(Thickness),
         typeof(ExpanderAssist),
         new FrameworkPropertyMetadata(new Thickness(12, 4, 12, 12)));
      /// <summary>Gets the padding around the expanded content.</summary>
      public static Thickness GetContentPadding(DependencyObject element)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         return (Thickness)element.GetValue(ContentPaddingProperty);
      }
      /// <summary>Sets the padding around the expanded content.</summary>
      public static void SetContentPadding(DependencyObject element, Thickness value)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         element.SetValue(ContentPaddingProperty, value);
      }
      #endregion DP: ContentPadding
      #region DP: IsAnimated
      /// <summary>Identifies the IsAnimated attached property.</summary>
      public static readonly DependencyProperty IsAnimatedProperty = DependencyProperty.RegisterAttached(
         "IsAnimated",
         typeof(bool),
         typeof(ExpanderAssist),
         new FrameworkPropertyMetadata(true));
      /// <summary>Gets whether expanding and collapsing is animated. Only <see cref="Expander"/> animates; a stock expander ignores it.</summary>
      public static bool GetIsAnimated(DependencyObject element)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         return (bool)element.GetValue(IsAnimatedProperty);
      }
      /// <summary>Sets whether expanding and collapsing is animated. Only <see cref="Expander"/> animates; a stock expander ignores it.</summary>
      public static void SetIsAnimated(DependencyObject element, bool value)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         element.SetValue(IsAnimatedProperty, value);
      }
      #endregion DP: IsAnimated
      #region DP: AnimationDuration
      /// <summary>Identifies the AnimationDuration attached property.</summary>
      public static readonly DependencyProperty AnimationDurationProperty = DependencyProperty.RegisterAttached(
         "AnimationDuration",
         typeof(Duration),
         typeof(ExpanderAssist),
         new FrameworkPropertyMetadata(new Duration(TimeSpan.FromMilliseconds(167))));
      /// <summary>Gets the duration of the expand and collapse animation. Only <see cref="Expander"/> animates; a stock expander ignores it.</summary>
      public static Duration GetAnimationDuration(DependencyObject element)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         return (Duration)element.GetValue(AnimationDurationProperty);
      }
      /// <summary>Sets the duration of the expand and collapse animation. Only <see cref="Expander"/> animates; a stock expander ignores it.</summary>
      public static void SetAnimationDuration(DependencyObject element, Duration value)
      {
         if (element == null)
         {
            throw new ArgumentNullException(nameof(element));
         }
         element.SetValue(AnimationDurationProperty, value);
      }
      #endregion DP: AnimationDuration
   }
}
