using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Avalonia.Threading;
using ConditioningControlPanel.Avalonia.Views.Overlays;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.EmiDesk;
using ConditioningControlPanel.Services.Safety;
using Serilog;

namespace ConditioningControlPanel.Avalonia.Views.Windows.EmiDesk;

// WPF Services/EmiDesk/EmiOffers.cs:42,267,414-511,536,581-711. Unsupported effects stay infeasible.
internal static class EmiOffers
{
    private static readonly string[] VideoExts = { ".mp4", ".webm", ".mkv", ".avi", ".mov", ".wmv", ".m4v" };
    private static readonly Random Rng = new();
    private static MandatoryVideoScheduler? _ownedVideo;
    internal static Action<string, object?> FireMoment = (moment, ctx) => EmiDeskService.Instance.Fire(moment, ctx);

    internal static List<string> Videos()
    {
        try
        {
            var dir = Path.Combine(CorePaths.EffectiveAssets, "videos");
            return Directory.Exists(dir)
                ? Directory.EnumerateFiles(dir, "*.*", SearchOption.AllDirectories)
                    .Where(f => VideoExts.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase))
                    .Take(4000).ToList()
                : new();
        }
        catch (Exception ex) { Log.Debug(ex, "[EmiDesk] video scan failed"); return new(); }
    }

    internal static bool HasImages() => EmiGifRain.Images().Count > 0;
    internal static bool HasVideos() => Videos().Count > 0;
    internal static string? RandomVideo() { var all = Videos(); return all.Count == 0 ? null : all[Rng.Next(all.Count)]; }

    internal static List<string> RandomImages(int n)
    {
        var all = EmiGifRain.Images();
        var picks = new List<string>(Math.Min(n, all.Count));
        var used = new HashSet<int>();
        for (int guard = 0; picks.Count < n && used.Count < all.Count && guard < n * 8; guard++)
        {
            int i = Rng.Next(all.Count);
            if (used.Add(i)) picks.Add(all[i]);
        }
        return picks;
    }

    internal static string DisplayName(string? path)
    {
        try
        {
            var n = Path.GetFileNameWithoutExtension(path);
            if (string.IsNullOrWhiteSpace(n)) return "that one";
            n = n.Replace('_', ' ').Replace('-', ' ').Trim();
            if (n.Length > 28) n = n.Substring(0, 28).Trim();
            return n.Length == 0 ? "that one" : n.ToLowerInvariant();
        }
        catch { return "that one"; }
    }

    internal static object VideoCtx(string? path, bool fromAsk)
    {
        int? minutes = null;
        try
        {
            var secs = string.IsNullOrEmpty(path) ? null : MandatoryVideoOverlay.TryCachedLengthOf(path);
            if (secs is > 0) minutes = Math.Max(1, (int)Math.Ceiling(secs.Value / 60.0));
        }
        catch (Exception ex) { Log.Debug(ex, "[EmiDesk] video duration probe failed"); }
        var target = DisplayName(path);
        return minutes.HasValue ? new { target, minutes = minutes.Value, fromAsk } : (object)new { target, fromAsk };
    }

    internal static bool EffectFeasible(string? effect)
    {
        if (string.IsNullOrWhiteSpace(effect)) return false;
        var e = effect.Trim();
        var desk = EmiDeskService.Instance;
        if (e.StartsWith("open:", StringComparison.OrdinalIgnoreCase)) return desk.IsTargetAvailable(e.Substring(5));
        if (e.StartsWith("pinTop:", StringComparison.OrdinalIgnoreCase))
        {
            var id = e.Substring(7);
            return desk.IsTargetAvailable(id) && !EmiState.Current.Pins.Contains(id, StringComparer.OrdinalIgnoreCase);
        }
        return e.ToLowerInvariant() switch
        {
            "none" or "spiral" => true,
            "video" => HasVideos(),
            "burst" or "rain" => HasImages(),
            "bedtime" => !EmiLineEngine.BedtimeSet,
            _ => false
        };
    }

    internal static void Run(string? effect, bool fromAsk)
    {
        if (string.IsNullOrWhiteSpace(effect)) return;
        var e = effect.Trim();
        try
        {
            var desk = EmiDeskService.Instance;
            if (e.StartsWith("open:", StringComparison.OrdinalIgnoreCase)) desk.OpenTarget(e.Substring(5));
            else if (e.StartsWith("pinTop:", StringComparison.OrdinalIgnoreCase)) desk.PinTop(e.Substring(7));
            else if (e.Equals("spiral", StringComparison.OrdinalIgnoreCase)) FireSpiral(fromAsk, desk.Window);
            else if (e.Equals("video", StringComparison.OrdinalIgnoreCase)) FireVideo(fromAsk, host: desk.Window);
            else if (e.Equals("burst", StringComparison.OrdinalIgnoreCase)) FireBurst(fromAsk, desk.Window);
            else if (e.Equals("rain", StringComparison.OrdinalIgnoreCase)) FireRain(fromAsk, desk.Window);
            else if (e.Equals("bedtime", StringComparison.OrdinalIgnoreCase))
            {
                var now = DateTime.Now;
                var six = now.Date.AddHours(6);
                if (now >= six) six = six.AddDays(1);
                EmiState.Current.BedtimeUntil = six.ToUniversalTime();
                EmiState.SaveSoon();
                FireMoment("bedtimeSet", new { fromAsk });
            }
        }
        catch (Exception ex) { Log.Warning(ex, "[EmiDesk] effect {Effect} failed", e); }
    }

    internal static void FireSpiral(bool fromAsk, EmiDeskWindow? host = null)
    {
        try
        {
            if (PanicAftermath.TriggersSilenced()) return;
            var win = host ?? EmiDeskService.Instance.Window;
            if (win == null) return;
            EmiDeskWindow.GlassSpiralEffect(win);
            FireMoment("effectFired", new { channel = "spiral", fromAsk });
        }
        catch (Exception ex) { Log.Warning(ex, "[EmiDesk] spiral effect failed"); }
    }

    internal static void FireVideo(bool fromAsk, string? specificPath = null, EmiDeskWindow? host = null)
    {
        try
        {
            if (PanicAftermath.TriggersSilenced()) return;
            var path = !string.IsNullOrEmpty(specificPath) && File.Exists(specificPath) ? specificPath : RandomVideo();
            if (path == null) return;
            var video = CoreEngine.Video;
            if (video?.Trigger(strictOverride: false, path: path) == true) WatchVideoEnd(video);
            ReassertTopmost(host ?? EmiDeskService.Instance.Window);
            FireMoment("effectFired", new { channel = "video", fromAsk });
            FireMoment("videoRunning", VideoCtx(path, fromAsk));
        }
        catch (Exception ex) { Log.Warning(ex, "[EmiDesk] video effect failed"); }
    }

    internal static void FireBurst(bool fromAsk, EmiDeskWindow? host = null)
    {
        try
        {
            if (PanicAftermath.TriggersSilenced()) return;
            var win = host ?? EmiDeskService.Instance.Window;
            if (win == null) return;
            int? durationMs = CoreSettings.Current.FlashDuration > 0 ? CoreSettings.Current.FlashDuration * 1000 : null;
            FlashOverlay.TriggerOnce(win, amount: 4, durationMs: durationMs, size: null, ambient: false, suppressHaptic: true);
            FireMoment("effectFired", new { channel = "burst", fromAsk });
        }
        catch (Exception ex) { Log.Warning(ex, "[EmiDesk] burst effect failed"); }
    }

    internal static void FireRain(bool fromAsk, EmiDeskWindow? host = null)
    {
        try
        {
            if (PanicAftermath.TriggersSilenced()) return;
            if (EmiGifRain.Start(host ?? EmiDeskService.Instance.Window))
                FireMoment("effectFired", new { channel = "rain", fromAsk });
        }
        catch (Exception ex) { Log.Warning(ex, "[EmiDesk] rain effect failed"); }
    }

    internal static void ClearVideoOwnership()
    {
        var video = Interlocked.Exchange(ref _ownedVideo, null);
        if (video != null) video.VideoEnded -= OnOwnedVideoEnded;
    }

    private static void WatchVideoEnd(MandatoryVideoScheduler video)
    {
        var prev = Interlocked.Exchange(ref _ownedVideo, video);
        if (prev != null) prev.VideoEnded -= OnOwnedVideoEnded;
        video.VideoEnded += OnOwnedVideoEnded;
    }

    private static void OnOwnedVideoEnded()
    {
        ClearVideoOwnership();
        if (!PanicAftermath.TriggersSilenced())
            Dispatcher.UIThread.Post(() => FireMoment("videoEnded", null));
    }

    private static void ReassertTopmost(EmiDeskWindow? win)
    {
        if (win == null) return;
        Dispatcher.UIThread.Post(() => { if (win.IsVisible) { win.Topmost = false; win.Topmost = true; } }, DispatcherPriority.Background);
    }
}
