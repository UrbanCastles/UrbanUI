using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>Live control of the window backdrop, tint and corners.</summary>
   public partial class GlassStudioPage : UserControl
   {
      private static readonly string[][] Matrix =
      {
         new[] { "High contrast, transparency off, or AllowsTransparency", "Solid", "Solid", "Solid", "Solid", "Solid", "By OS" },
         new[] { "Windows 11 22H2 and later (22621+)", "Solid", "Mica", "Mica", "Mica Alt", "Acrylic", "Honored" },
         new[] { "Windows 11 21H2 (22000-22620)", "Solid", "Mica", "Mica", "Mica", "Blur", "Honored" },
         new[] { "Windows 10 20H1-21H2 (19041-21999)", "Solid", "Solid", "Solid", "Solid", "Blur", "Square" },
         new[] { "Windows 10 1809-1909 (17763-19040)", "Solid", "Solid", "Solid", "Solid", "Blur", "Square" },
         new[] { "Windows 10 1507-1803 (10240-17762)", "Solid", "Solid", "Solid", "Solid", "Blur", "Square" },
         new[] { "Windows 7 and 8 (.NET Framework only)", "Solid", "Solid", "Solid", "Solid", "Solid", "Square" }
      };
      private static readonly string[] MatrixColumns = { "System", "None", "Auto", "Mica", "Tabbed", "Acrylic", "Corners" };
      private UrbanWindow _window;
      private bool _syncing;
      private int _windowCount;
      /// <summary>Creates the page.</summary>
      public GlassStudioPage()
      {
         InitializeComponent();
         BackdropBox.ItemsSource = Enum.GetValues(typeof(WindowBackdropType));
         CornerBox.ItemsSource = Enum.GetValues(typeof(WindowCornerPreference));
         MatrixHost.Child = BuildMatrix();
         Sync();
         BackdropBox.SelectionChanged += OnBackdropChanged;
         CornerBox.SelectionChanged += OnCornerChanged;
         AutoTint.Click += OnTintChanged;
         TintSlider.ValueChanged += OnTintChanged;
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
            BackdropBox.SelectedItem = hasWindow ? _window.Backdrop : WindowBackdropType.None;
            CornerBox.SelectedItem = hasWindow ? _window.CornerPreference : WindowCornerPreference.Default;
            bool auto = !hasWindow || double.IsNaN(_window.BackdropTintOpacity);
            AutoTint.IsChecked = auto;
            TintSlider.IsEnabled = hasWindow && !auto;
            if (hasWindow && !auto)
            {
               TintSlider.Value = _window.BackdropTintOpacity;
            }
         }
         finally
         {
            _syncing = false;
         }
         UpdateStatus();
      }
      private void UpdateStatus()
      {
         if (_window == null)
         {
            StatusBar.Message = "Open this page inside an UrbanWindow to change its material.";
            return;
         }
         StatusBar.Message = "Actual backdrop: " + _window.ActualBackdrop + (_window.IsBackdropActive ? " (active)" : " (solid fallback)")
            + ", tint " + _window.ActualBackdropTintOpacity.ToString("0.00");
      }
      private void OnBackdropChanged(object sender, SelectionChangedEventArgs e)
      {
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
         UpdateStatus();
      }
      private UIElement BuildMatrix()
      {
         var grid = new Grid();
         for (int column = 0; column < MatrixColumns.Length; column++)
         {
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = column == 0 ? new GridLength(1, GridUnitType.Star) : GridLength.Auto, MinWidth = column == 0 ? 280 : 70 });
         }
         for (int row = 0; row <= Matrix.Length; row++)
         {
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
         }
         int highlighted = SystemParameters.HighContrast ? 0 : CurrentRow();
         for (int column = 0; column < MatrixColumns.Length; column++)
         {
            grid.Children.Add(Cell(MatrixColumns[column], 0, column, true));
         }
         for (int row = 0; row < Matrix.Length; row++)
         {
            if (row == highlighted)
            {
               var band = new Border { CornerRadius = new CornerRadius(4) };
               band.SetResourceReference(Border.BackgroundProperty, "UrbanUI.Brush.Accent.Subtle");
               Grid.SetRow(band, row + 1);
               Grid.SetColumnSpan(band, MatrixColumns.Length);
               grid.Children.Add(band);
            }
            for (int column = 0; column < MatrixColumns.Length; column++)
            {
               grid.Children.Add(Cell(Matrix[row][column], row + 1, column, false));
            }
         }
         return grid;
      }
      private static int CurrentRow()
      {
         Version version = Environment.OSVersion.Version;
         if (version.Major < 10)
         {
            return 6;
         }
         int build = version.Build;
         return build >= 22621 ? 1 : build >= 22000 ? 2 : build >= 19041 ? 3 : build >= 17763 ? 4 : 5;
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
            Backdrop = _window != null && _window.Backdrop != WindowBackdropType.None ? _window.Backdrop : WindowBackdropType.Acrylic,
            Content = panel
         };
         window.SetResourceReference(System.Windows.Documents.TextElement.ForegroundProperty, "UrbanUI.Brush.Text.Primary");
         window.Show();
      }
   }
}
