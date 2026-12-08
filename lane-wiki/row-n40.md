# Row N40: Wayland Screenshot Portal Refusal Notice (2026-12-08)

- Branch: `agy/1208-awareness-portal-notice` (base `CC-Labs-it/Conditioning-Control-Panel@fc80458e67`, `origin/lp/candidate-1207`)
- Final commit: `a35f097bb6cfc83f0a6c5c7d715568b09808f3da`
- Worker: `worker-n40`
- Verifier: `verifier` (review #14 passed on first pass)

## Implementation Summary
On 2026-12-08, `worker-n40` added a Linux-only one-shot portal refusal notice in `CCP.Avalonia/Platform/ScreenOcrService.cs` and `CCP.Avalonia/Views/Tabs/AwarenessTabView.axaml(.cs)`:
- `ScreenOcrService.Scan` checks `frames is PortalScreenFrames && PortalScreenFrames.Refused` and calls `NotifyPortalRefused()` (guarded by `IsLinuxPlatform()` and one-shot `Interlocked.Exchange(ref PortalRefusalNotifiedFlag, 1)`). Retryable portal code 2 errors stay silent.
- Shows a one-shot in-app warning toast via `App.Notifications.Show` and raises `PortalRefused` on `Dispatcher.UIThread` so `AwarenessTabView` displays `AwarenessOcrPortalNotice` under Screen OCR without modifying `ChkAwarenessMaster`, `ChkAwarenessOcr`, or `CoreSettings`.
- Late-opened `AwarenessTabView` instances sync notice visibility in `SyncAwarenessTabUi()` on Linux only; subscriptions attach/detach on visual tree lifecycle (`AttachedToVisualTree`/`DetachedFromVisualTree`).
- Added localized string `awareness_ocr_portal_refused` to all 10 language JSON files under `CCP.Core/Localization/Languages/` with plain punctuation.

## Verification
- Command: `flock -o /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --disable-build-servers --filter "FullyQualifiedName~AwarenessPortalNoticeTests|FullyQualifiedName~ScreenOcrServiceTests|FullyQualifiedName~ScreenFrameSourceTests"`
- Result: 29 passed, 0 failed, 0 skipped (12 in `AwarenessPortalNoticeTests`, 6 in `ScreenOcrServiceTests`, 11 in `ScreenFrameSourceTests`).
- Diff: 14 files changed, 262 insertions(+), 13 deletions(-) (275 total changed lines, under 300).
