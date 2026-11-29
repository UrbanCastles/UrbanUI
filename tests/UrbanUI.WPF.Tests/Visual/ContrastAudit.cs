using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Visual
{
   /// <summary>
   /// Measures WCAG contrast on rendered pixels. The root is rendered once with every checked text and icon element hidden
   /// (same layout), and each element's effective foreground is composited over the background pixels under its visible bounds.
   /// The 10th-percentile ratio is compared with the limit. Text boxes use their own resolved background instead.
   /// </summary>
   internal static class ContrastAudit
   {
      /// <summary>Body text limit.</summary>
      internal const double BodyLimit = 4.5;
      /// <summary>Large text limit: 24 DIP and up, or 18.66 DIP and up when semibold or heavier.</summary>
      internal const double LargeLimit = 3.0;
      /// <summary>Icon limit.</summary>
      internal const double IconLimit = 3.0;
      private static readonly double[] _linear = BuildLinear();
      private sealed class Check
      {
         internal FrameworkElement Element;
         internal Color Foreground;
         internal Rect Visible;
         internal double Limit;
         internal string What;
      }
      /// <summary>Audits the root as it is laid out now. The underlay, if any, is drawn under the root for the background render.</summary>
      internal static List<Violation> Run(FrameworkElement root, Brush underlay, double dpi, AuditContext context)
      {
         var violations = new List<Violation>();
         var checks = new List<Check>();
         foreach (DependencyObject node in AuditTree.Descendants(root))
         {
            bool isText = node is TextBlock text && !string.IsNullOrEmpty(text.Text);
            bool isIcon = !isText && AuditTree.IsIcon(node);
            bool isBox = node is TextBoxBase || node is PasswordBox;
            if (!isText && !isIcon && !isBox)
            {
               continue;
            }
            var element = (FrameworkElement)node;
            if (element.ActualWidth <= 0 || element.ActualHeight <= 0 || !AuditTree.IsShown(element, root) || AuditTree.IsDisabled(element))
            {
               continue;
            }
            Rect visible = AuditTree.Clip(element, root, AuditTree.ToRoot(element, root, InkRect(element)), true);
            if (visible.IsEmpty || visible.Width < 1 || visible.Height < 1)
            {
               continue;
            }
            double opacity = AuditTree.EffectiveOpacity(element, root);
            string path = AuditTree.PathOf(element, root);
            if (isBox)
            {
               CheckTextBox((Control)element, root, underlay, opacity, path, context, violations);
               continue;
            }
            Brush brush = isText ? ((TextBlock)element).Foreground : AuditTree.IconBrush(element);
            if (brush == null)
            {
               violations.Add(context.Create(Violation.ContrastKind, path, "no brush, the " + (isText ? "text" : "icon") + " is invisible"));
               continue;
            }
            if (!AuditTree.TryGetEffectiveColor(brush, opacity, out Color foreground))
            {
               violations.Add(context.Create(Violation.ContrastKind, path, "non-solid foreground (" + brush.GetType().Name + ")"));
               continue;
            }
            checks.Add(new Check
            {
               Element = element,
               Foreground = foreground,
               Visible = visible,
               Limit = isText ? TextLimit((TextBlock)element) : IconLimit,
               What = isText ? (IsLarge((TextBlock)element) ? "large text" : "text") : "icon"
            });
         }
         if (checks.Count == 0)
         {
            return violations;
         }
         RenderTargetBitmap background = RenderWithout(root, checks, underlay, dpi);
         byte[] pixels = PageRenderer.Pixels(background, out int stride);
         double scale = dpi / 96.0;
         foreach (Check check in checks)
         {
            if (!Measure(pixels, stride, background.PixelWidth, background.PixelHeight, check.Visible, scale, check.Foreground, out double ratio, out Color worst))
            {
               continue;
            }
            if (ratio < check.Limit)
            {
               violations.Add(context.Create(Violation.ContrastKind, AuditTree.PathOf(check.Element, root), string.Format(CultureInfo.InvariantCulture,
                  "{0} {1:F2} < {2:F1} (foreground {3}, background {4})", check.What, ratio, check.Limit, Hex(check.Foreground), Hex(worst))));
            }
         }
         return violations;
      }
      /// <summary>Gets the WCAG contrast ratio between two opaque colors.</summary>
      internal static double Ratio(Color a, Color b)
      {
         return ColorMath.ContrastRatio(a, b);
      }
      /// <summary>Composites a color over an opaque base.</summary>
      internal static Color Over(Color top, Color bottom)
      {
         double a = top.A / 255.0;
         return Color.FromRgb(Mix(top.R, bottom.R, a), Mix(top.G, bottom.G, a), Mix(top.B, bottom.B, a));
      }
      private static byte Mix(byte top, byte bottom, double alpha)
      {
         return (byte)Math.Round(top * alpha + bottom * (1 - alpha));
      }
      private static string Hex(Color color)
      {
         return "#" + color.A.ToString("X2") + color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2");
      }
      private static bool IsLarge(TextBlock text)
      {
         return text.FontSize >= 24 || (text.FontSize >= 18.66 && text.FontWeight.ToOpenTypeWeight() >= 600);
      }
      private static double TextLimit(TextBlock text)
      {
         return IsLarge(text) ? LargeLimit : BodyLimit;
      }
      /// <summary>Gets the part of a text block that holds text (aligned like the text), or the whole element for anything else.</summary>
      private static Rect InkRect(FrameworkElement element)
      {
         if (!(element is TextBlock text))
         {
            return new Rect(element.RenderSize);
         }
         double width = Math.Min(text.ActualWidth, Math.Max(0, text.DesiredSize.Width - text.Margin.Left - text.Margin.Right));
         double height = Math.Min(text.ActualHeight, Math.Max(0, text.DesiredSize.Height - text.Margin.Top - text.Margin.Bottom));
         double x = 0;
         if (text.TextAlignment == TextAlignment.Center)
         {
            x = (text.ActualWidth - width) / 2;
         }
         else if (text.TextAlignment == TextAlignment.Right)
         {
            x = text.ActualWidth - width;
         }
         return new Rect(x, 0, width, height);
      }
      private static RenderTargetBitmap RenderWithout(FrameworkElement root, List<Check> checks, Brush underlay, double dpi)
      {
         var saved = new List<KeyValuePair<FrameworkElement, object>>();
         foreach (Check check in checks)
         {
            saved.Add(new KeyValuePair<FrameworkElement, object>(check.Element, AuditTree.SaveLocal(check.Element, UIElement.VisibilityProperty)));
            check.Element.Visibility = Visibility.Hidden;
         }
         try
         {
            root.UpdateLayout();
            return PageRenderer.Snapshot(root, underlay, dpi);
         }
         finally
         {
            foreach (KeyValuePair<FrameworkElement, object> pair in saved)
            {
               AuditTree.RestoreLocal(pair.Key, UIElement.VisibilityProperty, pair.Value);
            }
            root.UpdateLayout();
         }
      }
      private static bool Measure(byte[] pixels, int stride, int pixelWidth, int pixelHeight, Rect visible, double scale, Color foreground, out double ratio, out Color worst)
      {
         int x0 = Math.Max(0, (int)Math.Floor(visible.Left * scale));
         int y0 = Math.Max(0, (int)Math.Floor(visible.Top * scale));
         int x1 = Math.Min(pixelWidth, (int)Math.Ceiling(visible.Right * scale));
         int y1 = Math.Min(pixelHeight, (int)Math.Ceiling(visible.Bottom * scale));
         // Skip the outer device pixel on each side: it is often an anti-aliased edge of the surface behind, not the surface itself.
         if (x1 - x0 > 4)
         {
            x0++;
            x1--;
         }
         if (y1 - y0 > 4)
         {
            y0++;
            y1--;
         }
         var samples = new List<KeyValuePair<double, int>>();
         double alpha = foreground.A / 255.0;
         for (int y = y0; y < y1; y += 2)
         {
            for (int x = x0; x < x1; x += 2)
            {
               int i = y * stride + x * 4;
               byte b = pixels[i];
               byte g = pixels[i + 1];
               byte r = pixels[i + 2];
               double back = Luminance(r, g, b);
               double front = Luminance(Mix(foreground.R, r, alpha), Mix(foreground.G, g, alpha), Mix(foreground.B, b, alpha));
               double hi = Math.Max(back, front);
               double lo = Math.Min(back, front);
               samples.Add(new KeyValuePair<double, int>((hi + 0.05) / (lo + 0.05), i));
            }
         }
         if (samples.Count == 0)
         {
            ratio = 21;
            worst = default(Color);
            return false;
         }
         samples.Sort((a, b) => a.Key.CompareTo(b.Key));
         KeyValuePair<double, int> tenth = samples[(int)(0.1 * (samples.Count - 1))];
         ratio = tenth.Key;
         worst = Color.FromRgb(pixels[tenth.Value + 2], pixels[tenth.Value + 1], pixels[tenth.Value]);
         return true;
      }
      private static void CheckTextBox(Control box, FrameworkElement root, Brush underlay, double opacity, string path, AuditContext context, List<Violation> violations)
      {
         Color background = ResolveBackground(box, root, underlay);
         if (!AuditTree.TryGetEffectiveColor(box.Foreground, opacity, out Color foreground))
         {
            violations.Add(context.Create(Violation.ContrastKind, path, "non-solid foreground (" + (box.Foreground == null ? "null" : box.Foreground.GetType().Name) + ")"));
            return;
         }
         double ratio = Ratio(Over(foreground, background), background);
         double limit = box.FontSize >= 24 || (box.FontSize >= 18.66 && box.FontWeight.ToOpenTypeWeight() >= 600) ? LargeLimit : BodyLimit;
         if (ratio < limit)
         {
            violations.Add(context.Create(Violation.ContrastKind, path, string.Format(CultureInfo.InvariantCulture,
               "text box {0:F2} < {1:F1} (foreground {2}, background {3})", ratio, limit, Hex(foreground), Hex(background))));
         }
      }
      /// <summary>Walks up from the element to the first opaque solid background and composites the translucent ones above it.</summary>
      private static Color ResolveBackground(FrameworkElement element, FrameworkElement root, Brush underlay)
      {
         var layers = new List<Color>();
         Color baseColor = Colors.White;
         bool found = false;
         for (DependencyObject d = element; d != null; d = VisualTreeHelper.GetParent(d))
         {
            if (AuditTree.OwnBackground(d) is SolidColorBrush brush && AuditTree.TryGetEffectiveColor(brush, 1, out Color color) && color.A > 0)
            {
               if (color.A == 255)
               {
                  baseColor = color;
                  found = true;
                  break;
               }
               layers.Add(color);
            }
            if (ReferenceEquals(d, root))
            {
               break;
            }
         }
         if (!found && underlay is SolidColorBrush under)
         {
            baseColor = under.Color;
         }
         for (int i = layers.Count - 1; i >= 0; i--)
         {
            baseColor = Over(layers[i], baseColor);
         }
         return baseColor;
      }
      private static double Luminance(byte r, byte g, byte b)
      {
         return 0.2126 * _linear[r] + 0.7152 * _linear[g] + 0.0722 * _linear[b];
      }
      private static double[] BuildLinear()
      {
         var table = new double[256];
         for (int i = 0; i < 256; i++)
         {
            double c = i / 255.0;
            table[i] = c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
         }
         return table;
      }
   }
}
