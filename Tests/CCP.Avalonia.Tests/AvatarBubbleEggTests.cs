using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Platform;
using ConditioningControlPanel.Avalonia.Views.AvatarTube;
using ConditioningControlPanel.Avalonia.Views.Overlays;
using ConditioningControlPanel.Avalonia.Views.Windows;
using ConditioningControlPanel.Localization;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.Chaos;
using Xunit;
using AvApp = global::ConditioningControlPanel.Avalonia.App;

namespace CCP.Avalonia.Tests;

[Collection(RunsAloneCollection.Name)]
public sealed class AvatarBubbleEggTests
{
    private static readonly DateTime BaseNow = new(2026, 11, 29, 12, 0, 10, DateTimeKind.Utc);

    private static void EnsureApp()
    {
        if (Application.Current is null)
            AppBuilder.Configure<AvApp>().UseSkia().WithInterFont()
                .With(AppFonts.Options()).ConfigureFonts(AppFonts.Register)
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                .SetupWithoutStarting();
    }

    private sealed class EggTestScope : IDisposable
    {
        private readonly (bool Av, bool Det, bool Muted, bool Egg, bool Trig, int Master, int Bub, bool Lucky) _s;
        private readonly (int Step, bool Skip, DateTime Cd) _v;
        private readonly Func<DateTime> _clock;
        private readonly Func<AvatarTubeWindow?> _tube;
        private readonly Func<int, int> _roll;
        private readonly Func<int, CancellationToken, Task> _delay;
        private readonly Func<bool> _video;
        private readonly Func<string, (string Text, string? Audio)?> _pick;
        private readonly Func<string, double?> _dur;
        private readonly Action<string, float, string, Action<TimeSpan>?, Action?>? _audio;
        private readonly Action? _freeze;
        public Window? Host;
        public AvatarTubeWindow? Tube;

        public EggTestScope()
        {
            var s = CoreSettings.Current;
            _s = (s.AvatarEnabled, s.AvatarTubeDetached, s.AvatarMuted, s.BubbleAvatarEggEnabled,
                s.BubbleTriggersEnabled, s.MasterVolume, s.BubblesVolume, s.UnlockedSkills.Remove("lucky_bubbles"));
            _v = (AvatarTubeWindow.GlideStepMs, BubbleOverlay.SkipPlatformChecksForTests, BubbleOverlay.AvatarEggCooldownUntil);
            (_clock, _tube, _roll, _delay, _video, _pick, _dur) = (
                BubbleOverlay.Field.Clock, BubbleOverlay.AvatarEggTubeProvider, BubbleOverlay.AvatarEggRoll,
                BubbleOverlay.AvatarEggDelay, BubbleOverlay.AvatarEggVideoPlaying, BubbleOverlay.AvatarEggPickLine,
                BubbleOverlay.AvatarEggAudioDurationMs);
            (_audio, _freeze) = (CoreAudio.PlayOneShotProvider, CoreSubliminal.BambiFreezeProvider);
            BubbleOverlay.CancelAvatarEgg(); BubbleOverlay.AvatarEggCooldownUntil = DateTime.MinValue; BubbleOverlay.Field.Bubbles.Clear();
        }

        public AvatarTubeWindow StartStage(bool detached = true, PixelPoint? home = null, bool startBubbles = true)
        {
            var s = CoreSettings.Current;
            s.AvatarEnabled = s.BubbleAvatarEggEnabled = s.BubbleTriggersEnabled = true;
            s.AvatarTubeDetached = detached; s.AvatarMuted = false; s.MasterVolume = 50; s.BubblesVolume = 80;
            AvatarTubeWindow.GlideStepMs = 0; BubbleOverlay.SkipPlatformChecksForTests = true;
            BubbleOverlay.Field.Clock = () => BaseNow; BubbleOverlay.AvatarEggRoll = _ => 0; BubbleOverlay.AvatarEggVideoPlaying = () => false;
            Host = new Window(); Host.Show();
            if (startBubbles) { BubbleOverlay.Start(Host); BubbleOverlay.Field.Bubbles.Clear(); }
            Tube = new AvatarTubeWindow(detached ? null : Host) { PossessionMoveSupportedOverride = true };
            Tube.Show(); Dispatcher.UIThread.RunJobs();
            if (home is { } pt) Tube.Position = pt;
            BubbleOverlay.AvatarEggTubeProvider = () => Tube;
            return Tube;
        }

        public void Dispose()
        {
            BubbleOverlay.EndChaos(); BubbleOverlay.Stop(); BubbleOverlay.CancelAvatarEgg(); BubbleOverlay.Field.Bubbles.Clear();
            Tube?.Close(); Host?.Close();
            var s = CoreSettings.Current;
            (s.AvatarEnabled, s.AvatarTubeDetached, s.AvatarMuted, s.BubbleAvatarEggEnabled,
                s.BubbleTriggersEnabled, s.MasterVolume, s.BubblesVolume) = (_s.Av, _s.Det, _s.Muted, _s.Egg, _s.Trig, _s.Master, _s.Bub);
            if (_s.Lucky) s.UnlockedSkills.Add("lucky_bubbles");
            (AvatarTubeWindow.GlideStepMs, BubbleOverlay.SkipPlatformChecksForTests, BubbleOverlay.AvatarEggCooldownUntil) = _v;
            (BubbleOverlay.Field.Clock, BubbleOverlay.AvatarEggTubeProvider, BubbleOverlay.AvatarEggRoll,
                BubbleOverlay.AvatarEggDelay, BubbleOverlay.AvatarEggVideoPlaying, BubbleOverlay.AvatarEggPickLine,
                BubbleOverlay.AvatarEggAudioDurationMs) = (_clock, _tube, _roll, _delay, _video, _pick, _dur);
            (CoreAudio.PlayOneShotProvider, CoreSubliminal.BambiFreezeProvider) = (_audio, _freeze);
        }
    }

    private static AmbientBubble MakeBubble(DateTime spawnUtc, string variantId = "subliminal", double x = 900, double y = 400)
    {
        var spec = new EffectBubbleSpec { VariantId = variantId, SizePx = 140, TreatLifeMs = 5000, Payload = new BambiFreezePayload() };
        var b = AmbientBubble.SpawnChaos(new Random(1), 0, 0, 0, 1920, 1080, 1, spec);
        b.AmbientTrigger = b.Clickable = true; b.SpawnUtc = spawnUtc; b.X = x; b.Y = y; b.Size = 140;
        return b;
    }

    [Theory]
    [InlineData("video", false), InlineData("htlink", false), InlineData("flash", true), InlineData("pink", true)]
    [InlineData("spiral", true), InlineData("subliminal", true), InlineData("braindrain", true), InlineData("glitch", true)]
    [InlineData("", true), InlineData(null, true)]
    public void IsEggClaimableEffect_ExcludesFullscreenTakeoverPayloads(string? kind, bool expected) =>
        Assert.Equal(expected, BubbleOverlay.IsEggClaimableEffect(kind));

    [Fact]
    public void BubbleEggPoint_StandsBesideBubbleAndClampsToWorkArea()
    {
        var work = new PixelRect(100, 50, 1000, 800);
        var size = new PixelSize(200, 300);
        Assert.Equal(new PixelPoint(444, 250), AvatarTubeWindow.BubbleEggPoint(new PixelPoint(350, 400), 70, size, work));
        Assert.Equal(new PixelPoint(556, 250), AvatarTubeWindow.BubbleEggPoint(new PixelPoint(850, 400), 70, size, work));
        Assert.Equal(new PixelPoint(786, 50), AvatarTubeWindow.BubbleEggPoint(new PixelPoint(1080, 60), 70, size, work));
    }

    [Fact]
    public void ClaimedBubble_FreezesDriftAndBlocksUserPopUntilReleased() => AvaloniaTestDispatcher.Run(() =>
    {
        EnsureApp();
        using var scope = new EggTestScope();
        var freezeCalls = 0; CoreSubliminal.BambiFreezeProvider = () => freezeCalls++;
        var bubble = MakeBubble(BaseNow, x: 300); BubbleOverlay.Field.Bubbles.Add(bubble);

        bubble.ClaimForAvatar();
        var (x0, y0) = (bubble.X, bubble.Y);
        for (var i = 0; i < 200; i++) Assert.Equal(AmbientBubble.Result.Alive, bubble.Step());
        Assert.Equal((x0, y0), (bubble.X, bubble.Y));
        Assert.Null(BubbleOverlay.Field.HitTest(0, bubble.CenterX, bubble.CenterY));
        BubbleOverlay.Pop(bubble);
        Assert.False(bubble.Popping); Assert.Equal(0, freezeCalls);

        bubble.ReleaseAvatarClaim();
        Assert.Same(bubble, BubbleOverlay.Field.HitTest(0, bubble.CenterX, bubble.CenterY));
        bubble.Step(); Assert.NotEqual(y0, bubble.Y);
    });

    [Fact]
    public void PickEggVoiceLine_MapsEffectVariantsAndFallsBackToLocalizedCopy()
    {
        using var scope = new EggTestScope();
        var queried = new List<string>();
        BubbleOverlay.AvatarEggPickLine = r => { queried.Add(r); return r == "egg_avatar_pop_gifrain" ? ("rain", "/tmp/r.mp3") : null; };
        Assert.Equal(("rain", "/tmp/r.mp3"), BubbleOverlay.PickEggVoiceLine("htlink"));
        queried.Clear();
        var fallback = BubbleOverlay.PickEggVoiceLine("pink");
        Assert.Equal(new[] { "egg_avatar_pop_pink", "egg_avatar_pop_generic" }, queried);
        Assert.Null(fallback.Audio); Assert.Equal(Loc.Get("egg_avatar_pop_fallback"), fallback.Text);
        Assert.DoesNotContain("\u2014", fallback.Text); Assert.DoesNotContain("\u2013", fallback.Text); Assert.DoesNotContain("!", fallback.Text);
    }

    [Fact]
    public Task TryTriggerAvatarBubbleEgg_RespectsAllEligibilityGatesAndOneShotLatch() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        using var scope = new EggTestScope();
        var tube = scope.StartStage(startBubbles: false);
        var s = CoreSettings.Current;
        var now = BaseNow; int rolls = 0, rollResult = 50; var videoPlaying = false;
        BubbleOverlay.Field.Clock = () => now;
        BubbleOverlay.AvatarEggRoll = _ => { rolls++; return rollResult; };
        BubbleOverlay.AvatarEggVideoPlaying = () => videoPlaying;
        Assert.True(tube.CanPerformBubbleEgg);

        var b = MakeBubble(now.AddSeconds(-5)); BubbleOverlay.Field.Bubbles.Add(b);
        s.BubbleAvatarEggEnabled = false; BubbleOverlay.TryTriggerAvatarBubbleEgg(); Assert.Equal(0, rolls); s.BubbleAvatarEggEnabled = true;
        s.BubbleTriggersEnabled = false; BubbleOverlay.TryTriggerAvatarBubbleEgg(); Assert.Equal(0, rolls); s.BubbleTriggersEnabled = true;
        videoPlaying = true; BubbleOverlay.TryTriggerAvatarBubbleEgg(); Assert.Equal(0, rolls); videoPlaying = false;
        BubbleOverlay.AvatarEggCooldownUntil = now.AddSeconds(30); BubbleOverlay.TryTriggerAvatarBubbleEgg(); Assert.Equal(0, rolls); BubbleOverlay.AvatarEggCooldownUntil = DateTime.MinValue;
        BubbleOverlay.BeginChaos(scope.Host!, _ => { }); BubbleOverlay.TryTriggerAvatarBubbleEgg(); Assert.Equal(0, rolls); BubbleOverlay.EndChaos();

        BubbleOverlay.Field.Bubbles.Clear();
        b = MakeBubble(now.AddMilliseconds(-4000));
        var vid = MakeBubble(now.AddSeconds(-6), "video"); var ht = MakeBubble(now.AddSeconds(-6), "htlink");
        BubbleOverlay.Field.Bubbles.AddRange(new[] { b, vid, ht });
        BubbleOverlay.TryTriggerAvatarBubbleEgg();
        Assert.Equal(0, rolls); Assert.False(b.RolledForEgg || vid.RolledForEgg || ht.RolledForEgg);

        now = now.AddMilliseconds(50); BubbleOverlay.TryTriggerAvatarBubbleEgg();
        Assert.Equal(1, rolls); Assert.True(b.RolledForEgg); Assert.False(BubbleOverlay.IsAvatarEggActive);
        rollResult = 0; BubbleOverlay.TryTriggerAvatarBubbleEgg();
        Assert.Equal(1, rolls); Assert.False(BubbleOverlay.IsAvatarEggActive);
        return Task.CompletedTask;
    });

    [Fact]
    public Task FullChoreography_ClaimsGlidesSpeaksPopsLouderFiresPayloadReturnsHomeAndSetsCooldown() => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        EnsureApp();
        using var scope = new EggTestScope();
        var home = new PixelPoint(120, 120);
        var tube = scope.StartStage(detached: true, home: home);
        var speechLine = "Let me pop that subliminal for you.";
        BubbleOverlay.AvatarEggPickLine = r => r == "egg_avatar_pop_subliminal" ? (speechLine, null) : null;
        var popVolumes = new List<float>();
        CoreAudio.PlayOneShotProvider = (_, vol, tag, _, _) => { if (tag == "bubble-pop") popVolumes.Add(vol); };
        var freezeFires = 0; CoreSubliminal.BambiFreezeProvider = () => freezeFires++;
        var bubble = MakeBubble(BaseNow.AddSeconds(-5)); BubbleOverlay.Field.Bubbles.Add(bubble);

        var delays = new List<int>();
        bool moved = false, claimed = false, wardenBlocked = false;
        BubbleOverlay.AvatarEggDelay = async (ms, _) =>
        {
            delays.Add(ms);
            if (delays.Count == 1) { moved = tube.Position != home; claimed = bubble.ClaimedByAvatar && !bubble.Popping; wardenBlocked = !tube.CanPerformPossessionMove; }
            await Task.Yield();
        };

        BubbleOverlay.TryTriggerAvatarBubbleEgg();
        Assert.True(BubbleOverlay.IsAvatarEggActive);
        await BubbleOverlay.AvatarEggTask!; Dispatcher.UIThread.RunJobs();

        Assert.True(moved && claimed && wardenBlocked);
        Assert.Equal(new[] { BubbleOverlay.EstimateEggSpeechMs(speechLine, null), BubbleOverlay.AvatarEggPostPopDelayMs }, delays);
        Assert.True(bubble.Popping); Assert.False(bubble.ClaimedByAvatar); Assert.Equal(1, freezeFires);
        var expectedBase = (float)Math.Pow((50 / 100f) * (80 / 100f), 1.5);
        Assert.Single(popVolumes); Assert.Equal(Math.Min(expectedBase * 1.5f, 1f), popVolumes[0], precision: 4);
        Assert.Contains(tube.ChatHistory, m => !m.IsUser && m.Text == speechLine);
        Assert.Equal(home, tube.Position); Assert.False(BubbleOverlay.IsAvatarEggActive);
        Assert.Equal(BaseNow.AddSeconds(BubbleOverlay.AvatarEggCooldownSec), BubbleOverlay.AvatarEggCooldownUntil);
    });

    [Theory]
    [InlineData("stop"), InlineData("chaos"), InlineData("panic")]
    public Task CancelAndPanic_AbortInFlightEggReleaseClaimSnapHomeAndNeverPop(string trigger) => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        EnsureApp();
        using var scope = new EggTestScope();
        var home = new PixelPoint(140, 160);
        var tube = scope.StartStage(detached: true, home: home);
        BubbleOverlay.AvatarEggPickLine = _ => ("Hold on.", null);
        var freezeFires = 0; CoreSubliminal.BambiFreezeProvider = () => freezeFires++;
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        BubbleOverlay.AvatarEggDelay = async (_, ct) => { entered.TrySetResult(); await Task.Delay(TimeSpan.FromSeconds(30), ct); };

        var bubble = MakeBubble(BaseNow.AddSeconds(-5)); BubbleOverlay.Field.Bubbles.Add(bubble);
        BubbleOverlay.TryTriggerAvatarBubbleEgg();
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.True(bubble.ClaimedByAvatar); Assert.NotEqual(home, tube.Position); Assert.False(tube.CanPerformPossessionMove);

        if (trigger == "stop") BubbleOverlay.Stop();
        else if (trigger == "chaos") BubbleOverlay.BeginChaos(scope.Host!, _ => { });
        else { PanicSurfaces.All.Single(p => p.Id == "bubble-host").Stop(null); tube.PanicSilence(); }

        // Subsequent Warden glide must not be clobbered when the cancelled egg's finally settles.
        var wardenTarget = new PixelPoint(500, 320);
        if (trigger == "panic") await tube.GlideToScreenPointAsync(wardenTarget, CancellationToken.None, clampToWorkArea: false);
        if (BubbleOverlay.AvatarEggTask is { } task) await task.WaitAsync(TimeSpan.FromSeconds(5));
        Dispatcher.UIThread.RunJobs();

        Assert.False(BubbleOverlay.IsAvatarEggActive); Assert.False(bubble.ClaimedByAvatar);
        Assert.False(bubble.Popping); Assert.Equal(0, freezeFires);
        Assert.Equal(trigger == "panic" ? wardenTarget : home, tube.Position);
    });

    [Theory]
    [InlineData(false), InlineData(true)]
    public Task AttachedTube_LiftsSpeechBubbleTopmostDuringEggGlideAndRestores(bool panic) => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        EnsureApp();
        using var scope = new EggTestScope();
        var tube = scope.StartStage(detached: false);
        BubbleOverlay.AvatarEggPickLine = _ => ("Popping this one.", null);
        Assert.NotNull(tube.BubbleWindow); Assert.False(tube.Topmost); Assert.False(tube.BubbleWindow!.Topmost);

        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var resume = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        bool tubeTop = false, bubbleTop = false;
        BubbleOverlay.AvatarEggDelay = async (_, ct) =>
        {
            Dispatcher.UIThread.RunJobs();
            if (!entered.Task.IsCompleted) { tubeTop = tube.Topmost; bubbleTop = tube.BubbleWindow!.Topmost; entered.TrySetResult(); await resume.Task.WaitAsync(ct); }
        };

        BubbleOverlay.Field.Bubbles.Add(MakeBubble(BaseNow.AddSeconds(-5)));
        BubbleOverlay.TryTriggerAvatarBubbleEgg();
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.True(tubeTop && bubbleTop);

        if (panic) { PanicSurfaces.All.Single(p => p.Id == "bubble-host").Stop(null); tube.PanicSilence(); }
        else resume.TrySetResult();
        if (BubbleOverlay.AvatarEggTask is { } task) await task.WaitAsync(TimeSpan.FromSeconds(5));
        Dispatcher.UIThread.RunJobs();
        Assert.False(tube.Topmost); Assert.False(tube.BubbleWindow!.Topmost);
    });
}
