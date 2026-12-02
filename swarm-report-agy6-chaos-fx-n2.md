# Swarm Report: agy6-chaos-fx-n2

Base branch: `agy/base` at `ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`).
Date: 2026-12-02.

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Tests (Pass/Fail) | Notes |
| --- | --- | --- | --- | --- | --- | --- |
| `s14-chaos-dvd-topmost` | `agy/s14-chaos-dvd-topmost` | `f2c9fcfe39d5ce114cbc1d443b4f65be5daf81cd` | done | `CCP.Avalonia/Views/Chaos/ChaosDvdOverlay.cs`, `Tests/CCP.Avalonia.Tests/ChaosDvdOverlayTests.cs`, `docs/avalonia-parity.html` (73 lines) | `ChaosDvdOverlayTests`, `ChaosDvdReshowRaiseTests`, `ChaosDvdSpankerTests` (23 pass / 0 fail) | Forwarded `w.Topmost` in `ChaosDvdOverlay.PrepareWindow` via internal seams matching WPF `ChaosWindowZ`; verified PASS on first try. |
| `s14-chaos-dvd-logo-restack` | `agy/s14-chaos-dvd-logo-restack` | `70f7d9c99b9101c0dade0d254eceda8824badc2f` | done | `CCP.Avalonia/Views/Chaos/ChaosDvdOverlay.cs`, `Tests/CCP.Avalonia.Tests/ChaosDvdVideoRestackTests.cs`, `docs/avalonia-parity.html` (94 lines) | `ChaosDvdVideoRestackTests`, `ChaosDvdSpankerTests`, `ChaosDvdOverlayTests`, `ChaosDvdReshowRaiseTests` (22 pass / 0 fail) | Included `LogoWindows.Values` after `_window` in `ChaosDvdOverlay.Windows` for Spanker shared-host video re-stacking; verified PASS on first try. |
| `s14-ambient-skia-plus` | `agy/s14-ambient-skia-plus` | `0203e95136bd75842ba52d22bf3521e6f1c0334a` | done | `CCP.Avalonia/Controls/AmbientFxCanvas.Skia.cs`, `CCP.Avalonia/Controls/AmbientFxCanvas.cs`, `Tests/CCP.Avalonia.Tests/AmbientFxSkiaCompositingTests.cs`, `docs/avalonia-parity.html` (298 lines) | `AmbientFxSkiaCompositingTests`, `AmbientFxAdditiveTests` (10 pass / 0 fail) | Shared isolated Skia `SKBlendMode.Plus` layer for AuroraWash, FogDrift, GlowBreath, DustField, Embers, EdgeDrift, SheenSweep, and Burst plus standalone render proof; verified PASS on first try. |
| `s14-ambient-vault-plus` | `agy/s14-ambient-vault-plus` | `e101029d80d55f4ca4e9fd153cfd2fa7e0a5b81c` | done | `CCP.Avalonia/Controls/AmbientFxCanvas.Vault.cs`, `CCP.Avalonia/Controls/AmbientFxCanvas.cs`, `Tests/CCP.Avalonia.Tests/VaultMotesTests.cs`, `docs/avalonia-parity.html` (288 lines) | `VaultMotesTests`, `AmbientFxAdditiveTests` (5 pass / 0 fail) | Isolated Skia `SKBlendMode.Plus` halo, diamond/circle core, 4-point glint, and `VaultMotes` layer guard; fixed two verifier fallback bugs (render-thread immutable brushes and glint `PushOpacity` order) before PASS. |

## Skipped Rows

None. All four rows were checked against `fork` branches and upstream open PRs (`#5976`, `#5863`, `#4339`, `#4245`, `#5231`, `#5965`) before starting; none were taken, and all four were completed, verified, and pushed.

## Tests Already Failing on `agy/base`

- Combined baseline filter run on `agy/base` (`ab1886865dc0654fd70e156242bf79562fd8ac83`) with `--filter "FullyQualifiedName~ChaosDvdOverlayTests|FullyQualifiedName~ChaosDvdVideoRestackTests|FullyQualifiedName~AmbientFxAdditiveTests|FullyQualifiedName~VaultMotesTests"` reported 14 passed, 1 failed:
  - `CCP.Avalonia.Tests.ChaosDvdVideoRestackTests.VideoEventsAndPlayingTicksKeepDvdBelowClockChromeAndBubbles` failed at `Tests/CCP.Avalonia.Tests/ChaosDvdVideoRestackTests.cs:146` (`Assert.Contains() Failure: Item not found in collection`, collection `[]`, expected `"watch"`).
- Running `ChaosDvdVideoRestackTests` standalone on `agy/base` passed 2/2 (`0` failed), confirming a pre-existing cross-class test isolation issue when `ChaosDvdVideoRestackTests` shares a `testhost` process with `AmbientFxAdditiveTests`/`VaultMotesTests`.
