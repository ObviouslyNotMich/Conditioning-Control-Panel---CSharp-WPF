using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Platform;
using ConditioningControlPanel.Models;
using ConditioningControlPanel.Services;
using Newtonsoft.Json;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>Async profile-load, focus-refresh, and entitlement-refresh reads capture the active account
/// id and auth token before the HTTP call and refuse stale responses when the account, token, or online
/// state changed while the request was in flight (matching AccountSeed.ApplyHeartbeatTier).</summary>
public sealed class ProfileTierGuardTests
{
    private static readonly FieldInfo[] PrivateState = new[] { typeof(EntitlementRefresh), typeof(CheckoutWatch) }
        .SelectMany(t => t.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
        .Concat(new[]
        {
            typeof(AccountSeed).GetField("Readings", BindingFlags.Static | BindingFlags.NonPublic)!,
            typeof(AccountSeed).GetField("FocusRefresh", BindingFlags.Static | BindingFlags.NonPublic)!,
            typeof(AccountSeed).GetField("_lastLowerLogged", BindingFlags.Static | BindingFlags.NonPublic)!,
        })
        .Where(f => !f.IsInitOnly && !f.IsLiteral).ToArray();

    private static readonly PropertyInfo PatreonProp = typeof(AccountSeed).GetProperty("Patreon", BindingFlags.Static | BindingFlags.NonPublic)!;
    private static readonly PropertyInfo SubstarProp = typeof(AccountSeed).GetProperty("SubscribeStar", BindingFlags.Static | BindingFlags.NonPublic)!;
    private static readonly PropertyInfo DiscordProp = typeof(AccountSeed).GetProperty("Discord", BindingFlags.Static | BindingFlags.NonPublic)!;

    private static Task WithScope(Func<AppSettings, DateTime, Func<DateTime>, Action<DateTime>, Task> body)
        => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        var snapshot = ProcessStateSnapshot.Take();
        var oldPrivate = PrivateState.Select(f => f.GetValue(null)).ToArray();
        var oldPatreon = PatreonProp.GetValue(null);
        var oldSubstar = SubstarProp.GetValue(null);
        var oldDiscord = DiscordProp.GetValue(null);
        var oldNewV2 = AccountSeed.NewV2;
        var oldUtcNow = AccountSeed.UtcNow;
        var oldSync = AccountSeed.Sync;
        var oldLoadedUid = AccountSeed.LoadedProfileUid;
        var restoreSuper = AccountSeed.CaptureSuperTierEvents();
        var secrets = new Dictionary<string, string?>();
        try
        {
            CoreSecrets.RetrieveProvider = n => secrets.GetValueOrDefault(n);
            CoreSecrets.StoreProvider = (n, v) => secrets[n] = v;
            var service = new SettingsService();
            CoreSettings.ServiceProvider = () => service;
            var s = service.Current;
            s.UnifiedId = "guard-user";
            s.AuthToken = "tok-1";
            s.OfflineMode = false;
            s.PatreonTier = 0;
            s.PatreonPremiumValidUntil = null;
            s.PatreonLabValidUntil = null;
            s.PassEndsUtc = null;
            s.ServerPaidUntil = null;
            s.PatreonMember = false;
            AccountSeed.Sync = null;
            foreach (var f in PrivateState)
            {
                if (f.FieldType == typeof(EntitlementReadings)) f.SetValue(null, new EntitlementReadings());
                else if (f.FieldType == typeof(EntitlementTierMonitor)) f.SetValue(null, new EntitlementTierMonitor());
                else f.SetValue(null, f.FieldType.IsValueType ? Activator.CreateInstance(f.FieldType) : null);
            }
            var now = DateTime.UtcNow.AddMinutes(-10);
            AccountSeed.UtcNow = () => now;
            Assert.True(AccountSeed.Seed(p => new ProviderSubscription(p, () => s)));
            await body(s, now, () => now, next => now = next);
        }
        finally
        {
            restoreSuper();
            AccountSeed.LoadedProfileUid = oldLoadedUid;
            AccountSeed.Sync = oldSync;
            AccountSeed.UtcNow = oldUtcNow;
            AccountSeed.NewV2 = oldNewV2;
            PatreonProp.SetValue(null, oldPatreon);
            SubstarProp.SetValue(null, oldSubstar);
            DiscordProp.SetValue(null, oldDiscord);
            for (var i = 0; i < PrivateState.Length; i++) PrivateState[i].SetValue(null, oldPrivate[i]);
            snapshot.Restore();
        }
    });

    private sealed class PendingProfileWire(string body) : HttpMessageHandler
    {
        internal readonly TaskCompletionSource Requested = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal readonly TaskCompletionSource Release = new(TaskCreationOptions.RunContinuationsAsynchronously);

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Requested.TrySetResult();
            await Release.Task.WaitAsync(ct);
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) };
        }
    }

    private static string TierProfileJson(string uid, DateTime now, DateTime? passEnds = null)
    {
        var user = new Dictionary<string, object?>
        {
            ["unified_id"] = uid,
            ["effective_tier"] = 2,
            ["patreon_tier"] = 2,
            ["patreon_is_active"] = true,
            ["patreon_confirmed_at"] = now.AddMinutes(-5).ToString("O", CultureInfo.InvariantCulture),
            ["patreon_member"] = true,
        };
        if (passEnds.HasValue)
        {
            var iso = passEnds.Value.ToString("O", CultureInfo.InvariantCulture);
            user["paid_until"] = iso;
            user["crypto_pass"] = new Dictionary<string, object?> { ["ends_at"] = iso };
        }
        return JsonConvert.SerializeObject(new { user });
    }

    [Theory]
    [InlineData("token")]
    [InlineData("account")]
    [InlineData("offline")]
    public Task ProfileLoadRejectsStaleTokenAccountOrOfflineBeforeApplyingTier(string mutation) => WithScope(async (s, now, _, _) =>
    {
        var body = TierProfileJson("guard-user", now);
        var rises = new List<int>();
        void Raised(int t) => rises.Add(t);
        AccountSeed.TierRaised += Raised;
        try
        {
            using var wire = new PendingProfileWire(body);
            var load = AccountSeed.LoadProfileAsync(new V2AuthService(() => s, wire));
            try
            {
                await wire.Requested.Task.WaitAsync(TimeSpan.FromSeconds(5));
                switch (mutation)
                {
                    case "token": s.AuthToken = "tok-2"; break;
                    case "account": s.UnifiedId = "other-user"; break;
                    case "offline": s.OfflineMode = true; break;
                }
            }
            finally { wire.Release.TrySetResult(); }

            Assert.False(await load);
            Assert.Equal(0, s.PatreonTier);
            Assert.Null(s.PatreonPremiumValidUntil);
            Assert.Null(s.PatreonLabValidUntil);
            Assert.False(EntitlementRefresh.ServerAnsweredThisRun);
            Assert.Empty(rises);

            // Positive control: matching account + token + online applies the tier reading.
            s.UnifiedId = "guard-user";
            s.AuthToken = "tok-3";
            s.OfflineMode = false;
            using var fresh = new PendingProfileWire(body);
            fresh.Release.SetResult();
            Assert.True(await AccountSeed.LoadProfileAsync(new V2AuthService(() => s, fresh)));
            Assert.Equal(2, s.PatreonTier);
            Assert.True(EntitlementRefresh.ServerAnsweredThisRun);
            Assert.Equal(new[] { 2 }, rises);
        }
        finally { AccountSeed.TierRaised -= Raised; }
    });

    [Theory]
    [InlineData("token")]
    [InlineData("offline")]
    public Task FocusRefreshRejectsStaleTokenOrOfflineBeforeApplyingTierAndPassExtras(string mutation) => WithScope(async (s, now, getNow, setNow) =>
    {
        var passEnds = now.AddDays(2);
        var body = TierProfileJson("guard-user", now, passEnds);
        var extrasEvents = 0;
        void Extras() => extrasEvents++;
        AccountSeed.ProfileExtrasApplied += Extras;
        try
        {
            using var wire = new PendingProfileWire(body);
            var focus = AccountSeed.OnAppFocusedAsync(new V2AuthService(() => s, wire));
            try
            {
                await wire.Requested.Task.WaitAsync(TimeSpan.FromSeconds(5));
                if (mutation == "token") s.AuthToken = "tok-2";
                else s.OfflineMode = true;
            }
            finally { wire.Release.TrySetResult(); }

            await focus;
            Assert.Equal(0, s.PatreonTier);
            Assert.Null(s.PassEndsUtc);
            Assert.Null(s.ServerPaidUntil);
            Assert.False(s.PatreonMember);
            Assert.Equal(0, extrasEvents);
            Assert.False(EntitlementRefresh.ServerAnsweredThisRun);

            // Positive control after focus gap: matching account + token + online applies tier and pass extras.
            s.OfflineMode = false;
            s.AuthToken = "tok-3";
            setNow(getNow().Add(EntitlementTierMonitor.FocusCheckGap).AddSeconds(1));
            using var fresh = new PendingProfileWire(body);
            fresh.Release.SetResult();
            await AccountSeed.OnAppFocusedAsync(new V2AuthService(() => s, fresh));
            Assert.Equal(2, s.PatreonTier);
            Assert.Equal(passEnds, s.PassEndsUtc);
            Assert.Equal(passEnds, s.ServerPaidUntil);
            Assert.True(s.PatreonMember);
            Assert.Equal(1, extrasEvents);
            Assert.True(EntitlementRefresh.ServerAnsweredThisRun);
        }
        finally { AccountSeed.ProfileExtrasApplied -= Extras; }
    });

    [Fact]
    public Task EntitlementRefreshRejectsStaleTokenInFlight() => WithScope(async (s, now, _, _) =>
    {
        var body = TierProfileJson("guard-user", now);
        using var wire = new PendingProfileWire(body);
        AccountSeed.NewV2 = () => new V2AuthService(() => s, wire);
        var refresh = EntitlementRefresh.RefreshAsync();
        try
        {
            await wire.Requested.Task.WaitAsync(TimeSpan.FromSeconds(5));
            s.AuthToken = "tok-2";
        }
        finally { wire.Release.TrySetResult(); }

        Assert.False(await refresh);
        Assert.Equal(0, s.PatreonTier);
        Assert.False(EntitlementRefresh.ServerAnsweredThisRun);

        // Positive control: unchanged token applies the reading.
        using var fresh = new PendingProfileWire(body);
        fresh.Release.SetResult();
        AccountSeed.NewV2 = () => new V2AuthService(() => s, fresh);
        Assert.True(await EntitlementRefresh.RefreshAsync());
        Assert.Equal(2, s.PatreonTier);
        Assert.True(EntitlementRefresh.ServerAnsweredThisRun);
    });
}
