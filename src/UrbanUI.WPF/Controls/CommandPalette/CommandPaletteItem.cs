using System.Windows.Input;
using System.Windows.Media;
namespace UrbanUI.WPF.Controls
{
   /// <summary>One command that can be listed and searched in a <see cref="CommandPalette"/>.</summary>
   public class CommandPaletteItem
   {
      /// <summary>Gets or sets the main text. It is matched against the query.</summary>
      public string Title { get; set; }
      /// <summary>Gets or sets the secondary text shown below the title.</summary>
      public string Subtitle { get; set; }
      /// <summary>Gets or sets the group name shown at the end of the row.</summary>
      public string Category { get; set; }
      /// <summary>Gets or sets extra words that are matched against the query but not shown.</summary>
      public string Keywords { get; set; }
      /// <summary>Gets or sets the icon, drawn with a stroke like <see cref="UrbanUI.WPF.Themes.UrbanIcons"/>.</summary>
      public Geometry Icon { get; set; }
      /// <summary>Gets or sets the shortcut text shown at the end of the row, for example <c>Ctrl+S</c>.</summary>
      public string Shortcut { get; set; }
      /// <summary>Gets or sets the command that runs when the item is invoked and can execute.</summary>
      public ICommand Command { get; set; }
      /// <summary>Gets or sets the parameter passed to <see cref="Command"/>.</summary>
      public object CommandParameter { get; set; }
      /// <summary>Gets or sets any value the app wants to attach.</summary>
      public object Tag { get; set; }
   }
}
