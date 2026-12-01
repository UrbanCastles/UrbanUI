using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Security;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Win32.Helper;

namespace UrbanUI.WPF.Themes
{
   /// <summary>
   /// Switches the UrbanUI palette, accent color and token overrides at runtime.
   /// All members must be called on the UI thread.
   /// </summary>
   public static class ThemeManager
   {
      private const string MissingDictionaryMessage = "Merge <urban:ControlsDictionary/> into Application.Resources before calling ThemeManager.";

      private static readonly Color DefaultAccent = Color.FromRgb(0x1A, 0xA8, 0x4E);
      private static readonly List<WeakReference<ControlsDictionary>> _dictionaries = new List<WeakReference<ControlsDictionary>>();

      private static UrbanThemeMode _mode = UrbanThemeMode.Dark;
      private static UrbanThemeMode _actualMode = UrbanThemeMode.Dark;
      private static Color _accent = DefaultAccent;
      private static readonly List<ThemeDefinition> _registered = new List<ThemeDefinition>();
      private static readonly IReadOnlyList<ThemeDefinition> _builtIn = new[]
      {
         ThemeDefinition.CreateBuiltIn(UrbanThemeMode.Dark),
         ThemeDefinition.CreateBuiltIn(UrbanThemeMode.Light),
         ThemeDefinition.CreateBuiltIn(UrbanThemeMode.Glass)
      };
      private static ThemeDefinition _definition;
      private static bool _subscribed;
      private static Dispatcher _systemDispatcher;
      internal static Func<bool?> AppsUseLightThemeReader = () => PersonalizationSettings.AppsUseLightTheme;
      internal static Func<bool> HighContrastReader = () => SystemParameters.HighContrast;
      /// <summary>Gets the mode that was requested last.</summary>
      public static UrbanThemeMode Mode => _mode;

      /// <summary>Gets whether the mode in effect (<see cref="ActualMode"/>) is a dark one: Dark or Glass.</summary>
      internal static bool IsActualModeDark => _actualMode == UrbanThemeMode.Dark || _actualMode == UrbanThemeMode.Glass;

      /// <summary>Gets the mode in effect: Dark, Light, HighContrast or Glass.</summary>
      public static UrbanThemeMode ActualMode => _actualMode;

      /// <summary>Gets the accent color in effect.</summary>
      public static Color Accent => _accent;

      /// <summary>Gets the theme definition applied last, or null when a plain mode or accent was applied after it.</summary>
      public static ThemeDefinition CurrentDefinition => _definition;
      /// <summary>Gets the built-in Dark, Light and Glass themes followed by the registered ones.</summary>
      public static IReadOnlyList<ThemeDefinition> AvailableThemes
      {
         get
         {
            lock (_registered)
            {
               return _builtIn.Concat(_registered).ToList();
            }
         }
      }
      /// <summary>Gets or sets whether controls animate state changes. Defaults to the Windows animation setting.</summary>
      public static bool AnimationsEnabled { get; set; } = SystemParameters.ClientAreaAnimation;

      /// <summary>Raised once after each theme or accent change.</summary>
      public static event EventHandler<ThemeChangedEventArgs> ThemeChanged;

      /// <summary>Applies a mode and keeps the current accent.</summary>
      public static void ApplyTheme(UrbanThemeMode mode)
      {
         ApplyTheme(mode, _accent);
      }

      /// <summary>Applies a mode and an accent color.</summary>
      public static void ApplyTheme(UrbanThemeMode mode, Color accent)
      {
         List<ControlsDictionary> live = GetLiveDictionaries();
         accent.A = 255;
         _mode = mode;
         _accent = accent;
         _definition = null;
         _actualMode = ResolveActual(mode);
         UpdateSubscription();
         foreach (ControlsDictionary dictionary in live)
         {
            dictionary.Apply(mode, _actualMode, accent);
         }
         RaiseThemeChanged();
      }
      /// <summary>
      /// Applies a theme file: its base mode, its accent (the current accent when it has none) and its token overrides.
      /// Tokens that are not UrbanUI colors are skipped with a trace warning.
      /// </summary>
      public static void ApplyTheme(ThemeDefinition definition)
      {
         if (definition == null)
         {
            throw new ArgumentNullException(nameof(definition));
         }
         List<ControlsDictionary> live = GetLiveDictionaries();
         Color accent = definition.Accent ?? _accent;
         accent.A = 255;
         _mode = definition.BaseMode;
         _actualMode = definition.BaseMode;
         _accent = accent;
         _definition = definition;
         UpdateSubscription();
         bool reported = false;
         foreach (ControlsDictionary dictionary in live)
         {
            IReadOnlyList<string> unknown = dictionary.Apply(_mode, _actualMode, accent, definition.Tokens);
            if (unknown != null && !reported)
            {
               reported = true;
               foreach (string name in unknown)
               {
                  UrbanTrace.Warn("Theme", "Token '" + name + "' in theme '" + definition.Key + "' is not an UrbanUI color and was skipped.");
               }
            }
         }
         RaiseThemeChanged();
      }
      /// <summary>Adds a theme to <see cref="AvailableThemes"/>, replacing a registered theme with the same key (ignoring case).</summary>
      public static void RegisterTheme(ThemeDefinition definition)
      {
         if (definition == null)
         {
            throw new ArgumentNullException(nameof(definition));
         }
         if (_builtIn.Any(b => string.Equals(b.Key, definition.Key, StringComparison.OrdinalIgnoreCase)))
         {
            throw new ArgumentException("The key '" + definition.Key + "' belongs to a built-in theme.", nameof(definition));
         }
         lock (_registered)
         {
            _registered.RemoveAll(r => string.Equals(r.Key, definition.Key, StringComparison.OrdinalIgnoreCase));
            _registered.Add(definition);
         }
      }
      /// <summary>Removes a registered theme. Returns false when no theme has that key.</summary>
      public static bool UnregisterTheme(string key)
      {
         if (key == null)
         {
            throw new ArgumentNullException(nameof(key));
         }
         lock (_registered)
         {
            return _registered.RemoveAll(r => string.Equals(r.Key, key, StringComparison.OrdinalIgnoreCase)) > 0;
         }
      }
      /// <summary>
      /// Reads every <c>*.json</c> theme file in a folder and registers the valid ones. A file that cannot be read or is not
      /// a valid theme is skipped with a trace warning. A missing folder gives an empty result.
      /// </summary>
      public static IReadOnlyList<ThemeDefinition> LoadThemesFromDirectory(string folder)
      {
         if (folder == null)
         {
            throw new ArgumentNullException(nameof(folder));
         }
         var loaded = new List<ThemeDefinition>();
         string[] files;
         try
         {
            files = Directory.Exists(folder) ? Directory.GetFiles(folder, "*.json") : new string[0];
         }
         catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException || ex is ArgumentException || ex is NotSupportedException)
         {
            UrbanTrace.Warn("Theme", "Could not list the theme folder '" + folder + "': " + ex.Message);
            return loaded;
         }
         Array.Sort(files, StringComparer.OrdinalIgnoreCase);
         foreach (string file in files)
         {
            if (!ThemeDefinition.TryLoad(file, out ThemeDefinition definition, out string error))
            {
               UrbanTrace.Warn("Theme", "Skipped theme file '" + Path.GetFileName(file) + "': " + error);
               continue;
            }
            try
            {
               RegisterTheme(definition);
               loaded.Add(definition);
            }
            catch (ArgumentException ex)
            {
               UrbanTrace.Warn("Theme", "Skipped theme file '" + Path.GetFileName(file) + "': " + ex.Message);
            }
         }
         return loaded;
      }

      /// <summary>Changes the accent color and keeps the current mode.</summary>
      public static void SetAccent(Color accent)
      {
         ApplyTheme(_mode, accent);
      }

      internal static void Register(ControlsDictionary dictionary)
      {
         lock (_dictionaries)
         {
            _dictionaries.Add(new WeakReference<ControlsDictionary>(dictionary));
         }
      }

      internal static void Unregister(ControlsDictionary dictionary)
      {
         lock (_dictionaries)
         {
            _dictionaries.RemoveAll(r => !r.TryGetTarget(out ControlsDictionary d) || ReferenceEquals(d, dictionary));
         }
      }

      /// <summary>Records the state requested through a single dictionary's properties and returns the resolved mode.</summary>
      internal static UrbanThemeMode SyncFromDictionary(UrbanThemeMode mode, Color accent)
      {
         _mode = mode;
         _accent = accent;
         _definition = null;
         _actualMode = ResolveActual(mode);
         UpdateSubscription();
         return _actualMode;
      }

      internal static UrbanThemeMode ResolveActual(UrbanThemeMode mode)
      {
         if (mode != UrbanThemeMode.System)
         {
            return mode;
         }
         if (HighContrastReader())
         {
            return UrbanThemeMode.HighContrast;
         }
         bool? light = AppsUseLightThemeReader();
         if (light == null)
         {
            return _actualMode == UrbanThemeMode.HighContrast ? UrbanThemeMode.Dark : _actualMode;
         }
         return light.Value ? UrbanThemeMode.Light : UrbanThemeMode.Dark;
      }

      private static List<ControlsDictionary> GetLiveDictionaries()
      {
         Application.Current?.Dispatcher.VerifyAccess();
         var live = new List<ControlsDictionary>();
         lock (_dictionaries)
         {
            for (int i = _dictionaries.Count - 1; i >= 0; i--)
            {
               if (_dictionaries[i].TryGetTarget(out ControlsDictionary dictionary))
               {
                  live.Insert(0, dictionary);
               }
               else
               {
                  _dictionaries.RemoveAt(i);
               }
            }
         }
         if (live.Count == 0)
         {
            throw new InvalidOperationException(MissingDictionaryMessage);
         }
         return live;
      }

      private static void RaiseThemeChanged()
      {
         ThemeChanged?.Invoke(null, new ThemeChangedEventArgs(_mode, _actualMode, _accent, _definition));
      }

      #region System mode
      private static void UpdateSubscription()
      {
         if (_mode == UrbanThemeMode.System && !_subscribed)
         {
            _systemDispatcher = Application.Current?.Dispatcher ?? Dispatcher.CurrentDispatcher;
            SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
            SystemParameters.StaticPropertyChanged += OnStaticPropertyChanged;
            _subscribed = true;
         }
         else if (_mode != UrbanThemeMode.System && _subscribed)
         {
            SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
            SystemParameters.StaticPropertyChanged -= OnStaticPropertyChanged;
            _systemDispatcher = null;
            _subscribed = false;
         }
      }

      private static void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
      {
         if (e.Category == UserPreferenceCategory.General || e.Category == UserPreferenceCategory.Color || e.Category == UserPreferenceCategory.Accessibility)
         {
            QueueSystemRefresh();
         }
      }

      private static void OnStaticPropertyChanged(object sender, PropertyChangedEventArgs e)
      {
         if (e.PropertyName == nameof(SystemParameters.HighContrast))
         {
            QueueSystemRefresh();
         }
      }

      private static void QueueSystemRefresh()
      {
         Dispatcher dispatcher = _systemDispatcher;
         if (dispatcher != null)
         {
            dispatcher.BeginInvoke(new Action(RefreshSystemMode));
         }
      }

      internal static void RefreshSystemMode()
      {
         if (_mode != UrbanThemeMode.System || ResolveActual(UrbanThemeMode.System) == _actualMode)
         {
            return;
         }
         try
         {
            ApplyTheme(UrbanThemeMode.System, _accent);
         }
         catch (InvalidOperationException ex)
         {
            UrbanTrace.Verbose("Theme", "System theme refresh skipped: " + ex.Message);
         }
      }
      #endregion System mode
   }
}
