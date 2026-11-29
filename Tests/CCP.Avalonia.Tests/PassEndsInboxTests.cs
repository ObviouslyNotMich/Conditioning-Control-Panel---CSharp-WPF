using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Headless;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Controls;
using ConditioningControlPanel.Avalonia.Platform;
using ConditioningControlPanel.Avalonia.Views.Dialogs;
using ConditioningControlPanel.Avalonia.Views.Windows;
using ConditioningControlPanel.Localization;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.Startup.Conversion;
using Newtonsoft.Json.Linq;
using Xunit;
using IconKind = FluentIcons.Common.Symbol;

namespace CCP.Avalonia.Tests;

/// <summary>WPF MainWindow.Inbox.cs MaybePostPassEndsRow: a prepaid pass ending within 3 days
/// (with nothing outlasting it) posts one Inbox row per local day once the server has answered this run.</summary>
[Collection("ExternalOpener")]
public sealed class PassEndsInboxTests
{
    private const string CryptoUrl = "https://app.cclabs.app/crypto";
    private const string Id = "pass-ends-test", Token = "pass-token";

    private static readonly FieldInfo[] ShellEvents = new[] { "TierReadingApplied", "ProfileExtrasApplied" }
        .Select(n => typeof(AccountSeed).GetField(n, BindingFlags.Static | BindingFlags.NonPublic)!).ToArray();

    private static readonly FieldInfo[] PrivateState = new[] { typeof(EntitlementRefresh), typeof(CheckoutWatch) }
        .SelectMany(t => t.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
        .Concat(new[] { typeof(AccountSeed).GetField("Readings", BindingFlags.Static | BindingFlags.NonPublic)! })
        .Where(f => !f.IsInitOnly && !f.IsLiteral).ToArray();

    private static Task Run(Func<MainShellWindow, StartupLadder.TestClock, Task> body) => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        if (Application.Current == null)
            ConditioningControlPanel.Avalonia.Program.BuildAvaloniaApp().UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        var oldSettings = CoreSettings.ServiceProvider;
        var oldGet = CoreSecrets.RetrieveProvider;
        var oldSet = CoreSecrets.StoreProvider;
        var oldUtcNow = AccountSeed.UtcNow;
        var oldOpener = MainShellWindow.PlanOpener;
        var oldShell = ExternalOpener.Shell;
        var oldListeners = ShellEvents.Select(f => f.GetValue(null)).ToArray();
        var oldPrivate = PrivateState.Select(f => f.GetValue(null)).ToArray();
        var oldLifetime = Application.Current!.ApplicationLifetime;
        var lifetimeField = typeof(Application).GetFields(BindingFlags.NonPublic | BindingFlags.Instance)
            .Single(f => typeof(IApplicationLifetime).IsAssignableFrom(f.FieldType));
        MainShellWindow? shell = null;
        var secrets = new Dictionary<string, string?>();
        try
        {
            CoreSecrets.RetrieveProvider = n => secrets.GetValueOrDefault(n);
            CoreSecrets.StoreProvider = (n, v) => secrets[n] = v;
            var service = new SettingsService();
            var s = service.Current;
            s.Welcomed = s.HasAcceptedAgeVerification = true;
            s.SeenFeatureIntros.AddRange(FeatureIntros.All.Keys);
            s.WhatMovedCardShown = 1;
            s.UnifiedId = Id;
            s.AuthToken = Token;
            s.OfflineMode = true;
            s.PatreonTier = 2;
            CoreSettings.ServiceProvider = () => service;
            foreach (var f in PrivateState)
                f.SetValue(null, f.FieldType == typeof(EntitlementReadings) ? new EntitlementReadings()
                    : f.FieldType.IsValueType ? Activator.CreateInstance(f.FieldType) : null);
            StartupLadder.ResetForTests();
            StartupLadder.BeginFirstLaunchQuiet(TimeSpan.FromDays(5));
            var clock = (StartupLadder.TestClock)StartupLadder.Time;
            AccountSeed.UtcNow = () => clock.GetUtcNow().UtcDateTime;
            var lifetime = new ClassicDesktopStyleApplicationLifetime { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            lifetimeField.SetValue(Application.Current, lifetime);
            foreach (var f in ShellEvents) f.SetValue(null, null);
            shell = new MainShellWindow();
            lifetime.MainWindow = shell;
            shell.Show();
            await body(shell, clock);
        }
        finally
        {
            try
            {
                InboxNoticeCard.Open?.Close();
                shell?.Close();
                lifetimeField.SetValue(Application.Current, oldLifetime);
                StartupLadder.ResetForTests();
            }
            finally
            {
                for (var i = 0; i < PrivateState.Length; i++) PrivateState[i].SetValue(null, oldPrivate[i]);
                for (var i = 0; i < ShellEvents.Length; i++) ShellEvents[i].SetValue(null, oldListeners[i]);
                ExternalOpener.Shell = oldShell;
                MainShellWindow.PlanOpener = oldOpener;
                AccountSeed.UtcNow = oldUtcNow;
                CoreSettings.ServiceProvider = oldSettings;
                CoreSecrets.RetrieveProvider = oldGet;
                CoreSecrets.StoreProvider = oldSet;
            }
        }
    });

    private static List<ConditioningControlPanel.Services.Startup.InboxItem> PassRows() =>
        StartupLadder.Inbox.Items.Where(i => i.Key == "conv:" + ConversionRules.KeyPassEnds).ToList();

    private static Button Primary()
    {
        var card = Assert.IsType<InboxNoticeCard>(InboxNoticeCard.Open);
        return card.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "NoticePrimary");
    }

    private static string Label(Button b) => ((TextBlock)b.Content!).Text!;

    [Fact]
    public Task PassEndsRequiresServerAnswerPostsMultiAndOneDayCopyAndStampsOncePerDay() => Run((shell, clock) =>
    {
        var s = CoreSettings.Current;
        var now = clock.GetUtcNow().UtcDateTime;
        var ends = now.AddDays(2);
        s.PassEndsUtc = ends;
        s.ServerPaidUntil = ends;

        // Cached dates alone never post before the server has answered this run.
        shell.MaybePostLapseRow();
        Assert.Empty(PassRows());
        Assert.Empty(s.InboxStamps);

        // Once the server answers this run and extras land, the row posts with multi-day copy.
        AccountSeed.ApplyTierReading(2, "test");
        AccountSeed.ApplyProfileExtras(ProfileExtras.Parse(new JObject
        {
            ["paid_until"] = ends.ToString("O", CultureInfo.InvariantCulture),
            ["crypto_pass"] = new JObject { ["ends_at"] = ends.ToString("O", CultureInfo.InvariantCulture) },
        }));
        Dispatcher.UIThread.RunJobs();

        var row = Assert.Single(PassRows());
        Assert.Equal(Loc.GetF("pass_ends_days", 2), row.Title);
        Assert.Equal(Loc.Get("pass_ends_body"), row.Summary);
        Assert.True(IconMap.TryGet(row.Glyph, out var icon));
        Assert.Equal(IconKind.HourglassHalf, icon.Kind);
        var day1 = ConversionRules.DayStamp(clock.GetLocalNow().DateTime);
        Assert.Equal(day1, s.InboxStamps[ConversionRules.KeyPassEnds]);

        // A focus storm on the same local day does not post again.
        shell.MaybePostLapseRow();
        Assert.Single(PassRows());

        // Next local day (1 day left): posts once more with the singular 1-day title.
        StartupLadder.Inbox.Dismiss(row);
        clock.Advance(TimeSpan.FromDays(1));
        shell.MaybePostLapseRow();
        var oneDayRow = Assert.Single(PassRows());
        Assert.Equal(Loc.Get("pass_ends_one"), oneDayRow.Title);
        Assert.Equal(ConversionRules.DayStamp(clock.GetLocalNow().DateTime), s.InboxStamps[ConversionRules.KeyPassEnds]);

        // When a subscription outlasts the pass (paid_until null or later), nothing is posted.
        StartupLadder.Inbox.Dismiss(oneDayRow);
        clock.Advance(TimeSpan.FromHours(12));
        s.InboxStamps.Clear();
        s.ServerPaidUntil = null;
        shell.MaybePostLapseRow();
        Assert.Empty(PassRows());
        return Task.CompletedTask;
    });

    [Fact]
    public Task PassEndsCardOpensCryptoUrlThroughExternalOpenerAndPanicClosesWithoutOpening() => Run((shell, clock) =>
    {
        var s = CoreSettings.Current;
        var ends = clock.GetUtcNow().UtcDateTime.AddHours(18);
        s.PassEndsUtc = ends;
        s.ServerPaidUntil = ends;
        AccountSeed.ApplyTierReading(2, "test");
        shell.MaybePostLapseRow();

        var row = Assert.Single(PassRows());
        var launched = new List<string>();
        ExternalOpener.Shell = target => { launched.Add(target); return true; };

        // Panic closes the notice card without running its action.
        StartupLadder.Inbox.Open(row);
        var card = Assert.IsType<InboxNoticeCard>(InboxNoticeCard.Open);
        Assert.Same(shell, card.Owner);
        Assert.Equal(Loc.Get("pass_ends_action"), Label(Primary()));
        PanicSurfaces.All.Single(x => x.Id == "inbox-notice").Stop(null);
        Assert.False(card.IsVisible);
        Assert.Null(InboxNoticeCard.Open);
        Assert.Empty(launched);

        // Under SandboxNet.Active, ExternalOpener refuses the public crypto URL.
        Assert.True(SandboxNet.Active);
        row.Open!();
        Primary().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Empty(launched);
        InboxNoticeCard.Open?.Close();

        // Outside the sandbox, clicking the primary button reaches ExternalOpener.Shell with the crypto URL.
        var sandbox = typeof(SandboxNet).GetProperty(nameof(SandboxNet.Active))!;
        var oldSandbox = (bool)sandbox.GetValue(null)!;
        try
        {
            sandbox.SetValue(null, false);
            row.Open!();
            Primary().RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(new[] { CryptoUrl }, launched);
        }
        finally
        {
            sandbox.SetValue(null, oldSandbox);
            InboxNoticeCard.Open?.Close();
        }
        return Task.CompletedTask;
    });
}
