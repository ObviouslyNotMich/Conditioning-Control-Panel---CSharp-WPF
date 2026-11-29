using System;
using System.Threading;
using System.Threading.Tasks;
using ConditioningControlPanel.Services.Awareness;
using Xunit;

namespace CCP.Core.Tests.Awareness;

public class ReactionArbiterCoreTests
{
    private sealed class Speaker : IAwarenessSpeaker
    {
        public int Barks;
        public int Lines;
        public int Deliveries => Barks + Lines;
        public Action? OnReadCurrentAppId;
        public string? CurrentAppId { get { OnReadCurrentAppId?.Invoke(); return null; } }
        public bool TrySpeakBark(ContextFrame frame) { Barks++; return true; }
        public bool TrySpeakLine(string line, RarityTier tier) { Lines++; return true; }
    }

    private sealed class FakeLineSource(Func<ContextFrame, CancellationToken, Task<AwarenessReply>> request) : IAwarenessLineSource
    {
        public bool IsAvailable => true;
        public Task<AwarenessReply> RequestAsync(ContextFrame frame, CancellationToken ct) => request(frame, ct);
    }

    [Fact]
    public async Task CooldownAllowsOneDeliveryAndOneScorerRegistration()
    {
        var now = new DateTime(2026, 8, 7, 9, 0, 0, DateTimeKind.Local);
        var scorer = new WorthinessScorer(() => AwarenessIntensity.Chatty);
        var speaker = new Speaker();
        var arbiter = new ReactionArbiter(new ReactionCooldownLedger(() => AwarenessIntensity.Chatty),
            scorer, () => now, speaker);
        var frame = new ContextFrame { AppId = "example", Tier = RarityTier.Common };
        var before = scorer.CurrentThreshold(now);

        var first = await arbiter.SubmitAsync(frame);
        var second = await arbiter.SubmitAsync(frame);

        Assert.Equal(AwarenessVerdict.Bark, first.Verdict);
        Assert.Equal(AwarenessVerdict.Silence, second.Verdict);
        Assert.Equal(1, speaker.Deliveries);
        Assert.Equal(before + WorthinessScorer.ThresholdBump, scorer.CurrentThreshold(now), 8);
        Assert.Equal(1, arbiter.Cooldowns.LinesLastHour(now));
    }

    [Theory]
    [InlineData("hang"), InlineData("throw-oce"), InlineData("before-speak"), InlineData("empty-before-fallback")]
    public async Task CancelledTokenDuringInFlightLlmCallReturnsSilentWithoutBarkOrLine(string mode)
    {
        var now = new DateTime(2026, 8, 7, 9, 0, 0, DateTimeKind.Local);
        var testCt = TestContext.Current.CancellationToken;
        using var callerCts = new CancellationTokenSource();
        bool cancelOnStale = mode is "before-speak" or "empty-before-fallback";
        var speaker = new Speaker { OnReadCurrentAppId = cancelOnStale ? () => callerCts.Cancel() : null };
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var arbiter = new ReactionArbiter(new ReactionCooldownLedger(() => AwarenessIntensity.Chatty),
            localClock: () => now, speaker: speaker, llmTimeout: TimeSpan.FromSeconds(5),
            lineSource: new FakeLineSource(async (_, ct) =>
            {
                entered.TrySetResult();
                if (mode == "before-speak") return new AwarenessReply("late line", null, false);
                if (mode == "empty-before-fallback") return AwarenessReply.Empty;
                if (mode == "throw-oce") await Task.Delay(Timeout.Infinite, ct);
                else await new TaskCompletionSource().Task;
                return AwarenessReply.Empty;
            }));
        var task = arbiter.SubmitAsync(new ContextFrame { AppId = "example", Tier = RarityTier.Rare }, callerCts.Token);
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(2), testCt);
        if (!cancelOnStale) callerCts.Cancel();
        var decision = await task.WaitAsync(TimeSpan.FromSeconds(2), testCt);
        Assert.Equal(AwarenessVerdict.Silence, decision.Verdict);
        Assert.Equal("cancelled", decision.Reason);
        Assert.Equal((0, 0, 0), (speaker.Barks, speaker.Lines, arbiter.Cooldowns.LinesLastHour(now)));
    }

    [Fact]
    public async Task UncancelledLlmTimeoutStillFallsBackToBark()
    {
        var now = new DateTime(2026, 8, 7, 9, 0, 0, DateTimeKind.Local);
        var speaker = new Speaker();
        var arbiter = new ReactionArbiter(new ReactionCooldownLedger(() => AwarenessIntensity.Chatty),
            localClock: () => now, speaker: speaker, llmTimeout: TimeSpan.FromMilliseconds(25),
            lineSource: new FakeLineSource((_, _) => new TaskCompletionSource<AwarenessReply>().Task));
        var decision = await arbiter.SubmitAsync(new ContextFrame { AppId = "example", Tier = RarityTier.Rare }, TestContext.Current.CancellationToken);
        Assert.Equal((AwarenessVerdict.Bark, "llm-timeout", 1, 0), (decision.Verdict, decision.Reason, speaker.Barks, speaker.Lines));
    }
}
