using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using System.Windows.Interop;
using System.Windows.Threading;
using Microsoft.Win32;
using UrbanUI.WPF.Win32.Helper;
namespace UrbanUI.WPF.Controls
{
   /// <summary>
   /// The system state that decides how <see cref="LiquidGlass"/> renders. Loaded glass panels register here; while at least one
   /// is registered, changes to high contrast, transparency effects or the render tier refresh every registered panel.
   /// </summary>
   internal static class GlassEnvironment
   {
      private static readonly object _gate = new object();
      private static readonly HashSet<LiquidGlass> _registered = new HashSet<LiquidGlass>();
      private static bool _subscribed;
      private static Dispatcher _tierDispatcher;
      /// <summary>Reads whether high contrast is on. Tests can replace it.</summary>
      internal static Func<bool> HighContrastReader = () => SystemParameters.HighContrast;
      /// <summary>Reads whether transparency effects are on. Tests can replace it.</summary>
      internal static Func<bool> TransparencyReader = () => PersonalizationSettings.TransparencyEnabled;
      /// <summary>Reads whether WPF renders in software on this thread. Tests can replace it.</summary>
      internal static Func<bool> SoftwareRenderingReader = () => (RenderCapability.Tier >> 16) < 2 || RenderOptions.ProcessRenderMode == RenderMode.SoftwareOnly;
      /// <summary>Gets how many glass panels are registered.</summary>
      internal static int RegisteredCount
      {
         get
         {
            lock (_gate)
            {
               return _registered.Count;
            }
         }
      }
      /// <summary>Gets whether the system change events are subscribed.</summary>
      internal static bool IsSubscribed
      {
         get
         {
            lock (_gate)
            {
               return _subscribed;
            }
         }
      }
      /// <summary>Registers a loaded glass panel. Registering twice has no effect. The first registration subscribes to the system events.</summary>
      internal static void Register(LiquidGlass glass)
      {
         if (glass == null)
         {
            return;
         }
         lock (_gate)
         {
            if (_registered.Add(glass) && _registered.Count == 1 && !_subscribed)
            {
               Subscribe();
            }
         }
      }
      /// <summary>Unregisters a glass panel. Unregistering twice has no effect. The last unregistration unsubscribes from the system events.</summary>
      internal static void Unregister(LiquidGlass glass)
      {
         if (glass == null)
         {
            return;
         }
         lock (_gate)
         {
            if (_registered.Remove(glass) && _registered.Count == 0 && _subscribed)
            {
               Unsubscribe();
            }
         }
      }
      /// <summary>Queues a mode refresh on every registered glass panel.</summary>
      internal static void NotifyChanged()
      {
         LiquidGlass[] snapshot;
         lock (_gate)
         {
            if (_registered.Count == 0)
            {
               return;
            }
            snapshot = new LiquidGlass[_registered.Count];
            _registered.CopyTo(snapshot);
         }
         foreach (LiquidGlass glass in snapshot)
         {
            glass.QueueModeRefresh();
         }
      }
      private static void Subscribe()
      {
         SystemParameters.StaticPropertyChanged += OnSystemParameterChanged;
         SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
         // The render tier event belongs to the dispatcher of the calling thread.
         _tierDispatcher = Dispatcher.CurrentDispatcher;
         RenderCapability.TierChanged += OnTierChanged;
         _subscribed = true;
      }
      private static void Unsubscribe()
      {
         SystemParameters.StaticPropertyChanged -= OnSystemParameterChanged;
         SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
         Dispatcher tierDispatcher = _tierDispatcher;
         _tierDispatcher = null;
         if (tierDispatcher != null)
         {
            if (tierDispatcher.CheckAccess())
            {
               RenderCapability.TierChanged -= OnTierChanged;
            }
            else if (!tierDispatcher.HasShutdownStarted)
            {
               tierDispatcher.BeginInvoke(new Action(() => RenderCapability.TierChanged -= OnTierChanged));
            }
         }
         _subscribed = false;
      }
      private static void OnSystemParameterChanged(object sender, PropertyChangedEventArgs e)
      {
         if (e.PropertyName == nameof(SystemParameters.HighContrast))
         {
            NotifyChanged();
         }
      }
      private static void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
      {
         if (e.Category == UserPreferenceCategory.General)
         {
            NotifyChanged();
         }
      }
      private static void OnTierChanged(object sender, EventArgs e)
      {
         NotifyChanged();
      }
   }
}
