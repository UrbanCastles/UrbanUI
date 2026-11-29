using System;
using System.Windows;
using System.Windows.Controls;
using UrbanUI.Showcase.Infrastructure;
using UrbanUI.WPF.Controls;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>The home page with the skyline and a tile for every other page.</summary>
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
            var card = new Card
            {
               TitleText = entry.Title,
               SubText = entry.Category,
               MessageText = entry.Summary,
               IconPath = entry.Icon,
               Width = 240,
               Height = 150,
               Margin = new Thickness(0, 0, 16, 16),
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

