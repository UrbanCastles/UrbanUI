using System;
using System.Windows;
using System.Windows.Controls;
using UrbanUI.Showcase.Infrastructure;
using UrbanUI.WPF.Controls;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>The home page with the skyline and a clickable row for every other page.</summary>
   public partial class HomePage : UserControl
   {
      /// <summary>Creates the page.</summary>
      public HomePage()
      {
         InitializeComponent();
         int count = 0;
         foreach (CatalogEntry entry in ControlCatalog.Entries)
         {
            if (entry.PageType == typeof(HomePage))
            {
               continue;
            }
            count++;
            var card = new SettingsCard
            {
               Header = entry.Title,
               Description = entry.Summary,
               HeaderIcon = entry.Icon,
               IsClickEnabled = true,
               Width = 468,
               Margin = new Thickness(0, 0, 12, 12),
               Tag = entry.Id
            };
            card.Click += OnCardClick;
            Districts.Children.Add(card);
         }
         PageCount.Text = count + " districts";
      }
      /// <summary>Occurs when the user picks a tile. The argument is the catalog identifier.</summary>
      public event EventHandler<string> NavigateRequested;
      private void OnCardClick(object sender, RoutedEventArgs e)
      {
         NavigateRequested?.Invoke(this, (string)((FrameworkElement)sender).Tag);
      }
   }
}

