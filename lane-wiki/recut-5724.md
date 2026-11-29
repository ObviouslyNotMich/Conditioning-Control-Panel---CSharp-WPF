# Row `agy/recut-5724` — Flash Burst Announce Through Avatar

- **Date**: 2026-11-29
- **Base**: `CC-Labs-it/Conditioning-Control-Panel@8e67dba1da0ccda94eab9aab9eaaca014b928a35` (`port/7.2`)
- **Commit**: `c5e575fb45db63af97085a3561f0b8ecb0335fa0` (`port(flash): announce bursts through avatar on unified speech cancel seam`)
- **Branch**: `agy/recut-5724`
- **Status**: Verified PASS on second pass (2026-11-29)

## Key Architecture & Lessons (as of `c5e575fb`)
- **Single pending-speech cancel path (`AvatarTubeWindow.SpeechQueue.cs:105`)**: Generalized #5725's video-only pending/active speech tracking (`_videoAnnouncementDelayPending`, `_videoAnnouncementShowing`, `_videoAnnouncementLength`, `CancelQueuedVideoAnnouncement`) into `SpeechSource` (`Preset`, `VideoAnnouncement`, `FlashPre`) + `_pendingSpeechSource` + `_speechDelayGeneration` + `CancelSpeech(SpeechSource)`. Both `FinishVideoAnnouncement` and `StopFlashPre` share this one cancel path, and `PanicSilence()` / `ShowChatHistory()` reset `_currentSpeechSource`, clear `_pendingSpeechSource`, and bump `_speechDelayGeneration`.
- **Owned-burst isolation & `_announceOwner` under `BurstGate` (`FlashOverlay.cs:70-78,765,770-794,800`)**:
  - First pass (`f6786175`) failed verification because `StopOwned(owner)` fired global `Stopped?.Invoke()` whenever `_burstOwner == owner` or any `Active`/`Exiting` window belonged to `owner` — breaking isolation for ordinary bursts (during load or when an owned window was active) and creating an off-UI-thread cancel race after `FinishOwnedBurst` cleared `_burstOwner`.
  - Fixed in `c5e575fb` by tracking `private static CancellationTokenSource? _announceOwner;` inside the existing `BurstGate` lock (no second lock). `Announce` sets `_announceOwner = owner`, `RetireBurst`/`ResetClosedForTests` clear it, and `StopOwned` atomically checks/clears `ReferenceEquals(_announceOwner, owner)` before posting UI `Close`, firing `Stopped` only when that owner actually announced.
- **Test coverage**: 75/75 targeted headless tests pass across `AwarenessTubeReactionTests`, `TubeServiceReactionTests`, `FlashCuesTests`, `FlashVoiceTests`, `JackpotRemixFlowTests`, and `DeeperFlashCleanupTests`. Pre-existing `FlashVoiceTests.Zero_gain_flash_reaches_the_real_backend_and_retains_its_duration` fails on this VM because native `libvlc.so` is absent.
- **Tooling lesson (`flock` + `VBCSCompiler`)**: Running `flock /tmp/dotnet.lock dotnet test` without `-o` and `--disable-build-servers -p:UseSharedCompilation=false` lets background `VBCSCompiler` processes inherit `/tmp/dotnet.lock`, stalling other workers until the compiler server idles out.
