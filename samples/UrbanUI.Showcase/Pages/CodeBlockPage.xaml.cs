using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using UrbanUI.Showcase.Infrastructure;
using UrbanUI.WPF.Controls.Code;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>A live editor next to a CodeBlock, with a sample for each built-in language.</summary>
   public partial class CodeBlockPage : UserControl
   {
      private static readonly Dictionary<string, string> Samples = new Dictionary<string, string>
      {
         [CodeLexers.Xaml] = "<Grid xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"\n      xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\"\n      xmlns:urban=\"https://github.com/UrbanCastles/UrbanUI\">\n    <!-- Bound text with a converter -->\n    <urban:TextField x:Name=\"Name\" Grid.Row=\"1\"\n                     Header=\"Name\"\n                     Text=\"{Binding Path=UserName, Mode=TwoWay, UpdateSourceTrigger=PropertyChanged}\"\n                     Foreground=\"{DynamicResource UrbanUI.Brush.Text.Primary}\"/>\n    <TextBlock Text=\"Fish &amp; chips\" Width=\"{x:Static SystemParameters.ScrollWidth}\"/>\n</Grid>",
         [CodeLexers.Xml] = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<!-- Application settings -->\n<configuration>\n  <appSettings>\n    <add key=\"Theme\" value=\"Dark\"/>\n    <add key=\"Title\" value=\"R&amp;D tools\"/>\n  </appSettings>\n  <script><![CDATA[ if (a < b) { run(); } ]]></script>\n</configuration>",
         [CodeLexers.Json] = "{\n  // JSONC comments are fine\n  \"name\": \"UrbanUI\",\n  \"version\": 0.9,\n  \"preview\": true,\n  \"license\": null,\n  \"targets\": [\"net462\", \"net6.0-windows\", \"net8.0-windows\"],\n  \"size\": { \"width\": 1.2e3, \"height\": -40 }\n}",
         [CodeLexers.Yaml] = "# Build pipeline\n---\nname: build\non: [push, pull_request]\nenv: &defaults\n  configuration: \"Release\"\n  retries: 3\njobs:\n  test:\n    <<: *defaults\n    steps:\n      - run: dotnet test\n      - name: Notes\n        run: |\n          echo one\n          echo two\n    enabled: true\n    owner: ~",
         [CodeLexers.PlainText] = "Plain text keeps its color.\nUse it for output, logs or any language\nthat has no lexer registered.",
         [CodeLexers.Auto] = "{ \"detected\": \"as JSON from the first characters\" }"
      };
      public const string ColorSchemeSourceText = "using System.Windows.Media;\nusing UrbanUI.WPF.Controls.Code;\n\ncodeBlock.ColorScheme = new CodeColorScheme\n{\n    Element = new SolidColorBrush(Colors.Orange),\n    Comment = Brushes.Gray\n};";
      /// <summary>Registers the sample INI language before any sample on the page is parsed.</summary>
      static CodeBlockPage()
      {
         CodeLexers.Register("Ini", new IniLexer(), "cfg");
      }

      /// <summary>Creates the page.</summary>
      public CodeBlockPage()
      {
         InitializeComponent();
         IniLexerSource.Code = IniLexer.SourceText;
         ColorSchemeSource.Code = ColorSchemeSourceText;
         foreach (string name in new[] { CodeLexers.Auto, CodeLexers.Xaml, CodeLexers.Xml, CodeLexers.Json, CodeLexers.Yaml, CodeLexers.PlainText })
         {
            LanguageBox.Items.Add(name);
         }
         LanguageBox.SelectionChanged += OnLanguageChanged;
         Editor.TextChanged += OnEditorTextChanged;
         LanguageBox.SelectedItem = CodeLexers.Xaml;
      }
      private void OnLanguageChanged(object sender, SelectionChangedEventArgs e)
      {
         string language = (string)LanguageBox.SelectedItem;
         Preview.Language = language;
         Editor.Text = Samples[language];
      }
      private void OnEditorTextChanged(object sender, TextChangedEventArgs e)
      {
         Preview.Code = Editor.Text;
      }
   }
}