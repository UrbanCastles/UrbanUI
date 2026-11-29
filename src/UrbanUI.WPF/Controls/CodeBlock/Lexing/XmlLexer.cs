using System;

namespace UrbanUI.WPF.Controls.Code
{
   /// <summary>Lexer for XML and, with markup extensions turned on, XAML. It reads the text in one pass and never throws.</summary>
   internal sealed class XmlLexer : ICodeLexer
   {
      private const int MaxMarkupDepth = 16;
      private readonly bool _markupExtensions;

      internal XmlLexer(bool markupExtensions)
      {
         _markupExtensions = markupExtensions;
      }

      public void Tokenize(string text, CodeSpanWriter output)
      {
         int length = text.Length;
         int i = 0;
         while (i < length)
         {
            char c = text[i];
            if (c == '<')
            {
               i = ReadMarkup(text, i, output);
            }
            else if (c == '&')
            {
               int end = EntityEnd(text, i, length);
               if (end > i)
               {
                  output.Add(CodeTokenKind.Entity, i, end - i);
                  i = end;
               }
               else
               {
                  output.Add(CodeTokenKind.Plain, i, 1);
                  i++;
               }
            }
            else
            {
               int next = i + 1;
               while (next < length && text[next] != '<' && text[next] != '&')
               {
                  next++;
               }
               output.Add(CodeTokenKind.Plain, i, next - i);
               i = next;
            }
         }
      }

      private int ReadMarkup(string text, int start, CodeSpanWriter output)
      {
         int length = text.Length;
         if (Starts(text, start, "<!--"))
         {
            int close = text.IndexOf("-->", start + 4, StringComparison.Ordinal);
            int end = close < 0 ? length : close + 3;
            output.Add(CodeTokenKind.Comment, start, end - start);
            return end;
         }
         if (Starts(text, start, "<![CDATA["))
         {
            output.Add(CodeTokenKind.Keyword, start, 9);
            int close = text.IndexOf("]]>", start + 9, StringComparison.Ordinal);
            if (close < 0)
            {
               output.Add(CodeTokenKind.Plain, start + 9, length - start - 9);
               return length;
            }
            output.Add(CodeTokenKind.Plain, start + 9, close - start - 9);
            output.Add(CodeTokenKind.Keyword, close, 3);
            return close + 3;
         }
         if (start + 1 < length && text[start + 1] == '?')
         {
            output.Add(CodeTokenKind.Punctuation, start, 2);
            int nameEnd = NameEnd(text, start + 2, length);
            output.Add(CodeTokenKind.Keyword, start + 2, nameEnd - start - 2);
            return ReadTagBody(text, nameEnd, output);
         }
         if (start + 1 < length && text[start + 1] == '!')
         {
            int nameEnd = start + 2;
            while (nameEnd < length && char.IsLetter(text[nameEnd]))
            {
               nameEnd++;
            }
            output.Add(CodeTokenKind.Punctuation, start, 2);
            output.Add(CodeTokenKind.Keyword, start + 2, nameEnd - start - 2);
            int close = text.IndexOf('>', nameEnd);
            int end = close < 0 ? length : close;
            output.Add(CodeTokenKind.Plain, nameEnd, end - nameEnd);
            if (close >= 0)
            {
               output.Add(CodeTokenKind.Punctuation, close, 1);
               return close + 1;
            }
            return length;
         }
         bool closing = start + 1 < length && text[start + 1] == '/';
         int nameStart = start + (closing ? 2 : 1);
         if (nameStart >= length || !IsNameStart(text[nameStart]))
         {
            output.Add(CodeTokenKind.Plain, start, 1);
            return start + 1;
         }
         output.Add(CodeTokenKind.Punctuation, start, nameStart - start);
         int elementEnd = NameEnd(text, nameStart, length);
         AddName(output, text, nameStart, elementEnd, CodeTokenKind.Element);
         return ReadTagBody(text, elementEnd, output);
      }

      private int ReadTagBody(string text, int position, CodeSpanWriter output)
      {
         int length = text.Length;
         int i = position;
         while (i < length)
         {
            char c = text[i];
            if (c == '>')
            {
               output.Add(CodeTokenKind.Punctuation, i, 1);
               return i + 1;
            }
            if (c == '/' && i + 1 < length && text[i + 1] == '>')
            {
               output.Add(CodeTokenKind.Punctuation, i, 2);
               return i + 2;
            }
            if (c == '?' && i + 1 < length && text[i + 1] == '>')
            {
               output.Add(CodeTokenKind.Punctuation, i, 2);
               return i + 2;
            }
            if (c == '<')
            {
               return i;
            }
            if (char.IsWhiteSpace(c))
            {
               int next = i + 1;
               while (next < length && char.IsWhiteSpace(text[next]))
               {
                  next++;
               }
               output.Add(CodeTokenKind.Plain, i, next - i);
               i = next;
            }
            else if (c == '=')
            {
               output.Add(CodeTokenKind.Punctuation, i, 1);
               i = ReadAttributeValue(text, i + 1, output);
            }
            else if (IsNameStart(c))
            {
               int end = NameEnd(text, i, length);
               if (IsXmlns(text, i, end))
               {
                  output.Add(CodeTokenKind.Attribute, i, end - i);
               }
               else
               {
                  AddName(output, text, i, end, CodeTokenKind.Attribute);
               }
               i = end;
            }
            else
            {
               output.Add(CodeTokenKind.Plain, i, 1);
               i++;
            }
         }
         return length;
      }

      private int ReadAttributeValue(string text, int position, CodeSpanWriter output)
      {
         int length = text.Length;
         int i = position;
         while (i < length && char.IsWhiteSpace(text[i]))
         {
            i++;
         }
         output.Add(CodeTokenKind.Plain, position, i - position);
         if (i >= length)
         {
            return i;
         }
         char quote = text[i];
         if (quote != '"' && quote != '\'')
         {
            int end = i;
            while (end < length && !char.IsWhiteSpace(text[end]) && text[end] != '>' && text[end] != '<' && !(text[end] == '/' && end + 1 < length && text[end + 1] == '>'))
            {
               end++;
            }
            AddValueText(text, i, end, output);
            return end;
         }
         int close = text.IndexOf(quote, i + 1);
         if (close < 0)
         {
            // An unclosed quote is left alone so one typo does not turn the rest of the snippet into a string.
            output.Add(CodeTokenKind.Punctuation, i, 1);
            return i + 1;
         }
         output.Add(CodeTokenKind.Punctuation, i, 1);
         int inner = i + 1;
         if (_markupExtensions && inner < close && text[inner] == '{' && !(inner + 1 < close && text[inner + 1] == '}'))
         {
            int after = ReadMarkupExtension(text, inner, close, output, 0);
            AddValueText(text, after, close, output);
         }
         else
         {
            AddValueText(text, inner, close, output);
         }
         output.Add(CodeTokenKind.Punctuation, close, 1);
         return close + 1;
      }

      // Writes text as a string and picks out the entities in it.
      private static void AddValueText(string text, int start, int end, CodeSpanWriter output)
      {
         int i = start;
         int run = start;
         while (i < end)
         {
            if (text[i] == '&')
            {
               int entityEnd = EntityEnd(text, i, end);
               if (entityEnd > i)
               {
                  output.Add(CodeTokenKind.String, run, i - run);
                  output.Add(CodeTokenKind.Entity, i, entityEnd - i);
                  i = entityEnd;
                  run = i;
                  continue;
               }
            }
            i++;
         }
         output.Add(CodeTokenKind.String, run, end - run);
      }

      // Reads {Name Arg, Key=Value, Key={Nested ...}} between position and end. Returns the index after the closing brace.
      private int ReadMarkupExtension(string text, int position, int end, CodeSpanWriter output, int depth)
      {
         output.Add(CodeTokenKind.Punctuation, position, 1);
         int i = position + 1;
         i = SkipSpace(text, i, end, output);
         if (i < end && text[i] == '}')
         {
            output.Add(CodeTokenKind.Punctuation, i, 1);
            return i + 1;
         }
         int nameEnd = i;
         while (nameEnd < end && !char.IsWhiteSpace(text[nameEnd]) && text[nameEnd] != '}' && text[nameEnd] != ',' && text[nameEnd] != '=' && text[nameEnd] != '{')
         {
            nameEnd++;
         }
         AddName(output, text, i, nameEnd, CodeTokenKind.MarkupExtension);
         i = nameEnd;
         while (i < end)
         {
            int before = i;
            i = SkipSpace(text, i, end, output);
            if (i >= end)
            {
               break;
            }
            char c = text[i];
            if (c == '}')
            {
               output.Add(CodeTokenKind.Punctuation, i, 1);
               return i + 1;
            }
            if (c == ',')
            {
               output.Add(CodeTokenKind.Punctuation, i, 1);
               i++;
            }
            else if (c == '{')
            {
               i = ReadNested(text, i, end, output, depth);
            }
            else
            {
               int runEnd = ScanRun(text, i, end, true);
               if (runEnd < end && text[runEnd] == '=')
               {
                  AddTrimmed(text, i, runEnd, CodeTokenKind.Property, output);
                  output.Add(CodeTokenKind.Punctuation, runEnd, 1);
                  i = SkipSpace(text, runEnd + 1, end, output);
                  if (i < end && text[i] == '{')
                  {
                     i = ReadNested(text, i, end, output, depth);
                  }
                  else
                  {
                     int valueEnd = ScanRun(text, i, end, false);
                     AddTrimmed(text, i, valueEnd, CodeTokenKind.String, output);
                     i = valueEnd;
                  }
               }
               else
               {
                  AddTrimmed(text, i, runEnd, CodeTokenKind.String, output);
                  i = runEnd;
               }
            }
            if (i <= before)
            {
               i = before + 1;
            }
         }
         return i;
      }

      private int ReadNested(string text, int position, int end, CodeSpanWriter output, int depth)
      {
         if (position + 1 < end && text[position + 1] == '}')
         {
            // "{}" escapes the text that follows it.
            output.Add(CodeTokenKind.Punctuation, position, 2);
            int escapedEnd = ScanRun(text, position + 2, end, false);
            AddTrimmed(text, position + 2, escapedEnd, CodeTokenKind.String, output);
            return escapedEnd;
         }
         if (depth >= MaxMarkupDepth)
         {
            int plainEnd = ScanRun(text, position, end, false);
            output.Add(CodeTokenKind.String, position, plainEnd - position);
            return plainEnd;
         }
         return ReadMarkupExtension(text, position, end, output, depth + 1);
      }

      // Finds where an argument ends: at a comma or a closing brace, and at an equal sign when asked, outside quotes and nested braces.
      private static int ScanRun(string text, int start, int end, bool stopAtEquals)
      {
         int depth = 0;
         int i = start;
         while (i < end)
         {
            char c = text[i];
            if (c == '\'')
            {
               int close = text.IndexOf('\'', i + 1, end - i - 1);
               i = close < 0 ? end : close + 1;
               continue;
            }
            if (c == '{')
            {
               depth++;
            }
            else if (c == '}')
            {
               if (depth == 0)
               {
                  return i;
               }
               depth--;
            }
            else if (depth == 0 && (c == ',' || (stopAtEquals && c == '=')))
            {
               return i;
            }
            i++;
         }
         return end;
      }

      private static int SkipSpace(string text, int position, int end, CodeSpanWriter output)
      {
         int i = position;
         while (i < end && char.IsWhiteSpace(text[i]))
         {
            i++;
         }
         output.Add(CodeTokenKind.Plain, position, i - position);
         return i;
      }

      private static void AddTrimmed(string text, int start, int end, CodeTokenKind kind, CodeSpanWriter output)
      {
         int trimmed = end;
         while (trimmed > start && char.IsWhiteSpace(text[trimmed - 1]))
         {
            trimmed--;
         }
         output.Add(kind, start, trimmed - start);
         output.Add(CodeTokenKind.Plain, trimmed, end - trimmed);
      }

      // Writes a name; the namespace prefix, when there is one, is a Type and the colon is punctuation.
      private static void AddName(CodeSpanWriter output, string text, int start, int end, CodeTokenKind kind)
      {
         int colon = text.IndexOf(':', start, end - start);
         if (colon > start && colon < end - 1)
         {
            output.Add(CodeTokenKind.Type, start, colon - start);
            output.Add(CodeTokenKind.Punctuation, colon, 1);
            output.Add(kind, colon + 1, end - colon - 1);
         }
         else
         {
            output.Add(kind, start, end - start);
         }
      }

      private static bool IsXmlns(string text, int start, int end)
      {
         return end - start >= 5 && string.CompareOrdinal(text, start, "xmlns", 0, 5) == 0 && (end - start == 5 || text[start + 5] == ':');
      }

      private static bool Starts(string text, int index, string value)
      {
         return string.CompareOrdinal(text, index, value, 0, value.Length) == 0;
      }

      private static bool IsNameStart(char c)
      {
         return char.IsLetter(c) || c == '_' || c == ':';
      }

      private static bool IsNameChar(char c)
      {
         return char.IsLetterOrDigit(c) || c == '_' || c == ':' || c == '.' || c == '-';
      }

      private static int NameEnd(string text, int start, int length)
      {
         int i = start;
         while (i < length && IsNameChar(text[i]))
         {
            i++;
         }
         return i;
      }

      // Returns the index after a character entity such as &amp; or &#x20; that starts at the given index, or the index itself when there is none.
      private static int EntityEnd(string text, int start, int limit)
      {
         int i = start + 1;
         int max = Math.Min(limit, start + 34);
         while (i < max && (char.IsLetterOrDigit(text[i]) || text[i] == '#'))
         {
            i++;
         }
         return i > start + 1 && i < limit && text[i] == ';' ? i + 1 : start;
      }
   }
}
