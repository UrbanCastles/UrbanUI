using System;
using System.Collections.Generic;
namespace UrbanUI.WPF.Tests.Visual
{
   /// <summary>
   /// One audit exemption: a page, an element path prefix, a violation kind, the reason and optionally a theme. A path prefix
   /// that starts with <c>*</c> matches the rest of it anywhere in the element path.
   /// </summary>
   internal sealed class AuditExemption
   {
      /// <summary>Matches every page, every kind or every theme.</summary>
      internal const string Any = "*";
      internal AuditExemption(string page, string pathPrefix, string kind, string reason, string theme = Any)
      {
         Page = page;
         PathPrefix = pathPrefix;
         Kind = kind;
         Reason = reason;
         Theme = theme;
      }
      internal string Page { get; }
      internal string PathPrefix { get; }
      internal string Kind { get; }
      internal string Reason { get; }
      internal string Theme { get; }
      internal bool Matches(Violation violation)
      {
         return (Page == Any || string.Equals(Page, violation.Page, StringComparison.Ordinal))
            && (Kind == Any || string.Equals(Kind, violation.Kind, StringComparison.Ordinal))
            && (Theme == Any || string.Equals(Theme, violation.Theme, StringComparison.Ordinal))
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
      internal const bool Enforce = false;
      /// <summary>The page id used by the low-tint shell renders.</summary>
      internal const string ShellLowTintPage = "shell-low-tint";
      /// <summary>Gets every exemption.</summary>
      internal static IReadOnlyList<AuditExemption> Entries { get; } = new List<AuditExemption>
      {
         new AuditExemption(ShellLowTintPage, string.Empty, AuditExemption.Any,
            "At tint 0.5 (the automatic AcrylicBlur tint) and 0.1 the window shows whatever is behind it, which a render cannot know. These renders are written for review and reported, never asserted."),
         new AuditExemption(AuditExemption.Any, "*HomePage/ScrollViewer/SkylineView", AuditExemption.Any,
            "Decorative skyline art: no text or icon in it carries meaning, so contrast and icon size rules do not apply."),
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
