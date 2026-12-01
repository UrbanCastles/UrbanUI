using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Code;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Themes;
using UrbanUI.WPF.Tools;
// The C# blocks of the docs, copied as they are into regions named "doc: <file> #<n>". DocSnippetTests checks that each
// block matches its region, so a doc example that stops compiling breaks the build. The code around the regions only
// supplies what an example takes for granted, such as a named element or a helper method. Nothing here runs.
namespace UrbanUI.WPF.Tests.Docs.Snippets
{
   /// <summary>A minimal command for the examples. Any ICommand implementation works the same way.</summary>
   internal sealed class RelayCommand : ICommand
   {
      private readonly Action<object> _execute;
      internal RelayCommand(Action<object> execute)
      {
         _execute = execute;
      }
      public event EventHandler CanExecuteChanged
      {
         add { }
         remove { }
      }
      public bool CanExecute(object parameter) => true;
      public void Execute(object parameter) => _execute(parameter);
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.Readme
{
   internal static class ReadmeSnippets
   {
      private static void ApplyThemes()
      {
         #region doc: README.md #1
         ThemeManager.ApplyTheme(UrbanThemeMode.Light);
         ThemeManager.ApplyTheme(UrbanThemeMode.Dark, Colors.DeepSkyBlue);
         ThemeManager.SetAccent(Colors.OrangeRed);
         ThemeManager.ApplyTheme(UrbanThemeMode.System);
         #endregion
      }
      private static void TraceToConsole()
      {
         #region doc: README.md #2
         UrbanDiagnostics.Source.Switch.Level = SourceLevels.Verbose;
         UrbanDiagnostics.Source.Listeners.Add(new ConsoleTraceListener());
         #endregion
      }
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.GettingStarted
{
   #region doc: docs/getting-started.md #1
   public partial class MainWindow : UrbanWindow
   {
       public MainWindow()
       {
           InitializeComponent();
       }
   }
   #endregion
   partial class MainWindow
   {
      private void InitializeComponent()
      {
      }
   }
   internal sealed class GettingStartedHost
   {
      #region doc: docs/getting-started.md #2
      private void OnDarkModeToggled(bool dark)
      {
          ThemeManager.ApplyTheme(dark ? UrbanThemeMode.Dark : UrbanThemeMode.Light);
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.Glass
{
   internal static class GlassSnippets
   {
      private static void SetTint(UrbanWindow window)
      {
         #region doc: docs/glass.md #1
         window.Backdrop = WindowBackdropType.AcrylicBlur;
         window.BackdropTint = new SolidColorBrush(Color.FromRgb(0x0B, 0x1A, 0x2E));
         window.BackdropTintOpacity = double.NaN; // back to 0.5 for AcrylicBlur
         #endregion
      }
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.Migration
{
   internal sealed class MigrationHost
   {
      #region doc: docs/migration-0.8.md #1
      private void ApplyLegacy(Theme theme)
      {
          ThemeChanger.ChangeThemeOfPages(theme);
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.Theming
{
   #region doc: docs/theming.md #4
   public static class BrandTheme
   {
       private static ResourceDictionary _current;

       public static void Attach()
       {
           ThemeManager.ThemeChanged += (sender, e) => Apply(e.ActualMode);
           Apply(ThemeManager.ActualMode);
       }

       private static void Apply(UrbanThemeMode mode)
       {
           Collection<ResourceDictionary> merged = Application.Current.Resources.MergedDictionaries;
           if (_current != null)
           {
               merged.Remove(_current);
           }
           _current = mode == UrbanThemeMode.HighContrast ? new ResourceDictionary() : new ResourceDictionary
           {
               Source = new Uri("pack://application:,,,/Contoso;component/Themes/Brand." + mode + ".xaml", UriKind.Absolute)
           };
           merged.Add(_current);
       }
   }
   #endregion
   internal sealed class ThemingHost
   {
      private static void ApplyThemes()
      {
         #region doc: docs/theming.md #1
         ThemeManager.ApplyTheme(UrbanThemeMode.Light);
         ThemeManager.ApplyTheme(UrbanThemeMode.Dark, Colors.DeepSkyBlue);
         ThemeManager.SetAccent(Colors.OrangeRed);
         ThemeManager.ApplyTheme(UrbanThemeMode.System);
         #endregion
      }
      #region doc: docs/theming.md #2
      private void WatchTheme()
      {
          ThemeManager.ThemeChanged += (sender, e) => Trace.WriteLine("Theme: " + e.ActualMode + ", accent " + e.Accent);
      }
      #endregion
      #region doc: docs/theming.md #3
      private void MarkAsWarning(Border border)
      {
          border.SetResourceReference(Border.BackgroundProperty, UrbanResourceKeys.StatusWarningBackgroundBrush);
      }
      #endregion
      #region doc: docs/theming.md #5
      private void ApplyThemeFromFile(string path)
      {
          if (ThemeDefinition.TryLoad(path, out ThemeDefinition definition, out string error))
          {
              ThemeManager.RegisterTheme(definition);
              ThemeManager.ApplyTheme(definition);
          }
          else
          {
              Trace.WriteLine("Theme file rejected: " + error);
          }
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.UrbanWindowGuide
{
   internal sealed class UrbanWindowGuideHost
   {
      private readonly TextBlock StatusText = new TextBlock();
      #region doc: docs/urbanwindow.md #1
      private void OnSourceInitialized(object sender, EventArgs e)
      {
          var window = (UrbanWindow)sender;
          StatusText.Text = window.IsBackdropActive ? window.ActualBackdrop + " is showing" : "Solid background";
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.AutoSuggestBoxDocs
{
   #region doc: src/UrbanUI.WPF/Controls/AutoSuggestBox/README.md #1
   public sealed class CitySearchViewModel : INotifyPropertyChanged
   {
       private static readonly City[] AllCities = { new City("Manila"), new City("Madrid"), new City("Montreal") };
       private string _cityQuery = string.Empty;

       public ObservableCollection<City> CitySuggestions { get; } = new ObservableCollection<City>();

       public string CityQuery
       {
           get => _cityQuery;
           set
           {
               _cityQuery = value ?? string.Empty;
               CitySuggestions.Clear();
               foreach (City city in AllCities.Where(c => c.Name.StartsWith(_cityQuery, StringComparison.OrdinalIgnoreCase)))
               {
                   CitySuggestions.Add(city);
               }
               PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CityQuery)));
           }
       }

       public event PropertyChangedEventHandler PropertyChanged;
   }

   public sealed class City
   {
       public City(string name)
       {
           Name = name;
       }

       public string Name { get; }
   }
   #endregion
   internal sealed class AutoSuggestBoxHost
   {
      private readonly AutoSuggestBox Search = new AutoSuggestBox();
      private static IEnumerable<string> FindTopics(string text) => new[] { text };
      private static void OpenTopic(object topic) { }
      #region doc: src/UrbanUI.WPF/Controls/AutoSuggestBox/README.md #2
      private void OnSearchTextChanged(object sender, AutoSuggestBoxTextChangedEventArgs e)
      {
          if (e.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
          {
              Search.ItemsSource = FindTopics(Search.Text);
          }
      }

      private void OnSearchSubmitted(object sender, AutoSuggestBoxQuerySubmittedEventArgs e)
      {
          OpenTopic(e.ChosenSuggestion ?? e.QueryText);
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.BreadcrumbBarDocs
{
   internal sealed class Folder
   {
      public string Name { get; set; }
   }
   internal sealed class BreadcrumbBarHost
   {
      private readonly BreadcrumbBar Path = new BreadcrumbBar { ItemsSource = new ObservableCollection<Folder>() };
      #region doc: src/UrbanUI.WPF/Controls/BreadcrumbBar/README.md #1
      private void OnPathItemClicked(object sender, BreadcrumbBarItemClickedEventArgs e)
      {
          var folders = (ObservableCollection<Folder>)Path.ItemsSource;
          while (folders.Count > e.Index + 1)
          {
              folders.RemoveAt(folders.Count - 1);
          }
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.CardDocs
{
   internal sealed class CardHost
   {
      private static void OpenReport(object report) { }
      #region doc: src/UrbanUI.WPF/Controls/Card/README.md #1
      private void OnCardClick(object sender, RoutedEventArgs e)
      {
          var card = (Card)e.OriginalSource;
          OpenReport(card.DataContext);
      }
      #endregion
   }
}
// The CollapsibleStackPane snippet documents the deprecated control until it is removed in 1.0.
#pragma warning disable CS0618
namespace UrbanUI.WPF.Tests.Docs.Snippets.CollapsibleStackPaneDocs
{
   internal sealed class CollapsibleStackPaneHost
   {
      private readonly CollapsibleStackPane ReportsPane = new CollapsibleStackPane();
      #region doc: src/UrbanUI.WPF/Controls/CollapsibleStackPane/README.md #1
      private void ApplyTheme(Theme theme)
      {
          ReportsPane.SetThemeUI(theme, true);
      }
      #endregion
   }
}
#pragma warning restore CS0618
namespace UrbanUI.WPF.Tests.Docs.Snippets.ExpanderDocs
{
   internal sealed class ExpanderHost
   {
      #region doc: src/UrbanUI.WPF/Controls/Expander/README.md #1
      private void Customize(UrbanUI.WPF.Controls.Expander expander)
      {
          expander.HeaderBackground = Brushes.SteelBlue;
          expander.ArrowPosition = ExpanderArrowPosition.Left;
          expander.AnimationDuration = new Duration(TimeSpan.FromMilliseconds(300));
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.CommandPaletteDocs
{
   #region doc: src/UrbanUI.WPF/Controls/CommandPalette/README.md #1
   public sealed class PaletteViewModel
   {
       public PaletteViewModel()
       {
           Commands = new List<CommandPaletteItem>
           {
               new CommandPaletteItem { Title = "Open settings", Category = "Page", Icon = UrbanIcons.Settings, Shortcut = "Ctrl+,", Command = new RelayCommand(_ => OpenSettings()) },
               new CommandPaletteItem { Title = "Switch theme", Category = "Command", Keywords = "dark light mode", Icon = UrbanIcons.Moon, Command = new RelayCommand(_ => ToggleTheme()) },
               new CommandPaletteItem { Title = "New document", Subtitle = "Start from an empty page", Icon = UrbanIcons.Document, Shortcut = "Ctrl+N", Command = NewDocumentCommand }
           };
       }

       public IList<CommandPaletteItem> Commands { get; }

       public bool IsPaletteOpen { get; set; }

       public ICommand NewDocumentCommand { get; } = new RelayCommand(_ => { });

       private void OpenSettings()
       {
       }

       private void ToggleTheme()
       {
       }
   }
   #endregion
   internal sealed class CommandPaletteHost : System.Windows.Window
   {
      private readonly CommandPalette Palette = new CommandPalette();
      private static void Navigate(string page) { }
      private void AddShortcut()
      {
         #region doc: src/UrbanUI.WPF/Controls/CommandPalette/README.md #2
         InputBindings.Add(new KeyBinding(new RelayCommand(_ => Palette.IsOpen = !Palette.IsOpen), Key.K, ModifierKeys.Control));
         #endregion
      }
      #region doc: src/UrbanUI.WPF/Controls/CommandPalette/README.md #3
      private void OnPaletteItemInvoked(object sender, CommandPaletteItemInvokedEventArgs e)
      {
          Navigate(e.Item.Tag as string);
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.ContentDialogDocs
{
   internal sealed class ContentDialogHostWindow : System.Windows.Window
   {
      private readonly ContentDialog RenameDialog = new ContentDialog();
      private static void DeleteFile() { }
      private static bool NameIsTaken(object content) => content == null;
      #region doc: src/UrbanUI.WPF/Controls/ContentDialog/README.md #1
      private async void OnDeleteClick(object sender, RoutedEventArgs e)
      {
          var dialog = new ContentDialog
          {
              Title = "Delete this file?",
              Content = "This action cannot be undone.",
              PrimaryButtonText = "Delete",
              CloseButtonText = "Cancel",
              DefaultButton = ContentDialogButton.Primary
          };
          ContentDialogResult result = await dialog.ShowAsync(this);
          if (result == ContentDialogResult.Primary)
          {
              DeleteFile();
          }
      }
      #endregion
      #region doc: src/UrbanUI.WPF/Controls/ContentDialog/README.md #2
      private void OnRenamePrimaryClick(object sender, ContentDialogButtonClickEventArgs e)
      {
          if (NameIsTaken(RenameDialog.Content))
          {
              e.Cancel = true;
          }
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.ContentPresenterDocs
{
   internal sealed class ContentPresenterHost
   {
      #region doc: src/UrbanUI.WPF/Controls/ContentPresenter/README.md #1
      private void OnPresenterContentChanged(object sender, DependencyPropertyChangedEventArgs e)
      {
          var presenter = (UIElement)sender;
          presenter.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(200)));
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.InfoBarDocs
{
   internal sealed class InfoBarHost
   {
      private bool UploadIsRunning => false;
      #region doc: src/UrbanUI.WPF/Controls/InfoBar/README.md #1
      private void OnBarClosing(object sender, InfoBarClosingEventArgs e)
      {
          if (e.Reason == InfoBarCloseReason.CloseButton && UploadIsRunning)
          {
              e.Cancel = true;
          }
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.JumbotronDocs
{
   internal sealed class JumbotronHost
   {
      private static void NavigateTo(string page) { }
      #region doc: src/UrbanUI.WPF/Controls/Jumbotron/README.md #1
      private void OnJumbotronClick(object sender, RoutedEventArgs e)
      {
          NavigateTo("dashboard");
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.LiquidGlassDocs
{
   internal sealed class LiquidGlassHost
   {
      private readonly TranslateTransform LensTransform = new TranslateTransform();
      private readonly LiquidGlass Lens = new LiquidGlass();
      #region doc: src/UrbanUI.WPF/Controls/LiquidGlass/README.md #1
      private void OnLensDragDelta(object sender, DragDeltaEventArgs e)
      {
          LensTransform.X += e.HorizontalChange;
          LensTransform.Y += e.VerticalChange;
          Lens.RefreshBackdrop();
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.MenuDocs
{
   internal sealed class MenuHost
   {
      private static void ShowPage(string page) { }
      #region doc: src/UrbanUI.WPF/Controls/Menu/README.md #1
      private void OnSideBarSelected(object sender, RoutedEventArgs e)
      {
          var item = (SideBarMenuItem)e.OriginalSource;
          ShowPage(item.Text);
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.NavigationViewDocs
{
   #region doc: src/UrbanUI.WPF/Controls/NavigationView/README.md #1
   public sealed class ShellViewModel : INotifyPropertyChanged
   {
       private PageInfo _currentPage;

       public ObservableCollection<PageInfo> Pages { get; } = new ObservableCollection<PageInfo>
       {
           new PageInfo("Home"),
           new PageInfo("Reports")
       };

       public ObservableCollection<PageInfo> FooterPages { get; } = new ObservableCollection<PageInfo> { new PageInfo("Settings") };

       public PageInfo CurrentPage
       {
           get => _currentPage;
           set
           {
               _currentPage = value;
               PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentPage)));
           }
       }

       public event PropertyChangedEventHandler PropertyChanged;
   }

   public sealed class PageInfo
   {
       public PageInfo(string title)
       {
           Title = title;
       }

       public string Title { get; }

       public object View { get; set; }
   }
   #endregion
   internal sealed class NavigationViewHost
   {
      private static void SignOut() { }
      #region doc: src/UrbanUI.WPF/Controls/NavigationView/README.md #2
      private void OnItemInvoked(object sender, NavigationViewItemInvokedEventArgs e)
      {
          if ((e.InvokedItemContainer?.Tag as string) == "sign-out")
          {
              SignOut();
          }
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.NumberBoxDocs
{
   internal sealed class NumberBoxHost
   {
      private readonly TextBlock TotalText = new TextBlock();
      private const double UnitPrice = 2.5;
      #region doc: src/UrbanUI.WPF/Controls/NumberBox/README.md #1
      private void OnQuantityChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
      {
          TotalText.Text = double.IsNaN(e.NewValue) ? "-" : (e.NewValue * UnitPrice).ToString("C");
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.RichTextBoxDocs
{
   internal sealed class RichTextBoxHost
   {
      private readonly UrbanUI.WPF.Controls.RichTextBox LogBox = new UrbanUI.WPF.Controls.RichTextBox();
      #region doc: src/UrbanUI.WPF/Controls/RichTextBox/README.md #1
      private void ShowLog(string text)
      {
          LogBox.Document = new FlowDocument(new Paragraph(new Run(text)));
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.SettingsDocs
{
   internal static class SettingsSnippets
   {
      private static void ApplyLight()
      {
         #region doc: src/UrbanUI.WPF/Controls/Settings/README.md #1
         ThemeManager.ApplyTheme(UrbanThemeMode.Light, Color.FromRgb(0x00, 0x67, 0xC0));
         #endregion
      }
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.SlidingGridDocs
{
   internal sealed class SlidingGridHost
   {
      private readonly SlideUpGrid PageHost = new SlideUpGrid();
      #region doc: src/UrbanUI.WPF/Controls/SlidingGrid/README.md #1
      private void ShowPage(UserControl page)
      {
          PageHost.Content = page;
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.SnackbarDocs
{
   internal sealed class SnackbarHostSnippets
   {
      private readonly SnackbarHost Snacks = new SnackbarHost();
      private readonly ICommand UndoDeleteCommand = new RelayCommand(_ => { });
      private static void DeleteForGood(string fileName) { }
      #region doc: src/UrbanUI.WPF/Controls/Snackbar/README.md #1
      private void OnSaved()
      {
          Snacks.Show("Saved", "All changes were stored.", InfoBarSeverity.Success);
      }
      #endregion
      #region doc: src/UrbanUI.WPF/Controls/Snackbar/README.md #2
      private void OnDeleted(string fileName)
      {
          var snackbar = new Snackbar
          {
              Title = "Deleted",
              Message = fileName,
              ActionContent = "Undo",
              ActionCommand = UndoDeleteCommand,
              ActionCommandParameter = fileName,
              Duration = TimeSpan.FromSeconds(8)
          };
          snackbar.Closed += (s, e) =>
          {
              if (e.Reason == SnackbarCloseReason.Timeout)
              {
                  DeleteForGood(fileName);
              }
          };
          Snacks.Show(snackbar);
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.TabViewDocs
{
   #region doc: src/UrbanUI.WPF/Controls/TabView/README.md #1
   public sealed class EditorViewModel
   {
       public EditorViewModel()
       {
           NewDocumentCommand = new RelayCommand(_ => Documents.Add(new EditorDocument { Title = "Untitled " + (Documents.Count + 1) }));
       }

       public ObservableCollection<EditorDocument> Documents { get; } = new ObservableCollection<EditorDocument>();

       public EditorDocument ActiveDocument { get; set; }

       public ICommand NewDocumentCommand { get; }
   }

   public sealed class EditorDocument
   {
       public string Title { get; set; }

       public string Text { get; set; }

       public bool IsDirty { get; set; }
   }
   #endregion
   internal sealed class TabViewHost
   {
      private readonly EditorViewModel Editor = new EditorViewModel();
      #region doc: src/UrbanUI.WPF/Controls/TabView/README.md #2
      private void OnTabCloseRequested(object sender, TabViewTabCloseRequestedEventArgs e)
      {
          var document = (EditorDocument)e.Item;
          if (document.IsDirty)
          {
              e.Cancel = true;
              return;
          }
          Editor.Documents.Remove(document);
      }
      #endregion
      #region doc: src/UrbanUI.WPF/Controls/TabView/README.md #3
      private void OnTabReorderRequested(object sender, TabViewTabReorderRequestedEventArgs e)
      {
          Editor.Documents.Move(e.OldIndex, e.NewIndex);
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.TextFieldDocs
{
   #region doc: src/UrbanUI.WPF/Controls/TextField/README.md #1
   public sealed class SignUpViewModel : INotifyPropertyChanged
   {
       private string _userName = string.Empty;

       public string UserName
       {
           get => _userName;
           set
           {
               _userName = value ?? string.Empty;
               UserNameError = _userName.Length < 3 ? "Use at least 3 characters." : null;
               PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(UserName)));
               PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(UserNameError)));
           }
       }

       public string UserNameError { get; private set; }

       public event PropertyChangedEventHandler PropertyChanged;
   }
   #endregion
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.WindowDocs
{
   #region doc: src/UrbanUI.WPF/Controls/Window/README.md #1
   public partial class MainWindow : UrbanWindow
   {
       public MainWindow()
       {
           InitializeComponent();
       }
   }
   #endregion
   partial class MainWindow
   {
      private void InitializeComponent()
      {
      }
   }
   internal sealed class WindowHost : UrbanWindow
   {
      #region doc: src/UrbanUI.WPF/Controls/Window/README.md #2
      private void UseGlass(bool on)
      {
          Backdrop = on ? WindowBackdropType.AcrylicBlur : WindowBackdropType.None;
          BackdropTintOpacity = double.NaN;
      }
      #endregion
   }
}
namespace UrbanUI.WPF.Tests.Docs.Snippets.CodeBlockReadme
{
   #region doc: src/UrbanUI.WPF/Controls/CodeBlock/README.md #1
   public sealed class IniLexer : ICodeLexer
   {
       public void Tokenize(string text, CodeSpanWriter output)
       {
           int position = 0;
           foreach (string line in text.Split('\n'))
           {
               CodeTokenKind kind = line.StartsWith(";") ? CodeTokenKind.Comment : line.StartsWith("[") ? CodeTokenKind.Keyword : CodeTokenKind.Plain;
               output.Add(kind, position, line.Length);
               position += line.Length + 1;
           }
       }
   }
   #endregion
   internal static class CodeBlockSnippets
   {
      private static void Register()
      {
         #region doc: src/UrbanUI.WPF/Controls/CodeBlock/README.md #2
         CodeLexers.Register("Ini", new IniLexer(), "cfg");
         #endregion
      }
      private static void Recolor(CodeBlock codeBlock)
      {
         #region doc: src/UrbanUI.WPF/Controls/CodeBlock/README.md #3
         codeBlock.ColorScheme = new CodeColorScheme
         {
             Element = new SolidColorBrush(Colors.Orange),
             Comment = Brushes.Gray
         };
         #endregion
      }
   }
}