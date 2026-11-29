using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Controls;
using ConditioningControlPanel.Avalonia.Controls.Super;
using ConditioningControlPanel.Avalonia.Helpers;
using ConditioningControlPanel.Avalonia.Views.Controls.Studio;
using ConditioningControlPanel.Avalonia.Views.Features;
using ConditioningControlPanel.Avalonia.Views.Windows;
using ConditioningControlPanel.Localization;
using ConditioningControlPanel.Models;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.Super;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>The gold V2 box (WPF Controls/SuperBox.cs): star, tier refusal, weekly try, panic, placement.</summary>
public sealed class SuperBoxTests
{
    /// <summary>Runs <paramref name="body"/> on a shown box with isolated settings, tier and preview state.</summary>
    private static void WithBox(SuperEffect effect, bool premium, Action<SuperBox, SettingsService, Func<int>> body, bool hosted = true) => AvaloniaTestDispatcher.Run(() =>
    {
        ShellTestPlatform.Ensure();
        var language = LocalizationManager.Instance.CurrentLanguage;
        var endedByPanic = SuperPreview.EndedByPanic;
        LocalizationManager.Instance.SetLanguage("en");
        var provider = CoreSettings.ServiceProvider;
        var hasPremium = CoreEntitlement.HasPremiumProvider;
        var denied = CoreEntitlement.ShowDeniedHandler;
        var trying = SuperAccess.TryingProvider;
        var all = Environment.GetEnvironmentVariable("CCP_SUPER_ALL");
        var hostedBefore = SuperBox.HostedOnThisHead.ToArray();
        var service = new SettingsService();
        int refusals = 0;
        Window? window = null;
        try
        {
            Environment.SetEnvironmentVariable("CCP_SUPER_ALL", null);
            CoreSettings.ServiceProvider = () => service;
            CoreEntitlement.HasPremiumProvider = () => premium;
            CoreEntitlement.ShowDeniedHandler = _ => refusals++;
            SuperAccess.TryingProvider = () => SuperPreview.Trying;
            SuperBox.HostedOnThisHead.Clear();
            if (hosted) SuperBox.HostedOnThisHead.Add(effect);
            typeof(AppSettings).GetProperty(SuperBase.SettingFor(effect))!.SetValue(service.Current, true);
            var box = new SuperBox { Kind = effect };
            window = new Window { Content = box, Width = 600, Height = 300 };
            window.Show();
            Dispatcher.UIThread.RunJobs();
            body(box, service, () => refusals);
        }
        finally
        {
            SuperPreview.End(panic: false);
            typeof(SuperPreview).GetProperty(nameof(SuperPreview.EndedByPanic))!.SetValue(null, endedByPanic);   // End while idle leaves it as the last test set it
            window?.Close();
            LocalizationManager.Instance.SetLanguage(language);
            SuperBox.HostedOnThisHead.Clear();
            SuperBox.HostedOnThisHead.UnionWith(hostedBefore);
            SuperAccess.TryingProvider = trying;
            CoreEntitlement.HasPremiumProvider = hasPremium;
            CoreEntitlement.ShowDeniedHandler = denied;
            CoreSettings.ServiceProvider = provider;
            Environment.SetEnvironmentVariable("CCP_SUPER_ALL", all);
            service.SealForReset();
        }
    });

    private static void Click(Button b) => b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    [Fact]
    public void TheEffectsThatDrawHereAreHosted()
    {
        Assert.Contains(SuperEffect.Creep, SuperBox.HostedOnThisHead);       // Steam on the tint windows
        Assert.Contains(SuperEffect.Afterglow, SuperBox.HostedOnThisHead);   // the Afterglow line
        Assert.Contains(SuperEffect.FlickerDeck, SuperBox.HostedOnThisHead); // the cards on the flash windows
    }

    [Fact]
    public void AHostedStarStaysLockedForAFreeAccount() => WithBox(SuperEffect.Afterglow, premium: false, (box, _, _) =>
    {
        if (SuperPreview.ThisWeek == SuperEffect.Afterglow) return;   // this week's free try lights it by design
        Assert.False(box.IsLit);
        Assert.False(box.StarLit);
        Assert.False(SuperAccess.IsOn(SuperEffect.Afterglow));
    });

    private static string[] CornerTexts(SuperBox box) => box.Corner.GetLogicalDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToArray();

    [Fact]
    public void StarTogglesAccessForUnlockedTier() => WithBox(SuperEffect.Scrawl, premium: true, (box, _, refusals) =>
    {
        Assert.True(box.IsLit);
        Assert.True(box.StarLit);
        Click(box.Star);
        Assert.False(SuperAccess.IsSwitchedOn(SuperEffect.Scrawl));
        Assert.False(box.StarLit);
        Click(box.Star);
        Assert.True(SuperAccess.IsSwitchedOn(SuperEffect.Scrawl));
        Assert.True(box.StarLit);
        Assert.Equal(0, refusals());
        Assert.Empty(box.Corner.Children); // a supporter gets no try corner
    });

    [Fact]
    public void LockedTierRoutesToDoorAndDoesNotSwitch() => WithBox(Locked(), premium: false, (box, service, refusals) =>
    {
        Assert.False(box.IsLit);
        Click(box.Star);
        Assert.Equal(1, refusals());
        Assert.Empty(service.Current.SuperModes);
        Assert.False(box.StarLit);
        Assert.Contains(Loc.Get("super_get_basic"), CornerTexts(box));
    });

    /// <summary>Not this week's effect, so a free account has no try for it.</summary>
    private static SuperEffect Locked() => SuperPreview.ThisWeek == SuperEffect.Scrawl ? SuperEffect.Creep : SuperEffect.Scrawl;

    [Fact]
    public void TryStartsOnceAWeekShowsCountdownAndPanicEndsIt() => WithBox(SuperPreview.ThisWeek, premium: false, (box, service, _) =>
    {
        var effect = box.Kind;
        var tryChip = Assert.Single(box.Corner.Children.OfType<Button>());
        Assert.Contains(Loc.Get("super_try"), CornerTexts(box));
        Click(tryChip);
        Assert.Equal(effect, SuperPreview.Trying);
        Assert.Equal(SuperPreviewRule.WeekIndex(ServerClock.UtcNow), service.Current.SuperPreviewUsedWeek);
        Assert.True(box.IsLit);
        Assert.Equal(Loc.GetF("super_try_left", 10), box.RingText);

        PanicSurfaces.All.Single(s => s.Id == "super-preview").Stop(null);
        Assert.Null(SuperPreview.Trying);
        Assert.True(SuperPreview.EndedByPanic);
        Assert.False(box.IsLit);
        Assert.Null(box.RingText);
        // Spent for the week: no second try, the corner says when it comes back.
        Assert.False(SuperPreview.TryStart(effect));
        Assert.Contains(Loc.Get("super_back_monday"), CornerTexts(box));
        Assert.DoesNotContain(Loc.Get("super_try"), CornerTexts(box));
    });

    /// <summary>WPF MainWindow.xaml.cs:1635: a press a lock card consumes still ends the try.</summary>
    [Fact]
    public void PanicPressSpentOnALockCardStillEndsTheTry() => WithBox(SuperPreview.ThisWeek, premium: false, (box, service, _) =>
    {
        service.Current.PanicKeyEnabled = true;
        service.Current.PanicKey = "F8";
        var shell = new MainShellWindow();
        try
        {
            Assert.True(SuperPreview.TryStart(box.Kind));
            LockCardWindow.ShowOnAllMonitors("good girl", 1, strictMode: true);
            Assert.True(LockCardWindow.IsAnyOpen());
            shell.HandlePanicKeyPress(new DateTime(2026, 1, 1, 12, 0, 0));
            Assert.False(LockCardWindow.IsAnyOpen()); // the press stopped at the lock-card rung
            Assert.Null(SuperPreview.Trying);
            Assert.True(SuperPreview.EndedByPanic);
        }
        finally
        {
            LockCardWindow.ForceCloseAll();
            shell.Close();
        }
    });

    /// <summary>No lane runs the effect on this head: the star and the weekly try stay off, nothing is spent.</summary>
    [Fact]
    public void UnhostedEffectNeverSpendsTheTry() => WithBox(SuperPreview.ThisWeek, premium: false, (box, service, refusals) =>
    {
        Assert.False(box.Star.IsEnabled);
        box.OnStarPressed();
        Assert.Equal(0, refusals());
        Assert.False(box.StarLit);
        Assert.DoesNotContain(Loc.Get("super_try"), CornerTexts(box));
        Assert.Contains(Loc.Get("super_get_basic"), CornerTexts(box));
        Assert.Equal(SuperPreviewRule.NeverUsed, service.Current.SuperPreviewUsedWeek);
    }, hosted: false);

    [Fact]
    public void BoxSitsOnAllEightFeaturePages() => AvaloniaTestDispatcher.Run(() =>
    {
        ShellTestPlatform.Ensure();
        foreach (var (page, effect) in new (Func<Control>, SuperEffect)[]
        {
            (() => new FlashFeatureControl(), SuperEffect.FlickerDeck),
            (() => new BubblePopFeatureControl(), SuperEffect.InnerBloom),
            (() => new SpiralFeatureControl(), SuperEffect.Vortex),
            (() => new PinkFilterFeatureControl(), SuperEffect.Creep),
            (() => new SubliminalFeatureControl(), SuperEffect.Afterglow),
            (() => new BouncingTextFeatureControl(), SuperEffect.Scrawl),
            (() => new VideoFeatureControl(), SuperEffect.LightsDown),
            (() => new BrainDrainFeatureControl(), SuperEffect.Undertow),
        })
        {
            var control = page();
            var box = Assert.Single(control.GetLogicalDescendants().OfType<SuperBox>());
            Assert.Equal(effect, box.Kind);
        }
    });

    [Fact]
    public void SupporterSignSheenArmsOnLoadedAndStopsOnUnloaded()
    {
        WithBox(Locked(), premium: false, (box, service, _) =>
        {
            service.Current.MotionLevel = MotionLevel.Full;
            service.Current.PerformanceMode = false;
            service.Current.AutoPerformanceMode = false;
            service.Current.GentleVisuals = false;
            AmbientFxCanvas.Env.RaiseMotionGateChanged();

            Assert.True(box.SheenArmed);
            Assert.NotNull(box.SheenInterval);
            Assert.InRange(box.SheenInterval!.Value.TotalSeconds,
                SuperChromeJuice.SheenMinDelay,
                SuperChromeJuice.SheenMinDelay + SuperChromeJuice.SheenSpread);
            Assert.False(box.Sheen.IsVisible);
            var mask = Assert.IsType<VisualBrush>(box.Sheen.OpacityMask);
            Assert.Same(box.Sign, mask.Visual);

            // Hiding the box parks the sheen timer; showing it again re-arms.
            box.IsVisible = false;
            Assert.False(box.SheenArmed);
            Assert.False(box.SheenSweeping);
            box.IsVisible = true;
            Assert.True(box.SheenArmed);

            // Unloading tears down both the scheduling timer and any active sweep.
            box.OnSheenTick();
            Assert.True(box.SheenSweeping);
            var window = Assert.IsType<Window>(box.Parent);
            window.Content = null;
            Dispatcher.UIThread.RunJobs();
            Assert.False(box.SheenArmed);
            Assert.False(box.SheenSweeping);
            Assert.False(box.Sheen.IsVisible);
            Assert.DoesNotContain(BeatLoop.Running, loop => ReferenceEquals(loop.Owner, box.Sheen));
        });

        // A supporter account hides the sign, so no sheen timer runs and ticks are ignored.
        WithBox(SuperEffect.Scrawl, premium: true, (box, service, _) =>
        {
            service.Current.MotionLevel = MotionLevel.Full;
            service.Current.PerformanceMode = false;
            service.Current.AutoPerformanceMode = false;
            service.Current.GentleVisuals = false;
            AmbientFxCanvas.Env.RaiseMotionGateChanged();

            Assert.False(box.SheenArmed);
            box.OnSheenTick();
            Assert.False(box.SheenSweeping);
            Assert.False(box.Sheen.IsVisible);
        });
    }

    [Fact]
    public void SupporterSignSheenRespectsMotionAndAmbientGates() => WithBox(Locked(), premium: false, (box, service, _) =>
    {
        var oldTime = BeatLoop.Time;
        var time = new SteppedTime();
        BeatLoop.Time = time;
        try
        {
            service.Current.AutoPerformanceMode = false;
            service.Current.GentleVisuals = false;

            // MotionLevel.Off blocks arming and sweep.
            service.Current.MotionLevel = MotionLevel.Off;
            service.Current.PerformanceMode = false;
            AmbientFxCanvas.Env.RaiseMotionGateChanged();
            Assert.Equal(MotionLevel.Off, AmbientFxCanvas.Env.Level);
            Assert.False(box.SheenArmed);
            box.OnSheenTick();
            box.PlaySheen();
            Assert.False(box.SheenSweeping);
            Assert.False(box.Sheen.IsVisible);

            // Reduced motion disables AllowAmbientLoops -> blocked.
            service.Current.MotionLevel = MotionLevel.Reduced;
            AmbientFxCanvas.Env.RaiseMotionGateChanged();
            Assert.False(AmbientFxCanvas.Env.AllowAmbientLoops);
            Assert.False(box.SheenArmed);
            box.OnSheenTick();
            Assert.False(box.SheenSweeping);
            Assert.False(box.Sheen.IsVisible);

            // Full motion with PerformanceMode disables AllowAmbientLoops -> blocked.
            service.Current.MotionLevel = MotionLevel.Full;
            service.Current.PerformanceMode = true;
            AmbientFxCanvas.Env.RaiseMotionGateChanged();
            Assert.False(AmbientFxCanvas.Env.AllowAmbientLoops);
            Assert.False(box.SheenArmed);
            box.OnSheenTick();
            Assert.False(box.SheenSweeping);
            Assert.False(box.Sheen.IsVisible);

            // Full motion + AllowAmbientLoops -> arms and sweeps on tick.
            service.Current.PerformanceMode = false;
            AmbientFxCanvas.Env.RaiseMotionGateChanged();
            Assert.True(AmbientFxCanvas.Env.AllowAmbientLoops);
            Assert.True(box.SheenArmed);
            box.OnSheenTick();
            Assert.True(box.SheenSweeping);
            Assert.True(box.Sheen.IsVisible);

            // Dropping to MotionLevel.Off mid-sweep cancels the sweep immediately.
            service.Current.MotionLevel = MotionLevel.Off;
            AmbientFxCanvas.Env.RaiseMotionGateChanged();
            Assert.False(box.SheenArmed);
            Assert.False(box.SheenSweeping);
            Assert.False(box.Sheen.IsVisible);
        }
        finally
        {
            BeatLoop.Time = oldTime;
        }
    });

    [Fact]
    public void SupporterSignSheenSweepsAcrossSignAndCleansUpAfterDuration() => WithBox(Locked(), premium: false, (box, service, _) =>
    {
        var oldTime = BeatLoop.Time;
        var time = new SteppedTime();
        BeatLoop.Time = time;
        try
        {
            service.Current.MotionLevel = MotionLevel.Full;
            service.Current.PerformanceMode = false;
            service.Current.AutoPerformanceMode = false;
            service.Current.GentleVisuals = false;
            AmbientFxCanvas.Env.RaiseMotionGateChanged();

            // Offscreen before layout: safe no-op.
            var offscreen = new SuperBox { Kind = SuperEffect.LightsDown };
            offscreen.PlaySheen();
            Assert.False(offscreen.SheenSweeping);
            Assert.False(offscreen.Sheen.IsVisible);

            // Shown sign has non-zero bounds; tick starts the sweep masked to the sign.
            Assert.True(box.Sign.Bounds.Width > 0 && box.Sign.Bounds.Height > 0);
            box.OnSheenTick();
            Assert.True(box.SheenSweeping);
            Assert.True(box.Sheen.IsVisible);
            var mask = Assert.IsType<VisualBrush>(box.Sheen.OpacityMask);
            Assert.Equal(new RelativeRect(0, 0, box.Sign.Bounds.Width, box.Sign.Bounds.Height, RelativeUnit.Absolute), mask.SourceRect);
            Assert.Equal(mask.SourceRect, mask.DestinationRect);
            var brush = Assert.IsType<LinearGradientBrush>(box.Sheen.Fill);
            Assert.Equal(SuperChromeJuice.SheenOffset(0) - 0.5, brush.StartPoint.Point.X, 6);
            Assert.Equal(0, box.Sheen.Opacity, 6);
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();

            // Halfway through the 900 ms sweep: band centered on the sign at peak opacity.
            time.Advance(TimeSpan.FromMilliseconds(SuperChromeJuice.SheenMs / 2.0));
            BeatLoop.StepAll();
            Assert.True(box.SheenSweeping);
            Assert.True(box.Sheen.IsVisible);
            Assert.Equal(0.0, brush.StartPoint.Point.X, 6);
            Assert.Equal(SuperChromeJuice.SheenPeak, box.Sheen.Opacity, 6);
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();

            // End of sweep: hidden, opacity reset, BeatLoop cleaned up.
            time.Advance(TimeSpan.FromMilliseconds(SuperChromeJuice.SheenMs / 2.0));
            BeatLoop.StepAll();
            Assert.False(box.SheenSweeping);
            Assert.False(box.Sheen.IsVisible);
            Assert.Equal(0, box.Sheen.Opacity, 6);
            Assert.DoesNotContain(BeatLoop.Running, loop => ReferenceEquals(loop.Owner, box.Sheen));
        }
        finally
        {
            BeatLoop.Time = oldTime;
        }
    });
}
