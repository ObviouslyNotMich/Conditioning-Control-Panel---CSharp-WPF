# Recurring Patterns & Verifier Lessons (`agy3-scout2`)

Dated observations captured during scouting of `CC-Labs-it/Conditioning-Control-Panel` (`agy/base` at `ab1886865d`, WPF spec `origin/main` at `3e548931`).

## Verifier Catches (Apply to All Remaining Workers)
- **2026-11-29 (Batch 1 review)**: **Do not compress >350-line WPF files into 270–290 est. lines to dodge the 300-line split rule.** On `feat-bubble-count`, 4 candidates ported 332–538 line WPF files (confirmed against open PR `#5801` where ported scenes took 262–460 impl lines + ~108 test lines each) and were under-estimated at 270–290 lines; the verifier required splitting each into standalone <= 300-line parts. Rule of thumb: any WPF file > ~230 LOC plus TDD tests almost always exceeds 300 changed lines and must be split into standalone parts.
- **2026-11-29 (Batch 1 review)**: **Verify every cited symbol exists on `agy/base` and exact line numbers (watch EOF off-by-1).** On `chaos-bubble-host`, Cand 2 referenced nonexistent `DisplayChangeCoordinator.RenderQuiesced`; on `feat-bubble-count`, two EOF ranges were off by 1 (`:501` vs `:500`, `:539` vs `:538`).
- **2026-11-29 (Batch 1 review)**: **Check caller impact & shared-resource side effects.**
  - `chaos-gif-cascade`: changing `FlashClipPlayer.TryStart` default parameter affects existing caller `FlashOverlay.Clip.cs:73`.
  - `feat-bubble-count`: calling `BrowserUnsafeVideoCache.RegisterStableKey` from `PackMediaPool.Decrypt` must gate on `_type == ContentPackStore.VideoType` so image pack decrypts don't evict video keys from the 512-entry `_stableKeys` ring.
- **2026-11-29 (Batch 1 & Batch 2 review)**: **Do not trust PR titles alone — always inspect the actual diff, and cite target-file line numbers from `@@` hunk headers (NEVER raw `.diff` line numbers).** PR `#5662` is titled `port(chaos): rain remote cascade posters`, yet its diff implements full remote clip playback (`FlashClipPlayer.TryStart`, `MotionLevel.Off` freeze, `ReleaseRemote`). Conversely, `#5800`, `#5864`, `#5872`, `#4601`, `#5897` are docs-only parity ledger notes, not code implementations. In Batch 2, 3 of 4 workers (`feat-friends-open-tables`, `rt-linux-host`, `shell-companion-room`) mistakenly cited raw `.diff` line numbers instead of target-file line numbers.
- **2026-11-29 (Batch 2 review)**: **Verify Avalonia style keys exist before recommending them.** On `shell-companion-room`, WPF's `OptionRow` style does not exist in `CCP.Avalonia/Theme/Styles.xaml` — set `MinHeight="46"` directly instead.
- **2026-11-29 (Batch 2 review)**: **Cap concurrent subagents at 3.** Running 5 subagents concurrently caused one worker (`shell-login`) to hit transient `sandbox is terminating`; killing finished idle subagents immediately and capping at 3 resolved the issue.

## Ledger Drift on `agy/base` (`ab1886865d`)
- **2026-11-29**: `docs/avalonia-parity.html` on `agy/base` contains duplicate rows (`chaos-bubble-host`, `chaos-gif-cascade`, `chaos-toy-button`, `feat-bubble-count`, `shell-possession`) and heavily stale notes claiming already-ported features are still missing (e.g., `SharedOverlayHost` refcount/flash/subliminal hosting, `rabbit_caller` + `e_stim`, `BubblePayloadHost` gif-cascade trigger, `GameWindow.cs:429-441` confirmed-document fence, BYO API keys, Awareness v2 observer host, Electron glassroad-shell files + engine fetcher, DTRH haptics/freeze-state/`ccp.content` audio fallback). Always verify against actual code on `agy/base`.
- **2026-11-29**: `origin/main` (`3e548931`, release 7.4.2) adds newer WPF features beyond `agy/base` (`ab1886865d`, branched from 7.4.1 `a50f7a125`), including Readable Rows (`RowFraction`/`RowComboBoxStyle`/`RowComboFit`) and `<pv:EffectPreview>` live preview cards. Workers must cite `origin/main` for WPF spec.

## Worker Quality Tracking (for Retro)
- **Batch 1**:
  - `chaos-toy-button`: `PASS` (cleanest, zero citation defects)
  - `chaos-gif-cascade`: `PASS_WITH_FIXES` (minor caller/hunk clarifications; caught real 90 s deferral ceiling bug)
  - `chaos-bubble-host`: `PASS_WITH_FIXES` (2 line-number fixes in `#5856` TAKEN notes, 1 nonexistent symbol dropped)
  - `feat-bubble-count`: `PASS_WITH_FIXES` (weakest in Batch 1: 4 under-estimated >300-line splits, 1 misread WPF `BubbleCountPreviewScene.cs:66-68`, 2 EOF off-by-1s, missing video-type gate on ring cache)
- **Batch 2**:
  - `rt-linux-host`: `PASS_WITH_FIXES` (strongest in Batch 2: caught real Escape/focus safety bugs; minor `.diff` line-number and EOF off-by-1 fixes)
  - `feat-friends-open-tables`: `PASS_WITH_FIXES` (`.diff` line numbers in `#5489`/`#5437`, missed `LobbyCardView.DoorAvailable`)
  - `shell-companion-room`: `PASS_WITH_FIXES` (100% accurate stale-ledger audit; `.diff` line numbers in 3 PRs, recommended nonexistent `OptionRow` style)
  - `game-dtrh`: `PASS_WITH_FIXES` (repeated >300-line compression on `DtrhModContent.cs` -> split 1a/1b, missed `audioSrc.js:52` retry rewrite bug, 1 EOF off-by-1)
- **Batch 3**:
  - **Wiki-loop win**: 0 of 4 workers cited raw `.diff` line numbers (down from 3 of 4 in Batch 2) across ~35 TAKEN PRs; 0 false-positive FREE candidates; 0 missed TAKEN PRs.
  - `shell-possession`: `PASS` (spotless across 9 FREE candidates & 5 TAKEN PRs, despite 146 KB 4-duplicate-row ledger file)
  - `shell-login`: `PASS_WITH_FIXES` (1 EOF off-by-1 in header, 2 Ponytail implementation guards)
  - `shell-webview2-hosts`: `PASS_WITH_FIXES` (0 `.diff`-line or EOF errors across 18 TAKEN PRs / 13 FREE candidates; 1 path prefix clarification + 3 Ponytail platform/memory-safety guards)
  - `shell-sparkle-wallet`: `PASS_WITH_FIXES` (weakest in Batch 3: swapped `CounterSheetView.cs` ranges between Cands 9 & 10 and compressed ~520L into 288L -> split into 9a/9b)
- **Batch 4**:
  - **Peak wiki-loop quality**: 0 raw `.diff`-line errors, 0 EOF off-by-1s, 0 >300-line compressions, 0 false-positive FREE candidates, and 0 missed TAKEN PRs across all 4 workers.
  - `views-tab-graded-intake`: `PASS` (spotless across 4 FREE candidates & 3 TAKEN PRs)
  - `win-bubble-count`: `PASS_WITH_FIXES` (0 citation/PR errors; Cand 4 deduped to `shell-webview2-hosts` Cand 2; 2 Ponytail reuse/teardown guards)
  - `theme-main-window`: `PASS_WITH_FIXES` (1 wrong WPF line on Cand 7 + MultiBinding coalesce guard on Cand 1)
  - `views-settings-performance`: `PASS_WITH_FIXES` (caught misleading `#5871` title; missed 6 `PanelQuiet` call sites; Cands 4–5 deduped to `theme-main-window`)

## Cross-Row Overlaps (Deduplicated in Final Report)
- **2026-11-29**: Readable Rows shared primitives (`PinkSlider` `RowHue.SliderFill`, `SettingsCardTitle`, `OptionRow`, `RowComboBoxStyle`, `RowComboFit` Parts 1 & 2) appear across `feat-bubble-count`, `theme-main-window`, `views-settings-performance`, and `shell-companion-room`. Canonically owned by `theme-main-window` (Cands 1–3); `feat-bubble-count`, `views-settings-performance`, and `shell-companion-room` keep only their view-specific wiring candidates (deduping shared `RowComboBoxStyle`/`RowComboFit` primitives).
- **2026-11-29**: `BrowserVideoSurface.Map` `ccp.packs` mapping (`win-bubble-count` Cand 4) is a subset of `shell-webview2-hosts` Cand 2 (remote passthrough + `ccp.packs` confinement) — canonically owned by `shell-webview2-hosts`.
- **2026-11-29**: `IntakeHostWindow` `ConfigureNative` hardening (`views-tab-graded-intake` Cand 1) overlaps with `shell-webview2-hosts` Cand 10 (`GameWindow.JustDrop` + `IntakeHostWindow` policy audit) — coordinate when implementing.
- **2026-11-29**: `https://ccp.content/` loopback retry rewrite bug appears in two distinct JS files: `Assets/web/dtrh/shared/audioSrc.js:52` (`game-dtrh`) and `Assets/web/intake/core/audioSrc.js:53-59` (`views-tab-graded-intake`).
