using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Visual
{
   /// <summary>Describes one audited render: page, theme, accent, width and DPI.</summary>
   internal sealed class AuditContext
   {
      internal AuditContext(string page, UrbanThemeMode theme, string accent, double width, double dpi, string variant = null)
      {
         Page = page;
         Theme = theme.ToString();
         Accent = accent;
         Width = width;
         Dpi = dpi;
         Variant = variant;
      }
      internal string Page { get; }
      internal string Theme { get; }
      internal string Accent { get; }
      internal double Width { get; }
      internal double Dpi { get; }
      internal string Variant { get; }
      /// <summary>Gets the render file name without extension: page-mode-accent-width-dpi, plus the variant when there is one.</summary>
      internal string FileName
      {
         get
         {
            string name = Page + "-" + Theme + "-" + Accent.TrimStart('#') + "-" + Width.ToString(CultureInfo.InvariantCulture) + "-" + Dpi.ToString(CultureInfo.InvariantCulture);
            return Variant == null ? name : name + "-" + Variant;
         }
      }
      internal Violation Create(string kind, string elementPath, string detail)
      {
         return new Violation
         {
            Page = Page,
            Theme = Theme,
            Accent = Accent,
            Width = Width,
            Dpi = Dpi,
            Kind = kind,
            ElementPath = elementPath,
            Detail = detail
         };
      }
   }
   /// <summary>One rule broken by one element in one render.</summary>
   internal sealed class Violation
   {
      internal const string ContrastKind = "Contrast";
      internal const string IconSizeKind = "IconSize";
      internal const string TruncatedKind = "Truncated";
      internal const string ZeroSizeKind = "ZeroSize";
      internal const string ClippedKind = "Clipped";
      internal const string OverlapKind = "Overlap";
      internal string Page { get; set; }
      internal string Theme { get; set; }
      internal string Accent { get; set; }
      internal double Width { get; set; }
      internal double Dpi { get; set; }
      internal string Kind { get; set; }
      internal string ElementPath { get; set; }
      internal string Detail { get; set; }
      public override string ToString()
      {
         return string.Format(CultureInfo.InvariantCulture, "{0} | {1} | {2} | {3} | {4} | {5} | {6} | {7}", Page, Theme, Accent, Width, Dpi, Kind, ElementPath, Detail);
      }
   }
   /// <summary>Visual tree helpers shared by the audits. Elements are never shown, so visibility is computed from the tree.</summary>
   internal static class AuditTree
   {
      private static readonly HashSet<Geometry> _icons = LoadIcons();
      private static HashSet<Geometry> LoadIcons()
      {
         var icons = new HashSet<Geometry>(ReferenceEqualityComparer.Instance);
         foreach (PropertyInfo property in typeof(UrbanIcons).GetProperties(BindingFlags.Public | BindingFlags.Static))
         {
            if (property.PropertyType == typeof(Geometry) && property.GetValue(null) is Geometry geometry)
            {
               icons.Add(geometry);
            }
         }
         return icons;
      }
      /// <summary>Gets whether the geometry is one of the <see cref="UrbanIcons"/> geometries (compared by reference).</summary>
      internal static bool IsUrbanIcon(Geometry geometry)
      {
         return geometry != null && _icons.Contains(geometry);
      }
      /// <summary>Gets whether an element is an icon: a <c>PathIconer</c> with data, or a <c>Path</c> drawing an UrbanIcons geometry outside a PathIconer.</summary>
      internal static bool IsIcon(DependencyObject node)
      {
         if (node is Controls.PathIconer iconer)
         {
            return iconer.DataPath != null;
         }
         return node is System.Windows.Shapes.Path path && IsUrbanIcon(path.Data) && !(path.TemplatedParent is Controls.PathIconer);
      }
      /// <summary>Gets the brush an icon draws with: the PathIconer fill, or the path stroke when it has one and the fill otherwise.</summary>
      internal static Brush IconBrush(FrameworkElement icon)
      {
         if (icon is Controls.PathIconer iconer)
         {
            return iconer.Fill;
         }
         var path = (System.Windows.Shapes.Path)icon;
         return path.Stroke != null && path.StrokeThickness > 0 ? path.Stroke : path.Fill;
      }
      /// <summary>Enumerates the visual descendants of the root, depth first, the root excluded.</summary>
      internal static IEnumerable<DependencyObject> Descendants(DependencyObject root)
      {
         var stack = new Stack<DependencyObject>();
         stack.Push(root);
         while (stack.Count > 0)
         {
            DependencyObject current = stack.Pop();
            if (!ReferenceEquals(current, root))
            {
               yield return current;
            }
            if (!(current is System.Windows.Media.Visual))
            {
               continue;
            }
            int count = VisualTreeHelper.GetChildrenCount(current);
            for (int i = count - 1; i >= 0; i--)
            {
               stack.Push(VisualTreeHelper.GetChild(current, i));
            }
         }
      }
      /// <summary>Gets whether the element and every ancestor up to the root are visible and not fully transparent.</summary>
      internal static bool IsShown(UIElement element, UIElement root)
      {
         for (DependencyObject d = element; d != null; d = VisualTreeHelper.GetParent(d))
         {
            if (d is UIElement u && (u.Visibility != Visibility.Visible || u.Opacity <= 0))
            {
               return false;
            }
            if (ReferenceEquals(d, root))
            {
               return true;
            }
         }
         return false;
      }
      /// <summary>Gets whether the element or any ancestor is disabled.</summary>
      internal static bool IsDisabled(UIElement element)
      {
         return !element.IsEnabled;
      }
      /// <summary>Gets the product of the opacities from the element up to the root.</summary>
      internal static double EffectiveOpacity(UIElement element, UIElement root)
      {
         double opacity = 1;
         for (DependencyObject d = element; d != null; d = VisualTreeHelper.GetParent(d))
         {
            if (d is UIElement u)
            {
               opacity *= u.Opacity;
            }
            if (ReferenceEquals(d, root))
            {
               break;
            }
         }
         return opacity;
      }
      /// <summary>Gets whether <paramref name="ancestor"/> is an ancestor of <paramref name="element"/> or the element itself.</summary>
      internal static bool IsAncestorOrSelf(DependencyObject ancestor, DependencyObject element)
      {
         for (DependencyObject d = element; d != null; d = VisualTreeHelper.GetParent(d))
         {
            if (ReferenceEquals(d, ancestor))
            {
               return true;
            }
         }
         return false;
      }
      /// <summary>Transforms a rectangle in element coordinates to root coordinates.</summary>
      internal static Rect ToRoot(System.Windows.Media.Visual element, System.Windows.Media.Visual root, Rect local)
      {
         if (ReferenceEquals(element, root))
         {
            return local;
         }
         return element.TransformToAncestor(root).TransformBounds(local);
      }
      /// <summary>Gets the element bounds in root coordinates.</summary>
      internal static Rect Bounds(FrameworkElement element, System.Windows.Media.Visual root)
      {
         return ToRoot(element, root, new Rect(element.RenderSize));
      }
      /// <summary>
      /// Intersects a rectangle (root coordinates) with every clip from the element up to the root: layout clips (which include
      /// <c>ClipToBounds</c>) and explicit <c>Clip</c> geometries. ScrollViewer viewports and the root edge, which acts as the
      /// window edge, are included only when asked.
      /// </summary>
      internal static Rect Clip(FrameworkElement element, FrameworkElement root, Rect rect, bool includeViewports)
      {
         Rect result = rect;
         if (includeViewports)
         {
            result.Intersect(new Rect(root.RenderSize));
         }
         for (DependencyObject d = element; d != null && !result.IsEmpty; d = VisualTreeHelper.GetParent(d))
         {
            if (d is FrameworkElement fe)
            {
               bool viewport = fe is ScrollContentPresenter;
               if (!viewport || includeViewports)
               {
                  Geometry layoutClip = LayoutInformation.GetLayoutClip(fe);
                  if (layoutClip != null && !layoutClip.IsEmpty())
                  {
                     result.Intersect(ToRoot(fe, root, layoutClip.Bounds));
                  }
               }
               if (fe.Clip != null && !fe.Clip.IsEmpty())
               {
                  result.Intersect(ToRoot(fe, root, fe.Clip.Bounds));
               }
            }
            if (ReferenceEquals(d, root))
            {
               break;
            }
         }
         return result;
      }
      /// <summary>Gets whether the element lies completely outside a ScrollViewer viewport (or outside the root).</summary>
      internal static bool IsScrolledAway(FrameworkElement element, FrameworkElement root)
      {
         Rect visible = Clip(element, root, Bounds(element, root), true);
         return visible.IsEmpty || visible.Width <= 0 || visible.Height <= 0;
      }
      /// <summary>Gets a solid color with its alpha multiplied by the brush and element opacities, or false for non-solid brushes.</summary>
      internal static bool TryGetEffectiveColor(Brush brush, double elementOpacity, out Color color)
      {
         color = default(Color);
         if (!(brush is SolidColorBrush solid))
         {
            return false;
         }
         color = solid.Color;
         color.A = (byte)Math.Round(color.A * solid.Opacity * elementOpacity);
         return true;
      }
      /// <summary>Gets the background brush an element paints itself with, if it has one.</summary>
      internal static Brush OwnBackground(DependencyObject d)
      {
         switch (d)
         {
            case Control control:
               return control.Background;
            case Panel panel:
               return panel.Background;
            case Border border:
               return border.Background;
            case TextBlock text:
               return text.Background;
            default:
               return null;
         }
      }
      /// <summary>Builds the type and name chain from below the root to the element, for example <c>GlassStudioPage/ScrollViewer/SettingsCard[Backdrop]/TextBlock[Backdrop]</c>.</summary>
      internal static string PathOf(DependencyObject element, DependencyObject root)
      {
         var parts = new List<string>();
         for (DependencyObject d = element; d != null && !ReferenceEquals(d, root); d = VisualTreeHelper.GetParent(d))
         {
            if (ReferenceEquals(d, element) || d is Control || (d is FrameworkElement fe && !string.IsNullOrEmpty(fe.Name)))
            {
               parts.Add(Label(d));
            }
         }
         parts.Reverse();
         return string.Join("/", parts);
      }
      private static string Label(DependencyObject d)
      {
         string type = d.GetType().Name;
         string tag;
         if (d is TextBlock text)
         {
            tag = text.Text;
         }
         else if (d is FrameworkElement fe && !string.IsNullOrEmpty(fe.Name))
         {
            tag = fe.Name;
         }
         else
         {
            tag = FirstString(d, "Header", "Title", "TitleText", "Text", "Content", "DisplayName");
         }
         if (string.IsNullOrWhiteSpace(tag))
         {
            return type;
         }
         string clean = tag.Replace('/', ' ').Replace('[', '(').Replace(']', ')').Replace('\r', ' ').Replace('\n', ' ').Trim();
         if (clean.Length > 28)
         {
            clean = clean.Substring(0, 28);
         }
         return type + "[" + clean + "]";
      }
      private static string FirstString(DependencyObject d, params string[] names)
      {
         foreach (string name in names)
         {
            PropertyInfo property = d.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
            if (property != null && property.PropertyType != typeof(void) && property.GetIndexParameters().Length == 0)
            {
               object value;
               try
               {
                  value = property.GetValue(d);
               }
               catch (TargetInvocationException)
               {
                  continue;
               }
               if (value is string s && !string.IsNullOrWhiteSpace(s))
               {
                  return s;
               }
            }
         }
         return null;
      }
      /// <summary>Saves a local value so it can be put back exactly, binding included.</summary>
      internal static object SaveLocal(DependencyObject d, DependencyProperty property)
      {
         return d.ReadLocalValue(property);
      }
      /// <summary>Puts back a value saved by <see cref="SaveLocal"/>.</summary>
      internal static void RestoreLocal(DependencyObject d, DependencyProperty property, object saved)
      {
         if (saved == DependencyProperty.UnsetValue)
         {
            d.ClearValue(property);
         }
         else if (saved is BindingExpressionBase expression)
         {
            BindingOperations.SetBinding(d, property, expression.ParentBindingBase);
         }
         else
         {
            d.SetValue(property, saved);
         }
      }
      /// <summary>Gets whether the element or an ancestor up to and including the nearest control carries a tooltip.</summary>
      internal static bool HasToolTip(FrameworkElement element, DependencyObject root)
      {
         for (DependencyObject d = element; d != null && !ReferenceEquals(d, root); d = VisualTreeHelper.GetParent(d))
         {
            if (d is FrameworkElement fe && fe.ToolTip != null)
            {
               return true;
            }
            if (d is Control && !ReferenceEquals(d, element))
            {
               return false;
            }
         }
         return false;
      }
      /// <summary>Gets whether the control takes input, by the audit's definition.</summary>
      internal static bool IsInteractive(DependencyObject d)
      {
         return d is ButtonBase || d is TextBoxBase || d is Selector || d is RangeBase || d is Controls.ToggleSwitch;
      }
   }
}
