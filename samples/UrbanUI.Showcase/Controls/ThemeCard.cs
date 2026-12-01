using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using UrbanUI.WPF.Themes;
namespace UrbanUI.Showcase.Controls
{
   /// <summary>A selectable card that shows a <see cref="ThemeDefinition"/> as its name, details and color swatches.</summary>
   public class ThemeCard : System.Windows.Controls.Button
   {
      private static readonly Dictionary<UrbanThemeMode, ResourceDictionary> _palettes = new Dictionary<UrbanThemeMode, ResourceDictionary>();
      /// <summary>Creates a card for a theme.</summary>
      public ThemeCard(ThemeDefinition definition)
      {
         Definition = definition ?? throw new ArgumentNullException(nameof(definition));
         Width = 220;
         Margin = new Thickness(0, 0, 12, 12);
         Padding = new Thickness(12);
         HorizontalContentAlignment = HorizontalAlignment.Stretch;
         Content = BuildContent(definition);
      }
      /// <summary>Gets the theme this card shows.</summary>
      public ThemeDefinition Definition { get; }
      private static UIElement BuildContent(ThemeDefinition definition)
      {
         var swatches = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };
         foreach (Color color in new[] { Pick(definition, "Surface.Window"), Pick(definition, "Surface.Layer"), Pick(definition, "Text.Primary"), definition.Accent ?? Pick(definition, "Accent") })
         {
            swatches.Children.Add(new Border
            {
               Width = 28,
               Height = 28,
               Margin = new Thickness(0, 0, 6, 0),
               CornerRadius = new CornerRadius(4),
               BorderThickness = new Thickness(1),
               BorderBrush = new SolidColorBrush(Color.FromArgb(0x60, 0x80, 0x80, 0x80)),
               Background = new SolidColorBrush(color)
            });
         }
         var panel = new StackPanel();
         panel.Children.Add(swatches);
         panel.Children.Add(new TextBlock { Text = definition.Name, FontWeight = FontWeights.SemiBold });
         panel.Children.Add(new TextBlock { Text = definition.Details, TextWrapping = TextWrapping.Wrap, Opacity = 0.7, FontSize = 12 });
         return panel;
      }
      private static Color Pick(ThemeDefinition definition, string token)
      {
         if (definition.Tokens.TryGetValue(token, out Color color))
         {
            return color;
         }
         if (!_palettes.TryGetValue(definition.BaseMode, out ResourceDictionary palette))
         {
            palette = new ResourceDictionary { Source = new Uri("pack://application:,,,/UrbanUI.WPF;component/Themes/Palettes/" + definition.BaseMode + ".xaml", UriKind.Absolute) };
            _palettes[definition.BaseMode] = palette;
         }
         return palette["UrbanUI.Color." + token] is Color fromPalette ? fromPalette : Colors.Gray;
      }
   }
}