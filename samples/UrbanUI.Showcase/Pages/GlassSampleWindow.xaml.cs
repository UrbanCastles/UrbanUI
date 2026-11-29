using System.Collections.Generic;
using UrbanUI.WPF.Controls;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>A small file transfer app drawn with UrbanUI controls and the glass window style. Opened from Glass Studio.</summary>
   public partial class GlassSampleWindow : UrbanWindow
   {
      /// <summary>Creates the window.</summary>
      public GlassSampleWindow()
      {
         InitializeComponent();
         Rows.ItemsSource = new List<TransferRow>
         {
            new TransferRow("Holiday photos.zip", "1.2 GB", 72),
            new TransferRow("Quarterly report.xlsx", "4.8 MB", 100),
            new TransferRow("Screen recording.mp4", "860 MB", 35),
            new TransferRow("Invoice 2041.pdf", "310 KB", 100)
         };
      }
      /// <summary>One line of the transfer table.</summary>
      internal sealed class TransferRow
      {
         internal TransferRow(string name, string size, double percent)
         {
            Name = name;
            Size = size;
            Percent = percent;
         }
         /// <summary>Gets the file name.</summary>
         public string Name { get; }
         /// <summary>Gets the size text.</summary>
         public string Size { get; }
         /// <summary>Gets the transfer progress from 0 to 100.</summary>
         public double Percent { get; }
      }
   }
}