// WPF AvatarTube/AvatarTubeWindow.Windowing.cs:1771-1899: the warden's physical-pixel movement.
using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Threading;
using ConditioningControlPanel.Avalonia.Platform;

namespace ConditioningControlPanel.Avalonia.Views.AvatarTube;

public partial class AvatarTubeWindow
{
    private PixelPoint? _possessionHome;
    private bool _possessionWasAttached;
    private int _possessionEpoch;

    internal bool? PossessionMoveSupportedOverride { get; set; }
    internal static int GlideStepMs = 28;

    private bool CanMoveBase => IsVisible && CoreSettings.Current.AvatarEnabled
        && !_hiddenForChaos
        && !IsCompanionBusy(0)
        && (PossessionMoveSupportedOverride ?? (X11Overlay.BackendOf(TryGetPlatformHandle()) is OverlayBackend.X11 or OverlayBackend.Win32));

    // Native Wayland does not allow clients to position their windows. Unknown backends are unsafe too.
    public bool CanPerformPossessionMove => CanMoveBase && !Overlays.BubbleOverlay.IsAvatarEggActive;

    /// <summary>WPF Windowing.cs:1703: companion can run the bubble-pop easter egg when enabled, visible,
    /// not hidden for chaos, not mid-conversation, and not already gliding on a warden verb.</summary>
    public bool CanPerformBubbleEgg => CanMoveBase && _possessionHome == null && !Overlays.BubbleOverlay.IsAvatarEggActive;

    internal static PixelPoint ClampPossessionPoint(PixelPoint point, PixelSize size, PixelRect work) => new(
        Math.Clamp(point.X, work.X, Math.Max(work.X, work.Right - size.Width)),
        Math.Clamp(point.Y, work.Y, Math.Max(work.Y, work.Bottom - size.Height)));

    internal static PixelPoint PossessionRectPoint(PixelRect target, PixelSize size, PixelRect work)
    {
        var cx = target.X + target.Width / 2;
        var cy = target.Y + target.Height / 2;
        return ClampPossessionPoint(new PixelPoint(cx > work.X + work.Width / 2
            ? target.X - 20 - size.Width : target.Right + 20, cy - size.Height / 2), size, work);
    }

    /// <summary>WPF Windowing.cs:1727-1736: sit 24 px beside the bubble on whichever half has more room,
    /// vertically centred on it, clamped to the screen's working area.</summary>
    internal static PixelPoint BubbleEggPoint(PixelPoint centerPx, double radiusPx, PixelSize size, PixelRect work)
    {
        const int gap = 24;
        bool placeLeft = centerPx.X > work.X + work.Width / 2.0;
        int targetX = placeLeft
            ? (int)(centerPx.X - radiusPx - gap - size.Width)
            : (int)(centerPx.X + radiusPx + gap);
        int targetY = (int)(centerPx.Y - size.Height / 2.0);
        return ClampPossessionPoint(new PixelPoint(targetX, targetY), size, work);
    }

    /// <summary>WPF Windowing.cs:1712: glide beside a bubble (physical-px centre + pop radius).</summary>
    public async Task GlideToBubbleAsync(PixelPoint centerPx, double radiusPx, CancellationToken ct)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            await Dispatcher.UIThread.InvokeAsync(() => GlideToBubbleAsync(centerPx, radiusPx, ct));
            return;
        }
        var screen = Screens.ScreenFromPoint(centerPx) ?? Screens.Primary;
        var work = screen?.WorkingArea ?? (PossessionMoveSupportedOverride == true ? new PixelRect(0, 0, 1920, 1080) : default);
        if (work.Width <= 0 || work.Height <= 0) return;
        await GlidePossessionAsync(BubbleEggPoint(centerPx, radiusPx, TubePixelSize, work), ct, allowDuringEgg: true);
    }

    /// <summary>WPF Windowing.cs:1743: re-attach if it was attached, else glide back to captured floating coords.</summary>
    public Task ReturnFromBubbleAsync(CancellationToken ct) => ReturnHomeAsync(ct);

    public async Task GlideToScreenRectAsync(PixelRect rect, CancellationToken ct)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            await Dispatcher.UIThread.InvokeAsync(() => GlideToScreenRectAsync(rect, ct));
            return;
        }
        var centre = new PixelPoint(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);
        var screen = Screens.ScreenFromPoint(centre) ?? Screens.Primary;
        if (screen != null) await GlidePossessionAsync(
            PossessionRectPoint(rect, TubePixelSize, screen.WorkingArea), ct);
    }

    public async Task GlideToScreenPointAsync(PixelPoint point, CancellationToken ct, bool clampToWorkArea = true)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            await Dispatcher.UIThread.InvokeAsync(() => GlideToScreenPointAsync(point, ct, clampToWorkArea));
            return;
        }
        if (clampToWorkArea)
        {
            var screen = Screens.ScreenFromPoint(point) ?? Screens.Primary;
            if (screen == null) return;
            point = ClampPossessionPoint(point, TubePixelSize, screen.WorkingArea);
        }
        await GlidePossessionAsync(point, ct);
    }

    private async Task GlidePossessionAsync(PixelPoint target, CancellationToken ct, bool allowDuringEgg = false)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            await Dispatcher.UIThread.InvokeAsync(() => GlidePossessionAsync(target, ct, allowDuringEgg));
            return;
        }
        if (!(allowDuringEgg ? CanMoveBase : CanPerformPossessionMove) || ct.IsCancellationRequested) return;
        if (_possessionHome == null)
        {
            _possessionHome = Position;
            _possessionWasAttached = _isAttached;
            Topmost = true;
            ApplyBubbleStacking();
            InputRect = null;
            RequestInputShape();
        }
        await GlidePossessionStepsAsync(target, ct);
    }

    private async Task GlidePossessionStepsAsync(PixelPoint target, CancellationToken ct)
    {
        var start = Position;
        var epoch = _possessionEpoch;
        var stepMs = Math.Max(0, GlideStepMs);
        for (int i = 1; i <= 14; i++)
        {
            ct.ThrowIfCancellationRequested();
            if (epoch != _possessionEpoch) return;
            double t = i / 14.0;
            t = t < .5 ? 2 * t * t : 1 - Math.Pow(-2 * t + 2, 2) / 2;
            Position = new PixelPoint((int)Math.Round(start.X + (target.X - start.X) * t),
                (int)Math.Round(start.Y + (target.Y - start.Y) * t));
            if (stepMs > 0) await Task.Delay(stepMs, ct);
        }
    }

    // Panic and stop paths cannot wait for the detached tube's normal return glide.
    internal void StopPossessionMove()
    {
        ++_possessionEpoch;
        if (_possessionHome is not { } home) return;
        _possessionHome = null;
        Position = home;
        Topmost = !_isAttached;
        ApplyBubbleStacking();
        if (_possessionWasAttached && _parentWindow != null) UpdatePosition();
        _possessionWasAttached = false;
    }

    public async Task ReturnHomeAsync(CancellationToken ct)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            await Dispatcher.UIThread.InvokeAsync(() => ReturnHomeAsync(ct));
            return;
        }
        if (_possessionHome is not { } home) return;
        var epoch = _possessionEpoch;
        try
        {
            // As in WPF, a detached tube's homeward leg must finish even after cancellation.
            if (!_possessionWasAttached || _parentWindow == null) await GlidePossessionStepsAsync(home, CancellationToken.None);
        }
        finally
        {
            if (epoch == _possessionEpoch)
            {
                _possessionHome = null;
                Topmost = !_isAttached;
                ApplyBubbleStacking();
                if (_possessionWasAttached && _parentWindow != null) UpdatePosition();
                _possessionWasAttached = false;
            }
        }
    }
}
