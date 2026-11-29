using System;
using System.Windows.Media;
namespace UrbanUI.Showcase.Infrastructure
{
   /// <summary>Describes one showcase page.</summary>
   public sealed class CatalogEntry
   {
      /// <summary>Gets the stable identifier, used for snapshot file names.</summary>
      public string Id { get; set; }
      /// <summary>Gets the display title.</summary>
      public string Title { get; set; }
      /// <summary>Gets the category shown in the navigation. The category "App" marks footer entries.</summary>
      public string Category { get; set; }
      /// <summary>Gets the navigation icon.</summary>
      public Geometry Icon { get; set; }
      /// <summary>Gets a one-line description.</summary>
      public string Summary { get; set; }
      /// <summary>Gets the page type. It has a public parameterless constructor.</summary>
      public Type PageType { get; set; }
      /// <summary>Gets the library control types the page shows.</summary>
      public Type[] Covers { get; set; }
      /// <summary>Gets search keywords.</summary>
      public string[] Keywords { get; set; }
      /// <summary>Gets whether the entry belongs in the footer of the navigation.</summary>
      public bool IsFooter => string.Equals(Category, ControlCatalog.FooterCategory, StringComparison.Ordinal);
   }
}
