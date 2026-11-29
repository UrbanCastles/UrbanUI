using System.Windows.Media;

namespace UrbanUI.WPF.Controls.Code
{
   /// <summary>
   /// Colors for one <see cref="UrbanUI.WPF.Controls.CodeBlock"/> that replace the <c>UrbanUI.Brush.Code.*</c> theme tokens.
   /// A brush left at null keeps following the theme, so a scheme can override a single color and survives theme switches.
   /// Assign a new scheme (or the same one again) to <c>CodeBlock.ColorScheme</c> after changing it.
   /// </summary>
   public sealed class CodeColorScheme
   {
      /// <summary>Gets or sets the brush for plain text.</summary>
      public Brush Foreground { get; set; }

      /// <summary>Gets or sets the brush for <see cref="CodeTokenKind.Element"/>.</summary>
      public Brush Element { get; set; }

      /// <summary>Gets or sets the brush for <see cref="CodeTokenKind.Attribute"/>.</summary>
      public Brush Attribute { get; set; }

      /// <summary>Gets or sets the brush for <see cref="CodeTokenKind.String"/>.</summary>
      public Brush String { get; set; }

      /// <summary>Gets or sets the brush for <see cref="CodeTokenKind.MarkupExtension"/>.</summary>
      public Brush MarkupExtension { get; set; }

      /// <summary>Gets or sets the brush for <see cref="CodeTokenKind.Property"/>.</summary>
      public Brush Property { get; set; }

      /// <summary>Gets or sets the brush for <see cref="CodeTokenKind.Keyword"/>.</summary>
      public Brush Keyword { get; set; }

      /// <summary>Gets or sets the brush for <see cref="CodeTokenKind.Number"/>.</summary>
      public Brush Number { get; set; }

      /// <summary>Gets or sets the brush for <see cref="CodeTokenKind.Operator"/>.</summary>
      public Brush Operator { get; set; }

      /// <summary>Gets or sets the brush for <see cref="CodeTokenKind.Type"/>.</summary>
      public Brush Type { get; set; }

      /// <summary>Gets or sets the brush for <see cref="CodeTokenKind.Entity"/>.</summary>
      public Brush Entity { get; set; }

      /// <summary>Gets or sets the brush for <see cref="CodeTokenKind.Comment"/>.</summary>
      public Brush Comment { get; set; }

      /// <summary>Gets or sets the brush for <see cref="CodeTokenKind.Punctuation"/>.</summary>
      public Brush Punctuation { get; set; }

      /// <summary>Gets or sets the brush for the line numbers.</summary>
      public Brush LineNumber { get; set; }

      /// <summary>Gets or sets the brush for the selection. It is drawn with part transparency over the text.</summary>
      public Brush Selection { get; set; }

      // Same order as the brush table of the code surface: the token kinds in this order, then the line numbers and the selection.
      internal Brush Get(int index)
      {
         switch (index)
         {
            case 0: return Foreground;
            case 1: return Element;
            case 2: return Attribute;
            case 3: return String;
            case 4: return MarkupExtension;
            case 5: return Property;
            case 6: return Keyword;
            case 7: return Number;
            case 8: return Operator;
            case 9: return Type;
            case 10: return Entity;
            case 11: return Comment;
            case 12: return Punctuation;
            case 13: return LineNumber;
            case 14: return Selection;
            default: return null;
         }
      }
   }
}
