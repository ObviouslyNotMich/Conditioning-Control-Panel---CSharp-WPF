using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel.Avalonia.Controls.Rows;
using ConditioningControlPanel.Avalonia.Views.Features;
using ConditioningControlPanel.Emblems;
using ConditioningControlPanel.Localization;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>
/// Readable Rows parts B on Avalonia (WPF 01e0db3b04, 63c028362a, 5c44e69cb3, cc6f0aa976,
/// 8c038583a8, 90d988a3b1, f1a7638472): RowFraction (normal + Inverse), DoorLabel, RowComboFit
/// (auto-widening, caps, cache, trimming + tooltip), SessionLock tooltip handoff, and
/// SettingsCardTitle / RowComboBoxStyle theme resolution and non-blank rendering.
/// </summary>
public sealed class RowPartsBTests
{
    private const string LockReason = "Locked by active session";
    private const double Wide = 600;
    private const double Narrow = 200;
    private static readonly Color Green = Color.FromArgb(0xFF, 0x5C, 0xE0, 0xA5);

    private static void EnsureApp()
    {
        if (Application.Current is null)
            AppBuilder.Configure<global::ConditioningControlPanel.Avalonia.App>()
                .UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                .SetupWithoutStarting();
    }

    private static Window Show(Control content, double width = 600, double height = 300)
    {
        var w = new Window { Width = width, Height = height, Content = content };
        w.Show();
        Dispatcher.UIThread.RunJobs();
        return w;
    }

    private static void LayoutAndRefresh(Window w, Grid row, ComboBox c, double width)
    {
        w.Width = width;
        row.Width = width;
        w.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
        RowComboFit.Refresh(c);
        w.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
        RowComboFit.Refresh(c);
    }

    private static ControlTheme ThemeOf(string key)
    {
        Assert.True(Application.Current!.TryFindResource(key, out var res), $"missing theme resource '{key}'");
        return Assert.IsType<ControlTheme>(res);
    }

    private static (Window w, Grid row, ComboBox box, string authored) BuildLockedRowCombo(double width)
    {
        LocalizationManager.Instance.SetLanguage("en");
        var c = new ComboBox { Theme = ThemeOf("RowComboBoxStyle"), Width = 150 };
        c.Bind(ToolTip.TipProperty,
            new Binding("[tooltip_devices_cam_pick]") { Source = LocalizationManager.Instance, Mode = BindingMode.OneWay });
        string authored = Assert.IsType<string>(ToolTip.GetTip(c));
        c.Items.Add(new ComboBoxItem { Content = "Default (follow multi-monitor)" });
        var row = new Grid { Width = width };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(c, 1);
        row.Children.Add(c);
        c.SelectedIndex = 0;
        var w = Show(row, width);
        LayoutAndRefresh(w, row, c, width);
        return (w, row, c, authored);
    }

    private static void AssertAuthoredTip(ComboBox c, string authored)
    {
        Assert.Equal(authored, ToolTip.GetTip(c));
        Assert.NotNull(BindingOperations.GetBindingExpressionBase(c, ToolTip.TipProperty));
    }

    [Fact]
    public void RowFraction_normal_and_inverse_clamp_and_guard_invalid_values()
    {
        var ci = CultureInfo.InvariantCulture;

        // Normal: v / max clamped to 0..1
        Assert.Equal(0.25, (double)RowFraction.Instance.Convert(new object?[] { 25.0, 100.0 }, typeof(double), null, ci)!, 6);
        Assert.Equal(0.0, (double)RowFraction.Instance.Convert(new object?[] { -10.0, 100.0 }, typeof(double), null, ci)!, 6);
        Assert.Equal(1.0, (double)RowFraction.Instance.Convert(new object?[] { 150.0, 100.0 }, typeof(double), null, ci)!, 6);
        Assert.Equal(0.0, (double)RowFraction.Instance.Convert(new object?[] { 50.0, 0.0 }, typeof(double), null, ci)!, 6);
        Assert.Equal(0.0, (double)RowFraction.Instance.Convert(new object?[] { AvaloniaProperty.UnsetValue, 100.0 }, typeof(double), null, ci)!, 6);
        Assert.Equal(0.0, (double)RowFraction.Instance.Convert(new object?[] { "bad", 100.0 }, typeof(double), null, ci)!, 6);
        Assert.Equal(0.0, (double)RowFraction.Instance.Convert(new object?[] { double.NaN, 100.0 }, typeof(double), null, ci)!, 6);
        Assert.Equal(0.0, (double)RowFraction.Instance.Convert(new object?[] { 10.0 }, typeof(double), null, ci)!, 6);

        // Inverse: 1 - (v - min) / (max - min)
        Assert.True(RowFraction.Inverse.IsInverse);
        Assert.False(RowFraction.Instance.IsInverse);
        Assert.Equal(1.0, (double)RowFraction.Inverse.Convert(new object?[] { 10.0, 60.0, 10.0 }, typeof(double), null, ci)!, 6);
        Assert.Equal(0.0, (double)RowFraction.Inverse.Convert(new object?[] { 60.0, 60.0, 10.0 }, typeof(double), null, ci)!, 6);
        Assert.Equal(0.5, (double)RowFraction.Inverse.Convert(new object?[] { 35.0, 60.0, 10.0 }, typeof(double), null, ci)!, 6);
        Assert.Equal(0.75, (double)RowFraction.Inverse.Convert(new object?[] { 25.0, 100.0 }, typeof(double), null, ci)!, 6);
        Assert.Equal(1.0, (double)RowFraction.Inverse.Convert(new object?[] { 0.0, 60.0, 10.0 }, typeof(double), null, ci)!, 6);
        Assert.Equal(0.0, (double)RowFraction.Inverse.Convert(new object?[] { 99.0, 60.0, 10.0 }, typeof(double), null, ci)!, 6);
        Assert.Equal(0.0, (double)RowFraction.Inverse.Convert(new object?[] { 10.0, 10.0, 10.0 }, typeof(double), null, ci)!, 6);
        Assert.Equal(0.0, (double)RowFraction.Inverse.Convert(new object?[] { AvaloniaProperty.UnsetValue, 60.0, 10.0 }, typeof(double), null, ci)!, 6);
    }

    [Fact]
    public Task DoorLabel_wears_row_label_look_and_resolves_hue_chain() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        var keyed = new DoorLabel { HueKey = "SectionHueStudioBrush", Text = "Flash Images" };
        var inherited = new DoorLabel { Text = "Inherited" };
        var fallback = new DoorLabel { Text = "Fallback" };
        var greenHost = new StackPanel { Children = { inherited } };
        RowHue.SetHue(greenHost, Green);
        var root = new StackPanel { Children = { keyed, greenHost, fallback } };
        var w = Show(root);
        try
        {
            Assert.Equal(RowFonts.DoorSize, keyed.FontSize);
            Assert.Equal(16, RowFonts.DoorSize);
            Assert.Equal(FontWeight.Bold, keyed.FontWeight);
            Assert.Contains("Nunito", keyed.FontFamily.Name, StringComparison.Ordinal);
            Assert.Equal(TextWrapping.Wrap, keyed.TextWrapping);
            Assert.Equal(TextTrimming.None, keyed.TextTrimming);
            Assert.Equal(VerticalAlignment.Center, keyed.VerticalAlignment);

            var studioHue = Assert.IsAssignableFrom<ISolidColorBrush>(RowHue.FindBrush(keyed, "SectionHueStudioBrush")).Color;
            var light = Assert.IsAssignableFrom<ISolidColorBrush>(RowHue.FindBrush(keyed, "TextLightBrush")).Color;
            var pink = Assert.IsAssignableFrom<ISolidColorBrush>(RowHue.FindBrush(fallback, "PinkBrush")).Color;

            Assert.Equal(studioHue, keyed.EffectiveHue);
            Assert.Equal(RowHue.ToColor(EmblemPalette.LabelTint(RowHue.ToArgb(light), RowHue.ToArgb(studioHue))),
                Assert.IsAssignableFrom<ISolidColorBrush>(keyed.Foreground).Color);

            Assert.Equal(Green, inherited.EffectiveHue);
            Assert.Equal(RowHue.ToColor(EmblemPalette.LabelTint(RowHue.ToArgb(light), RowHue.ToArgb(Green))),
                Assert.IsAssignableFrom<ISolidColorBrush>(inherited.Foreground).Color);

            Assert.Equal(pink, fallback.EffectiveHue);

            // Clearing HueKey falls back to PinkBrush cleanly.
            keyed.HueKey = null;
            Assert.Equal(pink, keyed.EffectiveHue);
        }
        finally { w.Close(); }
        return Task.CompletedTask;
    });

    [Fact]
    public Task RowComboFit_widens_respects_caps_and_trims_when_cut() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        var c = new ComboBox { Theme = ThemeOf("RowComboBoxStyle"), Width = 120 };
        ToolTip.SetTip(c, "authored tip");
        c.Items.Add(new ComboBoxItem { Content = "Short" });
        c.Items.Add(new ComboBoxItem { Content = "Default (follow multi-monitor)" });
        var label = new RowLabel { Text = "Display target" };
        var row = new Grid { Width = 700 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(label, 0);
        Grid.SetColumn(c, 1);
        row.Children.Add(label);
        row.Children.Add(c);
        c.SelectedIndex = 1;
        var w = Show(row, 700);
        try
        {
            LayoutAndRefresh(w, row, c, 700);
            Assert.True(RowComboFit.GetFit(c));
            Assert.True(c.MinWidth > 180, $"expected combo to widen past 180, got {c.MinWidth:0.0}");
            Assert.True(c.MinWidth <= RowComboFit.HardCap, $"exceeded HardCap: {c.MinWidth:0.0}");
            Assert.False(RowComboFit.SelectionCut(c));
            Assert.Equal("authored tip", ToolTip.GetTip(c));
            var vt = RowComboFit.ValueText(c);
            Assert.NotNull(vt);
            Assert.Equal(TextTrimming.CharacterEllipsis, vt!.TextTrimming);

            // Narrow row caps at RowShare (0.6) and activates full-value tooltip above authored tip.
            LayoutAndRefresh(w, row, c, Narrow);
            Assert.True(c.MinWidth <= Narrow * RowComboFit.RowShare + 1.0,
                $"expected MinWidth <= {Narrow * RowComboFit.RowShare:0}, got {c.MinWidth:0.0}");
            Assert.True(RowComboFit.SelectionCut(c));
            var tip = Assert.IsType<StackPanel>(ToolTip.GetTip(c));
            var lines = tip.Children.OfType<TextBlock>().Select(t => t.Text).ToList();
            Assert.Equal("Default (follow multi-monitor)", lines[0]);
            Assert.Contains("authored tip", lines);

            // Wide again restores authored tip verbatim.
            LayoutAndRefresh(w, row, c, 700);
            Assert.False(RowComboFit.SelectionCut(c));
            Assert.Equal("authored tip", ToolTip.GetTip(c));

            // HardCap limits an extraordinarily long item even on a very wide row.
            c.Items.Add(new ComboBoxItem { Content = new string('W', 120) });
            LayoutAndRefresh(w, row, c, 1200);
            Assert.True(c.MinWidth <= RowComboFit.HardCap + 0.5, $"expected HardCap <= 360, got {c.MinWidth:0.0}");
        }
        finally { w.Close(); }
        return Task.CompletedTask;
    });

    [Fact]
    public Task RowComboFit_caches_long_lists_and_remeasures_short_lists() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        (Window w, Grid row, ComboBox box) BuildList(int count)
        {
            var c = new ComboBox { Theme = ThemeOf("RowComboBoxStyle"), Width = 120 };
            for (int i = 0; i < count; i++) c.Items.Add(new ComboBoxItem { Content = $"Font {i}" });
            var row = new Grid { Width = 800 };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid.SetColumn(c, 1);
            row.Children.Add(c);
            c.SelectedIndex = 0;
            var w = Show(row, 800);
            LayoutAndRefresh(w, row, c, 800);
            return (w, row, c);
        }

        // Long list (>= 40): caches widest item until collection changes.
        var (wLong, rowLong, cLong) = BuildList(RowComboFit.CacheFromItems + 20);
        try
        {
            double before = cLong.MinWidth;
            ((ComboBoxItem)cLong.Items[3]!).Content = "A much longer family name, Condensed";
            LayoutAndRefresh(wLong, rowLong, cLong, 800);
            Assert.Equal(before, cLong.MinWidth, 1);

            cLong.Items.Add(new ComboBoxItem { Content = "Font x" });
            LayoutAndRefresh(wLong, rowLong, cLong, 800);
            Assert.True(cLong.MinWidth > before + 20, $"expected cache invalidation, kept {cLong.MinWidth:0} (was {before:0})");
        }
        finally { wLong.Close(); }

        // Short list (< 40): re-measures every pass so in-place relabels resize immediately.
        var (wShort, rowShort, cShort) = BuildList(5);
        try
        {
            double before = cShort.MinWidth;
            ((ComboBoxItem)cShort.Items[3]!).Content = "A much longer family name, Condensed";
            LayoutAndRefresh(wShort, rowShort, cShort, 800);
            Assert.True(cShort.MinWidth > before + 20, $"short list did not re-measure: {cShort.MinWidth:0} (was {before:0})");
        }
        finally { wShort.Close(); }
        return Task.CompletedTask;
    });

    [Fact]
    public Task SessionLock_and_RowComboFit_handoff_preserves_authored_tip_and_never_sticks() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();

        // 1. Lock first, trimmed later -> lock reason stays tip, never leaks into authored tip after unlock.
        var (w1, row1, c1, authored1) = BuildLockedRowCombo(Wide);
        try
        {
            Assert.False(RowComboFit.SelectionCut(c1));
            AssertAuthoredTip(c1, authored1);

            SessionLock.ApplyLockToolTip(c1, true, LockReason);
            Assert.True(SessionLock.HoldsToolTip(c1));
            Assert.True(ToolTip.GetShowOnDisabled(c1));
            LayoutAndRefresh(w1, row1, c1, Narrow);
            Assert.True(RowComboFit.SelectionCut(c1));
            Assert.Equal(LockReason, ToolTip.GetTip(c1));

            LayoutAndRefresh(w1, row1, c1, Wide);
            Assert.Equal(LockReason, ToolTip.GetTip(c1));
            SessionLock.ApplyLockToolTip(c1, false, null);
            Assert.False(SessionLock.HoldsToolTip(c1));
            Assert.False(c1.IsSet(ToolTip.ShowOnDisabledProperty));
            AssertAuthoredTip(c1, authored1);

            LayoutAndRefresh(w1, row1, c1, Narrow);
            var tip = Assert.IsType<StackPanel>(ToolTip.GetTip(c1));
            var lines = tip.Children.OfType<TextBlock>().Select(t => t.Text).ToList();
            Assert.Contains(authored1, lines);
            Assert.DoesNotContain(LockReason, lines);
            LayoutAndRefresh(w1, row1, c1, Wide);
            AssertAuthoredTip(c1, authored1);
        }
        finally { w1.Close(); }

        // 2. Unlock while trimmed -> full-value tip returns over authored tip, never lock reason.
        var (w2, row2, c2, authored2) = BuildLockedRowCombo(Wide);
        try
        {
            SessionLock.ApplyLockToolTip(c2, true, LockReason);
            LayoutAndRefresh(w2, row2, c2, Narrow);
            SessionLock.ApplyLockToolTip(c2, false, null);
            var tip = Assert.IsType<StackPanel>(ToolTip.GetTip(c2));
            var lines = tip.Children.OfType<TextBlock>().Select(t => t.Text).ToList();
            Assert.Equal("Default (follow multi-monitor)", lines[0]);
            Assert.Contains(authored2, lines);
            Assert.DoesNotContain(LockReason, lines);

            LayoutAndRefresh(w2, row2, c2, Wide);
            AssertAuthoredTip(c2, authored2);
        }
        finally { w2.Close(); }

        // 3. Trimmed first, fits during session -> unlock gives authored tip, never stale value tip.
        var (w3, row3, c3, authored3) = BuildLockedRowCombo(Narrow);
        try
        {
            Assert.True(RowComboFit.SelectionCut(c3));
            Assert.IsType<StackPanel>(ToolTip.GetTip(c3));

            SessionLock.ApplyLockToolTip(c3, true, LockReason);
            SessionLock.ApplyLockToolTip(c3, true, LockReason); // idempotent
            Assert.Equal(LockReason, ToolTip.GetTip(c3));
            LayoutAndRefresh(w3, row3, c3, Wide);
            Assert.False(RowComboFit.SelectionCut(c3));
            Assert.Equal(LockReason, ToolTip.GetTip(c3));

            SessionLock.ApplyLockToolTip(c3, false, null);
            AssertAuthoredTip(c3, authored3);
        }
        finally { w3.Close(); }

        // 4. Unset tooltip stays unset after lock/unlock, and unlocked no-op never wipes authored tip.
        var plain = new Button();
        SessionLock.ApplyLockToolTip(plain, false, null);
        Assert.False(plain.IsSet(ToolTip.TipProperty));
        SessionLock.ApplyLockToolTip(plain, true, LockReason);
        Assert.Equal(LockReason, ToolTip.GetTip(plain));
        SessionLock.ApplyLockToolTip(plain, false, null);
        Assert.Null(ToolTip.GetTip(plain));
        Assert.False(plain.IsSet(ToolTip.TipProperty));

        return Task.CompletedTask;
    });

    [Fact]
    public Task Theme_styles_SettingsCardTitle_and_RowComboBoxStyle_resolve_and_render_non_blank() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        EnsureApp();
        var title = new TextBlock { Theme = ThemeOf("SettingsCardTitle"), Text = "Audio & Devices" };
        var combo = new ComboBox { Theme = ThemeOf("RowComboBoxStyle"), Width = 180 };
        combo.Items.Add(new ComboBoxItem { Content = "Default" });
        combo.SelectedIndex = 0;

        var host = new StackPanel { Spacing = 8, Children = { title, combo } };
        var w = Show(host, 300, 120);
        try
        {
            Assert.Equal(22, title.FontSize);
            Assert.Equal(FontWeight.SemiBold, title.FontWeight);
            Assert.Equal(TextWrapping.Wrap, title.TextWrapping);
            Assert.Contains("Fredoka", title.FontFamily.Name, StringComparison.Ordinal);

            Assert.Equal(14, combo.FontSize);
            Assert.Equal(FontWeight.Bold, combo.FontWeight);
            Assert.Equal(28, combo.MinHeight);
            Assert.True(RowComboFit.GetFit(combo));
            Assert.NotNull(combo.Template);

            Assert.True(NonTransparentPixels(title, 220, 40) > 40, "SettingsCardTitle rendered blank");
            Assert.True(NonTransparentPixels(combo, 180, 32) > 200, "RowComboBoxStyle rendered blank");
        }
        finally { w.Close(); }
        return Task.CompletedTask;
    });

    private static int NonTransparentPixels(Control c, int width, int height)
    {
        var size = new PixelSize(width, height);
        using var bmp = new RenderTargetBitmap(size);
        bmp.Render(c);
        var px = new byte[width * height * 4];
        var buffer = System.Runtime.InteropServices.Marshal.AllocHGlobal(px.Length);
        try
        {
            bmp.CopyPixels(new PixelRect(size), buffer, px.Length, width * 4);
            System.Runtime.InteropServices.Marshal.Copy(buffer, px, 0, px.Length);
        }
        finally { System.Runtime.InteropServices.Marshal.FreeHGlobal(buffer); }
        int count = 0;
        for (int i = 3; i < px.Length; i += 4)
            if (px[i] > 0) count++;
        return count;
    }
}
