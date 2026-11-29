using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Skia;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Platform;
using ConditioningControlPanel.Avalonia.Views.Games;
using ConditioningControlPanel.Avalonia.Views.Windows;
using ConditioningControlPanel.Localization;
using ConditioningControlPanel.Models;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.Launcher;
using ConditioningControlPanel.Services.Safety;
using ConditioningControlPanel.Services.Tc;
using Newtonsoft.Json.Linq;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>Terms &amp; Conditioning desktop host on Avalonia GameWindow (s20-tc-host):
/// launcher tile gated on disk tree, fresh init on every ready (Main menu reload),
/// TcFrameGate enforcement, open-url allow-list through ExternalOpener.Shell,
/// nudge suspend-focus + tier/reconnect card + resume on activation,
/// watchdog (45 s before ready / 90 s after), page exit (exit-done or 800 ms),
/// panic close (suspend panic + immediate close), and kept Escape -> KeptEscapePage.Tc.</summary>
public sealed class TcHostWindowTests
{
    private static void Run(Action<MainShellWindow, string> body, bool withTree = true, bool subscriber = false)
    {
        AvaloniaTestDispatcher.Run(() =>
        {
            if (Application.Current is null)
                AppBuilder.Configure<global::ConditioningControlPanel.Avalonia.App>()
                    .WithInterFont().With(AppFonts.Options()).ConfigureFonts(AppFonts.Register)
                    .UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                    .SetupWithoutStarting();
            var service = new SettingsService();
            CoreSettings.ServiceProvider = () => service;
            var s = CoreSettings.Current;
            s.Welcomed = true;
            s.HasAcceptedAgeVerification = true;
            s.WhatMovedCardShown = 1;
            s.LauncherSoundEnabled = false;
            var root = Directory.CreateTempSubdirectory("tc-host-").FullName;
            if (withTree)
            {
                var fuzz = Path.Combine(root, "fuzz");
                Directory.CreateDirectory(fuzz);
                File.WriteAllText(Path.Combine(fuzz, "index.html"), "<!doctype html><title>tc</title>");
            }
            var server = new WebAssetServer(root);
            var (oldServer, oldTcRoot, oldTcNudge) = (GameWindow.Server, GameWindow.TcWebRootOverride, GameWindow.TcOpenTierCardOverride);
            var (oldIn, oldPrem, oldLab, oldAudio) = (CoreAccount.IsLoggedInProvider, CoreAccount.HasPremiumAccessProvider, CoreEntitlement.HasLabProvider, CoreAudio.PlayOneShotProvider);
            var (oldRecon, oldShell) = (TierGate.ReconnectIsTheAnswerProvider, ExternalOpener.Shell);
            GameWindow.Server = () => server;
            GameWindow.TcWebRootOverride = () => root;
            CoreAudio.PlayOneShotProvider = (_, _, _, _, _) => { };
            CoreAccount.IsLoggedInProvider = () => true;
            CoreAccount.HasPremiumAccessProvider = () => subscriber;
            CoreEntitlement.HasLabProvider = () => false;
            TierGate.ReconnectIsTheAnswerProvider = () => false;
            var shell = new MainShellWindow();
            try
            {
                shell.Show();
                Dispatcher.UIThread.RunJobs();
                body(shell, root);
            }
            finally
            {
                GameWindow.CloseAllForPanic();
                LauncherWindow.Instance?.Close();
                shell.Close();
                (GameWindow.Server, GameWindow.TcWebRootOverride, GameWindow.TcOpenTierCardOverride) = (oldServer, oldTcRoot, oldTcNudge);
                (CoreAccount.IsLoggedInProvider, CoreAccount.HasPremiumAccessProvider, CoreEntitlement.HasLabProvider, CoreAudio.PlayOneShotProvider) = (oldIn, oldPrem, oldLab, oldAudio);
                (TierGate.ReconnectIsTheAnswerProvider, ExternalOpener.Shell) = (oldRecon, oldShell);
                CoreSettings.ServiceProvider = null;
                server.Dispose();
                Directory.Delete(root, true);
            }
        });
    }

    [Fact]
    public void Launcher_tile_is_never_locked_and_is_gated_on_fuzz_index_on_disk() => Run((_, root) =>
    {
        var card = LauncherCards.Find(GameWindow.TcId);
        Assert.NotNull(card);
        Assert.Equal(LauncherDoor.Games, card!.Door);
        Assert.True(LauncherWindow.Destinations.ContainsKey(GameWindow.TcId));
        Assert.False(LauncherWindow.Destinations[GameWindow.TcId].Locked());

        // No fuzz/index.html yet: hidden from launcher and launch refuses.
        Assert.False(GameWindow.TcTreePresent);
        Assert.False(LauncherWindow.Available(card));
        Assert.DoesNotContain(LauncherWindow.VisibleCards, c => c.Id == GameWindow.TcId);
        Assert.False(LauncherWindow.CanStartGame(GameWindow.TcId));
        Assert.Null(GameWindow.Launch(GameWindow.TcId));
        Assert.False(GameWindow.IsAnyOpen());

        // Once fuzz/index.html exists on disk: tile appears and is still unlocked.
        var fuzz = Path.Combine(root, "fuzz");
        Directory.CreateDirectory(fuzz);
        File.WriteAllText(Path.Combine(fuzz, "index.html"), "<!doctype html>");
        Assert.True(GameWindow.TcTreePresent);
        Assert.True(LauncherWindow.Available(card));
        Assert.Contains(LauncherWindow.VisibleCards, c => c.Id == GameWindow.TcId);
        Assert.True(LauncherWindow.CanStartGame(GameWindow.TcId));
        Assert.False(LauncherWindow.Destinations[GameWindow.TcId].Locked());
    }, withTree: false, subscriber: false);

    [Theory]
    [InlineData(false, "small")]
    [InlineData(true, "full")]
    public void Fresh_init_is_posted_on_every_ready_including_main_menu_reload(bool subscriber, string expectedEdition) => Run((_, _) =>
    {
        var w = GameWindow.Launch(GameWindow.TcId);
        Assert.NotNull(w);
        Assert.Equal(GameWindow.TcId, w!.Spec.Id);
        Assert.EndsWith("/fuzz/index.html", w.PageUrl!.AbsolutePath);
        Assert.True(w.Web.InjectCarrier);
        Assert.EndsWith("browser_data_tc", w.Web.PersistentUserDataFolder);
        Assert.EndsWith("browser_data_tc", w.Web.WindowsUserDataFolder);
        Assert.Equal(expectedEdition, w.TcEdition);

        var sent = new List<JObject>();
        w.Posted += json => sent.Add(JObject.Parse(json));

        // First boot ready
        w.HandleMessage("{\"type\":\"ready\",\"protocol\":1}");
        // Second ready after Main menu location.reload() in the same window (commit 15d5a5e50a)
        w.HandleMessage("{\"type\":\"ready\",\"protocol\":1}");

        var inits = sent.Where(m => (string?)m["type"] == "init").ToList();
        Assert.Equal(2, inits.Count);
        foreach (var init in inits)
        {
            Assert.Equal(1, (int)init["protocol"]!);
            var caps = (JObject)init["caps"]!;
            Assert.Equal(expectedEdition, (string?)caps["edition"]);
            Assert.Equal("desktop", (string?)caps["platform"]);
            Assert.False((bool)caps["saveSlot"]!);
            Assert.False((bool)caps["scrolller"]!["consent"]!);
            Assert.False((bool)caps["sparkles"]!);
            Assert.False((bool)caps["toys"]!);
            Assert.False((bool)caps["toysConnected"]!);
            Assert.Null(caps["expo"]);
            Assert.Equal("circe", (string?)caps["words"]!["bank"]);
        }
    }, withTree: true, subscriber: subscriber);

    [Fact]
    public void FrameGate_guards_every_frame_and_open_url_uses_ExternalOpener_allow_list() => Run((_, _) =>
    {
        var sandbox = typeof(SandboxNet).GetProperty("Active")!;
        var oldSandbox = (bool)sandbox.GetValue(null)!;
        var opened = new List<string>();
        try
        {
            sandbox.SetValue(null, false);
            ExternalOpener.Shell = url => { opened.Add(url); return true; };

            var w = GameWindow.Launch(GameWindow.TcId)!;
            var sent = new List<JObject>();
            w.Posted += json => sent.Add(JObject.Parse(json));
            w.HandleMessage("{\"type\":\"ready\",\"protocol\":1}");
            sent.Clear();

            // Refused frames: unknown type, bad nudge ids, disallowed URLs.
            w.HandleMessage("{\"type\":\"net\",\"path\":\"/v2/admin\"}");
            w.HandleMessage("{\"type\":\"nudge\",\"where\":\"shop\",\"want\":\"upgrade\"}");
            w.HandleMessage("{\"type\":\"open-url\",\"url\":\"https://evil.example/\"}");
            w.HandleMessage("{\"type\":\"open-url\",\"url\":\"http://cclabs.app/\"}");
            w.HandleMessage("{\"type\":\"open-url\",\"url\":\"javascript:alert(1)\"}");
            Dispatcher.UIThread.RunJobs();
            Assert.Empty(opened);
            Assert.Empty(sent);
            Assert.True(GameWindow.IsAnyOpen());

            // Allowed URLs pass TcFrameGate and reach ExternalOpener.Shell.
            w.HandleMessage("{\"type\":\"open-url\",\"url\":\"https://app.cclabs.app/tc?from=desktop\"}");
            w.HandleMessage("{\"type\":\"open-url\",\"url\":\"https://neal.fun/\"}");
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(new[] { "https://app.cclabs.app/tc?from=desktop", "https://neal.fun/" }, opened);
        }
        finally { sandbox.SetValue(null, oldSandbox); }
    });

    [Fact]
    public void Nudge_holds_suspend_focus_opens_tier_or_reconnect_and_resumes_on_activate() => Run((shell, _) =>
    {
        int tierCards = 0, reconnects = 0;
        GameWindow.TcOpenTierCardOverride = reconnect =>
        {
            if (reconnect) reconnects++; else tierCards++;
        };

        var w = GameWindow.Launch(GameWindow.TcId)!;
        Dispatcher.UIThread.RunJobs();
        w.HandleMessage("{\"type\":\"ready\",\"protocol\":1}");
        var sent = new List<JObject>();
        w.Posted += json => sent.Add(JObject.Parse(json));

        // Normal user -> tier card + suspend focus on.
        w.HandleMessage("{\"type\":\"nudge\",\"where\":\"pause\",\"want\":\"upgrade\"}");
        Dispatcher.UIThread.RunJobs();
        Assert.Equal((1, 0), (tierCards, reconnects));
        var hold = Assert.Single(sent);
        Assert.Equal("suspend", (string?)hold["type"]);
        Assert.True((bool)hold["on"]!);
        Assert.Equal(TcHostRules.ReasonFocus, (string?)hold["reason"]);

        // Re-activating the T&C window clears focus hold once.
        sent.Clear();
        w.SimulateTcActivatedForTests();
        w.SimulateTcActivatedForTests();
        var resume = Assert.Single(sent);
        Assert.Equal("suspend", (string?)resume["type"]);
        Assert.False((bool)resume["on"]!);
        Assert.Equal(TcHostRules.ReasonFocus, (string?)resume["reason"]);

        // Reconnect-is-the-answer -> reconnect branch instead of tier card.
        sent.Clear();
        TierGate.ReconnectIsTheAnswerProvider = () => true;
        w.HandleMessage("{\"type\":\"nudge\",\"where\":\"ending\",\"want\":\"upgrade\"}");
        Dispatcher.UIThread.RunJobs();
        Assert.Equal((1, 1), (tierCards, reconnects));
        Assert.True((bool)Assert.Single(sent)["on"]!);
    });

    [Fact]
    public void Panic_posts_suspend_panic_and_closes_immediately() => Run((shell, _) =>
    {
        var w = GameWindow.Launch(GameWindow.TcId)!;
        w.HandleMessage("{\"type\":\"ready\",\"protocol\":1}");
        var sent = new List<JObject>();
        w.Posted += json => sent.Add(JObject.Parse(json));

        PanicSurfaces.All.Single(p => p.Id == "games").Stop(shell);
        Dispatcher.UIThread.RunJobs();

        Assert.False(GameWindow.IsAnyOpen());
        var panic = Assert.Single(sent, m => (string?)m["type"] == "suspend");
        Assert.True((bool)panic["on"]!);
        Assert.Equal(TcHostRules.ReasonPanic, (string?)panic["reason"]);
    });

    [Fact]
    public void Kept_escape_routes_to_Tc_only_when_in_front_and_ready() => Run((shell, _) =>
    {
        var s = CoreSettings.Current;
        var (oldKey, oldEnabled) = (s.PanicKey, s.PanicKeyEnabled);
        try
        {
            (s.PanicKey, s.PanicKeyEnabled) = ("Escape", true);
            var t0 = new DateTime(2026, 1, 1, 12, 0, 0);

            // Before ready: Escape is NOT kept -> full panic closes it.
            var w = GameWindow.Launch(GameWindow.TcId)!;
            Assert.Equal(PanicPolicy.KeptEscapePage.Tc, w.KeptEscapePage);
            w.Activate();
            Dispatcher.UIThread.RunJobs();
            Assert.False(w.KeptEscapeReady);
            Assert.Same(w, GameWindow.EscapePauseInFront());
            shell.HandlePanicKeyPress(t0);
            Dispatcher.UIThread.RunJobs();
            Assert.False(GameWindow.IsAnyOpen());

            // Ready and in front: first Escape is kept and handed to the page as kept-escape.
            w = GameWindow.Launch(GameWindow.TcId)!;
            w.Activate();
            Dispatcher.UIThread.RunJobs();
            w.HandleMessage("{\"type\":\"ready\",\"protocol\":1}");
            Assert.True(w.KeptEscapeReady);
            var sent = new List<JObject>();
            w.Posted += json => sent.Add(JObject.Parse(json));

            var t1 = t0.AddSeconds(10);
            shell.HandlePanicKeyPress(t1);
            Dispatcher.UIThread.RunJobs();
            Assert.True(GameWindow.IsAnyOpen());
            Assert.Equal("kept-escape", (string?)Assert.Single(sent)["type"]);

            // Once the page starts exiting, it no longer keeps Escape.
            w.HandleMessage("{\"type\":\"exit\",\"reason\":\"back\"}");
            Assert.False(w.KeptEscapeReady);

            // Second Escape inside 2 s is a full panic and closes it.
            shell.HandlePanicKeyPress(t1.AddSeconds(1));
            Dispatcher.UIThread.RunJobs();
            Assert.False(GameWindow.IsAnyOpen());
        }
        finally { (s.PanicKey, s.PanicKeyEnabled) = (oldKey, oldEnabled); }
    });

    [Fact]
    public void Watchdog_closes_after_45s_before_ready_and_90s_without_heartbeat_after_ready() => Run((_, _) =>
    {
        var now = new DateTime(2026, 11, 22, 12, 0, 0, DateTimeKind.Utc);
        var w = GameWindow.Launch(GameWindow.TcId)!;
        w.TcClock = () => now;
        w.ResetTcWatchForTests(now);

        // Before ready: 44 s stays open, 45 s closes.
        now = now.AddSeconds(44);
        w.CheckTcWatchForTests(now);
        Assert.True(GameWindow.IsAnyOpen());

        now = now.AddSeconds(1);
        w.CheckTcWatchForTests(now);
        Dispatcher.UIThread.RunJobs();
        Assert.False(GameWindow.IsAnyOpen());

        // After ready: heartbeat resets; 89 s stays open, 90 s closes.
        w = GameWindow.Launch(GameWindow.TcId)!;
        w.TcClock = () => now;
        w.ResetTcWatchForTests(now);
        w.HandleMessage("{\"type\":\"ready\",\"protocol\":1}");

        now = now.AddSeconds(80);
        w.HandleMessage("{\"type\":\"heartbeat\"}");
        now = now.AddSeconds(89);
        w.CheckTcWatchForTests(now);
        Assert.True(GameWindow.IsAnyOpen());

        now = now.AddSeconds(1);
        w.CheckTcWatchForTests(now);
        Dispatcher.UIThread.RunJobs();
        Assert.False(GameWindow.IsAnyOpen());
    });

    [Fact]
    public void Page_exit_ends_on_exit_done_or_at_800ms_timeout() => Run((_, _) =>
    {
        var now = new DateTime(2026, 11, 22, 12, 0, 0, DateTimeKind.Utc);

        // Case 1: exit + exit-done closes immediately; unsolicited exit-done before exit does not close.
        var w1 = GameWindow.Launch(GameWindow.TcId)!;
        w1.TcClock = () => now;
        w1.HandleMessage("{\"type\":\"ready\",\"protocol\":1}");
        w1.HandleMessage("{\"type\":\"exit-done\"}");
        Dispatcher.UIThread.RunJobs();
        Assert.True(GameWindow.IsAnyOpen());

        w1.HandleMessage("{\"type\":\"exit\",\"reason\":\"back\"}");
        w1.HandleMessage("{\"type\":\"exit-done\"}");
        Dispatcher.UIThread.RunJobs();
        Assert.False(GameWindow.IsAnyOpen());

        // Case 2: exit with no exit-done stays open at 799 ms and closes at 800 ms.
        var w2 = GameWindow.Launch(GameWindow.TcId)!;
        w2.TcClock = () => now;
        w2.HandleMessage("{\"type\":\"ready\",\"protocol\":1}");
        w2.HandleMessage("{\"type\":\"exit\",\"reason\":\"key\"}");
        now = now.AddMilliseconds(799);
        w2.CheckTcCloseClockForTests(now);
        Assert.True(GameWindow.IsAnyOpen());

        now = now.AddMilliseconds(1);
        w2.CheckTcCloseClockForTests(now);
        Dispatcher.UIThread.RunJobs();
        Assert.False(GameWindow.IsAnyOpen());
    });
}
