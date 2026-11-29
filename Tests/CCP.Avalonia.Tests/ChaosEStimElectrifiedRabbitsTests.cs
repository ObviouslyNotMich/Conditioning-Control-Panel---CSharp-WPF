using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Views.Chaos;
using ConditioningControlPanel.Avalonia.Views.Overlays;
using ConditioningControlPanel.Avalonia.Views.Windows;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.Chaos;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>WPF BubbleService.cs:445-486, :1952-1967, ChaosModeService.cs:382 (Electrified Rabbits
/// free E-Stim discharges on spanked/sweeper rabbit mow). Runs alone because it borrows the shared
/// BubbleOverlay.Field and ChaosRunHost._state.</summary>
[Collection(RunsAloneCollection.Name)]
public sealed class ChaosEStimElectrifiedRabbitsTests
{
    private static readonly FieldInfo StateField = typeof(ChaosRunHost).GetField("_state", BindingFlags.NonPublic | BindingFlags.Static)!;

    private static AmbientBubble Treat(double x, double y = 0) => new()
    {
        X = x, Y = y, Size = 20, Clickable = true,
        Spec = new EffectBubbleSpec { Payload = new FlashPayload() }
    };

    private static AmbientBubble Live(double x, double y = 0, bool chaperone = false) => new()
    {
        X = x, Y = y, Size = 20, Clickable = true,
        Spec = new EffectBubbleSpec { IsLive = true, IsChaperoneLive = chaperone }
    };

    private static AmbientBubble Sweeper(double x, double y = 0, bool spanked = false, bool isSweeperSpec = true, double growth = 1.0) => new()
    {
        X = x, Y = y, Size = 20, Clickable = true,
        IsSpanked = spanked,
        SpankGrowth = growth,
        Spec = ChaosBubbleVariants.BuildDarter(0.5, sweeper: isSweeperSpec)
    };

    private static async Task WaitForHopsToDrain()
    {
        for (var end = DateTime.UtcNow.AddSeconds(5); BubbleOverlay.EStimHopCount > 0 && DateTime.UtcNow < end;)
            await Task.Delay(15);
    }

    private static Task WithHarness(Func<ChaosRunState, SettingsService, Task> body) => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        if (Application.Current is null)
            AppBuilder.Configure<global::ConditioningControlPanel.Avalonia.App>()
                .UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                .SetupWithoutStarting();

        var oldState = StateField.GetValue(null);
        var oldProvider = CoreSettings.ServiceProvider;
        var oldCanShow = ChaosEStimOverlay.CanShow;
        var oldEStimSkip = ChaosEStimOverlay.SkipPlatformChecksForTests;
        var oldSkiaSkip = ChaosSkiaFxOverlay.SkipPlatformChecksForTests;
        var oldSkiaComp = ChaosSkiaFxOverlay.Composited;
        var oldAudio = CoreAudio.PlayOneShotProvider;
        var oldClock = BubbleOverlay.Field.Clock;
        var oldFirer = EffectPayload.Firer;
        var incomingBubbles = BubbleOverlay.Field.Bubbles.ToArray();
        var settings = new SettingsService();
        try
        {
            CoreSettings.ServiceProvider = () => settings;
            settings.Current.ChaosSkiaFxEnabled = false;
            settings.Current.GentleVisuals = false;
            ChaosEStimOverlay.SkipPlatformChecksForTests = true;
            ChaosEStimOverlay.CanShow = () => true;
            ChaosSkiaFxOverlay.SkipPlatformChecksForTests = true;
            ChaosSkiaFxOverlay.Composited = () => true;
            CoreAudio.PlayOneShotProvider = (_, _, _, _, _) => { };
            EffectPayload.Firer = null;

            BubbleOverlay.EndChaos();
            ChaosEStimOverlay.CloseActive();
            ChaosSkiaFxOverlay.CloseActive();
            BubbleOverlay.Field.Bubbles.Clear();

            var state = new ChaosRunState(new ChaosRunConfig());
            StateField.SetValue(null, state);
            await body(state, settings);
        }
        finally
        {
            ChaosRunHost.ForceShutdown();
            BubbleOverlay.EndChaos();
            BubbleOverlay.Field.Bubbles.Clear();
            BubbleOverlay.Field.Bubbles.AddRange(incomingBubbles);
            BubbleOverlay.Field.Clock = oldClock;
            ChaosEStimOverlay.CloseActive();
            ChaosSkiaFxOverlay.CloseActive();
            ChaosEStimOverlay.CanShow = oldCanShow;
            ChaosEStimOverlay.SkipPlatformChecksForTests = oldEStimSkip;
            ChaosSkiaFxOverlay.SkipPlatformChecksForTests = oldSkiaSkip;
            ChaosSkiaFxOverlay.Composited = oldSkiaComp;
            CoreAudio.PlayOneShotProvider = oldAudio;
            EffectPayload.Firer = oldFirer;
            CoreSettings.ServiceProvider = oldProvider;
            StateField.SetValue(null, oldState);
        }
    });

    [Fact]
    public Task Electrified_rabbits_burst_arcs_to_nearest_three_eligible_bubbles_spends_no_charge_and_does_not_chain() => WithHarness(async (state, _) =>
    {
        state.ElectrifiedRabbits = true;
        int defused = 0, arcCalls = 0;
        BubbleOverlay.BeginChaos(new Border(), _ => { }, onDefuse: _ => defused++);
        BubbleOverlay.EStimArc = _ => arcCalls++;
        BubbleOverlay.ArmEStim(2, fork: true);   // armed with capstone chain: free burst must neither spend nor chain

        var rabbit = Sweeper(0, 0, spanked: true, isSweeperSpec: false);
        var victim = Treat(0, 0);
        // Eligible within 620 px: nearest 3 must conduct, 4th must not.
        var near1 = Treat(100);
        var near2Live = Live(200);
        var near3 = Treat(300);
        var fourth = Treat(400);
        // Outside 620 px of victim (0,0), but within 600 px of near3 (300,0) -> proves no chaining onward.
        var chainProbe = Treat(680);

        // Ineligible right next to victim (50 px): all must be skipped.
        var otherDarter = new AmbientBubble { X = 50, Y = 0, Size = 20, Spec = ChaosBubbleVariants.BuildDarter(0.5) };
        var freeze = new AmbientBubble { X = 50, Y = 0, Size = 20, Spec = new EffectBubbleSpec { IsFreeze = true } };
        var tease = new AmbientBubble { X = 50, Y = 0, Size = 20, Spec = new EffectBubbleSpec { IsTease = true } };
        var brittle = new AmbientBubble { X = 50, Y = 0, Size = 20, Spec = new EffectBubbleSpec { IsBrittle = true } };
        var escort = Treat(900);
        var shieldedLive = Live(50, chaperone: true);
        shieldedLive.Escort = escort;
        var alreadyPopping = Treat(50);
        alreadyPopping.Popping = true;

        BubbleOverlay.Field.Bubbles.AddRange(new[]
        {
            rabbit, victim, near1, near2Live, near3, fourth, chainProbe,
            otherDarter, freeze, tease, brittle, escort, shieldedLive, alreadyPopping
        });

        BubbleOverlay.StepSpankSweeps();

        Assert.True(victim.Popping);
        Assert.Equal(3, BubbleOverlay.EStimHopCount);
        Assert.NotNull(ChaosEStimOverlay.Active);
        Assert.Equal(3, ChaosEStimOverlay.Active!.BoltCount);
        Assert.Equal(2, BubbleOverlay.EStimCharges);
        Assert.Equal(0, arcCalls);

        await WaitForHopsToDrain();
        Assert.Equal(0, BubbleOverlay.EStimHopCount);

        Assert.True(near1.Popping);
        Assert.True(near2Live.Popping && !near2Live.Deflating);
        Assert.Equal(1, defused);
        Assert.True(near3.Popping);

        Assert.False(fourth.Popping);
        Assert.False(chainProbe.Popping);
        Assert.False(otherDarter.Popping);
        Assert.False(freeze.Popping);
        Assert.False(tease.Popping);
        Assert.False(brittle.Popping);
        Assert.False(shieldedLive.Popping);
        Assert.Equal(2, BubbleOverlay.EStimCharges);
        Assert.Equal(0, arcCalls);
    });

    [Fact]
    public Task No_discharge_when_electrified_rabbits_is_off_or_darter_is_unspanked() => WithHarness((state, _) =>
    {
        BubbleOverlay.BeginChaos(new Border(), _ => { });

        // ElectrifiedRabbits = false: sweeper mows the victim, but discharges no arcs.
        state.ElectrifiedRabbits = false;
        var sweeper = Sweeper(0, 0, isSweeperSpec: true);
        var victim = Treat(0, 0);
        var neighbour = Treat(100, 0);
        BubbleOverlay.Field.Bubbles.AddRange(new[] { sweeper, victim, neighbour });
        BubbleOverlay.StepSpankSweeps();
        Assert.True(victim.Popping);
        Assert.Equal(0, BubbleOverlay.EStimHopCount);
        Assert.Null(ChaosEStimOverlay.Active);
        Assert.False(neighbour.Popping);

        // ElectrifiedRabbits = true, but plain unspanked darter: does not mow or discharge.
        BubbleOverlay.Field.Bubbles.Clear();
        state.ElectrifiedRabbits = true;
        var plainDarter = new AmbientBubble { X = 0, Y = 0, Size = 20, Spec = ChaosBubbleVariants.BuildDarter(0.5, sweeper: false) };
        var victim2 = Treat(0, 0);
        var neighbour2 = Treat(100, 0);
        BubbleOverlay.Field.Bubbles.AddRange(new[] { plainDarter, victim2, neighbour2 });
        BubbleOverlay.StepSpankSweeps();
        Assert.False(victim2.Popping);
        Assert.Equal(0, BubbleOverlay.EStimHopCount);
        Assert.Null(ChaosEStimOverlay.Active);
        Assert.False(neighbour2.Popping);
        return Task.CompletedTask;
    });

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    public Task Burst_routes_to_skia_only_when_enabled_and_flicker_allowed_and_throttles_zap_cue(bool skia, bool gentle, bool expectSkia) => WithHarness((state, settings) =>
    {
        state.ElectrifiedRabbits = true;
        settings.Current.ChaosSkiaFxEnabled = skia;
        settings.Current.GentleVisuals = gentle;
        BubbleOverlay.BeginChaos(new Border(), _ => { });

        var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        BubbleOverlay.Field.Clock = () => now;
        var zapCues = new List<string>();
        CoreAudio.PlayOneShotProvider = (path, _, tag, _, _) =>
        {
            if (tag == "chaos-cue" && Path.GetFileNameWithoutExtension(path) == "estim_zap")
                zapCues.Add(path);
        };

        var sweeper = Sweeper(0, 0);
        var v1 = Treat(0, 0);
        var v2 = Treat(5, 0);
        var target = Treat(120, 0);
        BubbleOverlay.Field.Bubbles.AddRange(new[] { sweeper, v1, v2, target });

        // First sweep mows both v1 and v2 at t = 0 ms -> zap cue plays once (140 ms throttle).
        BubbleOverlay.StepSpankSweeps();
        Assert.True(v1.Popping && v2.Popping);
        Assert.Single(zapCues);
        if (expectSkia)
        {
            Assert.NotNull(ChaosSkiaFxOverlay.Active);
            Assert.True(ChaosSkiaFxOverlay.Active!.Fx.BoltCount > 0);
            Assert.Null(ChaosEStimOverlay.Active);
        }
        else
        {
            Assert.NotNull(ChaosEStimOverlay.Active);
            Assert.Equal(1, ChaosEStimOverlay.Active!.BoltCount);
            Assert.Equal(0, ChaosSkiaFxOverlay.Active?.Fx.BoltCount ?? 0);
        }

        // At t = 100 ms (< 140 ms): another burst is still throttled.
        now = now.AddMilliseconds(100);
        var v3 = Treat(0, 0);
        BubbleOverlay.Field.Bubbles.Add(v3);
        BubbleOverlay.StepSpankSweeps();
        Assert.Single(zapCues);

        // At t = 140 ms (>= 140 ms): zap cue fires again.
        now = now.AddMilliseconds(40);
        var v4 = Treat(0, 0);
        BubbleOverlay.Field.Bubbles.Add(v4);
        BubbleOverlay.StepSpankSweeps();
        Assert.Equal(2, zapCues.Count);
        return Task.CompletedTask;
    });

    [Fact]
    public Task Burst_respects_freeze_and_hold_and_cancels_pending_hops_on_end_chaos_and_panic() => WithHarness(async (state, _) =>
    {
        state.ElectrifiedRabbits = true;
        BubbleOverlay.BeginChaos(new Border(), _ => { });

        // Frozen field: spanked rabbit does not sweep or discharge.
        BubbleOverlay.Field.FreezeChaos = true;
        var sweeper = Sweeper(0, 0);
        var victim = Treat(0, 0);
        var target = Treat(100, 0);
        BubbleOverlay.Field.Bubbles.AddRange(new[] { sweeper, victim, target });
        BubbleOverlay.StepSpankSweeps();
        Assert.False(victim.Popping);
        Assert.Equal(0, BubbleOverlay.EStimHopCount);

        // Unfreeze and trigger burst, then hold field before hop lands -> hop is dropped.
        BubbleOverlay.Field.FreezeChaos = false;
        BubbleOverlay.StepSpankSweeps();
        Assert.True(victim.Popping);
        Assert.Equal(1, BubbleOverlay.EStimHopCount);
        BubbleOverlay.HoldChaos(true);
        await WaitForHopsToDrain();
        Assert.False(target.Popping);
        BubbleOverlay.HoldChaos(false);

        // EndChaos cancels pending hops immediately.
        var victim2 = Treat(0, 0);
        BubbleOverlay.Field.Bubbles.Add(victim2);
        BubbleOverlay.StepSpankSweeps();
        Assert.Equal(1, BubbleOverlay.EStimHopCount);
        BubbleOverlay.EndChaos();
        Assert.Equal(0, BubbleOverlay.EStimHopCount);
        await Task.Delay(120);
        Assert.False(target.Popping);

        // Real run panic (ChaosRunHost.ForceShutdown) cancels pending hops and closes ChaosEStimOverlay.
        ChaosRunHost.StartRun(new ChaosRunConfig { DurationSec = 60, WaveCount = 3 });
        ChaosRunHost.BeginRun();
        ChaosRunHost.StopTimerForTests();
        ChaosRunHost.State!.ElectrifiedRabbits = true;
        BubbleOverlay.Field.Bubbles.Clear();
        var sweeper3 = Sweeper(0, 0);
        var victim3 = Treat(0, 0);
        var target3 = Treat(100, 0);
        BubbleOverlay.Field.Bubbles.AddRange(new[] { sweeper3, victim3, target3 });
        BubbleOverlay.StepSpankSweeps();
        Assert.Equal(1, BubbleOverlay.EStimHopCount);
        Assert.NotNull(ChaosEStimOverlay.Active);
        ChaosRunHost.ForceShutdown();
        Assert.Equal(0, BubbleOverlay.EStimHopCount);
        Assert.Null(ChaosEStimOverlay.Active);
        await Task.Delay(120);
        Assert.False(target3.Popping);
    });
}
