using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Platform;
using ConditioningControlPanel.Avalonia.Views.Dialogs;
using ConditioningControlPanel.Avalonia.Views.Features;
using ConditioningControlPanel.Avalonia.Views.Overlays;
using ConditioningControlPanel.Avalonia.Views.Windows;
using ConditioningControlPanel.Models;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.Fyp.Online;
using ConditioningControlPanel.Services.Video.Browser;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>Part B parity for feat-video: Test button interaction reset, floating reveal/close motion, and browser minimum fill.</summary>
public sealed class MandatoryVideoPartBTests
{
    private static void EnsureApp()
    {
        if (Application.Current is null)
            AppBuilder.Configure<global::ConditioningControlPanel.Avalonia.App>().UseSkia().WithInterFont()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
    }

    private sealed class StillTime : TimeProvider, ITimer
    {
        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan due, TimeSpan period) => this;
        public bool Change(TimeSpan due, TimeSpan period) => true;
        public void Dispose() { }
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private sealed class SteppedTime : TimeProvider, ITimer
    {
        private DateTimeOffset _now = new(2026, 11, 29, 0, 0, 0, TimeSpan.Zero);
        public void Advance(TimeSpan delta) => _now += delta;
        public override DateTimeOffset GetUtcNow() => _now;
        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan due, TimeSpan period) => this;
        public bool Change(TimeSpan due, TimeSpan period) => true;
        public void Dispose() { }
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private sealed class StubHost : IMandatoryVideoHost
    {
        public int FloatingLimit => 1;
        public int FloatingUp => 0;
        public int CloseCount { get; private set; }
        public void Show(string path, bool strict) { }
        public double CloseAll() { CloseCount++; return 0; }
        public void ShowMessage(AttentionVerdict verdict, int ms, Action then) => then();
    }

    private sealed class FakeDecoder : IMandatoryPlayback
    {
        public long Time { get; set; }
        public long Length => 120_000;
        public bool IsPlaying => !Paused && !Stopped;
        public bool IsSeekable => true;
        public bool HasVideo => true;
        public bool Paused, Stopped;
        public void SetPause(bool paused) => Paused = paused;
        public void Stop() => Stopped = true;
        public void Dispose() { }
    }

    private static async Task WaitUntil(Func<bool> predicate, int maxMs = 1500)
    {
        var start = Environment.TickCount64;
        while (!predicate() && Environment.TickCount64 - start < maxMs)
        {
            Dispatcher.UIThread.RunJobs();
            await Task.Delay(15);
        }
        Dispatcher.UIThread.RunJobs();
    }

    private static Task RunTestButton(Func<VideoFeatureControl, Window, MandatoryVideoScheduler, StubHost, Task> body) =>
        AvaloniaTestDispatcher.RunAsync(async () =>
        {
            EnsureApp();
            var oldVideo = CoreEngine.Video;
            var host = new StubHost();
            var scheduler = new MandatoryVideoScheduler(host, new StillTime(), () => new[] { "/v/test.mp4" })
            {
                DeferTrigger = LockCardWindow.DeferVideo,
            };
            CoreEngine.Video = scheduler;
            var card = new VideoFeatureControl();
            var owner = new Window { Content = card };
            owner.Show();
            try { await body(card, owner, scheduler, host); }
            finally
            {
                LockCardWindow.ForceCloseAll();
                scheduler.ForceCleanup();
                LockCardWindow.DropQuiz();
                LockCardWindow.EndWebVideo();
                LockCardWindow.RetryPendingCard();
                owner.Close();
                CoreEngine.Video = oldVideo;
            }
        });

    /// <summary>WPF Features/VideoFeatureControl.xaml.cs:540-555: when another interaction holds the queue,
    /// Test prompts "Please Wait"; No keeps it untouched and Yes resets it before triggering the video.</summary>
    [Fact]
    public Task Test_button_prompts_and_force_resets_busy_interaction_before_triggering() => RunTestButton(async (card, owner, scheduler, _) =>
    {
        LockCardWindow.EndWebVideo();
        LockCardWindow.BeginWebVideoTakeover();
        Assert.True(LockCardWindow.WebVideoClaimed && LockCardWindow.InteractionBusy);

        card.FindControl<Button>("BtnTestVideo")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();
        var dialog = Assert.Single(owner.OwnedWindows.OfType<MessageDialog>());
        Assert.Equal("Please Wait", dialog.Title);
        Assert.Contains("WebVideo", dialog.FindControl<TextBlock>("TxtMessage")!.Text);
        dialog.FindControl<Button>("BtnCancel")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await card.TestVideoRun;
        Assert.True(LockCardWindow.WebVideoClaimed);
        Assert.False(scheduler.IsPlaying);

        card.FindControl<Button>("BtnTestVideo")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();
        dialog = Assert.Single(owner.OwnedWindows.OfType<MessageDialog>());
        dialog.FindControl<Button>("BtnOk")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await card.TestVideoRun;
        Assert.False(LockCardWindow.WebVideoClaimed);
        Assert.True(scheduler.IsPlaying);
    });

    /// <summary>WPF Features/VideoFeatureControl.xaml.cs:527-536: confirming the stuck-video prompt also clears
    /// any active web-video takeover and pending interaction queue so the new video triggers immediately.</summary>
    [Fact]
    public Task Test_button_stuck_video_reset_also_clears_web_video_and_pending_queue() => RunTestButton(async (card, owner, scheduler, host) =>
    {
        LockCardWindow.EndWebVideo();
        Assert.True(scheduler.Trigger(strictOverride: false));
        var queuedRan = false;
        Assert.True(LockCardWindow.DeferQuiz(() => queuedRan = true));

        card.FindControl<Button>("BtnTestVideo")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();
        var dialog = Assert.Single(owner.OwnedWindows.OfType<MessageDialog>());
        Assert.Equal("Video Playing", dialog.Title);
        dialog.FindControl<Button>("BtnOk")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await card.TestVideoRun;

        Assert.True(host.CloseCount >= 1);
        Assert.False(queuedRan);
        Assert.True(scheduler.IsPlaying);
        Assert.Empty(owner.OwnedWindows.OfType<MessageDialog>());
    });

    /// <summary>Strict lock safety: force-resetting interactions from Video Test never closes a strict LockCardWindow.</summary>
    [Fact]
    public Task Test_button_force_reset_never_closes_a_strict_lock_card() => RunTestButton(async (card, owner, _, _) =>
    {
        LockCardWindow.ShowOnAllMonitors("STAY STRICT", repeats: 2, strictMode: true, isTest: false, voiceMode: false);
        Dispatcher.UIThread.RunJobs();
        Assert.True(LockCardWindow.IsAnyOpen() && LockCardWindow.Primary?.IsStrict == true);

        card.FindControl<Button>("BtnTestVideo")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();
        var dialog = Assert.Single(owner.OwnedWindows.OfType<MessageDialog>());
        Assert.Equal("Please Wait", dialog.Title);
        Assert.Contains("LockCard", dialog.FindControl<TextBlock>("TxtMessage")!.Text);
        dialog.FindControl<Button>("BtnOk")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await card.TestVideoRun;
        Assert.True(LockCardWindow.IsAnyOpen(), "strict LockCard must not be closed by Video Test reset");
    });

    private static Task RunFloating(MotionLevel motion, bool gentle, Func<MandatoryVideoOverlay, List<FakeDecoder>, Task> body) =>
        AvaloniaTestDispatcher.RunAsync(async () =>
        {
            EnsureApp();
            var s = CoreSettings.Current;
            var saved = (s.MandatoryVideoFloating, s.MandatoryVideoFloatingCount, s.MandatoryVideoFloatingTogether,
                s.AudioDuckingEnabled, s.GentleVisuals, s.StrictLockEnabled, s.AttentionChecksEnabled,
                s.VideoMaxDurationSeconds, s.VideoCutRandomStart, s.FlashEnabled, s.MotionLevel);
            (s.MandatoryVideoFloating, s.MandatoryVideoFloatingCount, s.MandatoryVideoFloatingTogether,
                s.AudioDuckingEnabled, s.GentleVisuals, s.StrictLockEnabled, s.AttentionChecksEnabled,
                s.VideoMaxDurationSeconds, s.VideoCutRandomStart, s.FlashEnabled, s.MotionLevel)
                = (true, 3, false, false, gentle, false, false, 0, false, false, motion);
            var previousVideo = CoreEngine.Video;
            var decoders = new List<FakeDecoder>();
            var o = new MandatoryVideoOverlay(() => { var d = new FakeDecoder(); decoders.Add(d); return d; });
            o.Scheduler = new MandatoryVideoScheduler(o, new StillTime(), () => new[] { "/v/a.mp4", "/v/b.mp4", "/v/c.mp4" });
            CoreEngine.Video = o.Scheduler;
            try
            {
                Assert.True(o.Scheduler.Trigger(userInitiated: false));
                o.Show("/v/first.mp4", strict: false);
                await body(o, decoders);
            }
            finally
            {
                CoreEngine.Video = previousVideo;
                o.Scheduler.ForceCleanup();
                o.CloseAll();
                (s.MandatoryVideoFloating, s.MandatoryVideoFloatingCount, s.MandatoryVideoFloatingTogether,
                    s.AudioDuckingEnabled, s.GentleVisuals, s.StrictLockEnabled, s.AttentionChecksEnabled,
                    s.VideoMaxDurationSeconds, s.VideoCutRandomStart, s.FlashEnabled, s.MotionLevel) = saved;
            }
        });

    /// <summary>WPF VideoService.FloatingInstances.cs:616-625: at MotionLevel.Full (and GentleVisuals off),
    /// a joined floating window reveals from a centred 0.7 clip and reveals its buttons once shown.</summary>
    [Fact]
    public Task Joined_floating_window_animates_reveal_at_full_motion_and_shows_controls_after() =>
        RunFloating(MotionLevel.Full, false, async (o, _) =>
        {
            Assert.True(o.TryFloatingTrigger(userInitiated: true));
            var joined = Assert.Single(o.Floaters);
            var frame = Assert.IsType<Border>(joined.Window.Content);
            Assert.True(joined.Window.IsVisible);
            var clip = Assert.IsType<RectangleGeometry>(frame.Clip);
            Assert.True(clip.Rect.Width > 0 && clip.Rect.Width < joined.Window.Width);
            Assert.False(joined.Surface.Buttons.Row.IsVisible, "controls wait until the reveal finishes");

            await WaitUntil(() => frame.Clip == null && joined.Surface.Buttons.Row.IsVisible);
            Assert.Null(frame.Clip);
            Assert.True(joined.Surface.Buttons.Row.IsVisible);
        });

    /// <summary>WPF FloatingSpawnLook.Animates: reduced motion or GentleVisuals skips both reveal and close animation.</summary>
    [Theory]
    [InlineData(MotionLevel.Reduced, false)]
    [InlineData(MotionLevel.Full, true)]
    public Task Floating_reveal_and_close_skip_animation_under_reduced_motion_or_gentle_visuals(MotionLevel motion, bool gentle) =>
        RunFloating(motion, gentle, async (o, decoders) =>
        {
            Assert.True(o.TryFloatingTrigger(userInitiated: true));
            var joined = Assert.Single(o.Floaters);
            Assert.Null(Assert.IsType<Border>(joined.Window.Content).Clip);

            CoreSettings.Current.VideoMaxDurationSeconds = 1;
            decoders[1].Time = 2000;
            await WaitUntil(() => joined.Closed);
            Assert.True(joined.Closed);
            Assert.False(joined.Window.IsVisible);
        });

    /// <summary>WPF VideoService.FloatingInstances.cs:814-847: a joined clip ending naturally plays its vanish
    /// animation (even when it is the last window ending the run), and panic closes any vanishing window immediately.</summary>
    [Fact]
    public Task Joined_floating_window_animates_natural_close_and_panic_cancels_vanish() =>
        RunFloating(MotionLevel.Full, false, async (o, decoders) =>
        {
            Assert.True(o.TryFloatingTrigger(userInitiated: true));
            Assert.True(o.TryFloatingTrigger(userInitiated: true));
            var (firstJoined, lastJoined) = (o.Floaters[0], o.Floaters[1]);
            var firstFrame = Assert.IsType<Border>(firstJoined.Window.Content);
            await WaitUntil(() => firstFrame.Clip == null && firstJoined.Surface.Buttons.Row.IsVisible);

            CoreSettings.Current.VideoMaxDurationSeconds = 1;
            decoders[1].Time = 2000;
            await WaitUntil(() => firstJoined.Closed);
            Assert.True(firstJoined.Closed && decoders[1].Stopped);
            Assert.False(firstJoined.Surface.Buttons.Row.IsVisible);
            Assert.True(firstJoined.Window.IsVisible, "natural end animates vanish instead of snapping shut");
            Assert.IsType<RectangleGeometry>(firstFrame.Clip);
            await WaitUntil(() => !firstJoined.Window.IsVisible);
            Assert.False(firstJoined.Window.IsVisible);

            CoreSettings.Current.VideoMaxDurationSeconds = 0;
            o.OnNaturalVideoEnd();
            Assert.Single(o.Floaters);
            var lastFrame = Assert.IsType<Border>(lastJoined.Window.Content);
            await WaitUntil(() => lastFrame.Clip == null);
            CoreSettings.Current.VideoMaxDurationSeconds = 1;
            decoders[2].Time = 2000;
            await WaitUntil(() => lastJoined.Closed);
            Assert.False(o.Scheduler.IsPlaying);
            Assert.True(lastJoined.Window.IsVisible, "last window is spared to play its vanish animation");

            PanicSurfaces.All.Single(x => x.Id == "engine").Stop(null);
            Assert.False(lastJoined.Window.IsVisible, "panic closes a vanishing window immediately");
        });

    private static Task RunBrowserMinFill(string[] names, Func<string, double?> durations,
        Func<MandatoryVideoOverlay, MandatoryVideoScheduler, string[], List<string>, SteppedTime, Task> body) =>
        AvaloniaTestDispatcher.RunAsync(async () =>
        {
            EnsureApp();
            var dir = Directory.CreateTempSubdirectory("ccp-minfill-").FullName;
            var vdir = Path.Combine(dir, "videos");
            Directory.CreateDirectory(vdir);
            var asset = Path.Combine(AppContext.BaseDirectory, "Assets", "bubblecount-2s.mp4");
            var clips = names.Select(n => { var p = Path.Combine(vdir, n); File.Copy(asset, p); return p; }).ToArray();

            var o = MandatoryVideoOverlay.Instance;
            var saved = (CorePaths.EffectiveAssetsProvider, CoreSettings.ServiceProvider, BrowserVideoGate.EngineAccepts,
                BrowserVideoSurface.Create, BrowserVideoSurface.StoodDown, o.Scheduler, o.Time, o.CreditLookup, CoreEngine.Video);
            var settings = new SettingsService();
            var s = settings.Current;
            (s.BrowserVideoEngineEnabled, s.DualMonitorEnabled, s.AttentionChecksEnabled, s.MandatoryVideoFloating,
                s.GentleVisuals, s.AudioDuckingEnabled, s.VideoMaxDurationSeconds, s.VideoMinDurationSeconds,
                s.MandatoryVideoFillShortWithOthers, s.MandatoryVideoLoopShortClips)
                = (true, false, false, false, false, false, 0, 15, true, false);
            var scripts = new List<string>();
            var clock = new SteppedTime();
            try
            {
                CorePaths.EffectiveAssetsProvider = () => dir;
                CoreSettings.ServiceProvider = () => settings;
                BrowserVideoSurface.StoodDown = false;
                BrowserVideoGate.EngineAccepts = (p, _) => BrowserVideoSurface.Map(p) != null;
                BrowserVideoSurface.Create = () => new BrowserVideoSurface(sc => { scripts.Add(sc); return Task.FromResult<string?>("true"); });
                o.Time = clock;
                var scheduler = new MandatoryVideoScheduler(o, new StillTime(), () => clips) { DurationOf = durations };
                o.Scheduler = scheduler;
                CoreEngine.Video = scheduler;
                await body(o, scheduler, clips, scripts, clock);
            }
            finally
            {
                o.Scheduler.ForceCleanup();
                o.CloseAll();
                (CorePaths.EffectiveAssetsProvider, CoreSettings.ServiceProvider, BrowserVideoGate.EngineAccepts,
                    BrowserVideoSurface.Create, BrowserVideoSurface.StoodDown, o.Scheduler, o.Time, o.CreditLookup, CoreEngine.Video) = saved;
                try { Directory.Delete(dir, true); } catch { }
            }
        });

    /// <summary>WPF #5091: MandatoryVideoFillShortWithOthers keeps short clips in the queue, plans other
    /// local clips into fillUrls with loopUntilMs, and extends the safety deadline past the first clip's length.</summary>
    [Fact]
    public Task Browser_minimum_fill_plans_other_clips_passes_fillUrls_and_extends_safety_deadline() =>
        RunBrowserMinFill(["a.mp4", "b.mp4", "c.mp4"],
            p => Path.GetFileName(p) switch { "a.mp4" => 5.0, "b.mp4" => 6.0, "c.mp4" => 7.0, _ => null },
            async (o, scheduler, clips, scripts, clock) =>
            {
                Assert.True(scheduler.Trigger(strictOverride: false));
                scheduler.ForceCleanup();

                Assert.True(scheduler.Trigger(strictOverride: false, path: clips[0]));
                o.Show(clips[0], strict: false);
                var page = Assert.IsType<MandatoryVideoOverlay.BrowserPlayback>(o.Browser).Views[0];
                page.View.OnNavigationCompleted(new Uri("about:blank"));
                await Task.Delay(15);
                Dispatcher.UIThread.RunJobs();

                var boot = scripts.Single(sc => sc.StartsWith("(function(c)"));
                Assert.Contains("\"loopUntilMs\":15000", boot);
                Assert.True(boot.Contains(BrowserVideoSurface.Map(clips[1])!) || boot.Contains(BrowserVideoSurface.Map(clips[2])!));

                SendBrowser(page, new { type = "playing" });
                SendBrowser(page, new { type = "meta", durationMs = 5000 });
                o.GuardTick();
                clock.Advance(TimeSpan.FromSeconds(12));
                o.PlayedSkew = 12;
                o.GuardTick();
                Assert.True(scheduler.IsPlaying, "safety deadline and overran guard must allow for planned fill clips");
            });

    /// <summary>WPF #5091: a pool of one clip falls back to looping in place (empty fillUrls, loopUntilMs > 0);
    /// credited clips neither loop nor fill.</summary>
    [Fact]
    public Task Browser_minimum_fill_falls_back_to_loop_for_single_clip_and_skips_credited() =>
        RunBrowserMinFill(["solo.mp4"], _ => 5.0, async (o, scheduler, clips, scripts, clock) =>
        {
            Assert.True(scheduler.Trigger(strictOverride: false, path: clips[0]));
            o.Show(clips[0], strict: false);
            var page = o.Browser!.Views[0];
            page.View.OnNavigationCompleted(new Uri("about:blank"));
            await Task.Delay(15);
            Dispatcher.UIThread.RunJobs();

            var boot = scripts.Last(sc => sc.StartsWith("(function(c)"));
            Assert.Contains("\"loopUntilMs\":15000", boot);
            Assert.Contains("\"fillUrls\":[]", boot);

            SendBrowser(page, new { type = "playing" });
            SendBrowser(page, new { type = "meta", durationMs = 5000 });
            o.GuardTick();
            clock.Advance(TimeSpan.FromSeconds(12));
            o.PlayedSkew = 12;
            o.GuardTick();
            Assert.True(scheduler.IsPlaying, "single-clip loop fallback must extend safety deadline for 3 passes");
            scheduler.ForceCleanup();

            scripts.Clear();
            o.CreditLookup = _ => new ScrolllerCacheMeta("clip", "credited_sub");
            Assert.True(scheduler.Trigger(strictOverride: false, path: clips[0]));
            o.Show(clips[0], strict: false);
            page = o.Browser!.Views[0];
            page.View.OnNavigationCompleted(new Uri("about:blank"));
            await Task.Delay(15);
            Dispatcher.UIThread.RunJobs();

            boot = scripts.Last(sc => sc.StartsWith("(function(c)"));
            Assert.Contains("\"loopUntilMs\":0", boot);
            Assert.Contains("\"fillUrls\":[]", boot);
        });

    private static void SendBrowser(BrowserVideoSurface page, object message)
    {
        var json = JsonSerializer.SerializeToElement(message);
        var body = new Dictionary<string, JsonElement> { ["session"] = JsonSerializer.SerializeToElement(page.SessionId) };
        foreach (var p in json.EnumerateObject()) body[p.Name] = p.Value;
        page.View.OnWebMessage(JsonSerializer.Serialize(body));
    }
}
