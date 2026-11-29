using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel.Avalonia.Views.Controls;
using ConditioningControlPanel.Avalonia.Views.Windows;
using ConditioningControlPanel.Localization;
using ConditioningControlPanel.Services.UI;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>
/// Parity port of WPF commit ea4df93a70 (ccp-bugs #1701, row s19-games-pill-lockdown):
/// during Lockdown, a refused launcher door pill (Play &gt; Games) skips the "Open Games?"
/// confirmation popup and ShowTab displays the launcher veil's line ("Lockdown is on. The
/// launcher waits.") every time without spending the moved-note budget.
/// </summary>
public sealed class GamesPillLockdownTests
{
    private static void SetUp()
    {
        if (Application.Current != null) return;
        AppBuilder.Configure<global::ConditioningControlPanel.Avalonia.App>()
            .UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
            .SetupWithoutStarting();
    }

    private static Task WithStrip(Action<SectionTabStrip> body) => AvaloniaTestDispatcher.RunAsync(() =>
    {
        SetUp();
        LocalizationManager.Instance.SetLanguage("en");
        var locked = PanelDoorLink.IsLockedDown;
        var strip = new SectionTabStrip { MotionOverride = global::ConditioningControlPanel.Models.MotionLevel.Off };
        var host = new Window { Content = strip, Width = 1400, Height = 180 };
        try
        {
            host.Show();
            strip.Show(NavSections.Play, "playeyes");
            host.UpdateLayout();
            body(strip);
        }
        finally
        {
            host.Close();
            PanelDoorLink.IsLockedDown = locked;
        }
        return Task.CompletedTask;
    });

    private static Task WithShell(Action<MainShellWindow> body) => AvaloniaTestDispatcher.RunAsync(() =>
    {
        SetUp();
        LocalizationManager.Instance.SetLanguage("en");
        var service = new global::ConditioningControlPanel.Services.SettingsService();
        global::ConditioningControlPanel.CoreSettings.ServiceProvider = () => service;
        var st = global::ConditioningControlPanel.CoreSettings.Current;
        (st.Welcomed, st.HasAcceptedAgeVerification, st.WhatMovedCardShown) = (true, true, 1);
        var hook = PanelDoorLink.OpenLauncherDoor;
        var fallback = PanelDoorLink.Fallback;
        var locked = PanelDoorLink.IsLockedDown;
        var shell = new MainShellWindow { Width = 1400, Height = 860 };
        try
        {
            shell.Show();
            Dispatcher.UIThread.RunJobs();
            body(shell);
        }
        finally
        {
            shell.Close();
            PanelDoorLink.OpenLauncherDoor = hook;
            PanelDoorLink.Fallback = fallback;
            PanelDoorLink.IsLockedDown = locked;
            global::ConditioningControlPanel.CoreSettings.ServiceProvider = null;
        }
        return Task.CompletedTask;
    });

    private static void Click(Control control)
    {
        var top = TopLevel.GetTopLevel(control)!;
        top.UpdateLayout();
        var at = control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), top)!.Value;
        top.MouseMove(at);
        top.MouseDown(at, MouseButton.Left);
        top.MouseUp(at, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
    }

    [Fact]
    public Task DuringLockdown_GamesPillSkipsConfirmPopup_AndRequestsTabDirectly() => WithStrip(strip =>
    {
        PanelDoorLink.IsLockedDown = () => true;
        var requested = new List<string>();
        strip.TabRequested += tab => requested.Add(tab.Key);

        var gamesPill = strip.PillFor("play");
        Assert.NotNull(gamesPill);

        Click(gamesPill!);

        Assert.Null(strip.ConfirmingKey);
        Assert.Null(strip.ConfirmationPopup);
        Assert.Equal(new[] { "play" }, requested);
    });

    [Fact]
    public Task WhenLockdownCheckThrows_GamesPillFailsClosedAndSkipsConfirmPopup() => WithStrip(strip =>
    {
        PanelDoorLink.IsLockedDown = () => throw new InvalidOperationException("simulated lockdown probe error");
        var requested = new List<string>();
        strip.TabRequested += tab => requested.Add(tab.Key);

        Click(strip.PillFor("play")!);

        Assert.Null(strip.ConfirmingKey);
        Assert.Null(strip.ConfirmationPopup);
        Assert.Equal(new[] { "play" }, requested);
    });

    [Fact]
    public Task WhenNotLockedDown_GamesPillStillAsksBeforeOpening() => WithStrip(strip =>
    {
        PanelDoorLink.IsLockedDown = () => false;
        var requested = new List<string>();
        strip.TabRequested += tab => requested.Add(tab.Key);

        Click(strip.PillFor("play")!);

        Assert.Equal("play", strip.ConfirmingKey);
        Assert.NotNull(strip.ConfirmationPopup);
        Assert.Empty(requested);
    });

    [Fact]
    public Task DuringLockdown_ShowTabOnGamesDoor_ShowsLockdownLineEveryTimeWithoutSpendingBudget() => WithShell(shell =>
    {
        var opened = new List<string>();
        var fellBack = 0;
        PanelDoorLink.OpenLauncherDoor = opened.Add;
        PanelDoorLink.Fallback = () => fellBack++;
        PanelDoorLink.IsLockedDown = () => true;

        var st = global::ConditioningControlPanel.CoreSettings.Current;
        st.NavMovedToastHits = 99; // moved-note budget already spent

        shell.ShowTab("presets");
        Dispatcher.UIThread.RunJobs();

        var expectedLine = Loc.Get(PanelDoorLink.LockdownLineKey);
        Assert.False(string.IsNullOrWhiteSpace(expectedLine));

        for (int attempt = 0; attempt < 2; attempt++)
        {
            shell.ShowTab("play");
            Dispatcher.UIThread.RunJobs();
            Assert.Empty(opened);
            Assert.Equal(0, fellBack);
            Assert.Equal("presets", shell.CurrentTab);
            Assert.True(shell.PageStrip!.MovedNoteShown);
            Assert.Equal(expectedLine, shell.PageStrip.MovedNoteTextForTests);
            Assert.Equal(99, st.NavMovedToastHits);
        }
    });
}
