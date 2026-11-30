using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Code;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   [TestCategory("CodeBlock")]
   public class CodeBlockTests
   {
      private const string Sample = "<Grid>\n    <TextBox Text=\"{Binding Name}\"/>\n</Grid>";

      [TestCleanup]
      public void Cleanup()
      {
         WpfTestHost.Run(() =>
         {
            Application.Current.Resources.Remove(UrbanResourceKeys.CodeElementBrush);
            CodeBlock.ClipboardService = new SystemCodeClipboard();
         });
         ThemeTestSupport.Reset();
      }

      private static CodeSurface SurfaceOf(CodeBlock block)
      {
         return (CodeSurface)block.Surface;
      }

      private static Color ColorOf(Brush brush)
      {
         return ((SolidColorBrush)brush).Color;
      }

      private static void PumpUntil(Func<bool> done)
      {
         var watch = System.Diagnostics.Stopwatch.StartNew();
         while (!done() && watch.Elapsed < TimeSpan.FromSeconds(20))
         {
            TestWindow.Pump();
            Thread.Yield();
         }
         Assert.IsTrue(done(), "The condition was not met in time.");
      }

      [TestMethod]
      public void DefaultsAreSet()
      {
         WpfTestHost.Run(() =>
         {
            var block = new CodeBlock();
            Assert.AreEqual(string.Empty, block.Code);
            Assert.AreEqual(CodeLexers.Auto, block.Language);
            Assert.IsFalse(block.ShowLineNumbers);
            Assert.IsFalse(block.WrapLines);
            Assert.IsTrue(block.IsCopyButtonVisible);
            Assert.IsFalse(block.IsCopied);
            Assert.IsNull(block.Header);
            Assert.IsNull(block.ColorScheme);
            Assert.AreEqual(1000000, block.MaxHighlightLength);
         });
      }

      [TestMethod]
      public void TemplateHasPartsWithAndWithoutAppResources()
      {
         WpfTestHost.Run(() => PartAssert.HasParts(new CodeBlock { Code = Sample }, "PART_Surface", "PART_Scroll", "PART_CopyButton", "PART_Header"));
         WpfTestHost.RunWithoutAppResources(() => PartAssert.HasParts(new CodeBlock { Code = Sample }, "PART_Surface"));
      }

      [TestMethod]
      public void ResolvedLanguageFollowsLanguageAndContent()
      {
         WpfTestHost.Run(() =>
         {
            var block = new CodeBlock { Code = "{ \"a\": 1 }" };
            Assert.AreEqual(CodeLexers.Json, block.ResolvedLanguage);
            block.Language = "yaml";
            Assert.AreEqual(CodeLexers.Yaml, block.ResolvedLanguage);
            block.Language = "nope";
            Assert.AreEqual(CodeLexers.PlainText, block.ResolvedLanguage);
         });
      }

      [TestMethod]
      public void SurfaceDrawsTheDocumentInAShownWindow()
      {
         WpfTestHost.Run(() =>
         {
            var block = new CodeBlock { Code = Sample, Language = CodeLexers.Xaml, ShowLineNumbers = true };
            using (TestWindow window = TestWindow.Show(block, 400, 200))
            {
               CodeSurface surface = SurfaceOf(block);
               Assert.IsNotNull(surface);
               Assert.AreEqual(3, surface.Document.LineCount);
               Assert.AreEqual(3, surface.RowCount);
               Assert.IsTrue(surface.CharWidth > 0 && surface.LineHeight > 0);
               Assert.IsNotNull(surface.BrushFor(CodeTokenKind.Element));
            }
         });
      }

      [TestMethod]
      public void ThemeSwitchRecolorsWithoutLexingAgain()
      {
         if (TestWindow.IsHeadless)
         {
            Assert.Inconclusive("The theme refresh of a loaded CodeBlock needs a shown window; it is skipped with " + TestWindow.HeadlessVariable + "=1.");
         }
         WpfTestHost.Run(() =>
         {
            var lexer = new CountingLexer();
            var block = new CodeBlock { Code = Sample, Lexer = lexer };
            using (TestWindow window = TestWindow.Show(block, 400, 200))
            {
               CodeSurface surface = SurfaceOf(block);
               ThemeManager.ApplyTheme(UrbanThemeMode.Dark, ThemeTestSupport.DefaultAccent);
               TestWindow.Pump();
               CodeDocument document = surface.Document;
               Assert.AreEqual(1, lexer.Calls);
               var seen = new Dictionary<UrbanThemeMode, Color>();
               foreach (UrbanThemeMode mode in new[] { UrbanThemeMode.Dark, UrbanThemeMode.Light, UrbanThemeMode.HighContrast, UrbanThemeMode.Dark })
               {
                  ThemeManager.ApplyTheme(mode, ThemeTestSupport.DefaultAccent);
                  TestWindow.Pump();
                  Color expected = ColorOf((Brush)Application.Current.FindResource(UrbanResourceKeys.CodeElementBrush));
                  Assert.AreEqual(expected, ColorOf(surface.BrushFor(CodeTokenKind.Element)), mode.ToString());
                  Assert.AreEqual(ColorOf((Brush)Application.Current.FindResource(UrbanResourceKeys.CodeForegroundBrush)), ColorOf(surface.BrushFor(CodeTokenKind.Plain)));
                  seen[mode] = expected;
               }
               Assert.AreNotEqual(seen[UrbanThemeMode.Dark], seen[UrbanThemeMode.Light]);
               Assert.AreEqual(1, lexer.Calls, "A theme change must not tokenize again.");
               Assert.AreSame(document, surface.Document);
            }
         });
      }

      [TestMethod]
      public void AccentChangeKeepsTheTokenizationToo()
      {
         WpfTestHost.Run(() =>
         {
            var lexer = new CountingLexer();
            var block = new CodeBlock { Code = Sample, Lexer = lexer };
            using (TestWindow window = TestWindow.Show(block, 400, 200))
            {
               ThemeManager.SetAccent(Color.FromRgb(0x00, 0x67, 0xC0));
               TestWindow.Pump();
               Assert.AreEqual(1, lexer.Calls);
            }
         });
      }

      [TestMethod]
      public void AUserTokenOverrideSurvivesThemeSwitches()
      {
         WpfTestHost.Run(() =>
         {
            Application.Current.Resources[UrbanResourceKeys.CodeElementBrush] = new SolidColorBrush(Colors.HotPink);
            var block = new CodeBlock { Code = Sample, Language = CodeLexers.Xaml };
            using (TestWindow window = TestWindow.Show(block, 400, 200))
            {
               foreach (UrbanThemeMode mode in new[] { UrbanThemeMode.Dark, UrbanThemeMode.Light, UrbanThemeMode.HighContrast })
               {
                  ThemeManager.ApplyTheme(mode, ThemeTestSupport.DefaultAccent);
                  TestWindow.Pump();
                  Assert.AreEqual(Colors.HotPink, ColorOf(SurfaceOf(block).BrushFor(CodeTokenKind.Element)), mode.ToString());
               }
            }
         });
      }

      [TestMethod]
      public void AColorSchemeWinsOverTheTokensAndSurvivesThemeSwitches()
      {
         if (TestWindow.IsHeadless)
         {
            Assert.Inconclusive("The theme refresh of a loaded CodeBlock needs a shown window; it is skipped with " + TestWindow.HeadlessVariable + "=1.");
         }
         WpfTestHost.Run(() =>
         {
            var block = new CodeBlock { Code = Sample, Language = CodeLexers.Xaml, ColorScheme = new CodeColorScheme { Element = new SolidColorBrush(Colors.Orange) } };
            using (TestWindow window = TestWindow.Show(block, 400, 200))
            {
               foreach (UrbanThemeMode mode in new[] { UrbanThemeMode.Light, UrbanThemeMode.Dark })
               {
                  ThemeManager.ApplyTheme(mode, ThemeTestSupport.DefaultAccent);
                  TestWindow.Pump();
                  CodeSurface surface = SurfaceOf(block);
                  Assert.AreEqual(Colors.Orange, ColorOf(surface.BrushFor(CodeTokenKind.Element)));
                  Color attribute = ColorOf((Brush)Application.Current.FindResource(UrbanResourceKeys.CodeAttributeBrush));
                  Assert.AreEqual(attribute, ColorOf(surface.BrushFor(CodeTokenKind.Attribute)), "Brushes left null follow the theme.");
               }
            }
         });
      }

      [TestMethod]
      public void CopyCommandPutsTheExactCodeOnTheClipboardSeam()
      {
         WpfTestHost.Run(() =>
         {
            var clipboard = new FakeClipboard();
            CodeBlock.ClipboardService = clipboard;
            var block = new CodeBlock { Code = Sample };
            using (TestWindow window = TestWindow.Show(block, 400, 200))
            {
               Assert.IsTrue(CodeBlock.CopyCommand.CanExecute(null, block));
               CodeBlock.CopyCommand.Execute(null, block);
               Assert.AreEqual(1, clipboard.Texts.Count);
               Assert.AreEqual(Sample, clipboard.Texts[0]);
               Assert.IsTrue(block.IsCopied);
               block.Code = string.Empty;
               Assert.IsFalse(CodeBlock.CopyCommand.CanExecute(null, block));
            }
         });
      }

      [TestMethod]
      public void TheCopyButtonRunsTheCommandAndTheSelectionCopiesItsText()
      {
         WpfTestHost.Run(() =>
         {
            var clipboard = new FakeClipboard();
            CodeBlock.ClipboardService = clipboard;
            var block = new CodeBlock { Code = Sample };
            using (TestWindow window = TestWindow.Show(block, 400, 200))
            {
               var button = (System.Windows.Controls.Button)block.Template.FindName("PART_CopyButton", block);
               Assert.AreSame(CodeBlock.CopyCommand, button.Command);
               button.Command.Execute(null);
               ((System.Windows.Input.RoutedCommand)button.Command).Execute(null, block);
               Assert.AreEqual(Sample, clipboard.Texts.Last());
               CodeSurface surface = SurfaceOf(block);
               surface.Select(0, 6);
               Assert.AreEqual("<Grid>", surface.SelectedText);
               surface.CopySelection();
               Assert.AreEqual("<Grid>", clipboard.Texts.Last());
               surface.ClearSelection();
               int count = clipboard.Texts.Count;
               surface.CopySelection();
               Assert.AreEqual(count, clipboard.Texts.Count, "Nothing is copied without a selection.");
               surface.SelectAll();
               Assert.AreEqual(Sample, surface.SelectedText);
            }
         });
      }

      [TestMethod]
      public void HeaderRowHidesWithoutHeaderAndCopyButton()
      {
         WpfTestHost.Run(() =>
         {
            var block = new CodeBlock { Code = Sample, IsCopyButtonVisible = false };
            using (TestWindow window = TestWindow.Show(block, 400, 200))
            {
               var header = (FrameworkElement)block.Template.FindName("PART_Header", block);
               Assert.AreEqual(Visibility.Collapsed, header.Visibility);
               block.Header = "Example.xaml";
               TestWindow.Pump();
               Assert.AreEqual(Visibility.Visible, header.Visibility);
            }
         });
      }

      [TestMethod]
      public void WrapLinesAddsRowsAndLineNumbersStayPerLine()
      {
         WpfTestHost.Run(() =>
         {
            string longLine = new string('x', 300);
            var block = new CodeBlock { Code = longLine + "\nshort", Language = CodeLexers.PlainText, WrapLines = true };
            using (TestWindow window = TestWindow.Show(block, 300, 200))
            {
               CodeSurface surface = SurfaceOf(block);
               Assert.AreEqual(2, surface.Document.LineCount);
               Assert.IsTrue(surface.RowCount > 2, "Rows: " + surface.RowCount);
               block.WrapLines = false;
               TestWindow.Pump();
               Assert.AreEqual(2, surface.RowCount);
            }
         });
      }

      [TestMethod]
      public void PointsMapToCharacterIndexes()
      {
         WpfTestHost.Run(() =>
         {
            var block = new CodeBlock { Code = "ab\n\tcd", Language = CodeLexers.PlainText };
            using (TestWindow window = TestWindow.Show(block, 300, 200))
            {
               CodeSurface surface = SurfaceOf(block);
               double top = 10 + surface.LineHeight + surface.LineHeight / 2;
               Assert.AreEqual(0, surface.IndexFromPoint(new Point(0, 0)));
               Assert.AreEqual(6, surface.IndexFromPoint(new Point(5000, 5000)));
               Assert.AreEqual(3, surface.IndexFromPoint(new Point(0, top)));
            }
         });
      }

      [TestMethod]
      public void LongCodeShowsPlainFirstThenHighlightsInTheBackgroundOnce()
      {
         WpfTestHost.Run(() =>
         {
            var lexer = new CountingLexer();
            string code = string.Concat(Enumerable.Repeat("<a b=\"c\"/>\n", 8000));
            Assert.IsTrue(code.Length > CodeBlock.BackgroundThreshold);
            var block = new CodeBlock { Code = code, Lexer = lexer };
            CodeDocument plain = block.Document;
            Assert.AreEqual(1, plain.Spans.Length, "The text is plain until the background pass is done.");
            using (TestWindow window = TestWindow.Show(block, 400, 200))
            {
               PumpUntil(() => block.HighlightTask.IsCompleted);
               Assert.IsTrue(block.Document.Spans.Length > 1);
               Assert.AreEqual(1, lexer.Calls);
               Assert.AreEqual(8001, block.Document.LineCount);
            }
         });
      }

      [TestMethod]
      public void FastChangesAreDebouncedAndStaleResultsAreDropped()
      {
         WpfTestHost.Run(() =>
         {
            var lexer = new CountingLexer();
            string big = new string('a', CodeBlock.BackgroundThreshold + 10);
            var block = new CodeBlock { Code = big, Lexer = lexer };
            using (TestWindow window = TestWindow.Show(block, 400, 200))
            {
               PumpUntil(() => block.HighlightTask.IsCompleted);
               int before = lexer.Calls;
               block.Code = big + "a";
               Assert.IsNotNull(block.Document);
               block.Code = big + "b";
               Assert.IsNotNull(block.Document);
               block.Code = big + "bc";
               Assert.IsNotNull(block.Document);
               PumpUntil(() => block.HighlightTask.IsCompleted);
               TestWindow.Pump();
               Assert.AreEqual(before + 1, lexer.Calls, "Only the last change is lexed.");
               Assert.AreEqual(big.Length + 2, block.Document.Text.Length);
            }
         });
      }

      [TestMethod]
      public void MaxHighlightLengthLexesOnlyThePrefix()
      {
         WpfTestHost.Run(() =>
         {
            var lexer = new CountingLexer();
            var block = new CodeBlock { Code = new string('a', 1000), Lexer = lexer, MaxHighlightLength = 100 };
            Assert.AreEqual(1, block.Document.Spans.Length);
            Assert.AreEqual(100, lexer.LastLength);
            Assert.AreEqual(1000, block.Document.Spans[block.Document.Spans.Length - 1].End);
         });
      }

      [TestMethod]
      public void AutomationPeerExposesTheCodeAsAReadOnlyValue()
      {
         WpfTestHost.Run(() =>
         {
            var block = new CodeBlock { Code = Sample, Header = "Example" };
            AutomationPeer peer = UIElementAutomationPeer.CreatePeerForElement(block);
            Assert.AreEqual(System.Windows.Automation.Peers.AutomationControlType.Document, peer.GetAutomationControlType());
            var value = (System.Windows.Automation.Provider.IValueProvider)peer.GetPattern(PatternInterface.Value);
            Assert.AreEqual(Sample, value.Value);
            Assert.IsTrue(value.IsReadOnly);
            Assert.AreEqual("Example", peer.GetName());
         });
      }

      [TestMethod]
      public void TokensExistInEveryPaletteAndPassContrastOnTheCodeBackground()
      {
         WpfTestHost.Run(() =>
         {
            string[] colors =
            {
               UrbanResourceKeys.CodeForegroundColor, UrbanResourceKeys.CodeLineNumberColor, UrbanResourceKeys.CodeElementColor, UrbanResourceKeys.CodeAttributeColor,
               UrbanResourceKeys.CodeStringColor, UrbanResourceKeys.CodeMarkupExtensionColor, UrbanResourceKeys.CodeCommentColor, UrbanResourceKeys.CodePunctuationColor,
               UrbanResourceKeys.CodeKeywordColor, UrbanResourceKeys.CodeNumberColor, UrbanResourceKeys.CodePropertyColor, UrbanResourceKeys.CodeOperatorColor,
               UrbanResourceKeys.CodeTypeColor, UrbanResourceKeys.CodeEntityColor
            };
            foreach (string palette in new[] { "Dark", "Light" })
            {
               ResourceDictionary dictionary = ThemeTestSupport.LoadPalette(palette);
               Color background = ThemeTestSupport.GetColor(dictionary, UrbanResourceKeys.CodeBackgroundColor);
               foreach (string key in colors)
               {
                  double ratio = ColorMath.ContrastRatio(ThemeTestSupport.GetColor(dictionary, key), background);
                  Assert.IsTrue(ratio >= 4.5, palette + " " + key + " has contrast " + ratio.ToString("F2"));
               }
            }
            Assert.IsNotNull(ThemeTestSupport.LoadPalette("HighContrast")[UrbanResourceKeys.CodeBackgroundBrush]);
         });
      }

      private sealed class FakeClipboard : ICodeClipboard
      {
         internal List<string> Texts { get; } = new List<string>();

         public void SetText(string text)
         {
            Texts.Add(text);
         }
      }

      internal sealed class CountingLexer : ICodeLexer
      {
         private int _calls;

         internal int Calls
         {
            get { return _calls; }
         }

         internal int LastLength { get; private set; }

         public void Tokenize(string text, CodeSpanWriter output)
         {
            Interlocked.Increment(ref _calls);
            LastLength = text.Length;
            int i = 0;
            while (i < text.Length)
            {
               int next = text.IndexOf('<', i + 1);
               if (next < 0)
               {
                  next = text.Length;
               }
               output.Add(text[i] == '<' ? CodeTokenKind.Element : CodeTokenKind.Plain, i, 1);
               output.Add(CodeTokenKind.Plain, i + 1, next - i - 1);
               i = next;
            }
         }
      }
   }
}
