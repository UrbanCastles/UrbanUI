using System;
using System.Windows.Input;
namespace UrbanUI.Showcase.Infrastructure
{
   /// <summary>A command that runs a delegate.</summary>
   public sealed class RelayCommand : ICommand
   {
      private readonly Action<object> _execute;
      private readonly Predicate<object> _canExecute;
      /// <summary>Creates a command.</summary>
      public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
      {
         _execute = execute ?? throw new ArgumentNullException(nameof(execute));
         _canExecute = canExecute;
      }
      /// <inheritdoc />
      public event EventHandler CanExecuteChanged;
      /// <inheritdoc />
      public bool CanExecute(object parameter)
      {
         return _canExecute == null || _canExecute(parameter);
      }
      /// <inheritdoc />
      public void Execute(object parameter)
      {
         _execute(parameter);
      }
      /// <summary>Raises <see cref="CanExecuteChanged"/>.</summary>
      public void RaiseCanExecuteChanged()
      {
         CanExecuteChanged?.Invoke(this, EventArgs.Empty);
      }
   }
}
