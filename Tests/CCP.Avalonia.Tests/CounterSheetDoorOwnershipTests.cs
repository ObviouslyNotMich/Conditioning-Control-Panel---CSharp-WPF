using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Interactivity;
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
using AvApp = ConditioningControlPanel.Avalonia.App;

namespace CCP.Avalonia.Tests;

/// <summary>Row pc-1124-43 (WPF a49a1861ac): per-window door-sheet mounting, selection, lifecycle, and fallback.</summary>
public sealed class CounterSheetDoorOwnershipTests
{
    private sealed record MountCall(Window Door, Panel Host, Control Bar, string From, int ZIndex, int InsertAt, Func<Control?>? WalletChip, bool Warm, FakeSheet View);

    private sealed class FakeSheet : ICounterSheetView
    {
        public Window? DoorWindow { get; init; }
        public bool FocusDoorOnClose { get; set; }
        public Control? ScrimLayer => null;
        public event Action? Retracted;
        public int NextSession { get; private set; }
        public int ActiveSession { get; private set; }
        public string? LastUrl { get; private set; }
        public List<JObject> Posted { get; } = new();
        public List<(int Session, bool Animate)> Closes { get; } = new();
        public List<Action<string>> WantsClose { get; } = new();
        public Action? LastReady { get; private set; }
        public Action<JObject>? LastMessage { get; private set; }
        public int LoadCalls { get; private set; }
        public bool ForceForeground { get; set; }
        public int Open(Action<string> wantsClose) { ActiveSession = ++NextSession; WantsClose.Add(wantsClose); return ActiveSession; }
        public void Load(int s, string url, Action ready, Action<JObject> msg) { if (s == ActiveSession) { LoadCalls++; LastUrl = url; LastReady = ready; LastMessage = msg; } }
        public void Post(int s, object msg) { if (s == ActiveSession) Posted.Add(JObject.FromObject(msg)); }
        public bool IsPageReady(int s) => s == ActiveSession && LastReady != null;
        public bool IsForeground(int s) => s == ActiveSession && (ForceForeground || DoorWindow?.IsActive == true);
        public void FocusPage(int s) { }
        public void Close(int s, bool animate) { Closes.Add((s, animate)); if (s == ActiveSession) { ActiveSession = 0; Retracted?.Invoke(); } }
    }

    private sealed class OfflineWire : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage r, CancellationToken ct)
            => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"ok\":true,\"tabs\":[]}") });
    }

    private static void Run(Action<List<MountCall>> body, bool mountSheets = true) => AvaloniaTestDispatcher.Run(() =>
    {
        if (Application.Current is null)
            AppBuilder.Configure<AvApp>().UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();

        var service = new SettingsService();
        var (oldSettings, oldMount, oldServer, oldSignIn) = (CoreSettings.ServiceProvider, CounterSheetHost.MountFactory, GameWindow.Server, GameWindow.CounterSignIn);
        var (oldHttp, oldBase, oldSecret, oldIn) = (GameWindow.CounterHttp, GameWindow.CounterServerBase, CoreSecrets.RetrieveProvider, CoreAccount.IsLoggedInProvider);
        var root = Directory.CreateTempSubdirectory("sheet-door-").FullName;
        var server = new WebAssetServer(root);
        var mounts = new List<MountCall>();
        try
        {
            CoreSettings.ServiceProvider = () => service;
            var s = CoreSettings.Current;
            (s.Welcomed, s.HasAcceptedAgeVerification, s.WhatMovedCardShown, s.LauncherSoundEnabled) = (true, true, 1, false);
            (GameWindow.Server, GameWindow.CounterHttp, GameWindow.CounterServerBase) = (() => server, () => new HttpClient(new OfflineWire()), () => "http://shop.test");
            (CoreSecrets.RetrieveProvider, CoreAccount.IsLoggedInProvider) = (n => n == CoreSecrets.AuthToken ? "tok" : null, () => true);
            CounterSheetHost.MountFactory = mountSheets
                ? (door, host, bar, from, zIndex, insertAt, walletChip, warm) =>
                {
                    var fake = new FakeSheet { DoorWindow = door };
                    mounts.Add(new MountCall(door, host, bar, from, zIndex, insertAt, walletChip, warm, fake));
                    return fake;
                }
                : null;
            body(mounts);
        }
        finally
        {
            GameWindow.CloseAllForPanic();
            GameWindow.CloseCounterForExit();
            LauncherWindow.Instance?.Close();
            Dispatcher.UIThread.RunJobs();
            (CoreSettings.ServiceProvider, CounterSheetHost.MountFactory, GameWindow.Server, GameWindow.CounterSignIn) = (oldSettings, oldMount, oldServer, oldSignIn);
            (GameWindow.CounterHttp, GameWindow.CounterServerBase, CoreSecrets.RetrieveProvider, CoreAccount.IsLoggedInProvider) = (oldHttp, oldBase, oldSecret, oldIn);
            server.Dispose();
            try { Directory.Delete(root, true); } catch { }
        }
    });

    [Fact]
    public void MainShellWindow_MountsSheetUnderHeaderBar_AndImplementsDoor() => Run(mounts =>
    {
        var shell = new MainShellWindow { Width = 1400, Height = 900 };
        try
        {
            shell.Show(); Dispatcher.UIThread.RunJobs();
            var m = Assert.Single(mounts);
            var wallet = shell.Named<SparkleWallet>("HeaderSparkleWallet")!;
            Assert.Same(m.View, Assert.IsAssignableFrom<ICounterSheetDoor>(shell).CounterSheet);
            Assert.Same(shell, m.Door);
            Assert.Same(shell.Named<Grid>("RootGrid"), m.Host);
            Assert.Same((wallet.Parent as Control)?.Parent, Assert.IsType<Border>(m.Bar));
            Assert.Equal((CounterSheetRules.FromWallet, 9990, -1, true), (m.From, m.ZIndex, m.InsertAt, m.Warm));
            Assert.Same(wallet, m.WalletChip?.Invoke());
        }
        finally { shell.Close(); Dispatcher.UIThread.RunJobs(); }
    });

    [Fact]
    public void LauncherWindow_MountsSheetBeforeLockdownVeil_AndImplementsDoor() => Run(mounts =>
    {
        var launcher = LauncherWindow.Open(); Dispatcher.UIThread.RunJobs();
        var m = Assert.Single(mounts);
        var root = launcher.FindControl<Panel>("RootGrid")!;
        var veil = launcher.FindControl<Border>("LockdownVeil")!;
        Assert.Same(m.View, Assert.IsAssignableFrom<ICounterSheetDoor>(launcher).CounterSheet);
        Assert.Same(launcher, m.Door);
        Assert.Same(root, m.Host);
        Assert.Same(launcher.FindControl<Border>("TitleBar"), m.Bar);
        Assert.True(m.InsertAt >= 0, "LockdownVeil must be a direct child of RootGrid");
        Assert.Equal((CounterSheetRules.FromLauncher, 0, root.Children.IndexOf(veil), true), (m.From, m.ZIndex, m.InsertAt, m.Warm));
        Assert.Same(launcher.FindControl<Button>("SpChip"), m.WalletChip?.Invoke());
    });

    [Fact]
    public void SheetDoorSelection_PicksPreferredDoor_FallsBackWhenHiddenMinimizedOrBootHidden_AndFallsBackToWindow()
    {
        Run(mounts =>
        {
            var shell = new MainShellWindow { Width = 1400, Height = 900 };
            try
            {
                shell.Show(); var launcher = LauncherWindow.OpenFor(shell); Dispatcher.UIThread.RunJobs();
                var panelSheet = mounts.Single(x => x.From == CounterSheetRules.FromWallet).View;
                var launcherSheet = mounts.Single(x => x.From == CounterSheetRules.FromLauncher).View;

                Assert.Null(GameWindow.LaunchPrizeCounter(CounterSheetRules.FromLauncher));
                Assert.Equal((1, 0), (launcherSheet.ActiveSession, panelSheet.ActiveSession));
                Assert.Null(GameWindow.LaunchPrizeCounter(CounterSheetRules.FromLauncher));
                Assert.Equal(0, launcherSheet.ActiveSession);

                Assert.Null(GameWindow.LaunchPrizeCounter(CounterSheetRules.FromWallet));
                Assert.Equal(1, panelSheet.ActiveSession);
                Assert.Null(GameWindow.LaunchPrizeCounter(CounterSheetRules.FromWallet));

                // Panel hidden for launcher-first boot -> "wallet" skips panel and picks launcher.
                shell.BuildingHiddenForBoot = true;
                Assert.Same(launcherSheet, GameWindow.SheetDoorView(CounterSheetRules.FromWallet));
                shell.BuildingHiddenForBoot = false;

                launcher.WindowState = WindowState.Minimized; Dispatcher.UIThread.RunJobs();
                Assert.Null(GameWindow.LaunchPrizeCounter(CounterSheetRules.FromLauncher));
                Assert.Equal(2, panelSheet.ActiveSession);
                GameWindow.CloseAllForPanic();

                launcher.WindowState = WindowState.Normal; shell.Hide(); Dispatcher.UIThread.RunJobs();
                Assert.Null(GameWindow.LaunchPrizeCounter(CounterSheetRules.FromWallet));
                Assert.Equal(2, launcherSheet.ActiveSession);
            }
            finally { shell.Close(); Dispatcher.UIThread.RunJobs(); }
        });

        Run(_ =>
        {
            var shell = new MainShellWindow { Width = 1400, Height = 900 };
            try
            {
                shell.Show(); Dispatcher.UIThread.RunJobs();
                var w = GameWindow.LaunchPrizeCounter(CounterSheetRules.FromWallet);
                Assert.NotNull(w); Assert.Same(w, GameWindow.OpenForTests(GameWindow.PrizeCounterId));
            }
            finally { shell.Close(); Dispatcher.UIThread.RunJobs(); }
        }, mountSheets: false);
    }

    [Fact]
    public void DoorSheet_PostsSheetInit_SecondPressCloses_WantsCloseMapsReason_AndKeptEscapeRoutes() => Run(mounts =>
    {
        var shell = new MainShellWindow { Width = 1400, Height = 900 };
        try
        {
            shell.Show(); Dispatcher.UIThread.RunJobs();
            var sheet = Assert.Single(mounts).View;
            var walletBtn = shell.Named<SparkleWallet>("HeaderSparkleWallet")!.FindControl<Button>("WalletButton")!;
            void Press() => walletBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

            Press();
            Assert.Equal(1, sheet.ActiveSession);
            Assert.Contains("prizecounter/sheet.html", sheet.LastUrl);
            Assert.Null(GameWindow.OpenForTests(GameWindow.PrizeCounterId));
            sheet.LastReady!();
            var init = Assert.Single(sheet.Posted, o => (string?)o["type"] == "init");
            Assert.Equal((true, CounterSheetRules.FromWallet), ((bool)init["sheet"]!, (string?)init["from"]));

            // First Escape over active ready sheet sends kept-escape; second inside 2 s panics and closes.
            var s = CoreSettings.Current;
            (s.PanicKey, s.PanicKeyEnabled) = ("Escape", true);
            sheet.ForceForeground = true;
            var t0 = new DateTime(2026, 1, 1, 12, 0, 0);
            shell.HandlePanicKeyPress(t0); Dispatcher.UIThread.RunJobs();
            Assert.Equal(("kept-escape", 1), ((string?)sheet.Posted.Last()["type"], sheet.ActiveSession));
            shell.HandlePanicKeyPress(t0.AddSeconds(1)); Dispatcher.UIThread.RunJobs();
            Assert.Equal((0, (1, false), PrizeCounterRules.ClosePanic), (sheet.ActiveSession, sheet.Closes.Last(), GameWindow.LastSheetCloseReason));

            // Second wallet press closes with animation (CloseBack).
            Press();
            var staleClose = sheet.WantsClose[1];
            Press();
            Assert.Equal((0, (2, true), PrizeCounterRules.CloseBack), (sheet.ActiveSession, sheet.Closes.Last(), GameWindow.LastSheetCloseReason));

            // Stale wantsClose is ignored; active WhyFailed is queued -> CloseFailed (cut); scrim -> CloseBack (animated).
            Press(); staleClose(CounterSheetRules.WhyFailed); Dispatcher.UIThread.RunJobs();
            Assert.Equal(3, sheet.ActiveSession);
            sheet.WantsClose[2](CounterSheetRules.WhyFailed);
            Assert.Equal(3, sheet.ActiveSession);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal((0, (3, false), PrizeCounterRules.CloseFailed), (sheet.ActiveSession, sheet.Closes.Last(), GameWindow.LastSheetCloseReason));

            Press(); sheet.WantsClose[3]("scrim"); Dispatcher.UIThread.RunJobs();
            Assert.Equal((0, (4, true), PrizeCounterRules.CloseBack), (sheet.ActiveSession, sheet.Closes.Last(), GameWindow.LastSheetCloseReason));

            Press(); GameWindow.CloseCounterForExit();
            Assert.Equal(((5, false), PrizeCounterRules.CloseAppExit), (sheet.Closes.Last(), GameWindow.LastSheetCloseReason));
        }
        finally { shell.Close(); Dispatcher.UIThread.RunJobs(); }
    });

    [Fact]
    public void DoorSheet_AsyncSignInRace_StaleCompletionDoesNotReloadReopenedSheet() => Run(mounts =>
    {
        var shell = new MainShellWindow { Width = 1400, Height = 900 };
        try
        {
            shell.Show(); Dispatcher.UIThread.RunJobs();
            var sheet = Assert.Single(mounts).View;
            CoreSettings.Current.UnifiedId = null;
            var pending1 = new TaskCompletionSource();
            var pending2 = new TaskCompletionSource();
            int signInCalls = 0;
            GameWindow.CounterSignIn = _ => ++signInCalls == 1 ? pending1.Task : pending2.Task;

            // Session 1 triggers signin; while pending, session 1 closes and session 2 opens.
            Assert.Null(GameWindow.LaunchPrizeCounter(CounterSheetRules.FromWallet));
            var staleReady = sheet.LastReady!;
            sheet.LastMessage!(new JObject { ["type"] = "signin" });
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(1, signInCalls);

            GameWindow.CloseSheetFor(PrizeCounterRules.CloseBack);
            Assert.Null(GameWindow.LaunchPrizeCounter(CounterSheetRules.FromWallet));
            int loadsAfterReopen = sheet.LoadCalls;

            // Stale ready callback and stale CounterSignIn completion must not post or reload session 2.
            staleReady();
            Assert.Empty(sheet.Posted);
            CoreSettings.Current.UnifiedId = "acct-new";
            pending1.SetResult();
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(loadsAfterReopen, sheet.LoadCalls);

            // Session 2 is not stuck behind session 1's sign-in token and can start its own sign-in.
            CoreSettings.Current.UnifiedId = null;
            sheet.LastMessage!(new JObject { ["type"] = "signin" });
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(2, signInCalls);
            pending2.SetResult();
            Dispatcher.UIThread.RunJobs();
        }
        finally { shell.Close(); Dispatcher.UIThread.RunJobs(); }
    });
}
