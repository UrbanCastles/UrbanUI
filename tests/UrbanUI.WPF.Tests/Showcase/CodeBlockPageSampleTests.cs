using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Showcase.Controls;
using UrbanUI.Showcase.Infrastructure;
using UrbanUI.Showcase.Pages;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Code;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Showcase
{
   /// <summary>The "Register your own language" and "Colors for one block" samples on the Code Block page.</summary>
   [TestClass]
   [TestCategory("CodeBlock")]
   public class CodeBlockPageSampleTests
   {
      private const string IniText = "; note\n[server]\nhost=localhost\n# other\n  [logging]\nlevel=debug\r\nempty=";
      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }
      private static string Slice(string text, CodeSpan span)
      {
         return text.Substring(span.Start, span.Length);
      }
      [TestMethod]
      public void IniLexerClassifiesCommentsSectionsKeysOperatorsAndValues()
      {
         CodeSpan[] spans = CodeLexers.Tokenize(new IniLexer(), IniText);
         var expected = new List<KeyValuePair<CodeTokenKind, string>>
         {
            new KeyValuePair<CodeTokenKind, string>(CodeTokenKind.Comment, "; note"),
            new KeyValuePair<CodeTokenKind, string>(CodeTokenKind.Element, "[server]"),
            new KeyValuePair<CodeTokenKind, string>(CodeTokenKind.Attribute, "host"),
            new KeyValuePair<CodeTokenKind, string>(CodeTokenKind.Operator, "="),
            new KeyValuePair<CodeTokenKind, string>(CodeTokenKind.String, "localhost"),
            new KeyValuePair<CodeTokenKind, string>(CodeTokenKind.Comment, "# other"),
            new KeyValuePair<CodeTokenKind, string>(CodeTokenKind.Element, "[logging]"),
            new KeyValuePair<CodeTokenKind, string>(CodeTokenKind.Attribute, "level"),
            new KeyValuePair<CodeTokenKind, string>(CodeTokenKind.Operator, "="),
            new KeyValuePair<CodeTokenKind, string>(CodeTokenKind.String, "debug"),
            new KeyValuePair<CodeTokenKind, string>(CodeTokenKind.Attribute, "empty"),
            new KeyValuePair<CodeTokenKind, string>(CodeTokenKind.Operator, "=")
         };
         CollectionAssert.AreEqual(
            expected.Select(p => p.Key + ":" + p.Value).ToArray(),
            spans.Where(s => s.Kind != CodeTokenKind.Plain && s.Length > 0).Select(s => s.Kind + ":" + Slice(IniText, s)).ToArray());
      }
      [TestMethod]
      public void SourceTextShowsTheRealTokenizeCode()
      {
         string[] lines =
         {
            "int end = text.IndexOf('\\n', start);",
            "string line = text.Substring(start, end - start).TrimEnd('\\r');",
            "output.Add(CodeTokenKind.Comment, start + indent, trimmed.Length);",
            "output.Add(CodeTokenKind.Element, start + indent, trimmed.Length);",
            "output.Add(CodeTokenKind.Attribute, start, equals);",
            "output.Add(CodeTokenKind.Operator, start + equals, 1);",
            "output.Add(CodeTokenKind.String, start + equals + 1, line.Length - equals - 1);",
            "CodeLexers.Register(\"Ini\", new IniLexer(), \"cfg\");"
         };
         foreach (string line in lines)
         {
            StringAssert.Contains(IniLexer.SourceText, line);
         }
      }
      [TestMethod]
      public void LanguageSamplesShowXamlOnly()
      {
         ShowcaseTestSupport.WithShowcaseResources(UrbanThemeMode.Dark, () =>
         {
            var blocks = new List<ExampleBlock>();
            Collect(ShowcaseTestSupport.CreatePage("code-block"), blocks);
            ExampleBlock ini = blocks.Single(b => b.Title == "Register your own language");
            StringAssert.Contains(ini.Xaml, "Language=\"Ini\"");
            AssertNoCSharp(ini.Xaml);
            ExampleBlock colors = blocks.Single(b => b.Title == "Colors for one block");
            AssertNoCSharp(colors.Xaml);
         });
      }
      [TestMethod]
      public void PageShowsTheCSharpInSeparateBlocks()
      {
         ShowcaseTestSupport.WithShowcaseResources(UrbanThemeMode.Dark, () =>
         {
            var page = (CodeBlockPage)ShowcaseTestSupport.CreatePage("code-block");
            Assert.AreEqual(IniLexer.SourceText, ((CodeBlock)page.FindName("IniLexerSource")).Code);
            Assert.AreEqual(CodeBlockPage.ColorSchemeSourceText, ((CodeBlock)page.FindName("ColorSchemeSource")).Code);
         });
      }
      [TestMethod]
      public void IniLanguageResolvesToTheIniLexerOncePageTypeIsInitialized()
      {
         RuntimeHelpers.RunClassConstructor(typeof(CodeBlockPage).TypeHandle);
         WpfTestHost.Run(() =>
         {
            var block = new CodeBlock { Language = "Ini", Code = IniText };
            Assert.AreEqual("Ini", block.ResolvedLanguage);
            Assert.IsInstanceOfType(CodeLexers.Resolve("Ini", IniText, out string name), typeof(IniLexer));
            Assert.AreEqual("Ini", name);
            Assert.IsInstanceOfType(CodeLexers.Find("cfg"), typeof(IniLexer));
         });
      }
      private static void AssertNoCSharp(string xaml)
      {
         foreach (string marker in new[] { "using ", "public sealed class", "ICodeLexer", "CodeLexers.Register", "new CodeColorScheme", "Tokenize(" })
         {
            Assert.IsFalse(xaml.Contains(marker), "The XAML sample contains C#: " + marker);
         }
      }
      private static void Collect(DependencyObject root, List<ExampleBlock> blocks)
      {
         if (root is ExampleBlock block)
         {
            blocks.Add(block);
         }
         foreach (object child in LogicalTreeHelper.GetChildren(root))
         {
            if (child is DependencyObject dependencyObject)
            {
               Collect(dependencyObject, blocks);
            }
         }
      }
   }
}