using System.Windows;
using System.Windows.Controls;
using UrbanUI.WPF.Controls;
namespace UrbanUI.Showcase.Controls
{
   /// <summary>The header of a page: breadcrumb, title and description.</summary>
   [TemplatePart(Name = "PART_Breadcrumb", Type = typeof(BreadcrumbBar))]
   public class PageHeader : Control
   {
      static PageHeader()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(PageHeader), new FrameworkPropertyMetadata(typeof(PageHeader)));
      }
      #region DP: Title
      /// <summary>Identifies the <see cref="Title"/> dependency property.</summary>
      public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(nameof(Title), typeof(string), typeof(PageHeader), new PropertyMetadata(string.Empty, OnCrumbChanged));
      /// <summary>Gets or sets the page title.</summary>
      public string Title
      {
         get { return (string)GetValue(TitleProperty); }
         set { SetValue(TitleProperty, value); }
      }
      #endregion DP: Title
      #region DP: Category
      /// <summary>Identifies the <see cref="Category"/> dependency property.</summary>
      public static readonly DependencyProperty CategoryProperty = DependencyProperty.Register(nameof(Category), typeof(string), typeof(PageHeader), new PropertyMetadata(string.Empty, OnCrumbChanged));
      /// <summary>Gets or sets the category shown in the breadcrumb.</summary>
      public string Category
      {
         get { return (string)GetValue(CategoryProperty); }
         set { SetValue(CategoryProperty, value); }
      }
      #endregion DP: Category
      #region DP: Description
      /// <summary>Identifies the <see cref="Description"/> dependency property.</summary>
      public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register(nameof(Description), typeof(string), typeof(PageHeader), new PropertyMetadata(string.Empty));
      /// <summary>Gets or sets the page description.</summary>
      public string Description
      {
         get { return (string)GetValue(DescriptionProperty); }
         set { SetValue(DescriptionProperty, value); }
      }
      #endregion DP: Description
      private static void OnCrumbChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((PageHeader)d).UpdateBreadcrumb();
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         UpdateBreadcrumb();
      }
      private void UpdateBreadcrumb()
      {
         if (GetTemplateChild("PART_Breadcrumb") is BreadcrumbBar bar)
         {
            bar.ItemsSource = new[] { "UrbanUI", Category, Title };
         }
      }
   }
}
