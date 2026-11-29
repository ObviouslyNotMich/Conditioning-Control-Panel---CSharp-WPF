using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ConditioningControlPanel.Services.Fyp;
using ConditioningControlPanel.Services.Fyp.Online;
using Serilog;
namespace ConditioningControlPanel.Services;
public interface IWallpaperPlatform
{
    string? Capture();
    bool Apply(string path);
    bool Restore(string snapshot);
}
public sealed class WallpaperHost
{
    private const string RemoteConsumerId = "wallpaper";
    private const int RemotePoolTarget = 4, RemoteFetchTimeoutMs = 60000;
    private const long MaxRemoteBytes = 24L * 1024 * 1024;
    private static readonly string[] Extensions = [".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff"];
    private static readonly char[] UrlTail = ['?', '#'];
    private readonly IWallpaperPlatform _platform;
    private readonly Action? _offerRemote;
    private readonly object _gate = new(), _remoteLock = new();
    private readonly List<string> _remotePool = new();
    private Task _tail = Task.CompletedTask, _remoteFillTask = Task.CompletedTask;
    private string? _original, _current;
    private bool _closed, _remoteFillInFlight, _remoteActivationPending, _remoteRetryConsumed;
    private volatile bool _isActive;
    private int _stopGen, _pendingStopGen, _purgeGen;
    public bool IsActive => _isActive;
    public Task WhenIdle { get { lock (_gate) return _tail; } }
    internal Task RemoteFillTask { get { lock (_remoteLock) return _remoteFillTask; } }
    internal Func<CancellationToken, Task<(List<FypAssetManifest.Entry> Entries, string? Error)>> FetchRemote { get; set; } = DefaultFetchRemote;
    internal Func<string, long, CancellationToken, Task<string?>> DownloadRemote { get; set; } =
        (url, maxBytes, ct) => ScrolllerDiskCache.GetOrFetchAsync(url, null, maxBytes, ct);
    internal Func<string> TempDirectory { get; set; } = CorePaths.MediaTemp;
    internal Func<string?> NeutralFallbackDir { get; set; } = () => CorePaths.UserData;
    internal Func<DateTime> UtcNow { get; set; } = () => DateTime.UtcNow;
    public WallpaperHost(IWallpaperPlatform platform, Action? offerRemote = null)
    {
        _platform = platform;
        _offerRemote = offerRemote;
    }
    private Task<T> Queue<T>(Func<T> action, T fallback)
    {
        lock (_gate)
        {
            var next = _tail.ContinueWith(_ =>
            {
                try { return action(); }
                catch (Exception ex) { Log.Warning(ex, "Wallpaper operation failed"); return fallback; }
            }, TaskScheduler.Default);
            _tail = next;
            return next;
        }
    }
    public Task<bool> RestoreStaleAsync() => Queue(() => Restore(once: true), false);
    public Task<bool> ShuffleAsync() => Queue(() => ShuffleCore(allowRemoteFill: true), false);
    public Task<bool> DeactivateAsync()
    {
        Interlocked.Increment(ref _stopGen);
        lock (_remoteLock) { _remoteActivationPending = false; _remoteRetryConsumed = false; }
        return Queue(() => Restore(), false);
    }
    public Task<int> EnforceRemoteMaxAgeAsync(bool all = false)
    {
        if (all)
        {
            Interlocked.Increment(ref _stopGen);
            Interlocked.Increment(ref _purgeGen);
            lock (_remoteLock) { _remoteActivationPending = false; _remoteRetryConsumed = false; }
        }
        return Queue(() => EnforceRemoteMaxAgeCore(all), 0);
    }
    public Task<bool> ShutdownAsync()
    {
        Interlocked.Increment(ref _stopGen);
        Interlocked.Increment(ref _purgeGen);
        lock (_remoteLock) { _closed = true; _remoteActivationPending = false; _remoteRetryConsumed = false; }
        return Queue(() => { var ok = Restore(); ReleaseRemotePool(); return ok; }, false);
    }
    private bool ShuffleCore(bool allowRemoteFill)
    {
        if (IsClosed()) return false;
        if (!_isActive && !string.IsNullOrEmpty(CoreSettings.Current.WallpaperOriginalPath)) Restore(once: true);
        var custom = CoreSettings.Current.WallpaperSourceFolder;
        var folder = Directory.Exists(custom) ? custom : Path.Combine(CorePaths.EffectiveAssets, "wallpapers");
        var localPool = Directory.Exists(folder) ? Directory.GetFiles(folder)
            .Where(p => Extensions.Contains(Path.GetExtension(p).ToLowerInvariant())).ToArray() : [];
        var remoteEnabled = RemoteMediaEnabled();
        string[] remotePool;
        lock (_remoteLock)
        {
            if (_closed) return false;
            _remotePool.RemoveAll(p => !File.Exists(p));
            remotePool = remoteEnabled ? _remotePool.ToArray() : [];
            if (localPool.Length == 0 && remotePool.Length == 0 && allowRemoteFill && remoteEnabled && !_remoteRetryConsumed)
            {
                _remoteActivationPending = true;
                _pendingStopGen = Volatile.Read(ref _stopGen);
            }
        }
        if (allowRemoteFill && remoteEnabled) KickRemoteFill();
        if (localPool.Length == 0 && remotePool.Length == 0) { if (allowRemoteFill) _offerRemote?.Invoke(); return false; }
        if (!_isActive)
        {
            _original = _platform.Capture();
            if (string.IsNullOrWhiteSpace(_original)) return false;
            CoreSettings.Current.WallpaperOriginalPath = _original;
            CoreSettings.SaveImmediate(); // Before the first write, including crash recovery (#692).
        }
        var image = PickImage(localPool, remotePool);
        if (image == null) return false;
        var previous = _current;
        _isActive = true; // A failed write may still have changed part of the desktop.
        _current = image;
        var applied = false;
        try { applied = _platform.Apply(image); }
        finally
        {
            if (!applied)
            {
                if (ScrolllerCreditRules.IsScrolllerMedia(previous)) _current = previous;
                Restore();
            }
        }
        if (!applied) return false;
        lock (_remoteLock) { _remoteActivationPending = false; _remoteRetryConsumed = false; }
        return true;
    }
    private string? PickImage(string[] localPool, string[] remotePool)
    {
        var remoteAllowed = remotePool.Length > 0;
        var localAvailable = localPool.Length > 0;
        if (!remoteAllowed && !localAvailable) return null;
        if (remoteAllowed && localAvailable)
        {
            var source = CoreSettings.Current.MediaSource ?? "local";
            var ratio = Math.Clamp(CoreSettings.Current.RemoteMediaRatio, 0, 100);
            string PickMixed() => PickDistinct(string.Equals(source, "online", StringComparison.OrdinalIgnoreCase)
                || (string.Equals(source, "mixed", StringComparison.OrdinalIgnoreCase) && Random.Shared.Next(100) < ratio) ? remotePool : localPool);
            var picked = PickMixed();
            if (localPool.Length + remotePool.Length > 1)
                for (var attempt = 0; attempt < 8 && picked == _current; attempt++) picked = PickMixed();
            return picked;
        }
        return PickDistinct(remoteAllowed ? remotePool : localPool);
    }
    private string PickDistinct(string[] pool)
    {
        var choices = pool.Where(p => p != _current).ToArray();
        return choices.Length > 0 ? choices[Random.Shared.Next(choices.Length)] : pool[0];
    }
    private bool Restore(bool once = false)
    {
        lock (_remoteLock) { _remoteActivationPending = false; _remoteRetryConsumed = false; }
        var original = _original ?? CoreSettings.Current.WallpaperOriginalPath;
        var currentIsRemote = ScrolllerCreditRules.IsScrolllerMedia(_current);
        if (string.IsNullOrEmpty(original)) return currentIsRemote ? CoverRemoteWithNeutral(once) : true;
        var ok = _platform.Restore(original);
        if (!ok && (currentIsRemote || (once && CurrentDesktopHasRemote()))) return CoverRemoteWithNeutral(once);
        if (!ok && !once) return false; // In session: keep the breadcrumb so the next launch tries once.
        if (!ok) Log.Warning("Stale wallpaper original {Path} could not be restored; clearing it", original);
        ClearActiveState();
        return ok;
    }
    private bool CoverRemoteWithNeutral(bool once)
    {
        var neutral = NeutralWallpaperPath(null, NeutralFallbackDir());
        if (neutral != null && _platform.Apply(neutral))
        {
            Log.Warning("Original wallpaper could not be restored while an online picture was active; applied neutral cover");
            ClearActiveState();
            return true;
        }
        if (once) ClearActiveState();
        return false;
    }
    private bool CurrentDesktopHasRemote()
    {
        var current = _platform.Capture();
        return !string.IsNullOrEmpty(current) &&
            (ScrolllerCreditRules.IsScrolllerMedia(current) || current.Contains(ScrolllerDiskCache.TempPrefix, StringComparison.OrdinalIgnoreCase));
    }
    private void ClearActiveState()
    {
        CoreSettings.Current.WallpaperOriginalPath = "";
        CoreSettings.SaveImmediate();
        _original = _current = null;
        _isActive = false;
    }
    private int EnforceRemoteMaxAgeCore(bool all)
    {
        if (IsClosed()) return 0;
        List<string> stale;
        lock (_remoteLock)
        {
            var ahead = UtcNow() + ScrolllerDiskCache.SweepPeriod;
            stale = _remotePool.Where(p => all || IsExpiredCopy(p, ahead)).ToList();
            if (stale.Count > 0) _remotePool.RemoveAll(stale.Contains);
            if (all) _remoteActivationPending = false;
        }
        var current = _current;
        var onDesktop = _isActive && current != null &&
            (stale.Contains(current, StringComparer.OrdinalIgnoreCase) || (all && ScrolllerCreditRules.IsScrolllerMedia(current)));
        if (stale.Count == 0 && !onDesktop) return 0;
        if (onDesktop)
        {
            if (!ShuffleCore(allowRemoteFill: !all)) Restore();
            if (all && current != null && !stale.Contains(current, StringComparer.OrdinalIgnoreCase)) stale.Add(current);
        }
        foreach (var temp in stale) SafeRelease(temp);
        return stale.Count;
    }
    private static bool IsExpiredCopy(string path, DateTime aheadUtc)
    {
        try { return !File.Exists(path) || ScrolllerDiskCache.CopyDue(path, t => ScrolllerCacheBook.IsExpiredAt(t, aheadUtc)); }
        catch { return true; }
    }
    private void KickRemoteFill()
    {
        lock (_remoteLock)
        {
            if (_closed || _remoteFillInFlight || !RemoteMediaEnabled() || _remotePool.Count >= RemotePoolTarget) return;
            var purgeGen = Volatile.Read(ref _purgeGen);
            _remoteFillInFlight = true;
            _remoteFillTask = Task.Run(() => RunRemoteFillAsync(purgeGen));
        }
    }
    private async Task RunRemoteFillAsync(int purgeGen)
    {
        var retryGen = -1;
        try { retryGen = await FillRemotePoolAsync(purgeGen).ConfigureAwait(false); }
        catch (Exception ex) { Log.Warning("Wallpaper remote fill failed: {Error}", ex.Message); }
        finally { lock (_remoteLock) _remoteFillInFlight = false; }
        if (retryGen >= 0)
            _ = Queue(() => !IsClosed() && !_isActive && retryGen == Volatile.Read(ref _stopGen) && RemoteMediaEnabled() && ShuffleCore(allowRemoteFill: false), false);
    }
    private async Task<int> FillRemotePoolAsync(int purgeGen)
    {
        if (IsClosed() || purgeGen != Volatile.Read(ref _purgeGen) || !RemoteMediaEnabled()) return -1;
        using var cts = new CancellationTokenSource(RemoteFetchTimeoutMs);
        var (entries, error) = await FetchRemote(cts.Token).ConfigureAwait(false);
        if (error != null || entries == null || entries.Count == 0) return -1;
        int wanted;
        lock (_remoteLock) { if (_closed || purgeGen != Volatile.Read(ref _purgeGen) || !RemoteMediaEnabled()) return -1; wanted = Math.Max(0, RemotePoolTarget - _remotePool.Count); }
        if (wanted == 0) return -1;
        var materialized = new List<string>();
        foreach (var entry in entries)
        {
            if (materialized.Count >= wanted || cts.IsCancellationRequested || IsClosed() || purgeGen != Volatile.Read(ref _purgeGen) || !RemoteMediaEnabled()) break;
            if (!RemoteMediaFormats.Validate(entry, FeedMediaKind.Image, out _) || !IsWallpaperFormat(entry.Url)) continue;
            var cached = await DownloadRemote(entry.Url, MaxRemoteBytes, cts.Token).ConfigureAwait(false);
            if (string.IsNullOrEmpty(cached) || !File.Exists(cached)) continue;
            var ext = ExtensionOf(cached);
            if (!Extensions.Contains(ext)) continue;
            var temp = MaterializeTempCopy(entry.Url, cached, ext);
            if (temp != null) materialized.Add(temp);
        }
        if (materialized.Count == 0) return -1;
        var retryGen = -1;
        bool discard;
        lock (_remoteLock)
        {
            discard = _closed || purgeGen != Volatile.Read(ref _purgeGen) || !RemoteMediaEnabled();
            if (!discard)
            {
                _remotePool.AddRange(materialized);
                if (_remoteActivationPending && !_isActive && _pendingStopGen == Volatile.Read(ref _stopGen))
                {
                    _remoteActivationPending = false;
                    _remoteRetryConsumed = true;
                    retryGen = _pendingStopGen;
                }
            }
        }
        if (discard) { foreach (var temp in materialized) SafeRelease(temp); return -1; }
        return retryGen;
    }
    private string? MaterializeTempCopy(string url, string source, string ext)
    {
        string? temp = null;
        try
        {
            var dir = TempDirectory();
            Directory.CreateDirectory(dir);
            temp = Path.Combine(dir, ScrolllerDiskCache.TempPrefix + Guid.NewGuid().ToString("N") + ext);
            File.Copy(source, temp);
            ScrolllerDiskCache.StampBorn(temp, ScrolllerDiskCache.DownloadedUtcOf(url) ?? File.GetLastWriteTimeUtc(source));
            return temp;
        }
        catch (Exception ex) { SafeRelease(temp); Log.Debug("Wallpaper temp copy failed: {Error}", ex.Message); return null; }
    }
    private void ReleaseRemotePool()
    {
        List<string> toRelease;
        lock (_remoteLock) { toRelease = new List<string>(_remotePool); _remotePool.Clear(); }
        foreach (var temp in toRelease) SafeRelease(temp);
    }
    private bool IsClosed() { lock (_remoteLock) return _closed; }
    private static bool RemoteMediaEnabled()
    {
        var s = CoreSettings.Current;
        return s != null && ScrolllerPolicy.Enabled && ScrolllerCreditRules.WallpaperMediaEnabled(s.MediaSource, s.HasRemoteMediaConsent);
    }
    private static IReadOnlyList<string> RemoteChannels()
    {
        var s = CoreSettings.Current;
        return FypOnlineCoordinator.ResolveChannels(s?.FypOnlineNiches, s?.FypOnlineCustomSubs);
    }
    private static Task<(List<FypAssetManifest.Entry> Entries, string? Error)> DefaultFetchRemote(CancellationToken ct)
        => FypOnlineCoordinator.For(RemoteConsumerId, RemoteChannels, FeedMediaKind.Image).FetchBatchAsync(ct);
    private static string ExtensionOf(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return "";
        try { var cut = path.IndexOfAny(UrlTail); return Path.GetExtension(cut >= 0 ? path[..cut] : path).ToLowerInvariant(); }
        catch { return ""; }
    }
    private static bool IsWallpaperFormat(string? path) => Extensions.Contains(ExtensionOf(path));
    private static void SafeRelease(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return;
        try { if (Path.GetFileName(path).StartsWith(ScrolllerDiskCache.TempPrefix, StringComparison.OrdinalIgnoreCase) && File.Exists(path)) File.Delete(path); }
        catch (Exception ex) { Log.Debug("Wallpaper temp release failed: {Error}", ex.Message); }
    }
    internal static string? NeutralWallpaperPath(string? defaultWallpaper, string? fallbackDir)
    {
        try
        {
            if (!string.IsNullOrEmpty(defaultWallpaper) && File.Exists(defaultWallpaper)) return defaultWallpaper;
            if (string.IsNullOrEmpty(fallbackDir)) return null;
            var path = Path.Combine(fallbackDir, "wallpaper-neutral.bmp");
            if (!File.Exists(path)) { Directory.CreateDirectory(fallbackDir); File.WriteAllBytes(path, SolidBmp(16, 16, 0x22, 0x20, 0x24)); }
            return path;
        }
        catch { return null; }
    }
    internal static byte[] SolidBmp(int width, int height, byte r, byte g, byte b)
    {
        var row = (width * 3 + 3) & ~3;
        var size = 54 + row * height;
        var bmp = new byte[size];
        bmp[0] = (byte)'B'; bmp[1] = (byte)'M';
        BitConverter.GetBytes(size).CopyTo(bmp, 2);
        BitConverter.GetBytes(54).CopyTo(bmp, 10);
        BitConverter.GetBytes(40).CopyTo(bmp, 14);
        BitConverter.GetBytes(width).CopyTo(bmp, 18);
        BitConverter.GetBytes(height).CopyTo(bmp, 22);
        BitConverter.GetBytes((short)1).CopyTo(bmp, 26);
        BitConverter.GetBytes((short)24).CopyTo(bmp, 28);
        BitConverter.GetBytes(row * height).CopyTo(bmp, 34);
        for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++) { var i = 54 + y * row + x * 3; bmp[i] = b; bmp[i + 1] = g; bmp[i + 2] = r; }
        return bmp;
    }
}
