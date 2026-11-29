using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ConditioningControlPanel;
using ConditioningControlPanel.Services;
using Xunit;

namespace CCP.Core.Tests;

/// <summary>
/// Parity port of WPF commit bb8ced0f27 (ccp-bugs #1680, row s19-wallet-sent-sp):
/// SyncPush captures the balance the request carried (sentSp) and passes it to V2WalletNet.Decide
/// (except on level_reset replies, which stay raise-only), so an answered sync with no in-flight
/// credit adopts the server's booked balance down included.
/// </summary>
[Collection(CoreSecretsStatics.Name)]
public class SyncPushWalletSentSpTests
{
    private sealed class ScriptedHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(respond(request));
    }

    private static HttpResponseMessage JsonOk(string json) => new(HttpStatusCode.OK)
    {
        Content = new StringContent(json, Encoding.UTF8, "application/json"),
    };

    private static async Task WithSyncEnv(Func<HttpRequestMessage, HttpResponseMessage> respond, Func<SyncPush, ConditioningControlPanel.Models.AppSettings, Task> body)
    {
        var oldSettings = CoreSettings.ServiceProvider;
        var oldLogin = CoreAccount.IsLoggedInProvider;
        var oldPost = CoreDispatch.PostProvider;
        var settings = new SettingsService { SaveDebounceDueTimeMilliseconds = Timeout.Infinite };
        var s = settings.Current;
        s.UnifiedId = "sent-sp-acct";
        s.AuthToken = "fake-token";
        s.OfflineMode = false;
        s.CurrentSeason = "2025-01";
        s.PlayerLevel = 10;
        s.PlayerXP = 0;
        s.LastConfirmedServerXp = 0;
        s.PendingDescentMigrationChoice = null;
        s.PendingSkillsResetAck = false;
        s.WalletNetSeen = new Dictionary<string, int> { [s.UnifiedId] = -100 };

        CoreSettings.ServiceProvider = () => settings;
        CoreAccount.IsLoggedInProvider = () => true;
        CoreDispatch.PostProvider = action => action();
        var sync = new SyncPush(() => Array.Empty<string>(), () => false, new ScriptedHandler(respond));
        sync.MarkLoaded(null);
        try { await body(sync, s); }
        finally
        {
            settings.SealForReset();
            CoreSettings.ServiceProvider = oldSettings;
            CoreAccount.IsLoggedInProvider = oldLogin;
            CoreDispatch.PostProvider = oldPost;
        }
    }

    [Fact]
    public Task AnsweredSync_WithNoCreditSince_AdoptsBookedBalanceDownThenClimbs()
    {
        int call = 0;
        var now = new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);
        return WithSyncEnv(
            _ => JsonOk(++call == 1
                ? """{"skill_points":312,"wallet_net":-100,"unlocked_skills":[]}"""
                : """{"skill_points":340,"wallet_net":-100,"unlocked_skills":[]}"""),
            async (sync, s) =>
            {
                sync.UtcNow = () => now;
                s.SkillPoints = 362;
                Assert.True(await sync.PushAsync("first"));
                Assert.Equal(312, s.SkillPoints);
                now = now.AddMinutes(10);
                Assert.True(await sync.PushAsync("second"));
                Assert.Equal(340, s.SkillPoints);
            });
    }

    [Fact]
    public Task CreditWhileReplyInFlight_StaysRaiseOnly()
    {
        ConditioningControlPanel.Models.AppSettings? live = null;
        return WithSyncEnv(
            _ =>
            {
                // Level-up landed after the request left (360 -> 361): reply cannot know it yet.
                live!.SkillPoints = 361;
                return JsonOk("""{"skill_points":312,"wallet_net":-100,"unlocked_skills":[]}""");
            },
            async (sync, s) =>
            {
                live = s;
                s.SkillPoints = 360;
                Assert.True(await sync.PushAsync("in-flight-credit"));
                Assert.Equal(361, s.SkillPoints);
            });
    }

    [Fact]
    public Task SeasonResetReply_StaysRaiseOnly() =>
        WithSyncEnv(
            _ => JsonOk("""{"skill_points":300,"wallet_net":-100,"level_reset":true,"unlocked_skills":[]}"""),
            async (sync, s) =>
            {
                s.SkillPoints = 362;
                Assert.True(await sync.PushAsync("season-reset"));
                Assert.Equal(362, s.SkillPoints);
            });
}
