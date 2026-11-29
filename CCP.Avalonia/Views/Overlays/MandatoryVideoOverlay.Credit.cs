using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using ConditioningControlPanel.Avalonia.Controls;
using ConditioningControlPanel.Avalonia.Platform;
using ConditioningControlPanel.Services.Fyp.Online;
using ConditioningControlPanel.Services.Safety;
using ConditioningControlPanel.Services.Video;

namespace ConditioningControlPanel.Avalonia.Views.Overlays;

/// <summary>
/// The "via Scrolller" mark on a playing mandatory video (WPF VideoService.Browser.cs:158, player.css:165-171),
/// keyed on the picked source (the URL, while VLC plays its cached file). A press on a clip from a known
/// subreddit opens that subreddit: at once on a floating window, at the clip's end (or its duration cap) on a
/// full-screen one, which shows a tick on every screen's badge meanwhile (player.js:958-961). Strict, Lockdown,
/// Chaos and DtRH refuse the link at the press and again before it opens (VideoService.Browser.cs:634-650,674-684).
/// </summary>
internal sealed partial class MandatoryVideoOverlay
{
    /// <summary>Test seam: the opener (WPF BrowserLauncher.TryOpenUrl).</summary>
    internal static Func<string, bool> CreditOpener = ExternalOpener.Open;
    internal Func<string, ScrolllerCacheMeta?> CreditLookup = ScrolllerItemIndex.MetaFor;
    internal Func<Action, TimeSpan, IDisposable> ArmOutroTimer { get; set; } = (fire, delay) => DispatcherTimer.RunOnce(fire, delay);
    private sealed record CreditOutroVisual(Border Backdrop, Button Card, IconGlyph Tick, FloatingInstance? Instance, string Path);
    private readonly List<(ScrolllerCreditBadge Badge, Button Button, FloatingInstance? Instance)> _creditBadges = new();
    private readonly List<CreditOutroVisual> _creditOutros = new();
    private string? _queuedCreditPath;
    private bool _outroShown, _outroHolding;
    private DateTime _outroStartedAt;
    private IDisposable? _outroTimer;
    /// <summary>The picked source of the clip on screen (see <see cref="Services.MandatoryVideoScheduler.ShowingPath"/>).</summary>
    private string _source = "";

    internal bool OutroShown => _outroShown;
    internal bool OutroHolding => _outroHolding;
    internal bool HasCredit(string path) => ScrolllerCreditRules.IsScrolllerMedia(path) || CreditLink(path) != null;

    internal static ScrolllerCreditBadge CreditFor(string path, Func<string, ScrolllerCacheMeta?>? lookup = null)
    {
        var credit = new ScrolllerCreditBadge();
        var meta = (lookup ?? ScrolllerItemIndex.MetaFor)(path);
        credit.SetShown(ScrolllerCreditRules.IsScrolllerMedia(path) || ScrolllerCreditRules.LinkFor(meta?.Sub) != null);
        return credit;
    }

    private bool CreditLinkAllowed() => !(_strict || Scheduler.IsStrict) && ScrolllerCreditRules.CanOpenLink(
        CoreSettings.Current?.StrictLockEnabled == true, global::ConditioningControlPanel.Avalonia.Views.Windows.MainShellWindow.LockdownActive,
        global::ConditioningControlPanel.Avalonia.Views.Chaos.ChaosRunHost.IsActive
        || global::ConditioningControlPanel.Avalonia.Views.Games.GameWindow.IsDtrhRunning);

    private string? CreditLink(string path) => ScrolllerCreditRules.LinkFor(CreditLookup(path)?.Sub);

    internal Button CreditButton(string path, FloatingInstance? instance = null)
    {
        var mark = CreditFor(path, CreditLookup);
        // WPF player.css:165-166,169-171 fades the badge and its hover over 600 ms.
        mark.Transitions = new Transitions { new DoubleTransition { Property = Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(GentleVisuals.FadeMs(600)) } };
        var label = mark.Child!;
        mark.Child = null;
        var tick = IconGlyph.Of(IconKind.Checkmark, IconVariant.Regular, null, 11);
        tick.Foreground = Brushes.White;
        tick.Margin = new Thickness(3, 0, 0, 0);
        tick.VerticalAlignment = VerticalAlignment.Center;
        tick.IsVisible = false;
        mark.Child = new StackPanel { Orientation = Orientation.Horizontal, Children = { label, tick } };
        if (instance == null && _queuedCreditPath == path) SetCreditQueued(mark, true);
        var clickable = CreditLink(path) != null && CreditLinkAllowed();
        // WPF player.css:169-171: no button chrome, a hand, and only the badge brightens on hover.
        // Never focusable, so the video window keeps its keys (the Esc door), as the video buttons.
        var button = new Button
        {
            Content = mark, Padding = new Thickness(0), BorderThickness = new Thickness(0), Focusable = false,
            Margin = new Thickness(0, 0, MandatoryVideoControls.MarginDip, MandatoryVideoControls.MarginDip),
            Background = Brushes.Transparent, HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom, IsVisible = mark.Shown,
            IsHitTestVisible = clickable, Cursor = clickable ? new Cursor(StandardCursorType.Hand) : null,
            Template = new FuncControlTemplate<Button>((b, _) => new ContentPresenter
                { Background = Brushes.Transparent, [!ContentPresenter.ContentProperty] = b[!ContentControl.ContentProperty] }),
        };
        AutomationProperties.SetName(button, ScrolllerCreditRules.Mark);
        if (clickable)
        {
            button.PointerEntered += (_, _) => mark.Opacity = 1;
            button.PointerExited += (_, _) => mark.Opacity = ScrolllerCreditBadge.ShownOpacity;
        }
        button.Click += (_, _) => CreditPressed(path, instance);
        _creditBadges.Add((mark, button, instance));
        return button;
    }

    /// <summary>WPF player/index.html:33-40 and player.css:179-204: centered "via Scrolller" end card over a
    /// 72% black scrim that fades in over 500 ms (Gentle visuals lengthen it). Brand text, never translated.</summary>
    internal Border CreditOutro(string path, FloatingInstance? instance = null)
    {
        var metaSub = CreditLookup(path)?.Sub;
        var sub = ScrolllerCreditRules.LinkFor(metaSub) != null ? metaSub : null;
        var clickable = sub != null && CreditLinkAllowed();
        var small = Floating || instance != null;
        var tick = IconGlyph.Of(IconKind.Checkmark, IconVariant.Regular, null, small ? 11 : 15);
        tick.Foreground = Brushes.White;
        tick.Margin = new Thickness(5, 0, 0, 0);
        tick.VerticalAlignment = VerticalAlignment.Center;
        tick.IsVisible = instance == null && _queuedCreditPath == path;
        var siteText = new TextBlock
        {
            Text = sub != null ? "scrolller.com/r/" + sub : "scrolller.com",
            FontSize = small ? 12 : 18, Opacity = 0.65, Foreground = Brushes.White,
            TextDecorations = clickable ? TextDecorations.Underline : null,
        };
        var siteRow = new StackPanel
        {
            Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, small ? 6 : 10, 0, 0), Children = { siteText, tick },
        };
        var lines = new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            Children =
            {
                new TextBlock { Text = "via", FontSize = small ? 13 : 20, Opacity = 0.7, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center },
                new TextBlock { Text = "Scrolller", FontSize = small ? 30 : 52, FontWeight = FontWeight.ExtraBold, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center },
                new TextBlock { Text = sub != null ? "r/" + sub : "", FontSize = small ? 14 : 22, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, small ? 3 : 6, 0, 0), IsVisible = sub != null },
                siteRow,
            },
        };
        var card = new Button
        {
            Content = lines, Padding = new Thickness(small ? 14 : 24, small ? 10 : 16), BorderThickness = new Thickness(0),
            Focusable = false, Background = Brushes.Transparent,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
            IsHitTestVisible = clickable, Cursor = clickable ? new Cursor(StandardCursorType.Hand) : null,
            Template = new FuncControlTemplate<Button>((b, _) => new ContentPresenter
                { Background = Brushes.Transparent, [!ContentPresenter.ContentProperty] = b[!ContentControl.ContentProperty] }),
        };
        AutomationProperties.SetName(card, ScrolllerCreditRules.Mark);
        card.Click += (_, _) => CreditPressed(path, instance);
        var dim = new Border { Background = new SolidColorBrush(Color.FromArgb(184, 0, 0, 0)), IsHitTestVisible = false };
        var backdrop = new Border
        {
            Background = null, Opacity = 0, IsVisible = false,
            Transitions = new Transitions { new DoubleTransition { Property = Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(GentleVisuals.FadeMs(500)) } },
            Child = new Panel { Children = { dim, card } },
        };
        _creditOutros.Add(new CreditOutroVisual(backdrop, card, tick, instance, path));
        return backdrop;
    }

    internal bool ShowCreditOutro(FloatingInstance? instance = null)
    {
        var path = instance?.Clip ?? _source;
        if (!HasCredit(path)) return false;
        var targets = _creditOutros.FindAll(o => ReferenceEquals(o.Instance, instance));
        if (targets.Count == 0) return false;
        if (instance == null)
        {
            _outroShown = true;
            _outroStartedAt = Now;
        }
        // WPF player.js:225: fade the corner badge out once the end card takes over.
        foreach (var (badge, button, owner) in _creditBadges)
        {
            if (!ReferenceEquals(owner, instance)) continue;
            button.IsHitTestVisible = false;
            badge.Opacity = 0;
        }
        foreach (var outro in targets)
        {
            outro.Tick.IsVisible = instance == null && _queuedCreditPath == outro.Path;
            outro.Backdrop.IsVisible = true;
            outro.Backdrop.Opacity = 1;
        }
        return true;
    }

    private void MaybeStartPrimaryCreditOutro(double playedSeconds)
    {
        if (_outroShown || _outroHolding || _playback == null || !_playback.IsPlaying || !HasCredit(_source)) return;
        var playedMs = _cutClock != null
            ? _cutClock.PlayedMs + (long)Math.Round(PlayedSkew * 1000)
            : Math.Max((long)Math.Round(playedSeconds * 1000), Math.Max(0, _playback.Time));
        var capMs = Math.Max(0, CoreSettings.Current.VideoMaxDurationSeconds) * 1000L;
        if (ScrolllerCreditRules.ShouldStartOutro(_playback.Time, playedMs, _playback.Length, capMs, ScrolllerCreditRules.OutroMs))
            ShowCreditOutro();
    }

    private void MaybeStartFloatingCreditOutro(FloatingInstance f)
    {
        if (f.Closed || f.OutroShown || f.Playback is not { IsPlaying: true } p || !HasCredit(f.Clip)) return;
        var capMs = Math.Max(0, CoreSettings.Current.VideoMaxDurationSeconds) * 1000L;
        var playedMs = capMs > 0 ? f.PlayedMs : Math.Max(f.PlayedMs, Math.Max(0, p.Time));
        if (ScrolllerCreditRules.ShouldStartOutro(p.Time, playedMs, p.Length, capMs, ScrolllerCreditRules.OutroMs))
        {
            f.OutroShown = true;
            ShowCreditOutro(f);
        }
    }

    /// <summary>WPF player.js:648-664 and VideoService.Browser.cs:726-733: hold the end card for any remaining
    /// milliseconds of OutroMs before reporting clip end; stops spawning targets and releases queued links now.</summary>
    internal bool TryHoldCreditOutroAtNaturalEnd()
    {
        if (_outroHolding) return true;
        if (!HasCredit(_source)) return false;
        var early = _outroShown;
        if (!early && !ShowCreditOutro()) return false;
        var leftMs = early
            ? Math.Max(0, ScrolllerCreditRules.OutroMs - (Now - _outroStartedAt).TotalMilliseconds)
            : ScrolllerCreditRules.OutroMs;
        if (leftMs <= 0) return false;
        _outroHolding = true;
        _spawnTimes.Clear();
        OpenQueuedCreditLink();
        var gen = EscapeGeneration;
        _outroTimer?.Dispose();
        _outroTimer = ArmOutroTimer(() =>
        {
            if (gen != EscapeGeneration || !_outroHolding) return;
            _outroHolding = false;
            _outroTimer = null;
            FinishNaturalVideoEnd();
        }, TimeSpan.FromMilliseconds(leftMs));
        return true;
    }

    internal void CreditPressed(string path, FloatingInstance? instance = null)
    {
        var link = CreditLink(path);
        if (!Scheduler.IsPlaying || link == null || !CreditLinkAllowed()) return;
        if (instance == null ? path != _source : instance.Closed || !_floaters.Contains(instance) || instance.Clip != path) return;
        if (!Floating && instance == null)
        {
            _queuedCreditPath = path;
            foreach (var (badge, _, owner) in _creditBadges) if (owner == null) SetCreditQueued(badge, true);
            foreach (var outro in _creditOutros) if (outro.Instance == null && outro.Path == path) outro.Tick.IsVisible = true;
            return;
        }
        PostCreditLink(link, instance);
    }

    private static void SetCreditQueued(ScrolllerCreditBadge badge, bool queued)
    {
        if (badge.Child is StackPanel { Children.Count: > 1 } panel && panel.Children[1] is IconGlyph tick)
            tick.IsVisible = queued;
    }

    private void ResetCreditBadges()
    {
        _queuedCreditPath = null;
        _outroTimer?.Dispose();
        _outroTimer = null;
        _outroShown = _outroHolding = false;
        _outroStartedAt = default;
        for (var i = _creditBadges.Count - 1; i >= 0; i--)
        {
            if (_creditBadges[i].Instance != null) continue;
            SetCreditQueued(_creditBadges[i].Badge, false);
            _creditBadges.RemoveAt(i);
        }
        for (var i = _creditOutros.Count - 1; i >= 0; i--)
        {
            if (_creditOutros[i].Instance != null) continue;
            _creditOutros[i].Tick.IsVisible = false;
            _creditOutros[i].Backdrop.Opacity = 0;
            _creditOutros[i].Backdrop.IsVisible = false;
            _creditOutros.RemoveAt(i);
        }
    }

    private void RemoveFloatingCredit(FloatingInstance f)
    {
        _creditBadges.RemoveAll(b => ReferenceEquals(b.Instance, f));
        _creditOutros.RemoveAll(o => ReferenceEquals(o.Instance, f));
    }

    internal void OpenQueuedCreditLink()
    {
        var path = _queuedCreditPath;
        _queuedCreditPath = null;
        if (!Scheduler.IsPlaying || path == null || path != _source || !CreditLinkAllowed()) return;
        if (CreditLink(path) is { } link) PostCreditLink(link);
    }

    private void PostCreditLink(string link, FloatingInstance? instance = null) => Dispatcher.UIThread.Post(() =>
    {
        if (instance != null && (instance.Closed || !_floaters.Contains(instance) || !Scheduler.IsPlaying)) return;
        if (CreditLinkAllowed()) CreditOpener(link);
    });
}
