using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls.Code;

namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   [TestCategory("CodeBlock")]
   public class CodeLexerTests
   {
      private const string XamlSample = "<Grid xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">\n"
         + "  <!-- note -->\n"
         + "  <TextBox x:Name=\"Box\" Grid.Row=\"1\" Text=\"{Binding Path=Name, Mode=TwoWay, StringFormat={}{0:N2}}\" Tag=\"a &amp; b\"/>\n"
         + "  <Border Background=\"{StaticResource Key}\" Width=\"{x:Static SystemParameters.ScrollWidth}\"/>\n"
         + "  <Run><![CDATA[ x < y ]]></Run>\n"
         + "</Grid>";

      private static CodeSpan[] Run(string lexer, string text)
      {
         return CodeLexers.Tokenize(CodeLexers.Find(lexer), text);
      }

      private static void AssertRoundTrip(CodeSpan[] spans, string text, string what)
      {
         var builder = new StringBuilder();
         int expected = 0;
         foreach (CodeSpan span in spans)
         {
            Assert.AreEqual(expected, span.Start, what + ": gap or overlap at " + expected);
            Assert.IsTrue(span.Length > 0, what + ": empty span at " + span.Start);
            builder.Append(text, span.Start, span.Length);
            expected = span.End;
         }
         Assert.AreEqual(text, builder.ToString(), what);
      }

      private static CodeTokenKind KindAt(CodeSpan[] spans, int index)
      {
         foreach (CodeSpan span in spans)
         {
            if (index >= span.Start && index < span.End)
            {
               return span.Kind;
            }
         }
         throw new AssertFailedException("No span at " + index);
      }

      private static CodeTokenKind KindOf(CodeSpan[] spans, string text, string piece, int occurrence = 0)
      {
         int index = -1;
         for (int i = 0; i <= occurrence; i++)
         {
            index = text.IndexOf(piece, index + 1, StringComparison.Ordinal);
            Assert.IsTrue(index >= 0, "\"" + piece + "\" is not in the text.");
         }
         foreach (CodeSpan span in spans)
         {
            if (index >= span.Start && index < span.End)
            {
               Assert.IsTrue(index + piece.Length <= span.End, "\"" + piece + "\" is split across spans.");
               return span.Kind;
            }
         }
         throw new AssertFailedException("No span at " + index);
      }

      [TestMethod]
      public void XamlTokensCoverEveryKind()
      {
         CodeSpan[] spans = Run(CodeLexers.Xaml, XamlSample);
         AssertRoundTrip(spans, XamlSample, "xaml");
         Assert.AreEqual(CodeTokenKind.Element, KindOf(spans, XamlSample, "Grid"));
         Assert.AreEqual(CodeTokenKind.Attribute, KindOf(spans, XamlSample, "xmlns"));
         Assert.AreEqual(CodeTokenKind.Type, KindAt(spans, XamlSample.IndexOf("x:Name", StringComparison.Ordinal)));
         Assert.AreEqual(CodeTokenKind.Comment, KindOf(spans, XamlSample, "<!-- note -->"));
         Assert.AreEqual(CodeTokenKind.Attribute, KindOf(spans, XamlSample, "Grid.Row"));
         Assert.AreEqual(CodeTokenKind.Attribute, KindOf(spans, XamlSample, "Name"));
         Assert.AreEqual(CodeTokenKind.Punctuation, KindOf(spans, XamlSample, "=", 0));
         Assert.AreEqual(CodeTokenKind.MarkupExtension, KindOf(spans, XamlSample, "Binding"));
         Assert.AreEqual(CodeTokenKind.Property, KindOf(spans, XamlSample, "Path"));
         Assert.AreEqual(CodeTokenKind.String, KindOf(spans, XamlSample, "TwoWay"));
         Assert.AreEqual(CodeTokenKind.Property, KindOf(spans, XamlSample, "StringFormat"));
         Assert.AreEqual(CodeTokenKind.Entity, KindOf(spans, XamlSample, "&amp;"));
         Assert.AreEqual(CodeTokenKind.MarkupExtension, KindOf(spans, XamlSample, "StaticResource"));
         Assert.AreEqual(CodeTokenKind.String, KindOf(spans, XamlSample, "Key"));
         Assert.AreEqual(CodeTokenKind.MarkupExtension, KindOf(spans, XamlSample, "Static"));
         Assert.AreEqual(CodeTokenKind.Keyword, KindOf(spans, XamlSample, "<![CDATA["));
         Assert.AreEqual(CodeTokenKind.Plain, KindOf(spans, XamlSample, " x < y "));
      }

      [TestMethod]
      public void XmlHasNoMarkupExtensions()
      {
         const string text = "<?xml version=\"1.0\"?><a b=\"{Binding X}\">t &lt; u</a>";
         CodeSpan[] spans = Run(CodeLexers.Xml, text);
         AssertRoundTrip(spans, text, "xml");
         Assert.AreEqual(CodeTokenKind.Keyword, KindOf(spans, text, "xml"));
         Assert.AreEqual(CodeTokenKind.String, KindOf(spans, text, "{Binding X}"));
         Assert.AreEqual(CodeTokenKind.Entity, KindOf(spans, text, "&lt;"));
         Assert.AreEqual(CodeTokenKind.Element, KindOf(spans, text, "a"));
      }

      [TestMethod]
      public void JsonKeysAndValuesDiffer()
      {
         const string text = "{\n  // c\n  \"name\": \"UrbanUI\", \"n\": -1.5e3, \"ok\": true, \"none\": null, /* b */ \"list\": [1, 2]\n}";
         CodeSpan[] spans = Run(CodeLexers.Json, text);
         AssertRoundTrip(spans, text, "json");
         Assert.AreEqual(CodeTokenKind.Property, KindOf(spans, text, "\"name\""));
         Assert.AreEqual(CodeTokenKind.String, KindOf(spans, text, "\"UrbanUI\""));
         Assert.AreEqual(CodeTokenKind.Number, KindOf(spans, text, "-1.5e3"));
         Assert.AreEqual(CodeTokenKind.Keyword, KindOf(spans, text, "true"));
         Assert.AreEqual(CodeTokenKind.Keyword, KindOf(spans, text, "null"));
         Assert.AreEqual(CodeTokenKind.Comment, KindOf(spans, text, "// c"));
         Assert.AreEqual(CodeTokenKind.Comment, KindOf(spans, text, "/* b */"));
         Assert.AreEqual(CodeTokenKind.Punctuation, KindOf(spans, text, "["));
      }

      [TestMethod]
      public void YamlCoversKeysScalarsAnchorsAndBlocks()
      {
         const string text = "---\nname: build # trailing\nbase: &defaults\n  retries: 3\n  on: true\nuse: *defaults\nlist:\n  - \"quoted\"\n  - 'single'\n  - plain text\ntext: |\n  not: a key\n  # not a comment\nafter: ~\n";
         CodeSpan[] spans = Run(CodeLexers.Yaml, text);
         AssertRoundTrip(spans, text, "yaml");
         Assert.AreEqual(CodeTokenKind.Punctuation, KindOf(spans, text, "---"));
         Assert.AreEqual(CodeTokenKind.Property, KindOf(spans, text, "name"));
         Assert.AreEqual(CodeTokenKind.String, KindOf(spans, text, "build"));
         Assert.AreEqual(CodeTokenKind.Comment, KindOf(spans, text, "# trailing"));
         Assert.AreEqual(CodeTokenKind.Type, KindOf(spans, text, "&defaults"));
         Assert.AreEqual(CodeTokenKind.Type, KindOf(spans, text, "*defaults"));
         Assert.AreEqual(CodeTokenKind.Number, KindOf(spans, text, "3"));
         Assert.AreEqual(CodeTokenKind.Keyword, KindOf(spans, text, "true"));
         Assert.AreEqual(CodeTokenKind.String, KindOf(spans, text, "\"quoted\""));
         Assert.AreEqual(CodeTokenKind.String, KindOf(spans, text, "'single'"));
         Assert.AreEqual(CodeTokenKind.Punctuation, KindAt(spans, text.IndexOf("- \"quoted", StringComparison.Ordinal)));
         Assert.AreEqual(CodeTokenKind.Operator, KindOf(spans, text, "|"));
         Assert.AreEqual(CodeTokenKind.String, KindOf(spans, text, "not: a key"));
         Assert.AreEqual(CodeTokenKind.String, KindOf(spans, text, "# not a comment"));
         Assert.AreEqual(CodeTokenKind.Keyword, KindOf(spans, text, "~"));
      }

      [TestMethod]
      public void PlainTextIsOnePlainSpan()
      {
         CodeSpan[] spans = Run(CodeLexers.PlainText, "a < b { }");
         Assert.AreEqual(1, spans.Length);
         Assert.AreEqual(CodeTokenKind.Plain, spans[0].Kind);
      }

      [TestMethod]
      public void MalformedAndPartialInputRoundTripsWithoutThrowing()
      {
         string[] inputs =
         {
            string.Empty, " ", "<", "<a", "<a b", "<a b=", "<a b=\"", "<a b=\"{Binding", "<a b=\"{Binding Path=", "<a b=\"{", "<a b=\"{}\"/>", "<a b='{Binding X'/>",
            "<!--", "<![CDATA[", "<?", "<?x", "<!DOCTYPE", "</", "</a", "&", "&amp", "&#x41;", "<a>&;</a>", "<a b=c d=e/>", "<<<>>>", "{{{{{{{{{{{{{{{{{{{{{{{{{{", "<a b=\"{A {B {C {D {E {F {G {H {I {J {K {L {M {N {O {P {Q {R {S}}}}}}}}}}}}}}}}}}}\"/>",
            "{", "}", "[", "\"", "\"abc", "\"a\\", "{\"a\":", "-", "-.", "1e", "/", "/*", "//", "tru", "---", "- ", "-", "key:", ": x", "a: |", "a: \"unclosed\nnext: 1", "a: [1, {b: 2", "? ", "%YAML", "a: &", "a: !",
            "\0\u0001\uFFFF", "\r\n\r\n", "\r", "a\rb: c\r"
         };
         foreach (string name in new[] { CodeLexers.Xaml, CodeLexers.Xml, CodeLexers.Json, CodeLexers.Yaml, CodeLexers.PlainText })
         {
            foreach (string input in inputs)
            {
               AssertRoundTrip(Run(name, input), input, name + " on \"" + input.Replace("\n", "\\n") + "\"");
            }
         }
      }

      [TestMethod]
      public void RandomInputRoundTrips()
      {
         var random = new Random(8);
         const string alphabet = "<>/=\"'{}[]:,-#&;!|*?%\\ \t\r\nabcxyz019.eE_$@";
         foreach (string name in new[] { CodeLexers.Xaml, CodeLexers.Xml, CodeLexers.Json, CodeLexers.Yaml })
         {
            for (int round = 0; round < 300; round++)
            {
               var builder = new StringBuilder();
               int length = random.Next(0, 120);
               for (int i = 0; i < length; i++)
               {
                  builder.Append(alphabet[random.Next(alphabet.Length)]);
               }
               string input = builder.ToString();
               AssertRoundTrip(Run(name, input), input, name + " round " + round + ": " + input);
            }
         }
      }

      [TestMethod]
      public void LexersAreStatelessBetweenCalls()
      {
         foreach (string name in new[] { CodeLexers.Xaml, CodeLexers.Json, CodeLexers.Yaml })
         {
            string sample = name == CodeLexers.Xaml ? XamlSample : "a: |\n  b\nc: \"d";
            CodeSpan[] first = Run(name, sample);
            Run(name, "x: \"open\n");
            CodeSpan[] second = Run(name, sample);
            CollectionAssertEqual(first, second);
         }
      }

      private static void CollectionAssertEqual(CodeSpan[] a, CodeSpan[] b)
      {
         Assert.AreEqual(a.Length, b.Length);
         for (int i = 0; i < a.Length; i++)
         {
            Assert.AreEqual(a[i].ToString(), b[i].ToString());
         }
      }

      [TestMethod]
      public void RegistryFallsBackAndAcceptsCustomLexers()
      {
         Assert.IsNull(CodeLexers.Find("nope"));
         CodeLexers.Resolve("nope", "x", out string unknown);
         Assert.AreEqual(CodeLexers.PlainText, unknown);
         CodeLexers.Resolve(null, "{ \"a\": 1 }", out string detected);
         Assert.AreEqual(CodeLexers.Json, detected);
         Assert.AreSame(CodeLexers.Find("YML"), CodeLexers.Find("yaml"));
         var custom = new KeywordLexer();
         CodeLexers.Register("Demo", custom, "dm");
         try
         {
            Assert.AreSame(custom, CodeLexers.Find("dm"));
            CodeLexers.Resolve("DEMO", string.Empty, out string name);
            Assert.AreEqual("Demo", name);
            Assert.IsTrue(CodeLexers.Names.Contains("Demo"));
            CodeSpan[] spans = CodeLexers.Tokenize(custom, "go stop");
            Assert.AreEqual(CodeTokenKind.Keyword, spans[0].Kind);
         }
         finally
         {
            Assert.IsTrue(CodeLexers.Unregister("Demo"));
         }
         Assert.IsNull(CodeLexers.Find("dm"));
         Assert.IsFalse(CodeLexers.Unregister(CodeLexers.Json));
         Assert.IsNotNull(CodeLexers.Find(CodeLexers.Json));
      }

      [TestMethod]
      public void AutoDetectsTheBuiltInLanguages()
      {
         Assert.AreEqual(CodeLexers.Xaml, CodeLexers.Detect("<Button Content=\"{Binding Name}\"/>"));
         Assert.AreEqual(CodeLexers.Xml, CodeLexers.Detect("<?xml version=\"1.0\"?><a/>"));
         Assert.AreEqual(CodeLexers.Json, CodeLexers.Detect("  [1, 2]"));
         Assert.AreEqual(CodeLexers.Yaml, CodeLexers.Detect("name: value\nother: 1"));
         Assert.AreEqual(CodeLexers.Yaml, CodeLexers.Detect("- a\n- b"));
         Assert.AreEqual(CodeLexers.PlainText, CodeLexers.Detect("just some words"));
         Assert.AreEqual(CodeLexers.PlainText, CodeLexers.Detect(string.Empty));
      }

      [TestMethod]
      public void AFailingLexerFallsBackToPlainText()
      {
         const string text = "abc";
         CodeSpan[] spans = CodeLexers.Tokenize(new ThrowingLexer(), text);
         AssertRoundTrip(spans, text, "failing lexer");
         Assert.AreEqual(1, spans.Length);
      }

      [TestMethod]
      public void MaxLengthLexesOnlyThePrefix()
      {
         string text = new string('a', 10) + "<b/>" + new string('c', 10);
         CodeSpan[] spans = CodeLexers.Tokenize(CodeLexers.Find(CodeLexers.Xml), text, 12);
         AssertRoundTrip(spans, text, "max length");
         Assert.AreEqual(CodeTokenKind.Plain, spans[spans.Length - 1].Kind);
         Assert.AreEqual(text.Length, spans[spans.Length - 1].End);
      }

      private sealed class KeywordLexer : ICodeLexer
      {
         public void Tokenize(string text, CodeSpanWriter output)
         {
            output.Add(CodeTokenKind.Keyword, 0, Math.Min(2, text.Length));
         }
      }

      private sealed class ThrowingLexer : ICodeLexer
      {
         public void Tokenize(string text, CodeSpanWriter output)
         {
            output.Add(CodeTokenKind.Keyword, 0, 1);
            throw new InvalidOperationException("broken");
         }
      }
   }

   internal static class ListExtensions
   {
      internal static bool Contains(this IReadOnlyList<string> list, string value)
      {
         foreach (string item in list)
         {
            if (item == value)
            {
               return true;
            }
         }
         return false;
      }
   }
}
