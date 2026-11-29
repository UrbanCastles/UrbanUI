namespace UrbanUI.WPF.Controls.Code
{
   /// <summary>A run of text of one <see cref="CodeTokenKind"/>.</summary>
   public readonly struct CodeSpan
   {
      /// <summary>Creates a span.</summary>
      /// <param name="kind">The kind of the text.</param>
      /// <param name="start">The index of the first character.</param>
      /// <param name="length">The number of characters.</param>
      public CodeSpan(CodeTokenKind kind, int start, int length)
      {
         Kind = kind;
         Start = start;
         Length = length;
      }

      /// <summary>Gets the kind of the text.</summary>
      public CodeTokenKind Kind { get; }

      /// <summary>Gets the index of the first character.</summary>
      public int Start { get; }

      /// <summary>Gets the number of characters.</summary>
      public int Length { get; }

      /// <summary>Gets the index after the last character.</summary>
      public int End
      {
         get { return Start + Length; }
      }

      /// <inheritdoc />
      public override string ToString()
      {
         return Kind + " " + Start + "+" + Length;
      }
   }
}
