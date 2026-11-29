using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Themes;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>Live control of the window backdrop, tint and corners.</summary>
   public partial class GlassStudioPage : UserControl
   {
      private const double LowTintLimit = 0.4;
      /// <summary>The materials of the fallback matrix, in column order.</summary>
      internal static readonly WindowBackdropType[] MatrixMaterials =
      {
         WindowBackdropType.None, WindowBackdropType.Auto, WindowBackdropType.Mica, WindowBackdropType.Tabbed,
         WindowBackdropType.Acrylic, WindowBackdropType.AcrylicBlur, WindowBackdropType.Blur, WindowBackdropType.Transparent
      };
      private static readonly string[] MatrixColumns = { "System", "None", "Auto", "Mica", "Tabbed", "Acrylic", "Acrylic blur", "Blur", "Transparent", "Corners" };
      /// <summary>What each material becomes on each system, one row per system. Cells follow <see cref="MatrixMaterials"/>.</summary>
      internal static IReadOnlyList<FallbackRow> FallbackRows { get; } = new[]
      {
         new FallbackRow("High contrast, transparency off, or AllowsTransparency", "10.0.22621", true, "By OS",
                         "Solid", "Solid", "Solid", "Solid", "Solid", "Solid", "Solid", "Solid"),
         new FallbackRow("Windows 11 22H2 and later (22621+)", "10.0.22621", false, "Honored",
                         "Solid", "Mica", "Mica", "Mica Alt", "Acrylic", "Acrylic blur", "Blur", "Transparent"),
         new FallbackRow("Windows 11 21H2 (22000-22620)", "10.0.22000", false, "Honored",
                         "Solid", "Mica", "Mica", "Mica", "Blur", "Acrylic blur", "Blur", "Transparent"),
         new FallbackRow("Windows 10 20H1-21H2 (19041-21999)", "10.0.19041", false, "Square",
                         "Solid", "Solid", "Solid", "Solid", "Blur", "Acrylic blur", "Blur", "Transparent"),
         new FallbackRow("Windows 10 1809-1909 (17763-19040)", "10.0.17763", false, "Square",
                         "Solid", "Solid", "Solid", "Solid", "Blur", "Acrylic blur", "Blur", "Transparent"),
         new FallbackRow("Windows 10 1803 (17134-17762)", "10.0.17134", false, "Square",
                         "Solid", "Solid", "Solid", "Solid", "Blur", "Acrylic blur", "Blur", "Transparent"),
         new FallbackRow("Windows 10 1507-1709 (10240-17133)", "10.0.10240", false, "Square",
                         "Solid", "Solid", "Solid", "Solid", "Blur", "Blur", "Blur", "Transparent"),
         new FallbackRow("Windows 7 and 8 (.NET Framework only)", "6.1.7601", false, "Square",
                         "Solid", "Solid", "Solid", "Solid", "Solid", "Solid", "Solid", "Solid")
      };
      private static readonly Color[] TintSwatches =
      {
         Color.FromRgb(0x20, 0x20, 0x20), Color.FromRgb(0x0B, 0x1A, 0x2E), Color.FromRgb(0xF3, 0xF3, 0xF3),
         Color.FromRgb(0x0B, 0x3D, 0x5C), Color.FromRgb(0x3B, 0x1F, 0x4A), Color.FromRgb(0x4A, 0x1F, 0x14)
      };
      private UrbanWindow _window;
      private bool _syncing;
      private int _windowCount;
      /// <summary>Creates the page.</summary>
      public GlassStudioPage()
      {
         InitializeComponent();
         BackdropBox.ItemsSource = Enum.GetValues(typeof(WindowBackdropType));
         CornerBox.ItemsSource = Enum.GetValues(typeof(WindowCornerPreference));
         var swatches = new List<Color>(TintSwatches) { ThemeManager.Accent };
         TintPicker.Swatches = swatches;
         TintPicker.SelectedColor = swatches[0];
         MatrixHost.Child = BuildMatrix();
         Sync();
         BackdropBox.SelectionChanged += OnBackdropChanged;
         CornerBox.SelectionChanged += OnCornerChanged;
         AutoTint.Click += OnTintChanged;
         TintSlider.ValueChanged += OnTintChanged;
         ThemeTint.Click += OnTintColorChanged;
         TintPicker.SelectedColorChanged += OnTintColorChanged;
         Loaded += OnLoaded;
         Unloaded += OnUnloaded;
      }
      private void OnLoaded(object sender, RoutedEventArgs e)
      {
         Attach(Window.GetWindow(this) as UrbanWindow);
      }
      private void OnUnloaded(object sender, RoutedEventArgs e)
      {
         Attach(null);
      }
      private void Attach(UrbanWindow window)
      {
         if (_window != null)
         {
            DependencyPropertyDescriptor.FromProperty(UrbanWindow.ActualBackdropProperty, typeof(UrbanWindow)).RemoveValueChanged(_window, OnActualChanged);
         }
         _window = window;
         if (_window != null)
         {
            DependencyPropertyDescriptor.FromProperty(UrbanWindow.ActualBackdropProperty, typeof(UrbanWindow)).AddValueChanged(_window, OnActualChanged);
         }
         Sync();
      }
      private void OnActualChanged(object sender, EventArgs e)
      {
         UpdateStatus();
      }
      private void Sync()
      {
         _syncing = true;
         try
         {
            bool hasWindow = _window != null;
            BackdropBox.IsEnabled = hasWindow;
            CornerBox.IsEnabled = hasWindow;
            AutoTint.IsEnabled = hasWindow;
            TintSlider.IsEnabled = hasWindow;
            ThemeTint.IsEnabled = hasWindow;
            BackdropBox.SelectedItem = hasWindow ? _window.Backdrop : WindowBackdropType.None;
            CornerBox.SelectedItem = hasWindow ? _window.CornerPreference : WindowCornerPreference.Default;
            bool auto = !hasWindow || double.IsNaN(_window.BackdropTintOpacity);
            AutoTint.IsChecked = auto;
            TintSlider.IsEnabled = hasWindow && !auto;
            if (hasWindow && !auto)
            {
               TintSlider.Value = _window.BackdropTintOpacity;
            }
            bool themeTint = !hasWindow || _window.BackdropTint == null;
            ThemeTint.IsChecked = themeTint;
            TintPicker.IsEnabled = hasWindow && !themeTint;
            if (!themeTint && _window.BackdropTint is SolidColorBrush custom)
            {
               TintPicker.SelectedColor = custom.Color;
            }
         }
         finally
         {
            _syncing = false;
         }
         UpdateHints();
         UpdateStatus();
      }
      private void UpdateHints()
      {
         var selected = BackdropBox.SelectedItem is WindowBackdropType value ? value : WindowBackdropType.None;
         BackdropHint.Text = Hint(selected);
         bool low = _window != null && AutoTint.IsChecked != true && TintSlider.Value < LowTintLimit;
         TintWarning.Visibility = low ? Visibility.Visible : Visibility.Collapsed;
      }
      private static string Hint(WindowBackdropType backdrop)
      {
         switch (backdrop)
         {
            case WindowBackdropType.AcrylicBlur:
               return "See-through acrylic with your tint. Stays on when the window is inactive. Shows a lighter blur while you drag or resize.";
            case WindowBackdropType.Blur:
               return "Plain blur of what is behind the window.";
            case WindowBackdropType.Transparent:
               return "Clear glass without blur. Raise the tint for readable text.";
            case WindowBackdropType.Mica:
            case WindowBackdropType.Tabbed:
               return "Wallpaper-tinted system material. Goes flat when the window is inactive.";
            case WindowBackdropType.Acrylic:
               return "System acrylic on Windows 11. Goes solid when the window is inactive.";
            case WindowBackdropType.Auto:
               return "Mica where Windows supports it, the solid theme surface elsewhere.";
            default:
               return "The solid theme surface, with no material.";
         }
      }
      private static bool IsAccentMaterial(WindowBackdropType backdrop)
      {
         return backdrop == WindowBackdropType.AcrylicBlur || backdrop == WindowBackdropType.Blur || backdrop == WindowBackdropType.Transparent;
      }
      private void UpdateStatus()
      {
         if (_window == null)
         {
            StatusBar.Message = "Open this page inside an UrbanWindow to change its material.";
            return;
         }
         string tint = _window.BackdropTint is SolidColorBrush custom ? custom.Color.ToString() : "theme surface";
         string message = "Requested " + _window.Backdrop + ", actual " + _window.ActualBackdrop + (_window.IsBackdropActive ? " (active)" : " (solid fallback)")
            + ", tint " + tint + " at " + _window.ActualBackdropTintOpacity.ToString("0.00");
         if (_window.IsBackdropActive)
         {
            message += IsAccentMaterial(_window.ActualBackdrop) ? ", inactive: stays glass" : ", inactive: system fallback";
         }
         StatusBar.Message = message;
      }
      private void OnBackdropChanged(object sender, SelectionChangedEventArgs e)
      {
         UpdateHints();
         if (_syncing || _window == null || !(BackdropBox.SelectedItem is WindowBackdropType value))
         {
            return;
         }
         _window.Backdrop = value;
         Dispatcher.BeginInvoke(new Action(UpdateStatus), System.Windows.Threading.DispatcherPriority.Background);
      }
      private void OnCornerChanged(object sender, SelectionChangedEventArgs e)
      {
         if (_syncing || _window == null || !(CornerBox.SelectedItem is WindowCornerPreference value))
         {
            return;
         }
         _window.CornerPreference = value;
      }
      private void OnTintChanged(object sender, RoutedEventArgs e)
      {
         if (_syncing || _window == null)
         {
            return;
         }
         bool auto = AutoTint.IsChecked == true;
         TintSlider.IsEnabled = !auto;
         _window.BackdropTintOpacity = auto ? double.NaN : TintSlider.Value;
         UpdateHints();
         UpdateStatus();
      }
      private void OnTintColorChanged(object sender, EventArgs e)
      {
         if (_syncing || _window == null)
         {
            return;
         }
         bool themeTint = ThemeTint.IsChecked == true;
         TintPicker.IsEnabled = !themeTint;
         if (themeTint)
         {
            _window.BackdropTint = null;
         }
         else
         {
            var brush = new SolidColorBrush(TintPicker.SelectedColor);
            brush.Freeze();
            _window.BackdropTint = brush;
         }
         UpdateStatus();
      }
      private UIElement BuildMatrix()
      {
         var grid = new Grid();
         for (int column = 0; column < MatrixColumns.Length; column++)
         {
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = column == 0 ? new GridLength(1, GridUnitType.Star) : GridLength.Auto, MinWidth = column == 0 ? 220 : 64 });
         }
         for (int row = 0; row <= FallbackRows.Count; row++)
         {
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
         }
         int highlighted = SystemParameters.HighContrast ? 0 : RowFor(Environment.OSVersion.Version);
         for (int column = 0; column < MatrixColumns.Length; column++)
         {
            grid.Children.Add(Cell(MatrixColumns[column], 0, column, true));
         }
         for (int row = 0; row < FallbackRows.Count; row++)
         {
            if (row == highlighted)
            {
               var band = new Border { CornerRadius = new CornerRadius(4) };
               band.SetResourceReference(Border.BackgroundProperty, "UrbanUI.Brush.Accent.Subtle");
               Grid.SetRow(band, row + 1);
               Grid.SetColumnSpan(band, MatrixColumns.Length);
               grid.Children.Add(band);
            }
            FallbackRow data = FallbackRows[row];
            grid.Children.Add(Cell(data.Label, row + 1, 0, false));
            for (int cell = 0; cell < data.Cells.Count; cell++)
            {
               grid.Children.Add(Cell(data.Cells[cell], row + 1, cell + 1, false));
            }
            grid.Children.Add(Cell(data.Corners, row + 1, MatrixColumns.Length - 1, false));
         }
         return grid;
      }
      /// <summary>Gets the index in <see cref="FallbackRows"/> of the row that describes the given Windows version.</summary>
      internal static int RowFor(Version version)
      {
         if (version.Major < 10)
         {
            return 7;
         }
         int build = version.Build;
         return build >= 22621 ? 1 : build >= 22000 ? 2 : build >= 19041 ? 3 : build >= 17763 ? 4 : build >= 17134 ? 5 : 6;
      }
      private static TextBlock Cell(string text, int row, int column, bool header)
      {
         var block = new TextBlock { Text = text, Margin = new Thickness(8, 6, 8, 6), TextWrapping = TextWrapping.Wrap, FontWeight = header ? FontWeights.SemiBold : FontWeights.Normal };
         block.SetResourceReference(TextBlock.ForegroundProperty, header ? "UrbanUI.Brush.Text.Secondary" : "UrbanUI.Brush.Text.Primary");
         Grid.SetRow(block, row);
         Grid.SetColumn(block, column);
         return block;
      }
      private void OnOpenWindow(object sender, RoutedEventArgs e)
      {
         _windowCount++;
         var panel = new StackPanel { Margin = new Thickness(24) };
         panel.Children.Add(new TextBlock { Text = "Glass window " + _windowCount, FontSize = 20, FontWeight = FontWeights.SemiBold });
         panel.Children.Add(new TextBlock { Text = "This window has its own backdrop and chrome.", Margin = new Thickness(0, 6, 0, 0), Opacity = 0.8 });
         var window = new UrbanWindow
         {
            Title = "Glass window " + _windowCount,
            Width = 560,
            Height = 360,
            Backdrop = _window != null && _window.Backdrop != WindowBackdropType.None ? _window.Backdrop : WindowBackdropType.AcrylicBlur,
            Content = panel
         };
         if (_window != null)
         {
            window.BackdropTint = _window.BackdropTint;
            window.BackdropTintOpacity = _window.BackdropTintOpacity;
         }
         window.SetResourceReference(System.Windows.Documents.TextElement.ForegroundProperty, "UrbanUI.Brush.Text.Primary");
         window.Show();
      }
      private void OnOpenSample(object sender, RoutedEventArgs e)
      {
         new GlassSampleWindow().Show();
      }
      /// <summary>One system row of the fallback matrix.</summary>
      internal sealed class FallbackRow
      {
         internal FallbackRow(string label, string os, bool isOverride, string corners, params string[] cells)
         {
            Label = label;
            Os = Version.Parse(os);
            IsOverride = isOverride;
            Corners = corners;
            Cells = cells;
         }
         /// <summary>Gets the system the row describes.</summary>
         internal string Label { get; }
         /// <summary>Gets a Windows version inside the row's range.</summary>
         internal Version Os { get; }
         /// <summary>Gets whether the row is the high contrast, transparency off or AllowsTransparency override.</summary>
         internal bool IsOverride { get; }
         /// <summary>Gets the result for each material in <see cref="MatrixMaterials"/>.</summary>
         internal IReadOnlyList<string> Cells { get; }
         /// <summary>Gets how the corner preference is handled.</summary>
         internal string Corners { get; }
      }
   }
}
