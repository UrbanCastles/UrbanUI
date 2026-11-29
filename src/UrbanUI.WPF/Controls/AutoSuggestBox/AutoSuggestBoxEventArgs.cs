using System.Windows;
namespace UrbanUI.WPF.Controls
{
   /// <summary>Why the text of an <see cref="AutoSuggestBox"/> changed.</summary>
   public enum AutoSuggestionBoxTextChangeReason
   {
      /// <summary>The user typed or edited the text.</summary>
      UserInput = 0,
      /// <summary>Code set <see cref="AutoSuggestBox.Text"/>.</summary>
      ProgrammaticChange = 1,
      /// <summary>The text was replaced because the user chose a suggestion.</summary>
      SuggestionChosen = 2
   }
   /// <summary>Data for <see cref="AutoSuggestBox.TextChanged"/>.</summary>
   public sealed class AutoSuggestBoxTextChangedEventArgs : RoutedEventArgs
   {
      internal AutoSuggestBoxTextChangedEventArgs(RoutedEvent routedEvent, object source, AutoSuggestionBoxTextChangeReason reason)
         : base(routedEvent, source)
      {
         Reason = reason;
      }
      /// <summary>Gets why the text changed.</summary>
      public AutoSuggestionBoxTextChangeReason Reason { get; }
   }
   /// <summary>Data for <see cref="AutoSuggestBox.SuggestionChosen"/>.</summary>
   public sealed class AutoSuggestBoxSuggestionChosenEventArgs : RoutedEventArgs
   {
      internal AutoSuggestBoxSuggestionChosenEventArgs(RoutedEvent routedEvent, object source, object selectedItem)
         : base(routedEvent, source)
      {
         SelectedItem = selectedItem;
      }
      /// <summary>Gets the suggestion the user chose.</summary>
      public object SelectedItem { get; }
   }
   /// <summary>Data for <see cref="AutoSuggestBox.QuerySubmitted"/>.</summary>
   public sealed class AutoSuggestBoxQuerySubmittedEventArgs : RoutedEventArgs
   {
      internal AutoSuggestBoxQuerySubmittedEventArgs(RoutedEvent routedEvent, object source, string queryText, object chosenSuggestion)
         : base(routedEvent, source)
      {
         QueryText = queryText;
         ChosenSuggestion = chosenSuggestion;
      }
      /// <summary>Gets the text that was submitted.</summary>
      public string QueryText { get; }
      /// <summary>Gets the highlighted or clicked suggestion, or null when the user submitted the typed text.</summary>
      public object ChosenSuggestion { get; }
   }
}
