namespace UrbanUI.WPF.Controls.Code
{
   /// <summary>Lexer for JSON. Keys and values differ, and the comments of JSONC are tolerated. It reads the text in one pass and never throws.</summary>
   internal sealed class JsonLexer : ICodeLexer
   {
      public void Tokenize(string text, CodeSpanWriter output)
      {
         int length = text.Length;
         int i = 0;
         while (i < length)
         {
            char c = text[i];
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
            else if (c == '"')
            {
               int end = StringEnd(text, i, '"');
               output.Add(IsKey(text, end) ? CodeTokenKind.Property : CodeTokenKind.String, i, end - i);
               i = end;
            }
            else if (c == '/' && i + 1 < length && text[i + 1] == '/')
            {
               int end = LineEnd(text, i);
               output.Add(CodeTokenKind.Comment, i, end - i);
               i = end;
            }
            else if (c == '/' && i + 1 < length && text[i + 1] == '*')
            {
               int close = text.IndexOf("*/", i + 2, System.StringComparison.Ordinal);
               int end = close < 0 ? length : close + 2;
               output.Add(CodeTokenKind.Comment, i, end - i);
               i = end;
            }
            else if (c == '{' || c == '}' || c == '[' || c == ']' || c == ',' || c == ':')
            {
               output.Add(CodeTokenKind.Punctuation, i, 1);
               i++;
            }
            else if (IsDigit(c) || ((c == '-' || c == '+') && i + 1 < length && (IsDigit(text[i + 1]) || text[i + 1] == '.')))
            {
               int end = i + 1;
               while (end < length && (IsDigit(text[end]) || text[end] == '.' || text[end] == 'e' || text[end] == 'E'
                  || ((text[end] == '+' || text[end] == '-') && (text[end - 1] == 'e' || text[end - 1] == 'E'))))
               {
                  end++;
               }
               output.Add(CodeTokenKind.Number, i, end - i);
               i = end;
            }
            else if (char.IsLetter(c) || c == '_' || c == '$')
            {
               int end = i + 1;
               while (end < length && (char.IsLetterOrDigit(text[end]) || text[end] == '_' || text[end] == '$'))
               {
                  end++;
               }
               output.Add(Classify(text, i, end), i, end - i);
               i = end;
            }
            else
            {
               output.Add(CodeTokenKind.Plain, i, 1);
               i++;
            }
         }
      }

      private static CodeTokenKind Classify(string text, int start, int end)
      {
         int count = end - start;
         if ((count == 4 && (string.CompareOrdinal(text, start, "true", 0, 4) == 0 || string.CompareOrdinal(text, start, "null", 0, 4) == 0))
            || (count == 5 && string.CompareOrdinal(text, start, "false", 0, 5) == 0))
         {
            return CodeTokenKind.Keyword;
         }
         // A bare word before a colon is a key in JSON5 and in loose JSON.
         return IsKey(text, end) ? CodeTokenKind.Property : CodeTokenKind.Plain;
      }

      // A string that ends at a newline is left unclosed, so a missing quote does not swallow the rest of the file.
      private static int StringEnd(string text, int start, char quote)
      {
         int i = start + 1;
         while (i < text.Length)
         {
            char c = text[i];
            if (c == '\\' && i + 1 < text.Length && text[i + 1] != '\n' && text[i + 1] != '\r')
            {
               i += 2;
               continue;
            }
            if (c == quote)
            {
               return i + 1;
            }
            if (c == '\n' || c == '\r')
            {
               return i;
            }
            i++;
         }
         return text.Length;
      }

      private static bool IsKey(string text, int index)
      {
         int i = index;
         while (i < text.Length && char.IsWhiteSpace(text[i]))
         {
            i++;
         }
         return i < text.Length && text[i] == ':';
      }

      private static int LineEnd(string text, int start)
      {
         int i = start;
         while (i < text.Length && text[i] != '\n' && text[i] != '\r')
         {
            i++;
         }
         return i;
      }

      private static bool IsDigit(char c)
      {
         return c >= '0' && c <= '9';
      }
   }
}
