using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Resources;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tools
{
   public class IconTools
   {
      List<Icon> availableIcons = new List<Icon>();

      public IconTools() { }

      public IconTools(Uri urijson)
      {
         this.LoadIcons(urijson);
      }

      public Icon GetIcon(string iconname)
      {
         if (string.IsNullOrWhiteSpace(iconname) || availableIcons == null)
            return null;

         return availableIcons.Where(x => x.Name.ToLower() == iconname.ToLower()).FirstOrDefault();
      }


      #region Load Icons
      public void LoadIcons(Uri urijson)
      {
         var fileContent = string.Empty;
         StreamResourceInfo streamInfo = Application.GetContentStream(urijson);

         if (streamInfo != null && streamInfo.Stream != null)
         {
            using (StreamReader reader = new StreamReader(streamInfo.Stream))
            {
               fileContent = reader.ReadToEnd();
            }
         }

         LoadIconsFromJson(fileContent);
      }
      internal void LoadIconsFromJson(string json)
      {
         if (string.IsNullOrWhiteSpace(json))
         {
            return;
         }
         var root = MiniJson.Parse(json) as Dictionary<string, object>;
         var icons = new List<Icon>();
         List<object> items = MiniJson.GetList(root, "icons");
         if (items != null)
         {
            foreach (object item in items)
            {
               var source = item as Dictionary<string, object>;
               if (source == null)
               {
                  icons.Add(null);
                  continue;
               }
               icons.Add(new Icon
               {
                  Name = MiniJson.GetString(source, "Name"),
                  StrokePath = MiniJson.GetString(source, "StrokePath"),
                  FilledPath = MiniJson.GetString(source, "FilledPath"),
                  Width = MiniJson.GetDouble(source, "Width"),
                  Height = MiniJson.GetDouble(source, "Height"),
                  FlipX = MiniJson.GetBool(source, "FlipX"),
                  FlipY = MiniJson.GetBool(source, "FlipY")
               });
            }
         }
         availableIcons = icons;
      }
      #endregion Load Icons
   }

}
