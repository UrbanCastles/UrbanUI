using System.Collections.Generic;
namespace UrbanUI.WPF.Controls.Window
{
   /// <summary>The ordered list of steps to try for a requested backdrop.</summary>
   internal sealed class BackdropPlan
   {
      private static readonly BackdropStep[] NoSteps = new BackdropStep[0];

      public BackdropPlan(IReadOnlyList<BackdropStep> steps, string fallbackReason)
      {
         Steps = steps ?? NoSteps;
         FallbackReason = fallbackReason;
      }

      /// <summary>Steps tried in order. Empty means the window stays solid.</summary>
      public IReadOnlyList<BackdropStep> Steps { get; }

      /// <summary>Why the request was downgraded, or null when nothing was downgraded.</summary>
      public string FallbackReason { get; }
   }
}