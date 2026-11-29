using System;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Threading;

namespace UrbanUI.WPF.Tests.Infrastructure
{
   /// <summary>
   /// Hosts test content in a real window that is shown on screen (headed, the default), so the HWND, render, Loaded,
   /// Unloaded and visibility paths run. The content is laid out at exactly the requested size. Set the environment
   /// variable <c>URBANUI_TESTS_HEADLESS=1</c> to lay it out without a window instead, for machines without a desktop.
   /// The window is not topmost, does not take focus and stays out of the taskbar. Dispose closes it; use it in a
   /// <c>using</c> block so it closes even when an assertion fails. Call everything on the <see cref="WpfTestHost"/> thread.
   /// This is the one test file allowed to show a window.
   /// </summary>
   internal sealed class TestWindow : IDisposable
   {
      internal const string HeadlessVariable = "URBANUI_TESTS_HEADLESS";

      private static readonly TimeSpan RenderTimeout = TimeSpan.FromSeconds(5);
      private Window _window;
      private bool _rendered;

      private TestWindow(FrameworkElement content, Window window)
      {
         Content = content;
         _window = window;
      }

      /// <summary>Gets whether tests run without windows because <c>URBANUI_TESTS_HEADLESS=1</c> is set.</summary>
      internal static bool IsHeadless => Environment.GetEnvironmentVariable(HeadlessVariable) == "1";

      /// <summary>Gets the hosted content.</summary>
      internal FrameworkElement Content { get; }

      /// <summary>Gets whether the content is in a shown window.</summary>
      internal bool IsHeaded => _window != null;

      /// <summary>Shows the content at the given size and waits for the first render, or lays it out headless.</summary>
      internal static TestWindow Show(FrameworkElement content, double width, double height)
      {
         if (IsHeadless)
         {
            if (!content.IsInitialized)
            {
               content.BeginInit();
               content.EndInit();
            }
            WpfTestHost.Layout(content, width, height);
            return new TestWindow(content, null);
         }
         // The fixed-size frame keeps the layout at the requested size even if Windows limits the window to the screen.
         var frame = new Border { Width = width, Height = height, Child = content };
         var canvas = new Canvas();
         canvas.Children.Add(frame);
         var window = new Window
         {
            Title = "UrbanUI tests",
            WindowStyle = WindowStyle.None,
            ResizeMode = ResizeMode.NoResize,
            ShowInTaskbar = false,
            ShowActivated = false,
            Topmost = false,
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = 40,
            Top = 40,
            Width = width,
            Height = height,
            Content = canvas
         };
         var host = new TestWindow(content, window);
         window.ContentRendered += host.OnContentRendered;
         try
         {
            window.Show();
            host.WaitForRender();
         }
         catch
         {
            host.Dispose();
            throw;
         }
         return host;
      }

      /// <summary>
      /// Shows a real window (an <c>UrbanWindow</c> under test) so its HWND, chrome, backdrop and DPI paths run, and waits for
      /// the first render. Headless, it only creates the handle. The window opens at 40,40 without taking focus, is not
      /// topmost and stays out of the taskbar; a window without a size gets 480x320. The caller closes it in a finally block.
      /// </summary>
      /// <returns>The window handle.</returns>
      internal static IntPtr ShowWindow(Window window)
      {
         if (IsHeadless)
         {
            return new WindowInteropHelper(window).EnsureHandle();
         }
         window.ShowActivated = false;
         window.ShowInTaskbar = false;
         window.Topmost = false;
         window.WindowStartupLocation = WindowStartupLocation.Manual;
         window.Left = 40;
         window.Top = 40;
         if (double.IsNaN(window.Width))
         {
            window.Width = 480;
         }
         if (double.IsNaN(window.Height))
         {
            window.Height = 320;
         }
         bool rendered = false;
         EventHandler onRendered = (sender, e) => rendered = true;
         window.ContentRendered += onRendered;
         try
         {
            window.Show();
            WaitFor(() => rendered);
         }
         catch
         {
            WpfTestHost.CloseWindow(window);
            throw;
         }
         finally
         {
            window.ContentRendered -= onRendered;
         }
         return new WindowInteropHelper(window).Handle;
      }

      /// <summary>Runs the queued dispatcher work down to ApplicationIdle priority: layout, render, Loaded and Unloaded.</summary>
      internal static void Pump()
      {
         var frame = new DispatcherFrame();
         Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() => frame.Continue = false));
         Dispatcher.PushFrame(frame);
      }

      /// <summary>Closes the window and lets its Unloaded events run.</summary>
      public void Dispose()
      {
         Window window = _window;
         if (window == null)
         {
            return;
         }
         _window = null;
         window.ContentRendered -= OnContentRendered;
         try
         {
            WpfTestHost.CloseWindow(window);
         }
         finally
         {
            Pump();
         }
      }

      private void OnContentRendered(object sender, EventArgs e)
      {
         _rendered = true;
      }

      private void WaitForRender()
      {
         WaitFor(() => _rendered);
      }

      private static void WaitFor(Func<bool> done)
      {
         Stopwatch watch = Stopwatch.StartNew();
         Pump();
         while (!done() && watch.Elapsed < RenderTimeout)
         {
            Thread.Sleep(10);
            Pump();
         }
      }
   }
}
