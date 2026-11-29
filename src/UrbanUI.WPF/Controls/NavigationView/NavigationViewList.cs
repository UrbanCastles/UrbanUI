using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
namespace UrbanUI.WPF.Controls
{
   /// <summary>The list used for the menu and footer items of a <see cref="NavigationView"/>.</summary>
   public class NavigationViewList : ListBox
   {
      static NavigationViewList()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(NavigationViewList), new FrameworkPropertyMetadata(typeof(NavigationViewList)));
         KeyboardNavigation.DirectionalNavigationProperty.OverrideMetadata(typeof(NavigationViewList), new FrameworkPropertyMetadata(KeyboardNavigationMode.None));
         KeyboardNavigation.TabNavigationProperty.OverrideMetadata(typeof(NavigationViewList), new FrameworkPropertyMetadata(KeyboardNavigationMode.Once));
      }
      internal NavigationView Owner { get; set; }
      /// <summary>Gets or sets the index of the item that has keyboard focus. Moving it does not select.</summary>
      internal int CurrentIndex { get; set; } = -1;
      /// <inheritdoc />
      protected override DependencyObject GetContainerForItemOverride()
      {
         return new NavigationViewItem();
      }
      /// <inheritdoc />
      protected override bool IsItemItsOwnContainerOverride(object item)
      {
         return item is NavigationViewItem;
      }
      internal object ItemFromContainerOrSelf(NavigationViewItem container)
      {
         object item = ItemContainerGenerator.ItemFromContainer(container);
         return item == DependencyProperty.UnsetValue ? container : item;
      }
      internal NavigationViewItem ContainerFor(object item)
      {
         return item as NavigationViewItem ?? ItemContainerGenerator.ContainerFromItem(item) as NavigationViewItem;
      }
      internal int IndexOfContainer(NavigationViewItem container)
      {
         return ItemContainerGenerator.IndexFromContainer(container);
      }
      internal void Invoke(NavigationViewItem container)
      {
         Owner?.OnListItemInvoked(this, container);
      }
      internal bool HandleKey(Key key, ModifierKeys modifiers)
      {
         int count = Items.Count;
         if (count == 0)
         {
            return false;
         }
         int current = CurrentIndex >= 0 ? CurrentIndex : SelectedIndex;
         switch (key)
         {
            case Key.Down:
               MoveCurrent(current < 0 ? 0 : current + 1, 1);
               return true;
            case Key.Up:
               MoveCurrent(current < 0 ? 0 : current - 1, -1);
               return true;
            case Key.Home:
               MoveCurrent(0, 1);
               return true;
            case Key.End:
               MoveCurrent(count - 1, -1);
               return true;
            case Key.Enter:
            case Key.Space:
               if (CurrentIndex >= 0 && CurrentIndex < count && ItemContainerGenerator.ContainerFromIndex(CurrentIndex) is NavigationViewItem item && item.IsEnabled)
               {
                  Invoke(item);
               }
               return true;
            default:
               return false;
         }
      }
      private void MoveCurrent(int target, int direction)
      {
         int count = Items.Count;
         int index = Math.Max(0, Math.Min(count - 1, target));
         while (index >= 0 && index < count)
         {
            var container = ItemContainerGenerator.ContainerFromIndex(index) as NavigationViewItem;
            if (container == null || container.IsEnabled)
            {
               CurrentIndex = index;
               container?.Focus();
               return;
            }
            index += direction;
         }
      }
      /// <inheritdoc />
      protected override void OnKeyDown(KeyEventArgs e)
      {
         if (HandleKey(e.Key, Keyboard.Modifiers))
         {
            e.Handled = true;
            return;
         }
         base.OnKeyDown(e);
      }
   }
}
