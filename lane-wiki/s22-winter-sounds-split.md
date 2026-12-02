# Row Decision: s22-winter-sounds Part 1 / Part 2 Split (2026-12-02)

- On 2026-12-02, the `s22-winter-sounds` worker (`eca7331b21a44f17fdaa4c7f0d00d1e1`) committed Part 1 at `fe8f79dc672e054dbb4980f27019c2845598f2bd` (branch `agy/s22-winter-sounds`, base `CC-Labs-it/Conditioning-Control-Panel@a62a8e15f9`).
- Rationale for splitting under the 300-changed-lines PR budget:
  - WPF `ConditioningControlPanel/Services/Season/WinterSounds.cs` alone is 360 lines (at `a62a8e15f9`). Porting LibVLC `WinterSounds.cs` playback + `WinterSoundsMixer` move + `LauncherWindow.Sound.cs` + Core and Avalonia tests + ledger updates exceeds 300 changed lines.
  - Part 1 (`fe8f79dc6`, 248 insertions + 25 deletions = 273 changed lines) delivers a self-contained slice:
    1. `git mv` of `WinterSoundsMixer.cs` into `CCP.Core/Services/Season/WinterSoundsMixer.cs` (pure float mix logic, zero NAudio/WPF/Avalonia refs), plus a 5-line `MixProvider : ISampleProvider` bridge in WPF `ConditioningControlPanel/Services/Season/WinterSounds.cs:60-64, 275`.
    2. Launcher speaker hook in `CCP.Avalonia/Views/Windows/LauncherWindow.Sound.cs`, `LauncherWindow.axaml.cs:139`, and `LauncherWindow.Fx.cs:155-156` (flips `WinterAudio.Muted`, syncs `CoreSettings.Current.LauncherSoundEnabled`, repaints from `!WinterAudio.Muted`, and skips duplicate `LauncherSfx.Click` on `BtnSound` only when `WinterSeason.IsOn` per WPF `LauncherWindow.Sound.cs:49`).
    3. Headless tests in `Tests/CCP.Core.Tests/WinterSoundsMixerTests.cs` and `Tests/CCP.Avalonia.Tests/WinterSoundsTests.cs`.
    4. Ledger updates in `docs/avalonia-parity.html` (`partial`) and `docs/avalonia-main-sync-20261202.html`.
  - Part 2 (remaining follow-up PR, ~280 lines):
    1. `CCP.Avalonia/Platform/WinterSounds.cs` on `LibVlcAudio` (`rawaud` f32l stereo 44100 Hz `MediaInput` fed by Core `WinterSoundsMixer`), implementing cue routing (`SeasonCues`), click-only and silent snow knock (`2a5d99ad55`), bauble pop combo / `PlaysBaublePops`, gift open, unmute tink, 3 s idle release (`76782a8442`), panic/blink/remote/exit stop winning over queued async start.
    2. `CCP.Avalonia/App.axaml.cs` startup (`Start()`) and exit (`Shutdown()`) hooks.
    3. Runtime playback, idle release, panic/exit stop, and queued-start race tests in `Tests/CCP.Avalonia.Tests/WinterSoundsTests.cs`, plus flipping ledger rows to `wired`/`ported`.
- Note for verifier: check whether `WinterSoundsTests.cs` has any dead/tautological panic test for Part 1 (since `CCP.Avalonia/Platform/WinterSounds.cs` is in Part 2), and verify WPF `LauncherWindow.Sound.cs` parity (including tooltip, click behaviour, unsubscribe on close, and runtime hooks).

## Verifier pass 1 (2026-12-02, commit fe8f79dc6)
- Verifier (`805d2e70cb61ec0d6c3397e59a866227`) returned FAIL on `fe8f79dc6` with two blocking findings and one non-blocking improvement:
  1. Blocking: `WinterSoundsTests.PanicBlinkAndRemoteStopRouteWinterSurfaceToMixerSilence` manually subscribed `WinterSeason.Panic += mix.Silence` in the test body because Part 2 (`CCP.Avalonia/Platform/WinterSounds.cs`) has not landed yet, making it tautological and duplicating `WinterSettingsCardTests`.
  2. Blocking: `LauncherFxTests.SpeakerButton_ByRealClick_MutesQuietly_UnmutesWithANote` would break from Dec 15 through Jan 6 once `LauncherWindow.Fx.cs:156` gated `"launcher-click"` on `!WinterSeason.IsOn`, and would read/write persisted `WinterSoundsMuted` via `WinterAudio.SaveAction`.
  3. Non-blocking: missing assertion that `LauncherWindow.Closed` unsubscribes `WinterAudio.MutedChanged`.
- Sent all three fixes back to worker `eca7331b21a44f17fdaa4c7f0d00d1e1`.

## Verifier pass 2 and push (2026-12-02, commit 3d022dea4)
- Worker (`eca7331b21a44f17fdaa4c7f0d00d1e1`) committed `3d022dea4872d03c6ebd0a9f2e0a17680f0ad18e` fixing all three items (`10 files changed, 242 insertions(+), 25 deletions(-)`, 267 changed lines).
- Verifier (`805d2e70cb61ec0d6c3397e59a866227`) returned PASS on `3d022dea4872d03c6ebd0a9f2e0a17680f0ad18e` (Core tests 16/16 passed, Avalonia filtered tests 21/21 passed, `core-guards.sh` passed, plain punctuation verified).
- Pushed `3d022dea4872d03c6ebd0a9f2e0a17680f0ad18e` to `fork` at `refs/heads/agy/s22-winter-sounds`.
