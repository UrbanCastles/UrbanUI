using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using UrbanUI.WPF.Controls.Code;
using UrbanUI.WPF.Diagnostics;

namespace UrbanUI.WPF.Controls
{
   /// <summary>The place a code block puts text when the user copies. Tests replace it, so they never touch the real clipboard.</summary>
   internal interface ICodeClipboard
   {
      void SetText(string text);
   }

   internal sealed class SystemCodeClipboard : ICodeClipboard
   {
      public void SetText(string text)
      {
         try
         {
            Clipboard.SetText(text);
         }
         catch (ExternalException ex)
         {
            UrbanDiagnostics.Source.TraceEvent(TraceEventType.Warning, 0, "The clipboard is busy and the code was not copied: {0}", ex.Message);
         }
      }
   }

   /// <summary>
   /// A read-only, selectable code view with syntax highlighting, optional line numbers, line wrapping and a copy button.
   /// The code is tokenized once per change by the lexer of <see cref="Language"/>; colors come from the
   /// <c>UrbanUI.Brush.Code.*</c> theme tokens and follow theme changes without tokenizing again.
   /// </summary>
   [TemplatePart(Name = "PART_Surface", Type = typeof(FrameworkElement))]
   [TemplatePart(Name = "PART_Scroll", Type = typeof(System.Windows.Controls.ScrollViewer))]
   [TemplatePart(Name = "PART_CopyButton", Type = typeof(System.Windows.Controls.Primitives.ButtonBase))]
   public class CodeBlock : Control
   {
      /// <summary>The length of code above which highlighting runs on a background thread.</summary>
      internal const int BackgroundThreshold = 50000;
      private static readonly TimeSpan DebounceDelay = TimeSpan.FromMilliseconds(120);
      private static readonly TimeSpan CopiedDuration = TimeSpan.FromMilliseconds(1500);
      private CodeDocument _document;
      private CodeSurface _surface;
      private DispatcherTimer _copiedTimer;
      private DispatcherTimer _debounceTimer;
      private CancellationTokenSource _cancel;
      private TaskCompletionSource<bool> _pending;
      private Action _startBackground;
      private int _version;

      static CodeBlock()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(CodeBlock), new FrameworkPropertyMetadata(typeof(CodeBlock)));
         CommandManager.RegisterClassCommandBinding(typeof(CodeBlock), new CommandBinding(CopyCommand, OnCopyExecuted, OnCopyCanExecute));
      }

      /// <summary>Creates an empty code block.</summary>
      public CodeBlock()
      {
         Unloaded += OnUnloaded;
      }

      internal static ICodeClipboard ClipboardService { get; set; } = new SystemCodeClipboard();

      /// <summary>Gets the command that copies <see cref="Code"/> to the clipboard. The copy button runs it.</summary>
      public static readonly RoutedCommand CopyCommand = new RoutedCommand("CopyCode", typeof(CodeBlock));

      #region DP: Code
      /// <summary>Identifies the <see cref="Code"/> dependency property.</summary>
      public static readonly DependencyProperty CodeProperty = DependencyProperty.Register(nameof(Code), typeof(string), typeof(CodeBlock),
         new FrameworkPropertyMetadata(string.Empty, OnDocumentInputChanged));

      /// <summary>Gets or sets the code to show.</summary>
      public string Code
      {
         get { return (string)GetValue(CodeProperty); }
         set { SetValue(CodeProperty, value); }
      }
      #endregion DP: Code

      #region DP: Language
      /// <summary>Identifies the <see cref="Language"/> dependency property.</summary>
      public new static readonly DependencyProperty LanguageProperty = DependencyProperty.Register(nameof(Language), typeof(string), typeof(CodeBlock),
         new FrameworkPropertyMetadata(CodeLexers.Auto, OnDocumentInputChanged));

      /// <summary>
      /// Gets or sets the language name looked up in <see cref="CodeLexers"/>: <c>Auto</c>, <c>PlainText</c>, <c>Xaml</c>, <c>Xml</c>,
      /// <c>Json</c>, <c>Yaml</c> or a name you registered. Unknown names show as plain text.
      /// </summary>
      public new string Language
      {
         get { return (string)GetValue(LanguageProperty); }
         set { SetValue(LanguageProperty, value); }
      }
      #endregion DP: Language

      #region DP: Lexer
      /// <summary>Identifies the <see cref="Lexer"/> dependency property.</summary>
      public static readonly DependencyProperty LexerProperty = DependencyProperty.Register(nameof(Lexer), typeof(ICodeLexer), typeof(CodeBlock),
         new FrameworkPropertyMetadata(null, OnDocumentInputChanged));

      /// <summary>Gets or sets a lexer for this block only. It wins over <see cref="Language"/>.</summary>
      public ICodeLexer Lexer
      {
         get { return (ICodeLexer)GetValue(LexerProperty); }
         set { SetValue(LexerProperty, value); }
      }
      #endregion DP: Lexer

      private static readonly DependencyPropertyKey ResolvedLanguagePropertyKey = DependencyProperty.RegisterReadOnly(nameof(ResolvedLanguage), typeof(string),
         typeof(CodeBlock), new FrameworkPropertyMetadata(CodeLexers.PlainText));

      /// <summary>Identifies the <see cref="ResolvedLanguage"/> dependency property.</summary>
      public static readonly DependencyProperty ResolvedLanguageProperty = ResolvedLanguagePropertyKey.DependencyProperty;

      /// <summary>Gets the name of the language in use: the detected one for <c>Auto</c>, <c>PlainText</c> for an unknown name, or empty with a custom <see cref="Lexer"/>.</summary>
      public string ResolvedLanguage
      {
         get { return (string)GetValue(ResolvedLanguageProperty); }
         private set { SetValue(ResolvedLanguagePropertyKey, value); }
      }

      #region DP: MaxHighlightLength
      /// <summary>Identifies the <see cref="MaxHighlightLength"/> dependency property.</summary>
      public static readonly DependencyProperty MaxHighlightLengthProperty = DependencyProperty.Register(nameof(MaxHighlightLength), typeof(int), typeof(CodeBlock),
         new FrameworkPropertyMetadata(1000000, OnDocumentInputChanged));

      /// <summary>Gets or sets how many characters are highlighted. Text past it shows as plain text and still scrolls and selects. Zero or less means no limit.</summary>
      public int MaxHighlightLength
      {
         get { return (int)GetValue(MaxHighlightLengthProperty); }
         set { SetValue(MaxHighlightLengthProperty, value); }
      }
      #endregion DP: MaxHighlightLength

      #region DP: ShowLineNumbers
      /// <summary>Identifies the <see cref="ShowLineNumbers"/> dependency property.</summary>
      public static readonly DependencyProperty ShowLineNumbersProperty = DependencyProperty.Register(nameof(ShowLineNumbers), typeof(bool), typeof(CodeBlock),
         new FrameworkPropertyMetadata(false, OnViewChanged));

      /// <summary>Gets or sets whether line numbers are shown. They are not part of the copied text.</summary>
      public bool ShowLineNumbers
      {
         get { return (bool)GetValue(ShowLineNumbersProperty); }
         set { SetValue(ShowLineNumbersProperty, value); }
      }
      #endregion DP: ShowLineNumbers

      #region DP: WrapLines
      /// <summary>Identifies the <see cref="WrapLines"/> dependency property.</summary>
      public static readonly DependencyProperty WrapLinesProperty = DependencyProperty.Register(nameof(WrapLines), typeof(bool), typeof(CodeBlock),
         new FrameworkPropertyMetadata(false, OnViewChanged));

      /// <summary>Gets or sets whether long lines wrap at the width of the block instead of scrolling sideways.</summary>
      public bool WrapLines
      {
         get { return (bool)GetValue(WrapLinesProperty); }
         set { SetValue(WrapLinesProperty, value); }
      }
      #endregion DP: WrapLines

      #region DP: IsCopyButtonVisible
      /// <summary>Identifies the <see cref="IsCopyButtonVisible"/> dependency property.</summary>
      public static readonly DependencyProperty IsCopyButtonVisibleProperty = DependencyProperty.Register(nameof(IsCopyButtonVisible), typeof(bool), typeof(CodeBlock),
         new FrameworkPropertyMetadata(true));

      /// <summary>Gets or sets whether the header shows the copy button.</summary>
      public bool IsCopyButtonVisible
      {
         get { return (bool)GetValue(IsCopyButtonVisibleProperty); }
         set { SetValue(IsCopyButtonVisibleProperty, value); }
      }
      #endregion DP: IsCopyButtonVisible

      #region DP: Header
      /// <summary>Identifies the <see cref="Header"/> dependency property.</summary>
      public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(nameof(Header), typeof(object), typeof(CodeBlock),
         new FrameworkPropertyMetadata(null));

      /// <summary>Gets or sets the content of the header slot, for example a file name. Without a header and without a copy button the header row is hidden.</summary>
      public object Header
      {
         get { return GetValue(HeaderProperty); }
         set { SetValue(HeaderProperty, value); }
      }
      #endregion DP: Header

      #region DP: ColorScheme
      /// <summary>Identifies the <see cref="ColorScheme"/> dependency property.</summary>
      public static readonly DependencyProperty ColorSchemeProperty = DependencyProperty.Register(nameof(ColorScheme), typeof(CodeColorScheme), typeof(CodeBlock),
         new FrameworkPropertyMetadata(null, OnViewChanged));

      /// <summary>Gets or sets colors for this block that replace the theme tokens. Brushes left null follow the theme.</summary>
      public CodeColorScheme ColorScheme
      {
         get { return (CodeColorScheme)GetValue(ColorSchemeProperty); }
         set { SetValue(ColorSchemeProperty, value); }
      }
      #endregion DP: ColorScheme

      private static readonly DependencyPropertyKey IsCopiedPropertyKey = DependencyProperty.RegisterReadOnly(nameof(IsCopied), typeof(bool), typeof(CodeBlock),
         new FrameworkPropertyMetadata(false));

      /// <summary>Identifies the <see cref="IsCopied"/> dependency property.</summary>
      public static readonly DependencyProperty IsCopiedProperty = IsCopiedPropertyKey.DependencyProperty;

      /// <summary>Gets whether the code was copied a moment ago. The copy button uses it to show "Copied".</summary>
      public bool IsCopied
      {
         get { return (bool)GetValue(IsCopiedProperty); }
         private set { SetValue(IsCopiedPropertyKey, value); }
      }

      /// <summary>Gets a task that completes when background highlighting of the current code has finished or was replaced. It is completed when there is none.</summary>
      internal Task HighlightTask
      {
         get { return _pending != null ? _pending.Task : Task.FromResult(true); }
      }

      /// <summary>Gets the tokenized code. It is built on first use after a change of the code or the language. Long code is plain at first and highlighted in the background.</summary>
      internal CodeDocument Document
      {
         get
         {
            if (_document == null)
            {
               BuildDocument();
            }
            return _document;
         }
      }

      /// <summary>Gets the surface that draws the code, or null before the template is applied.</summary>
      internal FrameworkElement Surface
      {
         get { return _surface; }
      }

      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         _surface = GetTemplateChild("PART_Surface") as CodeSurface;
         PushToSurface();
      }

      /// <inheritdoc />
      protected override AutomationPeer OnCreateAutomationPeer()
      {
         return new CodeBlockAutomationPeer(this);
      }

      private void BuildDocument()
      {
         CancelBackground();
         string code = Code ?? string.Empty;
         ICodeLexer lexer = Lexer;
         string resolved = string.Empty;
         if (lexer == null)
         {
            lexer = CodeLexers.Resolve(Language, code, out resolved);
         }
         ResolvedLanguage = resolved;
         int max = MaxHighlightLength;
         if (code.Length <= BackgroundThreshold)
         {
            _document = CodeDocument.Create(code, lexer, max);
            return;
         }
         // The text shows at once as plain text; the spans arrive from a worker thread after a short pause.
         CodeDocument plain = CodeDocument.Create(code, null);
         _document = plain;
         int version = ++_version;
         var cancel = new CancellationTokenSource();
         var pending = new TaskCompletionSource<bool>();
         _cancel = cancel;
         _pending = pending;
         _startBackground = () =>
         {
            Task.Run(() => CodeLexers.Tokenize(lexer, code, max)).ContinueWith(task =>
            {
               Dispatcher.BeginInvoke(new Action(() =>
               {
                  if (version == _version && !cancel.IsCancellationRequested && task.Status == TaskStatus.RanToCompletion)
                  {
                     _document = plain.WithSpans(task.Result);
                     _surface?.ReplaceDocument(_document);
                     _pending = null;
                  }
                  pending.TrySetResult(true);
               }));
            }, TaskScheduler.Default);
         };
         if (_debounceTimer == null)
         {
            _debounceTimer = new DispatcherTimer(DispatcherPriority.Background, Dispatcher) { Interval = DebounceDelay };
            _debounceTimer.Tick += OnDebounceTick;
         }
         _debounceTimer.Stop();
         _debounceTimer.Start();
      }

      private void OnDebounceTick(object sender, EventArgs e)
      {
         _debounceTimer.Stop();
         Action start = _startBackground;
         _startBackground = null;
         start?.Invoke();
      }

      private void CancelBackground()
      {
         if (_debounceTimer != null)
         {
            _debounceTimer.Stop();
         }
         _startBackground = null;
         if (_cancel != null)
         {
            _cancel.Cancel();
            _cancel = null;
         }
         if (_pending != null)
         {
            _pending.TrySetResult(true);
            _pending = null;
         }
         _version++;
      }

      private static void OnDocumentInputChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         var block = (CodeBlock)d;
         block._document = null;
         block.PushToSurface();
      }

      private static void OnViewChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         ((CodeBlock)d).PushToSurface();
      }

      private void PushToSurface()
      {
         if (_surface == null)
         {
            if (_document == null)
            {
               // Keeps ResolvedLanguage current before the template exists, without tokenizing.
               ResolvedLanguage = Lexer != null ? string.Empty : ResolveName();
            }
            return;
         }
         if (!ReferenceEquals(_surface.Document, Document))
         {
            _surface.Document = Document;
         }
         _surface.ShowLineNumbers = ShowLineNumbers;
         _surface.WrapLines = WrapLines;
         _surface.Scheme = ColorScheme;
      }

      private string ResolveName()
      {
         CodeLexers.Resolve(Language, Code, out string name);
         return name;
      }

      private static void OnCopyCanExecute(object sender, CanExecuteRoutedEventArgs e)
      {
         e.CanExecute = !string.IsNullOrEmpty(((CodeBlock)sender).Code);
         e.Handled = true;
      }

      private static void OnCopyExecuted(object sender, ExecutedRoutedEventArgs e)
      {
         ((CodeBlock)sender).CopyAll();
         e.Handled = true;
      }

      internal void CopyAll()
      {
         string code = Code;
         if (string.IsNullOrEmpty(code))
         {
            return;
         }
         ClipboardService.SetText(code);
         IsCopied = true;
         if (_copiedTimer == null)
         {
            _copiedTimer = new DispatcherTimer(DispatcherPriority.Normal, Dispatcher) { Interval = CopiedDuration };
            _copiedTimer.Tick += OnCopiedTimerTick;
         }
         _copiedTimer.Stop();
         _copiedTimer.Start();
      }

      private void OnCopiedTimerTick(object sender, EventArgs e)
      {
         _copiedTimer.Stop();
         IsCopied = false;
      }

      private void OnUnloaded(object sender, RoutedEventArgs e)
      {
         if (_copiedTimer != null)
         {
            _copiedTimer.Stop();
            IsCopied = false;
         }
      }

      private sealed class CodeBlockAutomationPeer : FrameworkElementAutomationPeer, IValueProvider
      {
         private readonly CodeBlock _owner;

         internal CodeBlockAutomationPeer(CodeBlock owner)
            : base(owner)
         {
            _owner = owner;
         }

         public bool IsReadOnly
         {
            get { return true; }
         }

         public string Value
         {
            get { return _owner.Code ?? string.Empty; }
         }

         public void SetValue(string value)
         {
            throw new InvalidOperationException("A code block is read-only.");
         }

         public override object GetPattern(PatternInterface patternInterface)
         {
            return patternInterface == PatternInterface.Value ? this : base.GetPattern(patternInterface);
         }

         protected override AutomationControlType GetAutomationControlTypeCore()
         {
            return AutomationControlType.Document;
         }

         protected override string GetClassNameCore()
         {
            return nameof(CodeBlock);
         }

         protected override string GetNameCore()
         {
            string name = base.GetNameCore();
            if (!string.IsNullOrEmpty(name))
            {
               return name;
            }
            return _owner.Header as string ?? "Code";
         }
      }
   }
}
