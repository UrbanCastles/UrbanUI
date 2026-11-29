namespace UrbanUI.WPF.Controls.Code
{
   /// <summary>The kind of a classified piece of code. Every kind maps to one <c>UrbanUI.Brush.Code.*</c> theme token.</summary>
   public enum CodeTokenKind
   {
      /// <summary>Text without a special meaning. Uses <c>UrbanUI.Brush.Code.Foreground</c>.</summary>
      Plain = 0,
      /// <summary>An element name, such as <c>Grid</c> in <c>&lt;Grid&gt;</c>.</summary>
      Element = 1,
      /// <summary>An attribute name, including attached properties such as <c>Grid.Row</c>.</summary>
      Attribute = 2,
      /// <summary>A string or attribute value, quotes included.</summary>
      String = 3,
      /// <summary>The name of a markup extension, such as <c>Binding</c> in <c>{Binding Path=Name}</c>.</summary>
      MarkupExtension = 4,
      /// <summary>A property or key name: a markup extension argument name, a JSON key or a YAML key.</summary>
      Property = 5,
      /// <summary>A keyword or literal such as <c>true</c>, <c>false</c> and <c>null</c>, and the name of an XML processing instruction.</summary>
      Keyword = 6,
      /// <summary>A number.</summary>
      Number = 7,
      /// <summary>An operator, such as a YAML block scalar indicator.</summary>
      Operator = 8,
      /// <summary>A type-like name: a namespace prefix such as <c>x</c> in <c>x:Name</c>, or a YAML anchor, alias or tag.</summary>
      Type = 9,
      /// <summary>A character entity such as <c>&amp;amp;</c>.</summary>
      Entity = 10,
      /// <summary>A comment.</summary>
      Comment = 11,
      /// <summary>Punctuation such as angle brackets, braces, colons, commas and equal signs.</summary>
      Punctuation = 12
   }
}
