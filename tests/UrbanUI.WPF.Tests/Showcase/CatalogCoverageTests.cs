using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Showcase.Infrastructure;
using UrbanUI.WPF.Controls;
namespace UrbanUI.WPF.Tests.Showcase
{
   [TestClass]
   public class CatalogCoverageTests
   {
      [TestMethod]
      public void EveryPublicControlIsCoveredByAPage()
      {
         var covered = new HashSet<Type>(ControlCatalog.Entries.SelectMany(entry => entry.Covers));
         List<string> missing = typeof(UrbanWindow).Assembly.GetExportedTypes()
            .Where(type => type.Namespace == "UrbanUI.WPF.Controls" && !type.IsAbstract && typeof(FrameworkElement).IsAssignableFrom(type))
            .Where(type => !covered.Contains(type))
            .Select(type => type.Name)
            .OrderBy(name => name)
            .ToList();
         Assert.AreEqual(0, missing.Count, "No showcase page covers: " + string.Join(", ", missing));
      }
      [TestMethod]
      public void CatalogEntriesAreWellFormed()
      {
         Assert.AreEqual(ControlCatalog.Entries.Count, ControlCatalog.Entries.Select(entry => entry.Id).Distinct().Count(), "Entry identifiers must be unique.");
         foreach (CatalogEntry entry in ControlCatalog.Entries)
         {
            Assert.IsFalse(string.IsNullOrWhiteSpace(entry.Title), entry.Id + " has no title.");
            Assert.IsNotNull(entry.Icon, entry.Id + " has no icon.");
            Assert.IsNotNull(entry.PageType.GetConstructor(Type.EmptyTypes), entry.Id + " has no public parameterless constructor.");
            Assert.IsTrue(entry.Covers.Length > 0, entry.Id + " covers no control.");
         }
      }
   }
}
