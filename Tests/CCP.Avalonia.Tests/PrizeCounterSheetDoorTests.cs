using System;
using System.Collections.Generic;
using System.IO;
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
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>Row pc-1124-16: wallet doors drop the Prize Counter as a 2D sheet over the door window
/// (or fall back to the standalone GameWindow when no sheet view is mounted).</summary>
public sealed class PrizeCounterSheetDoorTests
{
    private sealed class FakeSheetView(Window door, Panel host, Control bar, string from, int zIndex, int insertAt, Func<Control?>? chip) : ICounterSheetView
    {
        public Window? DoorWindow { get; } = door;
        public Panel Host { get; } = host;
        public Control Bar { get; } = bar;
        public string From { get; } = from;
        public int ZIndex { get; } = zIndex;
        public int InsertAt { get; } = insertAt;
        public Func<Control?>? WalletChip { get; } = chip;
        public bool FocusDoorOnClose { get; set; } = true;
        public Control? ScrimLayer => null;
        public event Action? Retracted;

        public int OpenCount, ActiveSession, NextSession = 1;
        public bool ThrowOnLoad;
        public string? LoadedUrl;
        public Action<string>? WantsClose;
        public Action? OnReady;
        public readonly List<JObject> Posted = new();
        public readonly List<(int Session, bool Animate)> Closed = new();

        public int Open(Action<string> wantsClose) { OpenCount++; WantsClose = wantsClose; return ActiveSession = NextSession++; }
        public void Load(int session, string url, Action ready, Action<JObject> message)
        {
            if (ThrowOnLoad) throw new InvalidOperationException("load boom");
            if (session == ActiveSession) { LoadedUrl = url; OnReady = ready; }
        }
        public void Post(int session, object msg) { if (session == ActiveSession) Posted.Add(JObject.Parse(JsonConvert.SerializeObject(msg))); }
        public bool IsPageReady(int session) => session == ActiveSession && OnReady != null;
        public bool IsForeground(int session) => session == ActiveSession && DoorWindow?.IsActive == true;
        public void FocusPage(int session) { }
        public void Close(int session, bool animate) { Closed.Add((session, animate)); if (session == ActiveSession) ActiveSession = 0; Retracted?.Invoke(); }
    }

    private static void EnsurePlatform()
    {
        if (Application.Current is null)
            AppBuilder.Configure<global::ConditioningControlPanel.Avalonia.App>()
                .WithInterFont().With(AppFonts.Options()).ConfigureFonts(AppFonts.Register)
                .UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                .SetupWithoutStarting();
    }

    private static void RunWithDoors(bool useFakeFactory, Action<MainShellWindow, LauncherWindow> body) =>
        AvaloniaTestDispatcher.Run(() =>
        {
            EnsurePlatform();
            var (oldSettings, oldFactory) = (CoreSettings.ServiceProvider, CounterSheetHost.MountFactory);
            var (oldServer, oldIn, oldAudio) = (GameWindow.Server, CoreAccount.IsLoggedInProvider, CoreAudio.PlayOneShotProvider);
            var root = Directory.CreateTempSubdirectory("counter-sheet-door-").FullName;
            var server = new WebAssetServer(root);
            MainShellWindow? shell = null; LauncherWindow? launcher = null;
            try
            {
                var svc = new SettingsService(); CoreSettings.ServiceProvider = () => svc;
                var s = CoreSettings.Current;
                (s.Welcomed, s.HasAcceptedAgeVerification, s.WhatMovedCardShown, s.LauncherSoundEnabled) = (true, true, 1, false);
                (GameWindow.Server, CoreAccount.IsLoggedInProvider, CoreAudio.PlayOneShotProvider) = (() => server, () => true, (_, _, _, _, _) => { });
                CounterSheetHost.MountFactory = useFakeFactory
                    ? (d, h, b, f, z, i, c, _) => new FakeSheetView(d, h, b, f, z, i, c) : null;
                shell = new MainShellWindow { Width = 1400, Height = 900 }; shell.Show();
                launcher = LauncherWindow.OpenFor(shell);
                Dispatcher.UIThread.RunJobs();
                body(shell, launcher);
            }
            finally
            {
                GameWindow.CloseAllForPanic(); Dispatcher.UIThread.RunJobs();
                launcher?.Close(); shell?.Close(); Dispatcher.UIThread.RunJobs();
                (CoreSettings.ServiceProvider, CounterSheetHost.MountFactory) = (oldSettings, oldFactory);
                (GameWindow.Server, CoreAccount.IsLoggedInProvider, CoreAudio.PlayOneShotProvider) = (oldServer, oldIn, oldAudio);
                server.Dispose(); try { Directory.Delete(root, recursive: true); } catch { }
            }
        });

    [Fact]
    public void SparkleWallet_CounterRequestedOverridesInvitePopup_WhenSubscribed() => AvaloniaTestDispatcher.Run(() =>
    {
        EnsurePlatform();
        var wallet = new SparkleWallet();
        var w = new Window { Width = 400, Height = 200, Content = wallet };
        try
        {
            w.Show(); Dispatcher.UIThread.RunJobs();
            var walletButton = wallet.FindControl<Button>("WalletButton")!;
            walletButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.True(wallet.InviteOpen);
            wallet.FindControl<Button>("HelpButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            int requests = 0; wallet.CounterRequested += (_, _) => requests++;
            walletButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(1, requests); Assert.False(wallet.InviteOpen || wallet.HelpOpen);
        }
        finally { w.Close(); }
    });

    [Fact]
    public void DoorsMountSheetsAtExpectedSlots_AndWalletLaunches2DSheetWithSecondPressClose() =>
        RunWithDoors(useFakeFactory: true, (shell, launcher) =>
        {
            var shellSheet = Assert.IsType<FakeSheetView>(((ICounterSheetDoor)shell).CounterSheet);
            var launcherSheet = Assert.IsType<FakeSheetView>(((ICounterSheetDoor)launcher).CounterSheet);
            Assert.Same(shell.Named<Grid>("RootGrid"), shellSheet.Host);
            Assert.IsType<Border>(shellSheet.Bar);
            Assert.Same(shell.Named<SparkleWallet>("HeaderSparkleWallet"), shellSheet.WalletChip?.Invoke());
            Assert.Equal((CounterSheetRules.FromWallet, 9990), (shellSheet.From, shellSheet.ZIndex));

            var launcherRoot = launcher.FindControl<Panel>("RootGrid")!;
            var veil = launcher.FindControl<Control>("LockdownVeil")!;
            Assert.Same(launcherRoot, launcherSheet.Host);
            Assert.Same(launcher.FindControl<Control>("TitleBar"), launcherSheet.Bar);
            Assert.Same(launcher.FindControl<Control>("SpChip"), launcherSheet.WalletChip?.Invoke());
            Assert.Equal(CounterSheetRules.FromLauncher, launcherSheet.From);
            Assert.True(launcherSheet.InsertAt >= 0);
            Assert.Equal(launcherRoot.Children.IndexOf(veil), launcherSheet.InsertAt);

            var walletButton = shell.Named<SparkleWallet>("HeaderSparkleWallet")!.FindControl<Button>("WalletButton")!;
            walletButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.True(GameWindow.IsCounterSheetOpen);
            Assert.Null(GameWindow.OpenForTests(GameWindow.PrizeCounterId));
            Assert.Contains("prizecounter/sheet.html", shellSheet.LoadedUrl, StringComparison.Ordinal);
            shellSheet.OnReady!();
            var init = Assert.Single(shellSheet.Posted, m => (string?)m["type"] == "init");
            Assert.Equal((true, CounterSheetRules.FromWallet), ((bool)init["sheet"]!, (string?)init["from"]));

            walletButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.False(GameWindow.IsCounterSheetOpen);
            Assert.Equal((1, true), Assert.Single(shellSheet.Closed));

            launcher.FindControl<Button>("SpChip")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.True(GameWindow.IsCounterSheetOpen);
            Assert.Contains("prizecounter/sheet.html", launcherSheet.LoadedUrl, StringComparison.Ordinal);
            launcherSheet.OnReady!();
            Assert.True((bool)Assert.Single(launcherSheet.Posted, m => (string?)m["type"] == "init")["sheet"]!);
            launcherSheet.WantsClose!(CounterSheetRules.WhyFailed);
            Assert.True(GameWindow.IsCounterSheetOpen);
            Dispatcher.UIThread.RunJobs();
            Assert.False(GameWindow.IsCounterSheetOpen);
            Assert.Equal((1, false), Assert.Single(launcherSheet.Closed));

            shellSheet.ThrowOnLoad = true;
            walletButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.False(GameWindow.IsCounterSheetOpen);
            Assert.Equal((2, false), (shellSheet.Closed.Count, shellSheet.Closed[1].Animate));
        });

    [Fact]
    public void WalletDoorFallsBackToStandaloneWindow_WhenMountFactoryIsNull() =>
        RunWithDoors(useFakeFactory: false, (shell, launcher) =>
        {
            Assert.Null(((ICounterSheetDoor)shell).CounterSheet);
            Assert.Null(((ICounterSheetDoor)launcher).CounterSheet);
            shell.Named<SparkleWallet>("HeaderSparkleWallet")!.FindControl<Button>("WalletButton")!
                .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.False(GameWindow.IsCounterSheetOpen);
            var win = Assert.IsType<GameWindow>(GameWindow.OpenForTests(GameWindow.PrizeCounterId));
            var sent = new List<JObject>(); win.Posted += json => sent.Add(JObject.Parse(json));
            win.HandleMessage("{\"type\":\"ready\",\"protocol\":1}");
            var init = Assert.Single(sent, m => (string?)m["type"] == "init");
            Assert.Null(init["sheet"]); Assert.Equal(CounterSheetRules.FromWallet, (string?)init["from"]);
        });
}
