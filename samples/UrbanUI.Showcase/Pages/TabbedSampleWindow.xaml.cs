using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using UrbanUI.Showcase.Infrastructure;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Themes;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>A browser-like window with its tabs in the title bar. Opened from the Window Styles page.</summary>
   public partial class TabbedSampleWindow : UrbanWindow
   {
      private int _created;

      /// <summary>Creates the window with three tabs.</summary>
      public TabbedSampleWindow()
      {
         InitializeComponent();
         Model = new TabbedSampleModel();
         Model.Tabs.Add(new DemoTab("Start", UrbanIcons.Home));
         Model.Tabs.Add(new DemoTab("Docs", UrbanIcons.Document));
         Model.Tabs.Add(new DemoTab("Downloads", UrbanIcons.Grid));
         Model.PropertyChanged += OnModelChanged;
         Model.Selected = Model.Tabs[0];
         DataContext = Model;
         Tabs.AddTabButtonClick += OnAddTab;
         Tabs.TabCloseRequested += OnCloseTab;
         Tabs.TabReorderRequested += OnReorderTab;
      }

      /// <summary>Gets the tabs and the selection.</summary>
      public TabbedSampleModel Model { get; }

      private void OnModelChanged(object sender, PropertyChangedEventArgs e)
      {
         if (e.PropertyName == nameof(TabbedSampleModel.Selected))
         {
            Title = Model.Selected?.Title ?? "Tabs";
         }
      }

      private void OnAddTab(object sender, RoutedEventArgs e)
      {
         _created++;
         var tab = new DemoTab("New tab " + _created, UrbanIcons.Document);
         Model.Tabs.Add(tab);
         Model.Selected = tab;
      }

      private void OnCloseTab(object sender, TabViewTabCloseRequestedEventArgs e)
      {
         if (!(e.Item is DemoTab tab))
         {
            return;
         }
         int index = Model.Tabs.IndexOf(tab);
         Model.Tabs.Remove(tab);
         if (Model.Tabs.Count == 0)
         {
            // Like a browser, closing the last tab closes the window.
            Close();
            return;
         }
         if (ReferenceEquals(Model.Selected, tab) || Model.Selected == null)
         {
            Model.Selected = Model.Tabs[System.Math.Min(index, Model.Tabs.Count - 1)];
         }
      }

      private void OnReorderTab(object sender, TabViewTabReorderRequestedEventArgs e)
      {
         // The tabs are bound, so the model moves the dragged tab; the selection stays on the same tab.
         Model.Tabs.Move(e.OldIndex, e.NewIndex);
      }
   }

   /// <summary>The tabs of <see cref="TabbedSampleWindow"/>.</summary>
   public sealed class TabbedSampleModel : ObservableObject
   {
      private DemoTab _selected;

      /// <summary>Gets the open tabs.</summary>
      public ObservableCollection<DemoTab> Tabs { get; } = new ObservableCollection<DemoTab>();

      /// <summary>Gets or sets the selected tab.</summary>
      public DemoTab Selected
      {
         get => _selected;
         set => SetProperty(ref _selected, value);
      }
   }

   /// <summary>One demo tab.</summary>
   public sealed class DemoTab
   {
      internal DemoTab(string title, Geometry icon)
      {
         Title = title;
         Icon = icon;
         Address = "urbanui://" + title.ToLowerInvariant().Replace(' ', '-');
      }

      /// <summary>Gets the tab title.</summary>
      public string Title { get; }

      /// <summary>Gets the tab icon.</summary>
      public Geometry Icon { get; }

      /// <summary>Gets the address shown on the page.</summary>
      public string Address { get; }
   }
}
