using System;
using UrbanUI.WPF.Controls.Code;

namespace UrbanUI.WPF.Controls
{
   /// <summary>
   /// The text of a code block with its line table and its token spans. It is built once when the code or language changes,
   /// so painting only reads it and never tokenizes.
   /// </summary>
   internal sealed class CodeDocument
   {
      internal const int TabSize = 4;
      private readonly int[] _lineStarts;
      private readonly int[] _lineLengths;
      private readonly int[] _lineColumns;

      private CodeDocument(string text, CodeSpan[] spans, int[] lineStarts, int[] lineLengths, int[] lineColumns, int maxColumns)
      {
         Text = text;
         Spans = spans;
         _lineStarts = lineStarts;
         _lineLengths = lineLengths;
         _lineColumns = lineColumns;
         MaxColumns = maxColumns;
      }

      /// <summary>Gets an empty document.</summary>
      internal static CodeDocument Empty { get; } = Create(string.Empty, null);

      /// <summary>Gets the code.</summary>
      internal string Text { get; }

      /// <summary>Gets the spans, in order, without gaps.</summary>
      internal CodeSpan[] Spans { get; }

      /// <summary>Gets the number of lines. A document always has at least one.</summary>
      internal int LineCount
      {
         get { return _lineStarts.Length; }
      }

      /// <summary>Gets the widest line in columns, with tabs expanded.</summary>
      internal int MaxColumns { get; }

      /// <summary>Gets a document of the same text with other spans, sharing the line table.</summary>
      internal CodeDocument WithSpans(CodeSpan[] spans)
      {
         return new CodeDocument(Text, spans, _lineStarts, _lineLengths, _lineColumns, MaxColumns);
      }

      /// <summary>Builds a document. Text past <paramref name="maxHighlight"/> characters is not lexed (zero or less means no limit).</summary>
      internal static CodeDocument Create(string text, ICodeLexer lexer, int maxHighlight = 0)
      {
         text = text ?? string.Empty;
         int count = 1;
         for (int i = 0; i < text.Length; i++)
         {
            char c = text[i];
            if (c == '\n' || (c == '\r' && !(i + 1 < text.Length && text[i + 1] == '\n')))
            {
               count++;
            }
         }
         var starts = new int[count];
         var lengths = new int[count];
         var columns = new int[count];
         int line = 0;
         int lineStart = 0;
         int column = 0;
         int max = 0;
         for (int i = 0; i < text.Length; i++)
         {
            char c = text[i];
            if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
            {
               continue;
            }
            if (c == '\n' || c == '\r')
            {
               starts[line] = lineStart;
               lengths[line] = i - lineStart - (c == '\n' && i > lineStart && text[i - 1] == '\r' ? 1 : 0);
               columns[line] = column;
               max = Math.Max(max, column);
               line++;
               lineStart = i + 1;
               column = 0;
            }
            else if (c == '\t')
            {
               column += TabSize - (column % TabSize);
            }
            else
            {
               column++;
            }
         }
         starts[line] = lineStart;
         lengths[line] = text.Length - lineStart;
         columns[line] = column;
         max = Math.Max(max, column);
         CodeSpan[] spans = CodeLexers.Tokenize(lexer, text, maxHighlight);
         return new CodeDocument(text, spans, starts, lengths, columns, max);
      }

      /// <summary>Gets the index of the first character of a line.</summary>
      internal int LineStart(int line)
      {
         return _lineStarts[line];
      }

      /// <summary>Gets the number of characters of a line without its line break.</summary>
      internal int LineLength(int line)
      {
         return _lineLengths[line];
      }

      /// <summary>Gets the width of a line in columns, with tabs expanded.</summary>
      internal int LineColumns(int line)
      {
         return _lineColumns[line];
      }

      /// <summary>Gets the line that holds a character index. An index past the end gives the last line.</summary>
      internal int LineOf(int index)
      {
         int low = 0;
         int high = _lineStarts.Length - 1;
         while (low < high)
         {
            int middle = (low + high + 1) >> 1;
            if (_lineStarts[middle] <= index)
            {
               low = middle;
            }
            else
            {
               high = middle - 1;
            }
         }
         return low;
      }

      /// <summary>Gets the column where a character of a line starts, with tabs expanded.</summary>
      internal int ColumnOf(int line, int index)
      {
         int start = _lineStarts[line];
         int stop = Math.Min(index, start + _lineLengths[line]);
         int column = 0;
         for (int i = start; i < stop; i++)
         {
            column += Text[i] == '\t' ? TabSize - (column % TabSize) : 1;
         }
         return column;
      }

      /// <summary>Gets the character index of a line that sits at a column boundary. A column inside a tab gives the nearer side of the tab.</summary>
      internal int IndexOfColumn(int line, int column)
      {
         int start = _lineStarts[line];
         int stop = start + _lineLengths[line];
         int current = 0;
         for (int i = start; i < stop; i++)
         {
            if (column <= current)
            {
               return i;
            }
            int next = current + (Text[i] == '\t' ? TabSize - (current % TabSize) : 1);
            if (column < next)
            {
               return (column - current) * 2 < next - current ? i : i + 1;
            }
            current = next;
         }
         return stop;
      }

      /// <summary>Gets the index of the first span that ends after a character index, or the span count when none does.</summary>
      internal int FirstSpanAfter(int index)
      {
         int low = 0;
         int high = Spans.Length;
         while (low < high)
         {
            int middle = (low + high) >> 1;
            if (Spans[middle].End <= index)
            {
               low = middle + 1;
            }
            else
            {
               high = middle;
            }
         }
         return low;
      }
   }
}
