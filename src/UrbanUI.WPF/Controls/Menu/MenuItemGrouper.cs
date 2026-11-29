using System.Collections.Generic;
using System.Windows;

namespace UrbanUI.WPF.Controls
{
   public class MenuItemGrouper : DependencyObject
   {
      public static Dictionary<MenuItem, string> ElementToGroupNames = new Dictionary<MenuItem, string>();

      public static readonly DependencyProperty GroupNameProperty = DependencyProperty.RegisterAttached("GroupName", typeof(string), typeof(MenuItemGrouper), new PropertyMetadata(string.Empty, OnGroupNameChanged));

      private static bool _checkTriggerIsFromRechecking = false;
      private static MenuItem _checkTriggerSource;
      private static bool _uncheckTriggerIsFromGroupUnchecking = false;

      public static void SetGroupName(MenuItem element, string value)
      {
         element.SetValue(GroupNameProperty, value);
      }

      public static string GetGroupName(MenuItem element)
      {
         return element.GetValue(GroupNameProperty).ToString();
      }

      private static void OnGroupNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
      {
         var menuItem = d as MenuItem;

         if (menuItem != null)
         {
            string newGroupName = e.NewValue.ToString();
            string oldGroupName = e.OldValue.ToString();
            if (string.IsNullOrEmpty(newGroupName))
            {
               RemoveCheckboxFromGrouping(menuItem);
            }
            else
            {
               if (newGroupName != oldGroupName)
               {
                  if (!string.IsNullOrEmpty(oldGroupName))
                  {
                     RemoveCheckboxFromGrouping(menuItem);
                  }
                  menuItem.Loaded += MenuItemLoaded;
                  menuItem.Unloaded += MenuItemUnloaded;
                  AddCheckboxToGrouping(menuItem, newGroupName);
               }
            }
         }
      }

      private static void AddCheckboxToGrouping(MenuItem menuItem, string groupName)
      {
         ElementToGroupNames[menuItem] = groupName;
         menuItem.Checked -= MenuItemChecked;
         menuItem.Unchecked -= MenuItemUnChecked;
         menuItem.Checked += MenuItemChecked;
         menuItem.Unchecked += MenuItemUnChecked;
      }

      private static void ReleaseGrouping(MenuItem menuItem)
      {
         ElementToGroupNames.Remove(menuItem);
         menuItem.Checked -= MenuItemChecked;
         menuItem.Unchecked -= MenuItemUnChecked;
      }

      private static void RemoveCheckboxFromGrouping(MenuItem menuItem)
      {
         ReleaseGrouping(menuItem);
         menuItem.Loaded -= MenuItemLoaded;
         menuItem.Unloaded -= MenuItemUnloaded;
      }

      private static void MenuItemLoaded(object sender, RoutedEventArgs e)
      {
         var menuItem = sender as MenuItem;
         if (menuItem == null)
         {
            return;
         }

         string groupName = GetGroupName(menuItem);
         if (!string.IsNullOrEmpty(groupName) && !ElementToGroupNames.ContainsKey(menuItem))
         {
            AddCheckboxToGrouping(menuItem, groupName);
         }
      }

      private static void MenuItemUnloaded(object sender, RoutedEventArgs e)
      {
         var menuItem = sender as MenuItem;
         if (menuItem != null)
         {
            ReleaseGrouping(menuItem);
         }
      }

      static void MenuItemUnChecked(object sender, RoutedEventArgs e)
      {
         var menuItem = sender as MenuItem;
         if (menuItem.HoldUncheckingWhenGrouped && !_uncheckTriggerIsFromGroupUnchecking)
         {
            _checkTriggerSource = menuItem;
            _checkTriggerIsFromRechecking = true;
            menuItem.IsChecked = true;
         }

         _uncheckTriggerIsFromGroupUnchecking = false;
      }

      static void MenuItemChecked(object sender, RoutedEventArgs e)
      {
         var menuItem = e.OriginalSource as MenuItem;
         if (_checkTriggerIsFromRechecking && menuItem.HoldUncheckingWhenGrouped && menuItem == _checkTriggerSource)
         {
            _checkTriggerIsFromRechecking = false;
            return;
         }
         var sourceWindow = System.Windows.Window.GetWindow(menuItem);
         string sourceGroup = GetGroupName(menuItem);
         foreach (var item in new List<KeyValuePair<MenuItem, string>>(ElementToGroupNames))
         {
            if (item.Key != menuItem && item.Value == sourceGroup && item.Key.IsChecked
                && System.Windows.Window.GetWindow(item.Key) == sourceWindow)
            {
               _uncheckTriggerIsFromGroupUnchecking = true;
               item.Key.IsChecked = false;
            }
         }
      }
   }
}