using System;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using UrbanUI.WPF.Diagnostics;
namespace UrbanUI.WPF.Controls
{
   /// <summary>A circular user picture with an initials fallback and a stable color per name.</summary>
   [TemplatePart(Name = PartImage, Type = typeof(FrameworkElement))]
   [TemplatePart(Name = PartInitials, Type = typeof(TextBlock))]
   [TemplatePart(Name = PartPerson, Type = typeof(FrameworkElement))]
   public class Avatar : Control
   {
      private const string PartImage = "PART_Image";
      private const string PartInitials = "PART_Initials";
      private const string PartPerson = "PART_Person";
      private FrameworkElement _image;
      private TextBlock _initials;
      private FrameworkElement _person;
      static Avatar()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(Avatar), new FrameworkPropertyMetadata(typeof(Avatar)));
         FocusableProperty.OverrideMetadata(typeof(Avatar), new FrameworkPropertyMetadata(false));
      }
      /// <summary>Creates an avatar without a name.</summary>
      public Avatar()
      {
         UpdateDerived();
      }
      #region DP: DisplayName
      /// <summary>Identifies the <see cref="DisplayName"/> dependency property.</summary>
      public static readonly DependencyProperty DisplayNameProperty =
         DependencyProperty.Register(nameof(DisplayName), typeof(string), typeof(Avatar), new PropertyMetadata(null, OnDerivedChanged));
      /// <summary>Gets or sets the person's name. It drives the initials and the background color.</summary>
      public string DisplayName
      {
         get => (string)GetValue(DisplayNameProperty);
         set => SetValue(DisplayNameProperty, value);
      }
      #endregion DP: DisplayName
      #region DP: Initials
      /// <summary>Identifies the <see cref="Initials"/> dependency property.</summary>
      public static readonly DependencyProperty InitialsProperty =
         DependencyProperty.Register(nameof(Initials), typeof(string), typeof(Avatar), new PropertyMetadata(null, OnDerivedChanged));
      /// <summary>Gets or sets initials that replace the computed ones.</summary>
      public string Initials
      {
         get => (string)GetValue(InitialsProperty);
         set => SetValue(InitialsProperty, value);
      }
      #endregion DP: Initials
      #region DP: ImageSource
      /// <summary>Identifies the <see cref="ImageSource"/> dependency property.</summary>
      public static readonly DependencyProperty ImageSourceProperty =
         DependencyProperty.Register(nameof(ImageSource), typeof(ImageSource), typeof(Avatar), new PropertyMetadata(null, OnDerivedChanged));
      /// <summary>Gets or sets the picture. When set it replaces the initials.</summary>
      public ImageSource ImageSource
      {
         get => (ImageSource)GetValue(ImageSourceProperty);
         set => SetValue(ImageSourceProperty, value);
      }
      #endregion DP: ImageSource
      #region DP: Size
      /// <summary>Identifies the <see cref="Size"/> dependency property.</summary>
      public static readonly DependencyProperty SizeProperty =
         DependencyProperty.Register(nameof(Size), typeof(double), typeof(Avatar), new PropertyMetadata(40.0, OnDerivedChanged),
            value => !double.IsNaN((double)value) && !double.IsInfinity((double)value) && (double)value > 0);
      /// <summary>Gets or sets the diameter. It must be greater than zero. The default is 40.</summary>
      public double Size
      {
         get => (double)GetValue(SizeProperty);
         set => SetValue(SizeProperty, value);
      }
      #endregion DP: Size
      #region DP: DisplayInitials
      private static readonly DependencyPropertyKey DisplayInitialsPropertyKey =
         DependencyProperty.RegisterReadOnly(nameof(DisplayInitials), typeof(string), typeof(Avatar), new PropertyMetadata(string.Empty));
      /// <summary>Identifies the <see cref="DisplayInitials"/> dependency property.</summary>
      public static readonly DependencyProperty DisplayInitialsProperty = DisplayInitialsPropertyKey.DependencyProperty;
      /// <summary>Gets the initials drawn when there is no picture.</summary>
      public string DisplayInitials => (string)GetValue(DisplayInitialsProperty);
      #endregion DP: DisplayInitials
      #region DP: ColorIndex
      private static readonly DependencyPropertyKey ColorIndexPropertyKey =
         DependencyProperty.RegisterReadOnly(nameof(ColorIndex), typeof(int), typeof(Avatar), new PropertyMetadata(0));
      /// <summary>Identifies the <see cref="ColorIndex"/> dependency property.</summary>
      public static readonly DependencyProperty ColorIndexProperty = ColorIndexPropertyKey.DependencyProperty;
      /// <summary>Gets the palette slot, 0 to 7, that selects the background color.</summary>
      public int ColorIndex => (int)GetValue(ColorIndexProperty);
      #endregion DP: ColorIndex
      internal static string ComputeInitials(string name)
      {
         if (string.IsNullOrWhiteSpace(name))
         {
            return string.Empty;
         }
         string[] words = name.Trim().Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
         if (words.Length == 0)
         {
            return string.Empty;
         }
         string first = FirstElement(words[0]);
         if (words.Length == 1)
         {
            return first.ToUpperInvariant();
         }
         return (first + FirstElement(words[words.Length - 1])).ToUpperInvariant();
      }
      internal static int ComputeColorIndex(string name)
      {
         if (string.IsNullOrWhiteSpace(name))
         {
            return 0;
         }
         string key = name.Trim().ToUpperInvariant();
         uint hash = 2166136261;
         for (int i = 0; i < key.Length; i++)
         {
            hash ^= key[i];
            hash = unchecked(hash * 16777619);
         }
         return (int)(hash % 8);
      }
      private static string FirstElement(string word)
      {
         return StringInfo.GetNextTextElement(word);
      }
      private static void OnDerivedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((Avatar)d).UpdateDerived();
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         _image = GetTemplateChild(PartImage) as FrameworkElement;
         _initials = GetTemplateChild(PartInitials) as TextBlock;
         _person = GetTemplateChild(PartPerson) as FrameworkElement;
         if (_image == null || _initials == null || _person == null)
         {
            UrbanTrace.Verbose("Avatar", "Template is missing PART_Image, PART_Initials or PART_Person.");
         }
         UpdateParts();
      }
      /// <inheritdoc />
      protected override AutomationPeer OnCreateAutomationPeer()
      {
         return new AvatarAutomationPeer(this);
      }
      private void UpdateDerived()
      {
         string initials = string.IsNullOrWhiteSpace(Initials) ? ComputeInitials(DisplayName) : Initials.Trim();
         SetValue(DisplayInitialsPropertyKey, initials);
         SetValue(ColorIndexPropertyKey, ComputeColorIndex(DisplayName));
         UpdateParts();
      }
      private void UpdateParts()
      {
         bool hasImage = ImageSource != null;
         bool hasInitials = !string.IsNullOrEmpty(DisplayInitials);
         if (_image != null)
         {
            _image.Visibility = hasImage ? Visibility.Visible : Visibility.Collapsed;
         }
         if (_initials != null)
         {
            _initials.Visibility = !hasImage && hasInitials ? Visibility.Visible : Visibility.Collapsed;
            _initials.FontSize = Size * 0.4;
         }
         if (_person != null)
         {
            _person.Visibility = !hasImage && !hasInitials ? Visibility.Visible : Visibility.Collapsed;
         }
      }
   }
   internal sealed class AvatarAutomationPeer : FrameworkElementAutomationPeer
   {
      internal AvatarAutomationPeer(Avatar owner) : base(owner)
      {
      }
      protected override string GetClassNameCore()
      {
         return nameof(Avatar);
      }
      protected override AutomationControlType GetAutomationControlTypeCore()
      {
         return AutomationControlType.Image;
      }
      protected override string GetNameCore()
      {
         string name = base.GetNameCore();
         if (!string.IsNullOrEmpty(name))
         {
            return name;
         }
         return ((Avatar)Owner).DisplayName ?? string.Empty;
      }
      protected override bool IsKeyboardFocusableCore()
      {
         return false;
      }
   }
}
