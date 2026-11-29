using UrbanUI.WPF.Themes;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace UrbanUI.WPF.Controls
{
   /// <summary>
   /// A scroll viewer with the thin UrbanUI scroll bars laid over its content. The thumb and track colors come from the
   /// <c>UrbanUI.Brush.ScrollBar.*</c> tokens unless <see cref="ScrollBrush"/> or <see cref="ScrollTrackBrush"/> is set.
   /// </summary>
   public class ScrollViewer : System.Windows.Controls.ScrollViewer, ITheme
   {
      private const string PartVerticalScrollBar = "PART_VerticalScrollBar";
      private const string PartHorizontalScrollBar = "PART_HorizontalScrollBar";

      #region Depedencies
      /// <summary>Identifies the <see cref="ScrollBrush"/> dependency property.</summary>
      public static readonly DependencyProperty ScrollBrushProperty =
          DependencyProperty.Register("ScrollBrush", typeof(Brush), typeof(ScrollViewer), new PropertyMetadata(null, OnScrollBrushChanged));

      /// <summary>Identifies the <see cref="ScrollTrackBrush"/> dependency property.</summary>
      public static readonly DependencyProperty ScrollTrackBrushProperty =
          DependencyProperty.Register("ScrollTrackBrush", typeof(Brush), typeof(ScrollViewer), new PropertyMetadata(null, OnScrollBrushChanged));
      #endregion Depedencies

      #region Dependency Properties
      /// <summary>Gets or sets the thumb color. Null (the default) uses <c>UrbanUI.Brush.ScrollBar.Thumb</c>.</summary>
      public Brush ScrollBrush
      {
         get { return (Brush)GetValue(ScrollBrushProperty); }
         set { SetValue(ScrollBrushProperty, value); }
      }

      /// <summary>Gets or sets the track color shown while a scroll bar is expanded. Null (the default) uses <c>UrbanUI.Brush.ScrollBar.Track</c>.</summary>
      public Brush ScrollTrackBrush
      {
         get { return (Brush)GetValue(ScrollTrackBrushProperty); }
         set { SetValue(ScrollTrackBrushProperty, value); }
      }
      #endregion Dependency Properties

      private Theme _theme;

      static ScrollViewer()
      {
         //DefaultStyleKeyProperty.OverrideMetadata(typeof(ScrollViewer), new FrameworkPropertyMetadata(typeof(ScrollViewer)));
      }

      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         if (_theme == null)
         {
            _theme = Defaults.getDefaultThemeSetups();
         }
         SetThemeUI(_theme);
         ApplyScrollBrushes();
      }

      /// <summary>Gets the legacy theme last given to this viewer.</summary>
      public Theme GetTheme()
      {
         return _theme;
      }

      /// <summary>
      /// Stores the legacy theme. The scroll bar colors no longer come from it: they follow the theme tokens, so they stay readable
      /// in every theme. Set <see cref="ScrollBrush"/> to use a color of your own.
      /// </summary>
      public void SetThemeUI(Theme theme, bool UpdateContentThemes = false)
      {
         _theme = theme;
      }

      private static void OnScrollBrushChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((ScrollViewer)d).ApplyScrollBrushes();
      }

      private void ApplyScrollBrushes()
      {
         ApplyScrollBrushes(GetTemplateChild(PartVerticalScrollBar) as ScrollBar);
         ApplyScrollBrushes(GetTemplateChild(PartHorizontalScrollBar) as ScrollBar);
      }

      private void ApplyScrollBrushes(ScrollBar bar)
      {
         if (bar == null)
         {
            return;
         }
         if (ScrollBrush != null)
         {
            bar.Foreground = ScrollBrush;
         }
         else
         {
            bar.ClearValue(ForegroundProperty);
         }
         if (ScrollTrackBrush != null)
         {
            bar.Background = ScrollTrackBrush;
         }
         else
         {
            bar.ClearValue(BackgroundProperty);
         }
      }
   }
}
