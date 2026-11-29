using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace UrbanUI.Showcase.Infrastructure
{
   /// <summary>Base class for objects that notify the UI about property changes.</summary>
   public abstract class ObservableObject : INotifyPropertyChanged
   {
      /// <summary>Occurs when a property value changes.</summary>
      public event PropertyChangedEventHandler PropertyChanged;
      /// <summary>Sets the field and raises <see cref="PropertyChanged"/> when the value differs.</summary>
      protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
      {
         if (Equals(field, value))
         {
            return false;
         }
         field = value;
         OnPropertyChanged(propertyName);
         return true;
      }
      /// <summary>Raises <see cref="PropertyChanged"/>.</summary>
      protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
      {
         PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
      }
   }
}
