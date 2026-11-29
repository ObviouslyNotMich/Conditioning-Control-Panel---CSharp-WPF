using System;
using System.Threading;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using ConditioningControlPanel.Services.EmiDesk;
using Serilog;

namespace ConditioningControlPanel.Avalonia.Views.Windows.EmiDesk;

// Held prop plate host and idle beat (WPF EmiDeskWindow.Props.cs:43-332).
public partial class EmiDeskWindow
{
    private string? _propKey;
    private string _lastPropKey = string.Empty;
    private Bitmap? _propBitmap;
    private DispatcherTimer? _propTimer;
    private CancellationTokenSource? _propAnimation;

    public bool PropUp => _propKey != null;

    private (RotateTransform? Tilt, TranslateTransform? Rise) PropTransforms() =>
        _propImage.RenderTransform is TransformGroup { Children.Count: >= 2 } tg
            ? (tg.Children[0] as RotateTransform, tg.Children[1] as TranslateTransform) : (null, null);

    private void LayoutProp()
    {
        try
        {
            var prop = EmiProps.Get(_propKey);
            if (prop == null || _propBitmap == null || _propBitmap.PixelSize.Height <= 0) return;
            double bw = _bodyWidth, bh = bw * BodyAspect;
            double aspect = (double)_propBitmap.PixelSize.Width / _propBitmap.PixelSize.Height;
            double w = prop.Sizing == EmiProps.Fit.Height ? bh * prop.Frac * aspect : bw * prop.Frac;
            double h = prop.Sizing == EmiProps.Fit.Height ? bh * prop.Frac : w / aspect;
            _propImage.Width = Math.Max(1, w); _propImage.Height = Math.Max(1, h);
            _propImage.Margin = new Thickness(0, 0, bw * (1 - EmiProps.RightFrac), bh * (1 - EmiProps.BottomFrac));
            if (PropTransforms().Tilt is { } tilt) tilt.Angle = prop.TiltDeg;
        }
        catch (Exception ex) { Log.Debug(ex, "[EmiDesk] prop layout failed for {Key}", _propKey); }
    }

    public void ShowProp(string? key, int holdMs = 0)
    {
        if (_closingForGood) return;
        var prop = EmiProps.Get(key);
        if (prop == null) return;
        try
        {
            var path = EmiProps.Path(prop.Key);
            if (path == null) return;
            var image = new Bitmap(path);
            _propTimer?.Stop(); CancelPropAnimation();
            var old = _propBitmap;
            _propBitmap = image; _propKey = prop.Key; _propImage.Source = image;
            old?.Dispose();
            LayoutProp();
            _propImage.IsVisible = true;
            RunPropRise(true);
            _propTimer ??= new DispatcherTimer();
            _propTimer.Stop();
            _propTimer.Interval = TimeSpan.FromMilliseconds(holdMs > 0 ? holdMs : EmiProps.HoldMs);
            _propTimer.Tick -= OnPropHoldOver; _propTimer.Tick += OnPropHoldOver;
            _propTimer.Start();
        }
        catch (Exception ex) { Log.Debug(ex, "[EmiDesk] ShowProp failed for {Key}", key); }
    }

    private void OnPropHoldOver(object? sender, EventArgs e) { _propTimer?.Stop(); HideProp(); }

    public void HideProp(bool animate = true)
    {
        try
        {
            _propTimer?.Stop(); CancelPropAnimation();
            bool wasUp = _propKey != null;
            _propKey = null;
            if (wasUp && animate && AliveMotionOk) RunPropRise(false); else ClearProp();
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "[EmiDesk] HideProp failed");
            try { ClearProp(); } catch (Exception inner) { Log.Debug(inner, "[EmiDesk] prop stand-down failed"); }
        }
    }

    private void CancelPropAnimation() { _propAnimation?.Cancel(); _propAnimation?.Dispose(); _propAnimation = null; }

    private void ClearProp()
    {
        if (PropTransforms().Rise is { } rise) rise.Y = 0;
        _propImage.IsVisible = false; _propImage.Source = null;
        _propBitmap?.Dispose(); _propBitmap = null;
    }

    private void RunPropRise(bool up)
    {
        try
        {
            if (PropTransforms().Rise is not { } rise || !AliveMotionOk) { if (PropTransforms().Rise is { } r) r.Y = 0; if (!up) ClearProp(); return; }
            double travel = _propImage.Height * EmiProps.RiseFrac;
            if (double.IsNaN(travel) || travel <= 0) travel = 20;
            var cts = _propAnimation = new CancellationTokenSource();
            Tween(EmiProps.RiseMs, cts.Token, p =>
            {
                rise.Y = travel * (up ? 1 - Math.Sin(p * Math.PI / 2) : 1 - Math.Cos(p * Math.PI / 2));
                if (p < 1) return;
                if (_propAnimation == cts) _propAnimation = null;
                cts.Dispose();
                if (!up && _propKey == null) ClearProp();
            });
        }
        catch (Exception ex) { Log.Debug(ex, "[EmiDesk] prop rise failed"); }
    }

    private bool RunPropBeat()
    {
        if (PropBeatOverride != null) return PropBeatOverride();
        try
        {
            if (EmiProps.All.Count == 0) return false;
            string key = _lastPropKey;
            for (int guard = 0; guard < 8 && key == _lastPropKey; guard++)
                key = EmiProps.All[AliveRng.Next(EmiProps.All.Count)].Key;
            _lastPropKey = key;
            ShowProp(key);
            if (!PropUp) return false;
            PlayChain(new EmiChain("prop", "IDLE BEAT (checks something)",
                new[] { new EmiFrame(EmiProps.Face, EmiProps.HoldMs), new EmiFrame(EmiProps.DoneFace, 420) },
                BodyFrame: "idle"), done: () => HideProp());
            Log.Debug("[EmiDesk] prop beat: {Prop}", key);
            return true;
        }
        catch (Exception ex) { Log.Debug(ex, "[EmiDesk] prop beat failed"); return false; }
    }
}
