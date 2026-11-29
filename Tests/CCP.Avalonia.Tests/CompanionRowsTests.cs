using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.LogicalTree;
using Avalonia.Media;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Controls.Rows;
using ConditioningControlPanel.Avalonia.Views.Chaos;
using ConditioningControlPanel.Avalonia.Views.Controls.Companion;
using ConditioningControlPanel.Avalonia.Views.Controls.Companion.Pages;
using ConditioningControlPanel.Avalonia.Views.Controls.Companion.Runtime;
using ConditioningControlPanel.Avalonia.Views.Tabs;
using ConditioningControlPanel.Emblems;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>
/// Parity row s20-rows-companion (WPF ca70d314d1 + 16876c9d44): Readable Rows sweep across
/// AwarenessTabView, KeywordTriggersPanel, AiPermissionsGrid, Workshop cells, AwarenessPrivacyView,
/// CompanionPickerCard, PermissionsPage, and Dollhouse (ChaosHubWindow) setup rows.
/// </summary>
public sealed class CompanionRowsTests
{
    private static void EnsureApp()
    {
        if (Application.Current is null)
            global::ConditioningControlPanel.Avalonia.Program.BuildAvaloniaApp()
                .UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                .SetupWithoutStarting();
    }

    [Fact]
    public Task Awareness_tab_and_keyword_panel_rows_wear_emblems_in_tab_amber() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        var prevProvider = CoreSettings.ServiceProvider;
        var settings = new ConditioningControlPanel.Services.SettingsService();
        CoreSettings.ServiceProvider = () => settings;
        try
        {
            settings.Current.ScreenOcrEnabled = true;
            settings.Current.KeywordTriggersEnabled = false;
            settings.Current.KeywordHighlightEnabled = false;

            var page = new AwarenessTabView();

            Assert.True(RowHue.GetTintSliders(page));

            var labels = page.GetLogicalDescendants().OfType<RowLabel>().ToList();
            Assert.True(labels.Count >= 16, $"expected at least 16 RowLabels in AwarenessTabView + KeywordTriggersPanel, got {labels.Count}");

            Assert.Equal(2, labels.Count(l => l.Text is "Cooldown between effects" or "Same-word cooldown"));
            var ocrLabel = Assert.Single(labels, l => l.Text == "Screen OCR");
            var kbLabel = Assert.Single(labels, l => l.Text == "Keyboard");
            Assert.Equal(EmblemKind.Eye, ocrLabel.Emblem);
            Assert.Equal(EmblemKind.Words, kbLabel.Emblem);
            Assert.True(ocrLabel.IsOn);
            Assert.False(kbLabel.IsOn);

            var highlight = page.FindControl<CheckBox>("ChkAwarenessHighlight")!;
            var highlightLabel = Assert.Single(labels, l => l.Text == "Highlight matched words on screen");
            Assert.Equal(EmblemKind.Glow, highlightLabel.Emblem);
            Assert.False(highlightLabel.IsOn);
            highlight.IsChecked = true;
            Assert.True(highlightLabel.IsOn);
            highlight.IsChecked = false;
            Assert.False(highlightLabel.IsOn);

            Assert.Equal(2, labels.Count(l => l.Emblem == EmblemKind.Keepout));
            Assert.Contains(labels, l => l.Text == "Loop protection" && l.Emblem == EmblemKind.Loop);
            Assert.Contains(labels, l => l.Text == "Visible in screen capture / streams" && l.Emblem == EmblemKind.Cam);
            Assert.Contains(labels, l => l.Text == "Where she may notice" && l.Emblem == EmblemKind.Where);

            var globalCd = page.FindControl<RowValue>("TxtAwarenessGlobalCooldown")!;
            var sameWordCd = page.FindControl<RowValue>("TxtAwarenessSameWordCooldown")!;
            Assert.False(string.IsNullOrEmpty(globalCd.Text));
            Assert.False(string.IsNullOrEmpty(sameWordCd.Text));

            var loopLabel = Assert.Single(labels, l => l.Text == "Loop protection");
            Assert.Equal(Color.FromRgb(0xFF, 0xB8, 0x4E), RowHue.GetHue(loopLabel));
            Assert.Equal(46, Assert.IsType<Grid>(loopLabel.Parent).MinHeight);

            var keywordLabels = page.FindControl<KeywordTriggersPanel>("KeywordPanel")!
                .GetLogicalDescendants().OfType<RowLabel>().ToList();
            Assert.Equal(6, keywordLabels.Count);
            Assert.Contains(keywordLabels, l => l.Emblem == EmblemKind.Long);
            Assert.Contains(keywordLabels, l => l.Emblem == EmblemKind.Much);
            Assert.Contains(keywordLabels, l => l.Emblem == EmblemKind.Often);
            Assert.Contains(keywordLabels, l => l.Emblem == EmblemKind.Safe);
            Assert.Contains(keywordLabels, l => l.Emblem == EmblemKind.Random);
        }
        finally
        {
            CoreSettings.ServiceProvider = prevProvider;
        }
        return Task.CompletedTask;
    });

    [Fact]
    public Task Permissions_card_checklist_and_memory_wear_emblems_in_companion_purple() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        var grid = new AiPermissionsGrid();

        Assert.True(RowHue.GetTintSliders(grid));

        var chkFlash = grid.FindControl<CheckBox>("ChkAllowFlash")!;
        var chkVideo = grid.FindControl<CheckBox>("ChkAllowVideo")!;
        chkVideo.IsChecked = true;
        chkFlash.IsChecked = false;

        var labels = grid.GetLogicalDescendants().OfType<RowLabel>().ToList();
        Assert.True(labels.Count >= 12, $"expected at least 12 RowLabels in AiPermissionsGrid, got {labels.Count}");
        Assert.Contains(labels, l => l.Emblem == EmblemKind.Many && l.Subject == EmblemSubject.Image && !l.IsOn);
        Assert.Contains(labels, l => l.Emblem == EmblemKind.Many && l.Subject == EmblemSubject.Video && l.IsOn);
        Assert.Contains(labels, l => l.Emblem == EmblemKind.Most);
        Assert.Contains(labels, l => l.Emblem == EmblemKind.Bell);
        Assert.Contains(labels, l => l.Emblem == EmblemKind.Stay);

        Assert.Equal("Flash", chkFlash.Tag);
        var flashLabel = Assert.IsType<RowLabel>(chkFlash.Content);
        Assert.Equal(Color.FromRgb(0xB4, 0x78, 0xFF), RowHue.GetHue(flashLabel));

        var hapticValue = grid.FindControl<RowValue>("TxtMaxHapticIntensity")!;
        Assert.False(string.IsNullOrEmpty(hapticValue.Text));
        return Task.CompletedTask;
    });

    [Fact]
    public Task Workshop_cells_wear_emblems_and_row_values() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();

        var behavior = new WorkshopBehaviorCell();
        Assert.True(RowHue.GetTintSliders(behavior));
        var behaviorLabels = behavior.GetLogicalDescendants().OfType<RowLabel>().ToList();
        Assert.Equal(7, behaviorLabels.Count);
        // "Speak idle lines when the engine is off" keeps its small cell label, matching WPF.
        Assert.Single(behaviorLabels, l => l.Emblem == EmblemKind.Mic);
        Assert.NotNull(behavior.FindControl<RowValue>("TxtIdleIntervalCompanion"));
        Assert.NotNull(behavior.FindControl<RowValue>("TxtBubbleDurationCompanion"));
        Assert.NotNull(behavior.FindControl<RowValue>("TxtVoiceLevelCompanion"));

        var awareness = new WorkshopAwarenessCell();
        Assert.True(RowHue.GetTintSliders(awareness));
        var awarenessLabels = awareness.GetLogicalDescendants().OfType<RowLabel>().ToList();
        Assert.Equal(3, awarenessLabels.Count);
        Assert.Contains(awarenessLabels, l => l.Emblem == EmblemKind.Much);
        Assert.Equal(2, awarenessLabels.Count(l => l.Emblem == EmblemKind.Often));
        Assert.NotNull(awareness.FindControl<RowValue>("TxtAwarenessCooldown"));
        Assert.NotNull(awareness.FindControl<RowValue>("TxtAwarenessCooldownMax"));

        var triggers = new WorkshopTriggersCell();
        Assert.True(RowHue.GetTintSliders(triggers));
        var triggerLabels = triggers.GetLogicalDescendants().OfType<RowLabel>().ToList();
        Assert.Equal(2, triggerLabels.Count);
        var triggerModeLabel = Assert.Single(triggerLabels, l => l.Emblem == EmblemKind.Words);
        var chkTrigger = triggers.FindControl<CheckBox>("ChkTriggerModeCompanion")!;
        chkTrigger.IsChecked = true;
        Assert.True(triggerModeLabel.IsOn);
        chkTrigger.IsChecked = false;
        Assert.False(triggerModeLabel.IsOn);
        Assert.NotNull(triggers.FindControl<RowValue>("TxtTriggerIntervalCompanion"));
        return Task.CompletedTask;
    });

    [Fact]
    public Task Privacy_card_picker_and_permissions_page_labels_wear_emblems() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();

        var privacy = new AwarenessPrivacyView();
        var privacyLabels = privacy.GetLogicalDescendants().OfType<RowLabel>().ToList();
        Assert.Equal(2, privacyLabels.Count);
        Assert.Contains(privacyLabels, l => l.Emblem == EmblemKind.Safe);
        Assert.Contains(privacyLabels, l => l.Emblem == EmblemKind.Long);

        var picker = new CompanionPickerCard();
        var pickerLabels = picker.GetLogicalDescendants().OfType<RowLabel>().ToList();
        Assert.Equal(2, pickerLabels.Count);
        Assert.Contains(pickerLabels, l => l.Emblem == EmblemKind.Colour);
        Assert.Contains(pickerLabels, l => l.Emblem == EmblemKind.Persona);

        var permsPage = new PermissionsPage();
        var chkAsks = permsPage.FindControl<CheckBox>("ChkAsks")!;
        var asksLabel = Assert.IsType<RowLabel>(chkAsks.Content);
        Assert.Equal(EmblemKind.Bell, asksLabel.Emblem);
        chkAsks.IsChecked = true;
        Assert.True(asksLabel.IsOn);
        chkAsks.IsChecked = false;
        Assert.False(asksLabel.IsOn);
        return Task.CompletedTask;
    });

    [Fact]
    public Task Dollhouse_setup_rows_wear_emblems_in_dollhouse_pink() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        ChaosHubWindow? hub = null;
        try
        {
            hub = new ChaosHubWindow();
            var setupBody = hub.FindControl<StackPanel>("SetupBody")!;
            Assert.Equal(Color.FromRgb(0xE8, 0x43, 0x93), RowHue.GetHue(setupBody));

            var labels = setupBody.GetLogicalDescendants().OfType<RowLabel>().ToList();
            Assert.True(labels.Count >= 20, $"expected at least 20 RowLabels in Dollhouse setup, got {labels.Count}");
            Assert.All(labels, l => Assert.True(l.Emblem.HasValue, $"RowLabel '{l.Text}' has no Emblem"));

            foreach (var name in new[]
            {
                "ChkShake", "ChkFlashes", "ChkSkiaFx", "ChkPinTop", "ChkSharedHost", "ChkAnnouncer",
                "ChkNarrative", "ChkBackdrop", "ChkTunnel", "ChkDarters", "ChkBoonDraft", "ChkCurses"
            })
            {
                var chk = hub.FindControl<CheckBox>(name)!;
                var rowLabel = Assert.IsType<RowLabel>(chk.Content);
                chk.IsChecked = true;
                Assert.True(rowLabel.IsOn, $"{name} RowLabel.IsOn should be true when checked");
                chk.IsChecked = false;
                Assert.False(rowLabel.IsOn, $"{name} RowLabel.IsOn should be false when unchecked");
            }
        }
        finally
        {
            hub?.Close();
        }
        return Task.CompletedTask;
    });
}
