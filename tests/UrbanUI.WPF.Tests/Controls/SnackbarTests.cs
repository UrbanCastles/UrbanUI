using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class SnackbarTests
   {
      private sealed class CountingCommand : ICommand
      {
         internal int Executed;
         public event EventHandler CanExecuteChanged
         {
            add { }
            remove { }
         }
         public bool CanExecute(object parameter) => true;
         public void Execute(object parameter) => Executed++;
      }
      private static SnackbarHost CreateHost()
      {
         var host = new SnackbarHost();
         PartAssert.HasParts(host, "PART_ItemsHost");
         return host;
      }
      [TestMethod]
      public void DefaultsAreSet()
      {
         WpfTestHost.Run(() =>
         {
            var snackbar = new Snackbar();
            Assert.AreEqual(TimeSpan.FromSeconds(5), snackbar.Duration);
            Assert.IsTrue(snackbar.IsClosable);
            Assert.AreEqual(InfoBarSeverity.Informational, snackbar.Severity);
            var host = new SnackbarHost();
            Assert.AreEqual(3, host.MaxVisible);
            Assert.AreEqual(SnackbarPlacement.BottomCenter, host.Placement);
            Assert.AreEqual(TimeSpan.FromSeconds(5), host.DefaultDuration);
         });
      }
      [TestMethod]
      public void TemplatesHavePartsWithAndWithoutAppResources()
      {
         Action check = () =>
         {
            PartAssert.HasParts(new Snackbar { Title = "T", Message = "M", ActionContent = "Undo" }, "PART_CloseButton", "PART_ActionButton");
            CreateHost();
         };
         WpfTestHost.Run(check);
         WpfTestHost.RunWithoutAppResources(check);
      }
      [TestMethod]
      public void MaxVisibleIsCoercedToAtLeastOne()
      {
         WpfTestHost.Run(() =>
         {
            var host = new SnackbarHost { MaxVisible = 0 };
            Assert.AreEqual(1, host.MaxVisible);
            host.MaxVisible = -5;
            Assert.AreEqual(1, host.MaxVisible);
         });
      }
      [TestMethod]
      public void ExtraSnackbarsQueueInOrderAndAppearAsOthersClose()
      {
         WpfTestHost.Run(() =>
         {
            SnackbarHost host = CreateHost();
            host.MaxVisible = 2;
            Snackbar a = host.Show("A", "a");
            Snackbar b = host.Show("B", "b");
            Snackbar c = host.Show("C", "c");
            Snackbar d = host.Show("D", "d");
            Assert.AreEqual(2, host.VisibleCount);
            Assert.AreEqual(2, host.QueuedCount);
            CollectionAssert.AreEqual(new[] { c, d }, host.QueuedSnackbars);
            a.Close();
            CollectionAssert.AreEqual(new[] { b, c }, new List<Snackbar>(host.VisibleSnackbars));
            Assert.AreEqual(1, host.QueuedCount);
            b.Close();
            CollectionAssert.AreEqual(new[] { c, d }, new List<Snackbar>(host.VisibleSnackbars));
            Assert.AreEqual(0, host.QueuedCount);
         });
      }
      [TestMethod]
      public void VisibleSnackbarsAreInTheItemsPanel()
      {
         WpfTestHost.Run(() =>
         {
            SnackbarHost host = CreateHost();
            Snackbar a = host.Show("A", "a");
            host.Show("B", "b");
            var panel = (Panel)host.Template.FindName("PART_ItemsHost", host);
            Assert.AreEqual(2, panel.Children.Count);
            a.Close();
            Assert.AreEqual(1, panel.Children.Count);
         });
      }
      [TestMethod]
      public void RaisingMaxVisibleShowsQueuedSnackbars()
      {
         WpfTestHost.Run(() =>
         {
            SnackbarHost host = CreateHost();
            host.MaxVisible = 1;
            host.Show("A", "a");
            host.Show("B", "b");
            Assert.AreEqual(1, host.QueuedCount);
            host.MaxVisible = 2;
            Assert.AreEqual(0, host.QueuedCount);
            Assert.AreEqual(2, host.VisibleCount);
         });
      }
      [TestMethod]
      public void ClosedReasonsAreReported()
      {
         WpfTestHost.Run(() =>
         {
            SnackbarHost host = CreateHost();
            var reasons = new List<SnackbarCloseReason>();
            foreach (Action<Snackbar> close in new Action<Snackbar>[]
            {
               s => s.OnTimeout(),
               s => s.Close(),
               s => s.CloseCore(SnackbarCloseReason.CloseButton),
               s => s.InvokeAction()
            })
            {
               Snackbar snackbar = host.Show("T", "M");
               snackbar.Closed += (s, e) => reasons.Add(e.Reason);
               close(snackbar);
            }
            CollectionAssert.AreEqual(
               new[] { SnackbarCloseReason.Timeout, SnackbarCloseReason.Programmatic, SnackbarCloseReason.CloseButton, SnackbarCloseReason.Action },
               reasons);
            Assert.AreEqual(0, host.VisibleCount);
         });
      }
      [TestMethod]
      public void ActionRunsTheCommandAndCloses()
      {
         WpfTestHost.Run(() =>
         {
            SnackbarHost host = CreateHost();
            var command = new CountingCommand();
            Snackbar snackbar = host.Show(new Snackbar { Title = "T", ActionContent = "Undo", ActionCommand = command });
            SnackbarCloseReason? reason = null;
            snackbar.Closed += (s, e) => reason = e.Reason;
            snackbar.InvokeAction();
            Assert.AreEqual(1, command.Executed);
            Assert.AreEqual(SnackbarCloseReason.Action, reason);
         });
      }
      [TestMethod]
      public void ClosingTwiceRaisesClosedOnce()
      {
         WpfTestHost.Run(() =>
         {
            SnackbarHost host = CreateHost();
            Snackbar snackbar = host.Show("T", "M");
            int closed = 0;
            snackbar.Closed += (s, e) => closed++;
            snackbar.Close();
            snackbar.Close();
            snackbar.OnTimeout();
            Assert.AreEqual(1, closed);
         });
      }
      [TestMethod]
      public void CloseAllClosesVisibleAndQueued()
      {
         WpfTestHost.Run(() =>
         {
            SnackbarHost host = CreateHost();
            host.MaxVisible = 1;
            var reasons = new List<SnackbarCloseReason>();
            for (int i = 0; i < 3; i++)
            {
               host.Show(new Snackbar { Title = "T" + i }).Closed += (s, e) => reasons.Add(e.Reason);
            }
            host.CloseAll();
            Assert.AreEqual(0, host.VisibleCount);
            Assert.AreEqual(0, host.QueuedCount);
            Assert.AreEqual(3, reasons.Count);
            Assert.IsTrue(reasons.TrueForAll(r => r == SnackbarCloseReason.Programmatic));
         });
      }
      [TestMethod]
      public void TimerRunsForFiniteDurationOnly()
      {
         WpfTestHost.Run(() =>
         {
            SnackbarHost host = CreateHost();
            Snackbar finite = host.Show("T", "M");
            Snackbar sticky = host.Show("T", "M", InfoBarSeverity.Informational, Timeout.InfiniteTimeSpan);
            Assert.IsTrue(finite.IsTimerRunning);
            Assert.IsFalse(sticky.IsTimerRunning);
            finite.Close();
            Assert.IsFalse(finite.IsTimerRunning);
         });
      }
      [TestMethod]
      public void ShowUsesDefaultDurationWhenNoneIsPassed()
      {
         WpfTestHost.Run(() =>
         {
            SnackbarHost host = CreateHost();
            host.DefaultDuration = TimeSpan.FromSeconds(9);
            Assert.AreEqual(TimeSpan.FromSeconds(9), host.Show("T", "M").Duration);
            Assert.AreEqual(TimeSpan.FromSeconds(2), host.Show("T", "M", InfoBarSeverity.Success, TimeSpan.FromSeconds(2)).Duration);
         });
      }
      [TestMethod]
      public void ShowRejectsInvalidArguments()
      {
         WpfTestHost.Run(() =>
         {
            SnackbarHost host = CreateHost();
            Assert.ThrowsException<ArgumentNullException>(() => host.Show((Snackbar)null));
            Assert.ThrowsException<ArgumentException>(() => host.Show(string.Empty, null));
            Snackbar shown = host.Show("T", "M");
            Assert.ThrowsException<InvalidOperationException>(() => host.Show(shown));
         });
      }
      [TestMethod]
      public void DurationRejectsZeroAndNegative()
      {
         WpfTestHost.Run(() =>
         {
            var snackbar = new Snackbar();
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => snackbar.Duration = TimeSpan.Zero);
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => snackbar.Duration = TimeSpan.FromSeconds(-1));
            snackbar.Duration = Timeout.InfiniteTimeSpan;
            Assert.AreEqual(Timeout.InfiniteTimeSpan, snackbar.Duration);
         });
      }
      [TestMethod]
      public void AutomationPeerNamesTitleAndMessage()
      {
         WpfTestHost.Run(() =>
         {
            var peer = UIElementAutomationPeer.CreatePeerForElement(new Snackbar { Title = "Saved", Message = "Done" });
            Assert.AreEqual("Saved: Done", peer.GetName());
            Assert.AreEqual(AutomationControlType.StatusBar, peer.GetAutomationControlType());
         });
      }
   }
}
