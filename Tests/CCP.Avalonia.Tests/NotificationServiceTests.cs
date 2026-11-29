using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel.Avalonia.Helpers;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>Stacking, expiry, action invoke and dismiss of the ported WPF corner toasts.</summary>
public sealed class NotificationServiceTests
{
    [Fact]
    public async Task ToastsQueueStackExpireAndInvokeTheirAction()
    {
        await AvaloniaTestDispatcher.RunAsync(async () =>
        {
            if (Application.Current is null)
                global::ConditioningControlPanel.Avalonia.Program.BuildAvaloniaApp()
                    .UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                    .SetupWithoutStarting();

            var service = new NotificationService();
            var host = new StackPanel();
            var window = new Window { Width = 600, Height = 400, Content = host };
            window.Show();

            // Fired before the host exists: replayed on attach, in order (WPF AttachHost).
            service.Show("first", NotificationType.Info, TimeSpan.FromMilliseconds(150));
            Assert.Empty(host.Children);
            service.AttachHost(host);
            var invoked = 0;
            service.Show("second", NotificationType.Warning, TimeSpan.FromSeconds(30), "See tiers", () => invoked++);
            service.Show("third", NotificationType.Error, TimeSpan.FromSeconds(30));
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(new[] { "first", "second", "third" }, host.Children.Select(Message));
            Assert.Equal(Color.Parse("#FFB347"), ((SolidColorBrush)((Border)host.Children[1]).BorderBrush!).Color);

            // Expiry: 150 ms display + 220 ms fade-out removes the first toast only.
            await Task.Delay(600);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(new[] { "second", "third" }, host.Children.Select(Message));

            // Action button runs the callback once and the toast leaves; × dismisses the other.
            Find(host.Children[0], "ToastAction").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Find(host.Children[1], "ToastDismiss").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(1, invoked);
            await Task.Delay(400);
            Dispatcher.UIThread.RunJobs();
            Assert.Empty(host.Children);
            window.Close();
        });
    }

    [Fact]
    public async Task PreAttachToastsReplayStaggeredAndNewToastsWaitTheirTurn()
    {
        await AvaloniaTestDispatcher.RunAsync(async () =>
        {
            if (Application.Current is null)
                global::ConditioningControlPanel.Avalonia.Program.BuildAvaloniaApp()
                    .UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                    .SetupWithoutStarting();

            var service = new NotificationService { RemoveLater = (a, _) => a() };
            var host = new StackPanel();
            var window = new Window { Width = 600, Height = 400, Content = host };
            window.Show();
            try
            {
                // Two toasts raised before the window loads (ccp-bugs #1688).
                service.Show("one", NotificationType.Info, TimeSpan.FromSeconds(30));
                service.Show("two", NotificationType.Info, TimeSpan.FromSeconds(30));
                Assert.Empty(host.Children);

                // Attach replays only the first toast immediately; the rest wait on the 900 ms gap.
                service.AttachHost(host);
                Dispatcher.UIThread.RunJobs();
                Assert.Equal(new[] { "one" }, host.Children.Select(Message));

                // A toast raised while the backlog drains waits its turn behind "two".
                service.Show("three", NotificationType.Warning, TimeSpan.FromSeconds(30));
                Dispatcher.UIThread.RunJobs();
                Assert.Equal(new[] { "one" }, host.Children.Select(Message));

                // Pump until all three have replayed in order.
                var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(6);
                while (host.Children.Count < 3 && DateTime.UtcNow < deadline)
                {
                    await Task.Delay(50);
                    Dispatcher.UIThread.RunJobs();
                }
                Assert.Equal(new[] { "one", "two", "three" }, host.Children.Select(Message));

                // Once drained, a new toast appears immediately without waiting for another replay tick.
                service.Show("four", NotificationType.Success, TimeSpan.FromSeconds(30));
                Dispatcher.UIThread.RunJobs();
                Assert.Equal(new[] { "one", "two", "three", "four" }, host.Children.Select(Message));
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public async Task QueuedStickyToastsDeduplicateWhileDraining()
    {
        await AvaloniaTestDispatcher.RunAsync(async () =>
        {
            if (Application.Current is null)
                global::ConditioningControlPanel.Avalonia.Program.BuildAvaloniaApp()
                    .UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                    .SetupWithoutStarting();

            var key = "stagger-sticky-" + Guid.NewGuid();
            var service = new NotificationService { RemoveLater = (a, _) => a() };
            var host = new StackPanel();
            var window = new Window { Width = 600, Height = 400, Content = host };
            window.Show();
            try
            {
                service.Show("first", NotificationType.Info, TimeSpan.FromSeconds(30));
                service.ShowSticky(key, "sticky-once", NotificationType.Info);
                service.ShowSticky(key, "sticky-dup-before-attach", NotificationType.Info);

                service.AttachHost(host);
                Dispatcher.UIThread.RunJobs();
                Assert.Equal(new[] { "first" }, host.Children.Select(Message));

                // Another sticky with the same key while draining must not enqueue a duplicate.
                service.ShowSticky(key, "sticky-dup-while-draining", NotificationType.Info);
                service.Show("after-sticky", NotificationType.Info, TimeSpan.FromSeconds(30));

                var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(6);
                while (host.Children.Count < 3 && DateTime.UtcNow < deadline)
                {
                    await Task.Delay(50);
                    Dispatcher.UIThread.RunJobs();
                }
                Assert.Equal(new[] { "first", "sticky-once", "after-sticky" }, host.Children.Select(Message));
            }
            finally
            {
                ConditioningControlPanel.CoreSettings.Current.DismissedNotificationKeys.Remove(key);
                window.Close();
            }
        });
    }

    private static string Message(Control toast) =>
        ((TextBlock)((Grid)((Border)toast).Child!).Children[0]).Text!;

    private static Button Find(Control toast, string name) =>
        ((Grid)((Border)toast).Child!).Children.OfType<StackPanel>().Single().Children.OfType<Button>().Single(c => c.Name == name);
}
