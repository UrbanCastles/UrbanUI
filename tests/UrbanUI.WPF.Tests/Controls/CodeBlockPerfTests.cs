using System;
using System.Diagnostics;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Code;
using UrbanUI.WPF.Tests.Infrastructure;

namespace UrbanUI.WPF.Tests.ControlTests
{
   /// <summary>
   /// Guards against the slowdowns other highlighters suffer on long text. The bounds are generous on purpose: the times are
   /// written to the test output, and only a large regression fails. Typical targets are noted next to each bound.
   /// </summary>
   [TestClass]
   [TestCategory("Perf")]
   [TestCategory("CodeBlock")]
   public class CodeBlockPerfTests
   {
      public TestContext TestContext { get; set; }

      private static string Repeat(string line, int bytes)
      {
         var builder = new StringBuilder(bytes + line.Length);
         while (builder.Length < bytes)
         {
            builder.Append(line);
         }
         return builder.ToString();
      }

      private double Measure(string name, string text, string language)
      {
         ICodeLexer lexer = CodeLexers.Find(language);
         CodeLexers.Tokenize(lexer, text.Substring(0, Math.Min(text.Length, 20000)));
         var watch = Stopwatch.StartNew();
         CodeSpan[] spans = CodeLexers.Tokenize(lexer, text);
         watch.Stop();
         double bytes = spans.Length * 12.0;
         TestContext.WriteLine(name + ": " + text.Length + " chars, " + spans.Length + " spans, " + watch.Elapsed.TotalMilliseconds.ToString("F1") + " ms, about "
            + (bytes / Math.Max(1, text.Length / 100)).ToString("F1") + " span bytes per 100 chars");
         Assert.AreEqual(text.Length, spans[spans.Length - 1].End);
         return watch.Elapsed.TotalMilliseconds;
      }

      [TestMethod]
      public void TwoThousandLinesOfXamlLexInWellUnderFiftyMilliseconds()
      {
         string text = Repeat("    <TextBox x:Name=\"Box\" Grid.Row=\"1\" Text=\"{Binding Path=Name, Mode=TwoWay}\" Tag=\"a &amp; b\"/>\n", 2000 * 90);
         Assert.IsTrue(Measure("2,000 lines XAML", text, CodeLexers.Xaml) < 500);
      }

      [TestMethod]
      public void OneMegabyteOfXamlLexesInUnderHalfASecond()
      {
         string text = Repeat("<Border Background=\"{DynamicResource UrbanUI.Brush.Surface.Layer}\" Margin=\"4,2\"><!-- c --><TextBlock Text=\"Hello &amp; bye\"/></Border>\n", 1 << 20);
         Assert.IsTrue(Measure("1 MB XAML (target 50 ms)", text, CodeLexers.Xaml) < 500);
      }

      [TestMethod]
      public void OneMegabyteOfJsonLexesInUnderHalfASecond()
      {
         string text = Repeat("{ \"name\": \"UrbanUI\", \"n\": -1.5e3, \"ok\": true, \"none\": null, \"list\": [1, 2, 3], // c\n  \"deep\": { \"a\": \"b\" } },\n", 1 << 20);
         Assert.IsTrue(Measure("1 MB JSON (target 50 ms)", text, CodeLexers.Json) < 500);
      }

      [TestMethod]
      public void TenThousandLinesOfYamlLexInUnderHalfASecond()
      {
         string text = Repeat("key: value # c\nlist:\n  - &a one\n  - \"two\"\n  - 3\ntext: |\n  block: text\n", 10000 * 24);
         Assert.IsTrue(Measure("10k+ lines YAML", text, CodeLexers.Yaml) < 500);
      }

      [TestMethod]
      public void PathologicalInputStaysLinear()
      {
         // Inputs that make backtracking regexes explode: long runs of the same opener, quote or brace.
         foreach (string language in new[] { CodeLexers.Xaml, CodeLexers.Xml, CodeLexers.Json, CodeLexers.Yaml })
         {
            foreach (string unit in new[] { "<a b=\"", "{", "\"", "<!--", "[{\"", "a: '", "&", "<a b=\"{A " })
            {
               Assert.IsTrue(Measure(language + " x " + unit, Repeat(unit, 500000), language) < 1000, language + " " + unit);
            }
         }
      }

      [TestMethod]
      public void FirstPaintOfAHundredThousandLinesIsQuick()
      {
         WpfTestHost.Run(() =>
         {
            string code = Repeat("<Grid x:Name=\"Row\" Margin=\"4\"/>\n", 100000 * 33);
            var block = new CodeBlock { Code = code, Language = CodeLexers.Xaml, ShowLineNumbers = true, MaxHighlightLength = 4000000 };
            var watch = Stopwatch.StartNew();
            using (TestWindow window = TestWindow.Show(block, 600, 300))
            {
               watch.Stop();
               TestContext.WriteLine("First visible paint of " + block.Document.LineCount + " lines (target 100 ms): " + watch.Elapsed.TotalMilliseconds.ToString("F1") + " ms");
               Assert.IsTrue(watch.Elapsed.TotalMilliseconds < 3000);
               var surface = (CodeSurface)block.Surface;
               var scroll = (System.Windows.Controls.ScrollViewer)block.Template.FindName("PART_Scroll", block);
               var scrolling = Stopwatch.StartNew();
               for (int i = 0; i < 50; i++)
               {
                  scroll.ScrollToVerticalOffset(i * 4000.0);
                  TestWindow.Pump();
               }
               scrolling.Stop();
               TestContext.WriteLine("50 scroll steps with layout and render: " + scrolling.Elapsed.TotalMilliseconds.ToString("F1") + " ms");
               Assert.IsTrue(scrolling.Elapsed.TotalMilliseconds < 5000);
               Assert.AreEqual(block.Document.LineCount, surface.RowCount);
            }
         });
      }
   }
}