using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
namespace UrbanUI.WPF.Tests.Docs
{
   /// <summary>One fenced code block of a markdown file.</summary>
   internal sealed class DocBlock
   {
      internal DocBlock(string language, int index, int line, string code)
      {
         Language = language;
         Index = index;
         Line = line;
         Code = code;
      }
      /// <summary>Gets the language after the opening fence, for example <c>xml</c> or <c>csharp</c>.</summary>
      internal string Language { get; }
      /// <summary>Gets the 1-based position of the block among the blocks of the same language in its file.</summary>
      internal int Index { get; }
      /// <summary>Gets the 1-based line of the opening fence.</summary>
      internal int Line { get; }
      /// <summary>Gets the code between the fences.</summary>
      internal string Code { get; }
   }
   /// <summary>Finds the documentation files of the repository and reads their code blocks, sections and links.</summary>
   internal static class DocMarkdown
   {
      /// <summary>Control folders without a README: EventArgs is documented with the controls that raise its types, Marker has no public type.</summary>
      internal static readonly string[] FoldersWithoutReadme = { "EventArgs", "Marker" };
      /// <summary>The fixed sections of a control README, in order. The <c>## TypeName</c> sections sit between Scenarios and Theme tokens.</summary>
      internal static readonly string[] ReadmeSections =
      {
         "Purpose and when to use it",
         "Namespace and minimal example",
         "Scenarios",
         "Theme tokens and restyling",
         "Keyboard and accessibility",
         "Obsolete aliases",
         "Related controls"
      };
      private static readonly Regex Fence = new Regex(@"^\s*```\s*(\w*)\s*$");
      private static readonly Regex Whitespace = new Regex(@"\s+");
      /// <summary>Gets the repository root: three folders above this file's folder.</summary>
      internal static string RepositoryRoot([CallerFilePath] string sourceFile = "")
      {
         string folder = Path.GetDirectoryName(sourceFile);
         for (int i = 0; i < 3; i++)
         {
            folder = Path.GetDirectoryName(folder);
         }
         return folder;
      }
      /// <summary>Gets the folder of the doc tests, where DocSamples.xaml and DocSnippets.cs live.</summary>
      internal static string DocTestsFolder([CallerFilePath] string sourceFile = "")
      {
         return Path.GetDirectoryName(sourceFile);
      }
      /// <summary>Gets the folder of the library controls.</summary>
      internal static string ControlsFolder()
      {
         return Path.Combine(RepositoryRoot(), "src", "UrbanUI.WPF", "Controls");
      }
      /// <summary>Gets the control folders that must have a README.</summary>
      internal static IEnumerable<string> ReadmeFolders()
      {
         return Directory.GetDirectories(ControlsFolder())
            .Where(d => !FoldersWithoutReadme.Contains(Path.GetFileName(d), StringComparer.OrdinalIgnoreCase))
            .OrderBy(d => d, StringComparer.OrdinalIgnoreCase);
      }
      /// <summary>Gets every control README that exists.</summary>
      internal static IEnumerable<string> ControlReadmes()
      {
         return ReadmeFolders().Select(d => Path.Combine(d, "README.md")).Where(File.Exists);
      }
      /// <summary>Gets README.md, every guide in docs and every control README, as paths relative to the repository root with forward slashes.</summary>
      internal static IEnumerable<string> AllDocs()
      {
         string root = RepositoryRoot();
         var files = new List<string> { Path.Combine(root, "README.md") };
         string docs = Path.Combine(root, "docs");
         if (Directory.Exists(docs))
         {
            files.AddRange(Directory.GetFiles(docs, "*.md").OrderBy(f => f, StringComparer.OrdinalIgnoreCase));
         }
         files.AddRange(ControlReadmes());
         return files.Where(File.Exists).Select(Relative);
      }
      /// <summary>Gets the path relative to the repository root with forward slashes.</summary>
      internal static string Relative(string path)
      {
         string root = RepositoryRoot().TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
         return path.Substring(root.Length).Replace(Path.DirectorySeparatorChar, '/');
      }
      /// <summary>Gets the absolute path of a path relative to the repository root.</summary>
      internal static string Absolute(string relative)
      {
         return Path.Combine(RepositoryRoot(), relative.Replace('/', Path.DirectorySeparatorChar));
      }
      /// <summary>Reads the fenced code blocks of a markdown text.</summary>
      internal static List<DocBlock> Blocks(string text)
      {
         var blocks = new List<DocBlock>();
         var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
         string[] lines = SplitLines(text);
         for (int i = 0; i < lines.Length; i++)
         {
            Match open = Fence.Match(lines[i]);
            if (!open.Success)
            {
               continue;
            }
            string language = open.Groups[1].Value;
            int start = i;
            var code = new List<string>();
            for (i++; i < lines.Length && !Fence.IsMatch(lines[i]); i++)
            {
               code.Add(lines[i]);
            }
            counts.TryGetValue(language, out int count);
            counts[language] = ++count;
            blocks.Add(new DocBlock(language, count, start + 1, string.Join("\n", code)));
         }
         return blocks;
      }
      /// <summary>Splits a markdown text into its <c>## </c> sections, skipping headings inside code blocks. Text before the first one is not returned.</summary>
      internal static List<KeyValuePair<string, string>> Sections(string text)
      {
         var sections = new List<KeyValuePair<string, string>>();
         string heading = null;
         var body = new List<string>();
         bool inCode = false;
         foreach (string line in SplitLines(text))
         {
            if (Fence.IsMatch(line))
            {
               inCode = !inCode;
            }
            if (!inCode && line.StartsWith("## ", StringComparison.Ordinal))
            {
               if (heading != null)
               {
                  sections.Add(new KeyValuePair<string, string>(heading, string.Join("\n", body)));
               }
               heading = line.Substring(3).Trim();
               body.Clear();
               continue;
            }
            body.Add(line);
         }
         if (heading != null)
         {
            sections.Add(new KeyValuePair<string, string>(heading, string.Join("\n", body)));
         }
         return sections;
      }
      /// <summary>Collapses every run of whitespace to one space and trims the ends.</summary>
      internal static string Normalize(string text)
      {
         return Whitespace.Replace(text ?? string.Empty, " ").Trim();
      }
      internal static string[] SplitLines(string text)
      {
         return text.Replace("\r\n", "\n").Split('\n');
      }
   }
}
