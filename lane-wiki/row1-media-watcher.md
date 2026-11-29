# Row 1: s12-awareness-media-watcher

- Date: 2026-11-29
- Branch: `agy/s12-awareness-media-watcher` (from `origin/sync/73-linux` `ab1886865d`)
- Pushed commit: `0fab9c5b6b56d1c9632e5e94ab93257372163b43` to `fork`
- Status: done (verified PASS, pushed)

## Key Decisions and Findings

- On 2026-11-29 at `0fab9c5b6b`, wired `App.CreateAwarenessMediaWatcher()` and `App.CreateAwarenessMediaWatcher(bool isLinux, bool sandboxed)` in `CCP.Avalonia/App.axaml.cs`, selecting `Platform.MprisMediaWatcher` only on unsandboxed Linux (`OperatingSystem.IsLinux() && !Platform.SandboxMarker.Active`).
- `Platform.SandboxMarker.Active` is preferred over raw `SandboxNet.Active` because it initializes `CorePaths.UserData` first.
- Windows returns `null` because no SMTC backend exists on `sync/73-linux`; recorded honestly in `docs/avalonia-parity.html` (`svc-media-session-watcher` row, kept `stub`).
- Note on WPF `origin/main` (`3e548931e`): `App.xaml.cs:3147-3151` is `--shoot-book` on `origin/main`; observer composition on `origin/main` is `App.xaml.cs:2447-2452,2457` and `Services/Awareness/AwarenessObserver.cs:176,321,359,389`.
- Verifier noted a non-blocking test-setup duplication (~30 lines) in `Tests/CCP.Avalonia.Tests/AwarenessObserverHostTests.cs`; good to factor into a helper if Row 2 adds tests to the same file.
