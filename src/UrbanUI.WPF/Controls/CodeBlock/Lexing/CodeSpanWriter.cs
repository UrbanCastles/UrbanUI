using System;
using System.Collections.Generic;

namespace UrbanUI.WPF.Controls.Code
{
   /// <summary>
   /// Collects the spans a lexer finds. The writer keeps the result a gapless cover of the text: it clips spans to the text,
   /// drops the part of a span that overlaps what was already written, fills gaps with <see cref="CodeTokenKind.Plain"/>
   /// and joins neighbors of the same kind. A lexer therefore cannot break the rule that the spans add up to the input.
   /// </summary>
   public sealed class CodeSpanWriter
   {
      private readonly List<CodeSpan> _spans;
      private readonly int _textLength;
      private int _position;

      internal CodeSpanWriter(int textLength, int capacity)
      {
         _textLength = textLength;
         _spans = new List<CodeSpan>(Math.Max(4, capacity));
      }

      /// <summary>Gets the length of the text being lexed.</summary>
      public int TextLength
      {
         get { return _textLength; }
      }

      /// <summary>Gets the index after the last character written so far.</summary>
      public int Position
      {
         get { return _position; }
      }

      /// <summary>Adds a span.</summary>
      /// <param name="kind">The kind of the text.</param>
      /// <param name="start">The index of the first character.</param>
      /// <param name="length">The number of characters. Zero or less adds nothing.</param>
      public void Add(CodeTokenKind kind, int start, int length)
      {
         if (length <= 0)
         {
            return;
         }
         long end = Math.Min((long)start + length, _textLength);
         if (start < _position)
         {
            start = _position;
         }
         if (end <= start)
         {
            return;
         }
         if (start > _position)
         {
            Append(CodeTokenKind.Plain, _position, start - _position);
         }
         Append(kind, start, (int)(end - start));
      }

      internal CodeSpan[] Finish()
      {
         if (_position < _textLength)
         {
            Append(CodeTokenKind.Plain, _position, _textLength - _position);
         }
         return _spans.ToArray();
      }

      private void Append(CodeTokenKind kind, int start, int length)
      {
         int last = _spans.Count - 1;
         if (last >= 0 && _spans[last].Kind == kind)
         {
            _spans[last] = new CodeSpan(kind, _spans[last].Start, _spans[last].Length + length);
         }
         else
         {
            _spans.Add(new CodeSpan(kind, start, length));
         }
         _position = start + length;
      }
   }
}
