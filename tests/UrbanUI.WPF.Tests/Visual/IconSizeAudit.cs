using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Shapes;
namespace UrbanUI.WPF.Tests.Visual
{
   /// <summary>Checks that every rendered icon (UrbanIcons paths and PathIconers) is at most 24 DIP wide and high.</summary>
   internal static class IconSizeAudit
   {
      /// <summary>The largest icon size token, <c>UrbanUI.Size.Icon.Large</c>.</summary>
      internal const double MaxSize = 24;
      /// <summary>Audits the root as it is laid out now.</summary>
      internal static List<Violation> Run(FrameworkElement root, AuditContext context)
      {
         var violations = new List<Violation>();
         foreach (DependencyObject node in AuditTree.Descendants(root))
         {
            if (!AuditTree.IsIcon(node))
            {
               continue;
            }
            var icon = (FrameworkElement)node;
            if (icon.ActualWidth <= 0 || icon.ActualHeight <= 0 || !AuditTree.IsShown(icon, root) || AuditTree.IsScrolledAway(icon, root))
            {
               continue;
            }
            Rect local = icon is Path path ? path.RenderedGeometry.Bounds : new Rect(icon.RenderSize);
            if (local.IsEmpty)
            {
               continue;
            }
            Rect bounds = AuditTree.ToRoot(icon, root, local);
            if (bounds.Width > MaxSize + 0.5 || bounds.Height > MaxSize + 0.5)
            {
               violations.Add(context.Create(Violation.IconSizeKind, AuditTree.PathOf(icon, root),
                  string.Format(CultureInfo.InvariantCulture, "{0:F1} x {1:F1} DIP > {2}", bounds.Width, bounds.Height, MaxSize)));
            }
         }
         return violations;
      }
   }
}
