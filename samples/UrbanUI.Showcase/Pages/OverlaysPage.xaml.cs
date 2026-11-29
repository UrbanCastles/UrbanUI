using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Themes;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>Dialogs and the command palette.</summary>
   public partial class OverlaysPage : UserControl
   {
      /// <summary>Creates the page.</summary>
      public OverlaysPage()
      {
         InitializeComponent();
         Palette.ItemsSource = new List<CommandPaletteItem>
         {
            new CommandPaletteItem { Title = "Open settings", Category = "App", Icon = UrbanIcons.Settings, Shortcut = "Ctrl+," },
            new CommandPaletteItem { Title = "Switch theme", Category = "App", Icon = UrbanIcons.Sun, Keywords = "dark light" },
            new CommandPaletteItem { Title = "New document", Category = "File", Icon = UrbanIcons.Document, Shortcut = "Ctrl+N" },
            new CommandPaletteItem { Title = "Toggle glass", Category = "Window", Icon = UrbanIcons.Glass, Keywords = "mica acrylic" }
         };
         Palette.ItemInvoked += (s, e) => PaletteResult.Text = "Last command: " + e.Item.Title;
      }
      private async void OnConfirm(object sender, RoutedEventArgs e)
      {
         var dialog = new ContentDialog
         {
            Title = "Delete this file?",
            Content = "This action cannot be undone.",
            PrimaryButtonText = "Delete",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary
         };
         ContentDialogResult result = await ShowOnWindowAsync(dialog);
         DialogResult.Text = "Result: " + result;
      }
      private async void OnForm(object sender, RoutedEventArgs e)
      {
         var field = new TextField { Header = "Name", PlaceholderText = "Type a name", MinWidth = 280 };
         var dialog = new ContentDialog
         {
            Title = "Create a profile",
            Content = field,
            PrimaryButtonText = "Create",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary
         };
         dialog.PrimaryButtonClick += (s, args) =>
         {
            if (string.IsNullOrWhiteSpace(field.Text))
            {
               field.ErrorText = "Enter a name";
               args.Cancel = true;
            }
         };
         ContentDialogResult result = await ShowOnWindowAsync(dialog);
         DialogResult.Text = result == ContentDialogResult.Primary ? "Created " + field.Text : "Result: " + result;
      }
      private async void OnEmbedded(object sender, RoutedEventArgs e)
      {
         var dialog = new ContentDialog
         {
            Title = "Embedded dialog",
            Content = "This dialog covers only its own host.",
            CloseButtonText = "Close",
            DialogMinWidth = 280
         };
         ContentDialogResult result = await dialog.ShowAsync(EmbeddedHost);
         DialogResult.Text = "Result: " + result;
      }
      private Task<ContentDialogResult> ShowOnWindowAsync(ContentDialog dialog)
      {
         if (Window.GetWindow(this) is UrbanWindow window)
         {
            return dialog.ShowAsync(window);
         }
         return dialog.ShowAsync(EmbeddedHost);
      }
      private void OnOpenPalette(object sender, RoutedEventArgs e)
      {
         Palette.IsOpen = true;
      }
   }
}
