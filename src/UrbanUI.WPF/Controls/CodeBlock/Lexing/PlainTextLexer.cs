namespace UrbanUI.WPF.Controls.Code
{
   /// <summary>Lexer that reports all text as <see cref="CodeTokenKind.Plain"/>. It is the fallback for unknown languages.</summary>
   internal sealed class PlainTextLexer : ICodeLexer
   {
      public void Tokenize(string text, CodeSpanWriter output)
      {
         output.Add(CodeTokenKind.Plain, 0, text.Length);
      }
   }
}
