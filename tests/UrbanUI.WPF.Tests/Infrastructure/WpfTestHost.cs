using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.Infrastructure
{
   /// <summary>
   /// Runs all WPF work on one long-lived STA thread that owns the test Application.
   /// </summary>
   internal static class WpfTestHost
   {
      private static readonly object _gate = new object();
      private static Thread _thread;
      private static Dispatcher _dispatcher;
      private static ControlsDictionary _dictionary;

      private static Dispatcher EnsureStarted()
      {
         lock (_gate)
         {
            if (_dispatcher != null)
            {
               return _dispatcher;
            }
            using (var ready = new ManualResetEventSlim(false))
            {
               _thread = new Thread(() =>
               {
                  var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                  _dictionary = new ControlsDictionary();
                  app.Resources.MergedDictionaries.Add(_dictionary);
                  ThemeManager.AnimationsEnabled = false;
                  _dispatcher = Dispatcher.CurrentDispatcher;
                  ready.Set();
                  Dispatcher.Run();
               });
               _thread.IsBackground = true;
               _thread.SetApartmentState(ApartmentState.STA);
               _thread.Name = "WpfTestHost";
               _thread.Start();
               ready.Wait();
            }
            return _dispatcher;
         }
      }

      internal static void Run(Action action)
      {
         Run<object>(() =>
         {
            action();
            return null;
         });
      }

      internal static T Run<T>(Func<T> func)
      {
         Dispatcher dispatcher = EnsureStarted();
         ExceptionDispatchInfo captured = null;
         T result = default(T);
         dispatcher.Invoke(() =>
         {
            try
            {
               result = func();
            }
            catch (Exception ex)
            {
               captured = ExceptionDispatchInfo.Capture(ex);
            }
         });
         captured?.Throw();
         return result;
      }

      /// <summary>Runs an action while the ControlsDictionary is temporarily removed from the application resources.</summary>
      internal static void RunWithoutAppResources(Action action)
      {
         Run(() =>
         {
            Application app = Application.Current;
            app.Resources.MergedDictionaries.Remove(_dictionary);
            ThemeManager.Unregister(_dictionary);
            try
            {
               action();
            }
            finally
            {
               app.Resources.MergedDictionaries.Add(_dictionary);
               ThemeManager.Register(_dictionary);
            }
         });
      }

      internal static void Layout(FrameworkElement element, double width, double height)
      {
         element.Measure(new Size(width, height));
         element.Arrange(new Rect(0, 0, width, height));
         element.UpdateLayout();
      }

      /// <summary>Closes a window that was never shown and clears the application's main window when it points at it.</summary>
      internal static void CloseWindow(Window window)
      {
         if (window == null)
         {
            return;
         }
         window.Close();
         Application app = Application.Current;
         if (app != null && ReferenceEquals(app.MainWindow, window))
         {
            app.MainWindow = null;
         }
      }
      internal static void Shutdown()
      {
         Dispatcher dispatcher;
         Thread thread;
         lock (_gate)
         {
            dispatcher = _dispatcher;
            thread = _thread;
            _dispatcher = null;
            _thread = null;
         }
         if (dispatcher != null)
         {
            dispatcher.InvokeShutdown();
            thread.Join(TimeSpan.FromSeconds(5));
         }
      }
   }
}
