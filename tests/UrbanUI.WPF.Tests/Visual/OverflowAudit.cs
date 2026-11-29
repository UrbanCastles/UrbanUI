using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace UrbanUI.WPF.Tests.Visual
{
   /// <summary>
   /// Finds truncated single-line text without a tooltip, text or content with zero size, interactive controls cut by a
   /// clip that is not a ScrollViewer viewport, and interactive controls that overlap. Elements scrolled out of a viewport are skipped.
   /// </summary>
   internal static class OverflowAudit
   {
      /// <summary>Audits the root as it is laid out now.</summary>
      internal static List<Violation> Run(FrameworkElement root, AuditContext context)
      {
         var violations = new List<Violation>();
         var zeroReported = new HashSet<DependencyObject>();
         var interactive = new List<KeyValuePair<FrameworkElement, Rect>>();
         foreach (DependencyObject node in AuditTree.Descendants(root))
         {
            if (!(node is FrameworkElement element) || !AuditTree.IsShown(element, root))
            {
               continue;
            }
            if (HasTextOrContent(element) && (element.ActualWidth <= 0 || element.ActualHeight <= 0))
            {
               ReportZeroSize(element, root, context, zeroReported, violations);
               continue;
            }
            if (element.ActualWidth <= 0 || element.ActualHeight <= 0 || AuditTree.IsScrolledAway(element, root))
            {
               continue;
            }
            if (element is TextBlock text && text.TextWrapping == TextWrapping.NoWrap && !string.IsNullOrEmpty(text.Text))
            {
               CheckTruncation(text, root, context, violations);
            }
            if (AuditTree.IsInteractive(element))
            {
               Rect bounds = AuditTree.Bounds(element, root);
               Rect unclipped = AuditTree.Clip(element, root, bounds, false);
               if (unclipped.IsEmpty || unclipped.Width < bounds.Width - 1 || unclipped.Height < bounds.Height - 1)
               {
                  violations.Add(context.Create(Violation.ClippedKind, AuditTree.PathOf(element, root), string.Format(CultureInfo.InvariantCulture,
                     "{0:F0} x {1:F0} DIP shown of {2:F0} x {3:F0}", unclipped.IsEmpty ? 0 : unclipped.Width, unclipped.IsEmpty ? 0 : unclipped.Height, bounds.Width, bounds.Height)));
               }
               interactive.Add(new KeyValuePair<FrameworkElement, Rect>(element, AuditTree.Clip(element, root, bounds, true)));
            }
         }
         for (int i = 0; i < interactive.Count; i++)
         {
            for (int j = i + 1; j < interactive.Count; j++)
            {
               FrameworkElement a = interactive[i].Key;
               FrameworkElement b = interactive[j].Key;
               if (AuditTree.IsAncestorOrSelf(a, b) || AuditTree.IsAncestorOrSelf(b, a))
               {
                  continue;
               }
               Rect overlap = Rect.Intersect(interactive[i].Value, interactive[j].Value);
               if (!overlap.IsEmpty && overlap.Width > 1 && overlap.Height > 1)
               {
                  violations.Add(context.Create(Violation.OverlapKind, AuditTree.PathOf(a, root), string.Format(CultureInfo.InvariantCulture,
                     "overlaps {0} by {1:F0} x {2:F0} DIP", AuditTree.PathOf(b, root), overlap.Width, overlap.Height)));
               }
            }
         }
         return violations;
      }
      private static bool HasTextOrContent(FrameworkElement element)
      {
         if (element is TextBlock text)
         {
            return !string.IsNullOrEmpty(text.Text);
         }
         if (element is ContentControl control)
         {
            return control.Content != null && !(control.Content is string s && s.Length == 0);
         }
         return false;
      }
      private static void ReportZeroSize(FrameworkElement element, FrameworkElement root, AuditContext context, HashSet<DependencyObject> reported, List<Violation> violations)
      {
         FrameworkElement top = element;
         for (DependencyObject d = VisualTreeHelper.GetParent(element); d != null && !ReferenceEquals(d, root); d = VisualTreeHelper.GetParent(d))
         {
            if (d is FrameworkElement fe && (fe.ActualWidth <= 0 || fe.ActualHeight <= 0))
            {
               top = fe;
            }
         }
         if (!reported.Add(top))
         {
            return;
         }
         string what = element is TextBlock text ? "text '" + text.Text + "'" : "content";
         violations.Add(context.Create(Violation.ZeroSizeKind, AuditTree.PathOf(top, root), string.Format(CultureInfo.InvariantCulture,
            "{0:F0} x {1:F0} DIP but holds {2}", top.ActualWidth, top.ActualHeight, what)));
      }
      private static void CheckTruncation(TextBlock text, FrameworkElement root, AuditContext context, List<Violation> violations)
      {
         var typeface = new Typeface(text.FontFamily, text.FontStyle, text.FontWeight, text.FontStretch);
         var formatted = new FormattedText(text.Text, CultureInfo.CurrentUICulture, text.FlowDirection, typeface, text.FontSize, Brushes.Black, 1.0);
         double needed = formatted.Width + text.Padding.Left + text.Padding.Right;
         Rect bounds = AuditTree.Bounds(text, root);
         Rect shown = AuditTree.Clip(text, root, bounds, false);
         double scale = text.ActualWidth > 0 ? bounds.Width / text.ActualWidth : 1;
         double available = Math.Min(text.ActualWidth, shown.IsEmpty ? 0 : shown.Width / scale);
         if (needed > available + 1 && !AuditTree.HasToolTip(text, root))
         {
            violations.Add(context.Create(Violation.TruncatedKind, AuditTree.PathOf(text, root), string.Format(CultureInfo.InvariantCulture,
               "needs {0:F0} DIP, has {1:F0}", needed, available)));
         }
      }
   }
}
