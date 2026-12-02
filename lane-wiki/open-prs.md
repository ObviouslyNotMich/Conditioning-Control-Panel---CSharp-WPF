# Open PR Check (agy6-chaos-fx-n2)

On 2026-12-02, checked open PRs in `CC-Labs-it/Conditioning-Control-Panel` against all four lane rows before dispatching workers:

## Row 1: `s14-chaos-dvd-topmost` and Row 2: `s14-chaos-dvd-logo-restack`

- Checked open PRs targeting `sync/73-linux` and `port/7.2`, plus GitHub issue search for `ChaosDvdOverlay` and `ChaosDvd`.
- No open PR targeting `sync/73-linux` touches `ChaosDvdOverlay.cs`.
- Open PR `#4339` (`avalonia-port/cloud-r72-row6-chaos-dvd-host--thought-rabbit-freeze`, base `avalonia-port/cloud-r72-row5-chaos-dvd-host`) only edits a doc comment line in `ChaosDvdOverlay.cs`.
- Open PR `#4245` (`avalonia-port/cloud-r72-row6-chaos-field-fx--game-layer-restack`) touches `ChaosRunHost.cs`, not `ChaosDvdOverlay.cs`.
- Conclusion: neither Row 1 nor Row 2 is taken by an open PR.

## Row 3: `s14-ambient-skia-plus` and Row 4: `s14-ambient-vault-plus`

- Checked PR `#5976` (`avalonia-port/agy-chaos-skia-fx`, base `sync/73-linux`): touches `ChaosCursorGlowOverlay.cs`, `ChaosRunHost.Toys.cs`, `ChaosRunHost.cs`, `BubbleOverlay.cs`, `ChaosSkiaFxOverlayTests.cs`, `docs/avalonia-parity.html`. Does not touch `AmbientFxCanvas*.cs`.
- Checked PR `#5863` (`avalonia-port/cloud-r72-s12-ctrl-ambient-fx-canvas-1`, base `port/7.2`): adds isolated Skia Plus compositing only for bank token cores and halos; explicitly leaves cross-layer addition, AuroraWash, FogDrift, GlowBreath, DustField, Embers, EdgeDrift, SheenSweep, Burst, VaultMotes, and standalone render proof as remaining work.
- Checked PR `#5231` (`avalonia-port/ocr-deps-skia4-ort`, base `port/7.2`): SkiaSharp 4.156.1 / ONNX deps bump across WPF `ConditioningControlPanel/Controls/AmbientFxCanvas.cs`, not Avalonia `CCP.Avalonia/Controls/AmbientFxCanvas*.cs`.
- Checked PR `#5965` (`avalonia-port/s21-close-ambient-fx`, base `sync/73-linux`): touches only `TabAmbientRegistryTests.cs` and `docs/avalonia-parity.html`.
- Conclusion: neither Row 3 nor Row 4 is taken by an open PR.
