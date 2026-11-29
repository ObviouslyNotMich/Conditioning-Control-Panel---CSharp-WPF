using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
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
using ConditioningControlPanel.Services.Browser;
using ConditioningControlPanel.Services.Video;
using ConditioningControlPanel.Services.Video.Browser;
using ConditioningControlPanel.Services.Video.Floating;
using Xunit;

namespace CCP.Avalonia.Tests;

public sealed class VideoPartBParityTests
{
    private static void Setup()
    {
        if (Application.Current is null)
            global::ConditioningControlPanel.Avalonia.Program.BuildAvaloniaApp()
                .UseSkia().WithInterFont()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                .SetupWithoutStarting();
    }

    private sealed class StubHost : IMandatoryVideoHost
    {
        public int FloatingLimit => 1;
        public int FloatingUp => 0;
        public int ShowCalls;
        public int CloseCalls;
        public void Show(string path, bool strict) => ShowCalls++;
        public double CloseAll() { CloseCalls++; return 0; }
        public void ShowMessage(AttentionVerdict verdict, int ms, Action then) => then();
    }

    private sealed class StubBubbleHost : IBubbleCountHost
    {
        public int CloseCalls;
        public void Show(string path, int difficulty, bool strict, Action<bool> onComplete) { }
        public void ShowMessage(string text, int ms, Action then) { }
        public void CloseAll() => CloseCalls++;
        public double LastVideoDurationSeconds => 0;
    }

    private sealed class FakeDecoder : IMandatoryPlayback
    {
        public long Time { get; set; }
        public long Length => 60_000;
        public bool IsPlaying => !Paused && !Stopped;
        public bool IsSeekable => true;
        public bool HasVideo => true;
        public bool Paused, Stopped;
        public bool? AudioOff;
        public void SetPause(bool paused) => Paused = paused;
        public void SetAudioOff(bool off) => AudioOff = off;
        public void Stop() => Stopped = true;
        public void Dispose() { }
    }

    // ---- Item 1: Test button interaction reset ----

    [Fact]
    public Task Test_button_prompts_on_web_video_and_force_resets_takeover_and_queue() => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        Setup();
        var prevVideo = CoreEngine.Video;
        var prevTearDown = BrowserMediaSession.Shared.TearDownTakeover;
        var host = new StubHost();
        var video = new MandatoryVideoScheduler(host, library: () => new[] { "/test/clip.mp4" })
        {
            DeferTrigger = LockCardWindow.DeferVideo,
        };
        CoreEngine.Video = video;
        var teardownCalls = 0;
        BrowserMediaSession.Shared.TearDownTakeover = () => teardownCalls++;
        var card = new VideoFeatureControl();
        var window = new Window { Content = card };
        window.Show();
        try
        {
            BrowserMediaSession.Shared.ReplaceSession(BrowserMediaSession.MediaOwner.Remote, takeover: true);
            LockCardWindow.BeginWebVideoTakeover();
            Assert.True(LockCardWindow.DeferVideo(() => { }));
            Assert.True(LockCardWindow.HasPendingInteraction);

            // Click Test -> "Please Wait" dialog, answer No: nothing resets, video does not start.
            card.FindControl<Button>("BtnTestVideo")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            var noDialog = Assert.Single(window.OwnedWindows.OfType<MessageDialog>());
            Assert.Equal("Please Wait", noDialog.Title);
            Assert.Contains("Another interaction is in progress (WebVideo).", noDialog.FindControl<TextBlock>("TxtMessage")!.Text);
            noDialog.FindControl<Button>("BtnCancel")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await card.TestVideoRun;
            Assert.Equal(0, teardownCalls);
            Assert.True(BrowserMediaSession.Shared.HoldsScreen);
            Assert.True(LockCardWindow.WebVideoClaimed);
            Assert.True(LockCardWindow.HasPendingInteraction);
            Assert.False(video.IsPlaying);

            // Click Test again -> panic closes the pending prompt cleanly.
            card.FindControl<Button>("BtnTestVideo")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            var panicDialog = Assert.Single(window.OwnedWindows.OfType<MessageDialog>());
            PanicSurfaces.All.Single(s => s.Id == "video-test-error").Stop(null);
            Assert.False(panicDialog.IsVisible);
            await card.TestVideoRun;
            Assert.False(video.IsPlaying);

            // Click Test again -> answer Yes: tears down web takeover, clears queue, starts video.
            card.FindControl<Button>("BtnTestVideo")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            var yesDialog = Assert.Single(window.OwnedWindows.OfType<MessageDialog>());
            yesDialog.FindControl<Button>("BtnOk")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await card.TestVideoRun;
            Assert.Equal(1, teardownCalls);
            Assert.False(BrowserMediaSession.Shared.HoldsScreen);
            Assert.False(LockCardWindow.WebVideoClaimed);
            Assert.False(LockCardWindow.HasPendingInteraction);
            Assert.True(video.IsPlaying);
        }
        finally
        {
            video.ForceCleanup();
            LockCardWindow.ForceResetInteractionQueue();
            BrowserMediaSession.Shared.OnMediaStopped("test-cleanup");
            BrowserMediaSession.Shared.TearDownTakeover = prevTearDown;
            foreach (var w in window.OwnedWindows.ToArray()) w.Close();
            window.Close();
            CoreEngine.Video = prevVideo;
        }
    });

    [Fact]
    public Task Test_button_stuck_video_reset_also_clears_web_takeover_and_queue() => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        Setup();
        var prevVideo = CoreEngine.Video;
        var prevTearDown = BrowserMediaSession.Shared.TearDownTakeover;
        var host = new StubHost();
        var video = new MandatoryVideoScheduler(host, library: () => new[] { "/test/clip.mp4" })
        {
            DeferTrigger = LockCardWindow.DeferVideo,
        };
        CoreEngine.Video = video;
        var teardownCalls = 0;
        BrowserMediaSession.Shared.TearDownTakeover = () => teardownCalls++;
        var card = new VideoFeatureControl();
        var window = new Window { Content = card };
        window.Show();
        try
        {
            Assert.True(video.Trigger(strictOverride: false));
            Assert.True(video.IsPlaying);
            BrowserMediaSession.Shared.ReplaceSession(BrowserMediaSession.MediaOwner.Autonomy, takeover: true);
            Assert.True(LockCardWindow.DeferVideo(() => { }));

            card.FindControl<Button>("BtnTestVideo")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            var dialog = Assert.Single(window.OwnedWindows.OfType<MessageDialog>());
            Assert.Equal("Video Playing", dialog.Title);
            dialog.FindControl<Button>("BtnOk")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await card.TestVideoRun;

            Assert.Equal(1, teardownCalls);
            Assert.False(BrowserMediaSession.Shared.HoldsScreen);
            Assert.False(LockCardWindow.HasPendingInteraction);
            Assert.True(host.CloseCalls >= 1);
            Assert.True(video.IsPlaying);
        }
        finally
        {
            video.ForceCleanup();
            LockCardWindow.ForceResetInteractionQueue();
            BrowserMediaSession.Shared.OnMediaStopped("test-cleanup");
            BrowserMediaSession.Shared.TearDownTakeover = prevTearDown;
            foreach (var w in window.OwnedWindows.ToArray()) w.Close();
            window.Close();
            CoreEngine.Video = prevVideo;
        }
    });

    [Fact]
    public Task Test_button_force_reset_clears_busy_bubble_count_and_verdict_messages_so_video_starts() => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        Setup();
        var prevVideo = CoreEngine.Video;
        var prevBubble = CoreEngine.BubbleCount;
        var prevBubbleStrict = CoreSettings.Current.BubbleCountStrictLock;
        CoreSettings.Current.BubbleCountStrictLock = false;
        var host = new StubHost();
        var video = new MandatoryVideoScheduler(host, library: () => new[] { "/test/clip.mp4" })
        {
            DeferTrigger = LockCardWindow.DeferVideo,
        };
        var bubbleHost = new StubBubbleHost();
        var bubble = new BubbleCountScheduler(bubbleHost, library: () => new[] { "/test/bubble.mp4" });
        CoreEngine.Video = video;
        CoreEngine.BubbleCount = bubble;
        var card = new VideoFeatureControl();
        var window = new Window { Content = card };
        window.Show();
        try
        {
            // Part A: active BubbleCount blocks Test -> Yes force-cleans BubbleCount and starts video immediately.
            bubble.Trigger(forceTest: true);
            Assert.True(bubble.IsBusy);
            card.FindControl<Button>("BtnTestVideo")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            var bubbleDialog = Assert.Single(window.OwnedWindows.OfType<MessageDialog>());
            Assert.Equal("Please Wait", bubbleDialog.Title);
            Assert.Contains("Another interaction is in progress (BubbleCount).", bubbleDialog.FindControl<TextBlock>("TxtMessage")!.Text);
            bubbleDialog.FindControl<Button>("BtnOk")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await card.TestVideoRun;
            Assert.False(bubble.IsBusy);
            Assert.True(bubbleHost.CloseCalls >= 1);
            Assert.False(LockCardWindow.HasPendingInteraction);
            Assert.True(video.IsPlaying);

            video.ForceCleanup();
            Assert.False(video.IsPlaying);

            // Part B: stuck verdict message window blocks Test -> Yes closes it and starts video immediately.
            MandatoryVideoOverlay.Instance.ShowMessage(AttentionVerdict.Fail, 60_000, () => { });
            Assert.NotEmpty(MandatoryVideoOverlay.Instance.Messages);
            card.FindControl<Button>("BtnTestVideo")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();
            var msgDialog = Assert.Single(window.OwnedWindows.OfType<MessageDialog>());
            Assert.Equal("Please Wait", msgDialog.Title);
            Assert.Contains("Another interaction is in progress (Video).", msgDialog.FindControl<TextBlock>("TxtMessage")!.Text);
            msgDialog.FindControl<Button>("BtnOk")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await card.TestVideoRun;
            Assert.Empty(MandatoryVideoOverlay.Instance.Messages);
            Assert.False(LockCardWindow.HasPendingInteraction);
            Assert.True(video.IsPlaying);
        }
        finally
        {
            video.ForceCleanup();
            bubble.ForceCleanup();
            MandatoryVideoOverlay.Instance.CloseMessages();
            LockCardWindow.ForceResetInteractionQueue();
            foreach (var w in window.OwnedWindows.ToArray()) w.Close();
            window.Close();
            CoreEngine.Video = prevVideo;
            CoreEngine.BubbleCount = prevBubble;
            CoreSettings.Current.BubbleCountStrictLock = prevBubbleStrict;
        }
    });

    // ---- Item 2: Floating reveal & close motion ----

    [Fact]
    public Task FloatingVideoReveal_animates_reveal_and_vanish_and_cancel_finishes_vanish_once() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        Setup();
        var visual = new Border { Width = 320, Height = 180 };
        var window = new Window { ShowActivated = false, Content = visual };
        double now = 0;
        Action? nextFrame = null;
        var audioHeld = new List<bool>();
        var reveal = new FloatingVideoReveal(window, audioHeld.Add, visual, () => now, f => nextFrame = f);
        try
        {
            var revealedCount = 0;
            reveal.Present(animate: true, () => revealedCount++);
            Assert.True(window.IsVisible);
            Assert.Equal(FloatingSpawnLook.RevealFrom, reveal.CurrentScale, 6);
            Assert.Equal(0, revealedCount);
            Assert.NotNull(nextFrame);

            now = FloatingSpawnLook.RevealMs / 2.0;
            var tick = nextFrame!; nextFrame = null; tick();
            Assert.InRange(reveal.CurrentScale, FloatingSpawnLook.RevealFrom + 0.15, 0.99);
            Assert.Equal(0, revealedCount);

            now = FloatingSpawnLook.RevealMs;
            tick = nextFrame!; nextFrame = null; tick();
            Assert.Equal(1.0, reveal.CurrentScale, 6);
            Assert.Null(visual.RenderTransform);
            Assert.Equal(1, revealedCount);
            Assert.Null(nextFrame);

            // Natural close vanish animates from 1.0 down to 0.0 and runs done once.
            var vanishDone = 0;
            reveal.Vanish(animate: true, () => vanishDone++);
            Assert.Equal(1.0, reveal.CurrentScale, 6);
            Assert.True(audioHeld[^1]);
            Assert.Equal(0, vanishDone);

            now += FloatingSpawnLook.VanishMs / 2.0;
            tick = nextFrame!; nextFrame = null; tick();
            Assert.InRange(reveal.CurrentScale, 0.5, 0.99);
            Assert.Equal(0, vanishDone);

            // Panic/Cancel mid-vanish completes immediately and ignores any stale frame tick.
            var stale = nextFrame!;
            reveal.Cancel();
            Assert.Equal(1, vanishDone);
            Assert.Null(visual.RenderTransform);
            stale();
            Assert.Equal(1, vanishDone);

            // Reduced motion completes synchronously with no transform.
            var reducedVisual = new Border();
            var reducedWin = new Window { ShowActivated = false, Content = reducedVisual };
            var reducedReveal = new FloatingVideoReveal(reducedWin, visual: reducedVisual, nowMs: () => now, requestFrame: _ => Assert.Fail("reduced motion must not animate"));
            var reducedRevealed = 0;
            var reducedVanished = 0;
            try
            {
                reducedReveal.Present(animate: false, () => reducedRevealed++);
                Assert.Equal(1, reducedRevealed);
                Assert.Null(reducedVisual.RenderTransform);
                reducedReveal.Vanish(animate: false, () => reducedVanished++);
                Assert.Equal(1, reducedVanished);
            }
            finally { reducedReveal.Close(); }
        }
        finally { reveal.Close(); }
        return Task.CompletedTask;
    });

    [Fact]
    public Task Joined_floating_window_animates_natural_end_and_panic_cancels_vanish() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        Setup();
        var s = CoreSettings.Current;
        var saved = (s.MandatoryVideoFloating, s.MandatoryVideoFloatingCount, s.MandatoryVideoFloatingTogether,
            s.MandatoryVideoFloatingKeepSound, s.AudioDuckingEnabled, s.GentleVisuals, s.StrictLockEnabled,
            s.AttentionChecksEnabled, s.VideoMaxDurationSeconds, s.FlashEnabled);
        var prevMotion = MandatoryVideoOverlay.FloatingMotionLevel;
        (s.MandatoryVideoFloating, s.MandatoryVideoFloatingCount, s.MandatoryVideoFloatingTogether,
            s.MandatoryVideoFloatingKeepSound, s.AudioDuckingEnabled, s.GentleVisuals, s.StrictLockEnabled,
            s.AttentionChecksEnabled, s.VideoMaxDurationSeconds, s.FlashEnabled)
            = (true, 3, false, false, false, false, false, false, 0, false);
        var decoders = new List<FakeDecoder>();
        var overlay = new MandatoryVideoOverlay(() => { var d = new FakeDecoder(); decoders.Add(d); return d; });
        overlay.Scheduler = new MandatoryVideoScheduler(overlay, library: () => new[] { "/v/a.mp4", "/v/b.mp4", "/v/c.mp4" });
        try
        {
            MandatoryVideoOverlay.FloatingMotionLevel = () => MotionLevel.Full;
            Assert.True(overlay.Scheduler.Trigger(userInitiated: false));
            overlay.Show("/v/first.mp4", strict: false);
            Assert.True(overlay.TryFloatingTrigger(userInitiated: true));
            Assert.True(overlay.TryFloatingTrigger(userInitiated: true));
            Assert.Equal(2, overlay.Floaters.Count);
            var joined = overlay.Floaters[0];
            var joinedWin = joined.Window;
            var wmJoined = overlay.Floaters[1];
            var wmWin = wmJoined.Window;
            Assert.IsType<ScaleTransform>(((Control)joinedWin.Content!).RenderTransform);

            // External WM close mid-vanish immediately runs finish and stops its decoder.
            overlay.CloseInstance(wmJoined, "clip ended", watchedToEnd: true, animate: true);
            Assert.Equal(1, overlay.VanishingCount);
            Assert.False(decoders[2].Stopped);
            wmWin.Close();
            Assert.Equal(0, overlay.VanishingCount);
            Assert.True(decoders[2].Stopped);

            // Natural end starts vanish animation: audio silenced & refocused, window held in _vanishing.
            overlay.CloseInstance(joined, "clip ended", watchedToEnd: true, animate: true);
            Assert.Empty(overlay.Floaters);
            Assert.Equal(1, overlay.VanishingCount);
            Assert.True(decoders[1].AudioOff);
            Assert.False(decoders[0].AudioOff);
            Assert.True(joinedWin.IsVisible);

            // Panic immediately finishes the vanishing window and stops its decoder.
            overlay.Scheduler.ForceCleanup();
            Assert.Equal(0, overlay.VanishingCount);
            Assert.False(joinedWin.IsVisible);
            Assert.True(decoders[1].Stopped);

            // Reduced motion closes natural end synchronously without entering _vanishing (fresh overlay avoids _pendingStop race).
            MandatoryVideoOverlay.FloatingMotionLevel = () => MotionLevel.Reduced;
            var reducedOverlay = new MandatoryVideoOverlay(() => new FakeDecoder());
            reducedOverlay.Scheduler = new MandatoryVideoScheduler(reducedOverlay, library: () => new[] { "/v/a.mp4", "/v/b.mp4" });
            try
            {
                Assert.True(reducedOverlay.Scheduler.Trigger(userInitiated: false));
                reducedOverlay.Show("/v/first.mp4", strict: false);
                Assert.True(reducedOverlay.TryFloatingTrigger(userInitiated: true));
                var reducedJoined = Assert.Single(reducedOverlay.Floaters);
                var reducedWin = reducedJoined.Window;
                Assert.Null(((Control)reducedWin.Content!).RenderTransform);
                reducedOverlay.CloseInstance(reducedJoined, "clip ended", watchedToEnd: true, animate: true);
                Assert.Equal(0, reducedOverlay.VanishingCount);
                Assert.False(reducedWin.IsVisible);
            }
            finally { reducedOverlay.Scheduler.ForceCleanup(); reducedOverlay.CloseAll(); }
        }
        finally
        {
            MandatoryVideoOverlay.FloatingMotionLevel = prevMotion;
            overlay.Scheduler.ForceCleanup();
            overlay.CloseAll();
            (s.MandatoryVideoFloating, s.MandatoryVideoFloatingCount, s.MandatoryVideoFloatingTogether,
                s.MandatoryVideoFloatingKeepSound, s.AudioDuckingEnabled, s.GentleVisuals, s.StrictLockEnabled,
                s.AttentionChecksEnabled, s.VideoMaxDurationSeconds, s.FlashEnabled) = saved;
        }
        return Task.CompletedTask;
    });

    // ---- Item 3: Browser minimum fill & loop + card toggles ----

    [Fact]
    public Task Browser_minimum_fill_plans_other_clips_and_loop_arms_safety_deadline() => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        Setup();
        var dir = Directory.CreateTempSubdirectory("ccp-video-minfill-").FullName;
        var prevAssets = CorePaths.EffectiveAssetsProvider;
        var prevSettings = CoreSettings.ServiceProvider;
        var prevGate = BrowserVideoGate.EngineAccepts;
        var prevCreate = BrowserVideoSurface.Create;
        var prevStoodDown = BrowserVideoSurface.StoodDown;
        var prevScheduler = MandatoryVideoOverlay.Instance.Scheduler;
        var prevEngineVideo = CoreEngine.Video;
        var settings = new SettingsService();
        try
        {
            var videosDir = Path.Combine(dir, "videos");
            Directory.CreateDirectory(videosDir);
            var sample = Path.Combine(AppContext.BaseDirectory, "Assets", "bubblecount-2s.mp4");
            var a = Path.Combine(videosDir, "a.mp4");
            var b = Path.Combine(videosDir, "b.mp4");
            var c = Path.Combine(videosDir, "c.mp4");
            File.Copy(sample, a); File.Copy(sample, b); File.Copy(sample, c);

            CorePaths.EffectiveAssetsProvider = () => dir;
            CoreSettings.ServiceProvider = () => settings;
            var s = settings.Current;
            (s.BrowserVideoEngineEnabled, s.AudioOutputDeviceId, s.DualMonitorEnabled, s.MasterVolume) = (true, "", false, 80);
            (s.AttentionChecksEnabled, s.MandatoryVideoFloating, s.GentleVisuals, s.AudioDuckingEnabled) = (false, false, false, false);
            (s.VideoMinDurationSeconds, s.VideoMaxDurationSeconds) = (15, 0);
            (s.MandatoryVideoLoopShortClips, s.MandatoryVideoFillShortWithOthers) = (false, true);

            var durations = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase) { [a] = 5, [b] = 6, [c] = 7 };
            var scripts = new List<string>();
            BrowserVideoSurface.StoodDown = false;
            BrowserVideoGate.EngineAccepts = (p, k) => !BrowserUnsafeVideoCache.Contains(p, k) && BrowserVideoSurface.Map(p) != null;
            BrowserVideoSurface.Create = () => new BrowserVideoSurface(js => { scripts.Add(js); return Task.FromResult<string?>("true"); });

            var o = MandatoryVideoOverlay.Instance;
            var scheduler = new MandatoryVideoScheduler(o, library: () => new[] { a, b, c })
            {
                DurationOf = p => durations.TryGetValue(p, out var d) ? d : null,
            };
            o.Scheduler = scheduler;
            CoreEngine.Video = scheduler;

            // Fill mode keeps short clips in the pool, plans fill URLs, and extends SafetyDurationSeconds.
            Assert.True(scheduler.Trigger(strictOverride: false));
            for (var i = 0; i < 100 && o.Windows.Count == 0; i++) await Task.Delay(50);
            Assert.Equal(3, scheduler.LastFunnelDuration);
            Assert.Equal(3, scheduler.LocalFillPool.Count);
            var browser = Assert.IsType<MandatoryVideoOverlay.BrowserPlayback>(o.Browser);
            var surface = browser.Views[0];
            Assert.Equal(15_000, surface.LoopUntilMs);
            Assert.NotEmpty(surface.FillUrls);
            Assert.True(o.FillSeconds > 0);
            Assert.True(o.SafetyDurationSeconds(5) >= 15);

            surface.View.OnNavigationCompleted(new Uri("about:blank"));
            await Task.Delay(10);
            var initJs = scripts.Single(x => x.StartsWith("(function(c)"));
            Assert.Contains("\"loopUntilMs\":15000", initJs);
            Assert.Contains("\"fillUrls\":[", initJs);

            scheduler.ForceCleanup();

            // Loop-only mode (fill off): sends loopUntilMs with empty fillUrls and counts passes on meta.
            scripts.Clear();
            (s.MandatoryVideoLoopShortClips, s.MandatoryVideoFillShortWithOthers) = (true, false);
            Assert.True(scheduler.Trigger(strictOverride: false));
            for (var i = 0; i < 100 && o.Windows.Count == 0; i++) await Task.Delay(50);
            surface = o.Browser!.Views[0];
            Assert.Equal(15_000, surface.LoopUntilMs);
            Assert.Empty(surface.FillUrls);
            surface.View.OnNavigationCompleted(new Uri("about:blank"));
            await Task.Delay(10);
            var metaMsg = JsonSerializer.Serialize(new { session = surface.SessionId, type = "meta", durationMs = 5000 });
            surface.View.OnWebMessage(metaMsg);
            Assert.Equal(3, o.LoopPasses);
            Assert.Equal(15.0, o.SafetyDurationSeconds(5.0), 3);

            scheduler.ForceCleanup();

            // Card toggles round-trip both settings.
            var card = new VideoFeatureControl();
            var win = new Window { Content = card };
            win.Show();
            try
            {
                var chkLoop = card.FindControl<CheckBox>("ChkVideoLoopShort")!;
                var chkFill = card.FindControl<CheckBox>("ChkVideoFillShort")!;
                Assert.True(chkLoop.IsChecked);
                Assert.False(chkFill.IsChecked);
                chkFill.IsChecked = true;
                Assert.True(s.MandatoryVideoFillShortWithOthers);
                chkLoop.IsChecked = false;
                Assert.False(s.MandatoryVideoLoopShortClips);
            }
            finally { win.Close(); }
        }
        finally
        {
            MandatoryVideoOverlay.Instance.Scheduler.ForceCleanup();
            MandatoryVideoOverlay.Instance.CloseAll();
            MandatoryVideoOverlay.Instance.Scheduler = prevScheduler;
            CoreEngine.Video = prevEngineVideo;
            BrowserVideoSurface.Create = prevCreate;
            BrowserVideoSurface.StoodDown = prevStoodDown;
            BrowserVideoGate.EngineAccepts = prevGate;
            CoreSettings.ServiceProvider = prevSettings;
            CorePaths.EffectiveAssetsProvider = prevAssets;
            try { Directory.Delete(dir, recursive: true); } catch { }
        }
    });
}
