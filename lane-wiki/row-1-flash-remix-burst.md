# Row 1: s16-flash-remix-burst (2026-12-02)

- Status: done (verified PASS and pushed to `fork`)
- Branch: `agy/s16-flash-remix-burst`
- START: `origin/avalonia-port/agy-r3-5724-flash-announce` (`61d197269321d31153ecb6a8687c34af303f666b`, PR #5997)
- Pushed commit: `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@1e79e2540cd9141c3a98ecb792f0d2cf843a7098`
- Diff size: 4 files changed, 243 insertions(+), 9 deletions(-) (252 changed lines)

## Decisions and Findings
- On 2026-12-02, verified no open PR (`#5997`, `#5724`, `#6005`, `#6006`, `#5977`, `#6229`, `#6194`) already implemented Jackpot Remix burst parity beyond PR #5997's pre-announce.
- Reused trunk `BurstLifetime` and `VoiceAfterLead(...)` in `FlashOverlay.Remix.cs:67-127` for flash voice playback, ducking with uncancellable release, sound-length and late-reported lifetime, `SpawnedAt`, 8 XP voice path, `MarkWhisperAudio`, and `AvatarTubeWindow.Live?.ShowFlashVoice`.
- Added early `targets.Length == 0` guard before voice/haptics/remote feed, `MouseClickable(s, s.FlashClickable)` solid-mode click gate, `PerkEffectsRules.ShowsVisuals(s.PerkEffects)` glow gate without gating XP payout, per-spawn `CoreHaptics.Service?.FlashDecayVibeAsync()` gated by `suppressHaptic == false`, and per-batch `RemoteScreenFeed.Flash(false)`.
- Safety test (`FlashFadeAndUnduckTests.Remix_burst_ducks_for_voice_and_releases_unduck_even_after_stop`) proved red before the fix (`Expected: 1, Actual: 0`).
- Verifier caught a test-isolation leak in initial commit `af58fe0be` (`SuppressPerkNotifications = false` is a no-op; fixed to save/restore `s.PerkEffects` directly) and a parity line-range typo (`:67-118` -> `:67-127`). Re-verified PASS at `1e79e2540`.
- Verified tests on 2026-12-02: `FlashFadeAndUnduckTests` + `JackpotRemixFlowTests` 12/12 pass.
- WPF references checked on `origin/main` (`5c1cbd82f`): `ConditioningControlPanel/Services/Flash/FlashService.cs:1089-1111,1537-1568,1782,1903-1905,2150-2151` and `ConditioningControlPanel/Services/Remote/RemoteControlService.Screen.cs:82,116-121`.
