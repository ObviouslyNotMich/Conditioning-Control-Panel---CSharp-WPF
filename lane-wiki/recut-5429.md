# Row `agy/recut-5429` — Docs Update for `svc-media-session-watcher`

- **Date**: 2026-11-29
- **Base**: `CC-Labs-it/Conditioning-Control-Panel@8e67dba1da0ccda94eab9aab9eaaca014b928a35` (`port/7.2`)
- **Commit**: `7380692d3e8f637ec3fd552b24067f3c43017ed0` (`docs(parity): record composed v2 observer and open lifecycle/media gaps on svc-media-session-watcher`)
- **Branch**: `agy/recut-5429`
- **Status**: Verified PASS (2026-11-29)

## Key Findings (as of `8e67dba1d`)
- On `port/7.2`, `#5613` (`43dc6eac5`) composed and hosted the v2 observer via `CreateAwarenessObserver` / `InstallPrivacyLedger` (`CCP.Avalonia/App.axaml.cs:129-141,169-208,1119-1125`) and wired panic poll stop (`PanicSurfaces.cs:49`).
- `#5326` (`9c3506164`) moved the awareness v2 mouth to Core (`CCP.Core/Services/Companion/Brain/AwarenessRouting.cs`) and seeded it from `BarkHead.SeedAwarenessMouth` (`CCP.Avalonia/Platform/BarkHead.cs:179,230-245`).
- Earlier trunk note on `docs/avalonia-parity.html:204` (`9a7b840ee`) misattributed `App.axaml.cs:1122` solely to `#5326` and cited `AvatarTubeWindow.Reactions.cs:153-164` instead of `SpeakAwarenessLine` (`:173-186`). Both were corrected.
- Open gaps accurately separated into observer lifecycle (`ReactionArbiter` missing speaker/lineSource, `AwarenessV2Routing.Attach`/`Detach` unwired, `attachAppState` omitted, `KeywordAvatarComment` not recording into arbiter, stop/panic cancellation safety) and live media probes (`IMediaWatcher` passed as `null`, `MprisMediaWatcher` unwired, no Windows SMTC backend, no live media head-path tests).
- Validation: `test-plan-coverage.sh`, `avalonia_docs.py`, and HTML tag balance all passed.
