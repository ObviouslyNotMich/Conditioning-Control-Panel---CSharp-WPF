using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Controls.Rows;
using ConditioningControlPanel.Avalonia.Platform;
using ConditioningControlPanel.Avalonia.Views.Controls.AppSettings;
using ConditioningControlPanel.Avalonia.Views.Features;
using ConditioningControlPanel.Emblems;
using ConditioningControlPanel.Services;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>
/// Readable Rows on Settings sections (WPF 051b89a1d8 R5 + 61b459abcc 7.4 Accessibility rows and
/// pink clip note): each section opts into slider tinting, sets its section hue on its cards,
/// upgrades option labels to RowLabel with WPF's emblems and toggle IsOn bindings, upgrades
/// numeric readouts to RowValue with preserved x:Names, sets MinHeight=46 on option rows, and
/// formats PinkFilterFeatureControl.TxtComfortClip under the Opacity label in small Nunito.
/// </summary>
public sealed class SettingsRowsTests
{
    private static void EnsureApp()
    {
        if (Application.Current is null)
            AppBuilder.Configure<global::ConditioningControlPanel.Avalonia.App>()
                .UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                .SetupWithoutStarting();
    }

    private static Color ResColor(Control host, string key) =>
        Assert.IsType<Color>(host.FindResource(key));

    private static IEnumerable<T> Descendants<T>(ILogical root) where T : class =>
        root.GetLogicalDescendants().OfType<T>();

    private static RowLabel LabelForRowWith(ILogical root, string controlName)
    {
        var target = root.GetLogicalDescendants().OfType<Control>().First(c => c.Name == controlName);
        var row = target.GetLogicalAncestors().OfType<Grid>().First();
        Assert.Equal(46, row.MinHeight);
        return Assert.Single(Descendants<RowLabel>(row));
    }

    private static void AssertToggleRow(ILogical root, string checkBoxName, EmblemKind emblem,
        EmblemSubject? subject = null, Color? expectedHue = null, bool bindIsOn = true, bool canStayChecked = true)
    {
        var box = root.GetLogicalDescendants().OfType<CheckBox>().First(c => c.Name == checkBoxName);
        var label = LabelForRowWith(root, checkBoxName);
        Assert.Equal(emblem, label.Emblem);
        if (subject.HasValue) Assert.Equal(subject.Value, label.Subject);
        if (expectedHue.HasValue) Assert.Equal(expectedHue.Value, label.EffectiveHue);

        if (bindIsOn)
        {
            var prev = box.IsChecked;
            box.IsChecked = false;
            Dispatcher.UIThread.RunJobs();
            Assert.False(label.IsOn);   // proves binding overrides RowLabel's default IsOn=true
            if (canStayChecked)
            {
                box.IsChecked = true;
                Dispatcher.UIThread.RunJobs();
                Assert.True(label.IsOn);
            }
            box.IsChecked = prev;
            Dispatcher.UIThread.RunJobs();
        }
        else
        {
            Assert.True(label.IsOn);
        }
    }

    private static void AssertControlRow(ILogical root, string controlName, EmblemKind emblem, Color? expectedHue = null)
    {
        var label = LabelForRowWith(root, controlName);
        Assert.Equal(emblem, label.Emblem);
        if (expectedHue.HasValue) Assert.Equal(expectedHue.Value, label.EffectiveHue);
    }

    private static T ShowInWindow<T>(Func<T> factory, out Window window) where T : Control
    {
        var view = factory();
        window = new Window { Width = 760, Height = 1200, Content = view };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return view;
    }

    [Fact]
    public Task Audio_section_wears_audio_hue_row_labels_and_five_row_values() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        var oldEnum = AudioSettingsBinder.Enumerate;
        AudioSettingsBinder.Enumerate = () => Array.Empty<LibVlcAudio.OutputDevice>();
        var service = new SettingsService();
        CoreSettings.ServiceProvider = () => service;
        Window? w = null;
        try
        {
            var section = ShowInWindow(() => new AudioSettingsSection(), out w);
            var hue = ResColor(section, "SectionHueAudio");
            Assert.True(RowHue.GetTintSliders(section));
            Assert.Equal(hue, RowHue.GetHue(section.FindControl<Border>("AudioSection")!));

            AssertControlRow(section, "SliderMaster", EmblemKind.Loud, hue);
            AssertControlRow(section, "SliderVideoVolume", EmblemKind.Loud, hue);
            AssertToggleRow(section, "ChkAudioDuck", EmblemKind.Loud, expectedHue: hue);
            AssertControlRow(section, "SliderDuck", EmblemKind.Much, hue);
            AssertToggleRow(section, "ChkExcludeBambiCloudDucking", EmblemKind.Keepout, expectedHue: hue);
            AssertControlRow(section, "CmbAudioOutputDevice", EmblemKind.Plug, hue);
            AssertControlRow(section, "SliderAudioSyncLatency", EmblemKind.When, hue);
            AssertControlRow(section, "SliderAudioSyncIntensity", EmblemKind.Much, hue);

            foreach (var name in new[] { "TxtMaster", "TxtVideoVolume", "TxtDuck", "TxtAudioSyncLatency", "TxtAudioSyncIntensity" })
            {
                var rv = section.FindControl<RowValue>(name);
                Assert.NotNull(rv);
                Assert.Equal(hue, rv.EffectiveHue);
            }
        }
        finally
        {
            w?.Close();
            CoreSettings.ServiceProvider = null;
            AudioSettingsBinder.Enumerate = oldEnum;
        }
        return Task.CompletedTask;
    });

    [Fact]
    public Task Performance_section_wears_rows_and_accessibility_pink_comfort_controls() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        var service = new SettingsService();
        CoreSettings.ServiceProvider = () => service;
        Window? w = null;
        try
        {
            var section = ShowInWindow(() => new PerformanceSettingsSection(), out w);
            var hue = ResColor(section, "SectionHuePerformance");
            Assert.True(RowHue.GetTintSliders(section));
            Assert.Equal(hue, RowHue.GetHue(section.FindControl<Border>("PerformanceSectionCard")!));

            AssertToggleRow(section, "ChkPerformanceMode", EmblemKind.Perf, expectedHue: hue);
            AssertToggleRow(section, "ChkAutoPerformance", EmblemKind.Perf, expectedHue: hue);
            AssertToggleRow(section, "ChkUnifiedOverlay", EmblemKind.Layers, expectedHue: hue);
            AssertToggleRow(section, "ChkVideoHwDecode", EmblemKind.Perf, expectedHue: hue);

            AssertToggleRow(section, "ChkGentleVisuals", EmblemKind.Gentle, expectedHue: hue);
            AssertControlRow(section, "CmbGentleFade", EmblemKind.Long, hue);
            AssertControlRow(section, "CmbGentleSpeed", EmblemKind.Fast, hue);

            // 61b459abcc: Accessibility rows
            AssertToggleRow(section, "ChkPinkComfortLimit", EmblemKind.Gentle, expectedHue: hue);
            AssertControlRow(section, "SliderPinkComfortLimit", EmblemKind.Clear, hue);
            var comfortVal = section.FindControl<RowValue>("TxtPinkComfortLimit");
            Assert.NotNull(comfortVal);
            Assert.Equal(hue, comfortVal.EffectiveHue);

            AssertControlRow(section, "CmbMotionLevel", EmblemKind.Motion, hue);
            AssertControlRow(section, "CmbLighterEffects", EmblemKind.Perf, hue);
            AssertControlRow(section, "CmbBackRoomFxIntensity", EmblemKind.Much, hue);

            AssertToggleRow(section, "ChkDndSuppressVideos", EmblemKind.Many, EmblemSubject.Video, hue);
            AssertToggleRow(section, "ChkDndSuppressFlashes", EmblemKind.Many, EmblemSubject.Image, hue);
        }
        finally
        {
            w?.Close();
            CoreSettings.ServiceProvider = null;
        }
        return Task.CompletedTask;
    });

    [Fact]
    public Task Pink_filter_comfort_clip_note_wears_rows_small_nunito_indented_under_opacity() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        var service = new SettingsService();
        CoreSettings.ServiceProvider = () => service;
        Window? w = null;
        try
        {
            var page = ShowInWindow(() => new PinkFilterFeatureControl(), out w);
            var note = page.FindControl<TextBlock>("TxtComfortClip");
            Assert.NotNull(note);
            Assert.Equal(RowFonts.Nunito, note.FontFamily);
            Assert.Equal(FontWeight.Bold, note.FontWeight);
            Assert.Equal(RowFonts.UnitSize, note.FontSize);
            Assert.Equal(new Thickness(44, 0, 0, 4), note.Margin);
        }
        finally
        {
            w?.Close();
            CoreSettings.ServiceProvider = null;
        }
        return Task.CompletedTask;
    });

    [Fact]
    public Task Devices_section_wears_devices_hue_danger_row_and_two_row_values() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        var service = new SettingsService();
        CoreSettings.ServiceProvider = () => service;
        Window? w = null;
        try
        {
            var section = ShowInWindow(() => new DevicesSettingsSection(), out w);
            var hue = ResColor(section, "SectionHueDevices");
            var danger = ResColor(section, "Danger");
            Assert.True(RowHue.GetTintSliders(section));
            Assert.Equal(hue, RowHue.GetHue(section.FindControl<Border>("WebcamCard")!));
            Assert.Equal(hue, RowHue.GetHue(section.FindControl<Border>("MicrophoneCard")!));
            Assert.Equal(hue, RowHue.GetHue(section.FindControl<Border>("SafetyCard")!));

            // Webcam engine bar labels (inside WrapPanel, not 46px OptionRow Grids)
            var bar = section.FindControl<Border>("LabWebcamEngineBar")!;
            var barLabels = Descendants<RowLabel>(bar).ToList();
            Assert.Contains(barLabels, l => l.Emblem == EmblemKind.Eye);
            Assert.Contains(barLabels, l => l.Emblem == EmblemKind.Cam && l.ShownText == "CAM");
            Assert.Contains(barLabels, l => l.Emblem == EmblemKind.Screens && l.ShownText == "MON");

            // ChkWebcamDebugCursor / ChkSpeechWakeWord / ChkSpeechPushToTalk revert to false headless
            // (no active gaze cursor / no Patreon tier); false still proves the IsOn binding overrides default true.
            AssertToggleRow(section, "ChkWebcamDebugCursor", EmblemKind.Eye, expectedHue: hue, canStayChecked: false);
            AssertToggleRow(section, "ChkWebcamDriftCorrection", EmblemKind.Eye, expectedHue: hue);
            Assert.NotNull(section.FindControl<Control>("DriftChip"));
            Assert.NotNull(section.FindControl<TextBlock>("TxtDriftUnavailable"));
            AssertToggleRow(section, "ChkRestrictGazeToCalScreen", EmblemKind.Screens, expectedHue: hue);

            AssertControlRow(section, "CmbMicDevice", EmblemKind.Mic, hue);
            AssertToggleRow(section, "ChkSpeechWakeWord", EmblemKind.Mic, expectedHue: hue, canStayChecked: false);
            AssertControlRow(section, "SliderWakePrecision", EmblemKind.Much, hue);
            AssertControlRow(section, "SliderCmdPrecision", EmblemKind.Much, hue);
            AssertToggleRow(section, "ChkSpeechPushToTalk", EmblemKind.Click, expectedHue: hue, canStayChecked: false);
            AssertToggleRow(section, "ChkHeadphones", EmblemKind.Mic, expectedHue: hue);

            foreach (var name in new[] { "TxtWakeVal", "TxtCmdVal" })
            {
                var rv = section.FindControl<RowValue>(name);
                Assert.NotNull(rv);
                Assert.Equal(hue, rv.EffectiveHue);
            }

            AssertControlRow(section, "BtnPanicKey", EmblemKind.Safe, hue);
            AssertToggleRow(section, "ChkPanicOverridesAll", EmblemKind.Safe, expectedHue: hue);
            AssertControlRow(section, "BtnPauseKey", EmblemKind.Safe, hue);
            AssertToggleRow(section, "ChkNoPanic", EmblemKind.Safe, expectedHue: danger, bindIsOn: false);
            AssertControlRow(section, "BtnChatShortcutDevices", EmblemKind.Click, hue);
            AssertControlRow(section, "BtnCameraShortcutDevices", EmblemKind.Cam, hue);
        }
        finally
        {
            w?.Close();
            CoreSettings.ServiceProvider = null;
        }
        return Task.CompletedTask;
    });

    [Fact]
    public Task General_monitors_notifications_account_data_and_emidesk_wear_readable_rows() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        var service = new SettingsService();
        CoreSettings.ServiceProvider = () => service;
        var windows = new List<Window>();
        try
        {
            // General (General hue + Startup hue)
            var general = ShowInWindow(() => new GeneralSettingsSection(), out var wGen);
            windows.Add(wGen);
            var genHue = ResColor(general, "SectionHueGeneral");
            var startHue = ResColor(general, "SectionHueStartup");
            Assert.True(RowHue.GetTintSliders(general));
            AssertControlRow(general, "CmbLanguageSetting", EmblemKind.Words, genHue);
            AssertToggleRow(general, "ChkShowSessionCountdown", EmblemKind.Long, expectedHue: genHue);
            AssertToggleRow(general, "ChkWinStart", EmblemKind.Power, expectedHue: startHue);
            AssertToggleRow(general, "ChkStartHidden", EmblemKind.Power, expectedHue: startHue);
            AssertToggleRow(general, "ChkAutoRun", EmblemKind.Power, expectedHue: startHue);
            AssertToggleRow(general, "ChkVidLaunch", EmblemKind.Many, EmblemSubject.Video, startHue);
            AssertControlRow(general, "BtnSelectStartupVideo", EmblemKind.Folder, startHue);
            AssertToggleRow(general, "ChkEnableDeeper", EmblemKind.Link, expectedHue: genHue);

            // Monitors (Devices hue)
            var monitors = ShowInWindow(() => new MonitorsSettingsSection(), out var wMon);
            windows.Add(wMon);
            var devHue = ResColor(monitors, "SectionHueDevices");
            Assert.True(RowHue.GetTintSliders(monitors));
            AssertToggleRow(monitors, "ChkFillAllMon", EmblemKind.Screens, expectedHue: devHue);
            AssertToggleRow(monitors, "ChkVideoGpuDecode", EmblemKind.Perf, expectedHue: devHue);
            AssertToggleRow(monitors, "ChkVideoBlurBg", EmblemKind.Colour, expectedHue: devHue);
            AssertToggleRow(monitors, "ChkBrowserVideoEngine", EmblemKind.Perf, expectedHue: devHue);

            // Notifications (Notifications hue)
            var notif = ShowInWindow(() => new NotificationsSettingsSection(), out var wNotif);
            windows.Add(wNotif);
            var notifHue = ResColor(notif, "SectionHueNotifications");
            Assert.True(RowHue.GetTintSliders(notif));
            AssertToggleRow(notif, "ChkIntakeNudge", EmblemKind.Bell, expectedHue: notifHue);
            AssertControlRow(notif, "CmbPerkEffects", EmblemKind.Bell, notifHue);
            AssertToggleRow(notif, "ChkBannerPool", EmblemKind.Words, expectedHue: notifHue);

            // Account (Account hue)
            var account = ShowInWindow(() => new AccountSettingsSection(), out var wAcc);
            windows.Add(wAcc);
            var accHue = ResColor(account, "SectionHueAccount");
            Assert.True(RowHue.GetTintSliders(account));
            foreach (var card in new[] { "AccountTierCard", "AccountTierBadge", "AccountLinkingSection", "CloudSettingsBackupSection", "DataPrivacySection", "SupportDevelopmentCard" })
                Assert.Equal(accHue, RowHue.GetHue(account.FindControl<Border>(card)!));
            AssertToggleRow(account, "ChkFriendsPresence", EmblemKind.Safe, expectedHue: accHue);

            // Data (Data hue)
            var data = ShowInWindow(() => new DataSettingsSection(), out var wData);
            windows.Add(wData);
            var dataHue = ResColor(data, "SectionHueData");
            Assert.True(RowHue.GetTintSliders(data));
            AssertToggleRow(data, "ChkOfflineMode", EmblemKind.Safe, expectedHue: dataHue);
            AssertControlRow(data, "BtnOpenLogsFolder", EmblemKind.Folder, dataHue);
            AssertControlRow(data, "BtnGoToAccountBackup", EmblemKind.Link, dataHue);

            // EmiDesk (#FFFF69B4)
            var emi = ShowInWindow(() => new EmiDeskSettingsSection(), out var wEmi);
            windows.Add(wEmi);
            var emiHue = Color.Parse("#FFFF69B4");
            Assert.True(RowHue.GetTintSliders(emi));
            AssertControlRow(emi, "BtnHotkey", EmblemKind.Click, emiHue);
            AssertToggleRow(emi, "ChkMuteAvatar", EmblemKind.Loud, expectedHue: emiHue);
            AssertControlRow(emi, "CmbSpice", EmblemKind.Much, emiHue);
            AssertToggleRow(emi, "ChkOffers", EmblemKind.Persona, expectedHue: emiHue);
            AssertToggleRow(emi, "ChkGlass", EmblemKind.Persona, expectedHue: emiHue);
            AssertControlRow(emi, "BtnRingReset", EmblemKind.Persona, emiHue);
        }
        finally
        {
            foreach (var w in windows) w.Close();
            CoreSettings.ServiceProvider = null;
        }
        return Task.CompletedTask;
    });
}
