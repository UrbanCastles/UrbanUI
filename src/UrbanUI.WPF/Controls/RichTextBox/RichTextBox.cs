using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using System.Xml;
using System.Xml.Linq;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Controls
{
   [TemplatePart(Name = "PART_ContentHost", Type = typeof(UrbanUI.WPF.Controls.ScrollViewer))]
   public partial class RichTextBox : System.Windows.Controls.RichTextBox
   {

      private UrbanUI.WPF.Controls.ScrollViewer _ContentHost;
      public RichTextBox()
      {
         //DefaultStyleKeyProperty.OverrideMetadata(typeof(RichTextBox), new FrameworkPropertyMetadata(typeof(RichTextBox)));
      }

      #region Apply Template
      public override void OnApplyTemplate()
      {
         _ContentHost = GetTemplateChild("PART_ContentHost") as UrbanUI.WPF.Controls.ScrollViewer;

         base.OnApplyTemplate();
      }
      #endregion Apply Template

      #region Depedencies
      public static readonly DependencyProperty ScrollBrushProperty =
          DependencyProperty.Register("ScrollBrush", typeof(Brush), typeof(RichTextBox), new PropertyMetadata(null));

      public static readonly DependencyProperty ScrollTrackBrushProperty =
          DependencyProperty.Register("ScrollTrackBrush", typeof(Brush), typeof(RichTextBox), new PropertyMetadata(null));

      public static readonly DependencyProperty TextSelectionEnabledProperty =
         DependencyProperty.Register("TextSelectionEnabled", typeof(bool), typeof(RichTextBox), new PropertyMetadata(false));
      #endregion Depedencies

      #region Dependency Properties
      public Brush ScrollBrush
      {
         get => (Brush)GetValue(ScrollBrushProperty);
         set => SetValue(ScrollBrushProperty, value);
      }
      public Brush ScrollTrackBrush
      {
         get => (Brush)GetValue(ScrollTrackBrushProperty);
         set => SetValue(ScrollTrackBrushProperty, value);
      }
      public bool TextSelectionEnabled
      {
         get => (bool)GetValue(TextSelectionEnabledProperty);
         set => SetValue(TextSelectionEnabledProperty, value);
      }
      #endregion Dependency Properties


      //public void HighlightXml()
      //{
      //   string richText = new TextRange(this.Document.ContentStart, this.Document.ContentEnd).Text;
      //   XDocument xmlDocument = XDocument.Parse(richText);

      //}
   }
}
