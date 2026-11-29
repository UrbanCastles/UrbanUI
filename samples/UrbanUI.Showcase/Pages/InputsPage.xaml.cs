using System.Windows;
using System.Windows.Controls;
using UrbanUI.WPF.Controls;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>Text, number and suggestion inputs.</summary>
   public partial class InputsPage : UserControl
   {
      private static readonly string[] Fruit =
      {
         "Apple", "Apricot", "Avocado", "Banana", "Blackberry", "Blueberry", "Cherry", "Coconut", "Fig", "Grape",
         "Guava", "Kiwi", "Lemon", "Lime", "Mango", "Melon", "Orange", "Papaya", "Peach", "Pear", "Pineapple", "Plum", "Raspberry", "Strawberry"
      };
      /// <summary>Creates the page.</summary>
      public InputsPage()
      {
         InitializeComponent();
         FruitBox.ItemsSource = Fruit;
         FruitBox.TextChanged += OnFruitTextChanged;
         FruitBox.QuerySubmitted += OnFruitQuerySubmitted;
      }
      private void OnFruitTextChanged(object sender, AutoSuggestBoxTextChangedEventArgs e)
      {
         if (e.Reason != AutoSuggestionBoxTextChangeReason.UserInput)
         {
            return;
         }
         string text = FruitBox.Text ?? string.Empty;
         FruitBox.ItemsSource = text.Length == 0
            ? Fruit
            : System.Array.FindAll(Fruit, f => f.IndexOf(text, System.StringComparison.OrdinalIgnoreCase) >= 0);
      }
      private void OnFruitQuerySubmitted(object sender, AutoSuggestBoxQuerySubmittedEventArgs e)
      {
         FruitResult.Text = "Submitted: " + e.QueryText;
      }
   }
}
