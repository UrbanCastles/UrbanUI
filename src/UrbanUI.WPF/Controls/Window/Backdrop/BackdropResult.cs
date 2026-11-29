namespace UrbanUI.WPF.Controls.Window
{
   /// <summary>The outcome of applying a <see cref="BackdropPlan"/>.</summary>
   internal readonly struct BackdropResult
   {
      public BackdropResult(WindowBackdropType actual, BackdropMechanism mechanism, double autoTintOpacity, BackdropStep step = default)
      {
         Actual = actual;
         Mechanism = mechanism;
         AutoTintOpacity = autoTintOpacity;
         Step = step;
      }

      public WindowBackdropType Actual { get; }

      public BackdropMechanism Mechanism { get; }

      public double AutoTintOpacity { get; }

      /// <summary>The step that succeeded, or <c>default</c> when the result is <see cref="WindowBackdropType.None"/>.</summary>
      public BackdropStep Step { get; }
   }
}