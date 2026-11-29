using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
namespace UrbanUI.Showcase.Controls
{
   /// <summary>A row of color swatches. Exactly one swatch is selected.</summary>
   [TemplatePart(Name = "PART_Panel", Type = typeof(Panel))]
   public class SwatchPicker : Control
   {
      private static readonly Color[] _defaultSwatches =
      {
         Color.FromRgb(0x1A, 0xA8, 0x4E), Color.FromRgb(0x00, 0x78, 0xD4), Color.FromRgb(0x6B, 0x69, 0xD6), Color.FromRgb(0xC2, 0x39, 0xB3),
         Color.FromRgb(0xE8, 0x11, 0x23), Color.FromRgb(0xF7, 0x63, 0x0C), Color.FromRgb(0xFF, 0xB9, 0x00), Color.FromRgb(0x00, 0x99, 0xBC)
      };
      private readonly string _groupName = "swatch-" + Guid.NewGuid().ToString("N");
      private Panel _panel;
      private bool _updating;
      static SwatchPicker()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(SwatchPicker), new FrameworkPropertyMetadata(typeof(SwatchPicker)));
      }
      /// <summary>Creates a picker with the default swatches.</summary>
      public SwatchPicker()
      {
         Swatches = new List<Color>(_defaultSwatches);
      }
      #region DP: SelectedColor
      /// <summary>Identifies the <see cref="SelectedColor"/> dependency property.</summary>
      public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
         nameof(SelectedColor), typeof(Color), typeof(SwatchPicker), new FrameworkPropertyMetadata(_defaultSwatches[0], FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedColorChanged));
      /// <summary>Gets or sets the selected color.</summary>
      public Color SelectedColor
      {
         get { return (Color)GetValue(SelectedColorProperty); }
         set { SetValue(SelectedColorProperty, value); }
      }
      private static void OnSelectedColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         var picker = (SwatchPicker)d;
         picker.SyncChecked();
         picker.SelectedColorChanged?.Invoke(picker, EventArgs.Empty);
      }
      #endregion DP: SelectedColor
      /// <summary>Occurs when <see cref="SelectedColor"/> changes.</summary>
      public event EventHandler SelectedColorChanged;
      /// <summary>Gets or sets the available swatches. Set it before the template is applied.</summary>
      public IList<Color> Swatches { get; set; }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         _panel = GetTemplateChild("PART_Panel") as Panel;
         if (_panel == null)
         {
            return;
         }
         _panel.Children.Clear();
         foreach (Color color in Swatches)
         {
            var button = new RadioButton
            {
               GroupName = _groupName,
               Tag = color,
               Background = new SolidColorBrush(color),
               ToolTip = color.ToString(),
               Margin = new Thickness(0, 0, 8, 0)
            };
            button.SetResourceReference(FrameworkElement.StyleProperty, "Showcase.SwatchStyle");
            button.Checked += OnSwatchChecked;
            _panel.Children.Add(button);
         }
         SyncChecked();
      }
      private void OnSwatchChecked(object sender, RoutedEventArgs e)
      {
         if (_updating)
         {
            return;
         }
         SelectedColor = (Color)((FrameworkElement)sender).Tag;
      }
      private void SyncChecked()
      {
         if (_panel == null)
         {
            return;
         }
         _updating = true;
         try
         {
            foreach (UIElement child in _panel.Children)
            {
               var button = (ToggleButton)child;
               button.IsChecked = (Color)button.Tag == SelectedColor;
            }
         }
         finally
         {
            _updating = false;
         }
      }
   }
}
