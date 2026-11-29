using System;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using ConditioningControlPanel.Avalonia.Views.Games;
using ConditioningControlPanel.Services.PrizeCounter;
using Serilog;

namespace ConditioningControlPanel.Avalonia.Views.Controls;

/// <summary>2D Prize Counter sheet over a game window (WPF Controls/GameCounterSheet.cs). Airspace: hides
/// GameWindow.Web while down and restores it on Retracted (see docs/avalonia-decisions.html).</summary>
internal sealed class GameCounterSheet
{
    private static readonly ConditionalWeakTable<Window, GameCounterSheet> ByWindow = new();
    private readonly GameWindow _game;
    private bool _focusOnThaw;

    public ICounterSheetView View { get; }
    internal bool IsFrozen { get; private set; }

    private GameCounterSheet(GameWindow game, ICounterSheetView view)
    {
        (_game, View) = (game, view);
        View.FocusDoorOnClose = false;
        View.Retracted += Thaw;
    }

    public static GameCounterSheet? For(GameWindow game, string from)
    {
        try
        {
            if (!game.IsVisible || game.RaceShell != null || game.RootGrid is not { } grid
                || !ReferenceEquals(game.Content, grid) || CounterSheetHost.MountFactory is not { } mount)
                return null;
            if (ByWindow.TryGetValue(game, out var have)) return have;

            var strip = new Border { Height = CounterSheetRules.GameTopDip, VerticalAlignment = VerticalAlignment.Top, IsHitTestVisible = false };
            Grid.SetRowSpan(strip, 99);
            Grid.SetColumnSpan(strip, 99);
            grid.Children.Add(strip);

            ICounterSheetView? view;
            try { view = mount(game, grid, strip, from, warm: false); }
            catch { grid.Children.Remove(strip); throw; }
            if (view == null) { grid.Children.Remove(strip); return null; }

            if (view.ScrimLayer is { } scrim)
            {
                if (scrim is Border b) strip.Background = b.Background;
                else if (scrim is Panel p) strip.Background = p.Background;
                strip.Bind(Visual.OpacityProperty, new Binding(nameof(Visual.Opacity)) { Source = scrim });
            }
            var made = new GameCounterSheet(game, view);
            ByWindow.Add(game, made);
            game.UpdateLayout();
            return made;
        }
        catch (Exception ex) { Log.Warning("PrizeSheet: no sheet over {From}: {E}", from, ex.Message); return null; }
    }

    public void Freeze() { _focusOnThaw = false; IsFrozen = true; _game.Web.IsVisible = false; }

    internal void ArmFocusOnThaw(bool focus) => _focusOnThaw = focus;

    internal void Thaw()
    {
        bool focus = _focusOnThaw;
        _focusOnThaw = false;
        IsFrozen = false;
        _game.Web.IsVisible = true;
        if (focus && _game.IsVisible)
        {
            try { _game.Web.FocusPage(); }
            catch (Exception ex) { Log.Debug("PrizeSheet: game focus restore failed: {E}", ex.Message); }
        }
    }
}
