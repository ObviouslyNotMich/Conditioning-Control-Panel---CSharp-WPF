using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel.Avalonia.Controls.Rows;
using ConditioningControlPanel.Avalonia.Views.Tabs;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>
/// Readable Rows sweep for the six tab views (WPF b66f958aab, b16695b591, a036f60df8, 8b3bc6a323,
/// 782ce07b79, 722b4dd854, 8d28742853): Haptics (violet hue, single-column extras, pane-filling width),
/// Takeover (pink), Remote Control (cyan), Lockdown (orange), Chaster (option rows + limits) and
/// She's Listening (coral).
/// </summary>
public sealed class TabsRowsTests
{
    private static void EnsureApp()
    {
        if (Application.Current is null)
            AppBuilder.Configure<global::ConditioningControlPanel.Avalonia.App>()
                .UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                .SetupWithoutStarting();
    }

    private static Window Host(Control content, double width = 1160, double height = 900)
    {
        var w = new Window { Width = width, Height = height, Content = content };
        w.Show();
        Dispatcher.UIThread.RunJobs();
        return w;
    }

    private static RowLabel[] Labels(Control root) =>
        root.GetLogicalDescendants().OfType<RowLabel>().ToArray();

    private static void ExpandAll(Control root)
    {
        foreach (var e in root.GetLogicalDescendants().OfType<Expander>().ToList())
            e.IsExpanded = true;
    }

    [Fact]
    public Task Haptics_tab_wears_violet_rows_single_column_extras_and_fills_pane() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        var view = new HapticsTabView();
        var w = Host(view, width: 1160);
        try
        {
            Assert.True(RowHue.GetTintSliders(view));
            var scroller = view.GetLogicalDescendants().OfType<ScrollViewer>().First();
            var root = Assert.IsType<StackPanel>(scroller.Content);
            Assert.Equal(Color.Parse("#B47BFF"), RowHue.GetHue(root));
            Assert.True(Grid.GetIsSharedSizeScope(root));
            Assert.Equal(HorizontalAlignment.Stretch, root.HorizontalAlignment);
            Assert.Equal(1280, root.MaxWidth);
            // Margin 6 left + 18 right = 24px gutter (WPF b16695b591 HapticsPaneWidthTests).
            Assert.InRange(root.Bounds.Width, 1160 - 24 - 2, 1160 - 24 + 0.5);

            ExpandAll(view);
            view.FindControl<Border>("VideoHapticSyncSliders")!.IsVisible = true;
            view.FindControl<Expander>("HapticAudioAdvanced")!.IsVisible = true;
            Dispatcher.UIThread.RunJobs();

            var labels = Labels(view);
            Assert.Equal(21, labels.Length);
            Assert.All(labels, l =>
            {
                Assert.True(l.Emblem.HasValue);
                Assert.Equal(Color.Parse("#B47BFF"), l.EffectiveHue);
            });

            // Extras block converted from 2 columns to single column (WPF b66f958aab).
            var funScript = view.FindControl<CheckBox>("ChkHapticFunScript")!;
            var extrasGrid = Assert.IsType<Grid>(funScript.Parent);
            Assert.Single(extrasGrid.ColumnDefinitions);

            // Preserved RowValue names + at-most units on max-power and DSP max.
            foreach (var name in new[]
            {
                "TxtHapticIntensity", "TxtHapticMaxPower", "TxtHapticOverrideCooldown",
                "TxtHapticLuminance", "TxtHapticDtrhAmbient", "TxtVideoHapticDelay", "TxtVideoHapticPower",
                "TxtDspSensitivity", "TxtDspSmoothing", "TxtDspBass", "TxtDspRms", "TxtDspOnset", "TxtDspMax"
            })
            {
                var rv = view.FindControl<RowValue>(name);
                Assert.NotNull(rv);
                Assert.Equal(Color.Parse("#B47BFF"), rv!.EffectiveHue);
            }
            Assert.False(string.IsNullOrWhiteSpace(view.FindControl<RowValue>("TxtHapticMaxPower")!.Unit));
            Assert.False(string.IsNullOrWhiteSpace(view.FindControl<RowValue>("TxtDspMax")!.Unit));

            // IsOn tracks CheckBox.IsChecked live.
            var autoConnect = view.FindControl<CheckBox>("ChkHapticAutoConnect")!;
            var autoLabel = Assert.IsType<RowLabel>(autoConnect.Content);
            autoConnect.IsChecked = false;
            Dispatcher.UIThread.RunJobs();
            Assert.False(autoLabel.IsOn);
            autoConnect.IsChecked = true;
            Dispatcher.UIThread.RunJobs();
            Assert.True(autoLabel.IsOn);
        }
        finally { w.Close(); }

        // A very wide host still stops at 1280px (WPF b16695b591).
        var wideView = new HapticsTabView();
        var wide = Host(wideView, width: 1700);
        try
        {
            var wideRoot = Assert.IsType<StackPanel>(wideView.GetLogicalDescendants().OfType<ScrollViewer>().First().Content);
            Assert.InRange(wideRoot.Bounds.Width, 1279.5, 1280.5);
        }
        finally { wide.Close(); }
        return Task.CompletedTask;
    });

    [Fact]
    public Task Takeover_tab_wears_pink_rows_and_preserves_names() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        var view = new BambiTakeoverTabView();
        var w = Host(view);
        try
        {
            Assert.True(RowHue.GetTintSliders(view));
            var root = Assert.IsType<Grid>(view.GetLogicalDescendants().OfType<ScrollViewer>().First().Content);
            Assert.Equal(Color.Parse("#FF69B4"), RowHue.GetHue(root));
            Assert.True(Grid.GetIsSharedSizeScope(root));

            ExpandAll(view);
            Dispatcher.UIThread.RunJobs();

            var labels = Labels(view);
            Assert.Equal(27, labels.Length);
            Assert.All(labels, l =>
            {
                Assert.True(l.Emblem.HasValue);
                Assert.Equal(Color.Parse("#FF69B4"), l.EffectiveHue);
            });

            foreach (var name in new[]
            {
                "TxtAutoFlash", "TxtAutoVideo", "TxtAutoSubliminal", "TxtAutoBubbles",
                "TxtAutoPinkFilter", "TxtAutoLockCards", "TxtAutoBouncing", "TxtAutoMindwipe"
            })
                Assert.NotNull(view.FindControl<RowLabel>(name));

            foreach (var name in new[]
            {
                "TxtAutonomyInterval", "TxtAutonomyCooldown", "TxtAutonomyIntensity",
                "TxtAutonomyAnnounce", "TxtWallpaperDuration", "TxtMantraChantVolume", "TxtMantraChantGap"
            })
                Assert.NotNull(view.FindControl<RowValue>(name));

            var idle = view.FindControl<CheckBox>("ChkAutonomyIdle")!;
            var idleRow = Assert.IsType<Grid>(idle.Parent);
            var idleLabel = idleRow.Children.OfType<RowLabel>().Single();
            idle.IsChecked = false;
            Dispatcher.UIThread.RunJobs();
            Assert.False(idleLabel.IsOn);
            idle.IsChecked = true;
            Dispatcher.UIThread.RunJobs();
            Assert.True(idleLabel.IsOn);
        }
        finally { w.Close(); }
        return Task.CompletedTask;
    });

    [Fact]
    public Task Remote_control_tab_wears_cyan_rows() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        var view = new RemoteControlTabView();
        var w = Host(view);
        try
        {
            Assert.True(RowHue.GetTintSliders(view));
            var root = Assert.IsType<Grid>(view.GetLogicalDescendants().OfType<ScrollViewer>().First().Content);
            Assert.Equal(Color.Parse("#5ED4E8"), RowHue.GetHue(root));
            Assert.True(Grid.GetIsSharedSizeScope(root));

            view.FindControl<StackPanel>("OptInFormPanel")!.IsVisible = true;
            Dispatcher.UIThread.RunJobs();

            var labels = Labels(view);
            Assert.Equal(5, labels.Length);
            Assert.All(labels, l =>
            {
                Assert.True(l.Emblem.HasValue);
                Assert.Equal(Color.Parse("#5ED4E8"), l.EffectiveHue);
            });

            var stop = view.FindControl<CheckBox>("ChkStopEffectsOnRemoteDisconnect")!;
            var stopLabel = Assert.IsType<Grid>(stop.Parent).Children.OfType<RowLabel>().Single();
            stop.IsChecked = false;
            Dispatcher.UIThread.RunJobs();
            Assert.False(stopLabel.IsOn);
            stop.IsChecked = true;
            Dispatcher.UIThread.RunJobs();
            Assert.True(stopLabel.IsOn);
        }
        finally { w.Close(); }
        return Task.CompletedTask;
    });

    [Fact]
    public Task Lockdown_tab_wears_orange_rows() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        var view = new LockdownTabView();
        var w = Host(view);
        try
        {
            Assert.True(RowHue.GetTintSliders(view));
            var root = Assert.IsType<Grid>(view.GetLogicalDescendants().OfType<ScrollViewer>().First().Content);
            Assert.Equal(Color.Parse("#FF8A5C"), RowHue.GetHue(root));
            Assert.True(Grid.GetIsSharedSizeScope(root));

            var labels = Labels(view);
            Assert.Equal(10, labels.Length);
            Assert.All(labels, l =>
            {
                Assert.True(l.Emblem.HasValue);
                Assert.Equal(Color.Parse("#FF8A5C"), l.EffectiveHue);
            });

            var hide = view.FindControl<CheckBox>("ChkLockdownHideTimer")!;
            var hideLabel = Assert.IsType<Grid>(hide.Parent).Children.OfType<RowLabel>().Single();
            hide.IsChecked = false;
            Dispatcher.UIThread.RunJobs();
            Assert.False(hideLabel.IsOn);
            hide.IsChecked = true;
            Dispatcher.UIThread.RunJobs();
            Assert.True(hideLabel.IsOn);
        }
        finally { w.Close(); }
        return Task.CompletedTask;
    });

    [Fact]
    public Task Chaster_tab_wears_option_rows() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        var view = new ChasterTabView();
        var w = Host(view);
        try
        {
            Assert.True(RowHue.GetTintSliders(view));
            view.FindControl<Border>("LimitsCard")!.IsVisible = true;
            Dispatcher.UIThread.RunJobs();

            // 4 rows on this head (FlashDodge, DayLimit, BacklogLimit, Relock); NatashaFold trigger
            // weight slider is still unported under ca1dc0dbbb.
            var labels = Labels(view);
            Assert.Equal(4, labels.Length);
            Assert.All(labels, l => Assert.True(l.Emblem.HasValue));

            var day = view.FindControl<RowValue>("TxtDayLimit");
            var backlog = view.FindControl<RowValue>("TxtBacklogLimit");
            Assert.NotNull(day);
            Assert.NotNull(backlog);
            Assert.False(string.IsNullOrWhiteSpace(day!.Unit));
            Assert.False(string.IsNullOrWhiteSpace(backlog!.Unit));

            var relock = view.FindControl<CheckBox>("ChkRelock")!;
            var relockLabel = Assert.IsType<RowLabel>(relock.Content);
            relock.IsChecked = false;
            Dispatcher.UIThread.RunJobs();
            Assert.False(relockLabel.IsOn);
            relock.IsChecked = true;
            Dispatcher.UIThread.RunJobs();
            Assert.True(relockLabel.IsOn);
        }
        finally { w.Close(); }
        return Task.CompletedTask;
    });

    [Fact]
    public Task SheListening_tab_wears_coral_rows() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        var view = new SheListeningTabView();
        var w = Host(view, width: 1200);
        try
        {
            Assert.True(RowHue.GetTintSliders(view));
            Assert.Equal(Color.Parse("#FF7E6B"), RowHue.GetHue(view));
            var root = Assert.IsType<Grid>(view.GetLogicalDescendants().OfType<ScrollViewer>().First().Content);
            Assert.True(Grid.GetIsSharedSizeScope(root));

            var labels = Labels(view);
            Assert.Equal(2, labels.Length);
            Assert.All(labels, l =>
            {
                Assert.True(l.Emblem.HasValue);
                Assert.Equal(Color.Parse("#FF7E6B"), l.EffectiveHue);
            });

            var micVal = view.FindControl<RowValue>("TxtSL_MicSensitivity");
            Assert.NotNull(micVal);
            Assert.Equal(Color.Parse("#FF7E6B"), micVal!.EffectiveHue);

            var mantras = view.FindControl<CheckBox>("ChkSL_Mantras")!;
            var mantrasRow = Assert.IsType<Grid>(mantras.Parent);
            var mantrasLabel = mantrasRow.GetLogicalDescendants().OfType<RowLabel>().Single();
            mantras.IsChecked = false;
            Dispatcher.UIThread.RunJobs();
            Assert.False(mantrasLabel.IsOn);
            mantras.IsChecked = true;
            Dispatcher.UIThread.RunJobs();
            Assert.True(mantrasLabel.IsOn);
        }
        finally { w.Close(); }
        return Task.CompletedTask;
    });
}
