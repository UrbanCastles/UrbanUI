using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using UrbanUI.WPF.Themes;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>Palette, typography, radii, durations and icons.</summary>
   public partial class FoundationsPage : UserControl
   {
      private static readonly string[] PaletteKeys =
      {
         UrbanResourceKeys.AccentBrush, UrbanResourceKeys.AccentHoverBrush, UrbanResourceKeys.AccentSubtleBrush, UrbanResourceKeys.SurfaceWindowBrush,
         UrbanResourceKeys.SurfacePaneBrush, UrbanResourceKeys.SurfaceLayerBrush, UrbanResourceKeys.SurfaceLayerAltBrush, UrbanResourceKeys.ControlFillBrush,
         UrbanResourceKeys.ControlStrokeBrush, UrbanResourceKeys.TextPrimaryBrush, UrbanResourceKeys.TextSecondaryBrush, UrbanResourceKeys.StatusSuccessForegroundBrush,
         UrbanResourceKeys.StatusWarningForegroundBrush, UrbanResourceKeys.StatusDangerForegroundBrush, UrbanResourceKeys.StatusInfoForegroundBrush
      };
      private readonly List<KeyValuePair<string, Geometry>> _icons = new List<KeyValuePair<string, Geometry>>();
      /// <summary>Creates the page.</summary>
      public FoundationsPage()
      {
         InitializeComponent();
         foreach (string key in PaletteKeys)
         {
            PaletteHost.Children.Add(BuildSwatch(key));
         }
         foreach (PropertyInfo property in typeof(UrbanIcons).GetProperties(BindingFlags.Public | BindingFlags.Static))
         {
            if (property.PropertyType == typeof(Geometry))
            {
               _icons.Add(new KeyValuePair<string, Geometry>(property.Name, (Geometry)property.GetValue(null)));
            }
         }
         FillIcons(string.Empty);
         IconSearch.TextChanged += (s, e) => FillIcons(IconSearch.Text);
         Loaded += OnLoaded;
      }
      private void OnLoaded(object sender, RoutedEventArgs e)
      {
         DurationText.Text = "Fast " + Milliseconds(UrbanResourceKeys.DurationFast) + "   Normal " + Milliseconds(UrbanResourceKeys.DurationNormal) + "   Slow " + Milliseconds(UrbanResourceKeys.DurationSlow);
      }
      private string Milliseconds(string key)
      {
         return TryFindResource(key) is Duration duration && duration.HasTimeSpan ? duration.TimeSpan.TotalMilliseconds + " ms" : "n/a";
      }
      private UIElement BuildSwatch(string key)
      {
         var chip = new Border { Width = 40, Height = 40, CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1) };
         chip.SetResourceReference(Border.BackgroundProperty, key);
         chip.SetResourceReference(Border.BorderBrushProperty, UrbanResourceKeys.ControlStrokeStrongBrush);
         var label = new TextBlock { Text = key.Replace("UrbanUI.Brush.", string.Empty), FontSize = 11, Margin = new Thickness(0, 6, 0, 0), TextTrimming = TextTrimming.CharacterEllipsis, Width = 112 };
         label.SetResourceReference(TextBlock.ForegroundProperty, UrbanResourceKeys.TextSecondaryBrush);
         var content = new StackPanel { Width = 112 };
         content.Children.Add(chip);
         content.Children.Add(label);
         chip.HorizontalAlignment = HorizontalAlignment.Left;
         var button = new UrbanUI.WPF.Controls.Button { Content = content, Tag = key, Margin = new Thickness(0, 0, 8, 8), Padding = new Thickness(8), ToolTip = "Copy " + key, ButtonAppearance = UrbanUI.WPF.Controls.ButtonAppearance.Transparent, CornerRadius = new CornerRadius(4) };
         button.Click += OnSwatchClick;
         return button;
      }
      private static void OnSwatchClick(object sender, RoutedEventArgs e)
      {
         try
         {
            Clipboard.SetText((string)((FrameworkElement)sender).Tag);
         }
         catch (ExternalException ex)
         {
            Trace.TraceWarning("UrbanUI.Showcase: the clipboard is busy: " + ex.Message);
         }
      }
      private void FillIcons(string filter)
      {
         IconHost.Children.Clear();
         foreach (KeyValuePair<string, Geometry> icon in _icons)
         {
            if (!string.IsNullOrWhiteSpace(filter) && icon.Key.IndexOf(filter.Trim(), StringComparison.OrdinalIgnoreCase) < 0)
            {
               continue;
            }
            var glyph = new Path { Data = icon.Value, StrokeThickness = 1.2, Width = 16, Height = 16, Stretch = Stretch.None, HorizontalAlignment = HorizontalAlignment.Center, StrokeLineJoin = PenLineJoin.Round, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            glyph.SetResourceReference(Shape.StrokeProperty, UrbanResourceKeys.TextPrimaryBrush);
            var name = new TextBlock { Text = icon.Key, FontSize = 11, Margin = new Thickness(0, 6, 0, 0), HorizontalAlignment = HorizontalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
            name.SetResourceReference(TextBlock.ForegroundProperty, UrbanResourceKeys.TextSecondaryBrush);
            var tile = new StackPanel { Width = 88, Margin = new Thickness(0, 0, 8, 12) };
            tile.Children.Add(glyph);
            tile.Children.Add(name);
            IconHost.Children.Add(tile);
         }
      }
   }
}
