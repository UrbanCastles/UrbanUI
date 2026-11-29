using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using UrbanUI.Showcase.Infrastructure;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Themes;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>Theme, accent, backdrop and motion preferences.</summary>
   public partial class SettingsPage : UserControl
   {
      private static readonly UrbanThemeMode[] Modes = { UrbanThemeMode.Dark, UrbanThemeMode.Light, UrbanThemeMode.Glass, UrbanThemeMode.System };
      private bool _syncing;
      /// <summary>Creates the page.</summary>
      public SettingsPage()
      {
         InitializeComponent();
         ModeBox.ItemsSource = Modes;
         BackdropBox.ItemsSource = Enum.GetValues(typeof(WindowBackdropType));
         VersionCard.Description = "Version " + GetVersion();
         Sync();
         ModeBox.SelectionChanged += OnModeChanged;
         AccentPicker.SelectedColorChanged += OnAccentChanged;
         BackdropBox.SelectionChanged += OnBackdropChanged;
         MotionSwitch.Click += OnMotionChanged;
         Loaded += (s, e) => Sync();
      }
      private static string GetVersion()
      {
         var attribute = typeof(SettingsPage).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
         string version = attribute == null ? "1.0.0" : attribute.InformationalVersion;
         int plus = version.IndexOf('+');
         return plus > 0 ? version.Substring(0, plus) : version;
      }
      private void Sync()
      {
         _syncing = true;
         try
         {
            ModeBox.SelectedItem = ThemeManager.Mode;
            AccentPicker.SelectedColor = ThemeManager.Accent;
            BackdropBox.SelectedItem = ShowcaseSettings.Current.Backdrop;
            MotionSwitch.IsChecked = ThemeManager.AnimationsEnabled;
         }
         finally
         {
            _syncing = false;
         }
      }
      private void OnModeChanged(object sender, SelectionChangedEventArgs e)
      {
         if (_syncing || !(ModeBox.SelectedItem is UrbanThemeMode mode))
         {
            return;
         }
         ThemeManager.ApplyTheme(mode, ThemeManager.Accent);
         ShowcaseSettings.Current.ThemeMode = mode;
         ShowcaseSettings.Current.Save();
      }
      private void OnAccentChanged(object sender, EventArgs e)
      {
         if (_syncing)
         {
            return;
         }
         Color color = AccentPicker.SelectedColor;
         ThemeManager.SetAccent(color);
         ShowcaseSettings.Current.Accent = color.ToString();
         ShowcaseSettings.Current.Save();
      }
      private void OnBackdropChanged(object sender, SelectionChangedEventArgs e)
      {
         if (_syncing || !(BackdropBox.SelectedItem is WindowBackdropType backdrop))
         {
            return;
         }
         ShowcaseSettings.Current.Backdrop = backdrop;
         ShowcaseSettings.Current.Save();
         if (Window.GetWindow(this) is UrbanWindow window)
         {
            window.Backdrop = backdrop;
         }
      }
      private void OnMotionChanged(object sender, RoutedEventArgs e)
      {
         if (_syncing)
         {
            return;
         }
         bool enabled = MotionSwitch.IsChecked == true;
         ThemeManager.AnimationsEnabled = enabled;
         ShowcaseSettings.Current.AnimationsEnabled = enabled;
         ShowcaseSettings.Current.Save();
      }
   }
}
