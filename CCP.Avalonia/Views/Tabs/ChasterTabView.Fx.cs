// WPF ChasterTabView.Fx.cs:80-118 (hover lifts, CTA press squishes), :161-182 (GlowDigits,
// hero clock count-up), :899-911 (FxPop), MotionFx.cs:136-161,212-228,259-283 (CapBloom).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using ConditioningControlPanel.Avalonia.Controls;
using ConditioningControlPanel.Avalonia.Helpers;
using ConditioningControlPanel.Models;
using ConditioningControlPanel.Services.Safety;
using ConditioningControlPanel.Services.UI;
using Env = ConditioningControlPanel.Avalonia.Controls.AmbientFxCanvas.Env;

namespace ConditioningControlPanel.Avalonia.Views.Tabs;

public partial class ChasterTabView
{
    private const double HoverLiftScale = 1.02, HoverSeconds = 0.15, PopSeconds = 0.38;
    private const double ClockCountSeconds = 0.9, ClockHoldSeconds = 1.2, CapFillSeconds = 0.6, CapBloomFadeSeconds = 0.45;
    private static readonly double PressSeconds = InteractionPressMotion.DurationMs / 1000.0;

    private sealed class ScaleState
    {
        public ScaleTransform Scale = null!;
        public double BaseTarget = 1, From = 1, To = 1, Dur, PopPeak;
        public long StartTicks, PopStartTicks;
        public bool BaseActive, PopActive;
        public bool IsBusy => BaseActive || PopActive;
    }

    private Control[] _hoverCards = Array.Empty<Control>();
    private Button[] _pressButtons = Array.Empty<Button>();
    private readonly Dictionary<Control, ScaleState> _scales = new();
    private BeatLoop? _fxBeat, _clockOdometer;
    private DropShadowEffect _clockGlow = null!;
    private IDisposable? _fxVisibility, _numbersVisibility, _presetsVisibility;
    private long _clockHoldStart, _capBloomStartTicks;
    private bool _clockHolding, _capBloomActive;
    private double _capBloomRiseSeconds;

    private void FxInit()
    {
        _clockGlow = (DropShadowEffect)this.FindResource("HeroClockGlow")!;
        _hoverCards = new Control[] { StatTab, StatToday, StatRun, BtnPresetGentle, BtnPresetStrict, BtnPresetCirce, BtnPresetCustom };
        _pressButtons = new[] { BtnLink, BtnConsentOk };
        foreach (var card in _hoverCards)
        {
            var self = card;
            EnsureScale(self);
            self.PointerEntered += (_, _) => HoverLift(self, true);
            self.PointerExited += (_, _) => HoverLift(self, false);
        }
        foreach (var button in _pressButtons)
        {
            var self = button;
            EnsureScale(self);
            // Tunnel so Button's bubble PointerPressed/Released handlers never swallow the squish.
            self.AddHandler(PointerPressedEvent, (_, e) => { if (e.GetCurrentPoint(self).Properties.IsLeftButtonPressed) PressSquish(self, true); }, RoutingStrategies.Tunnel);
            self.AddHandler(PointerReleasedEvent, (_, _) => PressSquish(self, false), RoutingStrategies.Tunnel);
            self.PointerExited += (_, _) => PressSquish(self, false);
            self.PointerCaptureLost += (_, _) => PressSquish(self, false);
        }
        AttachedToVisualTree += (_, _) =>
        {
            _fxVisibility = EffectiveVisibility.Watch(this, OnFxVisibilityChanged);
            _numbersVisibility = EffectiveVisibility.Watch(NumbersPanel, SyncHoverStates);
            _presetsVisibility = EffectiveVisibility.Watch(PresetRow, SyncHoverStates);
            Env.MotionGateChanged += OnFxMotionGateChanged;
            CoreMods.ModChanged += OnFxModChanged;
            GlowDigits();
            SyncHoverStates();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            _fxVisibility?.Dispose(); _numbersVisibility?.Dispose(); _presetsVisibility?.Dispose();
            _fxVisibility = _numbersVisibility = _presetsVisibility = null;
            Env.MotionGateChanged -= OnFxMotionGateChanged;
            CoreMods.ModChanged -= OnFxModChanged;
            StopInteractionFx(resetBase: true);
            StopClockCountUp(snap: true);
        };
    }

    private void OnFxVisibilityChanged()
    {
        if (!IsEffectivelyVisible) { StopInteractionFx(resetBase: true); StopClockCountUp(snap: true); return; }
        GlowDigits();
        SyncHoverStates();
    }

    private void OnFxMotionGateChanged()
    {
        GlowDigits();
        if (!Env.AllowTransitions) { StopInteractionFx(resetBase: false); StopClockCountUp(snap: true); }
    }

    private void OnFxModChanged(object? sender, ModPackage mod) => Dispatcher.UIThread.Post(GlowDigits);

    /// <summary>WPF ChasterTabView.Fx.cs:168: digits glow only when the tier allows glow, capped at the tier blur.</summary>
    internal void GlowDigits()
    {
        var tier = Env.CurrentTier;
        if (!Env.AllowGlow(tier)) { HeroClock.Classes.Remove("hero-clock-glow"); return; }
        (_clockGlow.Color, _clockGlow.Opacity, _clockGlow.BlurRadius) = (Env.GlowColor, 0.45, Math.Min(22, Env.MaxGlowBlurRadius(tier)));
        if (!HeroClock.Classes.Contains("hero-clock-glow")) HeroClock.Classes.Add("hero-clock-glow");
    }

    /// <summary>WPF ChasterTabView.Fx.cs:161 &amp; MotionFx.Odometer: count the lead hero clock digit 0 -> value over 0.9 s.</summary>
    internal void StartClockCountUp()
    {
        StopClockCountUp(snap: false);
        if (_clockLead is not { } lead) return;
        if (!Env.AllowTransitions || !IsEffectivelyVisible || lead.Value < 1)
        {
            lead.Block.Text = string.Format(CultureInfo.CurrentCulture, "{0:0}", lead.Value);
            return;
        }
        (_clockHolding, _clockHoldStart) = (true, BeatLoop.Time.GetTimestamp());
        _clockOdometer = new BeatLoop(HeroClock, seconds =>
        {
            double p = Math.Clamp(seconds / ClockCountSeconds, 0, 1);
            lead.Block.Text = string.Format(CultureInfo.CurrentCulture, "{0:0}", lead.Value * (1 - (1 - p) * (1 - p)));
            if (p < 1) return;
            lead.Block.Text = string.Format(CultureInfo.CurrentCulture, "{0:0}", lead.Value);
            _clockOdometer?.Stop(); _clockOdometer = null;
        }) { OnParked = () => StopClockCountUp(snap: true) };
        _clockOdometer.Start();
    }

    private void StopClockCountUp(bool snap)
    {
        _clockOdometer?.Stop(); _clockOdometer = null; _clockHolding = false;
        if (snap && _clockLead is { } lead) lead.Block.Text = string.Format(CultureInfo.CurrentCulture, "{0:0}", lead.Value);
    }

    private bool IsClockLeadHeld() =>
        _clockOdometer?.IsRunning == true
        || (_clockHolding && BeatLoop.Time.GetElapsedTime(_clockHoldStart).TotalSeconds < ClockHoldSeconds);

    private void HoverLift(Control card, bool on) => TweenBaseScale(card, on ? HoverLiftScale : 1.0, HoverSeconds);
    private void PressSquish(Control button, bool down) => TweenBaseScale(button, InteractionPressMotion.ScaleFor(down), PressSeconds);

    private void TweenBaseScale(Control element, double target, double seconds)
    {
        if (GetOrCreateScale(element) is not { } state) return;
        state.BaseTarget = target;
        double current = state.Scale.ScaleX;
        if (!Env.AllowTransitions || VisualRoot == null || !IsEffectivelyVisible || Math.Abs(current - target) < 1e-4)
        {
            state.BaseActive = false; ApplyScale(state); MaybeStopFxBeat(); return;
        }
        (state.From, state.To, state.Dur, state.StartTicks, state.BaseActive) = (current, target, seconds, BeatLoop.Time.GetTimestamp(), true);
        StartFxBeat();
    }

    internal void FxPop(Control element, double peak)
    {
        if (!Env.AllowTransitions || VisualRoot == null || !IsEffectivelyVisible || GetOrCreateScale(element) is not { } state) return;
        (state.PopPeak, state.PopStartTicks, state.PopActive) = (peak, BeatLoop.Time.GetTimestamp(), true);
        StartFxBeat();
    }

    private void StartCapBloom()
    {
        if (!Env.AllowTransitions || VisualRoot == null || !IsEffectivelyVisible) { StopCapBloom(); return; }
        // WPF MotionFx.BarFill rises over 0.12 s (0.48 -> 0.60 s); Gentle visuals lifts that rise to its 300 ms floor.
        (_capBloomActive, _capBloomStartTicks, _capBloomRiseSeconds) = (true, BeatLoop.Time.GetTimestamp(), GentleVisuals.RiseMs(120) / 1000.0);
        CapBloom.Opacity = 0;
        StartFxBeat();
    }

    private void StopCapBloom() { _capBloomActive = false; CapBloom.Opacity = 0; MaybeStopFxBeat(); }

    /// <summary>Rechecks pointer-over state after visibility changes, refreshes, or rebuilds.</summary>
    internal void SyncHoverStates()
    {
        bool live = VisualRoot != null && IsEffectivelyVisible;
        foreach (var card in _hoverCards)
        {
            bool hovered = live && card.IsEffectivelyVisible && card.IsPointerOver;
            double wanted = hovered ? HoverLiftScale : 1.0;
            if (_scales.TryGetValue(card, out var state))
            {
                if (Math.Abs(state.BaseTarget - wanted) > 1e-6 || (!hovered && !state.BaseActive && Math.Abs(state.Scale.ScaleX - 1.0) > 1e-4))
                    HoverLift(card, hovered);
            }
            else if (hovered) HoverLift(card, true);
        }
        foreach (var button in _pressButtons)
            if (!(live && button.IsEffectivelyVisible && button.IsPointerOver) && _scales.TryGetValue(button, out var state) && Math.Abs(state.BaseTarget - 1.0) > 1e-6)
                PressSquish(button, false);
    }

    private void StartFxBeat()
    {
        _fxBeat ??= new BeatLoop(this, _ => StepInteractionFx()) { OnParked = () => StopInteractionFx(resetBase: true) };
        _fxBeat.Start();
    }

    private void StepInteractionFx()
    {
        if (!IsEffectivelyVisible) { StopInteractionFx(resetBase: true); return; }
        bool any = false;
        foreach (var state in _scales.Values)
            if (state.IsBusy) { ApplyScale(state); if (state.IsBusy) any = true; }
        if (_capBloomActive)
        {
            double t = BeatLoop.Time.GetElapsedTime(_capBloomStartTicks).TotalSeconds;
            double riseStart = CapFillSeconds * 0.8, peakAt = riseStart + _capBloomRiseSeconds, endAt = peakAt + CapBloomFadeSeconds;
            if (t <= riseStart) CapBloom.Opacity = 0;
            else if (t < peakAt) CapBloom.Opacity = Math.Clamp((t - riseStart) / _capBloomRiseSeconds, 0, 1);
            else if (t < endAt) CapBloom.Opacity = Math.Clamp(1 - (t - peakAt) / CapBloomFadeSeconds, 0, 1);
            else { CapBloom.Opacity = 0; _capBloomActive = false; }
            if (_capBloomActive) any = true;
        }
        if (!any) _fxBeat?.Stop();
    }

    private static void ApplyScale(ScaleState state)
    {
        double baseScale = state.BaseTarget;
        if (state.BaseActive)
        {
            double u = Math.Clamp(BeatLoop.Time.GetElapsedTime(state.StartTicks).TotalSeconds / state.Dur, 0, 1);
            baseScale = state.From + (state.To - state.From) * (1 - (1 - u) * (1 - u));
            if (u >= 1) { state.BaseActive = false; baseScale = state.To; }
        }
        double popFactor = 1.0;
        if (state.PopActive)
        {
            double u = Math.Clamp(BeatLoop.Time.GetElapsedTime(state.PopStartTicks).TotalSeconds / PopSeconds, 0, 1);
            if (u < 0.35) { double v = u / 0.35; popFactor = 1 + (state.PopPeak - 1) * (1 - (1 - v) * (1 - v)); }
            else { double v = (u - 0.35) / 0.65; popFactor = state.PopPeak + (1 - state.PopPeak) * (v < 0.5 ? 2 * v * v : 1 - 2 * (1 - v) * (1 - v)); }
            if (u >= 1) { state.PopActive = false; popFactor = 1.0; }
        }
        state.Scale.ScaleX = state.Scale.ScaleY = baseScale * popFactor;
    }

    private void MaybeStopFxBeat() { if (!_capBloomActive && !_scales.Values.Any(s => s.IsBusy)) _fxBeat?.Stop(); }

    private void StopInteractionFx(bool resetBase)
    {
        _fxBeat?.Stop();
        _capBloomActive = false;
        CapBloom.Opacity = 0;
        foreach (var state in _scales.Values)
        {
            state.BaseActive = state.PopActive = false;
            if (resetBase) state.BaseTarget = 1.0;
            state.Scale.ScaleX = state.Scale.ScaleY = state.BaseTarget;
        }
    }

    private ScaleState? GetOrCreateScale(Control element) =>
        _scales.TryGetValue(element, out var existing) ? existing
        : EnsureScale(element) is { } scale ? (_scales[element] = new ScaleState { Scale = scale }) : null;

    private static ScaleTransform? EnsureScale(Control element)
    {
        element.RenderTransformOrigin = RelativePoint.Center;
        switch (element.RenderTransform)
        {
            case ScaleTransform s: return s;
            case TransformGroup g:
                if (g.Children.OfType<ScaleTransform>().FirstOrDefault() is { } found) return found;
                var added = new ScaleTransform(1, 1); g.Children.Insert(0, added); return added;
            case null:
                var fresh = new ScaleTransform(1, 1); element.RenderTransform = fresh; return fresh;
            case TranslateTransform t:
                var pair = new ScaleTransform(1, 1); element.RenderTransform = new TransformGroup { Children = { pair, t } }; return pair;
            default: return null;
        }
    }
}
