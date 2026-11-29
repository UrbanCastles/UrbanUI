using System;
using System.Collections.Generic;
namespace UrbanUI.WPF.Tests.Visual
{
   /// <summary>
   /// One audit exemption: a page, an element path prefix, a violation kind, the reason, and optionally a theme and a piece of the
   /// violation detail. A path prefix that starts with <c>*</c> matches the rest of it anywhere in the element path.
   /// </summary>
   internal sealed class AuditExemption
   {
      /// <summary>Matches every page, every kind or every theme.</summary>
      internal const string Any = "*";
      internal AuditExemption(string page, string pathPrefix, string kind, string reason, string theme = Any, string detail = null)
      {
         Page = page;
         PathPrefix = pathPrefix;
         Kind = kind;
         Reason = reason;
         Theme = theme;
         Detail = detail;
      }
      internal string Page { get; }
      internal string PathPrefix { get; }
      internal string Kind { get; }
      internal string Reason { get; }
      internal string Theme { get; }
      internal string Detail { get; }
      internal bool Matches(Violation violation)
      {
         return (Page == Any || string.Equals(Page, violation.Page, StringComparison.Ordinal))
            && (Kind == Any || string.Equals(Kind, violation.Kind, StringComparison.Ordinal))
            && (Theme == Any || string.Equals(Theme, violation.Theme, StringComparison.Ordinal))
            && (Detail == null || violation.Detail.IndexOf(Detail, StringComparison.Ordinal) >= 0)
            && MatchesPath(violation.ElementPath);
      }
      private bool MatchesPath(string path)
      {
         if (PathPrefix.StartsWith(Any, StringComparison.Ordinal))
         {
            return path.IndexOf(PathPrefix.Substring(1), StringComparison.Ordinal) >= 0;
         }
         return path.StartsWith(PathPrefix, StringComparison.Ordinal);
      }
   }
   /// <summary>The elements the visual audit does not hold to its rules, each with the reason.</summary>
   internal static class AuditExemptions
   {
      /// <summary>When false, the asserting audit tests report violations as inconclusive instead of failing.</summary>
      internal const bool Enforce = true;
      /// <summary>The page id used by the low-tint shell renders.</summary>
      internal const string ShellLowTintPage = "shell-low-tint";
      /// <summary>Gets every exemption.</summary>
      internal static IReadOnlyList<AuditExemption> Entries { get; } = new List<AuditExemption>
      {
         new AuditExemption(ShellLowTintPage, string.Empty, AuditExemption.Any,
            "At tint 0.5 (the automatic AcrylicBlur tint) and 0.1 the window shows whatever is behind it, which a render cannot know. These renders are written for review and reported, never asserted."),
         new AuditExemption(AuditExemption.Any, "*HomePage/ScrollViewer/SkylineView", AuditExemption.Any,
            "Decorative skyline art: no text or icon in it carries meaning, so contrast and icon size rules do not apply."),
         new AuditExemption(AuditExemption.Any, string.Empty, Violation.ContrastKind,
            "The HighContrast palette maps the accent to the system Highlight pair. The test machine is not in a high contrast theme, so that pair is the standard HighlightText #FFFFFF on Highlight #0078D7, which is 4.499:1. A real high contrast theme supplies its own pair and the library cannot change it.",
            "HighContrast", "(foreground #FFFFFFFF, background #FF0078D7)"),
      };
      /// <summary>Gets the exemption that covers the violation, or null.</summary>
      internal static AuditExemption Find(Violation violation)
      {
         foreach (AuditExemption entry in Entries)
         {
            if (entry.Matches(violation))
            {
               return entry;
            }
         }
         return null;
      }
   }
}
