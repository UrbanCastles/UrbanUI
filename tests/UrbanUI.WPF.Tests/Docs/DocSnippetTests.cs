using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Markup;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Docs
{
   /// <summary>
   /// Keeps the code in the docs honest. Every <c>xml</c> block parses with the real library, every <c>csharp</c> block matches a
   /// region of <c>DocSnippets.cs</c> (which compiles with this project), and the first <c>xml</c> block of each control README is
   /// copied into <c>DocSamples.xaml</c>, which the markup compiler checks.
   /// </summary>
   [TestClass]
   [TestCategory("Docs")]
   public class DocSnippetTests
   {
      private const string Presentation = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
      private const string Wrapper = "<Grid xmlns=\"" + Presentation + "\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\""
         + " xmlns:urban=\"https://github.com/UrbanCastles/UrbanUI\" xmlns:sys=\"clr-namespace:System;assembly=mscorlib\">";
      private static readonly string[] AllowedAssemblies = { "UrbanUI.WPF", "mscorlib", "System", "System.Runtime", "PresentationFramework", "PresentationCore", "WindowsBase" };
      private static readonly Regex ClrNamespace = new Regex("xmlns(?::\\w+)?=\"clr-namespace:([^;\"]*)(?:;assembly=([^\"]+))?\"");
      private static readonly Regex XClass = new Regex("\\s+x:Class=\"[^\"]*\"");
      private static readonly Regex Region = new Regex(@"^\s*#region doc: (?<file>\S+) #(?<index>\d+)\s*$");
      private static readonly Regex EndRegion = new Regex(@"^\s*#endregion");
      private static readonly Regex Using = new Regex(@"^\s*using\s+(?<ns>[\w\.]+)\s*;\s*$");
      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }
      private static IEnumerable<object[]> DocRows => DocMarkdown.AllDocs().Select(f => new object[] { f });
      private static IEnumerable<object[]> ReadmeRows => DocMarkdown.ControlReadmes().Select(f => new object[] { DocMarkdown.Relative(f) });
      [DataTestMethod]
      [DynamicData(nameof(DocRows))]
      public void XmlBlocksParse(string file)
      {
         string text = File.ReadAllText(DocMarkdown.Absolute(file));
         var failures = new List<string>();
         WpfTestHost.Run(() =>
         {
            foreach (DocBlock block in DocMarkdown.Blocks(text).Where(b => b.Language == "xml"))
            {
               string where = file + " line " + block.Line + ": ";
               foreach (Match match in ClrNamespace.Matches(block.Code))
               {
                  string assembly = match.Groups[2].Value;
                  if (!AllowedAssemblies.Contains(assembly))
                  {
                     failures.Add(where + "the clr-namespace \"" + match.Groups[1].Value + "\" names no library assembly. Doc XAML must not depend on an app.");
                  }
               }
               try
               {
                  CleanUp(XamlReader.Parse(Prepare(block.Code)));
               }
               catch (Exception ex) when (ex is XamlParseException || ex is System.Xml.XmlException || ex is InvalidOperationException)
               {
                  failures.Add(where + ex.Message);
               }
            }
         });
         Assert.AreEqual(0, failures.Count, string.Join(Environment.NewLine, failures));
      }
      [DataTestMethod]
      [DynamicData(nameof(DocRows))]
      public void CSharpBlocksMatchDocSnippets(string file)
      {
         Dictionary<string, string> regions = ReadRegions();
         HashSet<string> namespaces = KnownNamespaces();
         var failures = new List<string>();
         foreach (DocBlock block in DocMarkdown.Blocks(File.ReadAllText(DocMarkdown.Absolute(file))).Where(b => b.Language == "csharp"))
         {
            string key = file + " #" + block.Index;
            string code = StripUsings(block.Code, namespaces, key, failures);
            if (!regions.TryGetValue(key, out string region))
            {
               failures.Add(key + " (line " + block.Line + "): no \"#region doc: " + key + "\" in DocSnippets.cs.");
               continue;
            }
            if (DocMarkdown.Normalize(code) != DocMarkdown.Normalize(region))
            {
               failures.Add(key + " (line " + block.Line + "): the block differs from its region in DocSnippets.cs." + Environment.NewLine
                  + "  doc:     " + DocMarkdown.Normalize(code) + Environment.NewLine + "  snippet: " + DocMarkdown.Normalize(region));
            }
         }
         Assert.AreEqual(0, failures.Count, string.Join(Environment.NewLine, failures));
      }
      [TestMethod]
      public void EveryDocSnippetRegionBelongsToABlock()
      {
         var blocks = new HashSet<string>();
         foreach (string file in DocMarkdown.AllDocs())
         {
            foreach (DocBlock block in DocMarkdown.Blocks(File.ReadAllText(DocMarkdown.Absolute(file))).Where(b => b.Language == "csharp"))
            {
               blocks.Add(file + " #" + block.Index);
            }
         }
         string[] orphans = ReadRegions().Keys.Where(k => !blocks.Contains(k)).OrderBy(k => k).ToArray();
         Assert.AreEqual(0, orphans.Length, "Regions without a csharp block: " + string.Join(", ", orphans));
      }
      [DataTestMethod]
      [DynamicData(nameof(ReadmeRows))]
      public void MinimalExampleIsCompiledInDocSamples(string file)
      {
         DocBlock first = DocMarkdown.Blocks(File.ReadAllText(DocMarkdown.Absolute(file))).FirstOrDefault(b => b.Language == "xml");
         Assert.IsNotNull(first, file + " has no xml block.");
         string samples = DocMarkdown.Normalize(File.ReadAllText(Path.Combine(DocMarkdown.DocTestsFolder(), "DocSamples.xaml")));
         string example = DocMarkdown.Normalize(XClass.Replace(first.Code, string.Empty));
         Assert.IsTrue(samples.Contains(example), file + ": the first xml block (line " + first.Line + ") is not in DocSamples.xaml:" + Environment.NewLine + example);
      }
      /// <summary>Turns a doc block into XAML that <see cref="XamlReader"/> can parse on its own.</summary>
      internal static string Prepare(string code)
      {
         string trimmed = code.Trim();
         if (trimmed.StartsWith("<Application", StringComparison.Ordinal))
         {
            XElement application = XElement.Parse(trimmed);
            XElement resources = application.Elements().FirstOrDefault(e => e.Name.LocalName == "Application.Resources");
            XElement content = resources?.Elements().FirstOrDefault();
            if (content == null)
            {
               throw new InvalidOperationException("The Application block has no Application.Resources content.");
            }
            var copy = new XElement(content);
            foreach (XAttribute declaration in application.Attributes().Where(a => a.IsNamespaceDeclaration))
            {
               if (copy.Attribute(declaration.Name) == null)
               {
                  copy.SetAttributeValue(declaration.Name, declaration.Value);
               }
            }
            return copy.ToString();
         }
         int end = trimmed.IndexOf('>');
         if (end > 0 && trimmed.Substring(0, end).Contains("xmlns=\""))
         {
            return XClass.Replace(trimmed, string.Empty);
         }
         return Wrapper + trimmed + "</Grid>";
      }
      /// <summary>Closes parsed windows and detaches parsed ControlsDictionary instances from the theme manager.</summary>
      internal static void CleanUp(object parsed)
      {
         if (parsed is System.Windows.Window window)
         {
            Unregister(window.Resources);
            WpfTestHost.CloseWindow(window);
            return;
         }
         if (parsed is ResourceDictionary dictionary)
         {
            Unregister(dictionary);
            return;
         }
         if (parsed is FrameworkElement element)
         {
            Unregister(element.Resources);
            foreach (object child in LogicalTreeHelper.GetChildren(element))
            {
               CleanUp(child);
            }
         }
      }
      private static void Unregister(ResourceDictionary dictionary)
      {
         if (dictionary is ControlsDictionary controls)
         {
            ThemeManager.Unregister(controls);
         }
         foreach (ResourceDictionary merged in dictionary.MergedDictionaries)
         {
            Unregister(merged);
         }
      }
      /// <summary>Reads the <c>#region doc: file #n</c> blocks of DocSnippets.cs.</summary>
      internal static Dictionary<string, string> ReadRegions()
      {
         var regions = new Dictionary<string, string>(StringComparer.Ordinal);
         string[] lines = File.ReadAllLines(Path.Combine(DocMarkdown.DocTestsFolder(), "DocSnippets.cs"));
         for (int i = 0; i < lines.Length; i++)
         {
            Match open = Region.Match(lines[i]);
            if (!open.Success)
            {
               continue;
            }
            string key = open.Groups["file"].Value + " #" + open.Groups["index"].Value;
            var body = new List<string>();
            for (i++; i < lines.Length && !EndRegion.IsMatch(lines[i]); i++)
            {
               body.Add(lines[i]);
            }
            Assert.IsFalse(regions.ContainsKey(key), "DocSnippets.cs has two regions for " + key);
            regions[key] = string.Join("\n", body);
         }
         return regions;
      }
      /// <summary>Removes the leading using directives of a block and checks that each names a real namespace.</summary>
      private static string StripUsings(string code, HashSet<string> namespaces, string key, List<string> failures)
      {
         string[] lines = DocMarkdown.SplitLines(code);
         int first = 0;
         for (; first < lines.Length; first++)
         {
            if (string.IsNullOrWhiteSpace(lines[first]))
            {
               continue;
            }
            Match match = Using.Match(lines[first]);
            if (!match.Success)
            {
               break;
            }
            if (!namespaces.Contains(match.Groups["ns"].Value))
            {
               failures.Add(key + ": \"using " + match.Groups["ns"].Value + ";\" is not a namespace of the library or WPF.");
            }
         }
         return string.Join("\n", lines.Skip(first));
      }
      private static HashSet<string> KnownNamespaces()
      {
         var namespaces = new HashSet<string>(StringComparer.Ordinal);
         Assembly[] assemblies =
         {
            typeof(UrbanWindow).Assembly, typeof(System.Windows.Window).Assembly, typeof(UIElement).Assembly,
            typeof(DependencyObject).Assembly, typeof(object).Assembly, typeof(System.Diagnostics.TraceSource).Assembly,
            typeof(System.Collections.ObjectModel.ObservableCollection<>).Assembly, typeof(System.Windows.Input.ICommand).Assembly,
            typeof(System.ComponentModel.INotifyPropertyChanged).Assembly, typeof(System.Linq.Enumerable).Assembly
         };
         foreach (Assembly assembly in assemblies)
         {
            Type[] types;
            try
            {
               types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
               types = ex.Types.Where(t => t != null).ToArray();
            }
            foreach (Type type in types)
            {
               if (type.Namespace != null)
               {
                  namespaces.Add(type.Namespace);
               }
            }
         }
         return namespaces;
      }
   }
}
