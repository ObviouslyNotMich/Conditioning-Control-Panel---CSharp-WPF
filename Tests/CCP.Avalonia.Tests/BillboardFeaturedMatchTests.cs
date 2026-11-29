using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Controls.Billboard;
using ConditioningControlPanel.Avalonia.Views.Dialogs;
using ConditioningControlPanel.Avalonia.Views.Games;
using ConditioningControlPanel.Avalonia.Views.Tabs;
using ConditioningControlPanel.Avalonia.Views.Windows;
using ConditioningControlPanel.Localization;
using ConditioningControlPanel.Models;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.Billboard.Providers;
using ConditioningControlPanel.Services.PieceByPiece;
using Newtonsoft.Json.Linq;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>WPF FeaturedProvider + PbpFeaturedFeed + MainWindow.DashboardBillboard on Avalonia:
/// featured chess card content, Watch sign-in gate and spectate door, and poll lifecycle.</summary>
public sealed class BillboardFeaturedMatchTests
{
    private const string Id = "m_0123456789abcdef";
    private static void Click(Control c) => c.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    private static string Body(bool pinned, int watchers) =>
        "{\"match\":{\"id\":\"" + Id + "\",\"white\":\"Ann\",\"black\":\"Bo\",\"moves\":12,\"watchers\":" + watchers + "},\"pinned\":" + (pinned ? "true" : "false") + "}";

    [Fact]
    public Task FeaturedCardWatchGateAndPollLifecycleFollowTheBoard() => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        var service = new SettingsService(); CoreSettings.ServiceProvider = () => service;
        var s = CoreSettings.Current;
        s.DashboardBrowserCollapsed = true; s.MotionLevel = MotionLevel.Off;
        s.PerformanceMode = false; s.OfflineMode = false; s.UnifiedId = null; s.AuthToken = null;
        s.BillboardSnoozedUntil.Clear();
        var oldSchedule = BillboardCardHost.Schedule; BillboardCardHost.Schedule = (_, run) => run();
        var oldServer = GameWindow.Server; var oldSecrets = CoreSecrets.RetrieveProvider;
        string? token = null; CoreSecrets.RetrieveProvider = key => key == CoreSecrets.AuthToken ? token : null;
        var root = System.IO.Directory.CreateTempSubdirectory("pbp-featured-").FullName;
        using var server = new ConditioningControlPanel.Avalonia.Platform.WebAssetServer(root);
        GameWindow.Server = () => server;
        var clock = new StepClock(); int fetches = 0; string replyBody = Body(pinned: false, watchers: 3);
        PbpFeaturedFeed.ResetForTests(); PbpFeaturedFeed.Time = clock;
        PbpFeaturedFeed.Fetch = _ => { fetches++; return Task.FromResult<(int, string?)>((200, replyBody)); };

        var shell = new MainShellWindow();
        try
        {
            Assert.False(PbpFeaturedFeed.IsActive); Assert.Equal(0, fetches);
            shell.Show(); Dispatcher.UIThread.RunJobs();
            Assert.True(PbpFeaturedFeed.IsActive); Assert.True(clock.Armed); Assert.Equal(1, fetches);

            var board = shell.BillboardHost!;
            var foldBtn = shell.FindControl<SettingsTabView>("SettingsTab")!.FindControl<Button>("BtnFoldBrowser")!;

            // Rotated match card content: live now, White vs Black, moves and watchers, poster art.
            int at = board.Deck.Cards.ToList().FindIndex(c => c.Spec.Id == FeaturedCards.CardId);
            Assert.True(at >= 0, "featured match card did not join the deck");
            Click((Button)board.ChipButtons[at]);
            var spec = board.CurrentCard!.Spec;
            Assert.Equal(Loc.Get("billboard_card_featured_rotating"), spec.Eyebrow);
            Assert.Equal("Ann vs Bo", spec.Title);
            Assert.Equal(string.Format(Loc.Get("billboard_card_featured_line_watching"), 12, 3), spec.Line);
            Assert.Equal(CardArt.Poster, spec.ArtKey); Assert.Equal(FeaturedCards.Art, spec.ArtData);
            Assert.Equal(Loc.Get("lobby_btn_watch"), spec.Action.Label);

            // Watch while signed out: opens login dialog, never opens chess spectate.
            Click(board.Cta); Dispatcher.UIThread.RunJobs();
            var login = Assert.Single(shell.OwnedWindows.OfType<LoginDialog>());
            Assert.Empty(GameWindow.OpenWindowsForTests());
            login.Close(); Dispatcher.UIThread.RunJobs();

            // Watch while signed in: opens GameWindow spectating the featured match id.
            s.UnifiedId = "u_featured"; token = "tok_featured";
            Click(board.Cta); Dispatcher.UIThread.RunJobs();
            var gw = Assert.Single(GameWindow.OpenWindowsForTests());
            gw.PbpOsAnimations = () => Task.FromResult(true);
            var sent = new List<JObject>(); gw.Posted += json => sent.Add(JObject.Parse(json));
            gw.HandleMessage("{\"type\":\"ready\"}");
            Assert.Equal(Id, (string?)sent.First()["spectateMatchId"]);
            GameWindow.CloseAllForPanic(); Dispatcher.UIThread.RunJobs();

            // Lifecycle: hidden tab, unfolded browser, and minimized window each stop the poll.
            shell.ShowTab("quests"); Dispatcher.UIThread.RunJobs();
            Assert.False(PbpFeaturedFeed.IsActive); Assert.False(clock.Armed);
            shell.ShowTab("settings"); Dispatcher.UIThread.RunJobs();
            Assert.True(PbpFeaturedFeed.IsActive); Assert.True(clock.Armed);

            Click(foldBtn); Dispatcher.UIThread.RunJobs();
            Assert.False(PbpFeaturedFeed.IsActive); Assert.False(clock.Armed);
            Click(foldBtn); Dispatcher.UIThread.RunJobs();
            Assert.True(PbpFeaturedFeed.IsActive); Assert.True(clock.Armed);

            shell.WindowState = WindowState.Minimized; Dispatcher.UIThread.RunJobs();
            Assert.False(PbpFeaturedFeed.IsActive); Assert.False(clock.Armed);
            shell.WindowState = WindowState.Normal; Dispatcher.UIThread.RunJobs();
            Assert.True(PbpFeaturedFeed.IsActive); Assert.True(clock.Armed);

            // Next poll tick updates card to pinned match with zero watchers.
            replyBody = Body(pinned: true, watchers: 0);
            clock.AdvanceAndTick(PbpFeaturedPoll.Base); Dispatcher.UIThread.RunJobs();
            Assert.Equal(2, fetches);
            var pinnedSpec = board.Deck.Cards.Single(c => c.Spec.Id == FeaturedCards.CardId).Spec;
            Assert.Equal(Loc.Get("billboard_card_featured_pinned"), pinnedSpec.Eyebrow);
            Assert.Equal(string.Format(Loc.Get("lobby_moves"), 12), pinnedSpec.Line);

            // Close stops poll and detaches FeaturedProvider from PbpFeaturedFeed.Changed.
            Assert.NotNull(FeaturedChangedHandlers());
            shell.Close(); Dispatcher.UIThread.RunJobs();
            Assert.False(PbpFeaturedFeed.IsActive); Assert.False(clock.Armed);
            Assert.Null(FeaturedChangedHandlers());
        }
        finally
        {
            GameWindow.CloseAllForPanic(); GameWindow.Server = oldServer; CoreSecrets.RetrieveProvider = oldSecrets;
            shell.Close(); BillboardCardHost.Schedule = oldSchedule; PbpFeaturedFeed.ResetForTests();
            try { System.IO.Directory.Delete(root, true); } catch { }
        }
        await Task.CompletedTask;
    });

    private static Delegate? FeaturedChangedHandlers() =>
        (Delegate?)typeof(PbpFeaturedFeed).GetField("Changed", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!.GetValue(null);

    private sealed class StepClock : TimeProvider
    {
        private DateTimeOffset _now = new(2026, 10, 14, 12, 0, 0, TimeSpan.Zero);
        private StepTimer? _timer;
        public bool Armed => _timer is { Armed: true };
        public override DateTimeOffset GetUtcNow() => _now;
        public override ITimer CreateTimer(TimerCallback cb, object? st, TimeSpan due, TimeSpan period) => _timer = new(cb, st, due);
        public void AdvanceAndTick(TimeSpan by) { _now += by; _timer?.FireIfArmed(); }
        private sealed class StepTimer(TimerCallback cb, object? st, TimeSpan due) : ITimer
        {
            public bool Armed { get; private set; } = due != Timeout.InfiniteTimeSpan;
            public bool Change(TimeSpan dueTime, TimeSpan period) { Armed = dueTime != Timeout.InfiniteTimeSpan; return true; }
            public void FireIfArmed() { if (Armed) cb(st); }
            public void Dispose() => Armed = false;
            public ValueTask DisposeAsync() { Armed = false; return ValueTask.CompletedTask; }
        }
    }
}
