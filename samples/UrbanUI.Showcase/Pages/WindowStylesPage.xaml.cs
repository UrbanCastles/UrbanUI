using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Themes;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>Opens sample windows for the title bar styles and a playground for the window border, shadow and title bar color.</summary>
   public partial class WindowStylesPage : UserControl
   {
      /// <summary>The border choices of the playground.</summary>
      public enum BorderChoice
      {
         /// <summary>The border Windows draws.</summary>
         System,
         /// <summary>The accent color, updated live with the theme.</summary>
         Accent,
         /// <summary>No border.</summary>
         Hidden,
         /// <summary>The color from the swatch picker.</summary>
         Custom
      }

      private static readonly WindowBackdropType[] ImmersiveBackdrops =
      {
         WindowBackdropType.None, WindowBackdropType.Mica, WindowBackdropType.Tabbed, WindowBackdropType.AcrylicBlur
      };

      private readonly List<UrbanWindow> _playgrounds = new List<UrbanWindow>();

      /// <summary>Creates the page.</summary>
      public WindowStylesPage()
      {
         InitializeComponent();
         ImmersiveBackdropBox.ItemsSource = ImmersiveBackdrops;
         ImmersiveBackdropBox.SelectedIndex = 0;
         ImmersiveBackgroundBox.ItemsSource = new[] { "Gradient and map", "Image brush" };
         ImmersiveBackgroundBox.SelectedIndex = 0;
         BorderBox.ItemsSource = Enum.GetValues(typeof(BorderChoice));
         BorderBox.SelectedItem = BorderChoice.System;
         BorderBox.SelectionChanged += (s, e) => ApplyToPlaygrounds();
         BorderPicker.SelectedColorChanged += (s, e) => ApplyToPlaygrounds();
         ShadowSwitch.Click += (s, e) => ApplyToPlaygrounds();
         CustomShadowSwitch.Click += (s, e) =>
         {
            // The custom shadow replaces the Windows shadow, so that switch has no effect while it is on.
            ShadowSwitch.IsEnabled = CustomShadowSwitch.IsChecked != true;
            ApplyToPlaygrounds();
         };
         ShadowPicker.SelectedColorChanged += (s, e) => ApplyToPlaygrounds();
         ShadowBlurSlider.ValueChanged += (s, e) => ApplyToPlaygrounds();
         ShadowOpacitySlider.ValueChanged += (s, e) => ApplyToPlaygrounds();
         TitleBarNone.Click += (s, e) => ApplyToPlaygrounds();
         TitleBarPicker.SelectedColorChanged += (s, e) => ApplyToPlaygrounds();
         OpenTabbed.Click += (s, e) => new TabbedSampleWindow().Show();
         OpenImmersive.Click += (s, e) => CreateImmersiveWindow().Show();
         OpenImmersiveGlass.Click += (s, e) => new ImmersiveGlassSampleWindow().Show();
         OpenPlayground.Click += (s, e) => CreatePlaygroundWindow().Show();
         bool windowsDraws = Environment.OSVersion.Version >= new Version(10, 0, 22000);
         BorderInfo.Message = windowsDraws
            ? "Windows draws the border on this system. With the shadow off or custom, the window draws it instead."
            : "The window draws the border on this system.";
      }

      /// <summary>Gets the playground windows that are open.</summary>
      public IReadOnlyList<UrbanWindow> Playgrounds => _playgrounds;

      /// <summary>Gets or sets the border choice of the playground.</summary>
      public BorderChoice Border
      {
         get => BorderBox.SelectedItem is BorderChoice choice ? choice : BorderChoice.System;
         set => BorderBox.SelectedItem = value;
      }

      /// <summary>Builds the immersive sample with the chosen backdrop and background, without showing it.</summary>
      public ImmersiveSampleWindow CreateImmersiveWindow()
      {
         var window = new ImmersiveSampleWindow();
         if (ImmersiveBackdropBox.SelectedItem is WindowBackdropType backdrop)
         {
            window.Backdrop = backdrop;
         }
         if (ImmersiveBackgroundBox.SelectedIndex == 1)
         {
            window.UseImageBrushBackground();
         }
         return window;
      }

      /// <summary>Builds a playground window with the current settings, without showing it. It follows the settings until it closes.</summary>
      public UrbanWindow CreatePlaygroundWindow()
      {
         var window = new UrbanWindow
         {
            Title = "Playground",
            Width = 520,
            Height = 340,
            Content = new TextBlock
            {
               Text = "Change the border, shadow and title bar color on the Window Styles page.",
               TextWrapping = TextWrapping.Wrap,
               Margin = new Thickness(24)
            }
         };
         _playgrounds.Add(window);
         window.Closed += (s, e) => _playgrounds.Remove(window);
         ApplyPlaygroundSettings(window);
         return window;
      }

      /// <summary>Applies the border, shadow and title bar settings to a window.</summary>
      public void ApplyPlaygroundSettings(UrbanWindow window)
      {
         if (window == null)
         {
            return;
         }
         switch (Border)
         {
            case BorderChoice.Accent:
               window.SetResourceReference(UrbanWindow.WindowBorderBrushProperty, UrbanResourceKeys.AccentBrush);
               break;
            case BorderChoice.Hidden:
               window.WindowBorderBrush = Brushes.Transparent;
               break;
            case BorderChoice.Custom:
               window.WindowBorderBrush = Frozen(BorderPicker.SelectedColor);
               break;
            default:
               window.ClearValue(UrbanWindow.WindowBorderBrushProperty);
               break;
         }
         window.ShadowColor = ShadowPicker.SelectedColor;
         window.ShadowBlurRadius = ShadowBlurSlider.Value;
         window.ShadowOpacity = ShadowOpacitySlider.Value;
         if (CustomShadowSwitch.IsChecked == true)
         {
            window.ShadowMode = WindowShadowMode.Custom;
         }
         else
         {
            window.ShadowMode = ShadowSwitch.IsChecked == false ? WindowShadowMode.None : WindowShadowMode.System;
         }
         if (TitleBarNone.IsChecked == false)
         {
            window.TitleBarBackground = Frozen(TitleBarPicker.SelectedColor);
         }
         else
         {
            window.ClearValue(UrbanWindow.TitleBarBackgroundProperty);
         }
      }

      private void ApplyToPlaygrounds()
      {
         foreach (UrbanWindow window in _playgrounds.ToArray())
         {
            ApplyPlaygroundSettings(window);
         }
      }

      private static SolidColorBrush Frozen(Color color)
      {
         var brush = new SolidColorBrush(color);
         brush.Freeze();
         return brush;
      }
   }
}
