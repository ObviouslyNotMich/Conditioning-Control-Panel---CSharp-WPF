using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ConditioningControlPanel;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.Fyp;
using ConditioningControlPanel.Services.Fyp.Online;
using Xunit;
namespace CCP.Core.Tests;
[Collection(SessionStatics.Name)]
public sealed class WallpaperRemotePoolTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("ccp-wp-remote-").FullName;
    private readonly string _localDir, _tempDir, _cacheDir, _neutralDir;
    private readonly (string Folder, string Original, string Source, bool RemoteConsent, bool FypConsent, int Ratio) _saved;
    public WallpaperRemotePoolTests()
    {
        _localDir = Directory.CreateDirectory(Path.Combine(_root, "local")).FullName;
        _tempDir = Directory.CreateDirectory(Path.Combine(_root, "temp")).FullName;
        _cacheDir = Directory.CreateDirectory(Path.Combine(_root, "cache")).FullName;
        _neutralDir = Directory.CreateDirectory(Path.Combine(_root, "neutral")).FullName;
        var s = CoreSettings.Current;
        _saved = (s.WallpaperSourceFolder, s.WallpaperOriginalPath, s.MediaSource, s.RemoteMediaConsented, s.FypOnlineConsented, s.RemoteMediaRatio);
        (s.WallpaperSourceFolder, s.WallpaperOriginalPath, s.MediaSource, s.RemoteMediaConsented, s.FypOnlineConsented, s.RemoteMediaRatio) = (_localDir, "", "local", false, false, 50);
    }
    public void Dispose()
    {
        var s = CoreSettings.Current;
        (s.WallpaperSourceFolder, s.WallpaperOriginalPath, s.MediaSource, s.RemoteMediaConsented, s.FypOnlineConsented, s.RemoteMediaRatio) = _saved;
        try { Directory.Delete(_root, recursive: true); } catch { }
    }
    private sealed class Desktop : IWallpaperPlatform
    {
        public string? Original = "original";
        public bool RestoreSucceeds = true;
        public Func<string, bool>? ApplyPredicate;
        public List<string> Applied = new(), Restored = new();
        public string? Capture() => Original;
        public bool Apply(string path) { if (ApplyPredicate != null && !ApplyPredicate(path)) return false; Applied.Add(path); return true; }
        public bool Restore(string snapshot) { Restored.Add(snapshot); return RestoreSucceeds; }
    }
    private static FypAssetManifest.Entry RemoteEntry(string id, string url, string type = "image") =>
        new() { Id = id, Url = url, Type = type, Origin = RemoteMediaFormats.OriginOnline };
    private string WriteCacheFile(string name, DateTime? bornUtc = null)
    {
        var path = Path.Combine(_cacheDir, name);
        File.WriteAllBytes(path, [0xFF, 0xD8, 0xFF, 0xD9]);
        if (bornUtc != null) ScrolllerDiskCache.StampBorn(path, bornUtc.Value);
        return path;
    }
    private WallpaperHost NewHost(Desktop desktop, Action? offer = null) =>
        new(desktop, offer) { TempDirectory = () => _tempDir, NeutralFallbackDir = () => _neutralDir };
    private static Task<(List<FypAssetManifest.Entry>, string?)> Batch(params FypAssetManifest.Entry[] entries) =>
        Task.FromResult((entries.ToList(), (string?)null));

    [Fact]
    public async Task RemotePool_RequiresConsentAndNonLocalSource()
    {
        var s = CoreSettings.Current;
        int fetches = 0, offers = 0;
        var desktop = new Desktop();
        var host = NewHost(desktop, () => offers++);
        host.FetchRemote = _ => { fetches++; return Task.FromResult((new List<FypAssetManifest.Entry>(), (string?)null)); };
        s.MediaSource = "online";
        Assert.False(await host.ShuffleAsync());
        await host.RemoteFillTask;
        Assert.True(fetches == 0 && offers == 1);
        (s.MediaSource, s.RemoteMediaConsented) = ("local", true);
        Assert.False(await host.ShuffleAsync());
        await host.RemoteFillTask;
        Assert.True(fetches == 0 && desktop.Applied.Count == 0);
    }

    [Fact]
    public async Task RemotePool_FiltersNonWallpaperFormatsMaterializesRetriesOnceAndCleansUpOnShutdown()
    {
        var s = CoreSettings.Current;
        (s.MediaSource, s.RemoteMediaConsented) = ("online", true);
        var (cachedA, cachedB) = (WriteCacheFile("a.jpg"), WriteCacheFile("b.png"));
        var downloaded = new List<string>();
        var offers = 0;
        var desktop = new Desktop();
        var host = NewHost(desktop, () => offers++);
        host.FetchRemote = _ => Task.FromResult((new List<FypAssetManifest.Entry>
        {
            RemoteEntry("scrolller/test/webp1", "https://cdn.scrolller.com/x.webp"),
            RemoteEntry("scrolller/test/vid1", "https://cdn.scrolller.com/x.mp4", "video"),
            RemoteEntry("scrolller/test/pic1", "https://cdn.scrolller.com/a.jpg?sig=1"),
            RemoteEntry("scrolller/test/pic2", "https://cdn.scrolller.com/b.png"),
        }, (string?)null));
        host.DownloadRemote = (url, _, _) => { downloaded.Add(url); return Task.FromResult<string?>(url.Contains("a.jpg") ? cachedA : cachedB); };

        Assert.False(await host.ShuffleAsync());
        Assert.Equal(1, offers);
        await host.RemoteFillTask; await host.WhenIdle;
        Assert.Equal(2, downloaded.Count);
        Assert.DoesNotContain(downloaded, u => u.Contains(".webp"));
        Assert.Equal(2, Directory.GetFiles(_tempDir, ScrolllerDiskCache.TempPrefix + "*").Length);
        Assert.True(host.IsActive && desktop.Applied.Count == 1 && ScrolllerCreditRules.IsScrolllerMedia(desktop.Applied[0]) && s.WallpaperOriginalPath == "original");

        Assert.True(await host.ShuffleAsync());
        Assert.True(desktop.Applied.Count == 2 && desktop.Applied[0] != desktop.Applied[1]);
        Assert.True(await host.ShutdownAsync());
        Assert.True(!host.IsActive && s.WallpaperOriginalPath == "");
        Assert.Equal(["original"], desktop.Restored);
        Assert.Empty(Directory.GetFiles(_tempDir));
    }

    [Fact]
    public async Task RemotePool_DeferredRetryCancelledByPanicOrDeactivate()
    {
        (CoreSettings.Current.MediaSource, CoreSettings.Current.FypOnlineConsented) = ("online", true);
        var cached = WriteCacheFile("late.jpg");
        var gate = new TaskCompletionSource<(List<FypAssetManifest.Entry>, string?)>(TaskCreationOptions.RunContinuationsAsynchronously);
        var desktop = new Desktop();
        var host = NewHost(desktop);
        host.FetchRemote = _ => gate.Task;
        host.DownloadRemote = (_, _, _) => Task.FromResult<string?>(cached);

        Assert.False(await host.ShuffleAsync());
        Assert.True(await host.DeactivateAsync());
        gate.SetResult(([RemoteEntry("scrolller/test/late", "https://cdn.scrolller.com/late.jpg")], null));
        await host.RemoteFillTask; await host.WhenIdle;
        Assert.True(!host.IsActive && desktop.Applied.Count == 0);
        Assert.True(await host.ShutdownAsync());
        Assert.Empty(Directory.GetFiles(_tempDir));
    }

    [Fact]
    public async Task RemotePool_MixedHonorsRatioAndFallsBackToLocalOnRemoteError()
    {
        var s = CoreSettings.Current;
        var localImg = Path.Combine(_localDir, "local.png");
        File.WriteAllText(localImg, "local");
        var cached = WriteCacheFile("remote.jpg");
        var desktop = new Desktop();
        var host = NewHost(desktop);
        host.FetchRemote = _ => Batch(RemoteEntry("scrolller/test/r1", "https://cdn.scrolller.com/remote.jpg"));
        host.DownloadRemote = (_, _, _) => Task.FromResult<string?>(cached);

        (s.MediaSource, s.RemoteMediaConsented, s.RemoteMediaRatio) = ("mixed", true, 100);
        Assert.True(await host.ShuffleAsync());
        Assert.Equal(localImg, desktop.Applied[0]);
        await host.RemoteFillTask;
        Assert.True(await host.ShuffleAsync() && ScrolllerCreditRules.IsScrolllerMedia(desktop.Applied[1]));
        s.RemoteMediaRatio = 0;
        Assert.True(await host.ShuffleAsync() && desktop.Applied[2] == localImg);
        Assert.True(await host.ShutdownAsync());
        Assert.Empty(Directory.GetFiles(_tempDir));

        var desktop2 = new Desktop();
        var host2 = NewHost(desktop2);
        host2.FetchRemote = _ => Task.FromResult((new List<FypAssetManifest.Entry>(), (string?)"down"));
        s.MediaSource = "online";
        Assert.True(await host2.ShuffleAsync());
        await host2.RemoteFillTask;
        Assert.Equal(localImg, desktop2.Applied[0]);
        Assert.True(await host2.ShutdownAsync());
    }

    [Fact]
    public async Task NeutralCover_ReplacesRemoteWallpaperWhenOriginalCannotBeRestored()
    {
        var s = CoreSettings.Current;
        (s.MediaSource, s.RemoteMediaConsented) = ("online", true);
        var cached = WriteCacheFile("remote.jpg");
        var desktop = new Desktop { RestoreSucceeds = false };
        var host = NewHost(desktop);
        host.FetchRemote = _ => Batch(RemoteEntry("scrolller/test/r1", "https://cdn.scrolller.com/remote.jpg"));
        host.DownloadRemote = (_, _, _) => Task.FromResult<string?>(cached);

        Assert.False(await host.ShuffleAsync());
        await host.RemoteFillTask; await host.WhenIdle;
        Assert.True(host.IsActive && await host.DeactivateAsync() && !host.IsActive && s.WallpaperOriginalPath == "");
        var neutral = desktop.Applied[1];
        Assert.Equal(Path.Combine(_neutralDir, "wallpaper-neutral.bmp"), neutral);
        var bytes = File.ReadAllBytes(neutral);
        Assert.True(bytes[0] == (byte)'B' && bytes[1] == (byte)'M' && bytes.Length == 54 + 16 * 16 * 3 && BitConverter.ToInt32(bytes, 2) == bytes.Length);
        var padded = WallpaperHost.SolidBmp(5, 2, 1, 2, 3);
        Assert.True(padded.Length == 54 + 16 * 2 && padded[54] == 3 && padded[56] == 1);
        Assert.Null(WallpaperHost.NeutralWallpaperPath(null, null));
        Assert.True(await host.ShutdownAsync() && File.Exists(neutral));
        Assert.Empty(Directory.GetFiles(_tempDir));
    }

    [Fact]
    public async Task EnforceRemoteMaxAge_RotatesExpiredDeletesTempAndOffSwitchRestoresDesktop()
    {
        (CoreSettings.Current.MediaSource, CoreSettings.Current.RemoteMediaConsented) = ("online", true);
        var now = DateTime.UtcNow;
        var (oldCached, freshCached) = (WriteCacheFile("old.jpg", now - TimeSpan.FromHours(25)), WriteCacheFile("fresh.jpg", now - TimeSpan.FromHours(1)));
        var desktop = new Desktop();
        var host = NewHost(desktop);
        host.UtcNow = () => now;
        host.FetchRemote = _ => Batch(RemoteEntry("scrolller/test/old", "https://cdn.scrolller.com/old.jpg"), RemoteEntry("scrolller/test/fresh", "https://cdn.scrolller.com/fresh.jpg"));
        host.DownloadRemote = (url, _, _) => Task.FromResult<string?>(url.Contains("old") ? oldCached : freshCached);

        Assert.False(await host.ShuffleAsync());
        await host.RemoteFillTask; await host.WhenIdle;
        Assert.Equal(1, await host.EnforceRemoteMaxAgeAsync(all: false));
        var remaining = Directory.GetFiles(_tempDir, ScrolllerDiskCache.TempPrefix + "*");
        Assert.Single(remaining);
        Assert.Equal(remaining[0], desktop.Applied.Last());

        Assert.Equal(1, await host.EnforceRemoteMaxAgeAsync(all: true));
        Assert.False(host.IsActive);
        Assert.Equal(["original"], desktop.Restored);
        Assert.Empty(Directory.GetFiles(_tempDir));
    }

    [Fact]
    public async Task OffSwitchAndShutdown_DeleteInFlightDownloads_AndFailedLocalRotationAppliesNeutralCover()
    {
        var s = CoreSettings.Current;
        (s.MediaSource, s.RemoteMediaConsented) = ("online", true);
        var cached = WriteCacheFile("inflight.jpg");
        var started1 = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var gate1 = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var desktop = new Desktop();
        var host = NewHost(desktop);
        host.FetchRemote = _ => Batch(RemoteEntry("scrolller/test/in", "https://cdn.scrolller.com/inflight.jpg"));
        host.DownloadRemote = (_, _, _) => { started1.TrySetResult(); return gate1.Task; };

        // 1. Off-switch (EnforceRemoteMaxAgeAsync(all: true)) discards in-flight downloads and cancels retry.
        Assert.False(await host.ShuffleAsync());
        await started1.Task;
        Assert.Equal(0, await host.EnforceRemoteMaxAgeAsync(all: true));
        gate1.SetResult(cached);
        await host.RemoteFillTask; await host.WhenIdle;
        Assert.True(!host.IsActive && desktop.Applied.Count == 0 && Directory.GetFiles(_tempDir).Length == 0);

        // 2. Failed remote -> local rotation with deleted original still applies neutral cover before deleting remote temp.
        var local = Path.Combine(_localDir, "local.jpg");
        File.WriteAllBytes(local, [0xFF, 0xD8, 0xFF, 0xD9]);
        host.DownloadRemote = (_, _, _) => Task.FromResult<string?>(cached);
        s.WallpaperSourceFolder = Directory.CreateDirectory(Path.Combine(_root, "empty2")).FullName;
        Assert.False(await host.ShuffleAsync());
        await host.RemoteFillTask; await host.WhenIdle;
        Assert.True(host.IsActive && desktop.Applied.Count == 1);
        s.WallpaperSourceFolder = _localDir;
        desktop.RestoreSucceeds = false;
        desktop.ApplyPredicate = p => !string.Equals(p, local, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(1, await host.EnforceRemoteMaxAgeAsync(all: true));
        Assert.False(host.IsActive);
        Assert.Equal(Path.Combine(_neutralDir, "wallpaper-neutral.bmp"), desktop.Applied.Last());
        Assert.Empty(Directory.GetFiles(_tempDir));

        // 3. Shutdown deletes in-flight remote files that land after close.
        var started2 = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var gate2 = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var desktop2 = new Desktop();
        var host2 = NewHost(desktop2);
        host2.FetchRemote = _ => Batch(RemoteEntry("scrolller/test/in2", "https://cdn.scrolller.com/inflight.jpg"));
        host2.DownloadRemote = (_, _, _) => { started2.TrySetResult(); return gate2.Task; };
        s.WallpaperSourceFolder = Path.Combine(_root, "empty2");
        Assert.False(await host2.ShuffleAsync());
        await started2.Task;
        Assert.True(await host2.ShutdownAsync());
        gate2.SetResult(cached);
        await host2.RemoteFillTask; await host2.WhenIdle;
        Assert.True(!host2.IsActive && desktop2.Applied.Count == 0 && Directory.GetFiles(_tempDir).Length == 0);
    }
}
