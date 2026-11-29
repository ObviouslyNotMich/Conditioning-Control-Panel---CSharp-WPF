using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Views.Overlays;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.Video;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>
/// ccp-bugs #1736 (s20-attention-end): MandatoryVideoOverlay schedules attention targets via
/// AttentionSchedule.Plan (stopping at duration - lifespan - 1 s) and excludes unanswered targets
/// still live at clip end from failing the verdict.
/// </summary>
public sealed class MandatoryVideoAttentionEndTests
{
    private static void EnsureApp()
    {
        if (Application.Current is null)
            global::ConditioningControlPanel.Avalonia.Program.BuildAvaloniaApp()
                .UseSkia()
                .WithInterFont()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                .SetupWithoutStarting();
    }

    [Fact]
    public Task SetupAttention_caps_spawns_by_lifespan_and_skips_short_clips() => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        EnsureApp();
        var s = CoreSettings.Current;
        var saved = (s.AttentionChecksEnabled, s.AttentionDensity, s.RandomizeAttentionTargets, s.AttentionLifespan, s.MandatoryVideoFloating);
        var o = MandatoryVideoOverlay.Instance;
        var old = (o.Scheduler, o.RoutedPlaybackForTests);
        var clock = new ImmediateClock();
        try
        {
            s.AttentionChecksEnabled = true;
            s.RandomizeAttentionTargets = false;
            s.MandatoryVideoFloating = false;
            o.Scheduler = new MandatoryVideoScheduler(o, clock, Array.Empty<string>);

            async Task OpenClipAsync(string path, long lengthMs)
            {
                o.RoutedPlaybackForTests = () => new FakePlayback(lengthMs);
                Assert.True(o.Scheduler.Trigger(false, path));
                clock.Fire();
                await MandatoryVideoOverlayTests.Until(() => o.Surfaces.Count > 0);
                Assert.NotEmpty(o.Surfaces);
                Assert.True(o.AttentionArmed);
            }

            // 15 s clip with 12 s lifespan -> LatestSpawn = 2 < 3 -> zero targets scheduled.
            s.AttentionDensity = 5;
            s.AttentionLifespan = 12;
            await OpenClipAsync("/test/short.mp4", 15_000);
            o.SetupAttention();
            Assert.Empty(o.SpawnTimes);
            o.Scheduler.ForceCleanup();

            // 25 s clip, 10 requested, 12 s lifespan -> window [3, 12] fits at most 4 targets with 3 s gap.
            s.AttentionDensity = 10;
            s.AttentionLifespan = 12;
            await OpenClipAsync("/test/crowded.mp4", 25_000);
            o.SetupAttention();
            Assert.InRange(o.SpawnTimes.Count, 1, 4);
            Assert.All(o.SpawnTimes, t => Assert.InRange(t, AttentionSchedule.FirstSpawnSeconds, 12.0));
            for (var i = 1; i < o.SpawnTimes.Count; i++)
                Assert.True(o.SpawnTimes[i] - o.SpawnTimes[i - 1] >= AttentionSchedule.MinGapSeconds - 1e-9);
            o.Scheduler.ForceCleanup();

            // 30 s clip, custom 20 s lifespan -> capped at 9 s (30 - 20 - 1).
            s.AttentionDensity = 5;
            s.AttentionLifespan = 20;
            await OpenClipAsync("/test/custom.mp4", 30_000);
            o.SetupAttention();
            Assert.NotEmpty(o.SpawnTimes);
            Assert.All(o.SpawnTimes, t => Assert.InRange(t, AttentionSchedule.FirstSpawnSeconds, 9.0));
            o.Scheduler.ForceCleanup();
        }
        finally
        {
            o.Scheduler.ForceCleanup();
            o.CloseAll();
            (o.Scheduler, o.RoutedPlaybackForTests) = old;
            (s.AttentionChecksEnabled, s.AttentionDensity, s.RandomizeAttentionTargets, s.AttentionLifespan, s.MandatoryVideoFloating) = saved;
        }
    });

    [Fact]
    public Task Natural_end_forgiving_cut_short_targets_matches_WPF_verdict_rules() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        var s = CoreSettings.Current;
        var saved = (s.AttentionChecksEnabled, s.AttentionLifespan, s.MercySystemEnabled, s.MandatoryVideoReplayAfterFailedCheck, s.MandatoryVideoFloating);
        var oldXp = CoreProgression.AddXPProvider;
        var oldTrack = CoreProgression.TrackAttentionCheckProvider;
        var o = MandatoryVideoOverlay.Instance;
        var oldScheduler = o.Scheduler;
        var xp = new List<double>();
        var checks = new List<bool>();
        var host = new VerdictHost(o);
        try
        {
            s.AttentionChecksEnabled = true;
            s.AttentionLifespan = 12;
            s.MercySystemEnabled = false;
            s.MandatoryVideoReplayAfterFailedCheck = true;
            s.MandatoryVideoFloating = false;
            CoreProgression.AddXPProvider = (x, _) => xp.Add(x);
            CoreProgression.TrackAttentionCheckProvider = checks.Add;
            o.Scheduler = new MandatoryVideoScheduler(host, new StillClock(), Array.Empty<string>);

            void OpenWithSurfaces(int count = 1)
            {
                Assert.True(o.Scheduler.Trigger(false, "/test/clip.mp4"));
                for (var i = 0; i < count; i++)
                {
                    var layer = new Canvas { Width = 800, Height = 600 };
                    var w = new Window { Content = layer, Width = 800, Height = 600 };
                    w.Show();
                    var buttons = new MandatoryVideoOverlay.VideoButtons(o.ToggleUserMute, o.CloseFromButton);
                    ((List<MandatoryVideoOverlay.Surface>)o.Surfaces).Add(
                        new(w, new Image(), new Border(), new Image(), layer, new Border(), new TextBlock(), buttons, new Panel()));
                }
                o.FirstFrameMs = 0;
            }

            // 1) Two answered + one still on screen with lifespan left at clip end -> PASS (not Fail).
            OpenWithSurfaces();
            o.Spawn(8);  o.GazeTargets.First().Hit(); // due 20, answered
            o.Spawn(23); o.GazeTargets.First().Hit(); // due 35, answered
            o.Spawn(58);                              // due 70, cut short at 60
            Assert.Equal(1, o.CutShortCount(60));
            o.OnNaturalVideoEnd(60);
            Assert.Equal(new[] { true }, checks);
            Assert.DoesNotContain(AttentionVerdict.Fail, host.Verdicts);
            Assert.Contains(250.0, xp);

            // 2) One answered, one expired unanswered before end, one cut short -> real miss -> FAIL.
            checks.Clear(); xp.Clear(); host.Verdicts.Clear();
            OpenWithSurfaces();
            o.Spawn(18); o.GazeTargets.First().Hit(); // due 30, answered
            o.Spawn(28);                              // due 40, missed (stale entry before 58)
            o.Spawn(53);                              // due 65, cut short at 58
            Assert.Equal(1, o.CutShortCount(58));
            o.OnNaturalVideoEnd(58);
            Assert.Equal(new[] { false }, checks);
            Assert.Equal(new[] { AttentionVerdict.Fail }, host.Verdicts);

            // 3) Only cut-short target on screen -> judged == 0 -> NO verdict (no fail, no pass, no XP).
            checks.Clear(); xp.Clear(); host.Verdicts.Clear();
            OpenWithSurfaces();
            o.Spawn(58); // due 70, cut short at 60
            Assert.Equal(1, o.CutShortCount(60));
            o.OnNaturalVideoEnd(60);
            Assert.Empty(checks);
            Assert.Empty(host.Verdicts);
            Assert.Empty(xp);

            // 4) Answered target with lifespan left is NOT forgiven twice -> PASS (not None).
            checks.Clear(); xp.Clear(); host.Verdicts.Clear();
            OpenWithSurfaces();
            o.Spawn(58); o.GazeTargets.First().Hit(); // due 70, answered before 60
            Assert.Equal(0, o.CutShortCount(60));
            o.OnNaturalVideoEnd(60);
            Assert.Equal(new[] { true }, checks);
            Assert.Contains(250.0, xp);

            // 5) Target whose lifespan ran out at exact end (due == endedElapsed) is a real miss -> FAIL.
            checks.Clear(); xp.Clear(); host.Verdicts.Clear();
            OpenWithSurfaces();
            o.Spawn(48); // due 60 == endedElapsed 60
            Assert.Equal(0, o.CutShortCount(60));
            o.OnNaturalVideoEnd(60);
            Assert.Equal(new[] { false }, checks);
            Assert.Equal(new[] { AttentionVerdict.Fail }, host.Verdicts);

            // 6) Dual monitors: one cut-short spawn across 2 screens counts as 1 cut-short, not 2.
            checks.Clear(); xp.Clear(); host.Verdicts.Clear();
            OpenWithSurfaces(count: 2);
            o.Spawn(10); o.GazeTargets.First().Hit(); // 2 targets created, 1 click clears both -> 1 hit
            o.Spawn(58);                              // 2 targets created, due 70 -> 1 cut-short spawn
            Assert.Equal(2, o.LiveTargets);
            Assert.Equal(1, o.CutShortCount(60));
            o.OnNaturalVideoEnd(60);
            Assert.Equal(new[] { true }, checks);
            Assert.DoesNotContain(AttentionVerdict.Fail, host.Verdicts);
        }
        finally
        {
            o.Scheduler.ForceCleanup();
            o.CloseAll();
            o.Scheduler = oldScheduler;
            CoreProgression.AddXPProvider = oldXp;
            CoreProgression.TrackAttentionCheckProvider = oldTrack;
            (s.AttentionChecksEnabled, s.AttentionLifespan, s.MercySystemEnabled, s.MandatoryVideoReplayAfterFailedCheck, s.MandatoryVideoFloating) = saved;
        }
        return Task.CompletedTask;
    });

    private sealed class FakePlayback(long lengthMs) : IMandatoryPlayback
    {
        public long Time { get; set; }
        public long Length => lengthMs;
        public bool IsPlaying => true;
        public bool IsSeekable => true;
        public bool HasVideo => true;
        public void SetPause(bool paused) { }
        public void Stop() { }
        public void Dispose() { }
    }

    private sealed class VerdictHost(MandatoryVideoOverlay overlay) : IMandatoryVideoHost
    {
        public int FloatingLimit => 1;
        public int FloatingUp => 0;
        public readonly List<AttentionVerdict> Verdicts = new();
        public void Show(string path, bool strict) { }
        public double CloseAll() => overlay.CloseAll();
        public void ShowMessage(AttentionVerdict verdict, int ms, Action then) => Verdicts.Add(verdict);
    }

    private sealed class StillClock : TimeProvider
    {
        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan due, TimeSpan period) => new Never();
        private sealed class Never : ITimer
        {
            public bool Change(TimeSpan due, TimeSpan period) => true;
            public void Dispose() { }
            public ValueTask DisposeAsync() => default;
        }
    }

    private sealed class ImmediateClock : TimeProvider
    {
        private readonly List<(TimerCallback Callback, object? State)> _pending = new();
        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan due, TimeSpan period)
        {
            var timer = new PendingTimer(this, callback, state);
            if (due != Timeout.InfiniteTimeSpan) _pending.Add((callback, state));
            return timer;
        }
        public void Fire()
        {
            var copy = _pending.ToList();
            _pending.Clear();
            foreach (var (cb, st) in copy) cb(st);
        }
        private sealed class PendingTimer(ImmediateClock owner, TimerCallback callback, object? state) : ITimer
        {
            public bool Change(TimeSpan due, TimeSpan period)
            {
                if (due != Timeout.InfiniteTimeSpan) owner._pending.Add((callback, state));
                return true;
            }
            public void Dispose() { }
            public ValueTask DisposeAsync() => default;
        }
    }
}
