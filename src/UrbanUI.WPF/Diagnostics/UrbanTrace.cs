using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UrbanUI.WPF.Diagnostics
{
   internal static class UrbanTrace
   {
      private static readonly ConditionalWeakTable<object, HashSet<string>> _reported = new ConditionalWeakTable<object, HashSet<string>>();

      internal static void Warn(string key, string message)
      {
         UrbanDiagnostics.Source.TraceEvent(TraceEventType.Warning, 0, "{0}: {1}", key, message);
      }

      internal static void Info(string key, string message)
      {
         UrbanDiagnostics.Source.TraceEvent(TraceEventType.Information, 0, "{0}: {1}", key, message);
      }

      internal static void Verbose(string key, string message)
      {
         UrbanDiagnostics.Source.TraceEvent(TraceEventType.Verbose, 0, "{0}: {1}", key, message);
      }

      internal static void WarnOnce(object owner, string key, string message)
      {
         if (owner == null)
         {
            Warn(key, message);
            return;
         }
         HashSet<string> keys = _reported.GetOrCreateValue(owner);
         lock (keys)
         {
            if (!keys.Add(key))
            {
               return;
            }
         }
         Warn(key, message);
      }

      internal static void VerboseOnce(object owner, string key, string message)
      {
         if (owner == null)
         {
            Verbose(key, message);
            return;
         }
         HashSet<string> keys = _reported.GetOrCreateValue(owner);
         lock (keys)
         {
            if (!keys.Add(key))
            {
               return;
            }
         }
         Verbose(key, message);
      }
   }
}
