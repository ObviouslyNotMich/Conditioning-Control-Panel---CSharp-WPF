using System;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using ConditioningControlPanel.Services.Video.Floating;

namespace ConditioningControlPanel.Avalonia.Views.Overlays;

/// <summary>A floating LibVLC window has no pixels, input region or sound until reveal,
/// permitted by a copied frame or the playing timeout. Under Full motion it opens from
/// <see cref="FloatingSpawnLook.RevealFrom"/> over <see cref="FloatingSpawnLook.RevealMs"/> ms and
/// closes to 0 over <see cref="FloatingSpawnLook.VanishMs"/> ms (WPF FloatingVideoFrame.cs:273-331).</summary>
internal sealed class FloatingVideoReveal
{
    private readonly Window _window;
    private readonly Control? _visual;
    private readonly Action<bool>? _holdAudio;
    private readonly Func<double> _nowMs;
    private readonly Action<Action> _requestFrame;
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private ScaleTransform? _scale;
    private Action? _vanishDone;
    private bool _presented, _closed;
    private int _animGen;

    public FloatingVideoReveal(Window window, Action<bool>? holdAudio = null, Control? visual = null,
        Func<double>? nowMs = null, Action<Action>? requestFrame = null)
    {
        _window = window;
        _visual = visual ?? window.Content as Control;
        _holdAudio = holdAudio;
        _nowMs = nowMs ?? (() => _clock.Elapsed.TotalMilliseconds);
        _requestFrame = requestFrame ?? (tick => _window.RequestAnimationFrame(_ => tick()));
        _holdAudio?.Invoke(true);
    }

    internal double CurrentScale => _scale?.ScaleX ?? (_presented ? 1.0 : FloatingSpawnLook.RevealFrom);
    internal bool IsAnimating => _animGen > 0 && (_vanishDone != null || _scale != null);

    public void Present(bool animate = false, Action? onRevealed = null)
    {
        if (_closed || _presented) return;
        _presented = true;
        if (!animate || _visual == null)
        {
            ClearTransform();
            _window.Show();
            if (!_closed) _holdAudio?.Invoke(false);
            if (!_closed) onRevealed?.Invoke();
            return;
        }
        StartScale(FloatingSpawnLook.RevealFrom);
        _window.Show();
        if (!_closed) _holdAudio?.Invoke(false);
        if (_closed) return;
        Animate(FloatingSpawnLook.RevealMs, FloatingSpawnLook.RevealScale, () =>
        {
            ClearTransform();
            if (!_closed) onRevealed?.Invoke();
        });
    }

    /// <summary>WPF FloatingVideoFrame.Vanish (:283-289): shrink to 0 on natural end/cap when Full motion;
    /// every stop/skip/panic closes immediately. Cancel/Close also runs <paramref name="done"/> once.</summary>
    public void Vanish(bool animate, Action done)
    {
        _animGen++;
        if (_closed) { done(); return; }
        _closed = true;
        _holdAudio?.Invoke(true);
        if (!animate || !_presented || _visual == null)
        {
            ClearTransform();
            done();
            return;
        }
        _vanishDone = done;
        StartScale(1.0);
        Animate(FloatingSpawnLook.VanishMs, FloatingSpawnLook.VanishScale, FinishVanish);
    }

    /// <summary>The clip ended: never present, keep the audio held; complete any running vanish immediately.</summary>
    public void Cancel()
    {
        _closed = true;
        _animGen++;
        _holdAudio?.Invoke(true);
        FinishVanish();
    }

    public void Close()
    {
        Cancel();
        _window.Close();
    }

    private void StartScale(double scale)
    {
        if (_visual == null) return;
        _visual.RenderTransformOrigin = RelativePoint.Center;
        _scale = new ScaleTransform(scale, scale);
        _visual.RenderTransform = _scale;
    }

    private void ClearTransform()
    {
        _scale = null;
        if (_visual != null) _visual.RenderTransform = null;
    }

    private void Animate(int durationMs, Func<double, double> scaleAt, Action onDone)
    {
        var gen = ++_animGen;
        var start = _nowMs();
        void Step()
        {
            if (gen != _animGen) return;
            var elapsed = Math.Max(0, _nowMs() - start);
            var scale = scaleAt(elapsed);
            if (_scale != null) { _scale.ScaleX = scale; _scale.ScaleY = scale; }
            if (elapsed >= durationMs) onDone();
            else _requestFrame(Step);
        }
        Step();
    }

    private void FinishVanish()
    {
        var done = _vanishDone;
        _vanishDone = null;
        ClearTransform();
        done?.Invoke();
    }
}
