namespace UrbanUI.WPF.Controls.Code
{
   /// <summary>Splits source text into classified spans for <see cref="UrbanUI.WPF.Controls.CodeBlock"/>.</summary>
   /// <remarks>
   /// A lexer reads the text once from start to end and reports spans in order through the writer. It must not throw on
   /// malformed or partial input (report what it cannot read as <see cref="CodeTokenKind.Plain"/>), and it must not keep state
   /// between calls, because one instance serves every code block. Registered lexers can be used by several threads.
   /// </remarks>
   public interface ICodeLexer
   {
      /// <summary>Classifies <paramref name="text"/> and writes the spans to <paramref name="output"/>.</summary>
      /// <param name="text">The source text. It is never null.</param>
      /// <param name="output">Receives the spans in order.</param>
      void Tokenize(string text, CodeSpanWriter output);
   }
}
