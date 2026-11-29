using System.Diagnostics;

namespace UrbanUI.WPF.Diagnostics
{
   /// <summary>
   /// Entry point for diagnostic output of UrbanUI.WPF.
   /// </summary>
   public static class UrbanDiagnostics
   {
      /// <summary>
      /// Gets the trace source named "UrbanUI.WPF". The library adds no listeners; attach your own to receive messages.
      /// </summary>
      public static TraceSource Source { get; } = new TraceSource("UrbanUI.WPF", SourceLevels.Warning);
   }
}
