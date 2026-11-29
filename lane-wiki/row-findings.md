# Row Findings Log (`agy3-scout1`)

Final verified scout log for all 17 assigned rows (all `stub` in `docs/avalonia-parity.html` at `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` as of 2026-11-29; WPF reference `origin/main@3e548931e9`; 558 open PRs checked).

## Complete Verified Ledger (17 / 17 Rows)

| # | Row ID | Worker Conv | Verifier Batch / Conv | Unique FREE | TAKEN (groups/PRs) | Owner-Skip | Verifier Verdict | Notes |
| --- | --- | --- | --- | ---: | ---: | ---: | --- | --- |
| 1 | `avatar-tube-window` | `a8b50ad9` | B1 `ea5ec3be` | 8 | 14 | 1 | `NEEDS_FIXES` -> fixed | Fixed C2 safety (`Yes`), `#5483` reuse on C3/C4, repo-relative paths. |
| 2 | `chaos-flash-overlay` | `e09d0534` | B1 `ea5ec3be` | 4 | 3 | 0 | `PASS` (C4 consolidated) | C4 Win32 mixed-DPI bounds consolidated into `shell-clickthrough-overlays` C3. |
| 3 | `chaos-skia-fx` | `f91e798d` | B1 `ea5ec3be` | 1 | 9 (5 PRs) | 0 | `NEEDS_FIXES` -> fixed | Verifier caught `#5296` taking C2 & C3; selected for `retro.md`. |
| 4 | `ctrl-section-tab-strip` | `80461900` | B1 `ea5ec3be` | 2 | 4 (3 PRs) | 0 | `PASS` | Clean (`CanOpenNavTab` Games door pill, `NavStripTable.PageLabelKey("lab")`). |
| 5 | `feat-flash` | `ae3e559a` | B2 `2f3fe25e` | 13 | 4 | 1 | `NEEDS_FIXES` -> fixed | Carries shared `OptionSection` & `EffectPreview` prereqs; fixed `StudioSectionsOpen` (`:10884`). |
| 6 | `feat-video` | `4c88cf35` | B2 `2f3fe25e` | 8 | 5 | 1 | `NEEDS_FIXES` -> fixed | Fixed C5 safety (`Yes`), `StudioSectionsOpen`, off-by-1 lines; deduped C7/C9 into `feat-flash`. |
| 7 | `rt-engine-fetch` | `4f6aeaff` (respawn of `c28389b3`) | B2 `2f3fe25e` | 3 | 1 (`#5128`) | 1 | `PASS` | First worker hit `sandbox is terminating`; respawn clean; fixed `:1-25` -> `:1-24` nit. |
| 8 | `shell-clickthrough-overlays` | `6520ca03` | B2 `2f3fe25e` | 7 | 8 | 3 | `NEEDS_FIXES` -> fixed | Real `X11Overlay.RestackXid` `Above` bug; C3 consolidates `chaos-flash-overlay` C4. |
| 9 | `shell-just-drop` | `e79f7f82` | B3 `70618bd2` | 3 | 5 | 1 | `PASS` | Clean (`HostOwnedFullscreen`, Linux `PersistentUserDataFolder`, `JustDropOwner` repair). |
| 10 | `shell-play-tab` | `23489224` | B3 `70618bd2` | 4 | 8 | 1 | `PASS` | All 4 FREE gaps are in live standalone Breakout host (Arcademy/Goon/Back Room TAKEN). |
| 11 | `shell-she-listening` | `3c668226` | B3 `70618bd2` | 3 | 3 | 2 | `PASS` | 3 small fixes <= 45 lines each (`SldSL_MicSensitivity`, `RevokeMicConsent`, Takeover voice sync). |
| 12 | `shell-video-playback` | `89a5bfd2` | B3 `70618bd2` | 12 | 15 | 3 | `NEEDS_FIXES` -> fixed | High-impact Lockdown `Esc` bypass & wedge ladder; fixed 4 `player.js`/`AttentionTargets` citations + `attentionMove`. |
| 13 | `theme-inputs` | `ebc2e130` | B4 `1fdb9aad` | 7 | 2 | 0 | `PASS` | Polished `:1-41` -> `:1-40` cosmetic nit; flagged `App.xaml.cs:1518-1532` Win32 Slide caveat. |
| 14 | `views-settings-emidesk` | `5411bf6b` (respawn of `f18e4d3e`) | B4 `1fdb9aad` | 4 | 12 | 0 | `PASS` | Caught `_bubbleCanvas.Children.Clear()` wipe bug in `RainOffer.cs:90`; corrected `#4645` ledger note. |
| 15 | `views-tab-friends` | `cde4dc40` | B4 `1fdb9aad` | 3 | 6 (11 PRs) | 0 | `PASS` | 7.4 feed/leash folds (`s20-friends-fold`) + drawer input/confirm contrast polish. |
| 16 | `views-tab-studio` | `4bb6c9a9` | B4 `1fdb9aad` | 3 | 2 | 4 | `PASS` | `DoorLabel`, `AmbientFxCanvas.Env.GlowColor`, Haptics 1 Hz timer stop on leaving Studio. |
| 17 | `win-tutorial-overlay` | `5b55f1dd` | B4 `1fdb9aad` | 3 | 3 | 1 | `PASS` | Waiting-for-window card + `OnWindowLoadedEvent` guard, `TutorialCompleted` bark, Deeper save achievements. |
| **TOTAL** | **17 rows** | — | **4 batches** | **88** | — | — | **17/17 verified** | **0 open-PR collisions in final report; 0 owner-area leaks; all <= 280 est lines.** |

## Cross-Row Consolidations (2026-11-29)
1. **`OptionSection` foldable Studio control**: kept once under `feat-flash` (C10a); `feat-video` Part 2/2 (C10) stacks on it rather than duplicating.
2. **`EffectPreview` live side-card host**: kept once under `feat-flash` (C11a); `feat-video` Part 2/2 (C8) stacks on it + `#5801`.
3. **Win32 mixed-DPI physical bounds + capped `ScalingChanged`**: consolidated into `shell-clickthrough-overlays` C3 (`Win32Overlay.SetBounds`, carrying both `DisplayChangeCoordinator.SpawnsSuppressed` deferral and `GetWindowRect` convergence / 4-try cap); `chaos-flash-overlay` C4 marked consolidated.

Related: [index.md](index.md), [lane-setup.md](lane-setup.md), [open-pr-collisions.md](open-pr-collisions.md), [retro.md](retro.md).
