using System.Collections.Generic;
using System.Diagnostics;
using UrbanUI.WPF.Diagnostics;

namespace UrbanUI.WPF.Tests.Infrastructure
{
   /// <summary>
   /// Records the events written to <see cref="UrbanDiagnostics.Source"/> while it is alive. Dispose it to detach.
   /// </summary>
   internal sealed class TraceCapture : TraceListener
   {
      private readonly List<(TraceEventType Type, string Message)> _events = new List<(TraceEventType Type, string Message)>();

      internal TraceCapture()
      {
         UrbanDiagnostics.Source.Listeners.Add(this);
      }

      /// <summary>Gets a copy of the recorded events, oldest first.</summary>
      internal IReadOnlyList<(TraceEventType Type, string Message)> Events
      {
         get
         {
            lock (_events)
            {
               return _events.ToArray();
            }
         }
      }

      public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string message)
      {
         Record(eventType, message);
      }

      public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string format, params object[] args)
      {
         Record(eventType, args == null || args.Length == 0 ? format : string.Format(format, args));
      }

      public override void Write(string message)
      {
      }

      public override void WriteLine(string message)
      {
      }

      protected override void Dispose(bool disposing)
      {
         if (disposing)
         {
            UrbanDiagnostics.Source.Listeners.Remove(this);
         }
         base.Dispose(disposing);
      }

      private void Record(TraceEventType eventType, string message)
      {
         lock (_events)
         {
            _events.Add((eventType, message ?? string.Empty));
         }
      }
   }
}
