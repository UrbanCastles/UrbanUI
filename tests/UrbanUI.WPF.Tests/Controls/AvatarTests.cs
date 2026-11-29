using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class AvatarTests
   {
      [TestMethod]
      public void ComputeInitialsCoversNames()
      {
         Assert.AreEqual("AL", Avatar.ComputeInitials("Ada Lovelace"));
         Assert.AreEqual("AL", Avatar.ComputeInitials("  Ada   Byron  Lovelace "));
         Assert.AreEqual("P", Avatar.ComputeInitials("plato"));
         Assert.AreEqual(string.Empty, Avatar.ComputeInitials("  "));
         Assert.AreEqual(string.Empty, Avatar.ComputeInitials(null));
         Assert.AreEqual("\U00020BB7\u5BB6", Avatar.ComputeInitials("\U00020BB7\u91CE \u5BB6"));
      }
      [TestMethod]
      public void ComputeColorIndexIsStable()
      {
         Assert.AreEqual(6, Avatar.ComputeColorIndex("Ada Lovelace"));
         Assert.AreEqual(6, Avatar.ComputeColorIndex("  ada lovelace "));
         Assert.AreEqual(1, Avatar.ComputeColorIndex("plato"));
         Assert.AreEqual(0, Avatar.ComputeColorIndex(null));
         Assert.AreEqual(0, Avatar.ComputeColorIndex(""));
      }
      [TestMethod]
      public void DefaultsAndValidation()
      {
         WpfTestHost.Run(() =>
         {
            var avatar = new Avatar();
            Assert.AreEqual(40, avatar.Size);
            Assert.AreEqual(string.Empty, avatar.DisplayInitials);
            Assert.ThrowsException<ArgumentException>(() => avatar.Size = 0);
            Assert.ThrowsException<ArgumentException>(() => avatar.Size = double.NaN);
            avatar.DisplayName = "Ada Lovelace";
            Assert.AreEqual("AL", avatar.DisplayInitials);
            Assert.AreEqual(6, avatar.ColorIndex);
            avatar.Initials = "XY";
            Assert.AreEqual("XY", avatar.DisplayInitials);
         });
      }
      [TestMethod]
      public void TemplateHasPartsWithAndWithoutAppResources()
      {
         WpfTestHost.Run(() => PartAssert.HasParts(new Avatar { DisplayName = "Ada Lovelace" }, "PART_Image", "PART_Initials", "PART_Person"));
         WpfTestHost.RunWithoutAppResources(() => PartAssert.HasParts(new Avatar(), "PART_Image", "PART_Initials", "PART_Person"));
      }
      [TestMethod]
      public void PartsFollowContentState()
      {
         WpfTestHost.Run(() =>
         {
            var avatar = new Avatar();
            PartAssert.HasParts(avatar, "PART_Image");
            var image = (UIElement)avatar.Template.FindName("PART_Image", avatar);
            var initials = (TextBlock)avatar.Template.FindName("PART_Initials", avatar);
            var person = (UIElement)avatar.Template.FindName("PART_Person", avatar);
            Assert.AreEqual(Visibility.Visible, person.Visibility);
            avatar.DisplayName = "Ada Lovelace";
            Assert.AreEqual(Visibility.Visible, initials.Visibility);
            Assert.AreEqual(Visibility.Collapsed, person.Visibility);
            Assert.AreEqual(16, initials.FontSize, 1e-9);
            avatar.ImageSource = new DrawingImage();
            Assert.AreEqual(Visibility.Visible, image.Visibility);
            Assert.AreEqual(Visibility.Collapsed, initials.Visibility);
            Assert.AreEqual(40, avatar.ActualWidth);
         });
      }
      [TestMethod]
      public void AutomationPeerIsNamedImage()
      {
         WpfTestHost.Run(() =>
         {
            var peer = UIElementAutomationPeer.CreatePeerForElement(new Avatar { DisplayName = "Ada Lovelace" });
            Assert.AreEqual("Ada Lovelace", peer.GetName());
            Assert.AreEqual(AutomationControlType.Image, peer.GetAutomationControlType());
         });
      }
   }
}
