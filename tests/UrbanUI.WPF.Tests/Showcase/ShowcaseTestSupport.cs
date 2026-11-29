using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using UrbanUI.Showcase.Infrastructure;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Showcase
{
   /// <summary>Shared helpers for the showcase tests.</summary>
   internal static class ShowcaseTestSupport
   {
      /// <summary>Gets one row per catalog entry for data-driven tests.</summary>
      internal static IEnumerable<object[]> Entries
      {
         get
         {
            foreach (CatalogEntry entry in ControlCatalog.Entries)
            {
               yield return new object[] { entry.Id };
            }
         }
      }
      /// <summary>Gets one row per catalog entry and theme for data-driven tests.</summary>
      internal static IEnumerable<object[]> EntriesAndModes
      {
         get
         {
            foreach (CatalogEntry entry in ControlCatalog.Entries)
            {
               yield return new object[] { entry.Id, UrbanThemeMode.Dark };
               yield return new object[] { entry.Id, UrbanThemeMode.Light };
            }
         }
      }
      /// <summary>Applies the theme and merges the showcase sky and building brushes into the application resources while the action runs.</summary>
      internal static void WithShowcaseResources(UrbanThemeMode mode, Action action)
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(mode);
            var dictionary = new ResourceDictionary
            {
               Source = new Uri("pack://application:,,,/UrbanUI.Showcase;component/Themes/Showcase" + mode + ".xaml", UriKind.Absolute)
            };
            Application.Current.Resources.MergedDictionaries.Add(dictionary);
            try
            {
               action();
            }
            finally
            {
               Application.Current.Resources.MergedDictionaries.Remove(dictionary);
            }
         });
      }
      /// <summary>Creates the page of a catalog entry.</summary>
      internal static UserControl CreatePage(string id)
      {
         CatalogEntry entry = ControlCatalog.Find(id);
         return (UserControl)Activator.CreateInstance(entry.PageType);
      }
   }
}
