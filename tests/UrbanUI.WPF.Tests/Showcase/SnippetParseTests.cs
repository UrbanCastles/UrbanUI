using System.Collections.Generic;
using System.Windows;
using System.Windows.Markup;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Showcase.Controls;
using UrbanUI.Showcase.Infrastructure;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Showcase
{
   [TestClass]
   public class SnippetParseTests
   {
      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }
      [DataTestMethod]
      [DynamicData(nameof(Rows))]
      public void SnippetsParse(string id)
      {
         ShowcaseTestSupport.WithShowcaseResources(UrbanThemeMode.Dark, () =>
         {
            var blocks = new List<ExampleBlock>();
            Collect(ShowcaseTestSupport.CreatePage(id), blocks);
            foreach (ExampleBlock block in blocks)
            {
               Assert.IsFalse(string.IsNullOrWhiteSpace(block.Xaml), id + ": the sample \"" + block.Title + "\" has no XAML.");
               string wrapped = "<Grid xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\" xmlns:urban=\"https://github.com/UrbanCastles/UrbanUI\">"
                  + block.Xaml + "</Grid>";
               try
               {
                  Assert.IsNotNull(XamlReader.Parse(wrapped));
               }
               catch (XamlParseException ex)
               {
                  Assert.Fail(id + ": the sample \"" + block.Title + "\" does not parse: " + ex.Message);
               }
            }
         });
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
      private static IEnumerable<object[]> Rows => ShowcaseTestSupport.Entries;
   }
}
