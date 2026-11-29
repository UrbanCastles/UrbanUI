using System;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using UrbanUI.WPF.Controls.Code;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Controls
{
   /// <summary>
   /// The drawing and selection surface of a <see cref="CodeBlock"/>. It lays the text out on a fixed character grid, draws only
   /// the lines that are in view and scrolls itself (<see cref="IScrollInfo"/>), so a long snippet costs the same as a short one
   /// to paint. The tokens come from the <see cref="CodeDocument"/>, which is built once per change of the code.
   /// </summary>
   internal sealed class CodeSurface : FrameworkElement, IScrollInfo
   {
      private const double PaddingX = 12;
      private const double PaddingY = 10;
      private const double GutterPadding = 12;
      private const double SelectionOpacity = 0.35;
      private const int LineNumberBrush = 13;
      private const int SelectionBrushIndex = 14;
      private static readonly string[] BrushKeys =
      {
         UrbanResourceKeys.CodeForegroundBrush, UrbanResourceKeys.CodeElementBrush, UrbanResourceKeys.CodeAttributeBrush, UrbanResourceKeys.CodeStringBrush,
         UrbanResourceKeys.CodeMarkupExtensionBrush, UrbanResourceKeys.CodePropertyBrush, UrbanResourceKeys.CodeKeywordBrush, UrbanResourceKeys.CodeNumberBrush,
         UrbanResourceKeys.CodeOperatorBrush, UrbanResourceKeys.CodeTypeBrush, UrbanResourceKeys.CodeEntityBrush, UrbanResourceKeys.CodeCommentBrush,
         UrbanResourceKeys.CodePunctuationBrush, UrbanResourceKeys.CodeLineNumberBrush, UrbanResourceKeys.CodeSelectionBrush
      };
      private static readonly DependencyProperty[] BrushProperties = CreateBrushProperties();

      /// <summary>Identifies the <see cref="FontFamily"/> dependency property.</summary>
      public static readonly DependencyProperty FontFamilyProperty = TextElement.FontFamilyProperty.AddOwner(typeof(CodeSurface),
         new FrameworkPropertyMetadata(OnFontChanged));

      /// <summary>Identifies the <see cref="FontSize"/> dependency property.</summary>
      public static readonly DependencyProperty FontSizeProperty = TextElement.FontSizeProperty.AddOwner(typeof(CodeSurface),
         new FrameworkPropertyMetadata(OnFontChanged));

      private CodeDocument _document = CodeDocument.Empty;
      private bool _showLineNumbers;
      private bool _wrapLines;
      private double _charWidth;
      private double _lineHeight;
      private Typeface _typeface;
      private double _measuredPpd;
      private int[] _rowStarts;
      private int _wrapColumns;
      private int _anchor;
      private int _caret;
      private Brush _selectionOverlay;
      private Brush _selectionSource;
      private CodeColorScheme _scheme;
      private Size _extent;
      private Size _viewport;
      private Vector _offset;

      static CodeSurface()
      {
         FocusableProperty.OverrideMetadata(typeof(CodeSurface), new FrameworkPropertyMetadata(true));
         FocusVisualStyleProperty.OverrideMetadata(typeof(CodeSurface), new FrameworkPropertyMetadata((Style)null));
         ClipToBoundsProperty.OverrideMetadata(typeof(CodeSurface), new FrameworkPropertyMetadata(true));
         CursorProperty.OverrideMetadata(typeof(CodeSurface), new FrameworkPropertyMetadata(Cursors.IBeam));
         SnapsToDevicePixelsProperty.OverrideMetadata(typeof(CodeSurface), new FrameworkPropertyMetadata(true));
      }

      public CodeSurface()
      {
         for (int i = 0; i < BrushProperties.Length; i++)
         {
            SetResourceReference(BrushProperties[i], BrushKeys[i]);
         }
      }

      /// <summary>Gets or sets the font family. It is inherited, so the code block font reaches the surface.</summary>
      public FontFamily FontFamily
      {
         get { return (FontFamily)GetValue(FontFamilyProperty); }
         set { SetValue(FontFamilyProperty, value); }
      }

      /// <summary>Gets or sets the font size. It is inherited, so the code block font size reaches the surface.</summary>
      public double FontSize
      {
         get { return (double)GetValue(FontSizeProperty); }
         set { SetValue(FontSizeProperty, value); }
      }

      /// <summary>Gets or sets the document to draw.</summary>
      internal CodeDocument Document
      {
         get { return _document; }
         set
         {
            _document = value ?? CodeDocument.Empty;
            _rowStarts = null;
            _anchor = 0;
            _caret = 0;
            _offset = new Vector(0, 0);
            InvalidateMeasure();
            InvalidateVisual();
         }
      }

      /// <summary>Gets or sets the per-control colors that win over the theme tokens.</summary>
      internal CodeColorScheme Scheme
      {
         get { return _scheme; }
         set
         {
            _scheme = value;
            InvalidateVisual();
         }
      }

      internal bool ShowLineNumbers
      {
         get { return _showLineNumbers; }
         set
         {
            if (_showLineNumbers != value)
            {
               _showLineNumbers = value;
               _rowStarts = null;
               InvalidateMeasure();
               InvalidateVisual();
            }
         }
      }

      internal bool WrapLines
      {
         get { return _wrapLines; }
         set
         {
            if (_wrapLines != value)
            {
               _wrapLines = value;
               _rowStarts = null;
               InvalidateMeasure();
               InvalidateVisual();
            }
         }
      }

      /// <summary>Gets the width of one character cell, in DIPs.</summary>
      internal double CharWidth
      {
         get { EnsureMetrics(); return _charWidth; }
      }

      /// <summary>Gets the height of one row, in DIPs.</summary>
      internal double LineHeight
      {
         get { EnsureMetrics(); return _lineHeight; }
      }

      /// <summary>Gets the number of characters that fit in a row when lines wrap, or the widest line when they do not.</summary>
      internal int ColumnsPerRow
      {
         get { return _wrapLines ? _wrapColumns : _document.MaxColumns; }
      }

      /// <summary>Gets the number of rows. It is more than the number of lines when long lines wrap.</summary>
      internal int RowCount
      {
         get
         {
            EnsureRows();
            return _rowStarts == null ? _document.LineCount : _rowStarts[_document.LineCount];
         }
      }

      internal int SelectionStart
      {
         get { return Math.Min(_anchor, _caret); }
      }

      internal int SelectionLength
      {
         get { return Math.Abs(_caret - _anchor); }
      }

      internal string SelectedText
      {
         get { return SelectionLength == 0 ? string.Empty : _document.Text.Substring(SelectionStart, SelectionLength); }
      }

      #region IScrollInfo

      public bool CanVerticallyScroll { get; set; }

      public bool CanHorizontallyScroll { get; set; }

      public double ExtentWidth
      {
         get { return _extent.Width; }
      }

      public double ExtentHeight
      {
         get { return _extent.Height; }
      }

      public double ViewportWidth
      {
         get { return _viewport.Width; }
      }

      public double ViewportHeight
      {
         get { return _viewport.Height; }
      }

      public double HorizontalOffset
      {
         get { return _offset.X; }
      }

      public double VerticalOffset
      {
         get { return _offset.Y; }
      }

      public System.Windows.Controls.ScrollViewer ScrollOwner { get; set; }

      public void LineUp()
      {
         SetVerticalOffset(_offset.Y - LineHeight);
      }

      public void LineDown()
      {
         SetVerticalOffset(_offset.Y + LineHeight);
      }

      public void LineLeft()
      {
         SetHorizontalOffset(_offset.X - CharWidth * 4);
      }

      public void LineRight()
      {
         SetHorizontalOffset(_offset.X + CharWidth * 4);
      }

      public void MouseWheelUp()
      {
         SetVerticalOffset(_offset.Y - LineHeight * SystemParameters.WheelScrollLines);
      }

      public void MouseWheelDown()
      {
         SetVerticalOffset(_offset.Y + LineHeight * SystemParameters.WheelScrollLines);
      }

      public void MouseWheelLeft()
      {
         SetHorizontalOffset(_offset.X - CharWidth * 8);
      }

      public void MouseWheelRight()
      {
         SetHorizontalOffset(_offset.X + CharWidth * 8);
      }

      public void PageUp()
      {
         SetVerticalOffset(_offset.Y - Math.Max(LineHeight, _viewport.Height - LineHeight));
      }

      public void PageDown()
      {
         SetVerticalOffset(_offset.Y + Math.Max(LineHeight, _viewport.Height - LineHeight));
      }

      public void PageLeft()
      {
         SetHorizontalOffset(_offset.X - _viewport.Width);
      }

      public void PageRight()
      {
         SetHorizontalOffset(_offset.X + _viewport.Width);
      }

      public Rect MakeVisible(Visual visual, Rect rectangle)
      {
         return rectangle;
      }

      public void SetHorizontalOffset(double offset)
      {
         double value = ClampOffset(offset, _extent.Width, _viewport.Width);
         if (!AreClose(value, _offset.X))
         {
            _offset.X = value;
            ScrollOwner?.InvalidateScrollInfo();
            InvalidateVisual();
         }
      }

      public void SetVerticalOffset(double offset)
      {
         double value = ClampOffset(offset, _extent.Height, _viewport.Height);
         if (!AreClose(value, _offset.Y))
         {
            _offset.Y = value;
            ScrollOwner?.InvalidateScrollInfo();
            InvalidateVisual();
         }
      }

      #endregion IScrollInfo

      /// <summary>Swaps in a re-tokenized document of the same text and keeps the scroll position and the selection.</summary>
      internal void ReplaceDocument(CodeDocument document)
      {
         _document = document;
         InvalidateVisual();
      }

      /// <summary>Selects a range of the text.</summary>
      internal void Select(int start, int length)
      {
         int size = _document.Text.Length;
         _anchor = Math.Max(0, Math.Min(start, size));
         _caret = Math.Max(0, Math.Min(start + length, size));
         InvalidateVisual();
      }

      internal void SelectAll()
      {
         Select(0, _document.Text.Length);
      }

      internal void ClearSelection()
      {
         Select(0, 0);
      }

      /// <summary>Gets the character index under a point of this element.</summary>
      internal int IndexFromPoint(Point point)
      {
         EnsureRows();
         int rows = RowCount;
         int row = (int)Math.Floor((point.Y + _offset.Y - PaddingY) / LineHeight);
         row = Math.Max(0, Math.Min(row, rows - 1));
         int line = LineOfRow(row, out int rowInLine);
         int column = (int)Math.Round((point.X - TextOriginX()) / CharWidth);
         column = Math.Max(0, column);
         if (_wrapLines)
         {
            column = Math.Min(column, _wrapColumns) + rowInLine * _wrapColumns;
         }
         return _document.IndexOfColumn(line, column);
      }

      /// <inheritdoc />
      protected override Size MeasureOverride(Size availableSize)
      {
         EnsureMetrics();
         _rowStarts = null;
         Size viewport = UpdateLayout(availableSize);
         return new Size(
            double.IsInfinity(availableSize.Width) ? _extent.Width : Math.Min(availableSize.Width, _extent.Width),
            double.IsInfinity(availableSize.Height) ? _extent.Height : Math.Min(availableSize.Height, _extent.Height));
      }

      /// <inheritdoc />
      protected override Size ArrangeOverride(Size finalSize)
      {
         UpdateLayout(finalSize);
         return finalSize;
      }

      private Size UpdateLayout(Size available)
      {
         double gutter = GutterWidth();
         double width = double.IsInfinity(available.Width) ? double.PositiveInfinity : available.Width;
         int columns = _document.MaxColumns;
         if (_wrapLines)
         {
            _wrapColumns = double.IsInfinity(width) ? Math.Max(1, columns) : Math.Max(1, (int)Math.Floor((width - gutter - 2 * PaddingX) / CharWidth));
            _rowStarts = null;
         }
         EnsureRows();
         double extentWidth = _wrapLines && !double.IsInfinity(width)
            ? width
            : gutter + 2 * PaddingX + columns * CharWidth;
         double extentHeight = 2 * PaddingY + RowCount * LineHeight;
         var viewport = new Size(
            double.IsInfinity(width) ? extentWidth : width,
            double.IsInfinity(available.Height) ? extentHeight : available.Height);
         bool changed = !AreClose(_extent.Width, extentWidth) || !AreClose(_extent.Height, extentHeight)
            || !AreClose(_viewport.Width, viewport.Width) || !AreClose(_viewport.Height, viewport.Height);
         _extent = new Size(extentWidth, extentHeight);
         _viewport = viewport;
         double x = ClampOffset(_offset.X, _extent.Width, _viewport.Width);
         double y = ClampOffset(_offset.Y, _extent.Height, _viewport.Height);
         if (!AreClose(x, _offset.X) || !AreClose(y, _offset.Y))
         {
            _offset = new Vector(x, y);
            changed = true;
         }
         if (changed)
         {
            ScrollOwner?.InvalidateScrollInfo();
            InvalidateVisual();
         }
         return viewport;
      }

      /// <inheritdoc />
      protected override void OnRender(DrawingContext drawingContext)
      {
         base.OnRender(drawingContext);
         double width = ActualWidth;
         double height = ActualHeight;
         // A transparent fill makes the empty area hit-testable, so a click anywhere in the block starts a selection.
         drawingContext.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, width, height));
         if (width <= 0 || height <= 0)
         {
            return;
         }
         EnsureMetrics();
         EnsureRows();
         double ppd = _measuredPpd;
         double lineHeight = _lineHeight;
         int rows = RowCount;
         int firstRow = Math.Max(0, (int)Math.Floor((_offset.Y - PaddingY) / lineHeight));
         int lastRow = Math.Min(rows - 1, (int)Math.Ceiling((_offset.Y + height - PaddingY) / lineHeight));
         double gutter = GutterWidth();
         double originX = TextOriginX();
         int visibleFirst = Math.Max(0, (int)Math.Floor((_offset.X - PaddingX) / _charWidth));
         int visibleLast = (int)Math.Ceiling((_offset.X + width) / _charWidth) + 1;
         int selectionStart = SelectionStart;
         int selectionEnd = selectionStart + SelectionLength;
         Brush overlay = SelectionOverlay();
         for (int row = firstRow; row <= lastRow; row++)
         {
            int line = LineOfRow(row, out int rowInLine);
            double y = PaddingY + row * lineHeight - _offset.Y;
            int rowStart = _wrapLines ? rowInLine * _wrapColumns : 0;
            int rowEnd = _wrapLines ? rowStart + _wrapColumns : int.MaxValue;
            drawingContext.PushClip(new RectangleGeometry(new Rect(gutter, 0, Math.Max(0, width - gutter), height)));
            DrawText(drawingContext, line, rowStart, rowEnd, Math.Max(rowStart, visibleFirst), Math.Min(rowEnd, visibleLast), originX, y, ppd);
            if (overlay != null && selectionEnd > selectionStart)
            {
               DrawSelection(drawingContext, overlay, line, rowStart, rowEnd, selectionStart, selectionEnd, originX, y);
            }
            drawingContext.Pop();
         }
         if (_showLineNumbers)
         {
            Brush numbers = GetBrush(LineNumberBrush);
            for (int row = firstRow; row <= lastRow; row++)
            {
               int line = LineOfRow(row, out int rowInLine);
               if (rowInLine != 0)
               {
                  continue;
               }
               var text = new FormattedText((line + 1).ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                  _typeface, FontSize, numbers, ppd);
               double y = PaddingY + row * lineHeight - _offset.Y + (lineHeight - text.Height) / 2;
               drawingContext.DrawText(text, new Point(gutter - GutterPadding - text.WidthIncludingTrailingWhitespace, y));
            }
         }
      }

      private void DrawText(DrawingContext dc, int line, int rowStart, int rowEnd, int from, int to, double originX, double y, double ppd)
      {
         if (to <= from)
         {
            return;
         }
         CodeDocument document = _document;
         string text = document.Text;
         int lineStart = document.LineStart(line);
         int lineEnd = lineStart + document.LineLength(line);
         double textY = y + (_lineHeight - _typeface.FontFamily.LineSpacing * FontSize) / 2;
         int column = 0;
         CodeSpan[] spans = document.Spans;
         for (int s = document.FirstSpanAfter(lineStart); s < spans.Length && spans[s].Start < lineEnd && column < to; s++)
         {
            CodeSpan span = spans[s];
            int start = Math.Max(span.Start, lineStart);
            int end = Math.Min(span.End, lineEnd);
            if (end <= start)
            {
               continue;
            }
            string piece = text.IndexOf('\t', start, end - start) < 0 ? null : Expand(text, start, end, column);
            int width = piece == null ? end - start : piece.Length;
            int segmentFrom = Math.Max(column, from);
            int segmentTo = Math.Min(column + width, to);
            if (segmentTo > segmentFrom && !(span.Kind == CodeTokenKind.Plain && IsBlank(text, start, end, piece)))
            {
               string visible = piece == null
                  ? text.Substring(start + segmentFrom - column, segmentTo - segmentFrom)
                  : piece.Substring(segmentFrom - column, segmentTo - segmentFrom);
               var formatted = new FormattedText(visible, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, _typeface, FontSize, GetBrush((int)span.Kind), ppd);
               dc.DrawText(formatted, new Point(originX + (segmentFrom - rowStart) * _charWidth, textY));
            }
            column += width;
         }
      }

      private void DrawSelection(DrawingContext dc, Brush overlay, int line, int rowStart, int rowEnd, int selectionStart, int selectionEnd, double originX, double y)
      {
         int lineStart = _document.LineStart(line);
         int lineEnd = lineStart + _document.LineLength(line);
         if (selectionEnd <= lineStart && !(selectionEnd == lineStart && selectionStart == selectionEnd) || selectionStart > lineEnd)
         {
            return;
         }
         int first = _document.ColumnOf(line, Math.Max(selectionStart, lineStart));
         int last = _document.ColumnOf(line, Math.Min(selectionEnd, lineEnd));
         if (selectionEnd > lineEnd)
         {
            last++;
         }
         first = Math.Max(first, rowStart);
         last = Math.Min(last, rowEnd);
         if (last <= first)
         {
            return;
         }
         dc.DrawRectangle(overlay, null, new Rect(originX + (first - rowStart) * _charWidth, y, (last - first) * _charWidth, _lineHeight));
      }

      private static bool IsBlank(string text, int start, int end, string piece)
      {
         if (piece != null)
         {
            return piece.Trim().Length == 0;
         }
         for (int i = start; i < end; i++)
         {
            if (text[i] != ' ')
            {
               return false;
            }
         }
         return true;
      }

      private static string Expand(string text, int start, int end, int column)
      {
         var builder = new StringBuilder(end - start + 8);
         for (int i = start; i < end; i++)
         {
            if (text[i] == '\t')
            {
               int count = CodeDocument.TabSize - (column % CodeDocument.TabSize);
               builder.Append(' ', count);
               column += count;
            }
            else
            {
               builder.Append(text[i]);
               column++;
            }
         }
         return builder.ToString();
      }

      /// <summary>Gets the brush that draws a kind of token right now: the color scheme first, then the theme token.</summary>
      internal Brush BrushFor(CodeTokenKind kind)
      {
         return GetBrush((int)kind);
      }

      private Brush GetBrush(int index)
      {
         return _scheme?.Get(index) ?? (Brush)GetValue(BrushProperties[index]) ?? (index == 0 ? TextElement.GetForeground(this) : GetBrush(0));
      }

      private Brush SelectionOverlay()
      {
         Brush source = _scheme?.Get(SelectionBrushIndex) ?? (Brush)GetValue(BrushProperties[SelectionBrushIndex]);
         if (source == null)
         {
            return null;
         }
         if (!ReferenceEquals(source, _selectionSource) || _selectionOverlay == null)
         {
            Brush copy = source.CloneCurrentValue();
            copy.Opacity = SelectionOpacity;
            copy.Freeze();
            _selectionSource = source;
            _selectionOverlay = copy;
         }
         return _selectionOverlay;
      }

      private double GutterWidth()
      {
         if (!_showLineNumbers)
         {
            return 0;
         }
         int digits = _document.LineCount.ToString(CultureInfo.InvariantCulture).Length;
         return Math.Max(2, digits) * CharWidth + 2 * GutterPadding;
      }

      private double TextOriginX()
      {
         return GutterWidth() + PaddingX - _offset.X;
      }

      private void EnsureMetrics()
      {
         double ppd = VisualTreeHelper.GetDpi(this).PixelsPerDip;
         if (_typeface != null && _measuredPpd == ppd)
         {
            return;
         }
         _measuredPpd = ppd;
         _typeface = new Typeface(FontFamily, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
         var probe = new FormattedText("0000000000", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, _typeface, FontSize, Brushes.Black, ppd);
         _charWidth = Math.Max(1, probe.WidthIncludingTrailingWhitespace / 10);
         _lineHeight = Math.Ceiling(probe.Height) + 2;
      }

      private void EnsureRows()
      {
         if (!_wrapLines)
         {
            _rowStarts = null;
            return;
         }
         if (_rowStarts != null)
         {
            return;
         }
         EnsureMetrics();
         int columns = Math.Max(1, _wrapColumns);
         int lines = _document.LineCount;
         var starts = new int[lines + 1];
         for (int i = 0; i < lines; i++)
         {
            int rows = Math.Max(1, (_document.LineColumns(i) + columns - 1) / columns);
            starts[i + 1] = starts[i] + rows;
         }
         _rowStarts = starts;
      }

      private int LineOfRow(int row, out int rowInLine)
      {
         if (_rowStarts == null)
         {
            rowInLine = 0;
            return Math.Max(0, Math.Min(row, _document.LineCount - 1));
         }
         int low = 0;
         int high = _document.LineCount - 1;
         while (low < high)
         {
            int middle = (low + high + 1) >> 1;
            if (_rowStarts[middle] <= row)
            {
               low = middle;
            }
            else
            {
               high = middle - 1;
            }
         }
         rowInLine = row - _rowStarts[low];
         return low;
      }

      private static double ClampOffset(double offset, double extent, double viewport)
      {
         double max = Math.Max(0, extent - viewport);
         return double.IsNaN(offset) ? 0 : Math.Max(0, Math.Min(offset, max));
      }

      private static bool AreClose(double a, double b)
      {
         return Math.Abs(a - b) < 0.01;
      }

      private static DependencyProperty[] CreateBrushProperties()
      {
         var properties = new DependencyProperty[BrushKeys.Length];
         for (int i = 0; i < properties.Length; i++)
         {
            properties[i] = DependencyProperty.Register("CodeBrush" + i.ToString(CultureInfo.InvariantCulture), typeof(Brush), typeof(CodeSurface),
               new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
         }
         return properties;
      }

      private static void OnFontChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         var surface = (CodeSurface)d;
         surface._typeface = null;
         surface._rowStarts = null;
         surface.InvalidateMeasure();
         surface.InvalidateVisual();
      }

      /// <inheritdoc />
      protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
      {
         base.OnMouseLeftButtonDown(e);
         Focus();
         int index = IndexFromPoint(e.GetPosition(this));
         if (e.ClickCount == 2)
         {
            SelectWord(index);
         }
         else if (e.ClickCount >= 3)
         {
            int line = _document.LineOf(index);
            Select(_document.LineStart(line), _document.LineLength(line));
         }
         else
         {
            _anchor = index;
            _caret = index;
            InvalidateVisual();
         }
         CaptureMouse();
         e.Handled = true;
      }

      /// <inheritdoc />
      protected override void OnMouseMove(MouseEventArgs e)
      {
         base.OnMouseMove(e);
         if (!IsMouseCaptured || e.LeftButton != MouseButtonState.Pressed)
         {
            return;
         }
         Point point = e.GetPosition(this);
         if (point.Y < 0)
         {
            LineUp();
         }
         else if (point.Y > ActualHeight)
         {
            LineDown();
         }
         if (point.X < 0)
         {
            LineLeft();
         }
         else if (point.X > ActualWidth)
         {
            LineRight();
         }
         int index = IndexFromPoint(point);
         if (index != _caret)
         {
            _caret = index;
            InvalidateVisual();
         }
      }

      /// <inheritdoc />
      protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
      {
         base.OnMouseLeftButtonUp(e);
         if (IsMouseCaptured)
         {
            ReleaseMouseCapture();
         }
      }

      /// <inheritdoc />
      protected override void OnMouseWheel(MouseWheelEventArgs e)
      {
         base.OnMouseWheel(e);
         if (ScrollOwner == null || e.Handled)
         {
            return;
         }
         if (e.Delta > 0)
         {
            MouseWheelUp();
         }
         else
         {
            MouseWheelDown();
         }
         e.Handled = true;
      }

      /// <inheritdoc />
      protected override void OnKeyDown(KeyEventArgs e)
      {
         base.OnKeyDown(e);
         bool control = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
         switch (e.Key)
         {
            case Key.A when control:
               SelectAll();
               break;
            case Key.C when control:
            case Key.Insert when control:
               CopySelection();
               break;
            case Key.Up:
               LineUp();
               break;
            case Key.Down:
               LineDown();
               break;
            case Key.Left:
               LineLeft();
               break;
            case Key.Right:
               LineRight();
               break;
            case Key.PageUp:
               PageUp();
               break;
            case Key.PageDown:
               PageDown();
               break;
            case Key.Home when control:
               SetVerticalOffset(0);
               break;
            case Key.End when control:
               SetVerticalOffset(_extent.Height);
               break;
            default:
               return;
         }
         e.Handled = true;
      }

      /// <summary>Puts the selected text on the clipboard. Nothing happens without a selection.</summary>
      internal void CopySelection()
      {
         string selected = SelectedText;
         if (selected.Length > 0)
         {
            CodeBlock.ClipboardService.SetText(selected);
         }
      }

      private void SelectWord(int index)
      {
         string text = _document.Text;
         if (text.Length == 0)
         {
            return;
         }
         int start = Math.Min(index, text.Length - 1);
         if (!IsWordChar(text[start]) && start > 0 && IsWordChar(text[start - 1]))
         {
            start--;
         }
         int end = start;
         if (IsWordChar(text[start]))
         {
            while (start > 0 && IsWordChar(text[start - 1]))
            {
               start--;
            }
            while (end < text.Length && IsWordChar(text[end]))
            {
               end++;
            }
         }
         else
         {
            end = start + 1;
         }
         Select(start, end - start);
      }

      private static bool IsWordChar(char c)
      {
         return char.IsLetterOrDigit(c) || c == '_';
      }
   }
}
