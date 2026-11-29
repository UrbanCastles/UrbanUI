using System;

namespace UrbanUI.WPF.Controls.Code
{
   /// <summary>
   /// Lexer for YAML: keys, plain and quoted scalars, comments, anchors, aliases and tags, document markers, list dashes and
   /// block scalars (<c>|</c> and <c>&gt;</c>, shown as strings). It reads the text one line at a time and never throws.
   /// Multi-line plain scalars and flow collections that span lines are lexed line by line.
   /// </summary>
   internal sealed class YamlLexer : ICodeLexer
   {
      public void Tokenize(string text, CodeSpanWriter output)
      {
         new Run(text, output).Execute();
      }

      private sealed class Run
      {
         private readonly string _text;
         private readonly CodeSpanWriter _output;
         private int _blockParent = -1;
         private char _openQuote;

         internal Run(string text, CodeSpanWriter output)
         {
            _text = text;
            _output = output;
         }

         internal void Execute()
         {
            int length = _text.Length;
            int position = 0;
            while (position < length)
            {
               int lineEnd = position;
               while (lineEnd < length && _text[lineEnd] != '\n' && _text[lineEnd] != '\r')
               {
                  lineEnd++;
               }
               int next = lineEnd;
               if (next < length && _text[next] == '\r')
               {
                  next++;
               }
               if (next < length && _text[next] == '\n')
               {
                  next++;
               }
               ReadLine(position, lineEnd);
               _output.Add(CodeTokenKind.Plain, lineEnd, next - lineEnd);
               position = next;
            }
         }

         private void ReadLine(int start, int end)
         {
            int contentStart = start;
            while (contentStart < end && (_text[contentStart] == ' ' || _text[contentStart] == '\t'))
            {
               contentStart++;
            }
            _output.Add(CodeTokenKind.Plain, start, contentStart - start);
            int indent = contentStart - start;
            if (contentStart >= end)
            {
               return;
            }
            if (_openQuote != '\0')
            {
               int stop = QuotedEnd(contentStart, end, _openQuote, out bool closed);
               _output.Add(CodeTokenKind.String, contentStart, stop - contentStart);
               if (closed)
               {
                  _openQuote = '\0';
                  ReadValue(stop, end, indent);
               }
               return;
            }
            if (_blockParent >= 0)
            {
               if (indent > _blockParent)
               {
                  _output.Add(CodeTokenKind.String, contentStart, end - contentStart);
                  return;
               }
               _blockParent = -1;
            }
            char c = _text[contentStart];
            if (c == '#')
            {
               _output.Add(CodeTokenKind.Comment, contentStart, end - contentStart);
               return;
            }
            if (indent == 0 && c == '%')
            {
               _output.Add(CodeTokenKind.Keyword, contentStart, end - contentStart);
               return;
            }
            if (indent == 0 && contentStart + 3 <= end && (Starts(contentStart, "---") || Starts(contentStart, "..."))
               && (contentStart + 3 == end || IsSpace(_text[contentStart + 3])))
            {
               _output.Add(CodeTokenKind.Punctuation, contentStart, 3);
               ReadValue(contentStart + 3, end, 0);
               return;
            }
            int i = contentStart;
            int parent = indent;
            while (i < end && _text[i] == '-' && (i + 1 == end || IsSpace(_text[i + 1])))
            {
               parent = i - start;
               _output.Add(CodeTokenKind.Punctuation, i, 1);
               i = SkipSpace(i + 1, end);
            }
            if (i < end && _text[i] == '?' && (i + 1 == end || IsSpace(_text[i + 1])))
            {
               _output.Add(CodeTokenKind.Punctuation, i, 1);
               parent = i - start;
               i = SkipSpace(i + 1, end);
            }
            i = ReadProperties(i, end);
            if (i >= end)
            {
               return;
            }
            int keyEnd = FindKey(i, end);
            if (keyEnd >= 0)
            {
               parent = i - start;
               int trimmed = keyEnd;
               while (trimmed > i && IsSpace(_text[trimmed - 1]))
               {
                  trimmed--;
               }
               _output.Add(CodeTokenKind.Property, i, trimmed - i);
               _output.Add(CodeTokenKind.Plain, trimmed, keyEnd - trimmed);
               _output.Add(CodeTokenKind.Punctuation, keyEnd, 1);
               i = keyEnd + 1;
            }
            ReadValue(i, end, parent);
         }

         // Reads the anchors and tags in front of a key or a value.
         private int ReadProperties(int i, int end)
         {
            while (i < end && (_text[i] == '&' || _text[i] == '!'))
            {
               int stop = i + 1;
               while (stop < end && !IsSpace(_text[stop]))
               {
                  stop++;
               }
               _output.Add(_text[i] == '&' ? CodeTokenKind.Type : CodeTokenKind.Keyword, i, stop - i);
               i = SkipSpace(stop, end);
            }
            return i;
         }

         // Reads what follows a colon, a dash or a document marker up to the end of the line.
         private void ReadValue(int i, int end, int parent)
         {
            while (true)
            {
               i = SkipSpace(i, end);
               if (i >= end)
               {
                  return;
               }
               char c = _text[i];
               if (c == '#')
               {
                  _output.Add(CodeTokenKind.Comment, i, end - i);
                  return;
               }
               if (c == '&' || c == '!')
               {
                  i = ReadProperties(i, end);
                  continue;
               }
               if (c == '*')
               {
                  int stop = i + 1;
                  while (stop < end && !IsSpace(_text[stop]) && _text[stop] != ',' && _text[stop] != ']' && _text[stop] != '}')
                  {
                     stop++;
                  }
                  _output.Add(CodeTokenKind.Type, i, stop - i);
                  i = stop;
                  continue;
               }
               if (c == '|' || c == '>')
               {
                  int stop = i + 1;
                  while (stop < end && (_text[stop] == '+' || _text[stop] == '-' || (_text[stop] >= '0' && _text[stop] <= '9')))
                  {
                     stop++;
                  }
                  _output.Add(CodeTokenKind.Operator, i, stop - i);
                  _blockParent = parent;
                  i = SkipSpace(stop, end);
                  if (i < end && _text[i] == '#')
                  {
                     _output.Add(CodeTokenKind.Comment, i, end - i);
                  }
                  return;
               }
               if (c == '"' || c == '\'')
               {
                  int stop = QuotedEnd(i + 1, end, c, out bool closed);
                  _output.Add(CodeTokenKind.String, i, stop - i);
                  if (!closed)
                  {
                     _openQuote = c;
                     return;
                  }
                  i = stop;
                  continue;
               }
               if (c == '[' || c == '{')
               {
                  ReadFlow(i, end);
                  return;
               }
               int scalarEnd = PlainEnd(i, end, false);
               int trimmed = scalarEnd;
               while (trimmed > i && IsSpace(_text[trimmed - 1]))
               {
                  trimmed--;
               }
               _output.Add(ClassifyScalar(i, trimmed), i, trimmed - i);
               i = trimmed > i ? trimmed : i + 1;
            }
         }

         private void ReadFlow(int i, int end)
         {
            while (i < end)
            {
               char c = _text[i];
               if (IsSpace(c))
               {
                  i = SkipSpace(i, end);
               }
               else if (c == '[' || c == ']' || c == '{' || c == '}' || c == ',')
               {
                  _output.Add(CodeTokenKind.Punctuation, i, 1);
                  i++;
               }
               else if (c == ':' && (i + 1 == end || IsSpace(_text[i + 1]) || IsFlowPunctuation(_text[i + 1])))
               {
                  _output.Add(CodeTokenKind.Punctuation, i, 1);
                  i++;
               }
               else if (c == '#' && (i == 0 || IsSpace(_text[i - 1])))
               {
                  _output.Add(CodeTokenKind.Comment, i, end - i);
                  return;
               }
               else if (c == '&' || c == '!')
               {
                  i = ReadProperties(i, end);
               }
               else if (c == '*')
               {
                  int stop = i + 1;
                  while (stop < end && !IsSpace(_text[stop]) && !IsFlowPunctuation(_text[stop]))
                  {
                     stop++;
                  }
                  _output.Add(CodeTokenKind.Type, i, stop - i);
                  i = stop;
               }
               else if (c == '"' || c == '\'')
               {
                  int stop = QuotedEnd(i + 1, end, c, out bool closed);
                  _output.Add(closed && IsFlowKey(stop, end) ? CodeTokenKind.Property : CodeTokenKind.String, i, stop - i);
                  i = stop;
               }
               else
               {
                  int scalarEnd = PlainEnd(i, end, true);
                  if (scalarEnd <= i)
                  {
                     scalarEnd = i + 1;
                  }
                  int trimmed = scalarEnd;
                  while (trimmed > i && IsSpace(_text[trimmed - 1]))
                  {
                     trimmed--;
                  }
                  _output.Add(IsFlowKey(trimmed, end) ? CodeTokenKind.Property : ClassifyScalar(i, trimmed), i, trimmed - i);
                  i = trimmed == i ? scalarEnd : trimmed;
               }
            }
         }

         private bool IsFlowKey(int i, int end)
         {
            i = SkipPeek(i, end);
            return i < end && _text[i] == ':' && (i + 1 == end || IsSpace(_text[i + 1]) || IsFlowPunctuation(_text[i + 1]));
         }

         private int SkipPeek(int i, int end)
         {
            while (i < end && IsSpace(_text[i]))
            {
               i++;
            }
            return i;
         }

         // Finds the colon that ends a mapping key on this line, or returns -1 when the line holds no key.
         private int FindKey(int i, int end)
         {
            char first = _text[i];
            if (first == '"' || first == '\'')
            {
               int stop = QuotedEnd(i + 1, end, first, out bool closed);
               if (!closed)
               {
                  return -1;
               }
               int colon = SkipPeek(stop, end);
               return colon < end && _text[colon] == ':' && (colon + 1 == end || IsSpace(_text[colon + 1])) ? colon : -1;
            }
            if (first == '[' || first == '{' || first == '|' || first == '>' || first == '*' || first == '#' || first == '%' || first == '@' || first == '`')
            {
               return -1;
            }
            for (int j = i; j < end; j++)
            {
               char c = _text[j];
               if (c == ':' && (j + 1 == end || IsSpace(_text[j + 1])))
               {
                  return j;
               }
               if (c == '#' && j > i && IsSpace(_text[j - 1]))
               {
                  return -1;
               }
            }
            return -1;
         }

         private int PlainEnd(int i, int end, bool inFlow)
         {
            for (int j = i; j < end; j++)
            {
               char c = _text[j];
               if (c == '#' && j > i && IsSpace(_text[j - 1]))
               {
                  return j;
               }
               if (inFlow && (IsFlowPunctuation(c) || (c == ':' && (j + 1 == end || IsSpace(_text[j + 1]) || IsFlowPunctuation(_text[j + 1])))))
               {
                  return j;
               }
            }
            return end;
         }

         private int QuotedEnd(int from, int end, char quote, out bool closed)
         {
            int i = from;
            while (i < end)
            {
               char c = _text[i];
               if (quote == '"' && c == '\\')
               {
                  i += 2;
                  continue;
               }
               if (c == quote)
               {
                  if (quote == '\'' && i + 1 < end && _text[i + 1] == '\'')
                  {
                     i += 2;
                     continue;
                  }
                  closed = true;
                  return i + 1;
               }
               i++;
            }
            closed = false;
            return end;
         }

         private CodeTokenKind ClassifyScalar(int start, int end)
         {
            int count = end - start;
            if (count == 1 && _text[start] == '~')
            {
               return CodeTokenKind.Keyword;
            }
            if (count == 4 && (Same(start, "null") || Same(start, "true")))
            {
               return CodeTokenKind.Keyword;
            }
            if (count == 5 && Same(start, "false"))
            {
               return CodeTokenKind.Keyword;
            }
            return IsNumber(start, end) ? CodeTokenKind.Number : CodeTokenKind.String;
         }

         private bool IsNumber(int start, int end)
         {
            int i = start;
            if (i < end && (_text[i] == '+' || _text[i] == '-'))
            {
               i++;
            }
            if (i >= end)
            {
               return false;
            }
            if (end - i == 4 && (Same(i, ".inf") || Same(i, ".nan")))
            {
               return true;
            }
            if (end - i > 2 && _text[i] == '0' && (_text[i + 1] == 'x' || _text[i + 1] == 'o'))
            {
               for (int j = i + 2; j < end; j++)
               {
                  char h = _text[j];
                  if (!((h >= '0' && h <= '9') || (h >= 'a' && h <= 'f') || (h >= 'A' && h <= 'F')))
                  {
                     return false;
                  }
               }
               return true;
            }
            int digits = 0;
            while (i < end && ((_text[i] >= '0' && _text[i] <= '9') || _text[i] == '_'))
            {
               if (_text[i] != '_')
               {
                  digits++;
               }
               i++;
            }
            if (i < end && _text[i] == '.')
            {
               i++;
               while (i < end && _text[i] >= '0' && _text[i] <= '9')
               {
                  digits++;
                  i++;
               }
            }
            if (digits == 0)
            {
               return false;
            }
            if (i < end && (_text[i] == 'e' || _text[i] == 'E'))
            {
               i++;
               if (i < end && (_text[i] == '+' || _text[i] == '-'))
               {
                  i++;
               }
               int exponent = 0;
               while (i < end && _text[i] >= '0' && _text[i] <= '9')
               {
                  exponent++;
                  i++;
               }
               if (exponent == 0)
               {
                  return false;
               }
            }
            return i == end;
         }

         private bool Same(int start, string word)
         {
            return string.Compare(_text, start, word, 0, word.Length, StringComparison.OrdinalIgnoreCase) == 0;
         }

         private bool Starts(int index, string value)
         {
            return string.CompareOrdinal(_text, index, value, 0, value.Length) == 0;
         }

         private int SkipSpace(int i, int end)
         {
            int stop = SkipPeek(i, end);
            _output.Add(CodeTokenKind.Plain, i, stop - i);
            return stop;
         }

         private static bool IsSpace(char c)
         {
            return c == ' ' || c == '\t';
         }

         private static bool IsFlowPunctuation(char c)
         {
            return c == ',' || c == '[' || c == ']' || c == '{' || c == '}';
         }
      }
   }
}
