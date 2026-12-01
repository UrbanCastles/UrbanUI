using UrbanUI.WPF.Controls.Code;

namespace UrbanUI.Showcase.Infrastructure
{
   /// <summary>
   /// The lexer from the "Register your own language" sample on the Code Block page: INI comments, sections, keys and values.
   /// The page registers it as "Ini" before the samples load.
   /// </summary>
   public sealed class IniLexer : ICodeLexer
   {
      /// <summary>The code shown next to the sample. Keep it in step with <see cref="Tokenize"/>.</summary>
      public const string SourceText =
         "using UrbanUI.WPF.Controls.Code;\n" +
         "\n" +
         "public sealed class IniLexer : ICodeLexer\n" +
         "{\n" +
         "    public void Tokenize(string text, CodeSpanWriter output)\n" +
         "    {\n" +
         "        int start = 0;\n" +
         "        while (start < text.Length)\n" +
         "        {\n" +
         "            int end = text.IndexOf('\\n', start);\n" +
         "            if (end < 0) end = text.Length;\n" +
         "            string line = text.Substring(start, end - start).TrimEnd('\\r');\n" +
         "            string trimmed = line.TrimStart();\n" +
         "            int indent = line.Length - trimmed.Length;\n" +
         "            if (trimmed.StartsWith(\";\") || trimmed.StartsWith(\"#\"))\n" +
         "            {\n" +
         "                output.Add(CodeTokenKind.Comment, start + indent, trimmed.Length);\n" +
         "            }\n" +
         "            else if (trimmed.StartsWith(\"[\"))\n" +
         "            {\n" +
         "                output.Add(CodeTokenKind.Element, start + indent, trimmed.Length);\n" +
         "            }\n" +
         "            else\n" +
         "            {\n" +
         "                int equals = line.IndexOf('=');\n" +
         "                if (equals > 0)\n" +
         "                {\n" +
         "                    output.Add(CodeTokenKind.Attribute, start, equals);\n" +
         "                    output.Add(CodeTokenKind.Operator, start + equals, 1);\n" +
         "                    output.Add(CodeTokenKind.String, start + equals + 1, line.Length - equals - 1);\n" +
         "                }\n" +
         "            }\n" +
         "            start = end + 1;\n" +
         "        }\n" +
         "    }\n" +
         "}\n" +
         "\n" +
         "// Once, at startup (for example in App.OnStartup):\n" +
         "CodeLexers.Register(\"Ini\", new IniLexer(), \"cfg\");";

      /// <inheritdoc />
      public void Tokenize(string text, CodeSpanWriter output)
      {
         int start = 0;
         while (start < text.Length)
         {
            int end = text.IndexOf('\n', start);
            if (end < 0) end = text.Length;
            string line = text.Substring(start, end - start).TrimEnd('\r');
            string trimmed = line.TrimStart();
            int indent = line.Length - trimmed.Length;
            if (trimmed.StartsWith(";") || trimmed.StartsWith("#"))
            {
               output.Add(CodeTokenKind.Comment, start + indent, trimmed.Length);
            }
            else if (trimmed.StartsWith("["))
            {
               output.Add(CodeTokenKind.Element, start + indent, trimmed.Length);
            }
            else
            {
               int equals = line.IndexOf('=');
               if (equals > 0)
               {
                  output.Add(CodeTokenKind.Attribute, start, equals);
                  output.Add(CodeTokenKind.Operator, start + equals, 1);
                  output.Add(CodeTokenKind.String, start + equals + 1, line.Length - equals - 1);
               }
            }
            start = end + 1;
         }
      }
   }
}
