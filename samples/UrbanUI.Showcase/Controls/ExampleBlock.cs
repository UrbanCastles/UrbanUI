using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
namespace UrbanUI.Showcase.Controls
{
   /// <summary>A titled sample with a live preview, optional option controls and a copyable XAML snippet.</summary>
   [TemplatePart(Name = "PART_CopyButton", Type = typeof(ButtonBase))]
   [TemplatePart(Name = "PART_CodeText", Type = typeof(TextBlock))]
   public class ExampleBlock : ContentControl
   {
      private const string WrapperStart = "<Grid xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\" xmlns:urban=\"https://github.com/UrbanCastles/UrbanUI\">";
      private const string WrapperEnd = "</Grid>";
      private ButtonBase _copyButton;
      static ExampleBlock()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(ExampleBlock), new FrameworkPropertyMetadata(typeof(ExampleBlock)));
      }
      #region DP: Title
      /// <summary>Identifies the <see cref="Title"/> dependency property.</summary>
      public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(nameof(Title), typeof(string), typeof(ExampleBlock), new PropertyMetadata(string.Empty));
      /// <summary>Gets or sets the sample title.</summary>
      public string Title
      {
         get { return (string)GetValue(TitleProperty); }
         set { SetValue(TitleProperty, value); }
      }
      #endregion DP: Title
      #region DP: Description
      /// <summary>Identifies the <see cref="Description"/> dependency property.</summary>
      public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register(nameof(Description), typeof(string), typeof(ExampleBlock), new PropertyMetadata(string.Empty));
      /// <summary>Gets or sets the sample description.</summary>
      public string Description
      {
         get { return (string)GetValue(DescriptionProperty); }
         set { SetValue(DescriptionProperty, value); }
      }
      #endregion DP: Description
      #region DP: Options
      /// <summary>Identifies the <see cref="Options"/> dependency property.</summary>
      public static readonly DependencyProperty OptionsProperty = DependencyProperty.Register(nameof(Options), typeof(object), typeof(ExampleBlock), new PropertyMetadata(null));
      /// <summary>Gets or sets the content of the option panel next to the preview.</summary>
      public object Options
      {
         get { return GetValue(OptionsProperty); }
         set { SetValue(OptionsProperty, value); }
      }
      #endregion DP: Options
      #region DP: Xaml
      /// <summary>Identifies the <see cref="Xaml"/> dependency property.</summary>
      public static readonly DependencyProperty XamlProperty = DependencyProperty.Register(nameof(Xaml), typeof(string), typeof(ExampleBlock), new PropertyMetadata(string.Empty, OnXamlChanged));
      /// <summary>
      /// Gets or sets the XAML fragment of the sample. It uses the <c>urban:</c> prefix and has no event handlers.
      /// When <see cref="ContentControl.Content"/> is empty the preview is built from this fragment.
      /// </summary>
      public string Xaml
      {
         get { return (string)GetValue(XamlProperty); }
         set { SetValue(XamlProperty, value); }
      }
      private static void OnXamlChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((ExampleBlock)d).UpdateCodeText();
      }
      #endregion DP: Xaml
      #region DP: IsCodeVisible
      /// <summary>Identifies the <see cref="IsCodeVisible"/> dependency property.</summary>
      public static readonly DependencyProperty IsCodeVisibleProperty = DependencyProperty.Register(nameof(IsCodeVisible), typeof(bool), typeof(ExampleBlock), new PropertyMetadata(false));
      /// <summary>Gets or sets whether the XAML snippet is shown.</summary>
      public bool IsCodeVisible
      {
         get { return (bool)GetValue(IsCodeVisibleProperty); }
         set { SetValue(IsCodeVisibleProperty, value); }
      }
      #endregion DP: IsCodeVisible
      /// <summary>Wraps a snippet in a root element that declares the XAML namespaces.</summary>
      public static string Wrap(string fragment)
      {
         return WrapperStart + fragment + WrapperEnd;
      }
      /// <summary>Lays out a snippet for display. Snippets that already span several lines keep their lines; single-line snippets are indented by element depth.</summary>
      public static string Format(string text)
      {
         if (string.IsNullOrWhiteSpace(text))
         {
            return string.Empty;
         }
         if (text.IndexOf('\n') >= 0)
         {
            return Dedent(text);
         }
         var builder = new StringBuilder();
         int depth = 0;
         foreach (Match token in Regex.Matches(text.Trim(), @"<[^>]+>|[^<]+"))
         {
            string value = token.Value.Trim();
            if (value.Length == 0)
            {
               continue;
            }
            bool closing = value.StartsWith("</", StringComparison.Ordinal);
            bool opening = value.StartsWith("<", StringComparison.Ordinal) && !closing && !value.EndsWith("/>", StringComparison.Ordinal);
            if (closing)
            {
               depth = Math.Max(0, depth - 1);
            }
            builder.Append(new string(' ', depth * 4)).Append(value).Append('\n');
            if (opening)
            {
               depth++;
            }
         }
         return builder.ToString().TrimEnd('\n');
      }
      /// <summary>Removes the common leading indentation and surrounding blank lines of a snippet.</summary>
      public static string Dedent(string text)
      {
         if (string.IsNullOrWhiteSpace(text))
         {
            return string.Empty;
         }
         string[] lines = text.Replace("\r\n", "\n").Split('\n');
         int indent = int.MaxValue;
         foreach (string line in lines)
         {
            if (line.Trim().Length == 0)
            {
               continue;
            }
            int count = 0;
            while (count < line.Length && (line[count] == ' ' || line[count] == '\t'))
            {
               count++;
            }
            indent = Math.Min(indent, count);
         }
         var builder = new StringBuilder();
         foreach (string line in lines)
         {
            builder.Append(line.Length >= indent ? line.Substring(indent) : line.Trim()).Append('\n');
         }
         return builder.ToString().Trim('\n', ' ');
      }
      /// <inheritdoc />
      protected override void OnInitialized(EventArgs e)
      {
         base.OnInitialized(e);
         if (Content == null && !string.IsNullOrWhiteSpace(Xaml))
         {
            Content = BuildPreview(Xaml);
         }
      }
      private static UIElement BuildPreview(string fragment)
      {
         try
         {
            return (UIElement)XamlReader.Parse(Wrap(fragment));
         }
         catch (XamlParseException ex)
         {
            Trace.TraceError("UrbanUI.Showcase: a sample could not be parsed: " + ex.Message);
            return new TextBlock { Text = "This sample could not be loaded.", Opacity = 0.7 };
         }
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         if (_copyButton != null)
         {
            _copyButton.Click -= OnCopyClick;
         }
         base.OnApplyTemplate();
         _copyButton = GetTemplateChild("PART_CopyButton") as ButtonBase;
         if (_copyButton != null)
         {
            _copyButton.Click += OnCopyClick;
         }
         UpdateCodeText();
      }
      private void UpdateCodeText()
      {
         if (GetTemplateChild("PART_CodeText") is TextBlock text)
         {
            text.Text = Format(Xaml);
         }
      }
      private void OnCopyClick(object sender, RoutedEventArgs e)
      {
         string code = Format(Xaml);
         if (code.Length == 0)
         {
            return;
         }
         try
         {
            Clipboard.SetText(code);
         }
         catch (System.Runtime.InteropServices.ExternalException ex)
         {
            Trace.TraceWarning("UrbanUI.Showcase: the clipboard is busy: " + ex.Message);
         }
      }
   }
}

