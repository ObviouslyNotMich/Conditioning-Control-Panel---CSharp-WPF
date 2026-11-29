using System;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using ConditioningControlPanel.Services.Video.Floating;

namespace ConditioningControlPanel.Avalonia.Views.Overlays;

/// <summary>Floating window veil/reveal and vanish clip animation (WPF FloatingSpawnLook: 260 ms grow from 0.7, 180 ms shrink to 0).</summary>
internal sealed class FloatingVideoReveal
{
    private readonly Window _window;
    private readonly Action<bool>? _holdAudio;
    private bool _presented, _closed;
    private DispatcherTimer? _anim;
    private Action? _animDone;

    public FloatingVideoReveal(Window window, Action<bool>? holdAudio = null)
    {
        (_window, _holdAudio) = (window, holdAudio);
        _holdAudio?.Invoke(true);
        _window.Closed += (_, _) => StopAnimation(runDone: _closed);
    }

    public void Present(bool animate = false, Action? revealed = null)
    {
        if (_closed || _presented) { if (!_closed) revealed?.Invoke(); return; }
        _presented = true;
        if (animate) ApplyClip(FloatingSpawnLook.RevealScale(0));
        else if (_window.Content is Control f) f.Clip = null;
        _window.Show();
        if (!_closed) _holdAudio?.Invoke(false);
        if (_closed) return;
        if (!animate) { revealed?.Invoke(); return; }
        StartAnimation(FloatingSpawnLook.RevealMs, FloatingSpawnLook.RevealScale, () =>
        {
            if (_closed) return;
            if (_window.Content is Control f) f.Clip = null;
            revealed?.Invoke();
        });
    }

    public void Vanish(bool animate, Action done)
    {
        if (_closed || !animate || !_presented) { Cancel(); done(); return; }
        _closed = true;
        StopAnimation(runDone: false);
        _holdAudio?.Invoke(true);
        StartAnimation(FloatingSpawnLook.VanishMs, FloatingSpawnLook.VanishScale, done);
    }

    public void Cancel() { _closed = true; StopAnimation(runDone: false); _holdAudio?.Invoke(true); }
    public void Close() { Cancel(); _window.Close(); }

    private void StartAnimation(int durationMs, Func<double, double> scaleAt, Action done)
    {
        StopAnimation(runDone: false);
        var sw = Stopwatch.StartNew();
        _animDone = done;
        var timer = _anim = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(16) };
        timer.Tick += (_, _) =>
        {
            if (!ReferenceEquals(_anim, timer)) { timer.Stop(); return; }
            var elapsed = sw.Elapsed.TotalMilliseconds;
            ApplyClip(scaleAt(elapsed));
            if (elapsed >= durationMs) StopAnimation(runDone: true);
        };
        ApplyClip(scaleAt(0));
        timer.Start();
    }

    private void StopAnimation(bool runDone)
    {
        var (timer, done) = (_anim, _animDone);
        (_anim, _animDone) = (null, null);
        timer?.Stop();
        if (runDone) done?.Invoke();
    }

    private void ApplyClip(double scale)
    {
        if (_window.Content is not Control frame) return;
        var w = frame.Bounds.Width > 0 ? frame.Bounds.Width : (!double.IsNaN(_window.Width) && _window.Width > 0 ? _window.Width : 0);
        var h = frame.Bounds.Height > 0 ? frame.Bounds.Height : (!double.IsNaN(_window.Height) && _window.Height > 0 ? _window.Height : 0);
        if (w <= 0 || h <= 0) return;
        var (l, t, r, b) = FloatingSpawnLook.Visible((int)Math.Round(w), (int)Math.Round(h), scale);
        frame.Clip = new RectangleGeometry { Rect = new Rect(l, t, Math.Max(0, r - l), Math.Max(0, b - t)), RadiusX = 10, RadiusY = 10 };
    }
}
