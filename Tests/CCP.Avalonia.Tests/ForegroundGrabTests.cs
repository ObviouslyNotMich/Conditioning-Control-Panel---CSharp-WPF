using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel.Avalonia.Platform;
using ConditioningControlPanel.Avalonia.Views.Windows;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>
/// Parity port of WPF ForegroundGrabTests (commit 0819a0c043, ccp-bugs #1698, row s19-lockcard-foreground):
/// LockCardWindow and BubbleCountResultWindow take the real foreground on show through ForegroundGrab
/// and re-check at ContextIdle, retaking once on a miss while staying quiet after close or panic.
/// </summary>
public sealed class ForegroundGrabTests
{
    private static readonly IntPtr Card = new(0x1234);
    private static readonly IntPtr Discord = new(0x9999);

    [Fact]
    public void CardAlreadyForeground_DoesNothing()
        => Assert.Equal(ForegroundGrab.Step.AlreadyOwned, ForegroundGrab.Plan(Card, Card, 7, 7));

    [Fact]
    public void OtherProcessHoldsKeyboard_BorrowsItsInput()
        => Assert.Equal(ForegroundGrab.Step.BorrowInput, ForegroundGrab.Plan(Discord, Card, 42, 7));

    [Fact]
    public void OurOwnThreadHoldsKeyboard_PlainCallIsEnough()
        => Assert.Equal(ForegroundGrab.Step.Direct, ForegroundGrab.Plan(new IntPtr(0x5555), Card, 7, 7));

    [Fact]
    public void NoForegroundWindow_PlainCallIsEnough()
        => Assert.Equal(ForegroundGrab.Step.Direct, ForegroundGrab.Plan(IntPtr.Zero, Card, 0, 7));

    [Fact]
    public void ZeroTarget_NeverReadsAsOwned()
        => Assert.NotEqual(ForegroundGrab.Step.AlreadyOwned, ForegroundGrab.Plan(IntPtr.Zero, IntPtr.Zero, 0, 7));

    [Fact]
    public void ZeroHandle_TakeRefuses()
        => Assert.False(ForegroundGrab.Take(IntPtr.Zero));

    private static Task WithCardEnv(Action<List<Window>, Action<bool>> body) => AvaloniaTestDispatcher.RunAsync(() =>
    {
        if (Application.Current is null)
            AppBuilder.Configure<global::ConditioningControlPanel.Avalonia.App>()
                .UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                .SetupWithoutStarting();
        var (oldTake, oldOwns) = (ForegroundGrab.TakeOverride, ForegroundGrab.OwnsOverride);
        var (oldNative, oldHas, oldInterval) = (KeyboardReclaim.NativeFocus, KeyboardReclaim.HasKeyboard, KeyboardReclaim.Interval);
        var taken = new List<Window>();
        bool owns = false;
        ForegroundGrab.TakeOverride = w => { taken.Add(w); return owns; };
        ForegroundGrab.OwnsOverride = _ => owns;
        // Keep KeyboardReclaim quiet during synchronous ForegroundGrab checks.
        KeyboardReclaim.HasKeyboard = _ => true;
        KeyboardReclaim.Interval = TimeSpan.FromSeconds(10);
        try { body(taken, v => owns = v); }
        finally
        {
            (ForegroundGrab.TakeOverride, ForegroundGrab.OwnsOverride) = (oldTake, oldOwns);
            (KeyboardReclaim.NativeFocus, KeyboardReclaim.HasKeyboard, KeyboardReclaim.Interval) = (oldNative, oldHas, oldInterval);
            LockCardWindow.ForceCloseAll();
            BubbleCountResultWindow.ForceCloseAll();
            Dispatcher.UIThread.RunJobs();
        }
        return Task.CompletedTask;
    });

    [Fact]
    public Task LockCardShow_TakesForegroundAndRechecksAtContextIdleOnMiss() => WithCardEnv((taken, _) =>
    {
        LockCardWindow.ShowOnAllMonitors("obey", 1, strictMode: false, isTest: true);
        var primary = LockCardWindow.Primary!;
        Assert.Equal(1, taken.Count); // TakeKeyboard on ShowOnAllMonitors
        Assert.All(taken, w => Assert.Same(primary, w));

        // Loaded runs OnShown (takes foreground once); ContextIdle has not run yet.
        Dispatcher.UIThread.RunJobs(DispatcherPriority.Loaded);
        Assert.Equal(2, taken.Count);

        // Drain ContextIdle: since Owns is false, RecheckSoon retakes once.
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(3, taken.Count);
        Assert.All(taken, w => Assert.Same(primary, w));
    });

    [Fact]
    public Task LockCardShow_RecheckSkipsRetakeWhenAlreadyOwned() => WithCardEnv((taken, setOwns) =>
    {
        setOwns(true);
        LockCardWindow.ShowOnAllMonitors("obey", 1, strictMode: false, isTest: true);
        Assert.Equal(1, taken.Count);

        Dispatcher.UIThread.RunJobs(DispatcherPriority.Loaded);
        Assert.Equal(2, taken.Count);

        // ContextIdle sees Owns == true and does not retake.
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(2, taken.Count);
    });

    [Fact]
    public Task LockCardShow_RecheckSkipsRetakeIfPanickedBeforeIdle() => WithCardEnv((taken, _) =>
    {
        LockCardWindow.ShowOnAllMonitors("obey", 1, strictMode: false, isTest: true);
        int onShow = taken.Count;
        Assert.True(onShow >= 1);

        PanicSurfaces.All.Single(s => s.Id == "lock-cards").Stop(null);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(onShow, taken.Count);
        Assert.False(LockCardWindow.IsAnyOpen());
    });

    [Fact]
    public Task BubbleCountAnswer_TakesForegroundAndRechecksAtContextIdleOnMiss() => WithCardEnv((taken, _) =>
    {
        BubbleCountResultWindow.ShowOnAllMonitors(42, strictMode: false, _ => { });
        var primary = Assert.Single(BubbleCountResultWindow.OpenWindows);
        int onShow = taken.Count;
        Assert.True(onShow >= 1, "BubbleCountResultWindow.ShowOnAllMonitors must call ForegroundGrab.Take");
        Assert.All(taken, w => Assert.Same(primary, w));

        Dispatcher.UIThread.RunJobs();
        Assert.Equal(onShow + 1, taken.Count);
        Assert.All(taken, w => Assert.Same(primary, w));
    });

    [Fact]
    public Task BubbleCountAnswer_RecheckSkipsRetakeIfClosedBeforeIdle() => WithCardEnv((taken, _) =>
    {
        BubbleCountResultWindow.ShowOnAllMonitors(42, strictMode: false, _ => { });
        int onShow = taken.Count;
        Assert.True(onShow >= 1);

        BubbleCountResultWindow.ForceCloseAll();
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(onShow, taken.Count);
    });
}
