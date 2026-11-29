using System;
using System.Linq;
using System.Reflection;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.LogicalTree;
using Avalonia.Input;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Controls.Super;
using ConditioningControlPanel.Avalonia.Views.Controls.Studio;
using ConditioningControlPanel.Avalonia.Views.Features;
using ConditioningControlPanel.Avalonia.Views.Windows;
using ConditioningControlPanel.Localization;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.Super;
using ConditioningControlPanel.SuperCore;
using Xunit;

namespace CCP.Avalonia.Tests;

public class SuperRowsTests
{
    [Fact]
    public void FrothRowsFollowSwitchAndWriteClampedSettings() => AvaloniaTestDispatcher.Run(() =>
    {
        ShellTestPlatform.Ensure();
        var oldLanguage = LocalizationManager.Instance.CurrentLanguage;
        LocalizationManager.Instance.SetLanguage("en");
        var oldService = CoreSettings.ServiceProvider;
        var oldPremium = CoreEntitlement.HasPremiumProvider;
        var oldTrying = SuperAccess.TryingProvider;
        var service = new SettingsService();
        Window? window = null;
        try
        {
            CoreSettings.ServiceProvider = () => service;
            CoreEntitlement.HasPremiumProvider = () => true;
            SuperAccess.TryingProvider = () => null;
            var page = new BubblePopFeatureControl();
            window = new Window { Content = page, Width = 800, Height = 800 };
            window.Show(); Dispatcher.UIThread.RunJobs();
            var box = Assert.Single(page.GetLogicalDescendants().OfType<SuperBox>());
            var rows = Assert.IsType<SuperOptionRows>(box.Body);
            SuperAccess.Set(SuperEffect.InnerBloom, false);
            Assert.False(rows.IsVisible);
            Assert.Equal(0.45, rows.Opacity);
            Assert.False(rows.IsHitTestVisible);
            Assert.Equal(KeyboardNavigationMode.None, KeyboardNavigation.GetTabNavigation(rows));
            SuperAccess.Set(SuperEffect.InnerBloom, true);
            Assert.True(rows.IsVisible);
            Assert.Equal(1, rows.Opacity);
            Assert.True(rows.IsHitTestVisible);
            Assert.Equal(KeyboardNavigationMode.Continue, KeyboardNavigation.GetTabNavigation(rows));
            var sliders = rows.GetLogicalDescendants().OfType<Slider>().ToArray();
            Assert.Equal(3, sliders.Length);
            Assert.True(sliders[0].Focus());
            Assert.Equal(4.5, sliders[0].Value);
            window.KeyPress(Key.Right, RawInputModifiers.None, PhysicalKey.ArrowRight, "");
            Assert.Equal(5.0, sliders[0].Value);
            Assert.Equal(5.0, service.Current.FrothMaxSize);
            window.KeyPress(Key.PageUp, RawInputModifiers.None, PhysicalKey.PageUp, "");
            Assert.Equal(5.5, sliders[0].Value);
            window.KeyPress(Key.Left, RawInputModifiers.None, PhysicalKey.ArrowLeft, "");
            Assert.Equal(5.0, sliders[0].Value);
            window.KeyPress(Key.PageDown, RawInputModifiers.None, PhysicalKey.PageDown, "");
            Assert.Equal(4.5, sliders[0].Value);
            Assert.Equal(4.5, service.Current.FrothMaxSize);
            sliders[0].Value = 5.7;
            sliders[1].Value = 0;
            sliders[2].Value = 0;
            Assert.Equal(5.5, service.Current.FrothMaxSize);
            Assert.Equal(0, service.Current.FrothPopReach);
            Assert.Equal(0, service.Current.FrothCursorPush);
            Assert.Equal(2, rows.GetLogicalDescendants().OfType<TextBlock>().Count(t => t.Text == Loc.Get("super_opt_off")));
            sliders[1].Value = 137;
            Assert.Equal(140, service.Current.FrothPopReach);
        }
        finally
        {
            window?.Close(); CoreSettings.ServiceProvider = oldService;
            CoreEntitlement.HasPremiumProvider = oldPremium; SuperAccess.TryingProvider = oldTrying;
            service.SealForReset();
            LocalizationManager.Instance.SetLanguage(oldLanguage);
        }
    });

    [Fact]
    public void PanicReturnsFrothRowsToLockedState() => AvaloniaTestDispatcher.Run(() =>
    {
        ShellTestPlatform.Ensure();
        var oldService = CoreSettings.ServiceProvider;
        var oldPremium = CoreEntitlement.HasPremiumProvider;
        var oldTrying = SuperAccess.TryingProvider;
        var oldEnded = SuperPreview.EndedByPanic;
        var service = new SettingsService();
        Window? window = null;
        try
        {
            CoreSettings.ServiceProvider = () => service;
            CoreEntitlement.HasPremiumProvider = () => false;
            SuperAccess.TryingProvider = () => SuperPreview.Trying;
            var page = new BubblePopFeatureControl();
            window = new Window { Content = page, Width = 800, Height = 800 };
            window.Show(); Dispatcher.UIThread.RunJobs();
            var rows = Assert.IsType<SuperOptionRows>(Assert.Single(page.GetLogicalDescendants().OfType<SuperBox>()).Body);
            Assert.True(rows.IsVisible);
            Assert.Equal(0.45, rows.Opacity);
            Assert.False(rows.IsHitTestVisible);
            Assert.Equal(KeyboardNavigationMode.None, KeyboardNavigation.GetTabNavigation(rows));
            typeof(SuperPreview).GetField("_trying", BindingFlags.Static | BindingFlags.NonPublic)!.SetValue(null, SuperEffect.InnerBloom);
            typeof(SuperPreview).GetField("_startedTick", BindingFlags.Static | BindingFlags.NonPublic)!.SetValue(null, Environment.TickCount64);
            SuperAccess.RaiseChanged(SuperEffect.InnerBloom);
            Assert.True(rows.IsVisible);
            Assert.Equal(1, rows.Opacity);
            Assert.True(rows.IsHitTestVisible);
            Assert.Equal(KeyboardNavigationMode.Continue, KeyboardNavigation.GetTabNavigation(rows));
            PanicSurfaces.All.Single(s => s.Id == "super-preview").Stop(null);
            Assert.True(rows.IsVisible);
            Assert.Equal(0.45, rows.Opacity);
            Assert.False(rows.IsHitTestVisible);
            Assert.Equal(KeyboardNavigationMode.None, KeyboardNavigation.GetTabNavigation(rows));
            Assert.True(SuperPreview.EndedByPanic);
        }
        finally
        {
            SuperPreview.End(false);
            typeof(SuperPreview).GetProperty(nameof(SuperPreview.EndedByPanic))!.SetValue(null, oldEnded);
            window?.Close(); CoreSettings.ServiceProvider = oldService;
            CoreEntitlement.HasPremiumProvider = oldPremium; SuperAccess.TryingProvider = oldTrying;
            service.SealForReset();
        }
    });

    [Fact]
    public void FrothRowsRelocalizeAndStopListeningWhenDetached() => AvaloniaTestDispatcher.Run(() =>
    {
        ShellTestPlatform.Ensure();
        var loc = LocalizationManager.Instance;
        var oldLanguage = loc.CurrentLanguage;
        var oldService = CoreSettings.ServiceProvider;
        var service = new SettingsService();
        Window? window = null;
        try
        {
            CoreSettings.ServiceProvider = () => service;
            service.Current.FrothPopReach = 0;
            service.Current.FrothCursorPush = 0;
            loc.SetLanguage("en");
            var page = new BubblePopFeatureControl();
            window = new Window { Content = page, Width = 800, Height = 800 };
            window.Show(); Dispatcher.UIThread.RunJobs();
            var rows = Assert.IsType<SuperOptionRows>(Assert.Single(page.GetLogicalDescendants().OfType<SuperBox>()).Body);
            var row = rows.Children.OfType<Grid>().First();
            var title = Assert.IsType<TextBlock>(row.Children[0]);
            string englishTitle = title.Text!;
            string englishTip = Assert.IsType<string>(ToolTip.GetTip(row));
            loc.SetLanguage("de"); Dispatcher.UIThread.RunJobs();
            Assert.Equal(Loc.Get("super_froth_size"), title.Text);
            Assert.NotEqual(englishTitle, title.Text);
            Assert.Equal(Loc.Get("tooltip_super_froth_size"), ToolTip.GetTip(row));
            Assert.NotEqual(englishTip, ToolTip.GetTip(row));
            Assert.Equal(2, rows.GetLogicalDescendants().OfType<TextBlock>().Count(t => t.Text == Loc.Get("super_opt_off")));
            window.Content = null; Dispatcher.UIThread.RunJobs();
            string detachedTitle = title.Text!;
            loc.SetLanguage("en"); Dispatcher.UIThread.RunJobs();
            Assert.Equal(detachedTitle, title.Text);
            window.Content = page; Dispatcher.UIThread.RunJobs();
            Assert.Equal(englishTitle, title.Text);
        }
        finally
        {
            window?.Close(); CoreSettings.ServiceProvider = oldService;
            service.SealForReset(); loc.SetLanguage(oldLanguage);
        }
    });


    [Fact]
    public void RowTestRestoresLanguage() => AvaloniaTestDispatcher.Run(() =>
    {
        ShellTestPlatform.Ensure();
        var loc = LocalizationManager.Instance;
        var language = loc.CurrentLanguage;
        try
        {
            loc.SetLanguage("de");
            FrothRowsFollowSwitchAndWriteClampedSettings();
            Assert.Equal("de", loc.CurrentLanguage);
        }
        finally { loc.SetLanguage(language); }
    });

    [Fact]
    public void PanicTestRestoresPanicState() => AvaloniaTestDispatcher.Run(() =>
    {
        ShellTestPlatform.Ensure();
        var ended = SuperPreview.EndedByPanic;
        var property = typeof(SuperPreview).GetProperty(nameof(SuperPreview.EndedByPanic))!;
        try
        {
            property.SetValue(null, false);
            PanicReturnsFrothRowsToLockedState();
            Assert.False(SuperPreview.EndedByPanic);
        }
        finally { property.SetValue(null, ended); }
    });

    private static Grid RowByKey(SuperOptionRows rows, string key) =>
        rows.GetLogicalDescendants().OfType<Grid>().Single(g => (string?)g.Tag == key);

    private static void StartTry(SuperEffect effect)
    {
        typeof(SuperPreview).GetField("_trying", BindingFlags.Static | BindingFlags.NonPublic)!.SetValue(null, effect);
        typeof(SuperPreview).GetField("_startedTick", BindingFlags.Static | BindingFlags.NonPublic)!.SetValue(null, Environment.TickCount64);
        SuperAccess.RaiseChanged(effect);
    }

    [Fact]
    public void ScrawlRowsFollowSwitchStepWithKeyboardAndRelocalize() => AvaloniaTestDispatcher.Run(() =>
    {
        ShellTestPlatform.Ensure();
        var loc = LocalizationManager.Instance;
        var oldLanguage = loc.CurrentLanguage;
        var oldService = CoreSettings.ServiceProvider;
        var oldPremium = CoreEntitlement.HasPremiumProvider;
        var oldTrying = SuperAccess.TryingProvider;
        var oldAll = Environment.GetEnvironmentVariable("CCP_SUPER_ALL");
        var service = new SettingsService();
        Window? window = null;
        try
        {
            loc.SetLanguage("en");
            Environment.SetEnvironmentVariable("CCP_SUPER_ALL", null);
            CoreSettings.ServiceProvider = () => service;
            CoreEntitlement.HasPremiumProvider = () => true;
            SuperAccess.TryingProvider = () => null;
            var page = new BouncingTextFeatureControl();
            var box = Assert.Single(page.GetLogicalDescendants().OfType<SuperBox>());
            var rows = Assert.IsType<SuperOptionRows>(box.Body);
            Assert.Empty(rows.GetLogicalDescendants().OfType<Control>().Where(SessionLock.GetOwned));

            window = new Window { Content = page, Width = 800, Height = 900 };
            window.Show(); Dispatcher.UIThread.RunJobs();

            SuperAccess.Set(SuperEffect.Scrawl, false);
            Assert.False(rows.IsVisible);
            Assert.Equal(SuperRows.LockedOpacity, rows.Opacity);
            Assert.False(rows.IsHitTestVisible);
            Assert.Equal(KeyboardNavigationMode.None, KeyboardNavigation.GetTabNavigation(rows));

            SuperAccess.Set(SuperEffect.Scrawl, true);
            Assert.True(rows.IsVisible);
            Assert.Equal(1, rows.Opacity);
            Assert.True(rows.IsHitTestVisible);
            Assert.Equal(KeyboardNavigationMode.Continue, KeyboardNavigation.GetTabNavigation(rows));

            var lifeRow = RowByKey(rows, "super_scrawl_life");
            var capRow = RowByKey(rows, "super_scrawl_cap");
            var sizeRow = RowByKey(rows, "super_scrawl_size");
            var slamRow = RowByKey(rows, "super_scrawl_slam");
            var popsRow = RowByKey(rows, "super_moving_pops");

            var sizeSlider = sizeRow.Children.OfType<Slider>().Single();
            Assert.True(sizeSlider.Focus());
            Assert.Equal(ScrawlOptions.StampSizeDefault, sizeSlider.Value);
            window.KeyPress(Key.Right, RawInputModifiers.None, PhysicalKey.ArrowRight, "");
            Assert.Equal(105, service.Current.ScrawlStampSize);
            window.KeyPress(Key.PageUp, RawInputModifiers.None, PhysicalKey.PageUp, "");
            Assert.Equal(130, service.Current.ScrawlStampSize);
            window.KeyPress(Key.Left, RawInputModifiers.None, PhysicalKey.ArrowLeft, "");
            Assert.Equal(125, service.Current.ScrawlStampSize);
            window.KeyPress(Key.PageDown, RawInputModifiers.None, PhysicalKey.PageDown, "");
            Assert.Equal(100, service.Current.ScrawlStampSize);

            lifeRow.Children.OfType<Slider>().Single().Value = 1;
            Assert.Equal(ScrawlOptions.StampSecondsMin, service.Current.ScrawlStampSeconds);
            Assert.Equal(Loc.GetF("super_opt_seconds", ScrawlOptions.StampSecondsMin), lifeRow.Children.OfType<TextBlock>().Last().Text);

            capRow.Children.OfType<Slider>().Single().Value = 999;
            Assert.Equal(ScrawlOptions.StampCapMax, service.Current.ScrawlStampCap);
            Assert.Equal(ScrawlOptions.StampCapMax.ToString(), capRow.Children.OfType<TextBlock>().Last().Text);

            var slamSlider = slamRow.Children.OfType<Slider>().Single();
            slamSlider.Value = 0;
            Assert.Equal(0, service.Current.ScrawlSlam);
            Assert.Equal(Loc.Get("super_opt_off"), slamRow.Children.OfType<TextBlock>().Last().Text);
            Assert.True(slamSlider.Focus());
            window.KeyPress(Key.Right, RawInputModifiers.None, PhysicalKey.ArrowRight, "");
            Assert.Equal(25, service.Current.ScrawlSlam);
            Assert.Equal("25%", slamRow.Children.OfType<TextBlock>().Last().Text);

            var popsToggle = popsRow.Children.OfType<CheckBox>().Single();
            Assert.False(popsToggle.IsChecked);
            popsToggle.IsChecked = true;
            Assert.True(service.Current.MovingEffectsPop);

            string enTitle = Assert.IsType<TextBlock>(lifeRow.Children[0]).Text!;
            string enTip = Assert.IsType<string>(ToolTip.GetTip(lifeRow));
            loc.SetLanguage("de"); Dispatcher.UIThread.RunJobs();
            Assert.Equal(Loc.Get("super_scrawl_life"), Assert.IsType<TextBlock>(lifeRow.Children[0]).Text);
            Assert.NotEqual(enTitle, Assert.IsType<TextBlock>(lifeRow.Children[0]).Text);
            Assert.Equal(Loc.Get("tooltip_super_scrawl_life"), ToolTip.GetTip(lifeRow));
            Assert.NotEqual(enTip, ToolTip.GetTip(lifeRow));

            window.Content = null; Dispatcher.UIThread.RunJobs();
            string deTitle = Assert.IsType<TextBlock>(lifeRow.Children[0]).Text!;
            loc.SetLanguage("en"); Dispatcher.UIThread.RunJobs();
            Assert.Equal(deTitle, Assert.IsType<TextBlock>(lifeRow.Children[0]).Text);
            window.Content = page; Dispatcher.UIThread.RunJobs();
            Assert.Equal(enTitle, Assert.IsType<TextBlock>(lifeRow.Children[0]).Text);
        }
        finally
        {
            window?.Close();
            CoreSettings.ServiceProvider = oldService;
            CoreEntitlement.HasPremiumProvider = oldPremium;
            SuperAccess.TryingProvider = oldTrying;
            Environment.SetEnvironmentVariable("CCP_SUPER_ALL", oldAll);
            service.SealForReset();
            loc.SetLanguage(oldLanguage);
        }
    });

    [Fact]
    public void ScrawlPanicReturnsRowsToLockedState() => AvaloniaTestDispatcher.Run(() =>
    {
        ShellTestPlatform.Ensure();
        var oldService = CoreSettings.ServiceProvider;
        var oldPremium = CoreEntitlement.HasPremiumProvider;
        var oldTrying = SuperAccess.TryingProvider;
        var oldEnded = SuperPreview.EndedByPanic;
        var oldAll = Environment.GetEnvironmentVariable("CCP_SUPER_ALL");
        var service = new SettingsService();
        Window? window = null;
        try
        {
            Environment.SetEnvironmentVariable("CCP_SUPER_ALL", null);
            CoreSettings.ServiceProvider = () => service;
            CoreEntitlement.HasPremiumProvider = () => false;
            SuperAccess.TryingProvider = () => SuperPreview.Trying;
            var page = new BouncingTextFeatureControl();
            window = new Window { Content = page, Width = 800, Height = 900 };
            window.Show(); Dispatcher.UIThread.RunJobs();
            var rows = Assert.IsType<SuperOptionRows>(Assert.Single(page.GetLogicalDescendants().OfType<SuperBox>()).Body);
            Assert.True(rows.IsVisible);
            Assert.Equal(SuperRows.LockedOpacity, rows.Opacity);
            Assert.False(rows.IsHitTestVisible);
            Assert.Equal(KeyboardNavigationMode.None, KeyboardNavigation.GetTabNavigation(rows));

            StartTry(SuperEffect.Scrawl);
            Assert.True(rows.IsVisible);
            Assert.Equal(1, rows.Opacity);
            Assert.True(rows.IsHitTestVisible);
            Assert.Equal(KeyboardNavigationMode.Continue, KeyboardNavigation.GetTabNavigation(rows));

            PanicSurfaces.All.Single(s => s.Id == "super-preview").Stop(null);
            Assert.True(rows.IsVisible);
            Assert.Equal(SuperRows.LockedOpacity, rows.Opacity);
            Assert.False(rows.IsHitTestVisible);
            Assert.Equal(KeyboardNavigationMode.None, KeyboardNavigation.GetTabNavigation(rows));
            Assert.True(SuperPreview.EndedByPanic);
        }
        finally
        {
            SuperPreview.End(false);
            typeof(SuperPreview).GetProperty(nameof(SuperPreview.EndedByPanic))!.SetValue(null, oldEnded);
            window?.Close();
            CoreSettings.ServiceProvider = oldService;
            CoreEntitlement.HasPremiumProvider = oldPremium;
            SuperAccess.TryingProvider = oldTrying;
            Environment.SetEnvironmentVariable("CCP_SUPER_ALL", oldAll);
            service.SealForReset();
        }
    });

    [Fact]
    public void LightsDownRowsWriteClampedSettingsLockUnderSessionAndResetOnPanic() => AvaloniaTestDispatcher.Run(() =>
    {
        ShellTestPlatform.Ensure();
        var loc = LocalizationManager.Instance;
        var oldLanguage = loc.CurrentLanguage;
        var oldService = CoreSettings.ServiceProvider;
        var oldPremium = CoreEntitlement.HasPremiumProvider;
        var oldTrying = SuperAccess.TryingProvider;
        var oldEnded = SuperPreview.EndedByPanic;
        var oldAll = Environment.GetEnvironmentVariable("CCP_SUPER_ALL");
        var service = new SettingsService();
        Window? window = null;
        try
        {
            loc.SetLanguage("en");
            Environment.SetEnvironmentVariable("CCP_SUPER_ALL", null);
            CoreSettings.ServiceProvider = () => service;
            CoreEntitlement.HasPremiumProvider = () => true;
            SuperAccess.TryingProvider = () => SuperPreview.Trying;

            var page = new VideoFeatureControl();
            var box = Assert.Single(page.GetLogicalDescendants().OfType<SuperBox>());
            var rows = Assert.IsType<SuperOptionRows>(box.Body);
            // WPF VideoFeatureControl.xaml:435-474: all four Lights Down controls are SessionLock.Owned,
            // reachable via logical tree even before layout (hidden Studio rack tabs).
            var ownedBeforeShow = SessionLock.FindOwnedControls(page).ToArray();
            var darknessRow = RowByKey(rows, "super_lights_darkness");
            var dimRow = RowByKey(rows, "super_lights_dim_speed");
            var returnRow = RowByKey(rows, "super_lights_return_speed");
            var followRow = RowByKey(rows, "super_lights_follow");
            var darknessSlider = darknessRow.Children.OfType<Slider>().Single();
            var dimSlider = dimRow.Children.OfType<Slider>().Single();
            var returnSlider = returnRow.Children.OfType<Slider>().Single();
            var followToggle = followRow.Children.OfType<CheckBox>().Single();
            Assert.Contains(darknessSlider, ownedBeforeShow);
            Assert.Contains(dimSlider, ownedBeforeShow);
            Assert.Contains(returnSlider, ownedBeforeShow);
            Assert.Contains(followToggle, ownedBeforeShow);

            window = new Window { Content = page, Width = 800, Height = 900 };
            window.Show(); Dispatcher.UIThread.RunJobs();

            SuperAccess.Set(SuperEffect.LightsDown, false);
            Assert.False(rows.IsVisible);
            SuperAccess.Set(SuperEffect.LightsDown, true);
            Assert.True(rows.IsVisible);
            Assert.Equal(1, rows.Opacity);
            Assert.True(rows.IsHitTestVisible);

            Assert.True(darknessSlider.Focus());
            Assert.Equal(LightsDownOptions.DarknessDefault, darknessSlider.Value);
            window.KeyPress(Key.Right, RawInputModifiers.None, PhysicalKey.ArrowRight, "");
            Assert.Equal(55, service.Current.LightsDownDarkness);
            Assert.Equal("55%", darknessRow.Children.OfType<TextBlock>().Last().Text);

            dimSlider.Value = 13;
            Assert.Equal(LightsDownOptions.DimSpeedMin, service.Current.LightsDownDimSpeed);
            Assert.Equal("50%", dimRow.Children.OfType<TextBlock>().Last().Text);

            returnSlider.Value = 137;
            Assert.Equal(135, service.Current.LightsDownReturnSpeed);
            Assert.Equal("135%", returnRow.Children.OfType<TextBlock>().Last().Text);

            followToggle.IsChecked = true;
            Assert.True(service.Current.LightsDownFollow);

            string enTitle = Assert.IsType<TextBlock>(darknessRow.Children[0]).Text!;
            loc.SetLanguage("de"); Dispatcher.UIThread.RunJobs();
            Assert.Equal(Loc.Get("super_lights_darkness"), Assert.IsType<TextBlock>(darknessRow.Children[0]).Text);
            Assert.NotEqual(enTitle, Assert.IsType<TextBlock>(darknessRow.Children[0]).Text);
            Assert.Equal(Loc.Get("tooltip_super_lights_darkness"), ToolTip.GetTip(darknessRow));

            // Locked free account -> weekly try live -> panic returns to locked dim state.
            CoreEntitlement.HasPremiumProvider = () => false;
            SuperAccess.RaiseChanged(SuperEffect.LightsDown);
            Assert.True(rows.IsVisible);
            Assert.Equal(SuperRows.LockedOpacity, rows.Opacity);
            Assert.False(rows.IsHitTestVisible);
            Assert.Equal(KeyboardNavigationMode.None, KeyboardNavigation.GetTabNavigation(rows));

            StartTry(SuperEffect.LightsDown);
            Assert.True(rows.IsVisible);
            Assert.Equal(1, rows.Opacity);
            Assert.True(rows.IsHitTestVisible);

            PanicSurfaces.All.Single(s => s.Id == "super-preview").Stop(null);
            Assert.True(rows.IsVisible);
            Assert.Equal(SuperRows.LockedOpacity, rows.Opacity);
            Assert.False(rows.IsHitTestVisible);
            Assert.True(SuperPreview.EndedByPanic);
        }
        finally
        {
            SuperPreview.End(false);
            typeof(SuperPreview).GetProperty(nameof(SuperPreview.EndedByPanic))!.SetValue(null, oldEnded);
            window?.Close();
            CoreSettings.ServiceProvider = oldService;
            CoreEntitlement.HasPremiumProvider = oldPremium;
            SuperAccess.TryingProvider = oldTrying;
            Environment.SetEnvironmentVariable("CCP_SUPER_ALL", oldAll);
            service.SealForReset();
            loc.SetLanguage(oldLanguage);
        }
    });

    [Fact]
    public void UndertowRowsFoldWhileUnhostedAndWorkWhenHostedAndLockUnderSession() => AvaloniaTestDispatcher.Run(() =>
    {
        ShellTestPlatform.Ensure();
        var loc = LocalizationManager.Instance;
        var oldLanguage = loc.CurrentLanguage;
        var oldService = CoreSettings.ServiceProvider;
        var oldPremium = CoreEntitlement.HasPremiumProvider;
        var oldTrying = SuperAccess.TryingProvider;
        var oldEnded = SuperPreview.EndedByPanic;
        var oldAll = Environment.GetEnvironmentVariable("CCP_SUPER_ALL");
        var hostedBefore = SuperBox.HostedOnThisHead.ToArray();
        var service = new SettingsService();
        Window? window = null;
        try
        {
            loc.SetLanguage("en");
            Environment.SetEnvironmentVariable("CCP_SUPER_ALL", null);
            CoreSettings.ServiceProvider = () => service;
            CoreEntitlement.HasPremiumProvider = () => true;
            SuperAccess.TryingProvider = () => SuperPreview.Trying;

            var page = new BrainDrainFeatureControl();
            var box = Assert.Single(page.GetLogicalDescendants().OfType<SuperBox>());
            var rows = Assert.IsType<SuperOptionRows>(box.Body);
            // WPF BrainDrainFeatureControl.xaml:417-443: all three Undertow sliders are SessionLock.Owned,
            // reachable via logical tree even before layout.
            var ownedBeforeShow = SessionLock.FindOwnedControls(page).ToArray();
            var sizeRow = RowByKey(rows, "super_undertow_size");
            var shrinkRow = RowByKey(rows, "super_undertow_shrink");
            var widenRow = RowByKey(rows, "super_undertow_widen");
            var sizeSlider = sizeRow.Children.OfType<Slider>().Single();
            var shrinkSlider = shrinkRow.Children.OfType<Slider>().Single();
            var widenSlider = widenRow.Children.OfType<Slider>().Single();
            Assert.Contains(sizeSlider, ownedBeforeShow);
            Assert.Contains(shrinkSlider, ownedBeforeShow);
            Assert.Contains(widenSlider, ownedBeforeShow);

            window = new Window { Content = page, Width = 800, Height = 900 };
            window.Show(); Dispatcher.UIThread.RunJobs();

            // Unhosted by default (owner call 2026-11-25): stays folded behind "coming soon".
            Assert.DoesNotContain(SuperEffect.Undertow, SuperBox.HostedOnThisHead);
            Assert.False(rows.IsVisible);

            // When hosted, matches WPF switch, clamping, stepping, relocalization and panic teardown.
            SuperBox.HostedOnThisHead.Add(SuperEffect.Undertow);
            SuperAccess.Set(SuperEffect.Undertow, false);
            Assert.False(rows.IsVisible);
            SuperAccess.Set(SuperEffect.Undertow, true);
            Assert.True(rows.IsVisible);
            Assert.Equal(1, rows.Opacity);
            Assert.True(rows.IsHitTestVisible);

            Assert.True(sizeSlider.Focus());
            Assert.Equal(UndertowOptions.SizeDefault, sizeSlider.Value);
            window.KeyPress(Key.Right, RawInputModifiers.None, PhysicalKey.ArrowRight, "");
            Assert.Equal(105, service.Current.UndertowLensSize);
            Assert.Equal("105%", sizeRow.Children.OfType<TextBlock>().Last().Text);

            shrinkSlider.Value = 0;
            Assert.Equal(0, service.Current.UndertowShrinkSpeed);
            Assert.Equal("0%", shrinkRow.Children.OfType<TextBlock>().Last().Text);

            widenSlider.Value = 173;
            Assert.Equal(175, service.Current.UndertowClickWiden);
            Assert.Equal("175%", widenRow.Children.OfType<TextBlock>().Last().Text);

            string enTitle = Assert.IsType<TextBlock>(sizeRow.Children[0]).Text!;
            loc.SetLanguage("de"); Dispatcher.UIThread.RunJobs();
            Assert.Equal(Loc.Get("super_undertow_size"), Assert.IsType<TextBlock>(sizeRow.Children[0]).Text);
            Assert.NotEqual(enTitle, Assert.IsType<TextBlock>(sizeRow.Children[0]).Text);
            Assert.Equal(Loc.Get("tooltip_super_undertow_size"), ToolTip.GetTip(sizeRow));

            CoreEntitlement.HasPremiumProvider = () => false;
            SuperAccess.RaiseChanged(SuperEffect.Undertow);
            Assert.True(rows.IsVisible);
            Assert.Equal(SuperRows.LockedOpacity, rows.Opacity);
            Assert.False(rows.IsHitTestVisible);

            StartTry(SuperEffect.Undertow);
            Assert.True(rows.IsVisible);
            Assert.Equal(1, rows.Opacity);
            Assert.True(rows.IsHitTestVisible);

            PanicSurfaces.All.Single(s => s.Id == "super-preview").Stop(null);
            Assert.True(rows.IsVisible);
            Assert.Equal(SuperRows.LockedOpacity, rows.Opacity);
            Assert.False(rows.IsHitTestVisible);
            Assert.True(SuperPreview.EndedByPanic);
        }
        finally
        {
            SuperPreview.End(false);
            typeof(SuperPreview).GetProperty(nameof(SuperPreview.EndedByPanic))!.SetValue(null, oldEnded);
            window?.Close();
            SuperBox.HostedOnThisHead.Clear();
            SuperBox.HostedOnThisHead.UnionWith(hostedBefore);
            CoreSettings.ServiceProvider = oldService;
            CoreEntitlement.HasPremiumProvider = oldPremium;
            SuperAccess.TryingProvider = oldTrying;
            Environment.SetEnvironmentVariable("CCP_SUPER_ALL", oldAll);
            service.SealForReset();
            loc.SetLanguage(oldLanguage);
        }
    });

}
