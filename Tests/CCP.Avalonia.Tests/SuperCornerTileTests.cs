using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Controls;
using ConditioningControlPanel.Avalonia.Controls.Super;
using ConditioningControlPanel.Avalonia.Views.Features;
using ConditioningControlPanel.Avalonia.Views.Tabs;
using ConditioningControlPanel.Avalonia.Views.Windows;
using ConditioningControlPanel.Localization;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.Super;
using Xunit;

namespace CCP.Avalonia.Tests;

/// <summary>The gold cut corner on dashboard tiles (WPF Controls/SuperCorner + FeatureCard/SplitFeatureCard.ApplySuper)
/// and the weekly try's hosted-only rule.</summary>
public sealed class SuperCornerTileTests
{
    private static void Isolated(bool premium, Action<SettingsService, Func<int>> body) => AvaloniaTestDispatcher.Run(() =>
    {
        ShellTestPlatform.Ensure();
        var provider = CoreSettings.ServiceProvider;
        var hasPremium = CoreEntitlement.HasPremiumProvider;
        var denied = CoreEntitlement.ShowDeniedHandler;
        var trying = SuperAccess.TryingProvider;
        var all = Environment.GetEnvironmentVariable("CCP_SUPER_ALL");
        var hosted = SuperBox.HostedOnThisHead.ToArray();
        var ended = SuperPreview.EndedByPanic;
        var service = new SettingsService();
        int refusals = 0;
        try
        {
            Environment.SetEnvironmentVariable("CCP_SUPER_ALL", null);
            CoreSettings.ServiceProvider = () => service;
            CoreEntitlement.HasPremiumProvider = () => premium;
            CoreEntitlement.ShowDeniedHandler = _ => refusals++;
            SuperAccess.TryingProvider = () => SuperPreview.Trying;
            body(service, () => refusals);
        }
        finally
        {
            SuperPreview.End(panic: false);
            typeof(SuperPreview).GetProperty(nameof(SuperPreview.EndedByPanic))!.SetValue(null, ended);
            SuperBox.HostedOnThisHead.Clear();
            SuperBox.HostedOnThisHead.UnionWith(hosted);
            SuperAccess.TryingProvider = trying;
            CoreEntitlement.ShowDeniedHandler = denied;
            CoreEntitlement.HasPremiumProvider = hasPremium;
            CoreSettings.ServiceProvider = provider;
            Environment.SetEnvironmentVariable("CCP_SUPER_ALL", all);
            service.SealForReset();
        }
    });

    [Fact]
    public void OnlyAHostedEffectGetsACorner()
    {
        Assert.NotNull(SuperCorner.For("Scrawl", false, () => false));
        Assert.Null(SuperCorner.For("Undertow", true, () => false));     // owner call 2026-11-25: not hosted here
        Assert.Null(SuperCorner.For(null, false, () => false));
        Assert.Null(SuperCorner.For("NotAnEffect", false, () => false));
    }

    [Fact]
    public void TheCornerIsTheCutTriangleOnly()
    {
        var tl = new SuperCorner(SuperEffect.Scrawl, bottomRight: false);
        Assert.True(tl.HitTest(new Point(4, 4)));
        Assert.False(tl.HitTest(new Point(26, 26)));
        var br = new SuperCorner(SuperEffect.Creep, bottomRight: true);
        Assert.True(br.HitTest(new Point(26, 26)));
        Assert.False(br.HitTest(new Point(4, 4)));
    }

    [Fact]
    public void AFreeAccountSeesTheCornerLockedAndAPressRefuses() => Isolated(false, (service, refusals) =>
    {
        var corner = new SuperCorner(SuperEffect.Scrawl, bottomRight: false);
        var w = new Window { Content = new Grid { Children = { corner } }, Width = 200, Height = 200 };
        w.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            Assert.True(corner.IsVisible);
            Assert.False(corner.Lit);
            corner.Press();
            Assert.Equal(1, refusals());
            Assert.Empty(service.Current.SuperModes);
            CoreEntitlement.HasPremiumProvider = () => true;
            Assert.True(corner.Lit);
            corner.Press();
            Assert.False(corner.Lit);
            Assert.Equal(1, refusals());
        }
        finally { w.Close(); }
    });

    [Fact]
    public void TilesWearTheirCornersAndStepTheirMarksAside() => Isolated(true, (_, _) =>
    {
        var card = new FeatureCard { Super = "FlickerDeck" };
        Assert.NotNull(card.SuperCornerControl);
        Assert.Equal(SuperEffect.FlickerDeck, card.SuperCornerControl!.Kind);
        Assert.Equal(SuperCorner.Leg + 2, card.FindControl<StackPanel>("BadgeColumn")!.Margin.Left);
        card.Super = null;
        Assert.Null(card.SuperCornerControl);
        Assert.Equal(8, card.FindControl<StackPanel>("BadgeColumn")!.Margin.Left);

        var split = new SplitFeatureCard { SuperA = "Vortex", SuperB = "Creep" };
        Assert.Equal(SuperEffect.Vortex, split.CornerA!.Kind);
        Assert.True(split.CornerB!.BottomRight);
        Assert.Equal(SuperCorner.Leg + 2, split.FindControl<Border>("TitlePillA")!.Margin.Left);
        var drain = new SplitFeatureCard { SuperB = "Undertow" };
        Assert.Null(drain.CornerB);
        Assert.Equal(8, drain.FindControl<Border>("TitlePillB")!.Margin.Right);
    });

    [Fact]
    public void TheWeeklyTryIsOnlyForAnEffectThisHeadHosts() => Isolated(false, (service, _) =>
    {
        var week = SuperPreview.ThisWeek;
        SuperBox.HostedOnThisHead.Remove(week);
        Assert.False(SuperPreview.CanTry(week));
        Assert.False(SuperPreview.TryStart(week));
        Assert.Equal(SuperPreviewRule.NeverUsed, service.Current.SuperPreviewUsedWeek);   // nothing spent
        SuperBox.HostedOnThisHead.Add(week);
        Assert.True(SuperPreview.CanTry(week));
        Assert.True(SuperPreview.TryStart(week));
        Assert.Equal(week, SuperPreview.Trying);
        PanicSurfaces.All.Single(s => s.Id == "super-preview").Stop(null);   // panic ends the try on every press
        Assert.Null(SuperPreview.Trying);
        Assert.True(SuperPreview.EndedByPanic);
    });

    [Fact]
    public void TooltipShowsLocalizedCopyGoldChromeAndShowDuration() => Isolated(false, (_, _) =>
    {
        bool inverted = false;
        var corner = new SuperCorner(SuperEffect.Scrawl, bottomRight: false) { Inverted = () => inverted };
        var w = new Window { Content = new Grid { Children = { corner } }, Width = 200, Height = 200 };
        w.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(350, ToolTip.GetShowDelay(corner));
            Assert.Equal(20000, ToolTipLifetime.GetDuration(corner));

            ToolTip.SetIsOpen(corner, true);
            Dispatcher.UIThread.RunJobs();
            var tip = Assert.IsType<ToolTip>(ToolTip.GetTip(corner));
            Assert.Equal(new Thickness(10, 8, 10, 8), tip.Padding);
            Assert.Equal(new Thickness(1), tip.BorderThickness);
            Assert.Equal(Color.FromRgb(0xFF, 0xCF, 0x6B), Assert.IsType<SolidColorBrush>(tip.BorderBrush).Color);
            Assert.Equal(Color.FromArgb(0xF5, 0x1A, 0x1A, 0x2E), Assert.IsType<SolidColorBrush>(tip.Background).Color);

            var panel = Assert.IsType<StackPanel>(tip.Content);
            var lines = panel.Children.OfType<TextBlock>().Select(t => t.Text).ToArray();
            Assert.Equal(4, lines.Length);
            Assert.Equal(Loc.GetF("super_corner_title", Loc.Get("super_name_scrawl")), lines[0]);
            Assert.Equal(SuperDoor.Twist(SuperEffect.Scrawl), lines[1]);
            Assert.Equal(Loc.Get("super_corner_tip"), lines[2]);
            Assert.Equal(Loc.Get("super_for_supporters"), lines[3]);

            ToolTip.SetIsOpen(corner, false);
            CoreEntitlement.HasPremiumProvider = () => true;
            inverted = true;
            ToolTip.SetIsOpen(corner, true);
            Dispatcher.UIThread.RunJobs();
            var tip2 = Assert.IsType<ToolTip>(ToolTip.GetTip(corner));
            var lines2 = Assert.IsType<StackPanel>(tip2.Content).Children.OfType<TextBlock>().Select(t => t.Text).ToArray();
            Assert.Equal(3, lines2.Length);
            Assert.Equal(Loc.Get("super_corner_tip_inverted"), lines2[2]);
        }
        finally
        {
            ToolTip.SetIsOpen(corner, false);
            w.Close();
        }
    });

    [Fact]
    public void FeatureCardRoutesCornerClicksNormalInvertedAndOutsideDiagonal() => Isolated(true, (service, _) =>
    {
        var card = new FeatureCard
        {
            Title = "Flash Images",
            Super = "FlickerDeck",
            DashboardDepth = true,
            DimWhenInactive = true,
            Width = 160,
            Height = 160,
        };
        int clicks = 0, toggles = 0;
        card.Click += (_, _) => clicks++;
        card.ToggleRequested += (_, _) => toggles++;
        var w = new Window { Content = card, Width = 200, Height = 200 };
        w.Show();
        try
        {
            w.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            var corner = card.SuperCornerControl!;
            var inside = corner.TranslatePoint(new Point(6, 6), w)!.Value;
            var outsideTriangle = corner.TranslatePoint(new Point(26, 26), w)!.Value;

            // Default clicks: right-click toggles V2 without toggling base; left-click opens settings.
            service.Current.DashboardInvertClicks = false;
            Assert.True(SuperAccess.IsSwitchedOn(SuperEffect.FlickerDeck));
            ClickAt(w, inside, MouseButton.Right);
            Assert.False(SuperAccess.IsSwitchedOn(SuperEffect.FlickerDeck));
            Assert.Equal(0, clicks);
            Assert.Equal(0, toggles);

            ClickAt(w, inside, MouseButton.Left);
            Assert.False(SuperAccess.IsSwitchedOn(SuperEffect.FlickerDeck));
            Assert.Equal(1, clicks);
            Assert.Equal(0, toggles);

            // Outside the cut diagonal falls through to the tile's own toggle handler.
            ClickAt(w, outsideTriangle, MouseButton.Right);
            Assert.False(SuperAccess.IsSwitchedOn(SuperEffect.FlickerDeck));
            Assert.Equal(1, clicks);
            Assert.Equal(1, toggles);

            // Inverted clicks: left-click toggles V2; right-click opens settings.
            service.Current.DashboardInvertClicks = true;
            ClickAt(w, inside, MouseButton.Left);
            Assert.True(SuperAccess.IsSwitchedOn(SuperEffect.FlickerDeck));
            Assert.Equal(1, clicks);
            Assert.Equal(1, toggles);

            ClickAt(w, inside, MouseButton.Right);
            Assert.True(SuperAccess.IsSwitchedOn(SuperEffect.FlickerDeck));
            Assert.Equal(2, clicks);
            Assert.Equal(1, toggles);
        }
        finally { w.Close(); }
    });

    [Fact]
    public void SplitFeatureCardRoutesBothCornersAndStepsAsideOnHover() => Isolated(true, (service, _) =>
    {
        var split = new SplitFeatureCard
        {
            TitleA = "Spiral Overlay",
            TitleB = "Pink Filter",
            SuperA = "Vortex",
            SuperB = "Creep",
            DashboardDepth = true,
            Width = 180,
            Height = 180,
        };
        int clickA = 0, clickB = 0, toggleA = 0, toggleB = 0;
        split.ClickA += (_, _) => clickA++;
        split.ClickB += (_, _) => clickB++;
        split.ToggleA += (_, _) => toggleA++;
        split.ToggleB += (_, _) => toggleB++;
        var w = new Window { Content = split, Width = 220, Height = 220 };
        w.Show();
        try
        {
            w.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            var cornerA = split.CornerA!;
            var cornerB = split.CornerB!;
            var ptA = cornerA.TranslatePoint(new Point(6, 6), w)!.Value;
            var ptB = cornerB.TranslatePoint(new Point(24, 24), w)!.Value;

            // Hovering half A steps corner B aside; right-click flips Vortex, left-click opens A.
            service.Current.DashboardInvertClicks = false;
            w.MouseMove(ptA);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(1, cornerA.Opacity);
            Assert.True(cornerA.IsHitTestVisible);
            Assert.Equal(0, cornerB.Opacity);
            Assert.False(cornerB.IsHitTestVisible);

            ClickAt(w, ptA, MouseButton.Right);
            Assert.False(SuperAccess.IsSwitchedOn(SuperEffect.Vortex));
            Assert.Equal((0, 0, 0, 0), (clickA, clickB, toggleA, toggleB));

            ClickAt(w, ptA, MouseButton.Left);
            Assert.False(SuperAccess.IsSwitchedOn(SuperEffect.Vortex));
            Assert.Equal((1, 0, 0, 0), (clickA, clickB, toggleA, toggleB));

            // Leave then hover half B: corner A steps aside; right-click flips Creep, left-click opens B.
            w.MouseMove(new Point(215, 215));
            Dispatcher.UIThread.RunJobs();
            w.MouseMove(ptB);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(0, cornerA.Opacity);
            Assert.False(cornerA.IsHitTestVisible);
            Assert.Equal(1, cornerB.Opacity);
            Assert.True(cornerB.IsHitTestVisible);

            ClickAt(w, ptB, MouseButton.Right);
            Assert.False(SuperAccess.IsSwitchedOn(SuperEffect.Creep));
            Assert.Equal((1, 0, 0, 0), (clickA, clickB, toggleA, toggleB));

            ClickAt(w, ptB, MouseButton.Left);
            Assert.False(SuperAccess.IsSwitchedOn(SuperEffect.Creep));
            Assert.Equal((1, 1, 0, 0), (clickA, clickB, toggleA, toggleB));

            // Inverted clicks: left-click flips V2 on each half, right-click opens its settings.
            service.Current.DashboardInvertClicks = true;
            ClickAt(w, ptB, MouseButton.Left);
            Assert.True(SuperAccess.IsSwitchedOn(SuperEffect.Creep));
            Assert.Equal((1, 1, 0, 0), (clickA, clickB, toggleA, toggleB));

            ClickAt(w, ptB, MouseButton.Right);
            Assert.True(SuperAccess.IsSwitchedOn(SuperEffect.Creep));
            Assert.Equal((1, 2, 0, 0), (clickA, clickB, toggleA, toggleB));

            w.MouseMove(new Point(215, 215));
            Dispatcher.UIThread.RunJobs();
            w.MouseMove(ptA);
            Dispatcher.UIThread.RunJobs();
            ClickAt(w, ptA, MouseButton.Left);
            Assert.True(SuperAccess.IsSwitchedOn(SuperEffect.Vortex));
            Assert.Equal((1, 2, 0, 0), (clickA, clickB, toggleA, toggleB));

            ClickAt(w, ptA, MouseButton.Right);
            Assert.True(SuperAccess.IsSwitchedOn(SuperEffect.Vortex));
            Assert.Equal((2, 2, 0, 0), (clickA, clickB, toggleA, toggleB));
        }
        finally { w.Close(); }
    });

    [Fact]
    public void SplitFeatureCardCapsTitleWidthForCornerClearance() => Isolated(true, (_, _) =>
    {
        var split = new SplitFeatureCard
        {
            TitleA = "Spiral Overlay",
            TitleB = "Pink Filter",
            SuperA = "Vortex",
            SuperB = null,
            DashboardDepth = true,
            Width = 180,
            Height = 180,
        };
        var w = new Window { Content = split, Width = 220, Height = 220 };
        w.Show();
        try
        {
            w.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            var root = split.FindControl<Grid>("ContentRoot")!;
            var txtA = split.FindControl<TextBlock>("TxtTitleA")!;
            var txtB = split.FindControl<TextBlock>("TxtTitleB")!;
            double rw = root.Bounds.Width, rh = root.Bounds.Height;
            Assert.True(rw > 0 && rh > 0);

            double expectedRestA = Math.Max(30, rw * (1 - 27 / rh) - (SuperCorner.Leg + 2) - 19);
            double expectedRestB = Math.Max(30, rw * (1 - 27 / rh) - 8 - 19);
            Assert.Equal(expectedRestA, txtA.MaxWidth, 3);
            Assert.Equal(expectedRestB, txtB.MaxWidth, 3);

            // Hover half A: grown title deducts the corner's extra inset (CornerInset - 8).
            var ptA = split.CornerA!.TranslatePoint(new Point(6, 6), w)!.Value;
            w.MouseMove(ptA);
            Dispatcher.UIThread.RunJobs();
            double expectedGrownA = Math.Max(40, (rw - 34 - (SuperCorner.Leg + 2 - 8)) / 1.35);
            Assert.Equal(expectedGrownA, txtA.MaxWidth, 3);

            // Adding a corner to B updates B's resting cap immediately.
            w.MouseMove(new Point(215, 215));
            Dispatcher.UIThread.RunJobs();
            split.SuperB = "Creep";
            Assert.Equal(expectedRestA, txtB.MaxWidth, 3);
        }
        finally { w.Close(); }
    });

    [Fact]
    public void LiveAccessAndPreviewEventsMarshalToUiThreadAndDetachCleanly() => Isolated(true, (_, _) =>
    {
        var corner = new SuperCorner(SuperEffect.Scrawl, bottomRight: false);
        var w = new Window { Content = new Grid { Children = { corner } }, Width = 200, Height = 200 };
        w.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            Assert.True(HasSubscriber(typeof(SuperAccess), nameof(SuperAccess.Changed), corner));
            Assert.True(HasSubscriber(typeof(SuperPreview), nameof(SuperPreview.StateChanged), corner));

            // Off-thread SuperAccess.Changed and SuperPreview.StateChanged must marshal cleanly.
            var previewEvent = (Action?)typeof(SuperPreview)
                .GetField(nameof(SuperPreview.StateChanged), BindingFlags.NonPublic | BindingFlags.Static)!
                .GetValue(null);
            Task.Run(() =>
            {
                SuperAccess.RaiseChanged(SuperEffect.Scrawl);
                previewEvent?.Invoke();
            }).GetAwaiter().GetResult();
            Dispatcher.UIThread.RunJobs();

            // Detaching unsubscribes both events so nothing leaks or fires after unload.
            w.Content = null;
            Dispatcher.UIThread.RunJobs();
            Assert.False(HasSubscriber(typeof(SuperAccess), nameof(SuperAccess.Changed), corner));
            Assert.False(HasSubscriber(typeof(SuperPreview), nameof(SuperPreview.StateChanged), corner));
        }
        finally { w.Close(); }
    });

    [Fact]
    public void SettingsTabViewMountsCornersForEveryHostedSuperTile() => Isolated(true, (_, _) =>
    {
        var view = new SettingsTabView();
        var w = new Window { Content = view, Width = 1100, Height = 800 };
        w.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(SuperEffect.FlickerDeck, view.CardFlash.SuperCornerControl?.Kind);
            Assert.Equal(SuperCorner.Leg + 2, view.CardFlash.FindControl<StackPanel>("BadgeColumn")!.Margin.Left);
            Assert.Equal(SuperEffect.LightsDown, view.ComboVideoBubble.CornerA?.Kind);
            Assert.Null(view.ComboVideoBubble.CornerB);
            Assert.Equal(SuperEffect.Afterglow, view.CardSubliminal.SuperCornerControl?.Kind);
            Assert.Equal(SuperEffect.Scrawl, view.CardBouncingText.SuperCornerControl?.Kind);
            Assert.Equal(SuperEffect.Vortex, view.ComboSpiralPink.CornerA?.Kind);
            Assert.Equal(SuperEffect.Creep, view.ComboSpiralPink.CornerB?.Kind);
            Assert.Equal(SuperEffect.InnerBloom, view.CardBubblePop.SuperCornerControl?.Kind);

            Assert.Null(view.ComboMindDrain.CornerA);
            Assert.Null(view.ComboMindDrain.CornerB);     // Undertow not hosted on this head
            Assert.Null(view.CardLockCard.SuperCornerControl);
            Assert.Equal(8, view.CardLockCard.FindControl<StackPanel>("BadgeColumn")!.Margin.Left);
        }
        finally { w.Close(); }
    });

    private static void ClickAt(Window w, Point pt, MouseButton button)
    {
        w.MouseDown(pt, button);
        w.MouseUp(pt, button);
        Dispatcher.UIThread.RunJobs();
    }

    private static bool HasSubscriber(Type type, string eventName, object target)
    {
        var d = (Delegate?)type.GetField(eventName, BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null);
        return d?.GetInvocationList().Any(h => ReferenceEquals(h.Target, target)) == true;
    }
}

