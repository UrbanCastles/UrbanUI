using System;
using System.Collections.Generic;
using System.Diagnostics;
using UrbanUI.WPF.Diagnostics;

namespace UrbanUI.WPF.Controls.Code
{
   /// <summary>
   /// The registry of code lexers. <see cref="UrbanUI.WPF.Controls.CodeBlock.Language"/> is a name that is looked up here, so an
   /// application can add its own language with <see cref="Register"/>. Names are not case sensitive.
   /// </summary>
   public static class CodeLexers
   {
      /// <summary>The name that picks the language from the text. See <see cref="Detect"/>.</summary>
      public const string Auto = "Auto";

      /// <summary>The name of the language that adds no colors. Unknown names fall back to it.</summary>
      public const string PlainText = "PlainText";

      /// <summary>The name of XAML, which is XML with markup extensions.</summary>
      public const string Xaml = "Xaml";

      /// <summary>The name of XML.</summary>
      public const string Xml = "Xml";

      /// <summary>The name of JSON. Comments are tolerated.</summary>
      public const string Json = "Json";

      /// <summary>The name of YAML.</summary>
      public const string Yaml = "Yaml";

      private static readonly object Gate = new object();
      private static readonly Dictionary<string, Entry> Entries = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
      private static readonly List<string> Registered = new List<string>();
      private static readonly ICodeLexer Fallback = new PlainTextLexer();

      static CodeLexers()
      {
         Register(PlainText, Fallback, "text", "txt", "plain", "none");
         Register(Xaml, new XmlLexer(true), "axaml");
         Register(Xml, new XmlLexer(false), "xsd", "svg", "csproj", "props", "targets", "config");
         Register(Json, new JsonLexer(), "jsonc");
         Register(Yaml, new YamlLexer(), "yml");
      }

      /// <summary>Gets the names of the registered languages, without aliases, in the order they were added.</summary>
      public static IReadOnlyList<string> Names
      {
         get
         {
            lock (Gate)
            {
               return Registered.ToArray();
            }
         }
      }

      /// <summary>Adds a language, or replaces the lexer of an existing one.</summary>
      /// <param name="name">The language name. It becomes the value of <c>CodeBlock.Language</c> and the text of <c>ResolvedLanguage</c>.</param>
      /// <param name="lexer">The lexer. One instance serves every code block, so it must not keep state between calls.</param>
      /// <param name="aliases">Other names that select the same language.</param>
      public static void Register(string name, ICodeLexer lexer, params string[] aliases)
      {
         if (string.IsNullOrWhiteSpace(name))
         {
            throw new ArgumentException("A language needs a name.", nameof(name));
         }
         if (lexer == null)
         {
            throw new ArgumentNullException(nameof(lexer));
         }
         string canonical = name.Trim();
         if (string.Equals(canonical, Auto, StringComparison.OrdinalIgnoreCase))
         {
            throw new ArgumentException("\"" + Auto + "\" is reserved for detection.", nameof(name));
         }
         lock (Gate)
         {
            if (Registered.FindIndex(n => string.Equals(n, canonical, StringComparison.OrdinalIgnoreCase)) < 0)
            {
               Registered.Add(canonical);
            }
            var entry = new Entry(canonical, lexer);
            Entries[canonical] = entry;
            if (aliases != null)
            {
               foreach (string alias in aliases)
               {
                  if (!string.IsNullOrWhiteSpace(alias) && !string.Equals(alias.Trim(), Auto, StringComparison.OrdinalIgnoreCase))
                  {
                     Entries[alias.Trim()] = entry;
                  }
               }
            }
         }
      }

      /// <summary>Removes a language and its aliases. The built-in languages cannot be removed.</summary>
      /// <param name="name">The language name.</param>
      /// <returns>Whether a language was removed.</returns>
      public static bool Unregister(string name)
      {
         if (string.IsNullOrWhiteSpace(name))
         {
            return false;
         }
         lock (Gate)
         {
            if (!Entries.TryGetValue(name.Trim(), out Entry entry) || IsBuiltIn(entry.Name))
            {
               return false;
            }
            var keys = new List<string>();
            foreach (KeyValuePair<string, Entry> pair in Entries)
            {
               if (ReferenceEquals(pair.Value, entry))
               {
                  keys.Add(pair.Key);
               }
            }
            foreach (string key in keys)
            {
               Entries.Remove(key);
            }
            Registered.Remove(entry.Name);
            return true;
         }
      }

      /// <summary>Gets the lexer of a language name or alias, or null when there is none.</summary>
      /// <param name="name">The language name. <c>Auto</c> and null have no lexer of their own.</param>
      public static ICodeLexer Find(string name)
      {
         return Lookup(name)?.Lexer;
      }

      /// <summary>Picks the lexer for a language name. <c>Auto</c> looks at the text, and unknown names give the plain text lexer.</summary>
      /// <param name="name">The language name.</param>
      /// <param name="text">The code, used by <c>Auto</c>.</param>
      /// <param name="resolvedName">The registered name of the lexer that was picked.</param>
      public static ICodeLexer Resolve(string name, string text, out string resolvedName)
      {
         if (string.IsNullOrWhiteSpace(name) || string.Equals(name.Trim(), Auto, StringComparison.OrdinalIgnoreCase))
         {
            name = Detect(text);
         }
         Entry entry = Lookup(name) ?? Lookup(PlainText);
         resolvedName = entry.Name;
         return entry.Lexer;
      }

      /// <summary>
      /// Guesses the language of a text from its first characters: XML or XAML for markup, JSON for braces and brackets with
      /// JSON content, YAML for a document marker, a list or <c>key: value</c> lines, and plain text for anything else.
      /// </summary>
      /// <param name="text">The code.</param>
      /// <returns>The name of a registered built-in language.</returns>
      public static string Detect(string text)
      {
         if (string.IsNullOrEmpty(text))
         {
            return PlainText;
         }
         int i = 0;
         while (i < text.Length && (char.IsWhiteSpace(text[i]) || text[i] == '\uFEFF'))
         {
            i++;
         }
         if (i >= text.Length)
         {
            return PlainText;
         }
         char first = text[i];
         if (first == '<')
         {
            bool xaml = text.IndexOf("=\"{", StringComparison.Ordinal) >= 0 || text.IndexOf("='{", StringComparison.Ordinal) >= 0
               || text.IndexOf("schemas.microsoft.com/winfx", StringComparison.Ordinal) >= 0 || text.IndexOf("xmlns:x=", StringComparison.Ordinal) >= 0
               || text.IndexOf("<x:", StringComparison.Ordinal) >= 0 || text.IndexOf("urban:", StringComparison.Ordinal) >= 0;
            return xaml ? Xaml : Xml;
         }
         if (first == '{' || first == '[')
         {
            int j = i + 1;
            while (j < text.Length && char.IsWhiteSpace(text[j]))
            {
               j++;
            }
            if (j < text.Length && "\"{}[]-0123456789tfn/".IndexOf(text[j]) >= 0)
            {
               return Json;
            }
         }
         if (first == '/' && i + 1 < text.Length && (text[i + 1] == '/' || text[i + 1] == '*'))
         {
            return Json;
         }
         return LooksLikeYaml(text, i) ? Yaml : PlainText;
      }

      /// <summary>Splits text into spans with a lexer. It never throws: when the lexer fails, the text comes back as one plain span.</summary>
      /// <param name="lexer">The lexer. Null gives one plain span.</param>
      /// <param name="text">The code.</param>
      /// <returns>The spans, in order. They cover the text without gaps or overlaps.</returns>
      public static CodeSpan[] Tokenize(ICodeLexer lexer, string text)
      {
         text = text ?? string.Empty;
         var writer = new CodeSpanWriter(text.Length, text.Length / 6);
         try
         {
            (lexer ?? Fallback).Tokenize(text, writer);
            return writer.Finish();
         }
         catch (Exception ex) when (!(ex is OutOfMemoryException))
         {
            UrbanDiagnostics.Source.TraceEvent(TraceEventType.Warning, 0, "A code lexer failed and the text is shown as plain text: {0}", ex.Message);
            var plain = new CodeSpanWriter(text.Length, 1);
            plain.Add(CodeTokenKind.Plain, 0, text.Length);
            return plain.Finish();
         }
      }

      /// <summary>Splits text into spans like <see cref="Tokenize(ICodeLexer, string)"/>, but lexes only the first <paramref name="maxLength"/> characters. The rest is one plain span.</summary>
      /// <param name="lexer">The lexer. Null gives one plain span.</param>
      /// <param name="text">The code.</param>
      /// <param name="maxLength">The number of characters to lex. Zero or less means all.</param>
      public static CodeSpan[] Tokenize(ICodeLexer lexer, string text, int maxLength)
      {
         text = text ?? string.Empty;
         if (maxLength <= 0 || text.Length <= maxLength)
         {
            return Tokenize(lexer, text);
         }
         CodeSpan[] head = Tokenize(lexer, text.Substring(0, maxLength));
         int last = head.Length - 1;
         if (last >= 0 && head[last].Kind == CodeTokenKind.Plain)
         {
            head[last] = new CodeSpan(CodeTokenKind.Plain, head[last].Start, text.Length - head[last].Start);
            return head;
         }
         var all = new CodeSpan[head.Length + 1];
         Array.Copy(head, all, head.Length);
         all[head.Length] = new CodeSpan(CodeTokenKind.Plain, maxLength, text.Length - maxLength);
         return all;
      }

      private static Entry Lookup(string name)
      {
         if (string.IsNullOrWhiteSpace(name))
         {
            return null;
         }
         lock (Gate)
         {
            Entries.TryGetValue(name.Trim(), out Entry entry);
            return entry;
         }
      }

      private static bool IsBuiltIn(string name)
      {
         return string.Equals(name, PlainText, StringComparison.OrdinalIgnoreCase) || string.Equals(name, Xaml, StringComparison.OrdinalIgnoreCase)
            || string.Equals(name, Xml, StringComparison.OrdinalIgnoreCase) || string.Equals(name, Json, StringComparison.OrdinalIgnoreCase)
            || string.Equals(name, Yaml, StringComparison.OrdinalIgnoreCase);
      }

      // A document marker or a list item at the start, or a "key: value" line among the first lines.
      private static bool LooksLikeYaml(string text, int start)
      {
         if (string.CompareOrdinal(text, start, "---", 0, 3) == 0 || string.CompareOrdinal(text, start, "%YAML", 0, 5) == 0)
         {
            return true;
         }
         int position = start;
         for (int line = 0; line < 12 && position < text.Length; line++)
         {
            int end = text.IndexOf('\n', position);
            if (end < 0)
            {
               end = text.Length;
            }
            int i = position;
            while (i < end && (text[i] == ' ' || text[i] == '\t' || text[i] == '\r'))
            {
               i++;
            }
            if (i < end && text[i] != '#')
            {
               if (text[i] == '-' && i + 1 < end && text[i + 1] == ' ')
               {
                  return true;
               }
               int colon = text.IndexOf(':', i, end - i);
               if (colon > i && (colon + 1 >= end || text[colon + 1] == ' ' || text[colon + 1] == '\r') && text.IndexOf(' ', i, colon - i) < 0)
               {
                  return true;
               }
               return false;
            }
            position = end + 1;
         }
         return false;
      }

      private sealed class Entry
      {
         internal Entry(string name, ICodeLexer lexer)
         {
            Name = name;
            Lexer = lexer;
         }

         internal string Name { get; }

         internal ICodeLexer Lexer { get; }
      }
   }
}
