using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Platform;
using ConditioningControlPanel.Avalonia.Views.Tabs;
using ConditioningControlPanel.Localization;
using ConditioningControlPanel.Models;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.Program;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>
/// Parity port of WPF LockdownDurationPresetTests (commits ed0bc67396 / 954611501e, row s19-lockdown-lengths):
/// LockdownTabView.axaml's CmbLockdownDuration offers 40 and 50 minutes between 30 and 60, keeps the 20-minute
/// default (SelectedIndex 3), resolves labels in all ten languages, and covers every single-session timed target.
/// </summary>
public sealed class LockdownDurationPresetTests
{
    private static readonly int[] Expected = { 5, 10, 15, 20, 30, 40, 50, 60, 120, 240 };

    private static void EnsureApp()
    {
        if (Application.Current is null)
            AppBuilder.Configure<global::ConditioningControlPanel.Avalonia.App>()
                .WithInterFont().With(AppFonts.Options()).ConfigureFonts(AppFonts.Register)
                .UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                .SetupWithoutStarting();
    }

    [Fact]
    public async Task HeadlessPicker_OffersFortyAndFiftyInOrder_WithDefaultTwentyAndNoQuestHint()
    {
        await AvaloniaTestDispatcher.RunAsync(() =>
        {
            EnsureApp();
            var tab = new LockdownTabView();
            var win = new Window { Content = tab };
            win.Show();
            try
            {
                var combo = tab.FindControl<ComboBox>("CmbLockdownDuration");
                var hint = tab.FindControl<TextBlock>("TxtLockdownQuestHint");
                Assert.NotNull(combo);
                Assert.NotNull(hint);

                var items = combo!.Items.OfType<ComboBoxItem>().ToList();
                var tags = items.Select(i => int.Parse((string)i.Tag!)).ToList();
                Assert.Equal(Expected, tags);

                // Default stays 20 minutes (SelectedIndex 3).
                Assert.Equal(3, combo.SelectedIndex);
                Assert.Equal("20", (combo.SelectedItem as ComboBoxItem)?.Tag);

                var idx40 = tags.IndexOf(40);
                var idx50 = tags.IndexOf(50);
                Assert.Equal(Loc.Get("btn_40_minutes"), items[idx40].Content?.ToString());
                Assert.Equal(Loc.Get("btn_50_minutes"), items[idx50].Content?.ToString());

                // Both 40 and 50 minutes satisfy the quest minimum (hint stays hidden).
                combo.SelectedIndex = idx40;
                Assert.False(hint!.IsVisible);
                combo.SelectedIndex = idx50;
                Assert.False(hint.IsVisible);

                Assert.Contains("40 minutes", LockdownTabView.LockdownWarning(40, new AppSettings(), windows: false));
                Assert.Contains("50 minutes", LockdownTabView.LockdownWarning(50, new AppSettings(), windows: false));
            }
            finally { win.Close(); }
            return Task.CompletedTask;
        });
    }

    [Fact]
    public void AxamlPicker_EveryLengthHasALabelInEveryLanguage()
    {
        var (tags, keys, index) = Picker();
        Assert.Equal(Expected, tags);
        Assert.Equal(3, index);
        Assert.Equal("btn_40_minutes", keys[tags.IndexOf(40)]);
        Assert.Equal("btn_50_minutes", keys[tags.IndexOf(50)]);

        var langs = Directory.GetFiles(Path.Combine(RepoRoot(), "CCP.Core", "Localization", "Languages"), "*.json");
        Assert.Equal(10, langs.Length);
        foreach (var file in langs)
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(file));
            for (int i = 0; i < keys.Count; i++)
            {
                Assert.True(doc.RootElement.TryGetProperty(keys[i], out var v), $"{Path.GetFileName(file)} has no {keys[i]}");
                var shown = tags[i] >= 120 ? (tags[i] / 60).ToString() : tags[i].ToString();
                Assert.Contains(shown, v.GetString());
            }
        }
    }

    [Fact]
    public void EveryTimedQuestAndProgramTask_HasACloseLockdownLength()
    {
        var (tags, _, _) = Picker();
        var targets = TimedTargets();
        Assert.Contains(targets, t => t.Minutes == 40);
        foreach (var (what, minutes) in targets)
        {
            var fit = tags.Where(t => t >= minutes).DefaultIfEmpty(-1).Min();
            Assert.True(fit >= minutes && fit - minutes <= 5,
                $"{what} needs {minutes} min; the closest lockdown is {(fit < 0 ? "none" : fit + " min")}");
        }
    }

    private static List<(string What, int Minutes)> TimedTargets()
    {
        var list = new List<(string, int)>();
        foreach (var q in QuestDefinition.DailyQuests.Where(q => q.Category == QuestCategory.Autonomy))
            list.Add(($"daily quest {q.Id}", q.TargetValue));

        var lockdownMinutes = new Regex(@"Lockdown of (\d+) minutes");
        foreach (var p in BuiltInPrograms.All())
            foreach (var d in p.Chapters.SelectMany(c => c.Days))
                foreach (var t in d.Tasks)
                {
                    if (t.Verifier == QuestCategory.Autonomy)
                        list.Add(($"{p.Id} {t.Id}", t.TargetValue));
                    else if (t.Verifier == QuestCategory.Lockdown && lockdownMinutes.Match(t.Description) is { Success: true } m)
                        list.Add(($"{p.Id} {t.Id}", int.Parse(m.Groups[1].Value)));
                }
        list.Add(("lockdown quest minimum", (int)QuestService.LockdownQuestMinimum.TotalMinutes));
        return list;
    }

    private static (List<int> Tags, List<string> Keys, int SelectedIndex) Picker()
    {
        var axaml = File.ReadAllText(Path.Combine(RepoRoot(), "CCP.Avalonia", "Views", "Tabs", "LockdownTabView.axaml"));
        var combo = Regex.Match(axaml, "<ComboBox[^>]*x:Name=\"CmbLockdownDuration\"[\\s\\S]*?</ComboBox>").Value;
        Assert.NotEmpty(combo);
        var index = int.Parse(Regex.Match(combo, "SelectedIndex=\"(\\d+)\"").Groups[1].Value);
        var items = Regex.Matches(combo, "<ComboBoxItem Content=\"\\{loc:Str (\\w+)\\}\" Tag=\"(\\d+)\"/>");
        var keys = items.Select(m => m.Groups[1].Value).ToList();
        var tags = items.Select(m => int.Parse(m.Groups[2].Value)).ToList();
        Assert.Equal(Regex.Matches(combo, "<ComboBoxItem").Count, tags.Count);
        return (tags, keys, index);
    }

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "CCP.Avalonia")))
            dir = dir.Parent;
        Assert.True(dir != null, "could not locate the repo root from " + AppContext.BaseDirectory);
        return dir!.FullName;
    }
}
