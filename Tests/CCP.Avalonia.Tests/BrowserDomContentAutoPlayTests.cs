using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Views.Controls;
using ConditioningControlPanel.Avalonia.Views.Controls.Companion;
using ConditioningControlPanel.Avalonia.Views.Tabs;
using ConditioningControlPanel.Avalonia.Views.Windows;
using ConditioningControlPanel.Services;
using Xunit;

namespace CCP.Avalonia.Tests;

public sealed class BrowserDomContentAutoPlayTests
{
    private static Task WithShellAsync(Func<MainShellWindow, WebHost, List<string>, Task> body) =>
        AvaloniaTestDispatcher.RunAsync(async () =>
        {
            ChatThresholdLinksTests.Setup();
            var (prevSettings, prevNav) = (CoreSettings.ServiceProvider, CompanionLinkLauncher.Navigate);
            var settings = new SettingsService();
            CoreSettings.ServiceProvider = () => settings;
            (settings.Current.OfflineMode, settings.Current.ProtectBrowserVideoPlayback, settings.Current.Welcomed,
                settings.Current.HasAcceptedAgeVerification, settings.Current.WhatMovedCardShown, settings.Current.AvatarEnabled)
                = (false, false, true, true, 1, false);
            var shell = new MainShellWindow();
            try
            {
                shell.Show(); Dispatcher.UIThread.RunJobs();
                var host = shell.Named<SettingsTabView>("SettingsTab")!.FindControl<WebHost>("BrowserWebHost")!;
                var scripts = new List<string>();
                host.ScriptInvoker = s => { scripts.Add(s); return Task.FromResult<string?>(null); };
                host.NavigationInvoker = _ => true;
                host.NewScrolllerEngine()(true);
                await body(shell, host, scripts);
            }
            finally
            {
                (CoreSettings.ServiceProvider, CompanionLinkLauncher.Navigate) = (prevSettings, prevNav);
                LockCardWindow.EndWebVideo(); shell.Close(); Dispatcher.UIThread.RunJobs();
            }
        });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task WatchLinkAndRemoteTakeoverFireAtDomContentLoadedBeforeNavigationFinished(bool remote) =>
        WithShellAsync(async (shell, host, scripts) =>
        {
            var delay = new TaskCompletionSource();
            shell.BrowserAutoPlayDelay = () => delay.Task;
            var url = new Uri("https://127.0.0.1/video/example-123.html");
            if (remote) Assert.Null(shell.PlayHypnotubeFromRemote(url.AbsoluteUri));
            else { CompanionLinkLauncher.Navigate = shell.NavigateCompanionUrlAsync; await CompanionLinkLauncher.OpenAsync(url.AbsoluteUri); }
            host.OnDomContentLoaded(url);
            Assert.DoesNotContain(scripts, s => s.Contains("querySelector('video')"));
            delay.SetResult(); Dispatcher.UIThread.RunJobs();
            Assert.Single(scripts, s => s.Contains("querySelector('video')"));
            host.OnNavigationCompleted(url); Dispatcher.UIThread.RunJobs();
            Assert.Single(scripts, s => s.Contains("querySelector('video')"));
        });

    [Fact]
    public Task NavigationFinishedFallbackStillWorksAndLateDomReadyDoesNotDoubleFire() =>
        WithShellAsync((shell, host, scripts) =>
        {
            shell.BrowserAutoPlayDelay = () => Task.CompletedTask;
            var url = new Uri("https://127.0.0.1/video/fallback.html");
            Assert.True(shell.NavigateToUrlInBrowser(url.AbsoluteUri, autoPlayFullscreen: true));
            host.OnNavigationCompleted(url); Dispatcher.UIThread.RunJobs();
            Assert.Single(scripts, s => s == WebHostTakeover.VideoAutoPlayScript);
            host.OnDomContentLoaded(url); Dispatcher.UIThread.RunJobs();
            Assert.Single(scripts, s => s == WebHostTakeover.VideoAutoPlayScript);
            return Task.CompletedTask;
        });

    [Fact]
    public Task PlaylistStillWaitsForNavigationFinished() =>
        WithShellAsync((shell, host, scripts) =>
        {
            shell.BrowserAutoPlayDelay = () => Task.CompletedTask;
            var url = new Uri("https://127.0.0.1/bambicloud.com/playlist/42");
            Assert.True(shell.NavigateToUrlInBrowser(url.AbsoluteUri, autoPlayFullscreen: true));
            host.OnDomContentLoaded(url); Dispatcher.UIThread.RunJobs();
            Assert.DoesNotContain(scripts, s => s == WebHostTakeover.PlaylistAutoPlayScript);
            host.OnNavigationCompleted(url); Dispatcher.UIThread.RunJobs();
            Assert.Single(scripts, s => s == WebHostTakeover.PlaylistAutoPlayScript);
            return Task.CompletedTask;
        });

    [Fact]
    public Task PanicNewNavigationAndFailureCancelDomContentLoadedAutoPlay() =>
        WithShellAsync((shell, host, scripts) =>
        {
            var delay = new TaskCompletionSource();
            var waits = 0;
            shell.BrowserAutoPlayDelay = () => { waits++; return delay.Task; };
            var url = new Uri("https://127.0.0.1/video/cancel.html");
            Assert.True(shell.NavigateToUrlInBrowser(url.AbsoluteUri, autoPlayFullscreen: true));
            shell.PanicPauseBrowserMedia(); host.OnDomContentLoaded(url);
            Assert.Equal(0, waits);
            Assert.True(shell.NavigateToUrlInBrowser(url.AbsoluteUri, autoPlayFullscreen: true));
            host.OnDomContentLoaded(url); Assert.Equal(1, waits);
            shell.PanicPauseBrowserMedia(); delay.SetResult(); Dispatcher.UIThread.RunJobs();
            Assert.DoesNotContain(scripts, s => s == WebHostTakeover.VideoAutoPlayScript);
            delay = new TaskCompletionSource();
            Assert.True(shell.NavigateToUrlInBrowser(url.AbsoluteUri, autoPlayFullscreen: true));
            Assert.True(shell.NavigateToUrlInBrowser("https://127.0.0.1/other"));
            host.OnDomContentLoaded(url); Assert.Equal(1, waits);
            Assert.True(shell.NavigateToUrlInBrowser(url.AbsoluteUri, autoPlayFullscreen: true));
            host.OnNavigationCompleted(url, success: false); host.OnDomContentLoaded(url);
            Assert.Equal(1, waits);
            Assert.DoesNotContain(scripts, s => s == WebHostTakeover.VideoAutoPlayScript);
            return Task.CompletedTask;
        });

    [Fact]
    public Task WebHostInstallsDomReadyScriptFiltersTokensAndIgnoresStaleDocuments() =>
        WithShellAsync(async (_, host, _) =>
        {
            Assert.True(host.ReportDomContentLoaded);
            var installed = new List<string>();
            host.DomReadyScriptInstaller = s => { installed.Add(s); return Task.FromResult(true); };
            host.NewScrolllerEngine();
            await host.PrepareScrolllerGate(2, true); await host.PrepareScrolllerGate(2, true);
            Assert.Single(installed);
            var token = Regex.Match(installed[0], "const token = \"([^\"]+)\"").Groups[1].Value;
            Assert.False(string.IsNullOrEmpty(token));
            var (ready, leaked) = (new List<Uri>(), new List<string>());
            host.DomContentLoaded += ready.Add; host.WebMessage += leaked.Add;
            host.OnWebMessage("{\"type\":\"ccpDomContentLoaded\",\"token\":\"wrong\",\"url\":\"https://127.0.0.1/v\"}");
            host.OnWebMessage(JsonSerializer.Serialize(new { type = "ccpDomContentLoaded", token, url = "about:blank" }));
            Assert.Empty(ready); Assert.Empty(leaked);
            var raw = JsonSerializer.Serialize(new { type = "ccpDomContentLoaded", token, url = "https://127.0.0.1/v1" });
            host.OnWebMessage(raw); host.OnWebMessage(JsonSerializer.Serialize(raw));
            Assert.Equal(2, ready.Count); Assert.Equal(new Uri("https://127.0.0.1/v1"), ready[0]); Assert.Empty(leaked);
            Uri oldPage = new("https://127.0.0.1/old"), req = new("https://127.0.0.1/next"), redir = new("https://127.0.0.1/final");
            host.OnNavigationStarted(null, new WebViewNavigationStartingEventArgs { Request = oldPage });
            Assert.True(host.Navigate(req));
            ready.Clear(); host.OnDomContentLoaded(oldPage); Assert.Empty(ready);
            host.OnNavigationStarted(null, new WebViewNavigationStartingEventArgs { Request = req });
            host.OnNavigationStarted(null, new WebViewNavigationStartingEventArgs { Request = redir });
            host.OnDomContentLoaded(oldPage); host.OnDomContentLoaded(req); Assert.Empty(ready);
            host.OnDomContentLoaded(new Uri("https://127.0.0.1/final#t=10")); Assert.Single(ready);
            host.NewScrolllerEngine(); await host.PrepareScrolllerGate(3, true);
            Assert.Equal(2, installed.Count); ready.Clear(); host.OnWebMessage(raw); Assert.Empty(ready);
        });
}
