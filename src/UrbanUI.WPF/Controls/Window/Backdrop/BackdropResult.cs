namespace UrbanUI.WPF.Controls.Window
{
   /// <summary>The outcome of applying a <see cref="BackdropPlan"/>.</summary>
   internal readonly struct BackdropResult
   {
      public BackdropResult(WindowBackdropType actual, BackdropMechanism mechanism, double autoTintOpacity)
      {
         Actual = actual;
         Mechanism = mechanism;
         AutoTintOpacity = autoTintOpacity;
      }

      public WindowBackdropType Actual { get; }

      public BackdropMechanism Mechanism { get; }

      public double AutoTintOpacity { get; }
   }
}