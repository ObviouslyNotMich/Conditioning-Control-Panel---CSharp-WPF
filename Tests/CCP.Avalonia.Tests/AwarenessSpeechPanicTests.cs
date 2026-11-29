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
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.AIService;
using ConditioningControlPanel.Services.Awareness;
using ConditioningControlPanel.Services.Moderation;
using ConditioningControlPanel.Services.Safety;
using Xunit;
using AiChatMessage = ConditioningControlPanel.Services.AIService.ChatMessage;
using AvApp = ConditioningControlPanel.Avalonia.App;

namespace CCP.Avalonia.Tests;

public sealed class AwarenessSpeechPanicTests
{
    private sealed class Foreground : IForegroundProbe { public ForegroundSample? Read() => new(new IntPtr(1), "Notes draft", "testeditor", false); }
    private sealed class Input : IInputProbe { public int IdleSeconds => 0; public bool IsTypingBurst => false; public void Start() { } public void Stop() { } public void Dispose() { } }
    private sealed class Mic : IMicrophoneProbe { public bool IsInUse(DateTime at) => false; }

    private sealed class FakeAi(string reply) : IAiService
    {
        public bool IsAvailable => true;
        public int DailyRequestsRemaining => 10;
        public Task<AiReplyResult> SendAsync(System.Collections.Generic.IReadOnlyList<AiChatMessage> m, AiCallOptions o, CancellationToken ct = default) => Task.FromResult(new AiReplyResult(reply, true, null));
        public Task<string> GetBambiReplyAsync(string i, bool u = false) => throw new NotSupportedException();
        public Task<AiReplyResult> GetBambiReplyExAsync(string i, bool u = false) => throw new NotSupportedException();
        public Task<string?> GetAwarenessReactionAsync(string n, string c, string s = "", string p = "", TimeSpan? d = null) => throw new NotSupportedException();
        public Task<string?> GetStillOnReactionAsync(string n, string c, TimeSpan d) => throw new NotSupportedException();
        public Task<string?> GetKeywordCommentAsync(string k, string? p = null) => throw new NotSupportedException();
        public Task<string?> GetLockScreenReaction(string s, int m, int a, string? p = null) => throw new NotSupportedException();
        public Task<string?> GetVideoDoneReaction(string t, string? p = null) => throw new NotSupportedException();
        public void Dispose() { }
    }

    private static AvatarTubeWindow OpenTube()
    {
        if (Application.Current is null)
            global::ConditioningControlPanel.Avalonia.Program.BuildAvaloniaApp().UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        var tube = new AvatarTubeWindow(null) { SpeechAudioPlayer = (_, _, _, done) => done?.Invoke() };
        tube.Show();
        Dispatcher.UIThread.RunJobs();
        return tube;
    }

    [Fact]
    public Task QueuedSpeakAwarenessLineInvalidatedByPanicSilenceDoesNotSpeak() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        using var scope = new TestSettingsScope();
        CoreSettings.Current.AvatarMuted = false;
        PanicAftermath.EndQuiet();
        var tube = OpenTube();
        try
        {
            // Queue off-UI while holding the UI thread so PanicSilence runs before the posted lambda.
            Task.Run(() => tube.SpeakAwarenessLine("queued awareness quip", true)).GetAwaiter().GetResult();
            tube.PanicSilence();
            Dispatcher.UIThread.RunJobs();
            Assert.False(tube.HasBubbleUp);
            Assert.NotEqual("queued awareness quip", tube.FindControl<TextBlock>("TxtSpeech")!.Text);
            PanicAftermath.ArmQuiet();
            tube.SpeakAwarenessLine("post-panic quip", false);
            Dispatcher.UIThread.RunJobs();
            Assert.False(tube.HasBubbleUp);
            Assert.NotEqual("post-panic quip", tube.FindControl<TextBlock>("TxtSpeech")!.Text);
        }
        finally { tube.Close(); PanicAftermath.EndQuiet(); }
        return Task.CompletedTask;
    });

    [Fact]
    public Task StartAttachesRoutingWithSpeakerAndLineSourceAndPanicDetachesAndStopsSpeech() => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        var dir = Directory.CreateTempSubdirectory("ccp-awareness-speech-").FullName;
        var ledger = new ActivityLedger(Path.Combine(dir, "awareness_ledger.json"));
        var oldLive = (AwarenessLive.Ledger, AwarenessLive.Memory, AwarenessLive.ResetObserverState, AwarenessLive.ResetPacingState, AwarenessLive.ForgetPacingState, AwarenessLive.ObserverEnabled);
        var oldSeams = (AvatarAwarenessSpeaker.RaiseBark, AvatarAwarenessSpeaker.DeliverLine, AvatarAwarenessSpeaker.CompanionBusy, AvatarAwarenessSpeaker.LineSpoken, AvatarAwarenessSpeaker.MuteKeywordEcho, BrainAwarenessLineSource.BrainProvider, BrainAwarenessLineSource.AiProvider, WindowAwarenessService.V2OwnsReactionsProvider);
        var (oldHook, oldPremium, oldEntitlement, oldPost, oldPause, oldArbiter, oldTube, oldEcho) = (WindowAwarenessService.V2Lifecycle, CoreEntitlement.HasPremiumProvider, AwarenessObserver.EntitlementProvider, AwarenessObserver.PostToUi, AwarenessPause.PausedUntil, AwarenessV2Routing.Arbiter, BarkHead.TubeProvider, BarkHead.EchoTarget);
        using var scope = new TestSettingsScope();
        PanicAftermath.EndQuiet();
        var tube = OpenTube();
        using var fakeAi = new FakeAi("wired line from brain");
        using var brain = new ConditioningControlPanel.Services.Companion.Brain.CompanionBrain(fakeAi);
        try
        {
            var s = CoreSettings.Current;
            (s.UseAwarenessV2, s.AwarenessModeEnabled, s.AwarenessConsentGiven, s.AwarenessConsentShownV2, s.AiChatEnabled, s.UseCompanionBrain, s.AvatarMuted, s.BarkChatSuppressionMs, s.AwarenessIntensity) = (true, true, true, true, true, true, false, 0, AwarenessIntensity.Chatty);
            (CoreEntitlement.HasPremiumProvider, AwarenessObserver.EntitlementProvider, AwarenessObserver.PostToUi) = (() => true, () => WindowAwarenessService.HasEntitlement, null);
            AwarenessPause.Resume();
            (BarkHead.TubeProvider, BarkHead.EchoTarget) = (() => tube, () => KeywordTriggerHead.Engine);
            BarkHead.SeedAwarenessMouth(new ConditioningControlPanel.Services.Bark.BarkEngine(() => ConditioningControlPanel.Services.Bark.BarkRuleSet.Empty));
            (BrainAwarenessLineSource.BrainProvider, BrainAwarenessLineSource.AiProvider) = (() => brain, () => fakeAi);
            AwarenessV2Routing.Detach();
            var observer = AvApp.CreateAwarenessObserver(ledger, new Foreground(), new Input(), new Mic());
            AvApp.InstallPrivacyLedger(ledger, observer);
            using var awareness = new WindowAwarenessService(() => "");
            awareness.Start();
            Assert.True(observer.IsRunning && AwarenessV2Routing.IsActive);
            Assert.Same(observer.Arbiter, AwarenessV2Routing.Arbiter);
            var decision = await observer.Arbiter.SubmitAsync(new ContextFrame { AppId = "testeditor", Tier = RarityTier.Rare }, TestContext.Current.CancellationToken);
            Assert.Equal(AwarenessVerdict.Llm, decision.Verdict);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal("wired line from brain", tube.FindControl<TextBlock>("TxtSpeech")!.Text);
            ConditioningControlPanel.Avalonia.Views.Windows.PanicSurfaces.All.Single(x => x.Id == "awareness-observer").Stop(null);
            tube.PanicSilence();
            Assert.False(observer.IsRunning || AwarenessV2Routing.IsActive || tube.HasBubbleUp);
            Assert.Null(AwarenessV2Routing.Arbiter);
            awareness.Stop(); awareness.Start();
            Assert.Same(observer.Arbiter, AwarenessV2Routing.Arbiter);
            awareness.Stop();
            Assert.Null(AwarenessV2Routing.Arbiter);
            awareness.Start();
            Assert.Same(observer.Arbiter, AwarenessV2Routing.Arbiter);
            AvApp.ReleasePrivacyLedger();
            Assert.Null(AwarenessV2Routing.Arbiter);
        }
        finally
        {
            if (AvApp.AwarenessObserverHost != null) AvApp.ReleasePrivacyLedger();
            tube.Close(); PanicAftermath.EndQuiet();
            (AwarenessLive.Ledger, AwarenessLive.Memory, AwarenessLive.ResetObserverState, AwarenessLive.ResetPacingState, AwarenessLive.ForgetPacingState, AwarenessLive.ObserverEnabled) = oldLive;
            (AvatarAwarenessSpeaker.RaiseBark, AvatarAwarenessSpeaker.DeliverLine, AvatarAwarenessSpeaker.CompanionBusy, AvatarAwarenessSpeaker.LineSpoken, AvatarAwarenessSpeaker.MuteKeywordEcho, BrainAwarenessLineSource.BrainProvider, BrainAwarenessLineSource.AiProvider, WindowAwarenessService.V2OwnsReactionsProvider) = oldSeams;
            (WindowAwarenessService.V2Lifecycle, CoreEntitlement.HasPremiumProvider, AwarenessObserver.EntitlementProvider, AwarenessObserver.PostToUi, BarkHead.TubeProvider, BarkHead.EchoTarget) = (oldHook, oldPremium, oldEntitlement, oldPost, oldTube, oldEcho);
            AwarenessV2Routing.Attach(oldArbiter);
            AwarenessPause.Resume();
            if (oldPause is { } until) AwarenessPause.Pause(TimeSpan.FromTicks(1), until.AddTicks(-1));
            ledger.Dispose(); Directory.Delete(dir, recursive: true);
        }
    });
}
