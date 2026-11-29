using System;
using System.Threading.Tasks;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class ContentDialogTests
   {
      private static ContentDialogHost CreateHost()
      {
         var host = new ContentDialogHost { Content = new Grid() };
         PartAssert.HasParts(host, "PART_DialogLayer", "PART_ContentHost");
         return host;
      }
      private static T Await<T>(Task<T> task)
      {
         if (!task.IsCompleted)
         {
            Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
            var frame = new DispatcherFrame();
            var timeout = new DispatcherTimer(DispatcherPriority.Normal, dispatcher) { Interval = TimeSpan.FromSeconds(5) };
            timeout.Tick += (s, e) => frame.Continue = false;
            timeout.Start();
            task.ContinueWith(t => dispatcher.BeginInvoke(new Action(() => frame.Continue = false)), TaskScheduler.Default);
            Dispatcher.PushFrame(frame);
            timeout.Stop();
         }
         Assert.IsTrue(task.IsCompleted, "The dialog task did not complete.");
         return task.Result;
      }
      [TestMethod]
      public void DefaultsAreSet()
      {
         WpfTestHost.Run(() =>
         {
            var dialog = new ContentDialog();
            Assert.AreEqual(ContentDialogButton.None, dialog.DefaultButton);
            Assert.IsTrue(dialog.IsPrimaryButtonEnabled);
            Assert.IsTrue(dialog.IsSecondaryButtonEnabled);
            Assert.AreEqual(548, dialog.DialogMaxWidth);
            Assert.AreEqual(320, dialog.DialogMinWidth);
            Assert.IsFalse(dialog.IsOpen);
         });
      }
      [TestMethod]
      public void TemplatesHavePartsWithAndWithoutAppResources()
      {
         Action check = () =>
         {
            CreateHost();
            PartAssert.HasParts(new ContentDialog { Title = "T", PrimaryButtonText = "OK" }, "PART_PrimaryButton", "PART_SecondaryButton", "PART_CloseButton");
         };
         WpfTestHost.Run(check);
         WpfTestHost.RunWithoutAppResources(check);
      }
      [TestMethod]
      public void ShowAsyncOpensInTheHostAndHideCompletesWithNone()
      {
         WpfTestHost.Run(() =>
         {
            ContentDialogHost host = CreateHost();
            var dialog = new ContentDialog { Title = "T", CloseButtonText = "Close" };
            ContentDialogResult? closedResult = null;
            bool opened = false;
            dialog.Opened += (s, e) => opened = true;
            dialog.Closed += (s, e) => closedResult = e.Result;
            Task<ContentDialogResult> task = dialog.ShowAsync(host);
            Assert.IsTrue(opened);
            Assert.IsTrue(dialog.IsOpen);
            Assert.IsTrue(host.IsDialogOpen);
            Assert.AreSame(dialog, host.CurrentDialog);
            Assert.IsFalse(host.ContentHost.IsHitTestVisible);
            var layer = (Grid)host.Template.FindName("PART_DialogLayer", host);
            Assert.AreEqual(System.Windows.Visibility.Visible, layer.Visibility);
            Assert.IsTrue(layer.Children.Contains(dialog));
            Assert.IsFalse(task.IsCompleted);
            dialog.Hide();
            Assert.AreEqual(ContentDialogResult.None, Await(task));
            Assert.AreEqual(ContentDialogResult.None, closedResult);
            Assert.IsFalse(dialog.IsOpen);
            Assert.IsFalse(host.IsDialogOpen);
            Assert.IsTrue(host.ContentHost.IsHitTestVisible);
            Assert.AreEqual(System.Windows.Visibility.Collapsed, layer.Visibility);
            Assert.AreEqual(0, layer.Children.Count);
         });
      }
      [TestMethod]
      public void SecondDialogOnTheSameHostThrows()
      {
         WpfTestHost.Run(() =>
         {
            ContentDialogHost host = CreateHost();
            var first = new ContentDialog();
            Task<ContentDialogResult> task = first.ShowAsync(host);
            Assert.ThrowsException<InvalidOperationException>(() => new ContentDialog().ShowAsync(host));
            Assert.ThrowsException<InvalidOperationException>(() => first.ShowAsync(host));
            first.Hide();
            Await(task);
            var second = new ContentDialog();
            Task<ContentDialogResult> secondTask = second.ShowAsync(host);
            second.Hide();
            Await(secondTask);
         });
      }
      [TestMethod]
      public void CancellingPrimaryButtonClickKeepsTheDialogOpen()
      {
         WpfTestHost.Run(() =>
         {
            ContentDialogHost host = CreateHost();
            var dialog = new ContentDialog { PrimaryButtonText = "Save" };
            dialog.PrimaryButtonClick += (s, e) => e.Cancel = true;
            Task<ContentDialogResult> task = dialog.ShowAsync(host);
            dialog.InvokePrimary();
            Assert.IsTrue(dialog.IsOpen);
            Assert.IsFalse(task.IsCompleted);
            dialog.Hide();
            Assert.AreEqual(ContentDialogResult.None, Await(task));
         });
      }
      [TestMethod]
      public void PrimaryAndSecondaryButtonsCompleteWithTheirResults()
      {
         WpfTestHost.Run(() =>
         {
            ContentDialogHost host = CreateHost();
            var primary = new ContentDialog { PrimaryButtonText = "Save" };
            Task<ContentDialogResult> task = primary.ShowAsync(host);
            primary.InvokePrimary();
            Assert.AreEqual(ContentDialogResult.Primary, Await(task));
            var secondary = new ContentDialog { SecondaryButtonText = "Skip" };
            task = secondary.ShowAsync(host);
            secondary.InvokeSecondary();
            Assert.AreEqual(ContentDialogResult.Secondary, Await(task));
            var close = new ContentDialog { CloseButtonText = "Close" };
            task = close.ShowAsync(host);
            close.InvokeClose();
            Assert.AreEqual(ContentDialogResult.None, Await(task));
         });
      }
      [TestMethod]
      public void CancellingClosingKeepsTheDialogOpen()
      {
         WpfTestHost.Run(() =>
         {
            ContentDialogHost host = CreateHost();
            var dialog = new ContentDialog { PrimaryButtonText = "Save" };
            bool cancel = true;
            dialog.Closing += (s, e) => e.Cancel = cancel;
            Task<ContentDialogResult> task = dialog.ShowAsync(host);
            dialog.InvokePrimary();
            Assert.IsTrue(dialog.IsOpen);
            cancel = false;
            dialog.InvokePrimary();
            Assert.AreEqual(ContentDialogResult.Primary, Await(task));
         });
      }
      [TestMethod]
      public void EscapeClosesWithNone()
      {
         WpfTestHost.Run(() =>
         {
            ContentDialogHost host = CreateHost();
            var dialog = new ContentDialog { PrimaryButtonText = "Save" };
            Task<ContentDialogResult> task = dialog.ShowAsync(host);
            Assert.IsTrue(dialog.HandleKey(Key.Escape, ModifierKeys.None));
            Assert.AreEqual(ContentDialogResult.None, Await(task));
         });
      }
      [TestMethod]
      public void EnterInvokesTheDefaultButton()
      {
         WpfTestHost.Run(() =>
         {
            ContentDialogHost host = CreateHost();
            var dialog = new ContentDialog { PrimaryButtonText = "Save", SecondaryButtonText = "Skip", DefaultButton = ContentDialogButton.Secondary };
            int primaryClicks = 0;
            int secondaryClicks = 0;
            dialog.PrimaryButtonClick += (s, e) => primaryClicks++;
            dialog.SecondaryButtonClick += (s, e) => secondaryClicks++;
            Task<ContentDialogResult> task = dialog.ShowAsync(host);
            Assert.IsTrue(dialog.HandleKey(Key.Enter, ModifierKeys.None));
            Assert.AreEqual(ContentDialogResult.Secondary, Await(task));
            Assert.AreEqual(0, primaryClicks);
            Assert.AreEqual(1, secondaryClicks);
         });
      }
      [TestMethod]
      public void EnterWithoutDefaultButtonIsNotHandled()
      {
         WpfTestHost.Run(() =>
         {
            ContentDialogHost host = CreateHost();
            var dialog = new ContentDialog { PrimaryButtonText = "Save" };
            Task<ContentDialogResult> task = dialog.ShowAsync(host);
            Assert.IsFalse(dialog.HandleKey(Key.Enter, ModifierKeys.None));
            Assert.IsTrue(dialog.IsOpen);
            dialog.Hide();
            Await(task);
         });
      }
      [TestMethod]
      public void ShowAsyncWithoutAnyHostThrows()
      {
         WpfTestHost.Run(() =>
         {
            Assert.ThrowsException<InvalidOperationException>(() => new ContentDialog().ShowAsync());
            Assert.ThrowsException<ArgumentNullException>(() => new ContentDialog().ShowAsync((ContentDialogHost)null));
            Assert.ThrowsException<ArgumentNullException>(() => new ContentDialog().ShowAsync((System.Windows.Window)null));
         });
      }
      [TestMethod]
      public void UrbanWindowTemplateExposesTheDialogHostAndResolvesIt()
      {
         WpfTestHost.Run(() =>
         {
            var window = new UrbanWindow();
            try
            {
               window.ApplyTemplate();
               Assert.IsNotNull(window.DialogHost);
               Assert.IsNotNull(window.Template.FindName("PART_DialogHost", window));
               var dialog = new ContentDialog { CloseButtonText = "Close" };
               Task<ContentDialogResult> task = dialog.ShowAsync(window);
               Assert.IsTrue(window.DialogHost.IsDialogOpen);
               dialog.Hide();
               Assert.AreEqual(ContentDialogResult.None, Await(task));
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void WindowContentHostIsFoundWhenTheWindowIsNotAnUrbanWindow()
      {
         WpfTestHost.Run(() =>
         {
            var host = new ContentDialogHost { Content = new Grid() };
            var window = new System.Windows.Window { Content = host };
            try
            {
               var dialog = new ContentDialog();
               Task<ContentDialogResult> task = dialog.ShowAsync(window);
               Assert.IsTrue(host.IsDialogOpen);
               dialog.Hide();
               Await(task);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void AutomationPeerIsAWindowNamedFromTitle()
      {
         WpfTestHost.Run(() =>
         {
            var peer = UIElementAutomationPeer.CreatePeerForElement(new ContentDialog { Title = "Delete file" });
            Assert.AreEqual("Delete file", peer.GetName());
            Assert.AreEqual(AutomationControlType.Window, peer.GetAutomationControlType());
         });
      }
   }
}
