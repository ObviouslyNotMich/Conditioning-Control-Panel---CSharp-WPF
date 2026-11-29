using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Platform;
using ConditioningControlPanel.Avalonia.Views.Controls;
using ConditioningControlPanel.Avalonia.Views.Games;
using ConditioningControlPanel.Avalonia.Views.Windows;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.PrizeCounter;
using Newtonsoft.Json.Linq;
using Xunit;
using S = ConditioningControlPanel.Services.PrizeCounter.CounterSheetRules.Surface;

namespace CCP.Avalonia.Tests;

/// <summary>Row pc-1124-57: game doors open the 2D counter sheet inside the game window.</summary>
public sealed class GameCounterSheetTests
{
    private sealed class FakeSheetView(Window door, Panel host, Control bar, string from, bool warm) : ICounterSheetView
    {
        public Window? DoorWindow => door;
        public Control Bar => bar;
        public bool Warm => warm;
        public bool FocusDoorOnClose { get; set; } = true;
        public Control? ScrimLayer { get; } = new Border { Background = Brushes.Black, Opacity = 0.6 };
        public event Action? Retracted;
        public int OpenSession { get; set; } = 1;
        public bool Foreground { get; set; } = true;
        public bool Ready { get; private set; }
        public bool ThrowOnOpen { get; set; }
        public bool ThrowOnLoad { get; set; }
        public string? LoadedUrl { get; private set; }
        public int FocusCalls { get; private set; }
        public List<bool> CloseCalls { get; } = new();
        public List<JObject> Posted { get; } = new();
        private Action<string>? _wantsClose; private Action? _onReady; private Action<JObject>? _onMessage;
        private int _active;
        public string From => from; public Panel Host => host;

        public int Open(Action<string> wantsClose)
        {
            if (ThrowOnOpen) throw new InvalidOperationException("open failed");
            if (OpenSession == 0) return 0;
            (_active, _wantsClose, Ready) = (OpenSession++, wantsClose, false);
            return _active;
        }
        public void Load(int session, string url, Action ready, Action<JObject> message)
        {
            if (ThrowOnLoad) throw new InvalidOperationException("load failed");
            (LoadedUrl, _onReady, _onMessage) = (url, ready, message);
        }
        public void Post(int session, object msg) => Posted.Add(msg as JObject ?? JObject.FromObject(msg));
        public bool IsPageReady(int session) => session == _active && Ready;
        public bool IsForeground(int session) => session == _active && Foreground;
        public void FocusPage(int session) { if (session == _active) FocusCalls++; }
        public void Close(int session, bool animate) { CloseCalls.Add(animate); _active = 0; Ready = false; if (!animate) Retracted?.Invoke(); }
        public void FireReady() { Ready = true; _onReady?.Invoke(); }
        public void FireWantsClose(string why) => _wantsClose?.Invoke(why);
        public void FireRetracted() => Retracted?.Invoke();
    }

    private static void RunHeadless(Action<MainShellWindow, WebAssetServer> body) => AvaloniaTestDispatcher.Run(() =>
    {
        if (Application.Current is null)
            AppBuilder.Configure<global::ConditioningControlPanel.Avalonia.App>()
                .WithInterFont().With(AppFonts.Options()).ConfigureFonts(AppFonts.Register)
                .UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        var service = new SettingsService();
        var (oldSettings, oldServer, oldMount, oldGameHost, oldForce3D, oldLinuxRace) =
            (CoreSettings.ServiceProvider, GameWindow.Server, CounterSheetHost.MountFactory, GameWindow.GameHostOf, GameWindow.Force3DOverride, GameWindow.UseLinuxRaceCard);
        var (oldLab, oldAudio, oldIn, oldBase, oldLeash) =
            (CoreEntitlement.HasLabProvider, CoreAudio.PlayOneShotProvider, CoreAccount.IsLoggedInProvider, GameWindow.CounterServerBase, MainShellWindow.LeashGateDueProvider);
        var root = Directory.CreateTempSubdirectory("game-sheet-").FullName;
        using var server = new WebAssetServer(root);
        CoreSettings.ServiceProvider = () => service;
        var s = CoreSettings.Current;
        (s.Welcomed, s.HasAcceptedAgeVerification, s.WhatMovedCardShown, s.LauncherSoundEnabled) = (true, true, 1, false);
        (GameWindow.Server, GameWindow.CounterServerBase, GameWindow.UseLinuxRaceCard) = (() => server, () => null, () => false);
        (CoreEntitlement.HasLabProvider, CoreAudio.PlayOneShotProvider, CoreAccount.IsLoggedInProvider, MainShellWindow.LeashGateDueProvider) =
            (() => true, (_, _, _, _, _) => { }, () => false, () => false);
        MainShellWindow? shell = null;
        try { shell = new MainShellWindow(); shell.Show(); Dispatcher.UIThread.RunJobs(); body(shell, server); }
        finally
        {
            GameWindow.CloseAllForPanic(); GameWindow.CloseCounterForExit(); Dispatcher.UIThread.RunJobs(); shell?.Close();
            (CounterSheetHost.MountFactory, GameWindow.GameHostOf, GameWindow.Force3DOverride, GameWindow.UseLinuxRaceCard, GameWindow.Server, GameWindow.CounterServerBase) =
                (oldMount, oldGameHost, oldForce3D, oldLinuxRace, oldServer, oldBase);
            (CoreEntitlement.HasLabProvider, CoreAudio.PlayOneShotProvider, CoreAccount.IsLoggedInProvider, MainShellWindow.LeashGateDueProvider, CoreSettings.ServiceProvider) =
                (oldLab, oldAudio, oldIn, oldLeash, oldSettings);
            Directory.Delete(root, true);
        }
    });

    [Fact]
    public void GameCounterSheet_For_MountsColdWithTopStrip_AndRefusesHiddenOrUnmounted() => RunHeadless((_, server) =>
    {
        var game = new GameWindow(GameWindow.Games[GameWindow.PbpId]);
        game.Load(server);
        FakeSheetView? mounted = null;
        CounterSheetHost.MountFactory = (d, h, b, f, _, _, _, w) => mounted = new FakeSheetView(d, h, b, f, w);
        Assert.Null(GameCounterSheet.For(game, "piecebypiece"));
        Assert.Null(mounted);

        game.Show(); Dispatcher.UIThread.RunJobs();
        CounterSheetHost.MountFactory = null;
        Assert.Null(GameCounterSheet.For(game, "piecebypiece"));

        CounterSheetHost.MountFactory = (d, h, b, f, _, _, _, w) => mounted = new FakeSheetView(d, h, b, f, w);
        var sheet = GameCounterSheet.For(game, "piecebypiece");
        Assert.NotNull(sheet);
        Assert.Same(sheet, GameCounterSheet.For(game, "piecebypiece"));
        Assert.False(mounted!.Warm);
        Assert.False(mounted.FocusDoorOnClose);
        var strip = Assert.IsType<Border>(mounted.Bar);
        Assert.Equal((CounterSheetRules.GameTopDip, VerticalAlignment.Top, false, Brushes.Black), (strip.Height, strip.VerticalAlignment, strip.IsHitTestVisible, strip.Background));
        Assert.Equal(0.6, strip.Opacity, 3);
        mounted.ScrimLayer!.Opacity = 0.25;
        Assert.Equal(0.25, strip.Opacity, 3);
    });

    [Theory]
    [InlineData("glassroad", "kart")]
    [InlineData("piecebypiece", "chess")]
    public void GameDoors_OpenGameSheet_FreezeOmitInitSheetFocusAndThawOnRetracted(string door, string tab) => RunHeadless((_, _) =>
    {
        FakeSheetView? fake = null;
        CounterSheetHost.MountFactory = (d, h, b, f, _, _, _, w) => fake = new FakeSheetView(d, h, b, f, w);
        var game = GameWindow.Launch(door)!;
        game.Web.Focusable = true;
        game.Activate();
        Dispatcher.UIThread.RunJobs();
        var heard = new List<string>();
        Assert.Null(GameWindow.LaunchPrizeCounter(door, tab, heard.Add));
        Assert.Equal(S.GameSheet, GameWindow.OpenSurface);
        Assert.Null(GameWindow.OpenForTests(GameWindow.PrizeCounterId));
        Assert.EndsWith("/prizecounter/sheet.html", new Uri(fake!.LoadedUrl!).AbsolutePath);

        var sheet = GameCounterSheet.For(game, door)!;
        Assert.True(sheet.IsFrozen && !game.Web.IsVisible);
        int focusBefore = fake.FocusCalls;
        fake.FireReady(); Dispatcher.UIThread.RunJobs();
        var init = Assert.Single(fake.Posted, m => (string?)m["type"] == "init");
        Assert.Null(init["sheet"]);
        Assert.Equal((door, tab), ((string?)init["from"], (string?)init["tab"]));
        Assert.True(fake.FocusCalls > focusBefore);

        fake.FireWantsClose("scrim"); Dispatcher.UIThread.RunJobs();
        Assert.Equal(new[] { "back" }, heard);
        Assert.Equal((S.None, true), (GameWindow.OpenSurface, sheet.IsFrozen));
        Assert.False(game.Web.IsFocused);
        fake.FireRetracted();
        Assert.True(!sheet.IsFrozen && game.Web.IsVisible && game.Web.IsFocused);

        // Failed tab-switch reload closes cleanly with failed without NRE and thaws without stealing focus.
        heard.Clear(); fake.ThrowOnLoad = false;
        GameWindow.LaunchPrizeCounter(door, tab, heard.Add);
        fake.ThrowOnLoad = true;
        GameWindow.LaunchPrizeCounter(door, tab == "kart" ? "chess" : "kart");
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(new[] { "failed" }, heard);
        Assert.Equal((S.None, false, true, false), (GameWindow.OpenSurface, sheet.IsFrozen, game.Web.IsVisible, game.Web.IsFocused));

        // Failed initial load and failed Open both clean up, notify once with failed, and leave game unfrozen.
        heard.Clear();
        GameWindow.LaunchPrizeCounter(door, tab, heard.Add); Dispatcher.UIThread.RunJobs();
        Assert.Equal(new[] { "failed" }, heard);
        Assert.Equal((S.None, false, true), (GameWindow.OpenSurface, sheet.IsFrozen, game.Web.IsVisible));

        heard.Clear(); fake.ThrowOnLoad = false; fake.ThrowOnOpen = true;
        GameWindow.LaunchPrizeCounter(door, tab, heard.Add); Dispatcher.UIThread.RunJobs();
        Assert.Equal(new[] { "failed" }, heard);
        Assert.Equal((S.None, false, true), (GameWindow.OpenSurface, sheet.IsFrozen, game.Web.IsVisible));
    });

    [Fact]
    public void GameDoors_FallBackToStandaloneWindow_WhenUnavailableOrForce3D() => RunHeadless((_, _) =>
    {
        var board = GameWindow.Launch(GameWindow.PbpId)!;
        Dispatcher.UIThread.RunJobs();
        CounterSheetHost.MountFactory = null;
        var w1 = GameWindow.LaunchPrizeCounter("piecebypiece", "chess");
        Assert.True(w1 != null && GameWindow.OpenSurface == S.Window);
        w1!.CloseFor("back"); Dispatcher.UIThread.RunJobs();

        FakeSheetView? fake = null;
        CounterSheetHost.MountFactory = (d, h, b, f, _, _, _, w) => fake = new FakeSheetView(d, h, b, f, w);
        GameWindow.Force3DOverride = true;
        var w2 = GameWindow.LaunchPrizeCounter("piecebypiece", "chess");
        Assert.True(w2 != null && GameWindow.OpenSurface == S.Window && fake == null);
        w2!.CloseFor("back"); Dispatcher.UIThread.RunJobs();

        GameWindow.Force3DOverride = false;
        CounterSheetHost.MountFactory = (d, h, b, f, _, _, _, w) => fake = new FakeSheetView(d, h, b, f, w) { OpenSession = 0 };
        var w3 = GameWindow.LaunchPrizeCounter("piecebypiece", "chess");
        Assert.True(w3 != null && GameWindow.OpenSurface == S.Window && board.Web.IsVisible);
    });

    [Fact]
    public void ClosesOpenFirst_SwitchesBetweenSurfaces_AndBoardCloseDetachesOpener() => RunHeadless((_, _) =>
    {
        var views = new Dictionary<string, FakeSheetView>();
        CounterSheetHost.MountFactory = (d, h, b, f, _, _, _, w) => views[f] = new FakeSheetView(d, h, b, f, w);
        var board = GameWindow.Launch(GameWindow.PbpId)!;
        _ = GameWindow.Launch(GameWindow.GlassroadId)!;
        Dispatcher.UIThread.RunJobs();

        var (heardBoard, heardRace) = (new List<string>(), new List<string>());
        GameWindow.LaunchPrizeCounter("piecebypiece", "chess", heardBoard.Add);
        GameWindow.LaunchPrizeCounter("glassroad", "kart", heardRace.Add);
        Assert.Equal(new[] { "back" }, heardBoard);
        Assert.Equal(S.GameSheet, GameWindow.OpenSurface);
        Assert.Single(views["piecebypiece"].CloseCalls);

        GameWindow.Force3DOverride = true;
        var win = GameWindow.LaunchPrizeCounter("piecebypiece", "chess");
        Assert.True(win != null && GameWindow.OpenSurface == S.Window);
        Assert.Equal(new[] { "back" }, heardRace);
        win!.CloseFor("back"); Dispatcher.UIThread.RunJobs();

        GameWindow.Force3DOverride = false;
        board.HandleMessage("{\"type\":\"open-prize-counter\"}");
        Assert.Equal(S.GameSheet, GameWindow.OpenSurface);
        var sentAfterClose = new List<string>();
        board.Posted += sentAfterClose.Add;
        board.Close();
        views["piecebypiece"].FireWantsClose("door-closed"); Dispatcher.UIThread.RunJobs();
        Assert.Empty(sentAfterClose);
    });

    [Fact]
    public void PanicKey_RoutesEscapeToOpenGameSheet_BeforeUnderlyingGame() => RunHeadless((shell, _) =>
    {
        (CoreSettings.Current.PanicKey, CoreSettings.Current.PanicKeyEnabled) = ("Escape", true);
        FakeSheetView? fake = null;
        CounterSheetHost.MountFactory = (d, h, b, f, _, _, _, w) => fake = new FakeSheetView(d, h, b, f, w);
        var board = GameWindow.Launch(GameWindow.PbpId)!;
        board.Activate(); Dispatcher.UIThread.RunJobs();
        board.HandleMessage("{\"type\":\"ready\"}");
        var (boardSent, heard) = (new List<JObject>(), new List<string>());
        board.Posted += json => boardSent.Add(JObject.Parse(json));
        GameWindow.LaunchPrizeCounter("piecebypiece", "chess", heard.Add);
        fake!.FireReady(); Dispatcher.UIThread.RunJobs();
        fake.Posted.Clear(); boardSent.Clear();

        var t0 = new DateTime(2026, 11, 29, 12, 0, 0);
        shell.HandlePanicKeyPress(t0); Dispatcher.UIThread.RunJobs();
        Assert.Equal(("kept-escape", S.GameSheet), ((string?)Assert.Single(fake.Posted)["type"], GameWindow.OpenSurface));
        Assert.DoesNotContain(boardSent, m => (string?)m["type"] == "pbp:escape");

        shell.HandlePanicKeyPress(t0.AddSeconds(1)); Dispatcher.UIThread.RunJobs();
        Assert.Equal(new[] { "panic" }, heard);
        Assert.Equal((S.None, false), (GameWindow.OpenSurface, GameWindow.IsAnyOpen()));
    });
}
