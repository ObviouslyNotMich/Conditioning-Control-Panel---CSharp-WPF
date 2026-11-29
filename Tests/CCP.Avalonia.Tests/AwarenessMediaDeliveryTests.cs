using System;
using System.IO;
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
using ConditioningControlPanel.Avalonia.Views.Windows;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.Awareness;
using ConditioningControlPanel.Services.Bark;
using Xunit;
using AvApp = ConditioningControlPanel.Avalonia.App;

namespace CCP.Avalonia.Tests;

/// <summary>Panic-safe queued avatar speech delivery and live media-reaction wiring for Awareness v2.</summary>
public sealed class AwarenessMediaDeliveryTests
{
    private static void EnsureHeadlessApp()
    {
        if (Application.Current is null)
            global::ConditioningControlPanel.Avalonia.Program.BuildAvaloniaApp().UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
    }

    private sealed class FakeForeground : IForegroundProbe { public ForegroundSample? Read() => new(new IntPtr(1), "Spotify Premium", "spotify", false); }
    private sealed class FakeInput : IInputProbe { public int IdleSeconds => 0; public bool IsTypingBurst => false; public void Start() { } public void Stop() { } public void Dispose() { } }
    private sealed class FakeMic : IMicrophoneProbe { public bool IsInUse(DateTime at) => false; }
    private sealed class FakeMediaWatcher : IMediaWatcher
    {
        public MediaSample? Sample;
        public int Starts, Stops;
        public bool Disposed;
        public MediaSample? Current => Sample;
        public bool IsAvailable => !Disposed;
        public void Start() => Starts++;
        public void Stop() => Stops++;
        public void Dispose() => Disposed = true;
    }
    private sealed class FakeLineSource : IAwarenessLineSource
    {
        public bool IsAvailable { get; set; } = true;
        public Func<ContextFrame, CancellationToken, Task<AwarenessReply>> Behavior { get; set; } = static (_, _) => Task.FromResult(AwarenessReply.Pass);
        public Task<AwarenessReply> RequestAsync(ContextFrame frame, CancellationToken cancellationToken) => Behavior(frame, cancellationToken);
    }

    private static void QueueOffUiThread(Action work)
    {
        using var posted = new ManualResetEventSlim();
        Exception? err = null;
        ThreadPool.QueueUserWorkItem(_ => { try { work(); } catch (Exception ex) { err = ex; } finally { posted.Set(); } });
        Assert.True(posted.Wait(TimeSpan.FromSeconds(5)));
        if (err != null) throw new AggregateException(err);
    }

    [Fact]
    public Task QueuedAvatarSpeechIsDroppedWhenPanicOrStopRunsBeforeDelivery() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureHeadlessApp();
        using var scope = new TestSettingsScope();
        (CoreSettings.Current.AvatarEnabled, CoreSettings.Current.AvatarMuted) = (true, false);
        var tube = new AvatarTubeWindow(null) { SpeechAudioPlayer = (_, _, _, done) => done?.Invoke() };
        try
        {
            tube.Show();
            Dispatcher.UIThread.RunJobs();
            var text = tube.FindControl<TextBlock>("TxtSpeech")!;
            var bubble = tube.FindControl<Border>("SpeechBubble")!;

            QueueOffUiThread(() => tube.SpeakAwarenessLine("should not speak after panic", doubleBounce: true));
            tube.PanicSilence();
            Dispatcher.UIThread.RunJobs();
            Assert.False(tube.HasBubbleUp); Assert.False(bubble.IsVisible); Assert.NotEqual("should not speak after panic", text.Text);

            QueueOffUiThread(() => tube.SpeakAwarenessLine("should not speak after observer stop", doubleBounce: false));
            AvApp.StopAwarenessObserverForPanic();
            Dispatcher.UIThread.RunJobs();
            Assert.False(tube.HasBubbleUp); Assert.False(bubble.IsVisible); Assert.NotEqual("should not speak after observer stop", text.Text);

            QueueOffUiThread(() => tube.GigglePriority("queued bark after panic", aiGenerated: false, unprompted: true));
            tube.PanicSilence();
            Dispatcher.UIThread.RunJobs();
            Assert.False(tube.HasBubbleUp); Assert.False(bubble.IsVisible); Assert.NotEqual("queued bark after panic", text.Text);
        }
        finally { tube.Close(); Dispatcher.UIThread.RunJobs(); }
        return Task.CompletedTask;
    });

    [Fact]
    public Task LiveMediaReactionDeliversThroughArbiterSpeakerAndStopsCleanlyOnPanicAndExit() => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        EnsureHeadlessApp();
        var dir = Directory.CreateTempSubdirectory("ccp-awareness-media-").FullName;
        var now = new DateTime(2026, 8, 7, 10, 0, 0, DateTimeKind.Local);
        var ledger = new ActivityLedger(Path.Combine(dir, "awareness_ledger.json"), () => now, () => 30);
        var oldLive = (AwarenessLive.Ledger, AwarenessLive.Memory, AwarenessLive.ResetObserverState, AwarenessLive.ResetPacingState, AwarenessLive.ForgetPacingState, AwarenessLive.ObserverEnabled);
        var oldSeams = (AvatarAwarenessSpeaker.RaiseBark, AvatarAwarenessSpeaker.DeliverLine, AvatarAwarenessSpeaker.CompanionBusy,
            AvatarAwarenessSpeaker.LineSpoken, AvatarAwarenessSpeaker.MuteKeywordEcho, BrainAwarenessLineSource.BrainProvider, BrainAwarenessLineSource.AiProvider, WindowAwarenessService.V2OwnsReactionsProvider);
        var (oldHook, oldPost, oldArbiter, oldTube, oldEcho, oldPause, wasRunning) =
            (WindowAwarenessService.V2Lifecycle, AwarenessObserver.PostToUi, AwarenessV2Routing.Arbiter, BarkHead.TubeProvider, BarkHead.EchoTarget, AwarenessPause.PausedUntil, AvApp.WindowAwareness.IsRunning);
        var oldEntitlement = (AwarenessObserver.EntitlementProvider, CoreEntitlement.HasPremiumProvider);
        var flags = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic;
        var liveLock = typeof(AwarenessLive).GetField("Lock", flags)!.GetValue(null)!;
        var frameField = typeof(AwarenessLive).GetField("_lastFrame", flags)!;
        var timeField = typeof(AwarenessLive).GetField("_lastFrameAt", flags)!;
        object? oldFrame, oldAt;
        lock (liveLock) { oldFrame = frameField.GetValue(null); oldAt = timeField.GetValue(null); }

        using var scope = new TestSettingsScope();
        var tube = new AvatarTubeWindow(null) { SpeechAudioPlayer = (_, _, _, done) => done?.Invoke() };
        try
        {
            var s = CoreSettings.Current;
            (s.UseAwarenessV2, s.AwarenessModeEnabled, s.AwarenessConsentGiven, s.AwarenessConsentShownV2) = (true, true, true, true);
            (s.AwarenessIntensity, s.AvatarEnabled, s.AvatarMuted, s.BarkChatSuppressionMs) = (AwarenessIntensity.Unhinged, true, false, 0);
            CoreEntitlement.HasPremiumProvider = () => true;
            AwarenessObserver.EntitlementProvider = () => WindowAwarenessService.HasEntitlement;
            AwarenessObserver.PostToUi = null;
            AwarenessPause.Resume();
            AwarenessLive.Clear();
            tube.Show();
            Dispatcher.UIThread.RunJobs();
            AvApp.WindowAwareness.Stop();

            var bark = new BarkEngine(() => BarkRuleSet.Empty);
            (BarkHead.TubeProvider, BarkHead.EchoTarget) = (() => tube, () => KeywordTriggerHead.Engine);
            BarkHead.SeedAwarenessMouth(bark);
            var barkCalls = 0;
            AvatarAwarenessSpeaker.RaiseBark = _ => { barkCalls++; return true; };

            var media = new FakeMediaWatcher();
            var mediaDelivered = new TaskCompletionSource<ContextFrame>(TaskCreationOptions.RunContinuationsAsynchronously);
            var panicEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var panicPhase = false;
            var lineSource = new FakeLineSource
            {
                Behavior = async (frame, ct) =>
                {
                    if (frame.Transition != TransitionKind.MediaChanged || frame.NowPlaying == null) return AwarenessReply.Pass;
                    if (!panicPhase) { mediaDelivered.TrySetResult(frame); return new AwarenessReply($"looping {frame.NowPlaying.Title} again", null, false); }
                    panicEntered.TrySetResult();
                    await Task.Delay(TimeSpan.FromSeconds(10), ct);
                    return new AwarenessReply("should never speak after panic", null, false);
                }
            };

            var observer = AvApp.CreateAwarenessObserver(ledger, new FakeForeground(), new FakeInput(), new FakeMic(),
                media: media, lineSource: lineSource, localClock: () => now);
            AvApp.InstallPrivacyLedger(ledger, observer);
            Assert.Same(observer.Arbiter, AwarenessV2Routing.Arbiter);
            Assert.True(AwarenessV2Routing.IsActive);
            Assert.True(WindowAwarenessService.V2OwnsReactionsProvider!());

            async Task StepMedia(string title, int posSec)
            {
                media.Sample = new MediaSample(title, "Artist", "Playing", TimeSpan.FromSeconds(posSec));
                now = now.AddSeconds(2);
                await observer.TickAsync(now);
            }

            using (var awareness = new WindowAwarenessService(() => ""))
            {
                awareness.Start();
                Assert.True(observer.IsRunning); Assert.True(observer.MediaSignalAvailable); Assert.Equal(1, media.Starts);
                media.Sample = new MediaSample("Track A", "Artist", "Playing", TimeSpan.FromSeconds(200));
                await observer.TickAsync(now);
                now = now.AddSeconds(AwarenessObserver.DwellGateSeconds + 1);
                await observer.TickAsync(now);

                await StepMedia("Track B", 200); await StepMedia("Track B", 2); await StepMedia("Track B", 200); await StepMedia("Track B", 2);
                var seen = await mediaDelivered.Task.WaitAsync(TimeSpan.FromSeconds(5));
                Assert.Equal("Track B", seen.NowPlaying?.Title);
                await Task.Delay(50);
                Dispatcher.UIThread.RunJobs();
                Assert.Equal("looping Track B again", tube.FindControl<TextBlock>("TxtSpeech")!.Text);
                Assert.True(tube.HasBubbleUp);

                tube.EndSpeechBubble();
                Dispatcher.UIThread.RunJobs();
                barkCalls = 0; panicPhase = true; now = now.AddHours(3);
                await StepMedia("Track C", 200); await StepMedia("Track C", 2); await StepMedia("Track C", 200); await StepMedia("Track C", 2);
                await panicEntered.Task.WaitAsync(TimeSpan.FromSeconds(5));
                PanicSurfaces.All.Single(x => x.Id == "awareness-observer").Stop(null);
                tube.PanicSilence();
                await Task.Delay(100);
                Dispatcher.UIThread.RunJobs();
                Assert.False(observer.IsRunning); Assert.True(media.Stops >= 1); Assert.Equal(0, barkCalls);
                Assert.False(tube.HasBubbleUp); Assert.NotEqual("should never speak after panic", tube.FindControl<TextBlock>("TxtSpeech")!.Text);
                Assert.False(AvatarAwarenessSpeaker.DeliverLine!("late deliver after stop", false));
                tube.SpeakAwarenessLine("late direct after stop", doubleBounce: false);
                Dispatcher.UIThread.RunJobs();
                Assert.False(tube.HasBubbleUp); Assert.NotEqual("late direct after stop", tube.FindControl<TextBlock>("TxtSpeech")!.Text);
                awareness.Stop();
            }

            AvApp.ReleasePrivacyLedger();
            Assert.Null(AvApp.AwarenessObserverHost); Assert.Null(AwarenessV2Routing.Arbiter); Assert.True(media.Disposed);
        }
        finally
        {
            if (AvApp.AwarenessObserverHost != null) AvApp.ReleasePrivacyLedger();
            tube.Close(); Dispatcher.UIThread.RunJobs();
            (AwarenessLive.Ledger, AwarenessLive.Memory, AwarenessLive.ResetObserverState, AwarenessLive.ResetPacingState, AwarenessLive.ForgetPacingState, AwarenessLive.ObserverEnabled) = oldLive;
            lock (liveLock) { frameField.SetValue(null, oldFrame); timeField.SetValue(null, oldAt); }
            (AvatarAwarenessSpeaker.RaiseBark, AvatarAwarenessSpeaker.DeliverLine, AvatarAwarenessSpeaker.CompanionBusy,
                AvatarAwarenessSpeaker.LineSpoken, AvatarAwarenessSpeaker.MuteKeywordEcho, BrainAwarenessLineSource.BrainProvider, BrainAwarenessLineSource.AiProvider, WindowAwarenessService.V2OwnsReactionsProvider) = oldSeams;
            (WindowAwarenessService.V2Lifecycle, AwarenessObserver.PostToUi, BarkHead.TubeProvider, BarkHead.EchoTarget) = (oldHook, oldPost, oldTube, oldEcho);
            (AwarenessObserver.EntitlementProvider, CoreEntitlement.HasPremiumProvider) = oldEntitlement;
            AwarenessV2Routing.Attach(oldArbiter);
            AwarenessPause.Resume();
            if (oldPause is { } until) AwarenessPause.Pause(TimeSpan.FromTicks(1), until.AddTicks(-1));
            if (wasRunning) AvApp.WindowAwareness.Start(); else AvApp.WindowAwareness.Stop();
            ledger.Dispose(); Directory.Delete(dir, recursive: true);
        }
    });
}
