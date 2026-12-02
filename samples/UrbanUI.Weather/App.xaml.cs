using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using UrbanUI.WPF.Themes;

namespace UrbanUI.Weather
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Set up unhandled exception handlers
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
            DispatcherUnhandledException += OnDispatcherUnhandledException;
            
            ThemeManager.ApplyTheme(UrbanThemeMode.Glass);
        }

        private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            LogException(e.ExceptionObject as Exception);
            if (e.IsTerminating)
            {
                MessageBox.Show(
                    "A fatal error occurred. The application will close.\n\nPlease check the log file for details.",
                    "Fatal Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void OnDispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            LogException(e.Exception);
            MessageBox.Show(
                $"An error occurred:\n\n{e.Exception.Message}\n\nPlease check the log file for details.",
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            e.Handled = true;
        }

        private void LogException(Exception? exception)
        {
            if (exception == null)
                return;

            try
            {
                var logDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "UrbanUI.Weather",
                    "logs");
                
                Directory.CreateDirectory(logDir);
                
                var logFile = Path.Combine(logDir, $"error_{DateTime.Now:yyyyMMdd_HHmmss}.log");
                var logContent = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}]\n{exception}\n\n";
                
                File.WriteAllText(logFile, logContent);
            }
            catch
            {
                // If logging fails, just ignore it
            }
        }
    }
}
