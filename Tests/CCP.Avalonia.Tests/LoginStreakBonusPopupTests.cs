using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Controls;
using ConditioningControlPanel.Avalonia.Platform;
using ConditioningControlPanel.Avalonia.Views.Windows;
using ConditioningControlPanel.Localization;
using ConditioningControlPanel.Models;
using ConditioningControlPanel.Services;
using IconKind = FluentIcons.Common.Symbol;
using Xunit;

namespace CCP.Avalonia.Tests;

// WPF SkillTreeService.cs:400-451: paying a login streak bonus queues the localized AchievementPopup
// with gift icon and milestone_rewards art; panic and profile teardown cancel queued popups and close open ones.
[Collection(RunsAloneCollection.Name)]
public sealed class LoginStreakBonusPopupTests
{
    private static readonly DateTime Day = new(2026, 4, 7);

    private static void EnsureApp()
    {
        if (Application.Current is null)
            global::ConditioningControlPanel.Avalonia.Program.BuildAvaloniaApp()
                .UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                .SetupWithoutStarting();
    }

    private static List<AchievementPopup> TrackOpenedPopups(Action<List<AchievementPopup>> body)
    {
        var opened = new List<AchievementPopup>();
        using var sub = Window.WindowOpenedEvent.AddClassHandler<AchievementPopup>((w, _) => opened.Add(w));
        try
        {
            body(opened);
            return opened;
        }
        finally
        {
            foreach (var p in opened.ToArray())
            {
                try { p.Close(); } catch { }
            }
        }
    }

    private static void WithOfflineProfile(Action<AchievementEngine, SettingsService> act)
    {
        var dir = Directory.CreateTempSubdirectory("ccp-streak-popup-").FullName;
        var oldProvider = CoreSettings.ServiceProvider;
        var oldEmi = LoginStreakHead.EmiStreakMoment;
        var service = new SettingsService(Path.Combine(dir, "settings.json"));
        service.Current.OfflineMode = true;
        service.Current.OfflineUsername = "offline-test";
        CoreSettings.ServiceProvider = () => service;
        LoginStreakHead.EmiStreakMoment = (_, _) => { };
        try
        {
            var engine = new AchievementEngine(new AchievementStore(Path.Combine(dir, "achievements.json")));
            act(engine, service);
        }
        finally
        {
            LoginStreakHead.Stop();
            LoginStreakHead.EmiStreakMoment = oldEmi;
            CoreSettings.ServiceProvider = oldProvider;
            Directory.Delete(dir, true);
        }
    }

    [Fact]
    public void PaidBonusShowsDailyStreakPopupWithWpfCopyAndPanicClosesIt() => AvaloniaTestDispatcher.Run(() =>
    {
        EnsureApp();
        TrackOpenedPopups(opened => WithOfflineProfile((engine, service) =>
        {
            engine.Progress.LastLaunchDate = Day.AddDays(-1);
            engine.Progress.ConsecutiveDays = 6;
            LoginStreakHead.QuestXpReady(engine);

            Assert.True(LoginStreakHead.Rollover(engine, service.Current, Day));
            Dispatcher.UIThread.RunJobs();

            var popup = Assert.Single(opened);
            Assert.True(popup.IsVisible);
            Assert.Equal(Loc.GetF("skill_streak_bonus_name", 7),
                popup.FindControl<TextBlock>("TxtName")!.Text);
            Assert.Equal(Loc.GetF("skill_streak_bonus_flavor", 150, 7),
                popup.FindControl<TextBlock>("TxtFlavor")!.Text);
            Assert.Equal(Loc.Get("skill_daily_streak_bonus_header"),
                popup.FindControl<TextBlock>("TxtHeaderText")!.Text);
            Assert.Equal(IconKind.Gift,
                popup.FindControl<IconGlyph>("TxtHeaderIcon")!.Kind);
            Assert.NotNull(popup.FindControl<Image>("AchievementImage")!.Source);

            var surface = Assert.Single(PanicSurfaces.All, s => s.Id == "daily-streak-bonus");
            surface.Stop(null);
            Assert.False(popup.IsVisible);
        }));
    });

    [Fact]
    public void PanicCancelsQueuedDailyStreakPopupBeforeItShows() => AvaloniaTestDispatcher.Run(() =>
    {
        EnsureApp();
        TrackOpenedPopups(opened => WithOfflineProfile((engine, service) =>
        {
            engine.Progress.LastLaunchDate = Day.AddDays(-1);
            engine.Progress.ConsecutiveDays = 3;
            LoginStreakHead.QuestXpReady(engine);

            Assert.True(LoginStreakHead.Rollover(engine, service.Current, Day));
            var surface = Assert.Single(PanicSurfaces.All, s => s.Id == "daily-streak-bonus");
            surface.Stop(null);
            Dispatcher.UIThread.RunJobs();

            Assert.Empty(opened);
        }));
    });

    [Fact]
    public void ClearProfileCancelsQueuedDailyStreakPopup() => AvaloniaTestDispatcher.Run(() =>
    {
        EnsureApp();
        TrackOpenedPopups(opened => WithOfflineProfile((engine, service) =>
        {
            engine.Progress.LastLaunchDate = Day.AddDays(-1);
            engine.Progress.ConsecutiveDays = 3;
            LoginStreakHead.QuestXpReady(engine);

            Assert.True(LoginStreakHead.Rollover(engine, service.Current, Day));
            LoginStreakHead.ClearProfile();
            Dispatcher.UIThread.RunJobs();

            Assert.Empty(opened);
        }));
    });

    [Fact]
    public void UnpaidOrBrokenStreakShowsNoDailyStreakPopup() => AvaloniaTestDispatcher.Run(() =>
    {
        EnsureApp();
        TrackOpenedPopups(opened => WithOfflineProfile((engine, service) =>
        {
            engine.Progress.LastLaunchDate = Day.AddDays(-3);
            engine.Progress.ConsecutiveDays = 5;
            LoginStreakHead.QuestXpReady(engine);

            Assert.True(LoginStreakHead.Rollover(engine, service.Current, Day));
            Dispatcher.UIThread.RunJobs();

            Assert.Empty(opened);
        }));
    });
}
