using System.Windows.Controls;
namespace UrbanUI.WPF.Tests.Docs
{
   /// <summary>
   /// The minimal example of every control README, compiled. Nothing shows it; <see cref="DocImageTests"/> renders one sample at a
   /// time and <see cref="DocSnippetTests"/> checks that the XAML matches the READMEs.
   /// </summary>
   public partial class DocSamples : UserControl
   {
      /// <summary>Creates the samples.</summary>
      public DocSamples()
      {
         InitializeComponent();
      }
   }
}
