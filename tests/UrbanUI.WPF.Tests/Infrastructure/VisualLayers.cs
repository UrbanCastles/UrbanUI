using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace UrbanUI.WPF.Tests.Infrastructure
{
   /// <summary>An element that paints a background or fill, with its alpha after every opacity on the way to the root is applied.</summary>
   internal sealed class PaintedLayer
   {
      internal PaintedLayer(FrameworkElement element, Brush brush, double effectiveAlpha, double area, string source)
      {
         Element = element;
         Brush = brush;
         EffectiveAlpha = effectiveAlpha;
         Area = area;
         Source = source;
      }

      /// <summary>Gets the element that paints the layer.</summary>
      internal FrameworkElement Element { get; }

      /// <summary>Gets the painted brush.</summary>
      internal Brush Brush { get; }

      /// <summary>Gets the brush alpha times the opacity of the element and all its ancestors, from 0 to 1.</summary>
      internal double EffectiveAlpha { get; }

      /// <summary>Gets the laid-out area of the element in device-independent pixels.</summary>
      internal double Area { get; }

      /// <summary>Gets where the brush value comes from: a dynamic resource key, or the value source and the resource key of the brush.</summary>
      internal string Source { get; }

      public override string ToString()
      {
         string name = string.IsNullOrEmpty(Element.Name) ? "(unnamed)" : Element.Name;
         object owner = (object)Element.TemplatedParent ?? VisualTreeHelper.GetParent(Element);
         return Element.GetType().Name + " #" + name + " "
            + Element.ActualWidth.ToString("0", CultureInfo.InvariantCulture) + "x" + Element.ActualHeight.ToString("0", CultureInfo.InvariantCulture)
            + " brush=" + Describe(Brush)
            + " effAlpha=" + EffectiveAlpha.ToString("0.00", CultureInfo.InvariantCulture)
            + " src=" + Source
            + " owner=" + (owner == null ? "(none)" : owner.GetType().Name);
      }

      private static string Describe(Brush brush)
      {
         string text;
         if (brush is SolidColorBrush solid)
         {
            text = solid.Color.ToString(CultureInfo.InvariantCulture);
         }
         else if (brush is GradientBrush gradient)
         {
            text = "gradient(" + string.Join(" ", gradient.GradientStops.Select(stop => stop.Color.ToString(CultureInfo.InvariantCulture))) + ")";
         }
         else
         {
            text = brush.GetType().Name;
         }
         if (brush.Opacity != 1.0)
         {
            text += " opacity " + brush.Opacity.ToString("0.00", CultureInfo.InvariantCulture);
         }
         return text;
      }
   }

   /// <summary>
   /// Lists the painted layers of a laid-out visual tree: Panel, Border and TextBlock backgrounds and Shape fills.
   /// Control backgrounds are skipped because a control's template draws them through its own parts.
   /// Collapsed and hidden subtrees are skipped, and so are layers smaller than 5% of the root's area.
   /// </summary>
   internal static class VisualLayers
   {
      private const double MinimumAreaShare = 0.05;

      /// <summary>
      /// Returns the layers drawn underneath <paramref name="content"/>: the fill of every ancestor from <paramref name="root"/> down,
      /// and every sibling subtree drawn before the next element on that chain. The content itself is not entered.
      /// </summary>
      internal static List<PaintedLayer> BehindContent(System.Windows.Media.Visual root, System.Windows.Media.Visual content)
      {
         var chain = new List<DependencyObject>();
         for (DependencyObject current = content; current != null; current = VisualTreeHelper.GetParent(current))
         {
            chain.Add(current);
            if (ReferenceEquals(current, root))
            {
               break;
            }
         }
         if (!ReferenceEquals(chain[chain.Count - 1], root))
         {
            throw new ArgumentException("The content is not inside the root.", nameof(content));
         }
         chain.Reverse();
         var layers = new List<PaintedLayer>();
         for (int i = 0; i < chain.Count - 1; i++)
         {
            DependencyObject ancestor = chain[i];
            DependencyObject next = chain[i + 1];
            AddOwnLayer(ancestor, layers);
            int count = VisualTreeHelper.GetChildrenCount(ancestor);
            for (int c = 0; c < count; c++)
            {
               DependencyObject child = VisualTreeHelper.GetChild(ancestor, c);
               if (ReferenceEquals(child, next))
               {
                  break;
               }
               AddSubtree(child, layers);
            }
         }
         return KeepLarge(root, layers);
      }

      /// <summary>Returns every painted layer in the subtree of <paramref name="root"/>, the root included.</summary>
      internal static List<PaintedLayer> All(System.Windows.Media.Visual root)
      {
         var layers = new List<PaintedLayer>();
         AddSubtree(root, layers);
         return KeepLarge(root, layers);
      }

      private static List<PaintedLayer> KeepLarge(System.Windows.Media.Visual root, List<PaintedLayer> layers)
      {
         double rootArea = root is FrameworkElement element ? element.ActualWidth * element.ActualHeight : 0;
         return layers.Where(layer => layer.Area >= rootArea * MinimumAreaShare).ToList();
      }

      private static void AddSubtree(DependencyObject visual, List<PaintedLayer> layers)
      {
         if (visual is UIElement element && element.Visibility != Visibility.Visible)
         {
            return;
         }
         AddOwnLayer(visual, layers);
         int count = VisualTreeHelper.GetChildrenCount(visual);
         for (int i = 0; i < count; i++)
         {
            AddSubtree(VisualTreeHelper.GetChild(visual, i), layers);
         }
      }

      private static void AddOwnLayer(DependencyObject visual, List<PaintedLayer> layers)
      {
         if (!(visual is FrameworkElement element))
         {
            return;
         }
         DependencyProperty property;
         Brush brush;
         switch (element)
         {
            case Panel panel:
               property = Panel.BackgroundProperty;
               brush = panel.Background;
               break;
            case Border border:
               property = Border.BackgroundProperty;
               brush = border.Background;
               break;
            case Shape shape:
               property = Shape.FillProperty;
               brush = shape.Fill;
               break;
            case TextBlock text:
               property = TextBlock.BackgroundProperty;
               brush = text.Background;
               break;
            default:
               return;
         }
         if (brush == null)
         {
            return;
         }
         double alpha = BrushAlpha(brush) * OpacityToRoot(element);
         layers.Add(new PaintedLayer(element, brush, alpha, element.ActualWidth * element.ActualHeight, DescribeSource(element, property, brush)));
      }

      private static double BrushAlpha(Brush brush)
      {
         if (brush is SolidColorBrush solid)
         {
            return solid.Color.A / 255.0 * solid.Opacity;
         }
         if (brush is GradientBrush gradient)
         {
            double highest = gradient.GradientStops.Count == 0 ? 0 : gradient.GradientStops.Max(stop => stop.Color.A / 255.0);
            return highest * gradient.Opacity;
         }
         return brush.Opacity;
      }

      private static double OpacityToRoot(DependencyObject visual)
      {
         double opacity = 1.0;
         for (DependencyObject current = visual; current != null; current = VisualTreeHelper.GetParent(current))
         {
            if (current is UIElement element)
            {
               opacity *= element.Opacity;
            }
         }
         return opacity;
      }

      private static string DescribeSource(FrameworkElement element, DependencyProperty property, Brush brush)
      {
         object local = element.ReadLocalValue(property);
         if (local != null && local.GetType().Name == "ResourceReferenceExpression")
         {
            PropertyInfo keyProperty = local.GetType().GetProperty("ResourceKey", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            return "DynamicResource " + keyProperty?.GetValue(local);
         }
         BaseValueSource valueSource = DependencyPropertyHelper.GetValueSource(element, property).BaseValueSource;
         object key = FindKey(Application.Current?.Resources, brush) ?? FindKey(Window.GetWindow(element)?.Resources, brush);
         return valueSource + " " + (key?.ToString() ?? "(no key)");
      }

      private static object FindKey(ResourceDictionary dictionary, Brush brush)
      {
         if (dictionary == null)
         {
            return null;
         }
         // Copy the keys first: reading a deferred value replaces it in the dictionary.
         foreach (object key in dictionary.Keys.Cast<object>().ToList())
         {
            if (ReferenceEquals(dictionary[key], brush))
            {
               return key;
            }
         }
         foreach (ResourceDictionary merged in dictionary.MergedDictionaries)
         {
            object key = FindKey(merged, brush);
            if (key != null)
            {
               return key;
            }
         }
         return null;
      }
   }
}
