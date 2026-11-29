# Swarm Scout Report — `agy3-scout4`

- **Date:** 2026-11-29
- **Mode:** Read-only scout lane (no product code, no tests, no ledger edits, no row branches pushed)
- **Base (`agy/base`):** `ab1886865dc0654fd70e156242bf79562fd8ac83` (`origin/sync/73-linux`)
- **WPF Spec (`origin/main`):** `3e548931e9b4a8315efaa509e1ff16026adb3c36` (`release/7.4.2`)
- **Open PRs audited:** 558 open PRs on `CC-Labs-it/Conditioning-Control-Panel` (fetched 2026-11-29; diffs inspected via `gh api`)
- **Swarm topology:** Coordinator + 16 fresh row workers (4 waves) + 4 independent citation/diff verifiers (Waves 1–4; quality trend: 2/4 -> 2/4 -> 3/4 -> **4/4 PASS**) + lane wiki & retro in `lane-wiki/`
- **Summary counts:** **16 / 16** rows scouted & verified | **41** verified, deduplicated `FREE` candidates (all `<= 300` est. lines; **15** safety-adjacent) | **3** owner-area items `SKIPPED` | **70+** `TAKEN` open-PR matches verified by diff

## Lane Status Summary

| Row ID | Branch | Pushed Commit SHA | Status | Files Changed | Test Name (Pass/Fail) | Notes |
|---|---|---|---|---|---|---|
| `chaos-dvd-overlay` | `n/a (scout)` | `n/a` | done | `0` (read-only) | `n/a` (read-only scout) | Verified PASS: 2 FREE (45, 55 lines), 2 TAKEN (#5885, #5976), 0 SKIPPED. |
| `chaos-hud-window` | `n/a (scout)` | `n/a` | done | `0` (read-only) | `n/a` (read-only scout) | Verified (dropped dead-code RaiseToTopmost): 2 FREE (60, 85 lines), 3 TAKEN (#5884, #5637, #5213), 0 SKIPPED. |
| `ctrl-ambient-fx-canvas` | `n/a (scout)` | `n/a` | done | `0` (read-only) | `n/a` (read-only scout) | Verified (split PanelQuiet into 3A/3B for 12 non-panel callers): 4 FREE (230, 155, 160, 115 lines), 1 TAKEN (#5863), 0 SKIPPED. |
| `feat-companion-ai-cloud-chat` | `n/a (scout)` | `n/a` | done | `0` (read-only) | `n/a` (read-only scout) | Verified PASS: 2 FREE (55, 45 lines), 6 TAKEN (#5998/#5108, #5382, #5898+#5899, #5359, #4019, #3433), 1 SKIPPED (Ollama installer). |
| `feat-leash` | `n/a (scout)` | `n/a` | done | `0` (read-only) | `n/a` (read-only scout) | Verified PASS (TabHistory deduped to shell-tab-navigation): 6 FREE (115, 230, 210, 165, 235, 80 lines), 4 TAKEN (#5975, #5945, #5650, #5719), 0 SKIPPED. |
| `game-race` | `n/a (scout)` | `n/a` | done | `0` (read-only) | `n/a` (read-only scout) | Verified (fixed FREE-4 loopback mediaOrigin; updated FREE-6 AudioPayload runner): 10 FREE (240..35 lines), 7 TAKEN, 0 SKIPPED. |
| `shell-ambient-fx` | `n/a (scout)` | `n/a` | done | `0` (read-only) | `n/a` (read-only scout) | Verified PASS: 0 FREE, 1 TAKEN (#5965), 0 SKIPPED; needs supervisor decision vs SwitchTabFx(""). |
| `shell-deeper-tab` | `n/a (scout)` | `n/a` | done | `0` (read-only) | `n/a` (read-only scout) | Verified (retargeted dead BtnDeeper_Click to live TabNavigation.cs:324): 3 FREE (55, 95, 45 lines), 4 TAKEN (#5867, #3907), 1 SKIPPED (Brain Drain). |
| `shell-marquee` | `n/a (scout)` | `n/a` | done | `0` (read-only) | `n/a` (read-only scout) | Verified PASS: 2 FREE (45, 55 lines), 4 TAKEN (#5984, #5268, #5956, #5973), 0 SKIPPED. |
| `shell-quests-tab` | `n/a (scout)` | `n/a` | done | `0` (read-only) | `n/a` (read-only scout) | Verified (dropped dormant ReportCommandIssued & UiEnabled=false painter): 2 FREE (145, 115 lines), 6 TAKEN, 0 SKIPPED. |
| `shell-tab-navigation` | `n/a (scout)` | `n/a` | done | `0` (read-only) | `n/a` (read-only scout) | Verified PASS (owns all 3 TabHistoryStep guards + StartupLadder.IsModalUp): 2 FREE (20, 65 lines), 5 TAKEN, 0 SKIPPED. |
| `sparkles-claim` | `n/a (scout)` | `n/a` | done | `0` (read-only) | `n/a` (read-only scout) | Verified PASS: 1 FREE (15 lines), 5 TAKEN (#5772/#5156, #5489/#5156, #5899, #5931, #5901), 0 SKIPPED. |
| `views-companion-chat-threshold` | `n/a (scout)` | `n/a` | done | `0` (read-only) | `n/a` (read-only scout) | Verified PASS: 0 FREE inside row (V2 OpenLink owned by feat-companion-ai-cloud-chat), 6 TAKEN, 0 SKIPPED. |
| `views-tab-available-subjects` | `n/a (scout)` | `n/a` | done | `0` (read-only) | `n/a` (read-only scout) | Verified PASS: 1 FREE (145 lines: LobbyPoll WatchBadge + TierLockHold), 5 TAKEN/upstream-blocked, 0 SKIPPED. |
| `views-tab-lockdown` | `n/a (scout)` | `n/a` | done | `0` (read-only) | `n/a` (read-only scout) | Verified PASS: 2 FREE (35, 115 lines, both safety-adjacent), 8 TAKEN, 0 SKIPPED. |
| `win-feature-intro` | `n/a (scout)` | `n/a` | done | `0` (read-only) | `n/a` (read-only scout) | Verified PASS: 2 FREE (65, 25 lines), 4 TAKEN (#5973, #4809, #5906, #5899), 1 SKIPPED (v7.4.2 release notes). |

### Skipped Rows & Owner-Area Exclusions
- **Skipped rows:** None — all 16 assigned rows were fully scouted and verified.
- **Owner-area items skipped inside scouted rows** (per brief: Super, Brain Drain / Undertow, installer, signing, release path, presets door, pink comfort):
  1. `feat-companion-ai-cloud-chat`: Windows Ollama NSIS installer / signing / release path.
  2. `shell-deeper-tab`: Brain Drain overlay dispatch on browser enhancements (`BrowserEnhancementRuntime.cs:92-94`).
  3. `win-feature-intro`: `CCP.Core/ReleaseNotes.cs:6` version bump (`7.4.1` -> `7.4.2`, release path).
- **Tests already failing on `agy/base`:** `n/a` (read-only scout lane — no `dotnet test` executed).

---

## Per-Row Detailed Scout Reports (All 16 Rows in Order)


---

## Row 01: `chaos-dvd-overlay`

### Parity Scout Report: `chaos-dvd-overlay`

- **Lane**: `agy3-scout4`
- **Avalonia ref**: `agy/base` @ `ab1886865dc0654fd70e156242bf79562fd8ac83`
- **WPF spec ref**: `origin/main` @ `3e548931e9b4a8315efaa509e1ff16026adb3c36`
- **Summary counts**: **2 TAKEN** (`#5885`, `#5976`; plus `#3433` doc dedupe), **0 SKIPPED**, **2 FREE** (~45 lines and ~55 lines; non-safety-adjacent)

---

#### 1. Ledger Summary (`docs/avalonia-parity.html` on `agy/base`)

`chaos-dvd-overlay` appears **twice** in `docs/avalonia-parity.html` (sibling row `chaos-dvd-host` at line 643 is already `wired`):

| Occurrence | Line | Status | WPF reference | Avalonia counterpart |
|---|---|---|---|---|
| Row 0 | 598 | `stub` | `ConditioningControlPanel/Chaos/ChaosDvdOverlay.cs` | `CCP.Avalonia/Views/Chaos/ChaosDvdOverlay.cs`, `CCP.Core/Services/Chaos/ChaosDvdFlock.cs` |
| Row 1 | 642 | `stub` | `ConditioningControlPanel/Chaos/ChaosDvdOverlay.cs` | `CCP.Avalonia/Views/Chaos/ChaosDvdOverlay.cs, CCP.Core/Services/Chaos/ChaosDvdFlock.cs; -; ...` |

**Key notes across both occurrences**:
- Already ported on `agy/base`: Core bounce/fade/cap/split/redirect math (`ChaosDvdFlock`), Porn DVD toy launch with rank scaling, maxed twins, Casting Couch wall-splits, banner/glow/`first_play` (`ChaosRunHost.Toys.cs`), Intrusive Thoughts periodic launch with localized fallback (`chaos_thought_fallback`), freeze gate (`#4339` slice), rabbit-split capstone (`#3555`), Spanker capstone clickable no-activate windows & smack redirect (`#3527` slice), per-logo pooling (cap 12) and shared-host toggle (`ChaosDvdSharedHost`), multi-monitor stage sizing with primary-work-area bounce (`#4155`), mandatory-video restack (`RaiseGameLayerAboveVideo`), immediate raise on reshow (`ChaosDvdReshowRaiseTests`), panic close (`PanicSurfaces` `"chaos-dvd"`).
- **Stale ledger note verified closed**: Row 0 states *"The thought-sweep snap gap noted above remains"* (referring to swept live snaps bursting instead of deflating). Verified on `agy/base`: `CCP.Core/Services/AmbientBubbles.cs:181-187` (`AmbientBubble.Snap()`) sets `Popping = true` without `Deflating = true`, and `Tests/CCP.Avalonia.Tests/ChaosDvdToyTests.cs:183` explicitly asserts `Assert.True(live.Popping && !live.Deflating)`.
- Duplicate ledger row cleanup is in open PR `#3433` (`docs(parity): one row per id after the 7.2 reconcile merge`).

---

#### 2. Runtime Hooks Checked (`origin/main` vs `agy/base`)

- **`App.xaml.cs` / class handlers / global styles**:
  - WPF (`origin/main:ConditioningControlPanel/App.xaml.cs:516,2232`): instantiates `App.Chaos = new ChaosModeService()`; no `App.xaml.cs` class handlers or implicit styles target `ChaosDvdOverlay` / `ChaosDvdHostOverlay`.
  - Avalonia (`agy/base`): static `ChaosRunHost` + `ChaosDvdOverlay` + `PanicSurfaces.cs:89` (`"chaos-dvd"` -> `ChaosDvdOverlay.CloseActive()`).
- **Teardown & panic hooks (`ForceShutdown`, `EndRun`, `CleanupAfterRun`)**:
  - WPF (`origin/main:ConditioningControlPanel/Services/Chaos/ChaosModeService.cs:3183,3236,3323`): calls `ChaosDvdOverlay.CloseActive()`, which tears down `ChaosDvdHostOverlay.CloseActive()` (`ChaosDvdOverlay.cs:145`), closes all active + pooled windows, and resets `_sharedHost`.
  - Avalonia (`agy/base`): `ChaosRunHost.cs:1641` (`EndRun`), `ChaosRunHost.cs:1843` (`CleanupAfterRun`, invoked by `ForceShutdown` and `OnOverlayClosed`), and `PanicSurfaces.cs:89` all call `ChaosDvdOverlay.CloseActive()` (`ChaosDvdOverlay.cs:301-318`), marshalling to UI thread via `Dispatcher.UIThread.Post` and closing `_window`, `LogoWindows`, and `Pool`.
- **Frame loop & window lifecycle (`Loaded` / `OnClosed` / `CompositionTarget.Rendering`)**:
  - WPF (`origin/main:ConditioningControlPanel/Chaos/ChaosDvdOverlay.cs:266-302,458-464`): single shared `CompositionTarget.Rendering` (`StepAll`), unsubscribed when `_active` empties; `OnClosed` removes out-of-band closed windows.
  - Avalonia (`agy/base`): `ChaosDvdOverlay.cs:239-298` uses `TopLevelFrameSource` on the active window (no own timer), re-homes when a per-logo driver retires, and unsubscribes when idle or on `CloseActive`. `TopLevelFrameSource.OnFrame` (`CCP.Avalonia/Controls/Fx/FrameClock.cs:242-243`) catches and logs subscriber exceptions.
- **Code-set styles / Win32 ex-styles / Z-order (`ChaosWindowZ`)**:
  - WPF (`origin/main:ConditioningControlPanel/Chaos/ChaosDvdOverlay.cs:164,254-256,473-486`, `ChaosDvdHostOverlay.cs:51-52,112,125-138`, `ChaosWindowZ.cs:31-66`): sets `Topmost = ChaosWindowZ.BornTopmost` (driven by `ChaosPinOnTop`), `ApplyExStyles` sets `WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE` (+/- `WS_EX_TRANSPARENT`) without forcing `HWND_TOPMOST`, and `RaiseAboveVideo` lifts shown/re-shown windows while a mandatory video plays.
  - Avalonia (`agy/base`): `ChaosDvdOverlay.cs:131,216` (`RaiseAboveVideo`), `:46-47` (`PrepareClickableWindow` passes `passive: true, topmost: w.Topmost`), **but `:36-37` (`PrepareWindow`) omits `topmost: w.Topmost`** -> **FREE #1**.
- **Video restack wiring (`RaiseActive` / `RaiseGameLayerAboveVideo`)**:
  - WPF (`origin/main:ConditioningControlPanel/Chaos/ChaosDvdOverlay.cs:135-139`, `ChaosModeService.cs:745-757,816-828,951`, `VideoService.cs:6133`): raises BOTH `ChaosDvdHostOverlay` (when `_sharedHost`) AND every active non-hosted (`!w._useHost`, i.e. Spanker clickable) logo window.
  - Avalonia (`agy/base`): `ChaosRunHost.cs:1114-1143,1154` and `MandatoryVideoOverlay.cs:698-722` lift `ChaosDvdOverlay.Windows` in the exact WPF band, **but `ChaosDvdOverlay.cs:64` (`Windows`) omits `LogoWindows.Values` whenever `_window != null`** -> **FREE #2**.
- **Toy / Intrusive Thoughts / Spanker / Bubble / Lesson wiring**:
  - Porn DVD toy (`ChaosModeService.cs:2729-2741,3027,3034` -> `ChaosRunHost.Toys.cs:145-160,259-275`): matches.
  - Intrusive Thoughts (`ChaosModeService.cs:2826-2839,3003-3013` -> `ChaosRunHost.Toys.cs:19-21,218-228`): matches (localized fallback via `chaos_thought_fallback`).
  - Spanker redirect gate (`ChaosModeService.cs:407-408` -> `ChaosDvdOverlay.cs:43-44`): matches.
  - Rabbit intersection (`ChaosDvdOverlay.cs:393-398` + `BubbleService.cs:2014-2023` -> `ChaosDvdOverlay.cs:112` + `BubbleOverlay.cs:999-1004`): matches.
  - Bubble sweep (`ChaosDvdOverlay.cs:390` + `BubbleService.cs:324-339,4895-4896` -> `ChaosDvdOverlay.cs:272-273` + `BubbleOverlay.cs:969-987`): missing `AnchorPop(b)` on swept live snap -> **TAKEN (#5976)**.
  - Blindfold lesson `IsScreenBusy()` (`ChaosLessonHooks.cs:261-265` -> `ChaosRunHost.cs:718`): missing `ChaosDvdOverlay.AnyActive` -> **TAKEN (#5885)**.

---

#### 3. `TAKEN` Gaps

1. **Blindfold lesson `IsScreenBusy()` includes `ChaosDvdOverlay.AnyActive` — TAKEN (`#5885`)**
   - **PR**: `#5885` (`avalonia-port/cloud-r72-s12-chaos-overlay-window-2` -> `port/7.2`, *"port(chaos): count blindfold busy effects"*)
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Chaos/ChaosLessonHooks.cs:261-265` (`IsScreenBusy()` returns true when `ChaosDvdOverlay.AnyActive` is true, so snapping a live bubble while a DVD/thought logo flies ticks the `blindfold` lesson).
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs:718` only checks `ChaosGifCascadeOverlay.IsRaining`.
   - **Diff evidence**: `#5885` adds `ChaosRunHost.LessonScreenBusy()` (`CCP.Avalonia/Views/Chaos/ChaosRunHost.cs` hunk lines 70-71: `|| ChaosDvdOverlay.AnyActive`), wires `OnDefused` to it, and adds `ChaosRunHostTests.Blindfold_checks_live_video_and_dvd_after_windows_expire`.

2. **DVD-swept live bubble snaps anchor `ChaosLastPopX/Y` (`AnchorPop`) — TAKEN (`#5976`)**
   - **PR**: `#5976` (`avalonia-port/agy-chaos-skia-fx` -> `sync/73-linux`, *"port(chaos-skia-fx): Rabbit Caller halo, dual disarm and snap burst on every snap"*)
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Chaos/ChaosDvdOverlay.cs:390` -> `ConditioningControlPanel/Services/BubbleService.cs:337` -> `Bubble.Pop()` (`:4895-4896`) records `ChaosLastPopXDip/YDip` before invoking `_onDefuse`, so floating score/reward pop-text anchors at the snapped bubble.
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Overlays/BubbleOverlay.cs:980-984` (`PopChaosInRect`) called `if (b.Snap()) { SnapBurst(b); Field.ChaosDefused?.Invoke(b); RequestFrame(); }` without calling `AnchorPop(b)` (unlike `PopChaos` at `:945`).
   - **Diff evidence**: `#5976` routes `PopChaosInRect` through `PopChaos(b)` -> `SnapLive(b)` (`CCP.Avalonia/Views/Overlays/BubbleOverlay.cs` hunks lines 168-205), which calls `AnchorPop(b)`, `SnapBurst(b)`, and `Field.ChaosDefused?.Invoke(b)`.

*(Note: open PR `#3433` on `avalonia-port/cloud-r72-parity-dedupe` cleans up the duplicate `chaos-dvd-overlay` row in `docs/avalonia-parity.html`; open PR `#4339`'s Intrusive Thoughts freeze-gate slice is already on `agy/base` at `ChaosRunHost.Toys.cs:218`.)*

---

#### 4. `SKIPPED` Owner-Area Gaps

None. (`chaos-dvd-overlay` does not touch Super, Brain Drain / Undertow, installer/signing/release, presets door, or pink comfort.)

---

#### 5. `FREE` Candidates

*(Both candidates are small, independent, touch `CCP.Avalonia/Views/Chaos/ChaosDvdOverlay.cs`, and can be shipped separately or batched together in ~100 total lines.)*

##### FREE 1: Forward `w.Topmost` (`ChaosPinOnTop`) in `ChaosDvdOverlay.PrepareWindow`
- **Title**: Pass `topmost: w.Topmost` in `ChaosDvdOverlay.PrepareWindow` so unpinned DVD overlays are not forced topmost on Windows
- **WPF (`origin/main`)**:
  - `ConditioningControlPanel/Chaos/ChaosDvdOverlay.cs:164` (`Topmost = ChaosWindowZ.BornTopmost`), `:473-486` (`ApplyExStyles` sets `WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE | WS_EX_TRANSPARENT` without forcing `HWND_TOPMOST`).
  - `ConditioningControlPanel/Chaos/ChaosDvdHostOverlay.cs:112,128-138` (same for shared host).
  - `ConditioningControlPanel/Chaos/ChaosWindowZ.cs:31-35,47-53` (`PinTopmost = false` keeps windows non-topmost / demotes via `HWND_NOTOPMOST`).
- **Avalonia (`agy/base`)**:
  - `CCP.Avalonia/Views/Chaos/ChaosDvdOverlay.cs:36-37`: `PrepareWindow` calls `X11Overlay.SetClickThrough(w, true) && X11Overlay.SetOverrideRedirect(w, bounds)` without `topmost: w.Topmost`.
  - `CCP.Avalonia/Platform/X11Overlay.cs:346` defaults `topmost = true`, and `CCP.Avalonia/Platform/Win32Overlay.cs:235-241` calls `SetStacking(hwnd, topmost)` (`HWND_TOPMOST`), overriding `w.Topmost = false` set at `ChaosDvdOverlay.cs:148` (`NewWindow`) and `:192` (`AddLabel`).
  - `PrepareClickableWindow` (`ChaosDvdOverlay.cs:46-47`) already passes `topmost: w.Topmost`, as do `ChaosEStimOverlay.cs:171` and open PRs `#5626` (`ChaosPopText`) and `#5972` (`ChaosGifCascadeOverlay`).
- **Files to change**:
  - `CCP.Avalonia/Views/Chaos/ChaosDvdOverlay.cs` (pass `topmost: w.Topmost` in `PrepareWindow` via a minimal `ConfigureWindow` / `SetOverrideRedirect` seam matching `#5626`)
  - `Tests/CCP.Avalonia.Tests/ChaosDvdOverlayTests.cs` (TDD test verifying `PrepareWindow` forwards `ChaosPinOnTop` (`true` and `false`) for both shared-host and per-logo windows)
- **Est. lines**: 45
- **Safety-adjacent**: `no`

##### FREE 2: Include Spanker clickable per-logo windows in `ChaosDvdOverlay.Windows` during shared-host mode
- **Title**: Include `LogoWindows` alongside `_window` in `ChaosDvdOverlay.Windows` so Spanker logos re-stack above mandatory video in shared-host mode
- **WPF (`origin/main`)**:
  - `ConditioningControlPanel/Chaos/ChaosDvdOverlay.cs:204-205`: with Spanker capstone worn, `_clickable = true` and `_useHost = _sharedHost && !_clickable` (`false`), so clickable logos stay per-logo windows even when `ChaosDvdSharedHost` is on.
  - `ConditioningControlPanel/Chaos/ChaosDvdOverlay.cs:135-139` (`RaiseActive`): raises BOTH `ChaosDvdHostOverlay.RaiseActive()` (if `_sharedHost`) AND every active `!w._useHost` per-logo window (`foreach (var w in _active) if (!w._useHost) ChaosWindowZ.RaiseTopmost(w)`).
  - `ConditioningControlPanel/Services/Chaos/ChaosModeService.cs:757`: `RaiseGameLayerAboveVideo()` calls `ChaosDvdOverlay.RaiseActive()`.
- **Avalonia (`agy/base`)**:
  - `CCP.Avalonia/Views/Chaos/ChaosDvdOverlay.cs:64`: `internal static IReadOnlyList<Window> Windows => _window != null ? new[] { _window } : LogoWindows.Values.Concat(Pool).ToArray();`
  - When `ChaosDvdSharedHost == true` (`_window != null`) and `SpankerRedirect() == true`, `AddLabel` (`ChaosDvdOverlay.cs:186-218`) puts each clickable logo in `LogoWindows[l]`, yet `Windows` returns only `[_window]`.
  - `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs:1114-1119` (`RaiseDvdAboveVideo`) iterates `ChaosDvdOverlay.Windows`, so clickable Spanker logos launched in shared-host mode are never raised above a playing mandatory video on video open/activate/click or the periodic 4th tick.
- **Files to change**:
  - `CCP.Avalonia/Views/Chaos/ChaosDvdOverlay.cs` (`:64`: return `_window` when non-null concatenated with `LogoWindows.Values` and `Pool`)
  - `Tests/CCP.Avalonia.Tests/ChaosDvdVideoRestackTests.cs` (TDD test with `ChaosDvdSharedHost = true` and `SpankerRedirect = () => true` asserting `RaiseDvdAboveVideo()` / `RaiseGameLayerAboveVideo()` raises both the shared host and the visible Spanker clickable logo window(s))
- **Est. lines**: 55
- **Safety-adjacent**: `no`

---

#### 6. Minor Non-Blocking Notes (Not Separate Candidates)
- **Stale comment**: `CCP.Core/Services/Chaos/ChaosDvdFlock.cs:39-40` still says *"The rabbit split (SplitInTwo) is not here..."* even though it is implemented at lines 153-165.
- **Live desktop verification**: Real X11/Win32 stacking and Spanker clickable no-activate hit-testing over a live mandatory video remain unchecked in headless CI (as noted in the parity ledger).


---

## Row 02: `chaos-hud-window`

> **Verifier correction applied (Wave 1 `_verify_wave1.md`):** Original FREE #3 (`ChaosHudWindow.RaiseToTopmost()` -> `X11Overlay.RaiseManaged`) was **DROPPED as dead code** (`git grep -n "RaiseToTopmost" agy/base -- CCP.Avalonia/ Tests/` has 0 callers; `ChaosRunHost.KeepChromeTopmost` at `ChaosRunHost.cs:75,1097-1101` already calls `X11Overlay.RaiseManaged(_hud)` directly). Only FREE #1 and FREE #2 remain in the verified master table below.

### Parity Scout Report: `chaos-hud-window`

- **Lane**: `agy3-scout4`
- **Date**: 2026-11-29
- **WPF spec ref**: `origin/main` @ `3e548931e`
- **Avalonia target ref**: `agy/base` @ `ab1886865`
- **Summary counts**: `TAKEN`: 3 (PRs #5884, #5637, #5213) · `SKIPPED`: 0 · `FREE`: 3

---

#### 1. Ledger Summary (`docs/avalonia-parity.html` on `agy/base`)

`chaos-hud-window` appears **3 times** in `docs/avalonia-parity.html` (duplicate rows after reconcile merge; PR `#3433` deduplicates ledger rows):

| Line | Row ID | Status | WPF Reference | Avalonia Counterpart |
|------|--------|--------|---------------|----------------------|
| 584 | `chaos-hud-window` | `stub` | `ConditioningControlPanel/Chaos/ChaosHudWindow.xaml`, `ConditioningControlPanel/Chaos/ChaosHudWindow.xaml.cs` | `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml`, `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs` |
| 613 | `chaos-hud-window` | `stub` | same | same |
| 634 | `chaos-hud-window` | `stub` | same | same |

**Current consolidated notes across all 3 entries**:
- Input region tracks strip (`116px`) vs panel (`300px`) on X11 and Windows (`ChaosHudWindow.axaml.cs:697`; WPF `:16`). Native Wayland desktop click-through remains unavailable.
- User path reaches the HUD via DtRH boot-error -> scripted first descent or Warren hub -> FALL IN (`GameWindow.Dtrh.cs` `LaunchDtrhLegacy`, #3481).
- Bundled neutral portrait is linked and shown (`ChaosHudPortraitTests.cs`, #3481).
- Real Core `ChaosRunState` / `ChaosSidebarBoon` bound (`ChaosHudLiveRunTests.cs`); in-run pause/wake-up buttons route to `ChaosRunHost`; pre-run sidebar lifecycle, loadout sync, and commands are now ported (`ChaosRunHost.Sidebar.cs`, `ChaosLoadoutSidebarTests.cs` — older note on lines 613/634 claiming pre-run sidebar commands are missing is stale).
- Pointer grace uses Win32 `GetCursorPos` / X11 `XQueryPointer` with hold-while-unknown (`ChaosHudWindow.axaml.cs:441-629`, `ChaosHudGraceTests.cs`) and XWayland stale-pointer filtering (`X11Pointer.cs:48-65`, hand-ported from #4754); native Wayland still lacks a compositor pointer source for full WPF `ChaosHudWindow.xaml.cs:334` parity.
- Heat-bar shimmer ported on the HUD tween pump (`ChaosHudWindow.StartLustShimmer`, `ChaosHudShimmerTests.cs`, #3757).
- Icons: intentional divergence per decision `fluent-icons 2026-10-10` (Fluent `IconGlyph`/`IconLabel` replace emoji glyphs; Core boon tile glyphs deferred to L12).
- Cross-row note in ledger ("nine of ten payload kinds") belongs to `chaos-overlay-window` / `chaos-mode-service`, not `ChaosHudWindow`.

---

#### 2. Runtime Hooks Checked

1. **`App.xaml.cs` class handlers (`origin/main`)**:
   - `ConditioningControlPanel/App.xaml.cs:1518-1532`: `ComboBox.LoadedEvent` de-layers ComboBox popups (`ChaosHudWindow` has no ComboBox).
   - `ConditioningControlPanel/App.xaml.cs:2117-2118`: `Window.LoadedEvent` calls `WindowChromeHelper.ApplyDarkTitleBar(w)` — explicitly a no-op on chromeless/transparent windows like `ChaosHudWindow`.
   - `ConditioningControlPanel/App.xaml:36-42`: documents `HasDropShadow=False` on ToolTips; Avalonia tooltips are non-layered so no drop-shadow deadlock exists.
2. **Window lifecycle & Win32 styles (`SourceInitialized`, `Closed`)**:
   - WPF `ChaosHudWindow.xaml.cs:30`: `Topmost = ChaosWindowZ.BornTopmost` -> Avalonia `ChaosHudWindow.axaml.cs:185`: `Topmost = CoreSettings.Current.ChaosPinOnTop`.
   - WPF `ChaosHudWindow.xaml.cs:102, 969-979`: `SourceInitialized -> ApplyExStyles()` adds `WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE` so HUD clicks never steal focus -> **GAP on `agy/base`** (`ChaosHudWindow.axaml.cs:257` only calls `UpdateInputRegion()`, omitting `X11Overlay.SetPassive(this)`): **TAKEN (#5884)**.
   - WPF `ChaosHudWindow.xaml.cs:87-92`: `Closed` stops `_streakJitterTimer`, `_collapseRecheck`, `_openDwell` -> Avalonia `ChaosHudWindow.axaml.cs:245-255` stops all three plus `_tweenTimer`, clears `_tweens`, and disposes `_portrait.Source as Bitmap`.
3. **Code-set styles, animations, and tooltips**:
   - All juice animations (`StartLustShimmer`, `UpdateClockEndRush`, `SetRippleReadyVisual`, `SetCursorOnLive`, `SetFocusLowVisual`, `FlashFocusBar`, `OnComboChanged` + `UpdateStreakJitter`, `FlashShields`, `PulseShields`, `PulseScore`, `OnMultiplierChanged`/`ApplyMult`, `Animate`/`Collapse`) verified line-for-line against WPF `ChaosHudWindow.xaml.cs:108-947` -> **MATCHED** on `agy/base` (`ChaosHudWindow.axaml.cs:293-1220`).
   - Bundled `Fredoka` display font is registered app-wide (`CCP.Avalonia/Program.cs:354-355`, `CCP.Avalonia.csproj:289-293`), so `FontFamily="Fredoka, Segoe UI"` (`ChaosHudWindow.axaml:211, 321`) resolves.
   - `AttachHudTips()` (`ChaosHudWindow.xaml.cs:142-190`) uses `Services/Chaos/ChaosTips.cs:57-58` (`InitialShowDelay = 250`, `ShowDuration = 30000`) -> **GAP on `agy/base`** (`ChaosHudWindow.axaml.cs:376-395` omits both): **FREE #2**.
4. **`MainWindow` / Panic / `ChaosModeService` wiring**:
   - WPF `MainWindow.xaml.cs:1780-1794` & `ChaosModeService.cs:288-293`: in ladder mode (`PanicOverridesAll == false`), panic closes an open Prize Counter first, then hands off to `OnPanicKeyDuringRun()` (1st press holds via `ToggleManualPause()` -> `_hud.SetPausedUi(true)`, 2nd press surfaces via `RequestStop()`) -> **GAP on `agy/base`** (`MainShellWindow.PanicKey.cs:161-174`, `ChaosRunHost.cs:1519`, plus `ChaosHudWindow.SetPausedUi(true)` at `:885-891` missing `UpdateInputRegion()`): **TAKEN (#5884)**.
   - WPF `ChaosModeService.cs:586-733` (`ShowLoadoutSidebar`, `CloseLoadoutSidebar`, `UnequipFromSidebar`, `OpenWarrenAt`, `CloseWarrenPhase`, `StartRunFromSidebar`, `RefreshSidebarLoadout`): ported in `ChaosRunHost.Sidebar.cs:15-97`, except `RunModifiers` puts Utility boons before `PurchasedUpgrades` (inverted vs WPF `:698-732`) -> **TAKEN (#5637)**.
   - WPF `ChaosModeService.cs:745-805` (`RaiseGameLayerAboveVideo`, `KeepChromeTopmost`) -> Avalonia `ChaosRunHost.cs:75, 1097-1143` raises `_hud` via `X11Overlay.RaiseManaged(_hud)`. However `ChaosHudWindow.RaiseToTopmost()` (`ChaosHudWindow.axaml.cs:1264-1272`) still toggles `Topmost = false; Topmost = true;` instead of focus-free `X11Overlay.RaiseManaged(this)` -> **FREE #3**.
   - WPF `ChaosHudWindow.xaml:151, 162, 167, 303, 308` use `MouseLeftButtonDown` -> Avalonia `ChaosHudWindow.axaml:174, 185, 190, 305, 310` use `PointerPressed` and `Strip_Click` / `SideLeft_Click` / `SideRight_Click` (`ChaosHudWindow.axaml.cs:476-480, 724-738`) do **not** guard `IsLeftButtonPressed` -> **FREE #1**.

---

#### 3. `TAKEN` Gaps (Verified Against Open PR Diffs)

##### TAKEN #1 — HUD passive focus (`WS_EX_NOACTIVATE`), held-pause input region, and ladder panic handoff (`#5884`)
- **PR**: `#5884` (`avalonia-port/cloud-r72-s12-chaos-hud-window-1` -> `port/7.2`, *"port(chaos): restore HUD panic and passive focus"*)
- **WPF (`origin/main`)**:
  - `ConditioningControlPanel/Chaos/ChaosHudWindow.xaml.cs:102, 969-979` (`ApplyExStyles` adds `WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE`).
  - `ConditioningControlPanel/Chaos/ChaosHudWindow.xaml.cs:579-604` (`SetPausedUi(true)` expands the full 300px panel as interactive).
  - `ConditioningControlPanel/MainWindow/MainWindow.xaml.cs:1780-1794` and `ConditioningControlPanel/Services/Chaos/ChaosModeService.cs:288-293` (ladder panic closes Prize Counter, then 1st press holds descent and pins HUD open, 2nd press surfaces with recap).
- **Avalonia (`agy/base`)**:
  - `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs:257` omits `X11Overlay.SetPassive(this)` on `Opened`.
  - `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs:885-891` omits `UpdateInputRegion()` in `SetPausedUi(true)`, leaving the expanded pause panel clipped to a 116px hit region.
  - `CCP.Avalonia/Views/Windows/MainShellWindow.PanicKey.cs:161-174` & `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs:1519` lack `OnPanicKeyDuringRun()` and pre-handoff `CloseCounterForPanic()`.
- **PR diff evidence**: `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs` (adds `SetPassive = X11Overlay.SetPassive`, invokes `SetPassive(this)` on `Opened`, calls `UpdateInputRegion()` in `SetPausedUi(true)`), `CCP.Avalonia/Views/Chaos/ChaosRunHost.cs` (`OnPanicKeyDuringRun`), `CCP.Avalonia/Views/Games/GameWindow.PrizeCounter.cs` (`CloseCounterForPanic`), `CCP.Avalonia/Views/Windows/MainShellWindow.PanicKey.cs` (descent handoff), `Tests/CCP.Avalonia.Tests/ChaosHudPanicTests.cs`.

##### TAKEN #2 — HUD `RunModifiers` ordering: upgrades before Utility lifetime boons (`#5637`)
- **PR**: `#5637` (`avalonia-port/cloud-r72-s10-chaos-hud-window-1` -> `port/7.2`, *"port(chaos): order HUD modifiers"*)
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Chaos/ChaosModeService.cs:698-732` appends `PurchasedUpgrades` (`:699-713`) before `ChaosBoonCategory.Utility` boons (`:716-732`).
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Chaos/ChaosRunHost.Sidebar.cs:75-96` appends `Utility` boons (`:75-85`) before `PurchasedUpgrades` (`:90-96`).
- **PR diff evidence**: `CCP.Avalonia/Views/Chaos/ChaosRunHost.Sidebar.cs` moves the `PurchasedUpgrades` loop ahead of the `ChaosBoonCategory` loop; `Tests/CCP.Avalonia.Tests/ChaosLoadoutSidebarTests.cs` asserts ordering in both preview and live run.

##### TAKEN #3 — Deterministic collapse-grace timer test seam (`#5213`)
- **PR**: `#5213` (`avalonia-port/cloud-r72-flake-chaos-hud-grace-timer` -> `port/7.2`, *"Make chaos HUD grace timer tests deterministic"*)
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs:429, 489, 505-540` & `Tests/CCP.Avalonia.Tests/ChaosHudGraceTests.cs` rely on wall-clock `DispatcherTimer` / `Task.Delay`.
- **PR diff evidence**: adds `ChaosHudWindow.ICollapseTimer`, `CreateCollapseTimer`, `CollapseNow` and deterministic `CollapseClock` in `ChaosHudGraceTests.cs` (test-determinism fix, no runtime behavior change).

---

#### 4. `SKIPPED` Owner-Area Gaps

None in `chaos-hud-window`. (Platform blockers — native Wayland desktop click-through and Wayland cross-surface pointer query — are non-owner OS/compositor limitations already tracked in the ledger.)

---

#### 5. `FREE` Candidates

##### FREE #1
- **Title**: Restrict `ChaosHudWindow` strip expand and side-switch pointer handlers to left mouse button
- **WPF (`origin/main`)**: `ConditioningControlPanel/Chaos/ChaosHudWindow.xaml:151, 162, 167, 303, 308` bind `Strip_Click`, `SideLeft_Click`, and `SideRight_Click` to `MouseLeftButtonDown` (`ConditioningControlPanel/Chaos/ChaosHudWindow.xaml.cs:244-248, 434-448`), so only a left click expands the strip or toggles the left/right screen edge; right-clicking (which casts Ripple mid-run) and middle-clicking are ignored.
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml:174, 185, 190, 305, 310` bind `PointerPressed` (fires for all mouse buttons), and `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs:476-480` (`Strip_Click`), `:724-730` (`SideLeft_Click`), and `:732-738` (`SideRight_Click`) do not check `e.GetCurrentPoint(this).Properties.IsLeftButtonPressed` (whereas `PocketTile_Click` at `:915-919` already does). Right-clicking the strip cancels dwell and expands the panel; right-clicking a side toggle flips and persists `ChaosHudOnRight`.
- **Files to change**:
  - `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs`
  - `Tests/CCP.Avalonia.Tests/ChaosHudGraceTests.cs` (or new `Tests/CCP.Avalonia.Tests/ChaosHudInputTests.cs`)
- **Est. lines**: 60
- **Safety-adjacent**: `no`

##### FREE #2
- **Title**: Apply WPF `ChaosTips` 250 ms show delay and 30 s auto-dismiss to `ChaosHudWindow` hover cards
- **WPF (`origin/main`)**: `ConditioningControlPanel/Chaos/ChaosHudWindow.xaml.cs:142-190` attaches all 22 sidebar hover cards via `ChaosTips.Attach(...)`; `ConditioningControlPanel/Services/Chaos/ChaosTips.cs:57-58` sets `ToolTipService.SetInitialShowDelay(target, 250)` and `ToolTipService.SetShowDuration(target, 30000)`.
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs:376-395` (`AttachTip`) calls only `ToolTip.SetTip(target, sp)`, leaving Avalonia's 400 ms default show delay and no 30 s expiry (tooltips stay open indefinitely while hovered). Reuse the proven pattern from `CCP.Avalonia/Views/Chaos/ChaosHubWindow.axaml.cs:813-832` (`ToolTip.SetShowDelay(target, 250)` plus a 30 s one-shot `DispatcherTimer` driven by `ToolTip.IsOpenProperty` and stopped on close/detach — ideally a single window-owned timer stopped in `ChaosHudWindow`'s `Closed` handler at `:245-255` to avoid 22 separate timers).
- **Files to change**:
  - `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs`
  - `Tests/CCP.Avalonia.Tests/ChaosHudTooltipTests.cs`
- **Est. lines**: 85
- **Safety-adjacent**: `no`

##### FREE #3
- **Title**: Use focus-free `X11Overlay.RaiseManaged` in `ChaosHudWindow.RaiseToTopmost()`
- **WPF (`origin/main`)**: `ConditioningControlPanel/Chaos/ChaosHudWindow.xaml.cs:983` delegates `RaiseToTopmost()` to `ConditioningControlPanel/Chaos/ChaosWindowZ.cs:40-56`, which re-asserts `HWND_TOPMOST` via `SetWindowPos(..., SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE)` without toggling `Topmost` off/on (and demotes with `Topmost = false` + `HWND_NOTOPMOST` when `!PinTopmost`).
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs:1264-1272` implements `RaiseToTopmost()` by toggling `Topmost = false; Topmost = true;` (causing WM topmost churn on X11 and Avalonia style rebuild on Win32), even though `CCP.Avalonia/Platform/X11Overlay.cs:662-691` (`RaiseManaged`, which delegates to `Win32Overlay.Raise` on Windows and `_NET_WM_STATE_ABOVE` + `RestackXid` on X11) already exists and is what `ChaosRunHost.cs:75, 1101` uses to raise `_hud`. Route the pinned branch of `RaiseToTopmost()` through `X11Overlay.RaiseManaged(this)` (ensuring `Topmost = true` if previously demoted) with an internal test seam matching `SetPassive` / `InputRegionOverride`.
- **Files to change**:
  - `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs`
  - `Tests/CCP.Avalonia.Tests/ChaosHudGraceTests.cs` (or `ChaosHudInputTests.cs`)
- **Est. lines**: 45
- **Safety-adjacent**: `no`


---

## Row 03: `ctrl-ambient-fx-canvas`

> **Verifier correction applied (Wave 1 `_verify_wave1.md`):** Original FREE #3 (`MotionFx.PanelQuiet`) was **SPLIT into Part 3A (~160 lines, safety-adjacent: yes) and Part 3B (~115 lines, safety-adjacent: no)** because flipping `Env.AllowAmbientLoops` to `AmbientAllowedByLevel && !PanelQuiet` while updating only `LauncherWindow.Fx.cs` would silently park 11 additional non-panel show/launcher callers that WPF (`origin/main`) explicitly switched to `AmbientAllowedByLevel` / `ParticlesAllowedByLevel`: `RemoteHudWindow.cs:44`, `AvatarTubeWindow.DescentFuse.cs:51`, `TeaseRevealPopup.axaml.cs:159`, `TakeoverOrb.cs:370`, `FirstShowEffects.cs:65`, and 6 more `LauncherWindow` partials (`BadgeMotion.cs:25`, `Comets.cs:20`, `Depth.cs:89,110,206`, `Doors.cs:595`, `Sheen.cs:35,59`, `Veil.cs:88`). Also cross-referenced `docs/avalonia-main-sync-20261124.html` row 142 (`s19-panel-quiet`, `#5671` landed row 143 only) and `#5871` (superseded on `agy/base`).

### Parity Scout Report: `ctrl-ambient-fx-canvas`

- **Lane**: `agy3-scout4` (read-only)
- **WPF Spec Ref**: `origin/main` (`3e548931`)
- **Avalonia Target Ref**: `agy/base` (`ab1886865d`)
- **Counts**: `TAKEN`: **1** (`#5863`) | `SKIPPED`: **0** | `FREE`: **3** (Part 1 + Part 2 Skia additive/render proof, plus `PanelQuiet` / `RunDuringShow` show stand-down)

---

#### 1. Ledger Summary (`docs/avalonia-parity.html` on `agy/base`)

Two duplicate rows exist for `ctrl-ambient-fx-canvas` (open PR `#3433` is a ledger-dedupe PR, not an implementation PR):

| Occurrence | Line | Status | WPF Reference | Avalonia Reference | Key Notes |
|---|---|---|---|---|---|
| 1 | `546` | `stub` | `ConditioningControlPanel/Controls/AmbientFxCanvas.cs` | `CCP.Avalonia/Controls/AmbientFxCanvas.cs` | Radial-ellipse port works; Avalonia lacks additive blend so glow compositing differs; no standalone render proof. Hidden-tab parking proven by `PlaySpiralBleedTests`. `FrameClock` on shared beat. Core `EdgeDriftMath`/`EdgeFogMath` shared. Fog puffs (`FogDrift`) use isolated Skia `Plus` layer with `DrawingContext` fallback (`CCP.Avalonia/Controls/AmbientFxCanvas.Skia.cs:25`, from `#5281`). Part B: other layers and shared compositing remain; standalone render proof remains missing. |
| 2 | `553` | `stub` | `ConditioningControlPanel/Controls/AmbientFxCanvas.cs` | `CCP.Avalonia/Controls/AmbientFxCanvas.cs` | Same base notes plus: `Open: AmbientFxCanvas.Env has no automatic tier or OS reduced-motion detection (moved from shell-tab-fx-takeover-lab-status).` |

##### Stale Ledger Note Verification
The Open note at `docs/avalonia-parity.html:553` is **already resolved on `agy/base`**:
- **Automatic tier escalation**: Implemented via `PerformanceTierRule.Resolve` (`CCP.Core/Services/UI/PerformanceTierRule.cs:17-24`, thresholds 8/16 matching `origin/main:ConditioningControlPanel/Services/PerformanceProfile.cs:23-54`), called by `AmbientFxCanvas.Env.SettingsTier` (`CCP.Avalonia/Controls/AmbientFxCanvas.cs:1415-1423`) with live `HeavyElementCount` (`:1440-1441`: `FlashOverlay.OnScreen + BubbleOverlay.Field.Bubbles.Count`), plus Avalonia's CPU software-render floor (`Platform/SoftwareRender.cs:43`, `:1410,1434-1437`, covered by `Tests/CCP.Avalonia.Tests/SoftwareRenderTierTests.cs`).
- **OS reduced-motion detection**: Implemented via `UiMotionPreference.ResolveLevel` and `UiMotionPreference.AnimationsEnabled` (`CCP.Avalonia/Platform/UiMotionPreference.cs:10-48`, `SPI_GETCLIENTAREAANIMATION = 0x1042` on Windows matching `origin/main:ConditioningControlPanel/Services/MotionFx.cs:36-54`), called by `AmbientFxCanvas.Env.Level` (`CCP.Avalonia/Controls/AmbientFxCanvas.cs:1463-1465`). Non-Windows retains the user setting (WPF is Windows-only).

##### Boundary with `shell-ambient-fx`
- `shell-ambient-fx` (`docs/avalonia-parity.html:65`) owns the shell tab registry (`ConditioningControlPanel/MainWindow/MainWindow.AmbientFx.cs` ↔ `CCP.Avalonia/Views/Windows/MainShellWindow.AmbientFx.cs`: `_tabFxCanvases`, `RegisterTabFx`, `EnsureTabFx`, `SwitchTabFx`; open PR `#5965` adds tests to `TabAmbientRegistryTests.cs` for that row).
- `ctrl-ambient-fx-canvas` owns the `AmbientFxCanvas` control (`AmbientFxCanvas.cs`, `AmbientFxCanvas.Skia.cs`, `AmbientFxCanvas.EdgeFog.cs`, `AmbientFxCanvas.Vault.cs`) and its `AmbientFxCanvas.Env` environment/gate facade (`PerformanceProfile` / `MotionFx` / `FxTheme` counterpart). Its `Pause()` / `Resume()` contract consumed by `MainShellWindow.AmbientFx.cs` is complete (`CCP.Avalonia/Controls/AmbientFxCanvas.cs:331-342`).

---

#### 2. Runtime Hooks Checked

| Hook / Subsystem | WPF (`origin/main`) | Avalonia (`agy/base`) | Verdict |
|---|---|---|---|
| **App.xaml.cs palette & `ModChanged`** | `App.xaml.cs:2122,2130,2152` seeds `FxTheme.ApplyForActiveMod()` at startup and on `Mods.ModChanged` / `LiveEvent.EventChanged` (`LiveEvent` never fires, `:2143`). `AmbientFxCanvas.cs:767,781,797-814` hooks `App.Mods.ModChanged`. | `CCP.Avalonia/App.axaml.cs:566-578` calls `AmbientFxCanvas.Env.ApplyPalette(Mods)` at startup and before forwarding `CoreMods.ModChanged`; `AmbientFxCanvas.cs:698,710,722-726` hooks/unhooks `CoreMods.ModChanged` and marshals to `Dispatcher.UIThread`. | Parity met |
| **App.xaml.cs show-running (`PanelQuiet`) & `AmbientChanged`** | `App.xaml.cs:796,807` (`IsSessionRunning`/`IsEngineRunning`) → `MotionFx.SetShowRunning` (`MotionFx.cs:111-131`) → `PanelQuiet` (`:97-101`) & `AmbientChanged` (`:108`). `AmbientFxCanvas.cs:200,768-769,782,791-795,863-864` gates on `!_config.RunDuringShow && MotionFx.PanelQuiet`. `MainWindow.UiUpdates.cs:2536` (`ChkAutoPerformance_Changed`) calls `RaiseAmbientChanged()`. `LauncherWindow.Fx.cs:260,268` sets `RunDuringShow = true` & checks `AmbientAllowedByLevel`. | **Missing.** No `AmbientFxConfig.RunDuringShow`, no `Env.ShowRunning` / `Env.PanelQuiet` / `Env.AmbientAllowedByLevel`, `ShouldRun()` (`AmbientFxCanvas.cs:808-812`) never parks during a show, `ChkAutoPerformance_Changed` (`PerformanceSettingsSection.axaml.cs:211-217`) never calls `RaiseMotionGateChanged()`, engine/session start/stop (`MainShellWindow.StartStop.cs:154-223`, `App.axaml.cs:1663-1666`) never notify `Env`, and `RaiseMotionGateChanged()` (`:1400`) does not marshal off-thread callers to `Dispatcher.UIThread`. | **FREE (Candidate 3)** |
| **Control lifecycle & visibility** | `AmbientFxCanvas.cs:380-382,762-787,816-836`: `Loaded`, `Unloaded`, `IsVisibleChanged`, window `Activated`/`Deactivated`/`StateChanged`. | `AmbientFxCanvas.cs:282,692-765`: `Loaded`, `OnAttachedToVisualTree`, `OnDetachedFromVisualTree`, `OnPropertyChanged(IsVisibleProperty)`, `EffectiveVisibility.Watch` (ancestor visibility), window `IsActive` & `WindowState` observables. | Parity met |
| **Frame clock** | `Controls/FrameClock.cs:33` (`CompositionTarget.Rendering`, 4ms slack). | `Controls/Fx/FrameClock.cs:40-250` (`TopLevel.RequestAnimationFrame`, shared `TopLevelFrameSource` beat, self-sleeping when gated/hidden/minimized). | Parity met |
| **MainWindow / Panic / BankFx / EventFx** | `MainWindow.BankFx.cs:641` calls `_bankLayer?.Stop()` → `ForceLandTokens()` (`AmbientFxCanvas.cs:461,627-641`). `MainWindow.EventFx.cs:89-201` shared burst canvas. | `MainShellWindow.BankFx.cs:77` calls `_bankLayer?.Stop()` → `ForceLandTokens()` (`AmbientFxCanvas.cs:352,566-579`). `MainShellWindow.EventFx.cs:99-100` stops burst canvases. | Parity met |
| **Code-set paint / blend / sprites** | `AmbientFxCanvas.cs:360-365,1204-1430`, `EdgeFog.cs:337-358,521-551`, `Vault.cs:88,198-251`: single transparent `FxSurface` `SKCanvas` with `SKBlendMode.Plus` across ALL 11 draw calls (`Dot` 128px + `GlowSprite` 160px 0.28 core + `_vaultShape`). | `FogDrift` (`AmbientFxCanvas.Skia.cs:25-82`) uses isolated Skia `SaveLayer` + `Plus`. `EdgeFog` (`AmbientFxCanvas.EdgeFog.cs:218-245`) uses `PushOpacityMask` + `BitmapBlendingMode.Plus` (tested in `EdgeParticlesTests:144-168`). `DrawTokens` is **TAKEN (#5863)**. `AuroraWash`, `GlowBreath`, `DustField`, `Embers`, `EdgeDrift`, `SheenSweep`, `Burst`, `VaultMotes`, and cross-layer additive compositing still use source-over `DrawingContext` draws. | **TAKEN (#5863)** + **FREE (Candidates 1 & 2)** |
| **Perf governor & resolution scale** | `AmbientFxCanvas.cs:263,916-917,937-955`: half-res CPU `FxSurface` (`0.5` ambient / `1.0` burst/tokens); single threshold `>= 12` fog-only drop. | Intentional Avalonia improvements: GPU/Skia direct render + `SoftwareRender` CPU floor (`Platform/SoftwareRender.cs`); fog-only hysteresis (`NextFogOnly`, `:890-921`, `SoftwareRenderTierTests:102-120`); `AllowFeedbackParticles` keeps click/unlock bursts on CPU floor (`:426,1499-1505`). `FxBisect` (`origin/main:AmbientFxCanvas.cs:857,871`) is internal dev bisect tooling only. | Intentional / N/A |

---

#### 3. `TAKEN` Gaps

##### TAKEN-1: Additive (`SKBlendMode.Plus`) compositing for Bank Tokens (`DrawTokens`)
- **Open PR**: `#5863` (`port(ambient): add bank token glow compositing`, branch `avalonia-port/cloud-r72-s12-ctrl-ambient-fx-canvas-1`, base `port/7.2`).
- **Diff evidence**:
  - `CCP.Avalonia/Controls/AmbientFxCanvas.cs`: adds `_tokColor`, `AddTokenSprites(...)`, and updates `DrawTokens` to submit token halo + core sprites through `ctx.Custom(new FogDrawOp(new Rect(0, 0, w, h), sprites.ToArray(), _tokColor, brush))`.
  - `Tests/CCP.Avalonia.Tests/AmbientFxAdditiveTests.cs`: adds `BankTokenCoreAndHaloAddOnTransparentSurface`.
- **WPF (`origin/main`)**: `ConditioningControlPanel/Controls/AmbientFxCanvas.cs:364,1398-1424` (token halo and core drawn with `SKBlendMode.Plus` onto transparent surface).
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Controls/AmbientFxCanvas.cs:1310-1333` (draws halo and core with source-over `DrawSprite` / `DrawEllipse`).

*(Other open PRs inspected and confirmed NOT overlapping `ctrl-ambient-fx-canvas` code: `#5965` tests `MainShellWindow.AmbientFx` tab registry for `shell-ambient-fx`; `#5941` consumes `AmbientFxCanvas.Env.MotionGateChanged` in `PromoCardWindow.Art.cs`; `#3433` only dedupes `docs/avalonia-parity.html`.)*

---

#### 4. `SKIPPED` (Owner Area)

None. (`AmbientFxCanvas` is a shared control outside Super, Brain Drain / Undertow, installer/signing/release, presets door, and pink comfort. Note: Candidate 3 touches `ChkAutoPerformance_Changed` in `PerformanceSettingsSection.axaml.cs`, which also houses pink-comfort handlers — leave pink-comfort lines untouched.)

---

#### 5. `FREE` Candidates

*(Split so each candidate is independently shippable and <= 300 changed lines including tests, and avoids merge conflicts with open PR `#5863` on `DrawTokens` / `FogDrawOp`.)*

##### FREE Candidate 1 (Part 1 of Skia additive compositing + standalone render proof)
- **Title**: Shared Skia `SKBlendMode.Plus` layer for Aurora, Fog, GlowBreath, Dust, Embers, EdgeDrift, Sheen, and Burst + standalone render proof
- **WPF (`origin/main`)**: `ConditioningControlPanel/Controls/AmbientFxCanvas.cs:360-365,1204-1391,1444-1487` — renders `AuroraWash`, `FogDrift`, `GlowBreath` (`GlowSprite`, 160px, `coreStop = 0.28f`), `DustField`, `Embers`, `EdgeDrift`, `SheenSweep` (18° rotated band), and `Burst` onto a single transparent `SKCanvas` using `SKBlendMode.Plus`, so sprites add both within each layer and across co-active layers (e.g. `AuroraWash | FogDrift | DustField | Embers`) without adding to the opaque window background behind the control.
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Controls/AmbientFxCanvas.cs:1175-1186,1194-1303` and `CCP.Avalonia/Controls/AmbientFxCanvas.Skia.cs:13-82` — only `FogDrift` uses an isolated Skia `SaveLayer` + `Plus` (`DrawFogPlus` / `FogDrawOp`); `AuroraWash`, `GlowBreath`, `DustField`, `Embers`, `EdgeDrift`, `SheenSweep`, and `Burst` still call source-over `DrawSprite` (`DrawingContext.DrawEllipse`), and layers do not add across each other. No standalone render proof test exists for `AmbientFxCanvas`.
- **Files to change**:
  - `CCP.Avalonia/Controls/AmbientFxCanvas.Skia.cs` (keep existing `FogSprite`/`PaintFog`/`FogDrawOp` intact for `#5863` compatibility; add lazy 160px `GlowDot` with `0.28f` core stop, `PlusSprite` struct with optional `SoftGlow` & `AngleDeg`, `PaintPlusSprites` using a single `SKCanvas.SaveLayer` + `SKBlendMode.Plus`, and `PlusLayerDrawOp` with `DrawingContext` fallback)
  - `CCP.Avalonia/Controls/AmbientFxCanvas.cs` (cache `_particleColor`, `_glowColor`, `_flashColor`, `_emberColor`, `_burstColor` alongside existing fallback brushes; collect active sprites from `AuroraWash`, `FogDrift`, `GlowBreath`, `DustField`, `Embers`, `EdgeDrift`, `SheenSweep`, and `Burst` in exact WPF layer order into one `PlusLayerDrawOp` while leaving `DrawEdgeFog` and `DrawTokens` untouched)
  - `Tests/CCP.Avalonia.Tests/AmbientFxSkiaCompositingTests.cs` (new test file — avoids conflict with `#5863` on `AmbientFxAdditiveTests.cs`: verify cross-layer additive blending on transparent surface vs source-over onto opaque background, `GlowBreath` 0.28 core sprite, `SheenSweep` 18° transform, `Burst`/`Dust`/`Embers` additive overlap, and standalone `RenderTargetBitmap` offscreen render proof producing non-blank pixels)
- **Est. lines**: `230`
- **Safety-adjacent**: `no`

##### FREE Candidate 2 (Part 2 of Skia additive compositing — `VaultMotes`)
- **Title**: Additive Skia (`SKBlendMode.Plus`) rendering for `VaultMotes` halo, diamond/circle core, and 4-point glint
- **WPF (`origin/main`)**: `ConditioningControlPanel/Controls/AmbientFxCanvas.Vault.cs:88,198-251` — paints each vault mote's soft radial halo (`Dot`, `4.2x`), core (cut diamond `SKPath` or circle via `_vaultShape` with `BlendMode = SKBlendMode.Plus`), and peak twinkle (`twinkle > 0.93f`) white 4-point cross glint (`SKPaintStyle.Stroke`, `BlendMode = SKBlendMode.Plus`) additively onto the transparent `SKCanvas`, gated by `(layers & AmbientFxLayers.VaultMotes) != 0` (`AmbientFxCanvas.cs:1226`).
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Controls/AmbientFxCanvas.Vault.cs:128-170` and `CCP.Avalonia/Controls/AmbientFxCanvas.cs:1183` — draws halo, diamond/circle core, and 4-point glint via source-over `DrawingContext` primitives (`DrawSprite`, `DrawRectangle`, `DrawEllipse`, `DrawLine`), so overlapping halos/glints do not add and dim against dark backgrounds compared to WPF.
- **Files to change**:
  - `CCP.Avalonia/Controls/AmbientFxCanvas.Vault.cs` (add lightweight `VaultDrawItem` snapshot + `PaintVaultPlus(SKCanvas, ...)` + `VaultDrawOp : ICustomDrawOperation` using isolated `SaveLayer` + `SKBlendMode.Plus` for halo, rhombus `SKPath` / circle, and 4-point glint, falling back to existing `DrawingContext` loop when no `ISkiaSharpApiLeaseFeature` is present; early-return if `_vaultN == 0`)
  - `CCP.Avalonia/Controls/AmbientFxCanvas.cs` (guard `DrawVault` call at `:1183` with `(layers & AmbientFxLayers.VaultMotes) != 0` to match WPF `:1226`)
  - `Tests/CCP.Avalonia.Tests/VaultMotesTests.cs` (add additive compositing test proving overlapping vault mote halos/cores add on transparent surface and composite source-over opaque background, plus diamond + glint Skia render verification)
- **Est. lines**: `155`
- **Safety-adjacent**: `no`

##### FREE Candidate 3 (Show-running stand-down: `PanelQuiet` & `RunDuringShow`)
- **Title**: Port `MotionFx.PanelQuiet` show stand-down, `AmbientFxConfig.RunDuringShow`, and `AutoPerformanceMode` live gate refresh
- **WPF (`origin/main`)**:
  - `ConditioningControlPanel/Services/MotionFx.cs:64,75-131` — `ShowRunning`, `QuietRule(showRunning, autoPerformance) => showRunning && autoPerformance`, `PanelQuiet`, `AmbientAllowedByLevel`, `ParticlesAllowedByLevel`, `AllowAmbientLoops => AmbientAllowedByLevel && !PanelQuiet`, `SetShowRunning(bool)` raising `AmbientChanged` on the UI dispatcher.
  - `ConditioningControlPanel/Controls/AmbientFxCanvas.cs:198-200,768-769,782,791-795,863-864` — `AmbientFxConfig.RunDuringShow`; `ShouldRun()` stops the clock when `!_config.RunDuringShow && MotionFx.PanelQuiet` (ahead of `ReducedFogMayRun()` / `ReducedVaultMayRun()`), and otherwise checks `AmbientAllowedByLevel`.
  - `ConditioningControlPanel/App.xaml.cs:796,807` — `IsSessionRunning` / `IsEngineRunning` setters call `MotionFx.SetShowRunning(_isSessionRunning || _isEngineRunning)`.
  - `ConditioningControlPanel/MainWindow/MainWindow.UiUpdates.cs:2536` — `ChkAutoPerformance_Changed` calls `MotionFx.RaiseAmbientChanged()`.
  - `ConditioningControlPanel/Windows/Launcher/LauncherWindow.Fx.cs:260,268` — checks `MotionFx.AmbientAllowedByLevel` and passes `RunDuringShow = true`.
- **Avalonia (`agy/base`)**:
  - `CCP.Avalonia/Controls/AmbientFxCanvas.cs:40-95,808-812,1398-1400,1468-1469` — lacks `AmbientFxConfig.RunDuringShow`, `Env.ShowRunning`, `Env.QuietRule`, `Env.PanelQuiet`, `Env.AmbientAllowedByLevel`, `Env.ParticlesAllowedByLevel`, and `Env.SetShowRunning`; `ShouldRun()` never parks during an active engine/session run; `RaiseMotionGateChanged()` does not marshal off-thread calls onto `Dispatcher.UIThread`.
  - `CCP.Avalonia/Views/Controls/AppSettings/PerformanceSettingsSection.axaml.cs:211-217` — `ChkAutoPerformance_Changed` does not call `AmbientFxCanvas.Env.RaiseMotionGateChanged()`.
  - `CCP.Avalonia/Views/Windows/MainShellWindow.StartStop.cs:154-223` & `CCP.Avalonia/App.axaml.cs:1663-1666` — engine/session start/stop hooks never call `AmbientFxCanvas.Env.SetShowRunning(...)`.
  - `CCP.Avalonia/Views/Windows/LauncherWindow.Fx.cs:115,192-197` — gates on `Env.AllowAmbientLoops` instead of `Env.AmbientAllowedByLevel` and omits `RunDuringShow = true`.
- **Files to change**:
  - `CCP.Avalonia/Controls/AmbientFxCanvas.cs` (add `AmbientFxConfig.RunDuringShow`; add `Env.ShowRunning`, `Env.QuietRule`, `Env.PanelQuiet`, `Env.AmbientAllowedByLevel`, `Env.ParticlesAllowedByLevel`, `Env.SetShowRunning`; update `Env.AllowAmbientLoops` and `ShouldRun()`; marshal `RaiseMotionGateChanged()` onto `Dispatcher.UIThread` if off-thread while staying synchronous on the UI thread)
  - `CCP.Avalonia/Views/Controls/AppSettings/PerformanceSettingsSection.axaml.cs` (call `AmbientFxCanvas.Env.RaiseMotionGateChanged()` in `ChkAutoPerformance_Changed` only — do not touch pink-comfort code)
  - `CCP.Avalonia/Views/Windows/MainShellWindow.StartStop.cs` & `CCP.Avalonia/App.axaml.cs` (sync `AmbientFxCanvas.Env.SetShowRunning(CoreEngine.IsRunning || CoreSession.IsSessionRunning)` on `OnEngineStarted`/`OnEngineStopped` and `Sessions.Started`/`Sessions.Stopped`, wrapped exception-safe)
  - `CCP.Avalonia/Views/Windows/LauncherWindow.Fx.cs` (use `Env.AmbientAllowedByLevel` at `:115,:192` and pass `RunDuringShow = true` at `:193-197`)
  - `Tests/CCP.Avalonia.Tests/AmbientFxPanelQuietTests.cs` (new unit + headless UI test: `QuietRule` truth table; loaded panel `AmbientFxCanvas` parks when `SetShowRunning(true)` with `AutoPerformanceMode = true`, stays running when `AutoPerformanceMode = false` or `RunDuringShow = true`, resumes on `SetShowRunning(false)`; `ChkAutoPerformance_Changed` toggles live; `BankTokens` settles immediately while `PanelQuiet` is active)
- **Est. lines**: `145`
- **Safety-adjacent**: `yes (touches OnEngineStopped hook invoked during panic teardown in PanicSurfaces.cs:148; pure UI ambient gate, must stay exception-safe so it can never interfere with stop/panic cleanup)`


---

## Row 04: `feat-companion-ai-cloud-chat`

> **Verifier implementer tip (Wave 1 `_verify_wave1.md`):** PASS. For FREE #2, also guard `if (_avatarSetsClosed) return;` inside `OnCooldownStarted`/`OnCooldownEnded` so in-flight `Dispatcher.UIThread.Post` callbacks cannot restart `_cooldownTickTimer` after close.

### Parity Scout Report: `feat-companion-ai-cloud-chat`

- **Lane**: `agy3-scout4`
- **Avalonia base**: `agy/base` @ `ab1886865d`
- **WPF spec ref**: `origin/main` @ `3e548931`
- **Date**: 2026-11-29

---

#### 1. Ledger Summary (`docs/avalonia-parity.html` on `agy/base`)

`feat-companion-ai-cloud-chat` appears **twice** in `docs/avalonia-parity.html` (lines 623 and 660; deduplication is queued in open PR `#3433`):

- **Row ID**: `feat-companion-ai-cloud-chat`
- **Status**: `stub` (both occurrences)
- **WPF Ref**: `ConditioningControlPanel/Services/AiService.cs`, `BambiSprite.cs`, `Services/Companion/PersonalityService.cs`, `Services/AIService/{IAiService,CompanionQuota,CompanionProxyContract,AiTextHygiene}.cs`, `Services/Companion/CompanionLinkIndex.cs`
- **Avalonia Ref**: Moved to `CCP.Core/Services/` (`App.*` -> `CoreSettings` / `CoreMods.Service` / `CoreAccount` / `CoreModerationLog` seams); `App.Ai` (`AiServiceStrategy`) in `CCP.Avalonia/App.axaml.cs:592-593`.
- **Notes (combined from lines 623 & 660)**:
  - Shared Core cloud proxy client + `BambiSprite` prompt assembly from active personality preset; fail-closed `CoreModerationLog.Guard`; loopback-only `CCP_AI_BASE_URL` and fail-closed `CCP_USERDATA_DIR` sandbox (`AiService.ResolveBaseUrl`); no chat text logged.
  - Avalonia startup seeds one shared moderation session/guard/log/counter under `CorePaths.UserData`; model output refusals log without escalating `ModerationCounter`.
  - Local (`LocalAiService`) and OpenAI-compatible (`OpenAiCompatibleService`) transports + `LocalAiSetupWizard` are ported; selecting Local probes Ollama and offers the wizard unless Ready.
  - Follow-up `wire-feat-companion-ai-cloud-chat-b` (restack b76, `#3229`): BYO API key writes a dedicated OS-secret slot (`Platform/CompanionApiKey.cs`, `SecretStore.StoreWithStatus`, `EngineRoomVm`), seeded into `OpenAiCompatibleService.ApiKeyUnprotect`; legacy DPAPI/plaintext fallback preserved; unreadable blobs refused; failed OS write keeps session-only key with localized notice `companion_engine_api_key_session_only`.
  - Patreon legacy AI Bearer token seeded in `CCP.Avalonia/Platform/AccountSeed.cs:79` (matching WPF `App.xaml.cs:671` / `AiService.cs:952`).
  - Manual checks remaining: real cloud account, Ollama installation, Windows DPAPI/installer, Linux keyring runtime.

---

#### 2. Runtime Hooks Checked (WPF `origin/main` vs Avalonia `agy/base`)

| Hook / Surface | WPF (`origin/main`) | Avalonia (`agy/base`) | Verdict |
|---|---|---|---|
| Moderation startup (`Session`, `Log`, `Guard`, `Counter.LoadFromDisk`) | `App.xaml.cs:2356-2372` | `App.axaml.cs:723-734` (`SeedModeration()`, called `:1350` before `RepairLaunchSettings`/`Brain`) | Parity (sandbox-safe path under `CorePaths.UserData`) |
| `App.Ai` strategy & `CoreAi.IsAvailableProvider` | `App.xaml.cs:554, 2374` | `App.axaml.cs:592-593, 1052` | Parity |
| `CoreAccount.PatreonAccessTokenProvider` (legacy Bearer) | `Services/AiService.cs:952` (`App.Patreon?.GetAccessToken()`) | `Platform/AccountSeed.cs:79` | Parity |
| `AiService.MergedAccountHook` (Contract D) | `Services/AiService.cs:483` (`MergedAccountRecovery.TryHandleAsync`) | `Platform/MergedAccountRecoveryHead.cs:57` (seeded from `AccountSeed.Seed()` `:92`) | Parity |
| `OpenAiCompatibleService.ApiKeyUnprotect` (BYO key) | `Services/AIService/OpenAiCompatibleService.cs` (`SecureStringHelper.Unprotect`) | `Platform/SecretStore.cs:42` (`CompanionApiKey.Read`) | Parity |
| `AiServiceStrategy.BrainProvider`, `LocalAiService.EnsureServerRunning`, `ClearLegacyLocalHistoryHook`, `WarmUpLocalAsync` | `App.xaml.cs:2384-2404`, `Services/AIService/LocalAiService.cs:274` | `App.axaml.cs:1505-1518` | Parity |
| Exit teardown (`Brain.Dispose`, `Ai.Dispose`, `OllamaSetupService.StopSpawnedServer`) | `App.xaml.cs:6131-6136` | `App.axaml.cs:2175-2179` | Parity (`CompanionApiKey.SessionKey` dies with process) |
| Legacy personality migration on launch (`Personality.MigrateFromLegacy`) | `App.xaml.cs:2203-2204`, `PersonalityService.cs:356-402` | `App.axaml.cs:2036-2063` (`RunLaunchMigrations`) — missing | **TAKEN (#5998)** |
| Mod switch personality restore + prompt cache invalidation | `MainWindow.xaml.cs:3360`, `ModService.cs:878` | `MainShellWindow.ModSwitch.cs:190`, `App.axaml.cs:563` | Parity |
| `KnownVideoLinks` / `HypnotubeDefaultLinks` table (58 URLs) | `AvatarTubeWindow.Speech.cs:1256-1353, 1418-1440` | `App.axaml.cs:556`, `AvatarTubeWindow.SpeechLinks.cs:30-40`, `HypnotubeDefaultLinks.cs` (58/58 match) | Parity (emptied pool handled via `UserEmptiedVideoLinks`, **TAKEN #5898/#5899**) |
| `PromptValidator` + `ModerationLog.RecordEdit` (editors & community prompts) | `CompanionPromptEditorDialog.xaml.cs:334-372`, `AwarenessPresetDetailDialog.xaml.cs:1317-1336`, `CommunityPromptService.cs:325-370` | `CompanionPromptEditorDialog.axaml.cs:294-340`, `AwarenessPresetDetailDialog.axaml.cs:1345-1362`, `QuizCategoryEditorWindow.axaml.cs:408-434`, `WorkshopCommunityCell.axaml.cs:54`, `WorkshopRosterCell.axaml.cs:70` | Parity |
| `CompanionRoom` / `EngineRoomVm` auth & tier status refresh | `MainWindow.CompanionRoom.cs:288-306`, `MainWindow.Patreon.cs:501-523, 1782-1806` | `EngineRoomVm.cs:76-93, 166-246`, `CompanionRoomView.axaml.cs:41-55, 105-109, 237`, `MainShellWindow.Login.cs:65` | Parity (OllamaHost validation **TAKEN #5359**) |
| Tube chat send, cooldown gate, refusal bubble, policy warning dialog | `AvatarTubeWindow.ChatInput.cs:747-860`, `AvatarTubeWindow.xaml.cs:374-460` | `AvatarTubeWindow.axaml.cs:238-244, 487-540, 1847-1904`, `AvatarTubeWindow.ContentGates.cs:30-57` | Minor Avalonia teardown leak on `CooldownStarted`/`CooldownEnded` (**FREE #2**) |
| AI reaction hooks (`Awareness`, `StillOn`, `LockScreen`, `Keyword`, `VideoDone`) | `AvatarTubeWindow.Reactions.cs:221, 367-417`, `KeywordTriggerService.cs:1860` | `AvatarTubeWindow.Reactions.cs:35-48, 101-170`, `KeywordAvatarComment.cs:35` | `GetVideoDoneReaction` **TAKEN (#5382)** |
| V2 `ConversationPageVm` sanctioned link opening (`CompanionLinkIndex`) | `Views/Controls/Companion/V2/ConversationPageVm.cs:225-229` (`CompanionLinkLauncher.Open`) | `Views/Controls/Companion/V2/ConversationPageVm.cs:198-201` (`Platform.ExternalOpener.Open`) | **FREE #1** |
| Local/BYO `CommandExecutor` (`CompanionEffects.Seed`) | `App.xaml.cs:2375`, `App.AiEffects.cs` | `App.axaml.cs:1508`, `CompanionEffects.cs:73-121` | `SpiralCommand` **TAKEN (#4019)** |

---

#### 3. `TAKEN` Gaps (Open PRs Verified by Diff)

1. **Legacy personality startup migration (`PersonalityService.MigrateFromLegacy`)** — **TAKEN (#5998)** *(re-cut of `#5108`; also `#5949`)*
   - **PR**: `#5998` (`avalonia-port/agy-r3-5108-personality-migration` -> `port/7.2`)
   - **Diff evidence**: `CCP.Avalonia/App.axaml.cs` calls `PersonalityService.Shared.MigrateFromLegacy(s)` inside `RunLaunchMigrations` when `SlutModeEnabled || CompanionPrompt?.UseCustomPrompt == true`, plus `Tests/CCP.Avalonia.Tests/PersonalityLegacyMigrationTests.cs` and `Tests/CCP.Core.Tests/PersonalityWpfMigrationTests.cs`.
   - **WPF (`origin/main`)**: `ConditioningControlPanel/App.xaml.cs:2203-2204`, `ConditioningControlPanel/Services/Companion/PersonalityService.cs:356-402`.
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/App.axaml.cs:2036-2063` omits `MigrateFromLegacy`.

2. **Completed mandatory video AI reaction (`App.Ai.GetVideoDoneReaction`)** — **TAKEN (#5382)**
   - **PR**: `#5382` (`avalonia-port/cloud-r72-s9-feat-companion-ai-cloud-chat-1` -> `port/7.2`)
   - **Diff evidence**: `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Reactions.cs` adds `OnVideoFinished` / `ReactToVideoAsync` invoking `App.Ai.GetVideoDoneReaction(title)`, wired to `MandatoryVideoScheduler` completion event + `Tests/CCP.Avalonia.Tests/VideoReactionTests.cs`.
   - **WPF (`origin/main`)**: `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.Reactions.cs:367-382`.
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.Reactions.cs` has no video-completion reaction handler.

3. **Deliberately emptied video-link pool respected in `BambiSprite` & `ModService` (`UserEmptiedVideoLinks`, ccp-bugs `#1754`)** — **TAKEN (#5898 + #5899)**
   - **PRs**: `#5898` (`avalonia-port/main-20261128` -> `sync/73-linux`) + `#5899` (`avalonia-port/main-20261128-compat` -> `avalonia-port/main-20261128`)
   - **Diff evidence**: `#5898` imports commit `fd13ac7c07` (`BambiSprite.cs`, `ModService.UserEmptiedVideoLinks`, `ResolveVideoLinks`, `StoreUserVideoLinks`); `#5899` adapts `App.Mods`/`App.Settings` to `CoreMods.Service`/`CoreSettings.Current` in `CCP.Core/Services/BambiSprite.cs` and `CCP.Core/Services/ModService.cs`.
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/BambiSprite.cs:66-90, 1261-1265`; `ConditioningControlPanel/Services/ModService.cs:1269-1318`.
   - **Avalonia (`agy/base`)**: `CCP.Core/Services/BambiSprite.cs:67-87, 1193-1195` still falls back to hardcoded Bambi video titles; `CCP.Core/Services/ModService.cs:1257-1293` deletes empty overrides and lacks `UserEmptiedVideoLinks()`.

4. **Ollama host validation/normalization in `EngineRoomVm` (`LocalAiHost.TryNormalize`)** — **TAKEN (#5359)**
   - **PR**: `#5359` (`avalonia-port/cloud-r72-s73-main-fixes` -> `sync/73-linux`)
   - **Diff evidence**: `CCP.Avalonia/Views/Controls/Companion/EngineRoomVm.cs` validates `OllamaHost` writes via `LocalAiHost.TryNormalize` and normalizes `probeHost` before calling `Providers.TestOllamaAsync`.
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/AIService/LocalAiHost.cs` + `MainWindow.Patreon.cs` Ollama host handling.
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Controls/Companion/EngineRoomVm.cs:118-122, 211-215` writes raw trimmed host and probes unnormalized string.

5. **AI Spiral overlay effect command (`SpiralCommand`) in `CompanionEffects`** — **TAKEN (#4019)** *(adjacent `feat-companion-brain` row; `CompanionEffects` is the local/BYO `CommandExecutor`)*
   - **PR**: `#4019` (`avalonia-port/cloud-r72-row4-feat-companion-brain` -> `avalonia-port/cloud-r72-row3-feat-companion-brain`)
   - **Diff evidence**: wires `SpiralCommand` surface in `CCP.Avalonia/CompanionEffects.cs`.
   - **WPF (`origin/main`)**: `ConditioningControlPanel/App.AiEffects.cs`.
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/CompanionEffects.cs:28-29, 73-121` leaves spiral unseeded.

6. **Duplicate `feat-companion-ai-cloud-chat` row in `docs/avalonia-parity.html`** — **TAKEN (#3433)**
   - **PR**: `#3433` (`avalonia-port/cloud-r72-parity-dedupe` -> `port/7.2`)
   - **Diff evidence**: deduplicates lines 623 and 660 of `docs/avalonia-parity.html` to a single row per ID.

---

#### 4. `SKIPPED` (Owner Area)

- **Windows Ollama NSIS installer / signing / release path**: skipped as owner-excluded (`installer, signing, release path`). Off-Windows Ollama remains detect-only (`CCP.Core/Services/AIService/OllamaSetupService.cs:186-206`, `CCP.Avalonia/Views/Dialogs/LocalAiSetupWizard.axaml.cs:106-112`).

---

#### 5. `FREE` Candidates

##### FREE #1: Route V2 `ConversationPageVm.OpenLink` through `CompanionLinkLauncher`

- **Title**: Route sanctioned Companion V2 chat links through `CompanionLinkLauncher`
- **WPF (`origin/main`)**: `ConditioningControlPanel/Views/Controls/Companion/V2/ConversationPageVm.cs:225-229` verifies `line.HasLink` and `Services.Companion.CompanionLinkIndex.IsSanctioned(line.LinkUrl)`, then delegates to `CompanionLinkLauncher.Open(line.LinkUrl)` (enforcing the remote-controller lock, opening in the embedded browser with autoplay/media claim, and respecting `OfflineMode` before any external browser fallback).
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Controls/Companion/V2/ConversationPageVm.cs:198-201` checks `line.HasLink && CompanionLinkIndex.IsSanctioned(line.LinkUrl)`, then calls `Platform.ExternalOpener.Open(line.LinkUrl)` directly. This bypasses `CCP.Avalonia/Views/Controls/Companion/CompanionLinkLauncher.cs:20-35` (already used by `App.axaml.cs:717-718`, `AvatarTubeWindow.SpeechLinks.cs:113`, and `ChatThresholdView.axaml.cs:437`), so clicking a sanctioned video/playlist link in V2 Companion Chat ignores the remote-controller lock, ignores `OfflineMode`, and skips the embedded browser.
- **Files to change**:
  - `CCP.Avalonia/Views/Controls/Companion/V2/ConversationPageVm.cs` (replace `Platform.ExternalOpener.Open(line.LinkUrl)` with `_ = CompanionLinkLauncher.OpenAsync(line.LinkUrl)`)
  - `Tests/CCP.Avalonia.Tests/ConversationPageTests.cs` (add failing-first test via `CompanionLinkLauncher.Navigate` seam covering: sanctioned URL routes through `CompanionLinkLauncher`, unsanctioned URL is ignored, and `OfflineMode` blocks external fallback)
- **Est. lines**: 55 (1 product line + ~54 test lines)
- **Safety-adjacent**: `no`

##### FREE #2: Unsubscribe `ModerationCounter` cooldown handlers on `AvatarTubeWindow.OnClosed`

- **Title**: Unsubscribe `CoreModerationLog.Counter` cooldown handlers when `AvatarTubeWindow` closes
- **WPF (`origin/main`)**: `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.xaml.cs:374-394` wires `WarningTriggered`, `CooldownStarted`, and `CooldownEnded` on the process-lifetime `ModerationCounter` (WPF keeps a single tube instance; Avalonia explicitly creates/destroys tubes across hide/close and headless tests).
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs:239-243` attaches anonymous lambdas to `CoreModerationLog.Counter.CooldownStarted` and `CooldownEnded` that are never removed in `OnClosed` (`AvatarTubeWindow.axaml.cs:336-376`), unlike `WarningTriggered` which is cleanly detached via `UnwireContentPolicyWarning()` (`AvatarTubeWindow.ContentGates.cs:30-40`, called at `AvatarTubeWindow.axaml.cs:357`). Because `CoreModerationLog.Counter` is process-scoped (`App.axaml.cs:723-734`), closing a tube leaks the closed window and lets a subsequent cooldown fire `OnCooldownStarted` and restart `_cooldownTickTimer` on the closed window.
- **Files to change**:
  - `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs` (store counter + named delegates in fields or detach alongside `UnwireContentPolicyWarning()` in `OnClosed`)
  - `Tests/CCP.Avalonia.Tests/CompanionCloudModerationTests.cs` (add failing-first test verifying a closed `AvatarTubeWindow` does not receive `CooldownStarted`/`CooldownEnded` callbacks or restart its timer)
- **Est. lines**: 45 (~15 product lines + ~30 test lines)
- **Safety-adjacent**: `yes (close — window teardown of moderation cooldown handler & timer)`


---

## Row 05: `feat-leash`

> **Cross-row deduplication applied (Wave 3 `_verify_wave3.md`):** PASS. `MainShellWindow.TabHistory.cs` (`_leashGate?.IsUp == true`) and exposing `StartupLadder.IsModalUp` are owned by `shell-tab-navigation` FREE #2 so both rows do not collide on `TabHistory.cs`. `feat-leash` FREE-1 scopes to `LeashSound.Stamp`/`Done`/`CapReached`, gate audio cues, and `ReadLeashWorld` guards (~115 lines, reusing `StartupLadder.IsModalUp`).

### Parity Scout Report: `feat-leash`

- **Lane**: `agy3-scout4` (read-only)
- **Date**: 2026-11-29
- **Avalonia ref**: `agy/base` (`ab1886865dc0654fd70e156242bf79562fd8ac83`)
- **WPF spec ref**: `origin/main` (`3e548931e9b4a8315efaa509e1ff16026adb3c36`)

---

#### 1. Ledger Summary

- **Occurrences**: 1 (`docs/avalonia-parity.html:686`)
- **Row ID**: `feat-leash`
- **Status**: `stub`
- **WPF reference**: `ConditioningControlPanel/Controls/Leash/**`, `Services/Leash/**`
- **Avalonia counterpart**: `CCP.Core/Services/Leash/**`; `CCP.Avalonia/Platform/LeashHead.cs` (plus `Platform/LeashSound.cs`, `Platform/LeashTaskHost.cs`, `Views/Controls/Leash/**`, `Views/Controls/FriendLeashOffer.cs`, `Views/Tabs/LeashTabView.axaml(.cs)`, `Views/Windows/MainShellWindow.Leash*.cs`)
- **Ledger notes summary**: Core `LeashService` / `LeashTaskRunner` / rules, gate card + task host + caged `LeashPunishWindow` + Deeper catalogue completion, panic/Lockdown/voice/hold-to-cut safety routes, `LeashSelfCard` (settings, watch, hold hint, sticker discs, read-only preview), `LeashHolderCard` (figures, week, sheets, help badges, cap slider, receipts, confirmed release, send/tug/release cues, holder `?` explainer), gate `?` explainer, `LeashAskCard` + `LeashAskWindow` + `LeashSnapCard` + incoming asks/events/tug wobble, `FriendLeashOffer`, and `FriendsDrawer` hosting are all wired. Remaining gaps keeping `feat-leash` at `stub`: gate motion/stamp/sparks/photo, task-end/pardon/unplayable cues, avatar photos on ask/snap/gate/self/holder, holder head/motion/FX, self card details (`?` help, chain, waiting icons, cut sparks), ask level-up chip pops, and leashed explainer drawn art + entrance animation.
- **Adjacent leash ledger rows (boundary check)**:
  - `views-tab-leash` (`docs/avalonia-parity.html:418, 428`, `stub`): Social > Leash page & offer row look/gold button (`#5719`).
  - `feat-leash-receipts-hold` (`docs/avalonia-parity.html:727`, `wired`): receipts list, hold ring, cut confirm, hold-to-cut.
  - `s19-leash-stickers` (`docs/avalonia-parity.html:809`, `stub`): 36 DIP readable stickers (`#5650`).
  - `s20-friends-fold` (`docs/avalonia-parity.html:843`, `stub`): `FriendsDrawer.Folds.cs` / `FriendsFold.cs` leash fold.

---

#### 2. Runtime Hooks Checked

| WPF (`origin/main`) | Avalonia (`agy/base`) | Verdict |
|---|---|---|
| `App.xaml.cs:593-614, 2548-2578, 6074-6082` (service rides friends poll, `LeashedChanged`, `LeashRunner` + `AssignmentWatched`, clean exit order) | `App.axaml.cs:1388-1397, 1410, 2167-2168`, `Platform/LeashHead.cs:81-161`, `Platform/LeashTaskHost.cs:29-48` | **Parity** |
| `MainWindow/MainWindow.xaml.cs:380, 472, 926-930, 987, 1015, 1692-1694, 2057, 2325, 2412` & `MainWindow.Leash.cs:45-62, 310-438` (panic key & voice panic under panic-off & Lockdown, Ctrl+K Escape palette guard, hold-to-cut, session stop, lock-card close) | `MainShellWindow.axaml.cs:185, 190`, `MainShellWindow.PanicKey.cs:147, 220-224, 307-315`, `MainShellWindow.PauseKey.cs:114`, `MainShellWindow.VoiceCommands.cs:183-187`, `MainShellWindow.LeashHold.cs:49-155`, `PanicSurfaces.cs:40, 149, 174`, `Platform/LeashTaskHost.cs:48, 71-97` | **Parity** (panic-stops-offer-pop is **TAKEN #5945**) |
| `Services/Notifications/TrayIconService.cs:119-125, 164-167, 218-220` (`Cut leash` tray item while leashed, never greyed under Lockdown) | `Views/Windows/MainShellWindow.Tray.cs:179-185` (tray stays published on Linux; `cut.IsVisible = LeashHoldLeashed`, always enabled) | **Parity** |
| `Windows/Launcher/LauncherWindow.Lobby.cs:260, 264`, `Windows/SettingsPaletteWindow.xaml.cs:455` (game launch & palette gated by `LeashBlocksGames`) | `Views/Windows/LauncherWindow.axaml.cs:235-242, 648-657`, `LauncherWindow.Lobby.cs:153-157`, `SettingsPaletteWindow.axaml.cs:402` | **Parity** |
| `MainWindow/MainWindow.Leash.cs:83, 442-451` (`TugArrived += WobbleForTug` on panel/launcher) | `Views/Windows/MainShellWindow.LeashAsks.cs:132, 181-235` (`StartLeashTug` on `BeatLoop`) | **Parity** |
| `MainWindow/MainWindow.Leash.cs:171-180` (`ReadLeashWorld`: `_isBrowserFullscreen`, `StartupLadder.IsModalUp`, `StartupLadder.Held`) | `Views/Windows/MainShellWindow.LeashGate.cs:112-121` | **GAP (FREE-1)** — omits `_browserFullscreenWindow != null`, `StartupLadder.IsModalUp`, and `StartupLadder.LauncherHolding` |
| `MainWindow/MainWindow.TabHistory.cs:89` (`if (_leashGate?.IsUp == true) return false;`) | `Views/Windows/MainShellWindow.TabHistory.cs:71-75` | **GAP (FREE-1)** — `TabHistoryStep` does not block navigation while `_leashGate?.IsUp == true` |
| `MainWindow/MainWindow.Leash.cs:251-252, 276-278, 294` (`OnLeashCompleted` CapReached/Done, `OnLeashStopped` unplayable Denied, `PardonLeashAsync` Done) | `Views/Windows/MainShellWindow.LeashGate.cs:189-199, 213-217, 256-264` & `Platform/LeashSound.cs:22-75` | **GAP (FREE-1)** — no cues played; `LeashSound` lacks `Stamp`, `Done`, `CapReached` |
| `Controls/Leash/LeashGateCard.cs:83-95, 110-122, 287-303` (`Present` fade/thud/StampIn, `SetProgress` pip thud + sparks) | `Views/Controls/Leash/LeashGateCard.cs:74-105, 121, 126` | **GAP (FREE-2)** |
| `Controls/Leash/LeashSelfCard.cs:71-101, 118, 128-142, 201-202` (`Head` `?` help/chain/gold run/photo, `CutAsync` sparks, waiting icons, DND lilac) | `Views/Controls/Leash/LeashSelfCard.cs:39-102, 183-198` | **GAP (FREE-3)** |
| `Controls/Leash/LeashAskCard.cs:78, 231-239` & `LeashSnapCard.cs:57, 68, 100-113` (avatar URLs, level-up chip pop, snap cut-panel look) | `Views/Controls/Leash/LeashAskCard.cs:62, 177-181` & `LeashSnapCard.cs:53, 59, 85-89` | **GAP (FREE-4)** |
| `Controls/Leash/Explain/LeashExplainArt.cs` & `LeashExplainCard.cs:74, 96-180, 266-390` (`Loaded -> Play` 4-step drawn art & animation on both sides) | `Views/Controls/Leash/LeashHolderIntro.cs:49-145` (holder done) vs `LeashAskCard.cs:213-258` & `LeashExplainWindow.cs:62` (leashed still static Fluent icons) | **GAP (FREE-5)** |
| `Controls/Friends/FriendsDrawer.cs:53, 397, 688` & `Controls/Leash/LeashDrawerSection.cs:218-280` | `Views/Controls/FriendsDrawer.cs:79, 122, 194, 207, 478`, `Views/Controls/FriendLeashOffer.cs:112-165` | Drawer host at parity; Dares-look `PressTile` offer tile is **BLOCKED on PR #5935** (`DareLook.PressTile` not on `agy/base`); drawer fold is separate row `s20-friends-fold`. |

---

#### 3. `TAKEN` Gaps (Verified via Open PR Diffs)

1. **Holder card header (avatar photo, online dot, swinging heart tag, name/day/state typography), sheet stagger, preset/sticker chip pop & sparks, and tug card wobble** — **TAKEN (`#5975`)**
   - **PR**: `#5975` (`avalonia-port/agy-feat-leash` -> `sync/73-linux`): *"port(leash): holder card header, swing, stagger, pop and tug"*
   - **Diff evidence**: `CCP.Avalonia/Views/Controls/Leash/LeashHolderCard.cs` (+222/-30: `F.Avatar(h.Who.Name, 46, h.Online, h.Who.Look, h.Who.AvatarUrl)`, `LeashSnapCard.HeartTag(22)` + `StartSwing()`, `ToggleSheet` -> `StartStagger()`, `ChipFx` -> `StartPop()` + `EmitSparks()`, `StartTug()`, detach cleanup), `LeashSnapCard.cs` (`internal static HeartTag`), `Tests/CCP.Avalonia.Tests/LeashHolderFxTests.cs` (+313).
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Controls/Leash/LeashHolderCard.cs:233-284, 474-481, 526-533, 620-628, 751-760`
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Controls/Leash/LeashHolderCard.cs:111-184, 291-303`

2. **Panic stops `FriendLeashOffer` chip pop motion** — **TAKEN (`#5945`)**
   - **PR**: `#5945` (`avalonia-port/cloud-r72-s12-feat-leash-1` -> `port/7.2`): *"port(leash): update friend offer tile"*
   - **Diff evidence**: `CCP.Avalonia/Views/Controls/FriendLeashOffer.cs` (`Popping`, `StopForPanic()`), `CCP.Avalonia/Platform/LeashTaskHost.cs:74`, `CCP.Avalonia/Views/Windows/PanicSurfaces.cs:40`, `Tests/CCP.Avalonia.Tests/FriendLeashOfferTests.cs` (`PanicStopsOfferMotion`).
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Controls/Leash/LeashDrawerSection.cs:259` + panic stop pass
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Controls/FriendLeashOffer.cs:28-56`

3. **36 DIP readable sticker discs on self shelf and holder reward row** — **TAKEN (`#5650`)** *(separate row `s19-leash-stickers`)*
   - **PR**: `#5650` (`avalonia-port/cloud-r72-s19-leash-stickers` -> `sync/73-linux`): *"port(leash): enlarge readable stickers"*
   - **Diff evidence**: `CCP.Avalonia/Views/Controls/Leash/LeashSelfCard.cs:145, 176` (`size = 36`, `size * 0.3`), `LeashHolderCard.cs:296, 299` (`size = 36`, margin `3`), `Tests/CCP.Avalonia.Tests/LeashCardsTests.cs`, `LeashPageTests.cs`.
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Controls/Leash/LeashSelfCard.cs:258`, `LeashHolderCard.cs:614-621`, `LeashLook.cs:351-383`
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Controls/Leash/LeashSelfCard.cs:145, 176`, `LeashHolderCard.cs:296, 299`

4. **Offer row sender look/avatar photo, gold gradient/glow Look button, and `LeashTabView` visibility/seen lifecycle** — **TAKEN (`#5719`)** *(separate row `views-tab-leash`)*
   - **PR**: `#5719` (`avalonia-port/cloud-r72-s10-views-tab-leash-1` -> `port/7.2`): *"port(leash): show offer look and gold button"*
   - **Diff evidence**: `CCP.Avalonia/Views/Tabs/LeashTabView.axaml` (`SectionHost` Tag & `IsVisible="False"`), `LeashTabView.axaml.cs` (`OfferRow` `o.From.Look, o.From.AvatarUrl`, gold gradient + sibling glow Border, `Unsubscribe(bool fold)`, `SafeRender`, `NoteShownIfVisible`, `Help` property), `Tests/CCP.Avalonia.Tests/LeashTabViewTests.cs`.
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Controls/Leash/LeashDrawerSection.cs:92-111, 159-196`, `LeashLook.cs:55, 64-100`
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Tabs/LeashTabView.axaml.cs:39-150`

##### Other Open PRs Checked (Not Active Gaps on `agy/base`)
- `#4060` (`avalonia-port/cloud-r72-row4-views-tab-leash`): **Already landed on `agy/base`** (`LeashHead.WaylandSession`, `MainShellWindow.LeashAsks.cs`, `LeashSelfCard.cs` hold hint, `LeashAskCard.cs` Wayland copy, `LeashAskWindow.cs` events, and localization keys are all already present on `agy/base`).
- `#5952` (`avalonia-port/flake-leash-stickers`): test-only flake fix in `Tests/CCP.Avalonia.Tests/LeashPageTests.cs`.
- `#5988` (`avalonia-port/agy-ctrl-friends-drawer`): `ctrl-friends-drawer` pill hover lift/squish (`F.Pill` glow param forwarded in `Leash*` controls; `LeashCutConfirmWindow.Pill` dedupe).
- `#5935` (`avalonia-port/s19-dares-drawer`): adds `DareLook.PressTile` / `Block` for FriendsDrawer Dares look (prerequisite/blocker for restyling `FriendLeashOffer.cs` to match WPF `LeashDrawerSection.cs:218-280`).

---

#### 4. `SKIPPED` Owner-Area Gaps

None. No `feat-leash` gap falls into Super, Brain Drain / Undertow, installer/signing/release path, presets door, or pink comfort.

---

#### 5. `FREE` Candidates (Each <= 300 Changed Lines incl. Tests)

##### FREE-1
- **Title**: Wire gate completion/pardon/unplayable sound cues, full gate world guards, and TabHistory gate lock
- **WPF (`origin/main`)**:
  - `ConditioningControlPanel/Controls/Leash/LeashFx.cs:200-201, 218-219, 230-231` (`Stamp` -> `chaos/shield_thunk.mp3` 0.2f; `Done` -> `chaos/sin_accept.mp3` 0.18f; `CapReached` -> `chaos/sink.mp3` 0.14f)
  - `ConditioningControlPanel/MainWindow/MainWindow.Leash.cs:251-252` (`OnLeashCompleted`: `CapReached()` if `_leashRunner?.LastCompletionCapped == true`, else `Done()`), `:276-278` (`OnLeashStopped`: `Denied()` on unplayable punishment), `:294` (`PardonLeashAsync`: `Done()` when `ok`)
  - `ConditioningControlPanel/MainWindow/MainWindow.Leash.cs:176-179` (`ReadLeashWorld`: `_isBrowserFullscreen` in `FullscreenEffect`, `App.StartupLadder?.IsModalUp` in `ModalUp`, `App.StartupLadder?.Held` in `PanelAway`)
  - `ConditioningControlPanel/MainWindow/MainWindow.TabHistory.cs:89` (`if (_leashGate?.IsUp == true) return false;`)
- **Avalonia (`agy/base`)**:
  - `CCP.Avalonia/Platform/LeashSound.cs:22-75` lacks `Stamp`, `Done`, and `CapReached` cue helpers.
  - `CCP.Avalonia/Views/Windows/MainShellWindow.LeashGate.cs:9, 189-199, 213-217, 256-264` plays no audio cue on completion, pardon, or unplayable video stop.
  - `CCP.Avalonia/Views/Windows/MainShellWindow.LeashGate.cs:117-120` omits `_browserFullscreenWindow != null` (`MainShellWindow.BrowserFullscreen.cs:18`), `StartupLadder.IsModalUp` (`Platform/StartupLadder.cs:43` private `_modalUp`), and `StartupLadder.LauncherHolding` (`Platform/StartupLadder.cs:29`).
  - `CCP.Avalonia/Views/Windows/MainShellWindow.TabHistory.cs:71-75` does not check `_leashGate?.IsUp == true`, allowing Back/Alt+Left tab switches behind an active punishment gate.
- **Files to change**:
  - `CCP.Avalonia/Platform/LeashSound.cs`
  - `CCP.Avalonia/Platform/StartupLadder.cs`
  - `CCP.Avalonia/Views/Windows/MainShellWindow.LeashGate.cs`
  - `CCP.Avalonia/Views/Windows/MainShellWindow.TabHistory.cs`
  - `Tests/CCP.Avalonia.Tests/LeashGateHooksTests.cs` (new, or extend `LeashGateCardTests.cs`)
- **Est. lines**: `135` (~35 prod + ~100 tests)
- **Safety-adjacent**: `yes (touches MainShellWindow.LeashGate.cs which guards punishment gate deferral alongside LockdownActive and coordinates panic snooze; Panic/Cut paths are untouched)`

##### FREE-2
- **Title**: Add holder avatar photo, stand-up fade/thud, stamp slam & cue, and pip sparks to `LeashGateCard`
- **WPF (`origin/main`)**:
  - `ConditioningControlPanel/Controls/Leash/LeashGateCard.cs:29, 62-65` (`_fx` Canvas layered over `_body` inside `_card`)
  - `ConditioningControlPanel/Controls/Leash/LeashGateCard.cs:83-95, 102-107` (stand-up fade `0 -> 1` in 200 ms + `LeashFx.Thud(_card, 1.06)`; `StampIn()` on `fresh`; `Dismiss()` cancels opacity animation and resets `Opacity = 1`)
  - `ConditioningControlPanel/Controls/Leash/LeashGateCard.cs:110-122` (`SetProgress`: when `done > _done`, `LeashFx.Thud(pip, 1.4)` + `LeashFx.Sparks(_fx, pip, (int)(8 * Amount), Pink, Gold)`)
  - `ConditioningControlPanel/Controls/Leash/LeashGateCard.cs:153` (`FriendsLook.Avatar(p.From.Name, p.From.AvatarUrl, 26, null, p.From.Look)`)
  - `ConditioningControlPanel/Controls/Leash/LeashGateCard.cs:287-303` (`StampIn`: `LeashFx.Stamp()`, 180 ms delay then scale `1 + 1.4*k -> 1` and angle `-14*k -> 10` over 340 ms THUD curve)
- **Avalonia (`agy/base`)**:
  - `CCP.Avalonia/Views/Controls/Leash/LeashGateCard.cs:7-8, 63-64, 74-105, 121, 126`: omits `p.From.AvatarUrl`, has no `_fx` Canvas, sets `IsVisible = true` with no fade/thud, keeps stamp static at `RotateTransform(10)` without `Stamp` cue or slam, and `SetProgress` re-renders with no pip thud or sparks.
- **Files to change**:
  - `CCP.Avalonia/Views/Controls/Leash/LeashGateCard.cs`
  - `CCP.Avalonia/Platform/LeashSound.cs` (only if `Stamp` not yet added by FREE-1; 2 lines)
  - `Tests/CCP.Avalonia.Tests/LeashGateFxTests.cs` (new)
- **Est. lines**: `230` (~125 prod reusing `BeatLoop`, `BillboardTiming.Thud`, `GentleVisuals.RiseMs`, `RenderProof.Rendering`; ~105 tests covering photo URL, fade/thud/stamp/pip-sparks frames, Motion Off / GentleVisuals / RenderProof rest state, `Stamp` cue, and `Dismiss`/detach cleanup)
- **Safety-adjacent**: `no` *(Panic and Cut buttons stay always visible/enabled; FX run only on non-hittest `_fx` canvas and transforms)*

##### FREE-3
- **Title**: Port `LeashSelfCard` header details (avatar photo, `?` help, gold title, chain), waiting icons, DND lilac tint, card gradient, and cut sparks
- **WPF (`origin/main`)**:
  - `ConditioningControlPanel/Controls/Leash/LeashSelfCard.cs:37, 45-47` (`SelfCardBrush` `#361433 -> #1F1528` gradient, `_fx` Canvas overlay)
  - `ConditioningControlPanel/Controls/Leash/LeashSelfCard.cs:71-101` (3-col header with `AvatarUrl` at `:76`, gold semibold `Run(_me.Holder.Name)` + normal text at `:81-85`, `LeashLook.Chain(44, 8)` + mono pink day label at `:86-93`, `?` `LeashLook.Help(LeashExplainRole.Leashed)` in col 2 at `:97-100`)
  - `ConditioningControlPanel/Controls/Leash/LeashSelfCard.cs:118` (`CutAsync`: Mint+Lilac sparks via `LeashFx.SparksAt`)
  - `ConditioningControlPanel/Controls/Leash/LeashSelfCard.cs:128, 138, 141-142, 177-185` (`Waiting()` lines carry colored `bolt`/`task`/`scissors`/`heart` icons)
  - `ConditioningControlPanel/Controls/Leash/LeashSelfCard.cs:201-202` (quiet caption tinted Lilac while DND is active)
- **Avalonia (`agy/base`)**:
  - `CCP.Avalonia/Views/Controls/Leash/LeashSelfCard.cs:39, 45-46, 55-102, 183-198`: flat `#24102F` background, 2-col header with no `?` button, omits `_me.Holder.AvatarUrl`, single-color title, no chain on day line, plain text waiting lines without icons, `F.Muted` quiet caption even under DND, no `_fx` canvas or cut sparks. *(Leave `StickerDisc` 26 DIP untouched — TAKEN by PR `#5650`.)*
- **Files to change**:
  - `CCP.Avalonia/Views/Controls/Leash/LeashSelfCard.cs`
  - `CCP.Avalonia/Views/Controls/Leash/LeashSnapCard.cs` (make `Chain(double length = 190, double height = 14)` `internal` for reuse; ~4 lines)
  - `Tests/CCP.Avalonia.Tests/LeashSelfCardDetailsTests.cs` (new)
- **Est. lines**: `210` (~105 prod reusing `LeashExplainWindow.HelpButton`, `LeashSnapCard.Chain`, `BeatLoop`; ~105 tests)
- **Safety-adjacent**: `yes (adds visual sparks in CutAsync alongside Cut leash, which invokes CutLeashAsync/LeashCutSafety to clear Strict Lock/Lockdown and restore panic key; sparks must be wrapped so they can never delay or block Cut)`

##### FREE-4
- **Title**: Wire avatar photos on `LeashAskCard` and `LeashSnapCard`, level-up chip pop FX on `LeashAskCard`, and mint cut recap panel on `LeashSnapCard`
- **WPF (`origin/main`)**:
  - `ConditioningControlPanel/Controls/Leash/LeashAskCard.cs:78` (`FriendsLook.Avatar(_offer.From.Name, _offer.From.AvatarUrl, 60, null, _offer.From.Look)`)
  - `ConditioningControlPanel/Controls/Leash/LeashAskCard.cs:231-239` (`SetLevel`: when raising intensity `(int)level > (int)_level`, calls `LeashFx.Pop(b)` on each `:on` chip in `_allowed`)
  - `ConditioningControlPanel/Controls/Leash/LeashSnapCard.cs:57, 68` (passes `_holder.AvatarUrl` and `_leashed.AvatarUrl`)
  - `ConditioningControlPanel/Controls/Leash/LeashSnapCard.cs:100-113` (`Recap(..., cut: true)` uses `LeashLook.CutPanelBrush` `#1F3A33 -> #172A26` gradient and `MintDeep` `#285D4F` border)
- **Avalonia (`agy/base`)**:
  - `CCP.Avalonia/Views/Controls/Leash/LeashAskCard.cs:62, 177-181`: omits `offer.From.AvatarUrl`; `SetLevel` does no pop animation on `:on` chips.
  - `CCP.Avalonia/Views/Controls/Leash/LeashSnapCard.cs:5, 53, 59, 85-89`: omits both `AvatarUrl`s; both recap boxes use flat `F.Raised` with no border.
- **Files to change**:
  - `CCP.Avalonia/Views/Controls/Leash/LeashAskCard.cs`
  - `CCP.Avalonia/Views/Controls/Leash/LeashSnapCard.cs`
  - `Tests/CCP.Avalonia.Tests/LeashAskSnapFxTests.cs` (new, or extend `LeashAskTests.cs`)
- **Est. lines**: `165` (~75 prod reusing `BeatLoop` pop curve + detach cleanup; ~90 tests)
- **Safety-adjacent**: `no`

##### FREE-5
- **Title**: Port drawn 4-step explainer art and entrance animation to the leashed explainer (`LeashAskCard` & `LeashExplainWindow`)
- **WPF (`origin/main`)**:
  - `ConditioningControlPanel/Controls/Leash/Explain/LeashExplainArt.cs:19-200` (4 vector drawings: `Offer`, `PutOn` with 3 strictness bars, `SeeAndSteer` with eye + week strip, `Cut` with scissors blades + split leash)
  - `ConditioningControlPanel/Controls/Leash/Explain/LeashExplainCard.cs:74, 96-180, 266-390` (`Play()` on `Loaded`: `StaggerIn`, `PopBars` at 260 ms, `Blink` at 520 ms, `Snip` + split + panel-4 thud at 760 ms + 6 burst bits when `AllowParticles`; shared by both `Holder` and `Leashed` sides in `2x2` Grid and `4x1` Row layouts)
- **Avalonia (`agy/base`)**:
  - `CCP.Avalonia/Views/Controls/Leash/LeashHolderIntro.cs:49-145` already implements the 4 drawn scenes and `BeatLoop` `MotionFrame` for the holder explainer.
  - `CCP.Avalonia/Views/Controls/Leash/LeashAskCard.cs:4, 213-258` and `CCP.Avalonia/Views/Controls/Leash/LeashExplainWindow.cs:4-5, 62` still render static Fluent `IconGlyph` icons with no drawn art and no entrance animation for the leashed explainer.
- **Files to change**:
  - `CCP.Avalonia/Views/Controls/Leash/LeashHolderIntro.cs` (extract shared internal 4-step scene + `MotionFrame` builder so holder and leashed explainers reuse one implementation)
  - `CCP.Avalonia/Views/Controls/Leash/LeashAskCard.cs` (`Explainer` uses shared drawn panels + `BeatLoop` on attach, stops on detach)
  - `CCP.Avalonia/Views/Controls/Leash/LeashExplainWindow.cs` (clean start/stop on open/close)
  - `Tests/CCP.Avalonia.Tests/LeashExplainArtTests.cs` (new)
- **Est. lines**: `235` (~130 prod refactor + wiring; ~105 tests covering `leash-explain-art:1..4`, bar/eye/blade/burst transforms across `MotionFrame`, Motion Off/GentleVisuals rest state, and detach cleanup in both 2×2 Ask and 4×1 Window layouts)
- **Safety-adjacent**: `no` *(keeps `LeashIntroRule.PutItOnEnabled` read-clock and Wayland/X11 cut copy intact)*

##### FREE-6 *(sequence after PR `#5975`)*
- **Title**: Port `LeashHolderCard` assignment status icon/color, active sheet border highlight, and gold-violet card gradient
- **WPF (`origin/main`)**:
  - `ConditioningControlPanel/Controls/Leash/LeashHolderCard.cs:56-57` (`Background = LeashLook.CardBrush` `#2A1D12 -> #1F1528`, `BorderBrush = LeashLook.GoldDeepBrush`)
  - `ConditioningControlPanel/Controls/Leash/LeashHolderCard.cs:399-414` (`AssignmentLine`: `task` icon + status color `Mint` Done / `Red` Missed / `Gold` Open)
  - `ConditioningControlPanel/Controls/Leash/LeashHolderCard.cs:469` (active sheet button `BorderBrush = FriendsLook.TextBrush`)
- **Avalonia (`agy/base`)**:
  - `CCP.Avalonia/Views/Controls/Leash/LeashHolderCard.cs:59-60, 133-134, 167`: card uses flat `F.Foot` + `F.Line2`, assignment line is plain white `LeashCardUi.Text` without an icon, and active sheet button keeps `#33FFFFFF` border. *(Verified absent from PR `#5975` diff.)*
- **Files to change**:
  - `CCP.Avalonia/Views/Controls/Leash/LeashHolderCard.cs`
  - `Tests/CCP.Avalonia.Tests/LeashCardsTests.cs`
- **Est. lines**: `80` (~25 prod + ~55 tests)
- **Safety-adjacent**: `no`
- **Sequencing note**: Land after `#5975` (`avalonia-port/agy-feat-leash`, +222/-30 in `LeashHolderCard.cs`) to avoid merge conflicts.

---

#### 6. Blockers / External Dependencies

- **`FriendLeashOffer` Dares-look `PressTile` restyle** (`ConditioningControlPanel/Controls/Leash/LeashDrawerSection.cs:218-280`, from WPF commit `67fadbf70f`, owner 2026-11-18): **Blocked on PR `#5935`** (`avalonia-port/s19-dares-drawer`, stacked on `avalonia-port/s19-dares-cards-look`), which introduces `DareLook.PressTile` / `DareLook.Block` (absent on `agy/base`). Once `#5935` lands, converting `CCP.Avalonia/Views/Controls/FriendLeashOffer.cs:112-165` from an oval pill to the wide `DareLook.PressTile` + joined square `?` segment is an ~95-line FREE follow-up.
- **No repo edits were made** (read-only scout lane verified).


---

## Row 06: `game-race`

> **Verifier corrections applied (Wave 2 `_verify_wave2.md`):**
> 1. **FREE-4 (`mediaOrigin` trap fixed):** Do **NOT** send `mediaOrigin = "https://ccp.assets"` on Avalonia — `Assets/web/glassroad/boot.js:471` enforces `/^https:\/\/[a-z0-9.-]+$/` while Avalonia serves assets via loopback `http://127.0.0.1:<Port>/ccp.assets/...` (`WebAssetServer.AssetUrl`, `GameWindow.GlassroadPictures.cs:166`). Scope FREE-4 strictly to `clips = true` + `GoonOnlineMedia.ForGame("race3d", ...)` + `GlassroadPictures.Feed(..., clips)` on non-Linux hosts (~115 lines).
> 2. **FREE-6 (`App.FireChaosPayload` runner gap):** `CCP.Avalonia/App.axaml.cs:603-665` currently has no `AudioPayload` handler (falls through to `:664` no-op). FREE-6 includes adding `AudioPayload` dispatch in `App.FireChaosPayload` (~110 lines, safety-adjacent: `yes (audio duck)`).

### Parity Scout Report: `game-race`

- **Lane**: `agy3-scout4` (read-only)
- **Avalonia head**: `agy/base` @ `ab1886865dc0654fd70e156242bf79562fd8ac83`
- **WPF spec ref**: `origin/main` @ `3e548931e9b4a8315efaa509e1ff16026adb3c36`
- **Open PR cache**: 558 open PRs (`~/lane-cache/open-prs/pulls.json`)

---

#### 1. Ledger Summary

- **Occurrences**: 1 primary row at `docs/avalonia-parity.html:210` (cross-referenced in `svc-prize-ownership:202`, `game-dtrh:212`, `win-launcher:250`).
- **Row ID**: `game-race`
- **Status**: `stub`
- **WPF Reference**: `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs`, `Services/Launcher/LauncherCatalogue.cs`; `Assets/web/glassroad/index.html` (and Classic 2D race `ConditioningControlPanel/Services/Chaos/CaucusHostService.cs`, `Services/Race/RaceCloudWindow.cs`).
- **Avalonia Counterpart (in ledger + landed on `agy/base`)**:
  - Glassroad 3D: `CCP.Avalonia/Views/Games/GameWindow.cs`, `GameWindow.Glassroad.cs`, `GameWindow.GlassroadPictures.cs`, `GameWindow.FirstRace.cs`, `GlassroadHostRules.cs`, `LinuxRaceHost.cs`, `CCP.Avalonia/Platform/RaceEngineDownload.cs`, `Assets/web/glassroad-shell/{main.js,preload.js}`, `CCP.Core/Services/Race/{RaceEngineManifest,RaceEngineFetcher,IRaceEngineFetch,RaceShellProtocol}.cs`, `CCP.Core/Services/Haptics/GlassroadHapticDirector.cs`, `CCP.Core/Services/Glassroad/GlassroadPictures.cs`, `CCP.Core/Services/Friends/GlassroadInviteRules.cs`, `CCP.Core/Services/Lobby/RaceOpenApi.cs`.
  - Classic 2D (`raceclassic`): `CCP.Avalonia/Views/Games/GameWindow.Race.cs`, `GameWindow.RaceTracks.cs`, `RaceTrackPlayer.cs`, `RaceCloudWindow.cs`, `CCP.Core/Services/Race/{RacingAccess,RaceRunLifecycle,RaceCloudFetch,TrackClock,TrackAnalyzer,TrackWordSpotter,TrackChartCache,AuthoredCharts}.cs`.
- **Ledger notes audit**: Several older "still missing" bullets in the historical ledger paragraph have since landed on `agy/base` (`LinuxRaceHost` + `Assets/web/glassroad-shell`, `RaceEngineFetchAdapter` seeding in `App.axaml.cs:960`, `GameWindow.Sparkles.cs` claims for both Glassroad and Classic, Glassroad Prize Counter door in `GameWindow.Glassroad.cs:182-246`, standalone `RaceCloudWindow.cs:15`, and `RaceCloudFetch.cs`). Real remaining gaps are classified below.

---

#### 2. Runtime Hooks Checked

| Hook / Wiring | WPF (`origin/main`) | Avalonia (`agy/base`) | Status |
|---|---|---|---|
| App startup CLI flags | `App.xaml.cs:3261,3317,3328` (`--race`, `--race-track`, `--race-cloud`) | Not present in `CCP.Avalonia/` | Minor FREE gap (dev args) |
| App startup engine fetch seed | N/A (WebView2 native) | `App.axaml.cs:960-962` (`RaceEngineFetchAdapter.Seed`) | Ported |
| App exit teardown | `App.xaml.cs:5973` (`GlassroadHostService.Close()`) | `App.axaml.cs:2099` (`LinuxRaceHost.Current?.Dispose()`), `:2186` (`CloseCounterForExit()`), lifetime closes shown `GameWindow`s | Parity (in-app close runs via `Closed`) |
| Panic surfaces & watchdog | `GameSurfaces.cs:62,65,74` (`race`, `raceclassic`, `glassroad`) | `PanicSurfaces.cs:55` (`RaceEngineDownload.Cancel()` + `GameWindow.CloseAllForPanic()`), `GameWindow.cs:674`, `PanicWatchdog.cs:135` (`LinuxRaceHost.Current?.Kill()`) | Ported |
| Kept Escape (1st pause, 2nd panic) | `MainWindow.xaml.cs:1560,1569,1581-1582,1622,1638`, `PanicPolicy.cs:105,134,142` | `MainShellWindow.PanicKey.cs:244-268`, `GameWindow.Escape.cs:23-56`, `LinuxRaceHost.cs:108-125,150` | Ported |
| Launcher / PlayTab / Favorites / Lobby / Friends doors | `LauncherCatalogue.cs:292-303`, `PlayTabView.xaml:599-600`, `PlayTabView.Cards.cs:69`, `MainWindow.FavoritesRail.cs:80`, `MainWindow.Lobby.cs:286`, `FriendsLanding.cs:146,533,573` | `LauncherWindow.axaml.cs:45-46`, `LauncherWindow.Lobby.cs:28,159`, `PlayTabView.axaml:420-421`, `PlayTabView.axaml.cs:323`, `MainShellWindow.PlayTab.cs:48-53`, `MainShellWindow.FavoritesRail.cs:57`, `AvailableSubjectsTabView.axaml.cs:33,210`, `FriendsLanding.cs:321` | Ported |
| `OwnedByMainWindow = true` | `GlassroadHostService.cs:118`, `CaucusHostService.cs:203` | `GameWindow.cs:181-182` only attaches owner for `JustDropId` (and PR `#5749` only adds `DtrhId`/`PbpId`, NOT Glassroad/Classic) | **FREE gap** (FREE-8) |
| Windows WebView2 own profile + autoplay | `GlassroadHostService.cs:114,121` (`browser_data_glassroad`), `CaucusHostService.cs:194,207` (`browser_data_race`) | `GameWindow.cs:270-393` sets neither `WindowsUserDataFolder` nor `--autoplay-policy=no-user-gesture-required` for Glassroad or Classic | **FREE gap** (FREE-7) |
| `App.Haptics.ConnectionChanged` | `GlassroadHostService.cs:130,160,182-183` | `GameWindow.Glassroad.cs:83-84,97-98,118-121` | Ported |
| `App.Ownership.OwnershipChanged` | `GlassroadHostService.cs:131,158,205-209` | `GameWindow.Glassroad.cs:82,96,114-117` | Ported |
| `PrizeGrants.GrantsChanged` | `CaucusHostService.cs:152,694,1108-1115` | `GameWindow.Race.cs:66,80-89,353` | Ported |
| `DtrhLoomStore.Changed` | `CaucusHostService.cs:310,680-690,719` | `GameWindow.Race.cs:182-183,308,349` | Ported |
| `App.Video.VideoStarted` / `VideoEnded` | `CaucusHostService.cs:217,558-594,705` | Not subscribed in `GameWindow.Race.cs` | **FREE gap** (FREE-9, gated on sequence-end event) |
| `App.SkillTree.GetTotalXpMultiplier()` | `CaucusHostService.cs:453-454` | `GameWindow.Race.cs:232` reads unseeded `ChaosRunState.SkillMultProvider` (always 1.0) | **FREE gap** (FREE-3) |
| Shared web tree `Assets/web/glassroad` | `ConditioningControlPanel/Resources/web/glassroad/` | `Assets/web/glassroad/` (`git diff` empty — byte-identical to `origin/main`) | In sync |

---

#### 3. `TAKEN` Gaps (Verified via Open PR Diffs)

1. **Glassroad Desktop Own-Media Library (`caps.ownMedia`, `own-media-list` -> `own-media`)** — **TAKEN (`#5789`)**
   - **PR**: `#5789` (`avalonia-port/cloud-r72-s20-race-own-media` -> `sync/73-linux`)
   - **Diff evidence**: Adds `CCP.Core/Services/Glassroad/GlassroadOwnMediaRules.cs` (`GlassroadOwnMediaSelection`), advertises `caps.ownMedia` in `CCP.Avalonia/Views/Games/GameWindow.Glassroad.cs:139-140`, handles `case "own-media-list"` via `OnGlassroadOwnMediaList()` in `GameWindow.Glassroad.cs:149-151` and `GameWindow.GlassroadPictures.cs:167-198`, retains `_server` in `GameWindow.FirstRace.cs:115`, and allows loopback origin in `Assets/web/glassroad/host/localLibrary.js` (`libraryOrigin`).
   - **WPF**: `GlassroadHostService.OwnMedia.cs:15-50`, `GlassroadOwnMediaRules.cs:18-90`, `GlassroadRules.cs:49`, `GlassroadHostService.cs:292-294`.
   - **Avalonia**: Absent on `agy/base` (`GameWindow.Glassroad.cs:159-210`, `GlassroadHostRules.cs:49-61`).

2. **Classic Race Creator Mod Visuals (`MergeRaceModMedia` + `/ccp.mod/` serving)** — **TAKEN (`#5767`)**
   - **PR**: `#5767` (`avalonia-port/cloud-r72-s11-game-race-1` -> `port/7.2`)
   - **Diff evidence**: Adds `GameMediaManifest.RaceModRoot()` and `MergeRaceModMedia()` in `CCP.Core/Services/Chaos/GameMediaManifest.cs`, serves `/ccp.mod/` in `CCP.Avalonia/Platform/WebAssetServer.cs`, and merges mod images/videos in `CCP.Avalonia/Views/Games/GameWindow.Race.cs:175-182`. (Does not populate `init.modContent`, tracked in FREE-10).
   - **WPF**: `CaucusHostService.cs:177-179,288`, `DtrhModContent.cs:55-65,116-170`.
   - **Avalonia**: `GameWindow.Race.cs:177-178`.

3. **Linux Electron Shell Stable Storage Origin (`ccp-race://game`)** — **TAKEN (`#5866`)**
   - **PR**: `#5866` (`avalonia-port/cloud-r72-s12-rt-linux-host-1` -> `port/7.2`)
   - **Diff evidence**: Registers privileged `ccp-race://game` scheme in `Assets/web/glassroad-shell/main.js` proxying to the loopback server with `ccp_t` so Chromium storage persists across restarts.
   - **WPF**: `GlassroadHostService.cs:105,114` (fixed `https://ccp.game` origin + `browser_data_glassroad`).
   - **Avalonia**: `Assets/web/glassroad-shell/main.js:95,123` currently loads ephemeral `http://127.0.0.1:<port>`.

4. **Loopback WebAssetServer Stable Port / Page Origin Persistence** — **TAKEN (`#5229`)**
   - **PR**: `#5229` (`avalonia-port/cloud-r72-row8-game-race--race-stable-page-origin` -> `port/7.2`)
   - **Diff evidence**: Persists loopback port in `web-asset-port.txt` in `CCP.Avalonia/Platform/WebAssetServer.cs` and shows one-time `PageOriginNotice` in `CCP.Avalonia/Views/Games/GameWindow.cs`.
   - **Avalonia**: `WebAssetServer.cs` currently binds a random port per run.

5. **Linux Race Engine Sandbox Probe (`LinuxRaceHost.ProbeEngineAsync`)** — **TAKEN (`#5128`)**
   - **PR**: `#5128` (`avalonia-port/cloud-r72-row8-rt-linux-packaging--rt-host-sandbox-probe` -> `port/7.2`)
   - **Diff evidence**: Adds bounded 4 s `ProbeEngineAsync` in `CCP.Avalonia/Views/Games/LinuxRaceHost.cs`.

6. **Per-Account Garage Owned Snapshot & Account-Versioned Ownership Sync** — **TAKEN (`#4745`, `#4025`)**
   - **PRs**: `#4745` (`avalonia-port/cloud-r72-recut-row4-game-race` -> `port/7.2`) and `#4025` (`avalonia-port/cloud-r72-row4-game-race` -> `avalonia-port/cloud-r72-row3-game-race`).
   - **Diff evidence**: `#4745` keys `Assets/web/glassroad/meta/owned.js` per account (`glassroad.owned.v1.<account>`). `#4025` additionally adds `accountVersion` tagging across `PrizeOwnership.cs`, `GameWindow.Glassroad.cs`, `GlassroadHostRules.cs`, and `Assets/web/glassroad/{boot.js,core/lifetime.js,host/bridge.js,meta/owned.js,net/lobbyApi.js}`. (Basic `PrizeOwnership.Changed` + `OwnedFrame` + `KartGrants` are already landed on `agy/base`).

7. **Web-Side Linux Scrolller Capability Gate (`createHostScrolllerFeed` + hide Scrolller chip)** — **TAKEN (`#3848`)**
   - **PR**: `#3848` (`avalonia-port/cloud-r72-a5-rt-linux-pictures` -> `port/7.2`)
   - **Diff evidence**: Updates `Assets/web/glassroad/{boot.js,host/scrolllerFeed.js,hud/cards.js}` so the page awaits `init.caps.scrolller` and hides the Scrolller chip when `false`. (Host half `GlassroadHostRules.RemotePicturesOffered` is already landed on `agy/base`).

> **Checked & NOT taking any FREE gap**:
> - `#4090` (`feat/gr-tunnel-2` -> `feat/glassroad-a`): Upcoming WPF/web Tunnel Vision 2 gameplay feature, NOT on `origin/main` yet.
> - `#5749` (`port(chaos): keep game windows above panel`): `AttachEligibleGameOwner` explicitly covers `JustDropId or DtrhId or PbpId` only — omits `GlassroadId` and `"raceclassic"` (tracked as FREE-8).
> - `#5893` (`port(race): record video sequence blocker`): Docs-only (`docs/avalonia-parity.html`), zero code changes.
> - `#5382` / `#5978`: Implement the Core `MandatoryVideoScheduler` sequence-end prerequisite (`VideoFinished`/`VideoCancelled` in `#5382`, `CleanEnd` in `#5978`) for AvatarTube/EmiDesk, NOT the `GameWindow.Race.cs` pause/resume wiring (tracked as FREE-9).
> - `#4578`: Already landed on `agy/base` (`GameWindow.FirstRace.cs:86-99`).
> - `#3886`: Superseded by landed `Assets/web/glassroad-shell/`.
> - `#5386`: Not an open PR (closed; per `#5893` only recorded a blocker without implementing the cloud bridge).

---

#### 4. `SKIPPED` Owner-Area Gaps

- None in `game-race` itself. (Installer / signing / release-path packaging of the Linux Electron race shell bundle would be `SKIPPED (owner area: installer/release path)` if scoped here.)

---

#### 5. `FREE` Candidates (All <= 300 Changed Lines Including Tests)

##### FREE-1: Wire BambiCloud browser messages and cloud clock in Classic Race (Part 1/2)
- **Title**: Wire BambiCloud browser messages and cloud clock in Classic Race (Part 1/2)
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Chaos/CaucusHostService.cs:278,369-380,695-696,706-711,1096-1106,1117-1289` — advertises `cloud = true` in `init.settings`, handles `cloud-open` (`url`, `front`) and `cloud-start`, lazily creates `RaceCloudWindow`, wires `Message`/`Hidden`, routes `cloud-track`, `cloud-clock`, `cloud-play`, `cloud-pause`, `cloud-ended`, `cloud-failed`, enforces `RacingAccess.CanOpenCloud` with `CloudTrackRetry` + `RefuseCloudTrack`, drives `CloudTrackClock` + `SetCloudPaused`, and disposes `_cloud` in `DisposeAll`.
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Games/RaceCloudWindow.cs:15-307`, `CCP.Core/Services/Race/TrackClock.cs:87-120` (`CloudTrackClock`), and `CCP.Core/Services/Race/RacingAccess.cs:112` (`CloudTrackRetry`) already exist, but `CCP.Avalonia/Views/Games/GameWindow.Race.cs:35,96-138,200` leaves `RaceCloudOffered = false` and has no `cloud-open`/`cloud-start` handlers or `RaceCloudWindow` integration.
- **Files to change**: `CCP.Avalonia/Views/Games/GameWindow.Race.cs`, `CCP.Avalonia/Views/Games/GameWindow.RaceCloud.cs` (new partial), `Tests/CCP.Avalonia.Tests/GameWindowTests.RaceCloud.cs` (new).
- **Est. lines**: 240
- **Safety-adjacent**: `yes (close — DisposeRace must dispose RaceCloudWindow and pause/stop cloud audio on panic/close so no BambiCloud window or audio outlives panic)`

##### FREE-2: Connect RaceCloudFetch hash probe and chart analysis to Classic Race cloud tracks (Part 2/2)
- **Title**: Connect RaceCloudFetch hash probe and chart analysis to Classic Race cloud tracks (Part 2/2)
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Chaos/CaucusHostService.cs:1301-1360` (`BeginCloudChart`, `ChartCloudTrackAsync`: `AuthoredCharts.CloudIdFrom`, `TryChartWithoutAnalysis` by `cloudId` then `ProbeCloudHashAsync`, fallback `DownloadCloudTrackAsync` -> `AnalyzeTrack`, temp file deletion and sweep).
- **Avalonia (`agy/base`)**: `CCP.Core/Services/Race/RaceCloudFetch.cs:21-148` already implements `ProbeHashAsync`, `DownloadAsync`, `DeleteCloudTemp`, and `SweepCloudTemp`, and `CCP.Avalonia/Views/Games/GameWindow.RaceTracks.cs:170-236` implements local `RaceTryChartWithoutAnalysis`/`RaceAnalyzeTrack`, but nothing invokes `RaceCloudFetch` when a cloud track starts.
- **Files to change**: `CCP.Avalonia/Views/Games/GameWindow.RaceCloud.cs`, `CCP.Avalonia/Views/Games/GameWindow.RaceTracks.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.RaceCloud.cs`.
- **Est. lines**: 150
- **Safety-adjacent**: `no`

##### FREE-3: Compute Classic Race payout `skillMult` from `SkillTreeRules.GetTotalXpMultiplier`
- **Title**: Compute Classic Race payout `skillMult` from `SkillTreeRules.GetTotalXpMultiplier`
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Chaos/CaucusHostService.cs:453-454,486-487` (`double skillMult = App.SkillTree?.GetTotalXpMultiplier() ?? 1.0; int finalXp = (int)Math.Round(baseXp * skillMult);`).
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Games/GameWindow.Race.cs:232` reads `ChaosRunState.SkillMultProvider?.Invoke() ?? 1.0`, which is never seeded anywhere in `CCP.Avalonia/` (unlike `GameWindow.Dtrh.cs:470`, which calls `SkillTreeRules.GetTotalXpMultiplier(CoreSettings.Current, DateTime.Now.Hour, 0.0)`), so Classic Race always sends `skillMult = 1.0` and under-reports `finalXp`.
- **Files to change**: `CCP.Avalonia/Views/Games/GameWindow.Race.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.cs`.
- **Est. lines**: 35
- **Safety-adjacent**: `no`

##### FREE-4: Support Scrolller video clips and `mediaOrigin` in Glassroad Pictures feed (non-Linux)
- **Title**: Support Scrolller video clips and `mediaOrigin` in Glassroad Pictures feed on non-Linux hosts
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Glassroad/GlassroadRules.cs:51,62,77-91` (`caps.scrolller` advertises `clips = true, mediaOrigin = "https://ccp.assets"`, `PicturesFeed` mixes up to half `kind: "video"` clips with stills), `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.Pictures.cs:31,106,127-143` (`GoonOnlineMedia.ForGame("race3d", ...)` capturing both `snap.Images` and `snap.Videos`).
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Games/GlassroadHostRules.cs:58-60` omits `clips` and `mediaOrigin` from `caps.scrolller`; `CCP.Avalonia/Views/Games/GameWindow.GlassroadPictures.cs:37,159-176` uses `GoonOnlineMedia.ForGameStills` (stills only) and `CCP.Core/Services/Glassroad/GlassroadPictures.cs:25-34` lacks a `clips` parameter, even though `CCP.Core/Services/GoonGame/GoonOnlineMedia.cs:263` already provides `ForGame`. (Linux keeps `caps.scrolller = false` via `GlassroadHostRules.RemotePicturesOffered`).
- **Files to change**: `CCP.Core/Services/Glassroad/GlassroadPictures.cs`, `CCP.Avalonia/Views/Games/GlassroadHostRules.cs`, `CCP.Avalonia/Views/Games/GameWindow.GlassroadPictures.cs`, `CCP.Avalonia/Views/Games/GameWindow.Glassroad.cs`, `Tests/CCP.Core.Tests/GlassroadPicturesTests.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.GlassroadPictures.cs`.
- **Est. lines**: 120
- **Safety-adjacent**: `no`

##### FREE-5: Route Prize Counter kart Wear back to Glassroad garage (`owned.wear` + focus)
- **Title**: Route Prize Counter kart Wear back to Glassroad garage with `owned.wear` and focus
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/PrizeCounter/PrizeCounterHostService.cs:219,243-247,365` (`FamilyKart` sets `WornItem = id; CloseFor(CloseWear)` when `from == "glassroad"`), `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:339-350` (reads `WornItem` on `CloseWear`, calls `GlassroadRules.CounterReturn(reason, kartWorn: worn != null)`, sends `OwnedFrame(grants, worn)`, and restores focus), `ConditioningControlPanel/Services/Glassroad/GlassroadRules.cs:120-135`.
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Games/GameWindow.PrizeCounter.cs:145-159,196` only advertises `wears = ["profile"]` and ignores kart `wear` frames; `CCP.Avalonia/Views/Games/GlassroadHostRules.cs:89-90` `OwnedFrame` has no `wear` field; `CCP.Avalonia/Views/Games/GameWindow.Glassroad.cs:230-246` never passes `wear` and suppresses focus for all `CloseWear`.
- **Files to change**: `CCP.Avalonia/Views/Games/GameWindow.PrizeCounter.cs`, `CCP.Avalonia/Views/Games/GlassroadHostRules.cs`, `CCP.Avalonia/Views/Games/GameWindow.Glassroad.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.GlassroadCounter.cs`.
- **Est. lines**: 95
- **Safety-adjacent**: `yes (close — must preserve panic and app-exit close suppression of owned re-send and focus)`

##### FREE-6: Handle `report-bug` and `fire-payload` in Classic Race
- **Title**: Handle `report-bug` and `fire-payload` (video refusal + audio payload) in Classic Race
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Chaos/CaucusHostService.cs:333-335,347-349,395-425,529-544` (`report-bug` opens `BugReportWindow` owned by race window; `fire-payload` refuses `kind:"video"`, builds `AudioPayload` via `EffectPayloadFactory.Build(EffectBubblePayloadKind.Audio)`, clamps `strength` 0..100 and `durationMult` 0.1..10.0, and fires it).
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Games/GameWindow.Race.cs:92-139` handles neither message. `BugReportWindow.ShowDialogSafe(this)` is already used by DTRH (`GameWindow.Dtrh.cs:191-193`), and `EffectPayloadFactory.Build(EffectBubblePayloadKind.Audio)` already exists in `CCP.Core/Services/Chaos/EffectPayloadFactory.cs:24`.
- **Files to change**: `CCP.Avalonia/Views/Games/GameWindow.Race.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.cs`.
- **Est. lines**: 75
- **Safety-adjacent**: `no`

##### FREE-7: Isolate Windows WebView2 profile and enable autoplay for Glassroad and Classic Race
- **Title**: Set own Windows WebView2 profile and `--autoplay-policy=no-user-gesture-required` for Glassroad and Classic Race
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:114,121` (`browser_data_glassroad`, `--autoplay-policy=no-user-gesture-required`), `ConditioningControlPanel/Services/Chaos/CaucusHostService.cs:194,207` (`browser_data_race`, `--autoplay-policy=no-user-gesture-required`).
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Games/GameWindow.cs:270-393` sets neither `WindowsUserDataFolder` nor `WindowsBrowserArguments` for `GlassroadId` or `"raceclassic"` (unlike `FypId`, `JustDropId`, `PbpId`, and PR `#5865`'s `DtrhId`).
- **Files to change**: `CCP.Avalonia/Views/Games/GameWindow.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.PageFullscreen.cs` (and/or `Tests/CCP.Avalonia.Tests/GameWindowTests.RaceAutoplay.cs`).
- **Est. lines**: 55
- **Safety-adjacent**: `no`

##### FREE-8: Keep Glassroad and Classic Race windows above MainShellWindow (`OwnedByMainWindow`)
- **Title**: Attach MainShellWindow owner stacking to Glassroad and Classic Race windows
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:118` (`OwnedByMainWindow = true`), `ConditioningControlPanel/Services/Chaos/CaucusHostService.cs:203` (`OwnedByMainWindow = true`).
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Games/GameWindow.cs:181-182` attaches owner only for `JustDropId`; open PR `#5749` extends `AttachEligibleGameOwner` to `JustDropId or DtrhId or PbpId` only, omitting `GlassroadId` and `"raceclassic"`. (Best sequenced after `#5749` lands or sharing its `AttachJustDropOwner` seam).
- **Files to change**: `CCP.Avalonia/Views/Games/GameWindow.JustDropOwner.cs`, `CCP.Avalonia/Views/Games/GameWindow.cs`, `Tests/CCP.Avalonia.Tests/JustDropOwnerTests.cs`.
- **Est. lines**: 35
- **Safety-adjacent**: `yes (close — owner close closes owned game window; panic close must remain unaffected)`

##### FREE-9: Pause Classic Race during mandatory video and resume after sequence end
- **Title**: Pause Classic Race on `VideoStarted` and resume + refocus on mandatory video sequence end
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Chaos/CaucusHostService.cs:217,558-594,705` (`App.Video.VideoStarted` -> `PostPause(true)`; `App.Video.VideoEnded` -> `PostPause(false)` + `_host?.FocusWeb()`, unhooked in `DisposeAll`).
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Games/GameWindow.Race.cs:58-76,345-362` has no `CoreEngine.Video` subscription. Blocked on a sequence-end video event (`MandatoryVideoScheduler.VideoEnded` fires per clip before verdict retries); depends on `#5382` (`VideoFinished`/`VideoCancelled`) or `#5978` (`CleanEnd`) landing in Core first.
- **Files to change**: `CCP.Avalonia/Views/Games/GameWindow.Race.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.cs`.
- **Est. lines**: 75
- **Safety-adjacent**: `yes (close/panic — panic video stop must not refocus a closing/exiting race window)`

##### FREE-10: Read `boot-error` `message` fallback and pass creator mod `modContent` in Classic Race init
- **Title**: Read `boot-error` `message` fallback and wire `DtrhModContent` init payload for Classic Race
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Chaos/CaucusHostService.cs:285,345` (`modContent = DtrhModContent.BuildInitPayload()`, `boot-error` reads `o["message"] ?? o["msg"]`), `GlassroadHostService.cs:309` (`o["message"] ?? o["msg"]`), `ConditioningControlPanel/Services/Chaos/DtrhModContent.cs:70-114`.
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Games/GameWindow.cs:561` logs only `(string?)o["msg"]`; `CCP.Avalonia/Views/Games/GameWindow.Race.cs:205` hardcodes `modContent = null` (PR `#5767` only merges mod images/videos, not `dtrh.json` tint/drone/drift/portrait `modContent`).
- **Files to change**: `CCP.Core/Services/Chaos/GameMediaManifest.cs` (or Core `DtrhModContent`), `CCP.Avalonia/Views/Games/GameWindow.Race.cs`, `CCP.Avalonia/Views/Games/GameWindow.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.cs`.
- **Est. lines**: 160
- **Safety-adjacent**: `no`

##### Notes on Deferred / Out-of-Scope Minor Differences
- **Classic `sfx` frame** (`CaucusHostService.cs:326-332`): `ChaosSfx` is not ported to Avalonia; `GameWindow.Race.cs:198` intentionally sends `hostSfx = false` so `raceBoot.js` plays bundled in-page audio cues without silent failures.
- **Dev CLI flags** (`App.xaml.cs:3261,3317,3328` `--race`, `--race-track`, `--race-cloud`): Developer diagnostic shortcuts only; low priority compared to user-facing gaps above.
- **Back Room cabinet transfer** (`BackRoomHostService.cs:551-554,855`, `CaucusHostService.cs:280` `returnToCasino`): Belongs to the Back Room host row (`game-backroom`).


---

## Row 07: `shell-ambient-fx`

### Parity Scout Report: `shell-ambient-fx`

- **Lane**: `agy3-scout4` (read-only)
- **WPF Spec Ref**: `origin/main` (`3e548931`)
- **Avalonia Target Ref**: `agy/base` (`ab1886865d`)
- **Counts**: `TAKEN`: **1** (`#5965`) | `SKIPPED`: **0** | `FREE`: **0** (all code-port gaps in `shell-ambient-fx` are implemented on `agy/base` or owned by sibling rows `ctrl-ambient-fx-canvas` / `s19-panel-quiet`; row closure is blocked only on `#5965` merging plus a supervisor decision entry in `docs/avalonia-decisions.html` for live `MotionGateChanged` re-gating vs WPF's `SwitchTabFx(string.Empty)`)

---

#### 1. Ledger Summary (`docs/avalonia-parity.html` on `agy/base`)

One row exists for `shell-ambient-fx`:

| Occurrence | Line | Status | WPF Reference | Avalonia Reference | Key Notes |
|---|---|---|---|---|---|
| 1 | `65` | `stub` | `ConditioningControlPanel/MainWindow/MainWindow.AmbientFx.cs` | `CCP.Avalonia/Views/Windows/MainShellWindow.AmbientFx.cs`; `CCP.Avalonia/Controls/AmbientFxCanvas.cs` | Premium room enrolls under `premium` (legacy `exclusives` redirects there); `settings` and `programs` already enrolled; `TabAmbientRegistryTests.PremiumRoomRegistersOnceAndParksThroughRealNavigation` covers premium, duplicate visits, pause persistence, motion/performance gates, and retired Play canvas. Historical notes claiming `chaster` and `appsettings` Account & Plans copy were missing are superseded by the trailing `close9 review 2026-11-15` note: Chaster landed with `#5263` (`ChasterTabView.Ground.cs:64,67`), Account copy is live, and status was left as `stub` for the next ledger pass. |

##### Boundary with Sibling Rows (No Double-Counting)
- **`ctrl-ambient-fx-canvas`** (already scouted in `/home/antigravity/lane-cache/rows/ctrl-ambient-fx-canvas.md`) and **`s19-panel-quiet`** (`docs/avalonia-parity.html:804`): own `AmbientFxCanvas` internals (Skia additive compositing, `VaultMotes`) and the show-running stand-down (`MotionFx.PanelQuiet` / `AmbientFxConfig.RunDuringShow` / `Env.SetShowRunning` / `ChkAutoPerformance_Changed` live refresh — already scoped as `ctrl-ambient-fx-canvas` FREE Candidate 3; open PR `#5671` only reorders the Motion card in `PerformanceSettingsSection.axaml` and does not implement `PanelQuiet`).
- **`shell-ambient-fx`** owns the shell tab-level ambient registry (`MainWindow.AmbientFx.cs` ↔ `MainShellWindow.AmbientFx.cs`: `_tabFxCanvases`, `RegisterTabFx`, `EnsureTabFx`, `SwitchTabFx`, `AmbientFrameRate`), its `ShowTab` / `RefreshAmbientMotion` call sites, and verifying all 7 WPF `RegisterTabFx` enrollments.

---

#### 2. Runtime Hooks Checked

| Hook / Subsystem | WPF (`origin/main`) | Avalonia (`agy/base`) | Verdict |
|---|---|---|---|
| **Registry core (`_tabFxCanvases`, `RegisterTabFx`, `SwitchTabFx`)** | `MainWindow/MainWindow.AmbientFx.cs:16-53`: case-insensitive dictionary, idempotent dedupe, null/empty guards, exception-swallowing, pauses non-incoming keys and resumes incoming key. | `Views/Windows/MainShellWindow.AmbientFx.cs:34-51,81-104`: identical registry + `Pause()`/`Resume()` contract; adds lazy `EnsureTabFx(tab)` (`:59-77`), `ApplyDeeperGlyphDrift(tab)` (`:87`), and `ApplyLockdownPulse(tab)` (`:88`) at top of `SwitchTabFx`. | Parity met |
| **`AmbientFrameRate = 30`** | `MainWindow/MainWindow.AmbientFx.cs:14`: `Timeline.SetDesiredFrameRate(..., 30)` cap for WPF storyboards. | Intentionally omitted (`MainShellWindow.AmbientFx.cs:14-18`): Avalonia has no WPF storyboards; ambient loops ride the shared 30 fps `BeatLoop` (`Helpers/BeatLoop.cs:14,39`) or `FrameClock`. | Intentional N/A |
| **Tab switch hook (`ShowTab` → `SwitchTabFx`)** | `MainWindow/MainWindow.TabNavigation.cs:364`: `SwitchTabFx(CanonicalTabKey(tab))` (`CanonicalTabKey` at `:109-110` only maps `"lab"` → `"play"`; `"progression"` at `:478` passes raw `"progression"`). | `Views/Windows/MainShellWindow.TabNavigation.cs:143,146-147,161,191-195,203,207`: lowercases `tab`, redirects `"exclusives"` → `"premium"`, rewrites `"lab"` → `"playeyes"`, flips `IsVisible`, updates `CurrentTab`, calls `SwitchTabFx(tab)`. Neither WPF nor Avalonia registers `"play"` or maps `"progression"` → `"settings"`. | Parity met |
| **Enrollment 1–2: `settings` (`MosaicFx`, `FavoritesDrawerFx`)** | `MainWindow/MainWindow.DashboardFx.cs:142,145` (called from `MainWindow.xaml.cs:312`). | `Views/Windows/MainShellWindow.DashboardFx.cs:45,47` (called from `MainShellWindow.axaml.cs:174`). | Wired; test proof **TAKEN (#5965)** |
| **Enrollment 3: `enhancements` (`SkillTreeFx`)** | `MainWindow/MainWindow.EnhancementsFx.cs:98`. | `Views/Windows/MainShellWindow.EnhancementsFx.cs:60`, invoked once via `EnsureTabFx("enhancements")` (`MainShellWindow.AmbientFx.cs:65`). | Wired; test proof **TAKEN (#5965)** |
| **Enrollment 4: `availablesubjects` (`SubjectsAmbientFx`)** | `MainWindow/MainWindow.SubjectsFx.cs:71`. | `Views/Windows/MainShellWindow.SubjectsFx.cs:47`, invoked once via `EnsureTabFx("availablesubjects")` (`MainShellWindow.AmbientFx.cs:66`). | Wired; test proof **TAKEN (#5965)** |
| **Enrollment 5: `programs` (ignition particles)** | `MainWindow/MainWindow.ProgramsFx.cs:799`. | `Views/Tabs/ProgramsTabView.Ignition.cs:376` (`Shell?.RegisterTabFx("programs", _particles)`, `Shell` at `ProgramsTabView.axaml.cs:137`). Tested in `Tests/CCP.Avalonia.Tests/ProgramIgnitionTests.cs:100-104`. | Parity met |
| **Enrollment 6: `chaster` (`GroundAmbient`)** | `Views/Tabs/ChasterTabView.Fx.cs:147`. | `Views/Tabs/ChasterTabView.Ground.cs:64-67` (`RegisterTabFx("chaster", GroundAmbient)`). Tested in `Tests/CCP.Avalonia.Tests/ChasterGroundFxTests.cs:49-77`. | Parity met |
| **Enrollment 7a: `premium` (`ExclusivesAmbientFx`)** | `MainWindow/MainWindow.Exclusives.cs:381` (`!VaultView.PlansMode`). | `Views/Windows/MainShellWindow.AmbientFx.cs:70-73` (`EnsureTabFx("premium")`, legacy `"exclusives"` redirects at `TabNavigation.cs:146-147`). Tested in `Tests/CCP.Avalonia.Tests/TabAmbientRegistryTests.cs:24-147`. | Parity met |
| **Enrollment 7b: `appsettings` (`PlansMode` copy)** | `MainWindow/MainWindow.Exclusives.cs:381,1481,1495`: registers `PlansView.ExclusivesAmbientFx` under `"appsettings"`; `StopVaultMotion` early-returns for `PlansMode`. | Not registered in `_tabFxCanvases`; instead `Views/Tabs/AppSettingsTabView.axaml.cs:70-76,197` drives `SectionAccount.PlansView.PlansActive = IsVisible && key == "account"`, which calls `StartAmbient()` / `_ambientFx.Stop()` (`Views/Tabs/ExclusivesTabView.axaml.cs:164-175`). Tested in `AccountPlansVaultTests.cs:54-69` and explicitly verified in **TAKEN (#5965)** (`Assert.False(registry.ContainsKey("appsettings"))` + `IsTicking` transitions). | Parity met; registry test **TAKEN (#5965)** |
| **Retired `play` tab** | `Views/Tabs/PlayTabView.xaml.cs:31`: no registered canvas since 2026-09-18 hero move. | No `AmbientFxCanvas` in `PlayTabView`; verified in `TabAmbientRegistryTests.cs:137-139`. | Parity met |
| **Motion gate drop (`RefreshAmbientMotion` → `SwitchTabFx(string.Empty)`)** | `MainWindow/MainWindow.ChromeFx.cs:97` subscribes `MotionFx.AmbientChanged += RefreshAmbientMotion`; `MainWindow/MainWindow.UiUpdates.cs:2575-2582` calls `SwitchTabFx(string.Empty)` when `!MotionFx.AllowAmbientLoops`, setting `_paused = true` on every registered canvas until the next `ShowTab`. | Not called. Every `AmbientFxCanvas` subscribes to `Env.MotionGateChanged` (`Controls/AmbientFxCanvas.cs:698,772-785`) and evaluates `ShouldRun()` live (`:798-820`), keeping `VaultMotes` ticking at `Reduced` (`TabAmbientRegistryTests.cs:122-125`) and resuming immediately on `Full` (`:129-131`). | Intentional improvement; needs decision entry in `docs/avalonia-decisions.html` (noted in `#5965`) |
| **Deeper glyph drift & Lockdown pulse hooks in `SwitchTabFx`** | `MainWindow/MainWindow.DeeperFx.cs:62-119` (visibility + `Activated`/`Deactivated`/`StateChanged`, no `AmbientChanged` subscriber); `MainWindow/MainWindow.Animations.cs:112`, `TabNavigation.cs:357`, `UiUpdates.cs:2580`. | `MainShellWindow.AmbientFx.cs:67,87-88` drives `EnsureDeeperFx`/`ApplyDeeperGlyphDrift` (`MainShellWindow.DeeperFx.cs:56-113`, `BeatLoop.WatchTop` at `Helpers/BeatLoop.cs:134-142` stops on window close) and `ApplyLockdownPulse` (`MainShellWindow.Animations.cs:44-51`; stopped on `!AllowAmbientLoops` at `SectionChrome.cs:224` and `Closed` at `MainShellWindow.axaml.cs:200`, `SectionChrome.cs:213`). Tested in `AmbientBeatLoopsTests.cs:400-425`. | Parity met |
| **`App.xaml.cs` / Panic / Show stand-down** | `App.xaml.cs:796,807` (`IsSessionRunning`/`IsEngineRunning` → `MotionFx.SetShowRunning` → `PanelQuiet`); no panic call directly into `SwitchTabFx` (panic stops engine/session, which updates `SetShowRunning`). | `App.axaml.cs:570,578` seeds palette; `PanelQuiet` / `SetShowRunning` not wired yet (owned by sibling rows `ctrl-ambient-fx-canvas` Candidate 3 & `s19-panel-quiet`, not double-counted here). | Owned by `ctrl-ambient-fx-canvas` / `s19-panel-quiet` |

---

#### 3. `TAKEN` Gaps

##### TAKEN-1: Registry test proofs for `settings` (`MosaicFx` + `FavoritesDrawerFx`), `enhancements` (`SkillTreeFx`), `availablesubjects` (`SubjectsAmbientFx`), and `appsettings` Account & Plans parking + ledger refresh
- **Open PR**: `#5965` (`test(ambient): prove the tab ambient registry; shell-ambient-fx stays stub`, branch `avalonia-port/s21-close-ambient-fx`, base `sync/73-linux`).
- **Diff evidence**:
  - `Tests/CCP.Avalonia.Tests/TabAmbientRegistryTests.cs` (`+64/-0`): adds `DashboardSkillTreeAndRosterCanvasesRegisterAndParkByTab`, asserting `registry["settings"]` equals `[MosaicFx, FavoritesDrawerFx]`, `ShowTab("enhancements")` registers `SkillTreeFx` once and pauses `settings`, `ShowTab("availablesubjects")` registers `SubjectsAmbientFx` once and pauses `enhancements`, `ShowTab("appsettings")` + `FocusSection("account")` ticks `PlansView`'s `ExclusivesAmbientFx` without registering `"appsettings"` and parks it on `ShowTab("settings")`, and revisiting `enhancements` keeps a single registration and resumes ticking.
  - `docs/avalonia-parity.html:65` (`+1/-1`): updates `shell-ambient-fx` notes with verified references for all enrollments and explicitly records why the row remains `stub` (no decision entry yet in `docs/avalonia-decisions.html` for live `MotionGateChanged` re-gating vs WPF `MainWindow.UiUpdates.cs:2575-2582` `SwitchTabFx(string.Empty)` — note `#5965` cites an older line range `2389-2395`; on `origin/main` @ `3e548931` it is `:2575-2582`).
- **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.DashboardFx.cs:142,145`, `MainWindow.EnhancementsFx.cs:98`, `MainWindow.SubjectsFx.cs:71`, `MainWindow.Exclusives.cs:381`, `MainWindow.AmbientFx.cs:23-53`.
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/MainShellWindow.DashboardFx.cs:45,47`, `MainShellWindow.EnhancementsFx.cs:60`, `MainShellWindow.SubjectsFx.cs:47`, `MainShellWindow.AmbientFx.cs:41-104`, `Views/Tabs/AppSettingsTabView.axaml.cs:70-76,197`, `Tests/CCP.Avalonia.Tests/TabAmbientRegistryTests.cs:24-147`.

*(Other open PRs inspected and confirmed NOT overlapping `shell-ambient-fx` code: `#5863` adds `DrawTokens` additive compositing in `AmbientFxCanvas.cs` for `ctrl-ambient-fx-canvas`; `#5941` adds `PromoCardWindow.Art.cs`; `#5671` reorders the Motion card in `PerformanceSettingsSection.axaml` for `s19-panel-quiet`; `#5894` adds Chaster press/hover FX; `#5314` is the declutter Games/Just Drop/Deeper tile stripout touching `TabAmbientRegistryTests.cs` by 1 line; `#4509`/`#4347`/`#4131`/`#3514` do not touch `MainShellWindow.AmbientFx.cs`.)*

---

#### 4. `SKIPPED` (Owner Area)

None.

---

#### 5. `FREE` Candidates

**None (`0` FREE code-port candidates for `shell-ambient-fx`).**

##### Rationale & Blocker for Closing `shell-ambient-fx`
1. **All shell-level tab registry code and all 7 WPF tab enrollments are already implemented on `agy/base`**, and the remaining missing test proofs (`settings`, `enhancements`, `availablesubjects`, `appsettings`) are **TAKEN by open PR `#5965`**.
2. **Do NOT port WPF's `RefreshAmbientMotion -> SwitchTabFx(string.Empty)` (`origin/main:ConditioningControlPanel/MainWindow/MainWindow.UiUpdates.cs:2575-2582`)**:
   - In WPF, `SwitchTabFx(string.Empty)` sets `_paused = true` on every registered canvas when `!MotionFx.AllowAmbientLoops`, stranding canvases paused until a subsequent `ShowTab(...)`.
   - On Avalonia (`agy/base`), `AmbientFxCanvas.OnMotionGate` (`CCP.Avalonia/Controls/AmbientFxCanvas.cs:698,772-785`) re-evaluates `ShouldRun()` live, which intentionally preserves `Reduced`-mode `VaultMotes` on the Premium room and immediately resumes the active tab's canvas when returning to `Full` — both locked down by existing passing assertions at `Tests/CCP.Avalonia.Tests/TabAmbientRegistryTests.cs:122-134`.
   - Porting `SwitchTabFx(string.Empty)` would regress both behaviours and break `TabAmbientRegistryTests`.
   - **Blocker**: Closing `shell-ambient-fx` from `stub` → `wired` only requires (a) merging `#5965` and (b) recording a brief supervisor decision in `docs/avalonia-decisions.html` approving live `Env.MotionGateChanged` re-gating over WPF's `SwitchTabFx(string.Empty)` park-until-next-tab behaviour.
3. **Show-running stand-down (`PanelQuiet` / `SetShowRunning`)** is a real gap on `agy/base` affecting shell ambient FX during active sessions/engines, but it is **owned by sibling rows `ctrl-ambient-fx-canvas` (already scoped as FREE Candidate 3 in `~/lane-cache/rows/ctrl-ambient-fx-canvas.md`) and `s19-panel-quiet`**, so it is not double-counted here.


---

## Row 08: `shell-deeper-tab`

> **Verifier correction applied (Wave 2 `_verify_wave2.md`):** Original Candidate 3 targeted `MainShellWindow.DeeperTab.cs:63-76` (`BtnDeeper_Click`), which has **0 callers** on `agy/base`. Live rail navigation enters Deeper via `MainShellWindow.TabNavigation.cs:324` (`case "deeper": InitializeDeeperHub(); _ = CheckDeeperSubmissionStatusesAsync(); break;`), which never retires `HasSeenDeeperTab`, never stops `"deeper"` pulse, and never calls `UpdateDeeperWelcomeCardVisibility()` (unlike `case "programs"` at `:350-358`). Candidate 3 is retargeted to `MainShellWindow.TabNavigation.cs:324` (`case "deeper"`) + deleting dead `BtnDeeper_Click` (~45 lines).

### Parity Scout Report: `shell-deeper-tab`

- **Lane**: `agy3-scout4`
- **Date**: `2026-11-29`
- **Avalonia base**: `agy/base` @ `ab1886865dc0654fd70e156242bf79562fd8ac83`
- **WPF spec ref**: `origin/main` @ `3e548931e9b4a8315efaa509e1ff16026adb3c36`
- **Summary counts**: `TAKEN: 4` | `SKIPPED (owner area): 1` | `FREE: 3` (all <= 300 lines)

---

#### 1. Ledger Summary (`docs/avalonia-parity.html`, `~/lane-cache/ledger_rows.json`)

- **Occurrences**: `1` (at `docs/avalonia-parity.html:95`)
- **Row ID**: `shell-deeper-tab`
- **Status**: `stub`
- **WPF Reference**: `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs`
- **Avalonia Mapping**: `CCP.Avalonia/Views/Windows/MainShellWindow.DeeperHub.cs`; `CCP.Avalonia/Views/Windows/MainShellWindow.DeeperImport.cs`; `CCP.Core/Services/Deeper/DeeperFileOpen.cs` (also implemented across `MainShellWindow.DeeperTab.cs`, `MainShellWindow.VideoEnhanceNudge.cs`, `MainShellWindow.DeeperSubmissions.cs`, `SettingsTabView.BrowserCard.cs`, `SettingsTabView.BrowserDiscovery.cs`, `SettingsTabView.BrowserEnhance.cs`)
- **Ledger Notes (current tail / Part B)**:
  - Already ported on `agy/base`: app-lifetime `EnhancementLibrary` (`App.StartDeeperLibrary`/`StopDeeperLibrary`, bundled demo seeding, `EnhancementResolver.LibraryMatchProvider`); visible-library watcher + close disposal; shared import batch (`EnhancementImportBatch`), drag-drop (`DropType.Enhancement`), file picker, directory memory, 1800 ms row reveal; two-step delete with 6 s undo grace + exit commit (`CommitPendingDeeperDeletesOnExit`); local-media player/editor CLI & IPC file-open dispatch (`DeeperFileOpen`, `HandlePendingFileOpen`, `SingleInstance`, `LauncherWindow`); player/editor error dialogs (all 10 languages); editor single-instance per path + panic-closeable error dialogs; welcome card tour/demo/dismiss handlers; `EnableDeeper` switch (`GeneralSettingsSection` + `ApplyEnableDeeper`); mandatory-video sidecar binding + engine-start nudge (`MaybePromptMandatoryVideoEnhancement`, startup modal ladder priority 70, `SkipMandatoryVideoEnhanceNudge`, panic cancellation); browser webcam consent/calibration toggle (`SettingsTabView.BrowserCard.cs`), browser enhancement toggle/match status (`SettingsTabView.BrowserEnhance.cs`), `ChkForceShowBambiCloud`, browser auto-discovery host + badge (`SettingsTabView.BrowserDiscovery.cs`); HypnoTube catalogue lookup toast + picker + download/open (`MainShellWindow.DeeperTab.cs:169-275`) and catalogue submission + status badges (`MainShellWindow.DeeperSubmissions.cs`).
  - Explicitly listed as **Part B** on `agy/base`:
    1. Library-folder failure reporting (`MainShellWindow.DeeperHub.cs:182`; WPF `MainWindow.DeeperTab.cs:724`) -> **TAKEN (#5867)**
    2. Welcome-card initial visibility (`DeeperTabView.axaml:432`, `DeeperTabView.axaml.cs:385`; WPF `Views/Tabs/DeeperTabView.xaml:580`) -> **TAKEN (#5867)**
    3. Browser discovery webcam prompt (`SettingsTabView.BrowserDiscovery.cs:119`; WPF `MainWindow.DeeperTab.cs:175, 325`) -> **TAKEN (#5867)**

---

#### 2. Runtime Hooks Checked (WPF `origin/main` vs Avalonia `agy/base`)

- **`App.xaml.cs` lifecycle & file-open dispatch**:
  - WPF: `App.xaml.cs:733, 735, 754, 757, 2794, 2800, 2812, 6120-6126` (`EnhancementLibrary`, `DeeperHost`, `DeeperBrowserDiscovery`, `BrowserEnhanceBridge` startup/disposal); `App.xaml.cs:1708, 3432` (`HandlePendingFileOpen` on second-launch IPC and first-launch deferred dispatch).
  - Avalonia: `App.axaml.cs:851-863, 1165, 2164` (`StartDeeperLibrary`/`StopDeeperLibrary`, `EnhancementResolver.LibraryMatchProvider`); `App.axaml.cs:1973-1982` & `LauncherWindow.axaml.cs:264-274` (`HandlePendingFileOpen`).
- **`MainWindow` load / tab-navigation / closing hooks**:
  - WPF: `MainWindow.xaml.cs:690-691` & `MainWindow.WindowChrome.cs:270-272` (`LibraryChanged +=/-= OnDeeperLibraryChanged`); `MainWindow.xaml.cs:3743` (`EnsureBrowserWebcamStateSubscribed`); `MainWindow.xaml.cs:3862-3865` (`ToggleEnhanceIfPossible` / `ChkForceShowBambiCloud` init); `MainWindow.xaml.cs:4039-4055` (1.2 s first-visit `StartDeeperTabPulse`); `MainWindow.WindowChrome.cs:184` (`CommitPendingDeeperDeletesOnExit`); `MainWindow.TabNavigation.cs:520-546` (`case "deeper"` lazy hub init + webcam refresh + submission poll); `MainWindow.SessionIO.cs:1601` (drag-drop `ImportEnhancementFiles`).
  - Avalonia: `MainShellWindow.DeeperHub.cs:59-78` (`EnsureDeeperLibrary` + `Closed` unsubscribe); `SettingsTabView.BrowserCard.cs:177-249` (`HookBrowserCard` + `SyncBrowserCard` + visual-tree attach/detach for `WebcamTracker.Instance.StateChanged` & `CoreMods.ModChanged`); `SettingsTabView.BrowserEnhance.cs:27-36` (`HookBrowserEnhance`); `MainShellWindow.TabTransitions.cs:315, 322, 336-340` (1.2 s `StartDeeperFirstVisitPulse`); `MainShellWindow.Tray.cs:308` (`CommitPendingDeeperDeletesOnExit`); `MainShellWindow.TabNavigation.cs:324` (`case "deeper"`); `MainShellWindow.SessionIO.cs:171-172` (`DropType.Enhancement -> ImportEnhancementFiles`); `MainShellWindow.axaml.cs:136, 195, 202` (`ApplyEnableDeeper`, `App.CatalogueLookup.SetOpener`/`ClearOpener`).
- **Engine Start/Stop, Panic, and Lockdown hooks**:
  - WPF: `MainWindow.StartStop.cs:476` (`if (!systemInitiated) MaybePromptMandatoryVideoEnhancement()`); `MainWindow.DeeperTab.cs:385-386, 444` (remote controller + Lockdown suppression, startup modal ladder priority 70); `MainWindow.StartStop.cs:607` & `MainWindow.xaml.cs:2128, 2211` (player panic pause & fullscreen exit).
  - Avalonia: `MainShellWindow.StartStop.cs:147-148` (`MaybePromptMandatoryVideoEnhancement`); `MainShellWindow.StartStop.cs:180, 184-185, 211` (stops video enhance nudge, closes `DeeperEditorErrors`, stops browser discovery & browser enhancement, exits player fullscreen); `PanicSurfaces.cs:43, 44, 57, 99, 139, 193, 194` (`deeper-editor-error`, `deeper-tutorial`, `deeper-nudge`, `browser-discovery`, `deeper-player`, `deeper-player-fullscreen`, `deeper-editor-audio`).
- **Browser navigation hooks**:
  - WPF: `MainWindow.Browser.cs:72-76, 117-135, 166` (`DeeperBrowserDiscovery.Attach` + `Bound`/`Unbound`, `BrowserEnhanceBridge` + `MatchChanged`, `TriggerCatalogueLookupForNavigation`).
  - Avalonia: `SettingsTabView.axaml.cs:220-230` + `MainShellWindow.Browser.cs:299` (`TriggerCatalogueLookupForNavigation`), `SettingsTabView.BrowserEnhance.cs:29-34` (`NavigationStarting`, `NavigationCompleted`, `NavigationFinished` -> `DiscoverBrowserEnhancementAsync`).
- **Sibling-row boundaries verified (not duplicated here)**:
  - `ShowDeeperEditorLayout()` (`MainWindow.DeeperTab.cs:123, 1170`) belongs to `s19-deeper-play-view` (`docs/avalonia-parity.html:802`).
  - `RefreshBrowserLoadingText()` (`MainWindow.DeeperTab.cs:532`, `MainWindow.xaml.cs:2823`) belongs to `shell-browser`.
  - Exit force-close of open `DeeperEditorWindow` / `EnhancementPlayerWindow` (`MainWindow.WindowChrome.cs:292-308`) belongs to `shell-window-chrome` (`docs/avalonia-parity.html:184`).

---

#### 3. `TAKEN` Gaps (Covered by Open PRs)

1. **Library-folder open failure reporting & library-folder source** — **TAKEN (`#5867`)**
   - **PR**: `#5867` (`avalonia-port/cloud-r72-s12-shell-deeper-tab-1`, base `port/7.2`)
   - **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs:724-742` (`BtnDeeperOpenLibraryFolder_Click`: reads `App.EnhancementLibrary?.LibraryFolder`, creates directory, shell-opens, and shows `MessageBox.Show(this, ex.Message, "Deeper", OK, Warning)` on failure).
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/MainShellWindow.DeeperHub.cs:182-190` hardcodes `DeeperLocalLibrary.DefaultFolder`, ignores `ExternalOpener.Open` returning `false`, and only logs in `catch` with no warning dialog.
   - **PR diff evidence**: `CCP.Avalonia/Platform/ExternalOpener.cs` adds `Open(string? target, out string? error)`; `CCP.Avalonia/Views/Windows/MainShellWindow.DeeperHub.cs` updates `OpenDeeperLibraryFolder` to use `_deeperLibrary?.LibraryFolder ?? DeeperLocalLibrary.DefaultFolder`, throw on failed `ExternalOpener.Open`, and call `ShowDeeperWarningDialog(ex.Message)` tracked in `DeeperEditorErrors`; covered by `DeeperTabPartBTests.OpenLibraryFolderReportsCreateFailureAndPanicClosesDialog` and `OpenLibraryFolderReportsShellLaunchFailureWithExceptionMessage`.

2. **Welcome-card initial visibility (`DeeperWelcomeCard`)** — **TAKEN (`#5867`)**
   - **PR**: `#5867` (`avalonia-port/cloud-r72-s12-shell-deeper-tab-1`, base `port/7.2`)
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Views/Tabs/DeeperTabView.xaml:580` (`Visibility="Collapsed"`); `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs:54-69` (`UpdateDeeperWelcomeCardVisibility` / `DismissDeeperWelcomeCard`).
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Tabs/DeeperTabView.axaml:431-432` binds `IsVisible="{Binding ShowWelcomeCard}"` where `CCP.Avalonia/Views/Tabs/DeeperTabView.axaml.cs:385` hardcodes `public bool ShowWelcomeCard => true;`, causing a dismissed welcome card to reappear on every new shell.
   - **PR diff evidence**: `CCP.Avalonia/Views/Tabs/DeeperTabView.axaml` sets `IsVisible="False"`, `CCP.Avalonia/Views/Tabs/DeeperTabView.axaml.cs` removes `ShowWelcomeCard`, and `Tests/CCP.Avalonia.Tests/DeeperHubTests.cs` adds `DismissedWelcomeRemainsHiddenOnNewShell`.

3. **Browser discovery webcam prompt (Yes/No buttons, per-URL dedupe, panic/navigation dismissal)** — **TAKEN (`#5867`)**
   - **PR**: `#5867` (`avalonia-port/cloud-r72-s12-shell-deeper-tab-1`, base `port/7.2`)
   - **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs:175-208, 218, 325-355` (`OnDeeperBrowserBound` -> `MaybePromptBrowserWebcamForEnhancement` uses `MessageBoxButton.YesNo`, dedupes per page URL via `_browserWebcamPromptShownForUrl`, cleared on `OnDeeperBrowserUnbound`).
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserDiscovery.cs:119-123` uses `MessageDialog.ConfirmAsync` (OK/Cancel), has no per-URL dedupe, and leaves the dialog open across panic/navigation.
   - **PR diff evidence**: `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserDiscovery.cs` + `SettingsTabView.BrowserEnhance.cs` add `MaybePromptBrowserWebcamAsync` (`btn_yes`/`btn_no`), `_browserWebcamPromptShownForUrl` dedupe (reset on new URL / panic / detach), and close `_browserWebcamPromptDialog` inside `CancelBrowserDiscovery()`; covered by two tests in `DeeperTabPartBTests.cs`.

4. **`ChkForceShowBambiCloud_Changed` site-radio navigation guard (`SyncSiteRadiosToActiveMod`)** — **TAKEN (`#3907`)**
   - **PR**: `#3907` (`avalonia-port/cloud-r72-row3-shell-browser`, base `avalonia-port/cloud-r72-row2-shell-browser`)
   - **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs:506-535` + `ConditioningControlPanel/MainWindow/MainWindow.Browser.cs:546-580` (`SyncSiteRadiosToActiveMod(navigateIfChanged: true)` guards navigation on browser initialization / live URL).
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserCard.cs:326-357` calls `ApplyBambiCloudVisibility` -> `SyncBrowserSite`, which invokes `BrowserSiteToggle_Click` without checking `BrowserWebHost.Source != null`.
   - **PR diff evidence**: `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserCard.cs` replaces `ApplyBambiCloudVisibility` with `SyncSiteRadiosToActiveMod(navigateIfChanged: true)` and guards navigation on `BrowserWebHost.Source != null && !CoreSettings.Current.OfflineMode`.

---

#### 4. `SKIPPED` Owner-Area Gaps

1. **Brain Drain overlay dispatch on browser enhancements (`OverlayKinds.BrainDrain`)** — **SKIPPED (owner area: Brain Drain)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Deeper/IActionDispatcher.cs:370-372` dispatches all overlay kinds (including Brain Drain) for both `BrowserAutoDiscovery` and `BrowserEnhancementBridge`.
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Platform/Deeper/BrowserEnhancementRuntime.cs:90-98` intentionally rejects Brain Drain overlays in `BrowserEnhancementDispatcher.Supports` (`// Brain drain kinds need a desktop blur this head does not have yet`) and shows `browser_enhance_unsupported`.
   - **Reason**: Brain Drain / Undertow is an owner-excluded area; do not create a FREE candidate.

---

#### 5. `FREE` Candidates

##### Candidate 1
- **Title**: Wire `SpeakActionDispatcher` on `ccp:` auto-discovered browser enhancements
- **WPF (`origin/main`)**: `ConditioningControlPanel/App.xaml.cs:2800, 2812`, `ConditioningControlPanel/Services/Deeper/EnhancementHostService.cs:180`, `ConditioningControlPanel/Services/Deeper/IActionDispatcher.cs:185, 374-376`, `ConditioningControlPanel/MainWindow/MainWindow.Browser.cs:117-125`, `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs:175-194` — `DeeperBrowserDiscovery` runs on `App.DeeperHost` with `RealActionDispatcher`, which dispatches `EffectTypes.Speak` cues on auto-discovered `ccp:` enhancements identically to library-matched browser enhancements.
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Platform/Deeper/BrowserEnhancementRuntime.cs:90-98` advertises `EffectTypes.Speak` as supported in `BrowserEnhancementDispatcher.Supports`, while `BrowserEnhancementDispatcher.DispatchAsync` (`:99-131`) has no `Speak` case. `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserEnhance.cs:125` wraps `BrowserEnhancementDispatcher` in `new SpeakActionDispatcher(BrowserSpeakSessionFactory ?? BrowserSpeakRuntime.CreateSession, new BrowserEnhancementDispatcher())`, but `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserDiscovery.cs:109` passes a bare `new BrowserEnhancementDispatcher()`, silently dropping all `Speak` effects on `ccp:` auto-discovered enhancements even though `Supports()` accepts them and `DeeperBrowserBadge` shows them as active.
- **Files to change**:
  - `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserDiscovery.cs`
  - `Tests/CCP.Avalonia.Tests/BrowserDiscoveryTests.cs`
- **Est. lines**: 55
- **Safety-adjacent**: `yes (panic — discovered SpeakActionDispatcher session must cancel and release cleanly when StopBrowserDiscoveryForPanic / StopBrowserDiscovery runs)`

##### Candidate 2
- **Title**: Recover from stale editor handles in `OpenDeeperEditor`, surface hidden-shell `OpenDeeperFile` / `OpenDeeperBundledDemo` dialogs with panic close, and scan the live library for the bundled demo
- **WPF (`origin/main`)**:
  - `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs:576-585`: `OpenDeeperEditor` wraps activating an existing `_deeperOpenEditors` handle in an inner `try/catch`; on failure it removes the stale key and falls through to construct a fresh `DeeperEditorWindow`.
  - `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs:705-722`: `OpenDeeperFile` (also invoked from `OpenDeeperEditorFromPlayer` at `:629-633` while the shell may be hidden/minimized) always shows `MessageBox.Show(this, ex.Message, "Deeper", OK, Warning)` on load errors.
  - `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs:97-118`: `OpenDeeperBundledDemo` scans `App.EnhancementLibrary.ScanLibrary()` (following a moved/custom library folder) and always shows the missing-demo dialog (`deeper_dialog_title` / `deeper_demo_missing_text`).
- **Avalonia (`agy/base`)**:
  - `CCP.Avalonia/Views/Windows/MainShellWindow.DeeperHub.cs:119-124`: `OpenDeeperEditor` activates `existing` without an inner `try/catch`; a stale window handle jumps to the outer catch (`:134-141`), leaves the stale entry pinned in `_deeperOpenEditors`, and shows an error dialog instead of opening a fresh editor.
  - `CCP.Avalonia/Views/Windows/MainShellWindow.DeeperHub.cs:98-102`: `OpenDeeperFile` gates its error dialog on `if (IsVisible)` (`:101`) and does not register it in `DeeperEditorErrors`, so load errors triggered from `EnhancementPlayerWindow` (`OpenDeeperEditorFromPlayer`, `MainShellWindow.DeeperImport.cs:77-80`) while the shell is hidden fail silently, and open load-error dialogs are not closed by `PanicSurfaces` (`PanicSurfaces.cs:43`).
  - `CCP.Avalonia/Views/Windows/MainShellWindow.DeeperHub.cs:226-236`: `OpenDeeperBundledDemo` scans hardcoded `DeeperLocalLibrary.Scan()` rather than `_deeperLibrary?.ScanLibrary()` (after `EnsureDeeperLibrary()`) and gates the missing-demo dialog on `if (IsVisible)`. *(Note: if PR `#5867` lands first, reuse its extracted `ShowDeeperWarningDialog` helper in `MainShellWindow.DeeperHub.cs`.)*
- **Files to change**:
  - `CCP.Avalonia/Views/Windows/MainShellWindow.DeeperHub.cs`
  - `Tests/CCP.Avalonia.Tests/DeeperHubTests.cs`
- **Est. lines**: 95
- **Safety-adjacent**: `yes (panic — registers OpenDeeperFile warning dialogs in DeeperEditorErrors so PanicSurfaces "deeper-editor-error" and StopEngine close them cleanly)`

##### Candidate 3
- **Title**: Stop the `"deeper"` nav-door pulse in `BtnDeeper_Click` and restore `internal` visibility
- **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs:39-52, 145` — `internal void BtnDeeper_Click` calls `ShowTab("deeper")`, marks `HasSeenDeeperTab = true`, calls `StopDeeperTabPulse()` (`StopNavDoorHeaderPulse("deeper")`), saves settings, and calls `UpdateDeeperWelcomeCardVisibility()`.
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/MainShellWindow.DeeperTab.cs:63-76` — `private void BtnDeeper_Click` sets `HasSeenDeeperTab = true` and saves, but omits `StopNavDoorHeaderPulse("deeper")` (contradicting its own doc comment on `:60`) and narrows visibility to `private`.
- **Files to change**:
  - `CCP.Avalonia/Views/Windows/MainShellWindow.DeeperTab.cs`
  - `Tests/CCP.Avalonia.Tests/TabTransitionsTests.cs`
- **Est. lines**: 30
- **Safety-adjacent**: `no`


---

## Row 09: `shell-marquee`

### Parity Scout Report: `shell-marquee`

- **Lane:** `agy3-scout4` (read-only scout)
- **Refs verified:** Avalonia `agy/base` (`ab1886865d`), WPF `origin/main` (`3e548931`)
- **Open PR snapshot:** 558 open PRs (`~/lane-cache/pr_helper.py`, 2026-11-29)
- **Counts:** `TAKEN`: 4 | `SKIPPED`: 0 | `FREE`: 2

---

#### 1. Ledger Summary

Single occurrence in `docs/avalonia-parity.html:117` (note: line 122 is separate row `shell-marquee-reads`, status `wired`).

- **id:** `shell-marquee`
- **status:** `stub`
- **WPF ref:** `ConditioningControlPanel/MainWindow/MainWindow.Marquee.cs`
- **Avalonia counterpart:** `CCP.Avalonia/Views/Windows/MainShellWindow.Marquee.cs`, `MainShellWindow.IntakeNudge.cs`, `MainShellWindow.ChromeFx.cs`, `CCP.Core/Services/Banner/IntakeNudgeRule.cs`
- **Ledger notes summary (cumulative restack history):**
  - Landed on `agy/base`: header 2–4 beat rotation (support, welcome-back, retirable One Account web beat, authored pool beat), 14px beats / 31px pill, `BannerSupportLink` & `BannerWebLink` (`SafeHyperlinkButton` with `FailurePurpose` copy-and-explain + Windows fallback openers), Motion Off instant swap, Full-motion drum roll (`BannerDrum`) + depth shade/lip/foot/glass, beat pop (260 ms BackEase Out, width-only when rolled), `BannerFlashRing` flash + glow BoxShadow flare (12 -> 22 -> 12) + 3.2 s glow breath (0.25–0.6, rest 0.35), 7 support-beat sparkles + 12 s repeat, 20 s banner sheen + forced sheen on support beat and announcements, Home-only header banner visibility (`HeaderBannerRule.Shows`), scrolling Home marquee strip + `BannerPoolService`, `/config/marquee` 3 s + 5 min poll, `/config/update-banner` 5 s poll (`UrgentUpdate` pill + URL-first click), `/config/announcement` 7 s poll + Inbox routing + dual dismiss, 14 s weekly intake pass nudge (shared slot, Emergency Exit + game + session + chaos + intake gates, hidden-panel owner fallback), startup modal ladder (`StartupLadder`: priority queue, launcher hold, game-host parking, age-gate/wizard/welcome-back/failed-update/What's New + `afterUpdate` EMI moment), and silent server-confirmed monthly season rollover bookkeeping (`SeasonRollover` + `ProfileAdopt.SeasonAdvanced` on season advance and accepted `level_reset`).
  - Ledger-cited remaining gaps:
    1. Baked text glow on the 4 header beats (`DropShadowEffect` on `TxtBannerPrimary`/`Secondary`/`Web`/`Pool`) — **TAKEN (#5984, re-cut of #5469)**.
    2. Tonight Board handoff on `/config/marquee` response — **TAKEN (#5268)**.
    3. `StartupPresenter` quiet-change watch (`QuietChanged`) — verified **no-op / zero subscribers in WPF `origin/main`** (see §6).
    4. Explicit profile sync reset latch (`ProfileSyncService.cs:2255` -> `:2477` on `origin/main`) — already landed on `agy/base` (`ProfileAdopt.cs:215-217`, restack b223 `#4669`), **except** the rolling-backup restore reconcile path (`ProfileSyncService.cs:1420-1421` vs `RecoveredProfileReconcile.cs:29`) which is **FREE (#1 below)**.
  - Newer WPF `origin/main` (7.4+) addition in `MainWindow.Marquee.cs`:
    5. Paper promo card parsing & routing in `CheckServerAnnouncement` (`PromoCardRules.TryRead`, `TryShowPromoCard`) — **TAKEN (#5956, stack #5788/#5940/#5941)**.

---

#### 2. Runtime Hooks Checked

| Hook / Surface | WPF (`origin/main`) | Avalonia (`agy/base`) | Result |
|---|---|---|---|
| **App startup seeding** | `App.xaml.cs:479,2026` (`StartupLadder` init), `:3052,3696,3711` (launcher hold/release), `:3530,4422,4856,4912` (modal ladder callers), `:4511-4528` (welcome-back season line) | `CCP.Avalonia/App.axaml.cs:1300-1301` (`IntakeNudgeArmed = true`, `AnnouncementClient` seeded outside sandbox), `CCP.Avalonia/Platform/StartupLadder.cs:29-32`, `WelcomeBackOffer.cs:97,103`, `AppUpdater.cs:165` | Wired |
| **Window ctor / `Loaded` / `Opened`** | `MainWindow.xaml.cs:550` (`InitializeBannerRotation`), `:643-644` (`ShowWhatsNewIfNeeded`, `TryPresentSeasonRecap`), `:4031` (`InitializeMarqueeBanner` -> 3s marquee, 5s update banner, 7s announcement, 14s intake nudge, 5m refresh) | `MainShellWindow.axaml.cs:126,134,156-158` (`HookFirstRun` -> `UpdateSeasonBookkeeping`/`ArmUpgradeIntro`, `InitializeChromeFx`, `InitializeIntakePassNudge`, `InitializeServerAnnouncement`, `InitializeServerBanners`), `MainShellWindow.Marquee.cs:90-116` (`OnLoaded` -> `InitializeBannerRotation`, `UpdateQuickLoginUI`, `LanguageChanged` -> `RelocaliseBannerSlot`) | Wired (except undisposed 3s/5s `RunOnce` timers in `ServerBanners.cs:32-33`, see FREE #2) |
| **Window `Closed` / `Closing` teardown** | `MainWindow.WindowChrome.cs:195-198` stops `_bannerRotationTimer`, `_bannerPoolTimer`, `_marqueeRefreshTimer`, `ShutdownMarqueeReads()` | `MainShellWindow.Marquee.cs:110,129` (unsub `LanguageChanged`, stop rotation timer), `BannerPool.cs:23`, `BannerDrum.cs:20-24`, `ChromeFx.cs:62-69` (`StopBannerFx`), `Announcement.cs:36-41`, `IntakeNudge.cs:32`, `ServerBanners.cs:37` (5m timer only — **3s/5s `RunOnce` not disposed**, see FREE #2) | Partial (FREE #2) |
| **Tab navigation & chrome ambient hooks** | `MainWindow.TabNavigation.cs:830` (`ApplyHeaderBannerForTab`), `:956` & `MainWindow.PlayTab.cs:89` & `FeatureIntroPopup.xaml.cs:729` (`RetireWebBannerBeat`), `MainWindow.ChromeFx.cs:176` (`ApplyBannerFxLoops`), `MainWindow.HudDepth.cs:56` (`PaintBannerDepth`), `MainWindow.UiUpdates.cs:2585` (`StartMarqueeAnimation` on `MotionFx.AmbientChanged`) | `MainShellWindow.TabNavigation.cs:219` (`ApplyHeaderBannerForTab`), `:403` & `FeatureIntroPopup.axaml.cs:767` (`RetireWebBannerBeat`), `MainShellWindow.ChromeFx.cs:52-61,86,91-92` (`ApplyBannerFxLoops` on activate/deactivate/open/state/motion/mod), `MainShellWindow.SectionChrome.cs:173` (`PaintBannerDepth`), `SettingsTabView.Marquee.cs:35-49` (language/motion/size/detach hooks) | Wired |
| **Login / provider / offline welcome refresh** | `MainWindow.Login.cs:57,123,388`, `AccountShell.cs:128,145,198,217`, `Patreon.cs:588,613,658,683`, `SubscribeStar.cs:109`, `Browser.cs:1519`, `DisplayNameAsk.cs:99`, `UiUpdates.cs:2814` | `MainShellWindow.Login.cs:58` (`UpdateQuickLoginUI` calls `UpdateBannerWelcomeMessage`, invoked from login/logout/profile-load/provider-link/provider-logout in `AccountSettingsSection.axaml.cs:316,414`), `OfflineMode.cs:105`, `DisplayNameAsk.cs:104` | Wired |
| **Code-set styles / `Tag` triggers** | `MainWindow.Marquee.cs:851-857` (`BtnUpdateAvailable.Tag = "UrgentUpdate"`, `MainWindow.xaml:1384-1391` red style), `MainWindow.BannerFx.cs:379-478` (flash ring, glow blur, sparkle sprites, drum transforms) | `MainShellWindow.ServerBanners.cs:86-94` + `MainShellWindow.axaml:1293-1300` (`Tag=UrgentUpdate` red style), `MainShellWindow.BannerFx.cs:145-149,277-297` (`BoxShadow` glow + sparkle sprites), `MainShellWindow.BannerDrum.cs:70-89` (`PaintBannerDepth`) | Wired |
| **Panic / Lockdown hooks** | `MainWindow.xaml.cs:2017` stop-all pass; `MainWindow.Marquee.cs:1047-1054` (session/game/intake/`ChaosWebViewHost` gates on intake nudge) | `PanicSurfaces.cs:56` (`upgrade-intro` -> `MainShellWindow.StopUpgradeIntroForPanic`: cancels modal, deferred passive queue, `ModalPending`, closes dialog), `MainShellWindow.IntakeNudge.cs:49-52` (session/chaos/game/intake/`EmergencyExitWindow` gates). Queued `OnUpgradeShellOpened` panic guard: **TAKEN (#5973)**. | Wired (+ `#5973`) |
| **Profile sync season-rollover hooks** | `ProfileSyncService.cs:1230` (read-before-write), `:1307` (V1 sync), `:2385` (V2 sync season advance), `:2477-2483` (`level_reset`), `:1420-1421` (rolling-backup restore reconcile) -> `NudgeSeasonRecap()` -> `TryPresentSeasonRecap()` | `ProfileAdopt.cs:199,217,267` -> `SeasonAdvanced` -> `MainShellWindow.FirstRun.cs:48,89-115` (`UpdateSeasonBookkeeping`). **Missing** in `RecoveredProfileReconcile.cs:29` / `SyncPush.cs:349-356` (FREE #1). | Partial (FREE #1) |

---

#### 3. `TAKEN` Gaps

1. **Painted banner beat text glow (`TxtBannerPrimary` / `Secondary` / `Web` / `Pool`)** — **TAKEN (`#5984`, branch `avalonia-port/agy-r3-5469-banner-beat-glow`, re-cut of `#5469`)**
   - **WPF (`origin/main`):** `ConditioningControlPanel/MainWindow/MainWindow.xaml:1137-1139, 1153-1155, 1169-1171, 1190-1192` — all four banner beats carry `<DropShadowEffect Color="{DynamicResource PinkColor}" BlurRadius="8" ShadowDepth="0" Opacity="0.6"/>`.
   - **Avalonia (`agy/base`):** `CCP.Avalonia/Views/Windows/MainShellWindow.axaml:970-1046` — plain `<TextBlock>` elements with no text glow.
   - **Diff evidence (`#5984`):** Adds `CCP.Avalonia/Controls/GlowTextBlock.cs` (+219 lines, Skia baked drop-shadow that rides the drum roll & pop transforms without `Visual.Effect`), switches all four beats in `CCP.Avalonia/Views/Windows/MainShellWindow.axaml` to `<fx:GlowTextBlock GlowColor="{DynamicResource PinkColor}" GlowRadius="8" GlowOpacity="0.6">`, and adds `Tests/CCP.Avalonia.Tests/BannerGlowTests.cs` (+188 lines).

2. **Tonight Board handoff from `/config/marquee` poll** — **TAKEN (`#5268`, branch `avalonia-port/cloud-r72-row8-shell-dashboard-billboard--billboard-board-card`)**
   - **WPF (`origin/main`):** `ConditioningControlPanel/MainWindow/MainWindow.Marquee.cs:773` calls `Services.Billboard.Board.BoardService.Shared.OnMarquee(json)` on every `/config/marquee` poll; provider in `ConditioningControlPanel/Services/Billboard/Board/BoardProvider.cs:14`.
   - **Avalonia (`agy/base`):** `CCP.Avalonia/Views/Windows/MainShellWindow.ServerBanners.cs:63` calls `await make().GetMarqueeMessageAsync()`, discarding the rest of the JSON payload.
   - **Diff evidence (`#5268`):** Adds `CCP.Avalonia/Services/Billboard/BoardService.cs` and `BoardProvider.cs`, updates `CCP.Core/Services/Account/V2AuthService.cs:963` (`GetMarqueeMessageAsync(Action<string>? onBody = null)`), wires `MainShellWindow.ServerBanners.cs:63` to pass `BoardService.Shared.OnMarquee`, registers `BoardProvider` in `MainShellWindow.DashboardBillboard.cs:100`, and adds `Tests/CCP.Avalonia.Tests/BillboardBoardProviderTests.cs`.

3. **Server announcement paper promo card parsing & routing (`PromoCardRules` / `TryShowPromoCard`)** — **TAKEN (`#5956`, branch `avalonia-port/s20-promo-card-route`, stacked on `#5788` -> `#5940` -> `#5941`)**
   - **WPF (`origin/main`):** `ConditioningControlPanel/MainWindow/MainWindow.Marquee.cs:889-891, 944-946, 964-965, 988-1000` reads `promo` and `expires_at` from `/config/announcement`, parses via `PromoCardRules.TryRead(...)`, and routes live promos to `TryShowPromoCard` -> `PromoCardWindow.ShowFor(...)` with fallback to `AnnouncementPopup`.
   - **Avalonia (`agy/base`):** `CCP.Core/Services/Account/V2AuthService.cs:903` does not parse `promo`/`expires_at`; `CCP.Avalonia/Views/Windows/MainShellWindow.Announcement.cs:68` always opens `AnnouncementPopup`.
   - **Diff evidence (`#5956`):** Adds `Promo` and `ExpiresAt` to `V2AuthService.ServerAnnouncement` (`CCP.Core/Services/Account/V2AuthService.cs`), calls `PromoCardRules.TryRead` and adds `TryShowPromoCard` in `CCP.Avalonia/Views/Windows/MainShellWindow.Announcement.cs`, and extends `Tests/CCP.Avalonia.Tests/ServerAnnouncementInboxTests.cs` (+60 lines).

4. **Panic cancellation of posted `OnUpgradeShellOpened` -> `ShowWhatsNewIfNeeded()`** — **TAKEN (`#5973`, branch `avalonia-port/agy-win-feature-intro`)**
   - **WPF (`origin/main`):** `ConditioningControlPanel/MainWindow/MainWindow.Marquee.cs:299-389` (Avalonia stricter panic contract on startup upgrade modal).
   - **Avalonia (`agy/base`):** `CCP.Avalonia/Views/Windows/MainShellWindow.UpgradeIntro.cs:30-35` posts `ShowWhatsNewIfNeeded()` without checking `StartupLadder.PresentationGeneration`, so a panic before the posted delegate runs could still fire `afterUpdate` / queue notes.
   - **Diff evidence (`#5973`):** Captures `Platform.StartupLadder.PresentationGeneration` in `MainShellWindow.UpgradeIntro.cs:30-35` before posting and skips `ShowWhatsNewIfNeeded()` if panic bumped the generation; adds regression coverage in `Tests/CCP.Avalonia.Tests/FeatureIntroUpgradeTests.cs`.

---

#### 4. `SKIPPED` Owner-Area Gaps

None. (`shell-marquee` does not intersect Super, Brain Drain / Undertow, installer/signing/release path, presets door, or pink comfort.)

---

#### 5. `FREE` Candidates

##### Candidate 1
- **Title:** Raise `ProfileAdopt.SeasonAdvanced` after rolling-backup restore season rollover
- **WPF (`origin/main`):** `ConditioningControlPanel/Services/Settings/ProfileSyncService.cs:1420-1421` sets `settings.SeasonResetPending = true` and calls `NudgeSeasonRecap()` (`ProfileSyncService.cs:1076-1091`), which dispatches `MainWindow.TryPresentSeasonRecap()` (`ConditioningControlPanel/MainWindow/MainWindow.Marquee.cs:274-297`) so silent monthly bookkeeping rolls the bucket and clears `SeasonResetPending` during the current session.
- **Avalonia (`agy/base`):** `CCP.Core/Services/Account/RecoveredProfileReconcile.cs:15-31` sets `settings.CurrentSeason = user.CurrentSeason` and `settings.SeasonResetPending = true` on a backup-restore rollover, and `CCP.Core/Services/Account/SyncPush.cs:349-356` saves and clears the restored-from-backup marker, but neither raises `ProfileAdopt.SeasonAdvanced` (unlike the other three rollover paths at `CCP.Core/Services/Account/ProfileAdopt.cs:199, 217, 267`). Consequently, `MainShellWindow.OnSeasonAdvanced` -> `UpdateSeasonBookkeeping()` (`CCP.Avalonia/Views/Windows/MainShellWindow.FirstRun.cs:48, 89-115`) never runs during that session.
- **Files to change:**
  - `CCP.Core/Services/Account/ProfileAdopt.cs` (add `internal static void RaiseSeasonAdvanced(AppSettings settings) => SeasonAdvanced?.Invoke(settings);`)
  - `CCP.Core/Services/Account/RecoveredProfileReconcile.cs` (return `bool seasonRolled` from `Apply`)
  - `CCP.Core/Services/Account/SyncPush.cs` (after `TrySaveImmediate` succeeds at `:355`, if `seasonRolled`, call `ProfileAdopt.RaiseSeasonAdvanced(s)` — avoiding premature bookkeeping if save fails)
  - `Tests/CCP.Core.Tests/RecoveredProfileReconcileTests.cs` (TDD test asserting `ProfileAdopt.SeasonAdvanced` fires once on backup-restore rollover after save succeeds, and does not fire on non-rollover or failed save)
- **Est. lines:** 45
- **Safety-adjacent:** no

##### Candidate 2
- **Title:** Dispose 3 s / 5 s server-banner startup timers and guard closed shell on `MainShellWindow.ServerBanners`
- **WPF (`origin/main`):** `ConditioningControlPanel/MainWindow/MainWindow.Marquee.cs:702-719` guards the 3 s marquee poll and 5 s update-banner poll against dispatcher shutdown (`HasShutdownStarted`), and `ConditioningControlPanel/MainWindow/MainWindow.WindowChrome.cs:197` stops `_marqueeRefreshTimer` on close.
- **Avalonia (`agy/base`):** `CCP.Avalonia/Views/Windows/MainShellWindow.ServerBanners.cs:28-38` calls `DispatcherTimer.RunOnce(...)` at 3 s and 5 s without retaining/disposing the returned `IDisposable` handles on `Closed`, and `RefreshMarqueeFromServerAsync` (`:59-68`) / `CheckServerUpdateBannerAsync` (`:74-82`) have no `_serverBannersClosed` check before invoking UI updates (`StartMarqueeAnimation` / `ApplyServerUpdateBanner`), unlike sibling partials `MainShellWindow.IntakeNudge.cs:32,37` and `MainShellWindow.Announcement.cs:36-41`. Closing the shell within 5 s or mid-request still fires network fetches and UI mutations on a closed window. (Does not conflict with `#5268`, which only touches `:63`.)
- **Files to change:**
  - `CCP.Avalonia/Views/Windows/MainShellWindow.ServerBanners.cs` (store both `IDisposable` timer handles, dispose them and set `_serverBannersClosed = true` on `Closed`, bail before HTTP & before `InvokeAsync` when closed)
  - `Tests/CCP.Avalonia.Tests/ServerBannersCloseTests.cs` (or extend an existing banner test file; TDD test verifying closed shell cancels pending startup fetches and skips post-close UI updates)
- **Est. lines:** 55
- **Safety-adjacent:** yes (close lifecycle — prevents post-close timers/callbacks firing on a closed shell window)

---

#### 6. Verified Non-Gaps / Retired or Dead WPF Code (Not Scoped as FREE)

- **`ShowOgWelcomePopup` (`ConditioningControlPanel/MainWindow/MainWindow.Marquee.cs:162-260`):** Zero callers anywhere in WPF `origin/main` (`ShouldShowOgWelcome` is assigned in `LoginDialog.xaml.cs:223` and `AccountService.cs:402` but never read anywhere in WPF).
- **`UpdateMarqueeMessage(string)` (`ConditioningControlPanel/MainWindow/MainWindow.Marquee.cs:1269-1292`):** Zero callers anywhere in WPF `origin/main`.
- **`StartupPresenter.QuietChanged` & `EnsureQuietWatch` (`ConditioningControlPanel/Services/Startup/StartupPresenter.cs:189, 621-665`) and `StartupPresenter.Drained` (`:155, 520`):** Zero subscribers anywhere in WPF `origin/main`; `EnsureQuietWatch` only updates `_lastQuiet`, logs, and invokes `QuietChanged`.
- **`StartupPresenter.IsLadderIdle` (`StartupPresenter.cs:152`):** Used in WPF only by `QueueEmiKnock` (`MainWindow.xaml.cs:4416`), which is explicitly dropped on Avalonia (`MainShellWindow.FirstRun.cs:23`).
- **`QuietInputs.CounterSheetUp` (`StartupPresenter.cs:370, 390-393`):** In Avalonia, Prize Counter runs as a `GameWindow` (`GameWindow.PrizeCounter.cs:60`) which is already counted by `GameWindow.IsAnyStartupGameOpen()` (`GameWindow.cs:657`) -> `StartupLadder.World().GameHostUp` (`StartupLadder.cs:172`).
- **`SeasonRecapService.SampleRank` (`SeasonRecapService.cs:194-204`):** Zero callers anywhere in WPF `origin/main`. All live season counter hooks (`SeasonConditioningMinutes`, `SeasonSessionsStarted`, `SeasonActiveDays`, `SeasonPeakStreak`, `SeasonPeakLevel`, `SeasonPointsSpent`, and all 9 `SeasonFeatureKeys.Catalog` effects + non-catalog `FeatureDayLog` events including `BlinkTrainer` and `Race3d`) are wired on `agy/base`.
- **Ledger status note:** Once `#5984`, `#5268`, `#5956`, and the two small FREE items above land, `shell-marquee` has no remaining WPF parity gaps and will be ready to move from `stub` to `wired` (read-only scout; ledger not edited).


---

## Row 10: `shell-quests-tab`

> **Verifier corrections applied (Wave 3 `_verify_wave3.md`):** Original **FREE-3** (`ReportCommandIssued` -> `TrackRemoteCommandIssued`, wrong WPF line citation `:55-68` -> actual `:35-47`, 0 callers in WPF, `QuestCategory.RemoteIssue` excluded from rolling at `QuestService.cs:988-991`) and **FREE-4** (`RefreshPunchCard` 8-hole painter behind `public static readonly bool UiEnabled = false;` in both WPF `:60` and Avalonia `:61`) were **DROPPED as dormant/unreachable YAGNI** and demoted to deferred notes. Only FREE-1 and FREE-2 remain in the verified master table below.

### Parity Scout Report: `shell-quests-tab`

- **Lane**: `agy3-scout4` (read-only)
- **Date**: 2026-11-29
- **Avalonia target (`agy/base`)**: `ab1886865dc0654fd70e156242bf79562fd8ac83`
- **WPF spec (`origin/main`)**: `3e548931e9b4a8315efaa509e1ff16026adb3c36`

---

#### 1. Ledger Summary

Single occurrence in `docs/avalonia-parity.html` (line 159; extracted in `~/lane-cache/ledger_rows.json`):

- **Row ID**: `shell-quests-tab`
- **Status**: `stub`
- **WPF Ref**: `ConditioningControlPanel/MainWindow/MainWindow.QuestsTab.cs:41`; `ConditioningControlPanel/Services/Progression/SkillTreeService.cs:461`; `ConditioningControlPanel/Services/Progression/AchievementService.cs:750`
- **Avalonia Ref**: `CCP.Avalonia/Views/Tabs/QuestsTabView.Quests.cs:111`; `CCP.Avalonia/App.Quests.cs:11`; `CCP.Core/Models/SkillTreeRules.cs:53`
- **Notes summary**:
  - **Landed on `agy/base`**: 3-seat daily board + weekly card + retired-definition fallback, season title, combined desktop+mobile stats, quest streak & month calendar, daily/weekly rerolls with budget & free-tier Basic toast / patron dialog + companion bark feedback, scaled XP display (`StreakPaidOn` + `XpCurve` + `SkillTreeRules`), cached remote/mod/mode art + live mode/catalog/language repaint, manual streak-fix confirm/server-spend/401-recovery/balance-watch/cancel/pulse, quest card destination navigation (`QuestDestinations` + armed press + hover suppression), perfect-week milestone XP + panic-safe popups, completed-session credit, received remote-command credit, Brain Drain Combined quest credit, keyboard/demo/OCR keyword quest credit, DTRH/Race/Chaos/Overlay bubble credit, login streak startup banking + gap shield/insurance + cloud deferral/timeout + midnight rollover timer + Emi desk streak moments (`streakKept`/`streakBroken`) + season peak tracking, cloud quest merge & outbound stats (`SyncStats` + `SyncPush`), weekly shield reset (`SkillTreeEngineStart`), and intake punch-card accrual (`App.Intake.cs`, `IntakeHostWindow.cs`).
  - **Historical "Part B" items already superseded on `agy/base` (verified in code)**:
    - Cloud quest merge & outbound quest/streak stats: `CCP.Core/Services/Account/SyncStats.cs:20-186`, `SyncPush.cs:119-124, 564-576`, `AccountSeed.cs:296-300` (and mobile totals at `SyncPush.cs:226-235, 483`).
    - Emi desk login-streak moments: `CCP.Avalonia/Platform/LoginStreakHead.cs:22-30, 88, 100, 109, 113`.
    - Season active days & peak streak: `CCP.Avalonia/App.axaml.cs:244-249, 1531-1539`.
    - Weekly streak shield reset: `CCP.Core/Services/Progression/SkillTreeEngineStart.cs:12-15` (called at `PinkRushHost.cs:39`).
    - Intake punch-card accrual: `CCP.Avalonia/App.axaml.cs:1490`, `App.Intake.cs:17-20`, `IntakeHostWindow.cs:214`.
    - OCR keyword quest credit: `CCP.Avalonia/Platform/KeywordTriggerHead.cs:429-476, 532, 553-557` routes both keyboard and OCR fires through `DispatchAsync` -> `QuestCredit()`.
  - **Remaining live/recent gaps**: daily/weekly quest hover cue (`GoHint`, `WeeklyHoverRim`, `WeeklyGoHint`, `QuestSfx.Open()`), video quest copy (`QuestVideoCopy`), daily login bonus popup, sync-reply login streak reconciliation, Windows mic quest probe, OCR new-highlight gating, giving-side remote command reporting hook, and `RefreshPunchCard` painter (hidden while `IntakePunchCardService.UiEnabled == false`).

---

#### 2. Runtime Hooks Checked

- **`App.xaml.cs` (`origin/main`) vs `App.axaml.cs` / `App.Quests.cs` / `App.RemoteQuests.cs` (`agy/base`)**:
  - `QuestDefinitions` + `Quests` construction, `QuestDefinitionsUpdated` -> `CheckAndGenerateQuests`: WPF `App.xaml.cs:2269-2275` vs Avalonia `App.axaml.cs:460-464` (matched).
  - `IntakePunchCard` construction & disposal: WPF `App.xaml.cs:2286, 6107` vs Avalonia `App.axaml.cs:1490, 2158` (matched).
  - `AwardDeferredStreakBonus` after SkillTree/XP listener ready: WPF `App.xaml.cs:2346` vs Avalonia `App.axaml.cs:466, 472-476` + `LoginStreakHead.cs:241-257` (XP paid; popup missing -> **TAKEN #5694**).
  - `RemoteControl.CommandReceived` -> `TrackRemoteCommand`: WPF `App.xaml.cs:2638` vs Avalonia `App.RemoteQuests.cs:12-17` (matched).
  - `RemoteControl.CommandIssued` -> `TrackRemoteCommandIssued`: WPF `App.xaml.cs:2643` vs Avalonia **missing** (-> **FREE-3**).
  - `Lockdown.LockdownDeactivated` -> `TrackLockdownCompleted`: WPF `App.xaml.cs:2857` vs Avalonia `App.axaml.cs:1178` (matched).
  - `Achievements.CheckDailyMaintenance` (popups suppressed) & `Quests.TrackStreak`: WPF `App.xaml.cs:2979-2998` vs Avalonia `LoginStreakHead.cs:52-55` & `App.axaml.cs:467, 480-484` (matched).
  - `CoreQuests.CameraProbe` & `MicrophoneProbe`: WPF `App.xaml.cs:527` vs Avalonia `App.axaml.cs:454-458` (Windows mic probe missing -> **TAKEN #5853**).
  - `PlayCompletionEffectsProvider` chime + haptic + perk opt-out: Avalonia `App.axaml.cs:449, 489-495` (matched).
- **`MainWindow` / `QuestsTabView` lifecycle, tab-switch, styles, and panic hooks**:
  - `QuestCompleted`, `QuestProgressChanged`, `QuestsRefreshed` subscriptions & cleanup: WPF `MainWindow.xaml.cs:475-479`, `MainWindow.WindowChrome.cs:255-258` vs Avalonia `QuestsTabView.Quests.cs:99-127` (attached/detached; `MainShellWindow.QuestStamps.cs:197` separately refreshes header stamps).
  - `AppSettings.PropertyChanged` (`StreakFixCharges`, `IsSissyMode`) + `QuestDefinitionsUpdated` + `ModChanged` + `LanguageChanged`: WPF `MainWindow.xaml.cs:494`, `MainWindow.QuestsTab.cs:1036-1046` vs Avalonia `QuestsTabView.StreakFix.cs:53-80` + `QuestsTabView.Quests.cs:103-105`.
  - Tab-switch / `IsVisible` repaint & ambient loop gating: WPF `MainWindow.TabNavigation.cs` + `QuestsTabView.xaml.cs:23, 110-114` vs Avalonia `QuestsTabView.Quests.cs:132-138` + `QuestsTabView.Fx.cs:52-71`.
  - Code-set styles / depth / section hue wash: WPF `QuestsTabView.xaml.cs:165-289` vs Avalonia `QuestsTabView.Depth.cs:17-127` wired at `MainShellWindow.SectionChrome.cs:176` (matched).
  - Header `StreakFirePill` / `TxtStreakShieldIcon`: WPF `MainWindow.UiUpdates.cs:615-637` vs Avalonia `MainShellWindow.UiUpdates.cs:264-269` + `MainShellWindow.axaml:902-922` (tooltip already static on visible shield icon; icon hides at 0 shields).
  - Panic hooks: `PanicSurfaces.cs:101` stops perfect-week bonus popups (`App.StopPerfectWeekBonus()` at `App.Quests.cs:65-70`), `PanicSurfaces.cs:47-48` dismisses quest stamp hover popups & celebration voice. (WPF `MainWindow.Quests.cs:36-66` does not force-close `QuestCompletePopup` on panic; Avalonia matches.)
- **All 18 `QuestService.Track*` sources verified 1-to-1**:
  - Flash (`FlashOverlay.cs:508`), Spiral (`SpiralOverlay.cs:526`), PinkFilter (`PinkFilterOverlay.cs:151`), BrainDrain (`App.BrainDrainQuests.cs:14`), Bubble/Bubbles (`BubbleOverlay.cs:1052,1074`, `ChaosRunHost.cs:655`, `GameWindow.Race.cs:290`, `GameWindow.Dtrh.cs:421`), Video (`App.axaml.cs:1571`), Session (`App.Quests.cs:44`), LockCard (`LockCardWindow.axaml.cs:590`), BubbleCount (`App.axaml.cs:1566`), Mantra (`App.axaml.cs:1568`), Autonomy (`MainShellWindow.Autonomy.cs:66`), Lockdown (`App.axaml.cs:1178`), RemoteCommand (`App.RemoteQuests.cs:15`), KeywordTrigger (`KeywordTriggerHead.cs:532,557`), BlinkTrainer (`BlinkTrainerSession.cs:213`), XP (`App.axaml.cs:470`), Streak (`App.axaml.cs:483`).
  - Only `TrackRemoteCommandIssued` (`CCP.Core/Services/Progression/QuestService.cs:1557`) has no Avalonia hook (-> **FREE-3**).

---

#### 3. `TAKEN` Gaps (6)

1. **Daily quest card hover "go" hint disc (`GoHint`) — TAKEN (#5902)**
   - **PR / Branch**: `#5902` (`avalonia-port/cloud-r72-s19-quest-hover`, base `sync/73-linux`)
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Views/Controls/DailyQuestCard.xaml:105-112`, `Views/Controls/DailyQuestCard.xaml.cs:275, 299`, `Views/Controls/QuestGoHint.cs:18-73`
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Controls/DailyQuestCard.axaml` (no `GoHint`), `CCP.Avalonia/Views/Controls/DailyQuestCard.axaml.cs:290-337` (lift & glow only)
   - **Diff evidence**: Adds `x:Name="GoHint"` border in `DailyQuestCard.axaml`, `SetHint(bool on, bool snap)` + `_hint` tween + `SetNavigable` reset in `DailyQuestCard.axaml.cs`, and assertions in `Tests/CCP.Avalonia.Tests/DailyQuestCardMotionTests.cs`. Diff explicitly notes: *"Daily card go hint ported; weekly hover and click sound remain to port."*

2. **Video quest copy & tooltip + weekly localized name/description (`QuestVideoCopy`, ccp-bugs #1705) — TAKEN (#5802)**
   - **PR / Branch**: `#5802` (`avalonia-port/cloud-r72-s20-quest-video-copy`, base `sync/73-linux`)
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Models/QuestVideoCopy.cs:11-39`, `MainWindow/MainWindow.QuestsTab.cs:186, 196, 324-329, 402`, `Views/Controls/DailyQuestCard.xaml.cs:22, 138, 207`
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Tabs/QuestsTabView.Quests.cs:204-205, 270-271` (no `QuestVideoCopy`, no `DescriptionTooltip`, weekly uses unlocalized `weeklyDef.Name`/`Description`)
   - **Diff evidence**: Renames `ConditioningControlPanel/Models/QuestVideoCopy.cs` -> `CCP.Core/Models/QuestVideoCopy.cs`, adds `DescriptionTooltip` + `ToolTip.SetTip` in `DailyQuestCard.axaml.cs`, wires `QuestVideoCopy.Describe`/`Tooltip` + `Localized(...)` for daily & weekly in `QuestsTabView.Quests.cs`, and adds `QuestVideoTooltipTests.cs` + `QuestVideoCopyPortTests.cs`.

3. **Daily login streak bonus popup (`ShowDailyStreakNotification`) — TAKEN (#5694)**
   - **PR / Branch**: `#5694` (`avalonia-port/cloud-r72-s10-shell-quests-tab-1`, base `port/7.2`)
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Progression/SkillTreeService.cs:544, 551-582`
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Platform/LoginStreakHead.cs:247-257` pays XP in `PayPendingBonus` without showing a popup
   - **Diff evidence**: Adds `App.QueueDailyStreakBonus(int xp, int streak)` in `CCP.Avalonia/App.Quests.cs` (using `AchievementPopup` with `skills/milestone_rewards.png`, `skill_daily_streak_bonus_header`, `DispatcherPriority.ApplicationIdle`, and panic cleanup via `_perfectWeekPopups`/`_perfectWeekGeneration`), calls it from `LoginStreakHead.PayPendingBonus`, and adds `Tests/CCP.Avalonia.Tests/LoginStreakBonusPopupTests.cs`.

4. **Reconcile login streak on `/v2/user/sync` replies (`ApplyLoginStreak`) — TAKEN (#5144)**
   - **PR / Branch**: `#5144` (`avalonia-port/cloud-r72-row8-shell-login--sync-stats-roundtrip`, base `port/7.2`)
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Settings/ProfileSyncService.cs:2035-2057`
   - **Avalonia (`agy/base`)**: `CCP.Core/Services/Account/SyncPush.cs:538-551` and `CCP.Avalonia/Platform/AccountSeed.cs:295-301` do not forward sync-reply stats to `LoginStreakHead.ProfileLoaded`
   - **Diff evidence**: Adds `SyncPush.ApplyLoginStreak`, wires `AccountSeed.NewSync` -> `LoginStreakHead.ProfileLoaded(CoreSettings.Current.UnifiedId!, stats)`, invokes it from `SyncPush.ApplyQuestResets`, and adds `Tests/CCP.Avalonia.Tests/SyncRecoveryStreakTests.cs`.

5. **Windows microphone hardware probe for `QuestHardwareGate` — TAKEN (#5853)**
   - **PR / Branch**: `#5853` (`avalonia-port/win-mic-path`, base `port/7.2`)
   - **WPF (`origin/main`)**: `ConditioningControlPanel/App.xaml.cs:527` (Windows `waveIn` count)
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/App.axaml.cs:457-458` always runs Linux `pactl` probe
   - **Diff evidence**: Updates `CoreQuests.MicrophoneProbe` in `CCP.Avalonia/App.axaml.cs` to `PulseMicSource.QuestMicrophoneProbe(OperatingSystem.IsWindows(), WinMmMicSource.StrictDeviceCount)` and adds `PulseMicSourceTests.cs` coverage.

6. **OCR keyword trigger new-highlight gate (feeds `QuestCredit`) — TAKEN (#5805)**
   - **PR / Branch**: `#5805` (`avalonia-port/cloud-r72-s20-keyword-ocr-sound`, base `sync/73-linux`)
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/KeywordTriggerService.cs:954-959, 1105-1122`
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Platform/KeywordTriggerHead.cs:429-476` fires all matched OCR triggers (each calling `QuestCredit()`) even when only a subset own newly confirmed highlights
   - **Diff evidence**: Filters `fired` to triggers owning a newly confirmed highlight key in `KeywordTriggerHead.CheckOcrWords` and adds `OcrFiresOnlyTriggersWithNewHighlights` in `Tests/CCP.Avalonia.Tests/KeywordAudioRuntimeTests.cs`.

---

#### 4. `SKIPPED` Owner-Area Gaps (0 open gaps; 1 area noted)

- **Brain Drain / Undertow**: Brain Drain Combined quest minute credit is already ported on `agy/base` (`CCP.Avalonia/App.BrainDrainQuests.cs:14-72`). Any further Brain Drain changes are **SKIPPED (owner area: Brain Drain / Undertow)**.

---

#### 5. `FREE` Candidates (4)

##### FREE-1
- **Title**: Port weekly quest card hover cue (`WeeklyGoHint`, `WeeklyHoverRim`, and hover lift)
- **WPF (`origin/main`)**: `ConditioningControlPanel/Views/Tabs/QuestsTabView.xaml:380-387` (`WeeklyGoHint` 40×40 non-hit-testable gold arrow disc centered over art) and `:454-456` (`WeeklyHoverRim` inner `#99FFD700` 1.5px border overlay); `ConditioningControlPanel/Views/Tabs/QuestsTabView.xaml.cs:37-38, 64-108` (`SetWeeklyNavigable` + `SetWeeklyHover`: 1.02 hover lift, `WeeklyGoHint` fade/slide `-4 -> 0 -> +4` over `GentleVisuals.RiseMs(140/120)`, `WeeklyHoverRim` opacity fade over the same clock, Motion Off snaps, clears hover when non-navigable and re-applies if pointer is already over card when navigable becomes true); `ConditioningControlPanel/MainWindow/MainWindow.QuestsTab.cs:322`; `ConditioningControlPanel/Views/Controls/QuestGoHint.cs:18-73`.
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Tabs/QuestsTabView.axaml:336-440` lacks `WeeklyGoHint`, `WeeklyHoverRim`, and `RenderTransformOrigin="50%,50%"` on `WeeklyQuestCard`. `CCP.Avalonia/Views/Tabs/QuestsTabView.Quests.cs:82-86, 264` only wires `_weeklyDoor` (click + hand cursor), with no hover lift, gold rim, go hint, or hover reset when completed/non-navigable. Open PR `#5902` only ported daily card `GoHint` and explicitly left weekly hover unported.
- **Files to change**:
  - `CCP.Avalonia/Views/Tabs/QuestsTabView.axaml`
  - `CCP.Avalonia/Views/Tabs/QuestsTabView.Quests.cs`
  - `Tests/CCP.Avalonia.Tests/WeeklyQuestHoverTests.cs`
- **Est. lines**: `145`
- **Safety-adjacent**: `no`

##### FREE-2
- **Title**: Port `QuestSfx.Open()` click sound on daily and weekly quest card navigation
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Progression/QuestSfx.cs:19-56` plays `chaos/ui_click.mp3` via `PlayOneShot` with tag `"quest-open"` at `Level(masterVolume, sessionRunning) = clamp(master/100, 0, 1) * 0.10f * (sessionRunning ? 0.5f : 1f)`, silent when `IsOutputSuppressed`, `Video.IsPlaying`, `EmiLineEngine.Instance.HoldActive`, `masterVolume <= 0`, or file missing; called at `ConditioningControlPanel/Views/Tabs/QuestsTabView.xaml.cs:53` (daily) and `:80` (weekly).
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Tabs/QuestsTabView.Quests.cs:88-93` (`OpenQuestDestination`) navigates via `SettingsPaletteWindow.Navigate` with no sound; no `QuestSfx` exists anywhere in `CCP.Avalonia/` or `CCP.Core/` (and `#5902` explicitly left click sound unported). Asset `Assets/sounds/chaos/ui_click.mp3` and the `FriendsLanding.Sfx` gating pattern (`CCP.Avalonia/Platform/FriendsLanding.cs:397-413`) are already present.
- **Files to change**:
  - `CCP.Avalonia/Platform/QuestSfx.cs`
  - `CCP.Avalonia/Views/Tabs/QuestsTabView.Quests.cs`
  - `Tests/CCP.Avalonia.Tests/QuestSfxTests.cs`
- **Est. lines**: `115`
- **Safety-adjacent**: `no`

##### FREE-3
- **Title**: Wire giving-side remote-command quest reporting hook (`ReportCommandIssued` / `CommandIssued` -> `TrackRemoteCommandIssued`)
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/RemoteControlService.cs:55-68` (`IssuedCommandEventArgs`), `:91` (`CommandIssued`), `:807-827` (`ReportCommandIssued` rejecting blank or self `UnifiedUserId` before raising `CommandIssued`); wired at `ConditioningControlPanel/App.xaml.cs:2643` (`RemoteControl.CommandIssued += (_, e) => Quests?.TrackRemoteCommandIssued(e.TargetUnifiedId);`) to credit `take_the_reins_d` (`QuestCategory.RemoteIssue`).
- **Avalonia (`agy/base`)**: `CCP.Core/Services/Progression/QuestService.cs:1557` already implements `TrackRemoteCommandIssued` and `CCP.Core/Models/Quest.cs:269` defines `take_the_reins_d`, but `CCP.Core/Services/RemoteControl/RemoteRelay.cs:95-97` only exposes `CommandReceived` (no `IssuedCommandEventArgs`, `CommandIssued`, or `ReportCommandIssued`) and `CCP.Avalonia/App.RemoteQuests.cs:10-25` only wires `CommandReceived` -> `TrackRemoteCommand()`.
- **Files to change**:
  - `CCP.Core/Services/RemoteControl/RemoteRelay.cs`
  - `CCP.Avalonia/App.RemoteQuests.cs`
  - `Tests/CCP.Avalonia.Tests/RemoteQuestCreditTests.cs`
- **Est. lines**: `80`
- **Safety-adjacent**: `no`

##### FREE-4
- **Title**: Port `RefreshPunchCard` 8-hole painter to `QuestsTabView` (gated on `IntakePunchCardService.UiEnabled`)
- **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.QuestsTab.cs:432, 448-626` (`RefreshPunchCard` + `BuildPunchHole`: collapses `PunchCardPanel` while `IntakePunchCardService.UiEnabled` is `false` or service is null; when enabled, paints 8 46×46 concentric-ring holes in `Punched`, breathing-pulse `Pending`, or hollow `Empty` states using live mod accent, sets `TxtPunchCardProgress`, sets `TxtPunchCardStatus` green/gold/collapsed, and hides `TxtPunchCardRules` when complete).
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Tabs/QuestsTabView.axaml:483-513` already defines all five controls (`PunchCardPanel`, `TxtPunchCardProgress`, `PunchCardHoles`, `TxtPunchCardStatus`, `TxtPunchCardRules`) and accrual is wired (`App.axaml.cs:1490`, `App.Intake.cs:17-20`, `IntakeHostWindow.cs:214`), but `CCP.Avalonia/Views/Tabs/QuestsTabView.Quests.cs:220-221, 325` has no `RefreshPunchCard()` painter at all, so flipping `IntakePunchCardService.UiEnabled` to `true` in Core would leave the strip permanently hidden and empty on Avalonia.
- **Files to change**:
  - `CCP.Avalonia/Views/Tabs/QuestsTabView.Quests.cs`
  - `CCP.Avalonia/Views/Tabs/QuestsTabView.Fx.cs`
  - `Tests/CCP.Avalonia.Tests/QuestsPunchCardTests.cs`
- **Est. lines**: `175`
- **Safety-adjacent**: `no`


---

## Row 11: `shell-tab-navigation`

### Parity Scout Report: `shell-tab-navigation`

- **Lane**: `agy3-scout4`
- **Avalonia base (`agy/base`)**: `ab1886865dc0654fd70e156242bf79562fd8ac83`
- **WPF spec (`origin/main`)**: `3e548931e9b4a8315efaa509e1ff16026adb3c36`
- **Counts**: **5 TAKEN** (spanning 5 open PRs; 5 older stacked PRs also verified as already superseded on `agy/base` or belonging to sibling rows) | **0 SKIPPED** (owner area) | **2 FREE**

---

#### 1. Ledger Summary

Single occurrence in `docs/avalonia-parity.html:179` (verified via `~/lane-cache/ledger_rows.json` and `git grep`):

- **Row ID**: `shell-tab-navigation`
- **Status**: `stub`
- **WPF reference**: `ConditioningControlPanel/MainWindow/MainWindow.TabNavigation.cs`; `ConditioningControlPanel/MainWindow/MainWindow.ChromeFx.cs`
- **Avalonia reference**: `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs`; `MainShellWindow.TabTransitions.cs`; `MainShellWindow.IntakePassTile.cs`
- **Key ledger notes**:
  - Live on `agy/base`: normal doors, aliases, unknown-key refusal before Bark, section rail highlight (`RefreshSectionRail`), tab history/Back/side buttons/Alt+arrows (`MainShellWindow.TabHistory.cs`), window intercepts (`patreon`, `fyp`, `justdrop`), compositor outgoing 100 ms linear fade + 12 px / 200 ms QuadraticEaseOut entrance + logical-card stagger (`MainShellWindow.TabTransitions.cs`), Home Intake Pass tile refresh/flip/CTA breath (`MainShellWindow.IntakePassTile.cs`), EMI ring usage counter (`EmiTargets.NoteTabOpened`), first-visit Programs/Deeper header pulses, Lockdown pulse stop/start, Media Log mark-seen + Assets pulse stop, and tab refresh hooks.
  - Ledger-claimed missing items (re-audited against `origin/main` and `agy/base`):
    1. *Available Subjects `StopPolling` / `LeaveLobbyTab` / `EnterLobbyTab`*: `AvailableSubjectsTabView.axaml.cs:55,87-91` already starts/stops its own `LobbyPoll` lease on `IsVisibleProperty`; the shared `LobbyService` + `CancelDirectory` + `LeaveLobbyTab`/`EnterLobbyTab` hook in `MainShellWindow.TabNavigation.cs` is **TAKEN (#4046)**, and `HookLobbyBadge()` (`NavBadges.Set(NavSections.Social, ...)`) is **TAKEN (#5122)** (also in `#4046`).
    2. *`RefreshDashboardRail`'s mosaic tier badges/mystery tile and toggle-caption counter*: toggle-caption counter (`MainShellWindow.Presets.cs:269`) and mystery tile flip (`SettingsTabView.DashboardFx.cs:44-139`) are already live on `agy/base`; `RefreshMosaicTierBadges`/`SetTierBadge` belong to `shell-presets` (`MainShellWindow.Presets.cs:68,191`).
    3. *EMI `TargetOpened` nudge listener*: verified on `origin/main` that `EmiDeskService.TargetOpened` (`ConditioningControlPanel/Services/EmiDesk/EmiDeskService.cs:64,1526`) has **zero subscribers** in WPF (`NoteOpen` only calls `EmiState.NoteUsage(targetId)` and invokes `TargetOpened`). Avalonia already calls `EmiState.NoteUsage(id)` in `EmiTargets.NoteTabOpened` (`CCP.Avalonia/Views/Windows/EmiDesk/EmiTargets.cs:37-44`), and `CoreBark.NotifyTabNavigated` already feeds `EmiBarkBridge` -> `EmiDeskService.Instance.Fire` (`CCP.Avalonia/Platform/BarkHead.cs:176`, `CCP.Core/Services/Bark/BarkEngine.cs:212`).
    4. *Desktop verification*: remains unverified on a real desktop (headless only; keeps row `stub`).

---

#### 2. Runtime Hooks Checked

- **`App.xaml.cs` (`origin/main`)**: checked class handlers (`ComboBox`/`Window` `LoadedEvent` at `:1518`, `:2117`), `Lobby` (`:708,2648`), `EmiDesk` (`:531,2263,2695`), `Lockdown` (`:713,2839`), `PanicHook` (`:702`). No tab-navigation class handlers live in `App.xaml.cs`.
- **`MainWindow.xaml.cs` (`origin/main`) vs `MainShellWindow.axaml.cs` (`agy/base`)**:
  - `PanelDoorLink.OpenLauncherDoor` (`MainWindow.xaml.cs:257`) -> wired in `MainShellWindow.SectionChrome.cs:106-118` (`WirePanelDoorLink`).
  - `RegisterLaneNavTabs()` (`MainWindow.xaml.cs:264`, `MainWindow.CompanionTabs.cs:12-22`, `MainWindow.SocialTabs.cs:14-24`) -> static panels in `MainShellWindow.TabNavigation.cs:85-105`, `OnShown` in `OnTabShown`, `OnHidden` on `IsVisibleProperty` in `FriendsTabView.cs:36`, `LeashTabView.axaml.cs:45`, `AiPage.axaml.cs:51`. Missing `HookLobbyBadge()` (`SocialTabs.cs:23`) is **TAKEN (#5122 / #4046)**.
  - `InitializeTabHistoryInput()` (`MainWindow.xaml.cs:298`, `MainWindow.TabHistory.cs:42-98`) -> wired in `MainShellWindow.axaml.cs:137` / `MainShellWindow.TabHistory.cs:41-82`, **but missing 3 guards** (`FREE` Candidate 2).
  - `EnsureToolTipHygiene()` / `CloseStaleToolTip()` (`MainWindow.xaml.cs:305`, `MainWindow.TabNavigation.cs:367`) -> wired in `MainShellWindow.TabNavigation.cs:214` (`MainShellWindow.ToolTipHygiene.cs:55-63`).
  - `InitializeChromeFx()` (`MainWindow.xaml.cs:308`, `MainWindow.ChromeFx.cs:93-133`) -> tab transitions live in `MainShellWindow.TabTransitions.cs:57-268`, icon hover nudge (`NudgeNavIcon`) live in `MainShellWindow.NavRail.cs:216,224,439-461`, active row highlight (`ApplyNavActiveGlow` -> `RefreshSectionRail`) live in `MainShellWindow.TabNavigation.cs:205` / `MainShellWindow.NavRail.cs:344-357`.
  - `EnsurePaletteShortcut()` / `OnPalettePreprocessMessage` / `CameraOwnsPaletteChord()` (`MainWindow.TabNavigation.cs:249,1147-1188`) -> `InitializePaletteShortcut()` in `MainShellWindow.axaml.cs:138` / `MainShellWindow.SectionChrome.cs:419-431`; camera chord priority is **TAKEN (#5870)**.
  - `MainWindow_Loaded` first-visit pulses (`MainWindow.xaml.cs:4040-4076`) -> `InitializeFirstVisitPulses()` in `MainShellWindow.axaml.cs:161` / `MainShellWindow.TabTransitions.cs:295-347`. (`BtnDeeper_Click` is confirmed dead on `origin/main` as well: zero callers in WPF.)
  - `OnDashboardTabVisibilityChanged` (`MainWindow.TabNavigation.cs:1039-1065`) -> wired in `MainShellWindow.TabNavigation.cs:379-387` and `SettingsTabView.axaml.cs:63`.
  - `Lockdown` pulse (`MainWindow.TabNavigation.cs:357,731`) -> wired via `SwitchTabFx` -> `ApplyLockdownPulse` (`MainShellWindow.AmbientFx.cs:88`, `MainShellWindow.Animations.cs:44-110`), stopped on `Closed` (`MainShellWindow.axaml.cs:200`, `MainShellWindow.SectionChrome.cs:213`).
  - `LanguageChanged` -> `RelabelSectionChrome` (`MainWindow.SectionChrome.cs:144-160,246-247`) -> **TAKEN (#5674)**.
  - `Panic` -> `PanicSurfaces.cs:50` (`nav-window-confirm` / `StopNoteForPanic`) -> **TAKEN (#5674)**.
  - Cross-row note (out of `shell-tab-navigation` scope): `ApplyDeeperLayoutForVisit()` (`MainWindow.TabNavigation.cs:534` -> `MainWindow.DeeperPlayView.cs:49`) is part of the unported Play > Deeper play-only view (`shell-deeper-tab` / `views-tab-deeper`, with prerequisite PRs `#5644` heat map and `#5735` player play-now currently open).

---

#### 3. `TAKEN` Gaps (Verified Against Open PR Diffs)

1. **`CameraOwnsPaletteChord` — Ctrl+K yields to rebound camera shortcut** — **TAKEN (`#5870`)**
   - **PR**: `#5870` (`base=port/7.2`, `head=avalonia-port/cloud-r72-s12-shell-tab-navigation-1`, *"port(shell): prioritize camera shortcut over palette"*)
   - **Diff evidence**: `CCP.Avalonia/Views/Windows/MainShellWindow.SectionChrome.cs` adds `if (CameraChord() == (ConditioningControlPanel.Services.EmiDesk.ChordMods.Ctrl, "K")) return;` in `InitializePaletteShortcut()`, plus `Tests/CCP.Avalonia.Tests/NavSectionRailTests.cs` (`CameraCtrlKTakesPriorityOverPalette`).
   - **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.TabNavigation.cs:1170-1188` (`CameraOwnsPaletteChord`)
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/MainShellWindow.SectionChrome.cs:419-426` (Tunnel `KeyDownEvent` unconditionally swallows `Ctrl+K` before Bubble `HookCameraShortcutKey` at `MainShellWindow.CameraHotkey.cs:127-135`).

2. **Launcher door Lockdown refusal note (`ShowDoorLockedNote`) + panic note stop** — **TAKEN (`#5674`)**
   - **PR**: `#5674` (`base=sync/73-linux`, `head=avalonia-port/cloud-r72-s19-games-pill-lockdown`, *"fix(nav): explain Games door refusal during Lockdown"*)
   - **Diff evidence**: `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs` replaces `ShowGamesMovedNote` on `!PanelDoorLink.Open(launcherDoor)` with unbudgeted `PageStrip?.ShowMovedNote(Loc.Get(PanelDoorLink.LockdownLineKey))`; `SectionTabStrip.cs` skips confirm popover when `PanelDoorLink.RefusedNow(tab.Key)` and adds `StopNoteForPanic()`; `PanicSurfaces.cs` calls `StopNoteForPanic()`; tests in `PanelDoorLinkShellTests.cs` and `WindowConfirmationParityTests.cs`.
   - **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.TabNavigation.cs:137-141,268-276`
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:152-158` (posts budgeted `ShowGamesMovedNote` only for `Games`).

3. **`RelabelSectionChrome` on `LocalizationManager.Instance.LanguageChanged`** — **TAKEN (`#5674`)**
   - **PR**: `#5674` (`base=sync/73-linux`, `head=avalonia-port/cloud-r72-s19-games-pill-lockdown`)
   - **Diff evidence**: `CCP.Avalonia/Views/Windows/MainShellWindow.SectionChrome.cs` adds `RelabelSectionChrome()` and subscribes/unsubscribes `LocalizationManager.Instance.LanguageChanged` in `WireSectionStrip()` to relabel window title and strip; `SectionTabStrip.cs` adds `Relabel()`; `Tests/CCP.Avalonia.Tests/OpenPageRelabelTests.cs`.
   - **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.SectionChrome.cs:144-160,246-247`
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/MainShellWindow.SectionChrome.cs:339-366` (no `LanguageChanged` title relabel; `MainShellWindow.axaml.cs:100-104` only updates title when `_syncIssueTitle` is true).

4. **`ShowTab("fyp")` failure dialog (`OpenFypFeed`)** — **TAKEN (`#5993`)**
   - **PR**: `#5993` (`base=sync/73-linux`, `head=avalonia-port/gap-app-startup`)
   - **Diff evidence**: `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs` replaces `GameWindow.Launch(GameWindow.FypId)` with `GameWindow.OpenFypFeed()`, which catches launch errors and displays localized `fyp_open_failed_body` dialog (`CCP.Avalonia/Views/Games/GameWindow.Fyp.cs:116-125`), plus `GameWindowFypTests.cs`.
   - **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.TabNavigation.cs:299-303` (`OpenFypFeed`)
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:171` (direct `GameWindow.Launch`).

5. **Lobby polling lifecycle (`StopPolling` / `LeaveLobbyTab` / `EnterLobbyTab`) & Social rail badge lease (`HookLobbyBadge`)** — **TAKEN (`#4046`, `#5122`)**
   - **PRs**:
     - `#4046` (`head=avalonia-port/cloud-r72-row4-shell-tab-navigation`, *"port(shell-tab-navigation): wire lobby polling lifecycle"*): adds `CCP.Avalonia/Platform/LobbyService.cs` (`CancelDirectory`), `CCP.Avalonia/Views/Windows/MainShellWindow.Lobby.cs` (`InitializeLobby`, `SyncLobbyBadge`, `LeaveLobbyTab`, `EnterLobbyTab`), wires `LeaveLobbyTab()` and `case "availablesubjects": EnterLobbyTab()` in `MainShellWindow.TabNavigation.cs`, plus `LobbyNavigationTests.cs`.
     - `#5122` (`head=avalonia-port/cloud-r72-row8-shell-nav-rail--shell-lobby-badge-lease`, *"port(shell): connect Lobby badge lease"*): adds `CCP.Avalonia/Views/Windows/MainShellWindow.LobbyBadge.cs` (`HookLobbyBadge` -> `NavBadges.Set(NavSections.Social, snapshot.OpenCount)`), wired from `MainShellWindow.NavRail.cs`, plus `NavRailLobbyBadgeTests.cs`.
   - **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.TabNavigation.cs:391-392,663-670`; `ConditioningControlPanel/MainWindow/MainWindow.Lobby.cs:43-96`; `ConditioningControlPanel/MainWindow/MainWindow.SocialTabs.cs:23`
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:12` (no `LeaveLobbyTab`/`EnterLobbyTab`/`CancelDirectory` in `ShowTab`; `AvailableSubjectsTabView.axaml.cs:55,87-91` watches its own `LobbyPoll` while visible, and no producer calls `NavBadges.Set(NavSections.Social, ...)`).

*Notes on other open PRs checked*:
- `#3719` (mystery tile hover flip), `#3936` (V2 owned prize badges), `#4131` (lobby first-fill stagger), `#4347` (lobby new-row pop animation), and `#5314` (declutter wave 2 stripout): their core changes are already landed on `agy/base` (`SettingsTabView.DashboardFx.cs`, `FeatureCard.axaml:180`, `AvailableSubjectsTabView.Fx.cs:56`, `PlayTabView.axaml.cs:79`).
- `#4345` (Chess host button in `AvailableSubjectsTabView`) and `#4346` (Launcher lobby join) belong to `views-tab-available-subjects` / `win-launcher`, not `shell-tab-navigation`.

---

#### 4. `SKIPPED` Owner-Area Gaps

None. (No gaps in `shell-tab-navigation` fall under Super, Brain Drain / Undertow, installer/signing/release, presets door, or pink comfort.)

---

#### 5. `FREE` Candidates

##### Candidate 1

- **Title**: Add missing `"playeyes" -> "lab"` alias to `MainShellWindow.BarkTabAliases`
- **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.TabNavigation.cs:83-97,280,342` — `ShowTab` rewrites `"lab"` to `"playeyes"` (`:280`), then dispatches Bark via `BarkTabAliases.TryGetValue(tab, out var barkTab) ? barkTab : tab` (`:342`). Because `BarkTabAliases` includes `["playeyes"] = "lab"` (`:93`), both `ShowTab("lab")` and `ShowTab("playeyes")` announce `"lab"` to `BarkEngine`, matching `nav_lab` (`tab_eq: "lab"`) in every built-in mod and third-party `.ccpmod`.
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:123-129,161,185` — `ShowTab` rewrites `"lab"` to `"playeyes"` (`:161`), but `BarkTabAliases` (`:123-129`) only maps `["play"] = "lab"` and `["premium"] = "exclusives"`, omitting `["playeyes"] = "lab"`. As a result, both `ShowTab("lab")` and `ShowTab("playeyes")` emit `"playeyes"` to `CoreBark.NotifyTabNavigated`, silently breaking all `tab_eq: "lab"` bark rules.
- **Files to change**:
  - `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs`
  - `Tests/CCP.Avalonia.Tests/NavigationEntryParityTests.cs`
- **Est. lines**: 20 (including TDD unit test proving `ShowTab("playeyes")` and `ShowTab("lab")` both emit `"lab"` to `CoreBark.TabNavigated`, while `"playsessions"` emits `"playsessions"`)
- **Safety-adjacent**: `no`

##### Candidate 2

- **Title**: Restore `StartupLadder.IsModalUp`, `RemoteControlOverlay`, and `_leashGate` guards in `TabHistoryStep`
- **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.TabHistory.cs:82-90` — `TabHistoryStep` refuses Back/Forward navigation (mouse `XButton1`/`XButton2`, `Alt+Left`/`Alt+Right`, and rail `BtnNavBack`) whenever `App.Lockdown?.IsActive == true`, `App.Tutorial?.IsActive == true`, `App.StartupLadder?.IsModalUp == true`, `RemoteControlOverlay?.Visibility == Visibility.Visible`, or `_leashGate?.IsUp == true`, preventing tab switches underneath active modals or safety/control overlays.
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/MainShellWindow.TabHistory.cs:4-6,71-82` — `TabHistoryStep` only checks `if (LockdownActive || CoreTutorial.IsActive) return false;`, with a stale header comment stating the other three surfaces are absent. All three surfaces are now live on `agy/base`:
  - `CCP.Avalonia/Platform/StartupLadder.cs:43,169` (`_modalUp || Views.Windows.MainShellWindow.IsStartupDialogShowing || AppUpdater.IsUpdateDialogActive` — expose as `internal static bool IsModalUp` and reuse in `World(...)`)
  - `CCP.Avalonia/Views/Windows/MainShellWindow.RemoteControl.cs:243` / `MainShellWindow.axaml:2331` (`Named<Border>("RemoteControlOverlay")?.IsVisible == true`)
  - `CCP.Avalonia/Views/Windows/MainShellWindow.LeashGate.cs:34` / `CCP.Avalonia/Views/Controls/Leash/LeashGateCard.cs:67` (`_leashGate?.IsUp == true`)
- **Files to change**:
  - `CCP.Avalonia/Platform/StartupLadder.cs`
  - `CCP.Avalonia/Views/Windows/MainShellWindow.TabHistory.cs`
  - `Tests/CCP.Avalonia.Tests/NavigationEntryParityTests.cs` (or `Tests/CCP.Avalonia.Tests/ShellCopyPortTests.cs`)
- **Est. lines**: 65 (including TDD tests proving `TabHistoryStep` returns `false` and preserves `CurrentTab` under each of the three overlays/modals, and succeeds again once dismissed)
- **Safety-adjacent**: `yes (prevents Back/Forward/mouse-side-button/Alt+arrow tab navigation underneath RemoteControlOverlay, LeashGate punishment overlay, and StartupLadder modals, alongside existing Lockdown guard)`


---

## Row 12: `sparkles-claim`

### Parity Scout Report: `sparkles-claim`

- **Lane**: `agy3-scout4` (read-only)
- **WPF spec ref**: `origin/main` (`3e548931e9b4a8315efaa509e1ff16026adb3c36`)
- **Avalonia target ref**: `agy/base` (`ab1886865dc0654fd70e156242bf79562fd8ac83`)

---

#### 1. Ledger Summary

Single occurrence in `docs/avalonia-parity.html` on `agy/base` (line 702):

- **Row ID**: `sparkles-claim`
- **Status**: `stub`
- **WPF reference**: `Services/Sparkles/SparklesClaimService.cs:95-188 on release/7.2.0; B1 section 5; MICH-72-ANSWERS-1031 section 2`
- **Avalonia reference**: `CCP.Core/Services/Sparkles/SparklesClaimService.cs` (namespace `Sparkles.Claims`), `CCP.Avalonia/Platform/SparklesHead.cs` (`SparklesHead.Service`, built in `App.axaml.cs`)
- **Notes summary**:
  - Ported W1 claim wire, bounded same-id retries, receipt parsing, raise-only wallet adoption (`V2WalletAdoption.Decide` `fromBuy: false`), account recheck inside queued write, `Place` credit via `SparklePointRewards.PublishCredit`.
  - Restack b88 (`#3853`): hardened untrusted `retryAfterMs` bounds and strict JSON boolean checks on `ok`/`pending`. Owner decision (2026-11-13): `#3853`'s panic cancellation step was intentionally **not ported** (WPF has no such stop; no `sparkles-claims` `PanicSurfaces` row).
  - Restack b96 (`#3830`, `#3831`): DtRH, Caucus, Intake, chess (Piece by Piece), standalone Breakout walls, and Racing Thoughts 3D (Glassroad) claim through `SparklesHead.Service` and deliver the `sparkles-receipt` slip (`SparklesSlip.cs`, `SparklesHead.Deliver`, `GameWindow.Sparkles.cs`).
  - Notes cite Arcademy and Goon claims as missing/blocked (`#5156` readers only).

---

#### 2. Runtime Hooks & Parity Audit

- **`App.xaml.cs` / `App.axaml.cs` initialization**:
  - WPF: `ConditioningControlPanel/App.xaml.cs:550,2332` builds `App.Sparkles = Services.Sparkles.SparklesClaimService.CreateForApp()` using `BackRoomApi.BaseUrl` (`https://codebambi-proxy.vercel.app`, loopback override via `CCP_BACKROOM_BASE_URL` in DEBUG; `BackRoomApi.cs:49-67`).
  - Avalonia: `CCP.Avalonia/App.axaml.cs:1406-1408` builds `Platform.SparklesHead.Service = Platform.SparklesHead.Create(CCP_USERDATA_DIR, CCP_BACKROOM_BASE_URL)` via `FriendsHead.BaseUrl` (`CCP.Avalonia/Platform/FriendsHead.cs:34-36`), matching the production URL while keeping the sandbox loopback guard.
- **Wallet adoption hook (`SparklesClaimService.CreateForApp` vs `SparklesHead.AdoptSp`)**:
  - WPF (`ConditioningControlPanel/Services/Sparkles/SparklesClaimService.cs:176-188`) writes through `Prizes.SparklesLedger.Write(s, next, Prizes.SparkleSource.Place)` (`:185`), saves settings (`:186`), and calls `SparklePointRewards.PublishCredit(before, next, SparklePointSource.Place)` (`:187`).
  - Avalonia (`CCP.Avalonia/Platform/SparklesHead.cs:26-35`) writes `s.SkillPoints = next;` directly (`:32`), **bypassing `SparklesLedger.Write` and never raising `SparklesLedger.Changed`**. Verified live callers: `SparklesHead.Create` (`:22`) -> `App.axaml.cs:1406`. All 5 Core writers (`ProgressionClear.cs:19`, `SyncPush.cs:651,668`, `AchievementEngine.cs:253`, `ProgressionBank.cs:106`, `SkillPurchase.cs:90,93`) already route through `SparklesLedger.Write`. -> **FREE #1**.
- **Header wallet & reward subscribers**:
  - `CCP.Avalonia/Views/Windows/MainShellWindow.SparkleWallet.cs:23-83` subscribes to `CoreSettings.Current.PropertyChanged` (`SkillPoints`), `CoreSettings.Service.CurrentReplaced`, and `SparklePointRewards.Awarded` (tested with `SparklePointSource.Place` in `Tests/CCP.Avalonia.Tests/SparkleWalletTests.cs:45`). `SparklesLedger.Write` still assigns `settings.SkillPoints = next`, preserving `PropertyChanged` notifications.
- **Panic / shutdown / close hooks**:
  - WPF has **no** panic cancellation hook on `App.Sparkles` (verified via `git grep "App\.Sparkles" origin/main -- ConditioningControlPanel/`; `MainWindow.xaml.cs:1677` stops `SparkleFlightDirector`, not `App.Sparkles`). Owner decision (2026-11-13) confirms no `sparkles-claims` `PanicSurfaces` step.
  - `CCP.Avalonia/Platform/SparklesHead.cs:40-53` (`Deliver`) awaits the claim, marshals to `Dispatcher.UIThread.InvokeAsync`, checks `closed()` (`GameWindow.Sparkles.cs:14` `() => _closing`; `IntakeHostWindow.cs:208` `() => _closed`), applies `SparklesSlip.WithWallet`, and swallows exceptions on teardown — matching WPF `ConditioningControlPanel/Services/Sparkles/SparklesSlip.cs:138-171`.
- **Core service, receipt, slip, web asset, and localization parity**:
  - `SparklesClaimService.cs` (`CCP.Core/Services/Sparkles/SparklesClaimService.cs:17-125`) matches WPF (`ConditioningControlPanel/Services/Sparkles/SparklesClaimService.cs:32-173`) plus `#3853` finite-`retryAfterMs` and strict JSON boolean hardening (`:51,68,79`).
  - `SparklesReceipt.cs` (`CCP.Core/Services/Sparkles/SparklesReceipt.cs:1-80`) and `SparklesSlip.cs` (`CCP.Core/Services/Sparkles/SparklesSlip.cs:1-135`) match WPF pure logic (`ConditioningControlPanel/Services/Sparkles/SparklesReceipt.cs`, `SparklesSlip.cs`).
  - All 8 `sparkles-slip.js` files (`Assets/web/{arcademy,backroom,dtrh,fuzz,glassroad,goon,intake,piecebypiece}/sparkles-slip.js`) are byte-for-byte identical (`sha256: 15a6d90192`, 10,106 bytes) to `origin/main:ConditioningControlPanel/Resources/web/*/sparkles-slip.js`.
  - All 23 `Sparkles_Slip_*` localization keys exist in all 10 language JSONs under `CCP.Core/Localization/Languages/` and match `origin/main:ConditioningControlPanel/Localization/Languages/en.json:2-24`.
- **Wired game hosts already at parity on `agy/base`**:
  - DtRH: WPF `DtrhHostService.cs:707-713` -> Avalonia `GameWindow.Dtrh.cs:466-469` (WPF `_testMode` is a WPF-only dry-run flag).
  - Caucus 2D: WPF `CaucusHostService.cs:449-452` -> Avalonia `GameWindow.Race.cs:236-238`.
  - Graded Intake: WPF `IntakeHostService.cs:518-525` -> Avalonia `IntakeHostWindow.cs:205-208`.
  - Piece by Piece (chess): WPF `PieceByPieceHostService.cs:452-454` -> Avalonia `GameWindow.Pbp.cs:182-185`.
  - Standalone Breakout / Story Demo: WPF `BackRoomHostService.cs:514-522` -> Avalonia `GameWindow.cs:513-516`.
  - Racing Thoughts 3D (Glassroad): WPF `GlassroadHostService.cs:355-367`, `GlassroadRules.cs:221-265` -> Avalonia `GameWindow.Glassroad.cs:191-194`, `CCP.Core/Services/Sparkles/SparklesGameEnd.cs:132-171`.

---

#### 3. `TAKEN` Gaps (Covered by Open PRs)

1. **Arcademy grade medal mapping (`SparklesGameEnd.ArcademyMedal`) and `class-ended` Sparkles claim + slip** — **TAKEN (#5772, #5156)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Sparkles/SparklesGameEnd.cs:16-23` (`ArcademyMedal`), `ConditioningControlPanel/Services/Arcademy/ArcademyHostService.cs:3810-3818` (`SparklesSlip.Deliver(SparklesGameEnd.Claim("arcademy", "solo", ...))`).
   - **Avalonia (`agy/base`)**: `CCP.Core/Services/Sparkles/SparklesGameEnd.cs` lacks `ArcademyMedal`; `CCP.Avalonia/Views/Games/GameWindow.Arcademy.cs:84-92` only toggles `_arcademyClassActive`.
   - **PR diff evidence**:
     - `#5772` (`avalonia-port/s10-play-tab-split-c`, stacked on `#5770`/`#5771`): adds `SparklesGameEnd.ArcademyMedal` in `CCP.Core/Services/Sparkles/SparklesGameEnd.cs` (+9 lines) and wires `ArcademyClassEnded` -> `DeliverSparkles(SparklesGameEnd.Claim(Platform.SparklesHead.Service, "arcademy", "solo", SparklesResult.ForMedal(SparklesGameEnd.ArcademyMedal(grade)), length, new JObject { ["grade"] = grade }))` in `CCP.Avalonia/Views/Games/GameWindow.ArcademyResults.cs` (+190 lines) with tests in `SparklesGameEndTests.cs` and `GameWindowTests.ArcademyReview.cs`.
     - `#5156` (`avalonia-port/cloud-r72-row8-sparkles-claim--sparkles-goon-arcademy-readers`): also adds `SparklesGameEnd.ArcademyMedal` in `CCP.Core/Services/Sparkles/SparklesGameEnd.cs` + unit tests.

2. **Goon `match-result` claim reader (`SparklesPageResults.Goon`) and host claim + slip** — **TAKEN (#5489, #5156)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Sparkles/SparklesPageResults.cs:25-26,53-70` (`GoonCode`, `GoonSuddenDeath`, `GoonDraw`, `Goon(JObject?)`), `ConditioningControlPanel/Services/GoonGame/GoonHostService.cs:775-779`.
   - **Avalonia (`agy/base`)**: `CCP.Core/Services/Sparkles/SparklesGameEnd.cs` lacks `SparklesPageResults.Goon`; `CCP.Avalonia/Views/Games/GameWindow.Goon.cs:28-58` does not handle `match-result`.
   - **PR diff evidence**:
     - `#5489` (`avalonia-port/cloud-r72-s9-views-tab-play-2`, stacked on `goon-host-core`): adds `SparklesPageResults.Goon` in `CCP.Core/Services/Sparkles/SparklesGameEnd.cs` (+30/-2 lines) and handles `case "match-result"` -> `DeliverSparkles(SparklesPageResults.Send(SparklesPageResults.Goon(message), SparklesHead.Service))` in `CCP.Avalonia/Views/Games/GameWindow.Goon.cs` (+158/-2 lines) with tests `Goon_PracticeResultClaimsSparklesAndPostsTheSlip` and `SparklesGameEndTests`.
     - `#5156` (`avalonia-port/cloud-r72-row8-sparkles-claim--sparkles-goon-arcademy-readers`): also adds `SparklesPageResults.Goon` + unit tests.

3. **T&C (`"tc"`) game and Sticker (`"sticker"`) mode/result wire support in `SparklesClaim` / `SparklesResult`** — **TAKEN (#5899)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Sparkles/SparklesClaim.cs:8-35,56-79` (`SparklesResult.Id`, `StickerIdShape`, `IsStickerId`, `ForSticker`, `ToJson` `"sticker"` branch, `IsGame` `"tc"`, `IsMode` `"sticker"`, `IsWellFormed` `Result != null` and sticker branch).
   - **Avalonia (`agy/base`)**: `CCP.Core/Services/Sparkles/SparklesClaim.cs:5-39` omits `"tc"`, `"sticker"`, `ForSticker`, `IsStickerId`, `Id`, and `Result != null`.
   - **PR diff evidence**: `#5899` (`avalonia-port/main-20261128-compat`) ports the exact `CCP.Core/Services/Sparkles/SparklesClaim.cs` changes (+13/-4 lines) and 3 tests in `Tests/CCP.Core.Tests/SparklesClaimServiceTests.cs` (+46 lines).

4. **T&C `fuzz-ended` ending Sparkles medal claim & `caps.sparkles`** — **TAKEN (#5931)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Tc/TcHostService.cs:228` (`caps.sparkles`), `ConditioningControlPanel/Services/Tc/TcHostService.Media.cs:209-217` (`OnRunEnded` -> `SparklesSlip.Deliver(SparklesGameEnd.Claim("tc", "solo", ...))`).
   - **Avalonia (`agy/base`)**: No T&C host on `agy/base` (host added by `#5916`).
   - **PR diff evidence**: `#5931` (`avalonia-port/s20-tc-media`, stacked on `#5916`) adds `GameWindow.Tc.Media.cs` with `TcSparklesOn` and `DeliverSparkles(SparklesGameEnd.Claim(SparklesHead.Service, TcId, "solo", SparklesResult.ForMedal(TcRules.EndingMedal), ...))` + `Tests/CCP.Avalonia.Tests/GameWindowTests.TcMedia.cs`.

5. **T&C Core sticker claim rules & serial queue (`TcStickerClaims.cs`)** — **TAKEN (#5901)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Tc/TcStickerClaims.cs` (`TcStickerRules`, `TcStickerQueue`).
   - **Avalonia (`agy/base`)**: Absent.
   - **PR diff evidence**: `#5901` (`avalonia-port/cloud-r72-s21-tc-stickers-core`, stacked on `#5899`) adds `CCP.Core/Services/Tc/TcStickerClaims.cs` (+155 lines) and `Tests/CCP.Core.Tests/TcStickerClaimsTests.cs` (+214 lines).

##### Blocked Follow-Ups (Host Prerequisite Not Yet on `agy/base` — Not Independently Shippable)

- **Back Room `breakout-wall` Sparkles claim & `SparklesLedger` write**:
  - WPF: `ConditioningControlPanel/Services/BackRoom/BackRoomHostService.cs:514-522` intercepts `breakout-wall` in both standalone Breakout and Back Room windows; `:446` uses `SparklesLedger.Write(s, sp, SparkleSource.BackRoom)` in `SetSp`.
  - Avalonia (`agy/base`): `RegisterBackRoom` / `HandleBackRoomMessage` (`CCP.Avalonia/Views/Games/GameWindow.cs:80,83,489`) are unimplemented; standalone Breakout already claims at `GameWindow.cs:513-516`. Open PR `#3553` (`avalonia-port/cloud-r72-pb-ctrl-sparkle-wallet`) adds `GameWindow.BackRoom.cs` (routes non-`ready`/`boot-error` frames directly to `_room?.Handle(message)` without intercepting `breakout-wall`, and sets `CoreSettings.Current.SkillPoints = sp` directly). Open PR `#5860` (`avalonia-port/cloud-r72-s12-sparkles-claim-1`) is docs-only (`docs/avalonia-parity.html`) recording this blocker. Follow-up must land after `#3553`.
- **T&C host `achievement` sticker claim wiring (`GameWindow.Tc.Stickers.cs`)**:
  - WPF: `ConditioningControlPanel/Services/Tc/TcHostService.Stickers.cs:17-66` wires `achievement` frames into `TcStickerQueue` and delivers credited slips via `SparklesSlip.Deliver`.
  - Avalonia (`agy/base`): Blocked on `#5916` (T&C host), `#5899` (`SparklesClaim` sticker wire), and `#5901` (`TcStickerClaims` Core queue). Tracked as lane `s21-tc-stickers` in `#5901`'s `docs/avalonia-main-sync-20261128.html`.

---

#### 4. `SKIPPED` Owner-Area Gaps

None. (The `#3853` panic-cancellation step is intentionally excluded per owner decision 2026-11-13 because WPF has no panic cancellation on `App.Sparkles`.)

---

#### 5. `FREE` Candidates

##### FREE #1
- **Title**: Route `SparklesHead.AdoptSp` wallet writes through `SparklesLedger.Write` (`SparkleSource.Place`)
- **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Sparkles/SparklesClaimService.cs:176-188` — `CreateForApp()` adopts a paying receipt on the UI thread by calling `Prizes.SparklesLedger.Write(s, next, Prizes.SparkleSource.Place)` (`:185`), then `App.Settings.Save()` (`:186`) and `SparklePointRewards.PublishCredit(before, next, SparklePointSource.Place)` (`:187`). `ConditioningControlPanel/Services/Prizes/SparklesLedger.cs:65-73` is the single door to `AppSettings.SkillPoints`, raising `SparklesLedger.Changed` with `SparkleChange(Amount, Before, Balance, SparkleSource.Place)`.
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Platform/SparklesHead.cs:26-35` — `AdoptSp` (live: wired via `SparklesHead.Create` at `:22`, built at `CCP.Avalonia/App.axaml.cs:1406`) writes `s.SkillPoints = next;` directly at `:32`, bypassing `CCP.Core/Services/Prizes/SparklesLedger.cs:66-74` and never raising `SparklesLedger.Changed` (unlike all 5 Core `SkillPoints` writers). `using ConditioningControlPanel.Services.Prizes;` is already imported at `SparklesHead.cs:9`. No open PR touches `SparklesHead.cs`.
- **Files to change**:
  - `CCP.Avalonia/Platform/SparklesHead.cs` (`:32`: replace `s.SkillPoints = next;` with `SparklesLedger.Write(s, next, SparkleSource.Place);`)
  - `Tests/CCP.Avalonia.Tests/SparklesHeadTests.cs` (write failing test first: subscribe to `SparklesLedger.Changed` around `SparklesHead.AdoptSp`, assert `SparkleChange(100, 5000, 5100, SparkleSource.Place)` fires on a raising same-account adoption and does not fire on wrong-account or non-raising calls)
- **Est. lines**: 15
- **Safety-adjacent**: `no`


---

## Row 13: `views-companion-chat-threshold`

### Parity Scout Report: `views-companion-chat-threshold`

- **Target Avalonia branch**: `agy/base` (`ab1886865d`)
- **WPF spec ref**: `origin/main` (`3e548931`)
- **Verdict**: **0 FREE candidates inside `views-companion-chat-threshold`** — all core `ChatThresholdView` behaviour, `BrowserMediaSession`, and BambiCloud playlist autoplay have already landed on `agy/base` (ledger notes are stale), and every remaining gap on this row is **TAKEN** by open PRs (`#4655`/`#4031`, `#4621`, `#5942`/`#4566`, `#5905`, `#3433`). Cross-row `V2/ConversationPageVm.OpenLink` is already captured and verified under `feat-companion-ai-cloud-chat` FREE #1 (not double-counted here).

---

#### 1. Ledger Summary (`docs/avalonia-parity.html` on `agy/base`)

`views-companion-chat-threshold` appears **3 times** (duplicate rows at lines **343**, **349**, **356**; deduplicated by open PR `#3433`), all with status `stub`:
- **WPF reference**: `ConditioningControlPanel/Views/Controls/Companion/ChatThresholdView.xaml`, `ConditioningControlPanel/Views/Controls/Companion/ChatThresholdView.xaml.cs`
- **Avalonia counterpart**: `CCP.Avalonia/Views/Controls/Companion/ChatThresholdView.axaml`, `CCP.Avalonia/Views/Controls/Companion/ChatThresholdView.axaml.cs`
- **Notes summary across all 3 occurrences**:
  - **L343 (newest)**: Live Her Room path (state ladder, last-3 turns, AI provenance badge, last-heard, `App.Brain.ChatAsync` with tube refusal/fallback, `TurnsChanged`, `OpenFullChat`, `History`/`CompanionTranscriptWindow`, `Unlock`, `OpenEngineRoom`); watch chips (`CompanionLinkIndex`, `CompanionLinkLauncher`, connected-controller guard, embedded browser + Scrolller gate + offline guard, HTTPS-only fallback); native wheel chaining (`ChatThresholdLinksTests`); WPF thinking-dot pulse & one-shot dormant shimmer on `BeatLoop` (`ChatThresholdMotionTests`); watch-link video autoplay (`WebHostTakeover.VideoAutoPlayScript`). Still lists as missing: `BrowserMedia` `AvatarLink` session claim/release/takeover, `BrowserMediaService`, BambiCloud playlist autoplay + playback claim (`#4051`), and early DOM-parsed autoplay trigger.
  - **L349 & L356 (stale duplicates)**: Older notes referencing `wire-views-companion-chat-threshold-b` (L349) and claiming link chip & wheel relay are absent (L356).
  - **Live `agy/base` drift vs ledger**: On `agy/base`, `CCP.Core/Services/Browser/BrowserMediaSession.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.BrowserMedia.cs` (always-on reporter + `ccpMedia`/`videoStarted`/`videoEnded`/`videoDuration`/`fsExit`/`fsDenied`), `App.axaml.cs:1208` (`TearDownTakeover`), `PanicSurfaces.cs:136-137`, **and** BambiCloud playlist autoplay (`MainShellWindow.Browser.cs:161-162, 189-193`, `WebHostTakeover.cs:78-113`, tested in `Tests/CCP.Avalonia.Tests/CompanionVideoAutoPlayTests.cs:108-112, 181-217`) have **already landed**.

---

#### 2. Runtime Hooks Checked (`origin/main` vs `agy/base`)

- **`ChatThresholdView` XAML, code-behind, styles, and lifecycle**:
  - WPF: `ConditioningControlPanel/Views/Controls/Companion/ChatThresholdView.xaml:1-302`, `.xaml.cs:33-309`, `Runtime/ChatThresholdRuntimeVm.cs:36-445`, `Themes/CompanionTheme.xaml` (all `Cmp*` style/brush keys).
  - Avalonia: `CCP.Avalonia/Views/Controls/Companion/ChatThresholdView.axaml:1-295`, `.axaml.cs:42-553`, `CCP.Core/Views/Controls/Companion/CompanionRoomLogic.cs:29-125`, `Themes/CompanionTheme.axaml` (all matching `Cmp*` `ControlTheme`/brush keys present).
  - Verified parity: 4-state ladder (`Live`/`Dormant`/`Disabled`/`Locked`), blurred static teaser under Velvet-Vault veil, Enter / Shift+Enter (`DraftBox_KeyDown`), `ScrollThreadToEnd` at `DispatcherPriority.Normal`, `WatchTurns` + `Observe`, `Unloaded` cleanup (`StopThinking`, mid-sweep shimmer hide, `Detach`, `Observe(null)`, `WatchTurns(null)`), staggered thinking dots (`CompanionThinkingPulse` on `BeatLoop`, 450 ms auto-reverse, 0/150/300 ms delays), one-shot dormant shimmer (250 ms delay, 1.4 s `CubicEaseInOut`, `0%,0%` origin), native scroll chaining replacing `CompanionWheelRelay` (`ChatThresholdLinksTests.WheelPastTheThreadEndScrollsThePage`), Fluent icons by established decision (`fluent-icons 2026-10-10`).
- **`CompanionRoomView` hosting & tab-switch visibility clock parking**:
  - WPF: `ConditioningControlPanel/Views/Controls/Companion/CompanionRoomView.xaml.cs:194-215`.
  - Avalonia: `CCP.Avalonia/Views/Controls/Companion/CompanionRoomView.axaml.cs:37, 41-55, 101-161, 223-262` (`CreateLive()`, `EngineRoomVm.Provider` -> `SyncBrain()`, Patreon/SubscribeStar/GraceClosed -> `SyncBrain()`, visual-ancestor `IsVisible` watcher -> `ResumeClocks()`/`ParkClocks()`, detach -> `Claim(false)` -> `ChatZone.ViewModel?.Detach()`).
- **`CompanionTranscriptWindow` (History chip) & panic close**:
  - WPF: `ConditioningControlPanel/Views/Controls/Companion/Runtime/CompanionTranscriptWindow.cs:25-137`.
  - Avalonia: `CCP.Avalonia/Views/Controls/Companion/CompanionTranscriptWindow.cs:16-116` + `CCP.Avalonia/Views/Windows/PanicSurfaces.cs:181` (`companion-transcript` -> `CloseForPanic()`, intentional P06 safety improvement).
- **`App.xaml.cs` / `App.axaml.cs`, `CompanionAskService`, `BrowserMedia`, and Panic hooks**:
  - WPF: `App.xaml.cs:673, 2234` (`App.BrowserMedia`), `Services/Companion/Asks/CompanionAskService.cs:181` (`CompanionLinkLauncher.Open`) & `:266` (`App.BrowserMedia?.IsPlaying || IsTakeover`), `MainWindow/MainWindow.xaml.cs:2127, 2196-2210` (`PanicEndBrowserMedia`), `Runtime/CompanionLinkLauncher.cs:23-71`.
  - Avalonia: `App.axaml.cs:717-718` (`CompanionAskService.OpenLink` -> `CompanionLinkLauncher.OpenAsync`), `App.axaml.cs:1208-1209` (`BrowserMediaSession.Shared.TearDownTakeover` -> `EndWebVideoTakeover`), `SettingsTabView.axaml.cs:222-223` (reporter injection + `OnBrowserMediaMessage`), `PanicSurfaces.cs:136-137` (`PanicPauseBrowserMedia()` + `BrowserMediaSession.Shared.OnMediaStopped("panic")`), `MainShellWindow.Browser.cs:41-66, 141-200, 357-378`.
  - Confirmed `MainShellWindow.Browser.cs:373-376` intentionally arms `ArmVideoAutoPlay` after `NavigateWhenReadyAsync` returns `true` so a superseded or refused gate wait never fires autoplay.

---

#### 3. `TAKEN` Gaps (Verified Against Open PR Diffs)

1. **`AvatarLink` `BrowserMedia` session claim before watch-chip navigation & release before HTTPS fallback** — **TAKEN (`#4655`, `#4031`)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Views/Controls/Companion/Runtime/CompanionLinkLauncher.cs:48` (`App.BrowserMedia?.ReplaceSession(BrowserMediaService.MediaOwner.AvatarLink, takeover: true)`) and `:59` (`App.BrowserMedia?.OnMediaStopped("embedded-browser-unavailable")`); `Services/Browser/BrowserMediaService.cs:196-223, 336-375`.
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Controls/Companion/CompanionLinkLauncher.cs:20-35` omits both calls (even though `CCP.Core/Services/Browser/BrowserMediaSession.cs:75, 137` is already on `agy/base`; `MainShellWindow.Browser.cs:368` only updates `LockCardWindow.BeginWebVideoTakeover()`, not `BrowserMediaSession.Shared`).
   - **PR diff evidence**:
     - `#4655` (`avalonia-port/cloud-r72-row7-views-companion-chat-threshold--watch-chip-media-claim`): modifies `CCP.Avalonia/Views/Controls/Companion/CompanionLinkLauncher.cs` (+3/-2) to call `ClaimAvatarLink()` before navigation and `ReleaseAvatarLink()` before fallback, plus `docs/avalonia-parity.html` (`views-companion-chat-threshold`) and `Tests/CCP.Avalonia.Tests/BrowserMediaTakeoverTests.cs`.
     - `#4031` (`avalonia-port/cloud-r72-row4-shell-companion-tab`): also modifies `CCP.Avalonia/Views/Controls/Companion/CompanionLinkLauncher.cs` (+10/-4) with `ClaimAvatarBrowserSession()` / `EndAvatarBrowserSession()`.
   - *(Re-cut note: both PRs target pre-`BrowserMediaSession.Shared` stacked branches and will need re-cutting onto `BrowserMediaSession.Shared.ReplaceSession(MediaOwner.AvatarLink, takeover: true)` / `OnMediaStopped("embedded-browser-unavailable")` on `agy/base`.)*

2. **BambiCloud playlist autoplay & playback claim (`#4051`)** — **ALREADY LANDED on `agy/base` (autoplay) / TAKEN (`#4655`, `#4051`) (claim)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.Browser.cs:738-749, 1027-1073, 1149-1160`.
   - **Avalonia (`agy/base`)**: Playlist autoplay is already live (`MainShellWindow.Browser.cs:161-162, 189-193`, `WebHostTakeover.cs:78-113`), and `videoStarted`/`videoEnded` already route to `BrowserMediaSession.Shared` (`MainShellWindow.BrowserMedia.cs:122-126`). Remaining pre-load `AvatarLink` claim is covered by `#4655` (and `#4051` `avalonia-port/cloud-r72-row4-views-companion-chat-threshold` is superseded by trunk's `PlaylistAutoPlayScript` + `BrowserMediaSession.Shared`).

3. **Early DOM-parsed autoplay trigger (`DomContentLoaded` vs `NavigationFinished`)** — **TAKEN (`#4621`)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.Browser.cs:792-815` (`ArmVideoAutoPlay` races `DomContentLoaded` and `NavigationCompleted`).
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/MainShellWindow.Browser.cs:165-178` waits only on `host.NavigationFinished`.
   - **PR diff evidence**: `#4621` (`avalonia-port/cloud-r72-row7-shell-browser--autoplay-on-dom-parsed`) adds `WebHost.NavigationStarting` (`WebHost.axaml.cs:80`) and `WaitForBrowserDomAsync` (`MainShellWindow.Browser.cs:109-122`).

4. **Quiet companion asks during browser media playback/takeover** — **TAKEN (`#5942`, `#4566`)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Companion/Asks/CompanionAskService.cs:266` (`App.BrowserMedia?.IsPlaying == true || App.BrowserMedia?.IsTakeover == true`).
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/App.axaml.cs:698-706` (`BusyProbe`) omits `BrowserMediaSession.Shared.IsPlaying || IsTakeover`.
   - **PR diff evidence**: `#5942` (`avalonia-port/cloud-r72-s12-feat-companion-brain-1`) adds `BrowserMediaSession.Shared.IsPlaying || BrowserMediaSession.Shared.IsTakeover` to `App.axaml.cs:702-703`; `#4566` (`avalonia-port/cloud-r72-row7-feat-companion-brain--ask-busy-browser-media`) targets the same gate on the older branch.

5. **Takeover fullscreen `fsAsk` / `fsDenied` gesture retry & WebKitGTK fallback** — **TAKEN (`#5905`)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.Browser.cs:934-946, 1173-1190`.
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Controls/WebHostTakeover.cs:62-70`, `MainShellWindow.BrowserMedia.cs:128` (logs `fsDenied` only).
   - **PR diff evidence**: `#5905` (`avalonia-port/cloud-r72-s19-takeover-fullscreen`) adds `fsAsk`, `FullscreenRecheckScript`, `FullscreenFallbackScript`, and Windows DevTools gesture retry.

6. **Duplicate `views-companion-chat-threshold` ledger rows (lines 343, 349, 356)** — **TAKEN (`#3433`)**
   - **PR diff evidence**: `#3433` (`avalonia-port/cloud-r72-parity-dedupe`) consolidates the 3 rows into 1.

---

#### 4. `SKIPPED` Owner-Area Gaps

None within `views-companion-chat-threshold`.

---

#### 5. `FREE` Candidates

**None within `views-companion-chat-threshold`.**

*(Cross-row note: `CCP.Avalonia/Views/Controls/Companion/V2/ConversationPageVm.cs:198-201` calling `ExternalOpener.Open` instead of `CompanionLinkLauncher.OpenAsync` is already captured and verified as FREE #1 under `feat-companion-ai-cloud-chat`.)*


---

## Row 14: `views-tab-available-subjects`

### Parity Scout Report: `views-tab-available-subjects`

- **Lane**: `agy3-scout4` (read-only audit, 2026-11-29)
- **WPF spec ref**: `origin/main` @ `3e548931e9b4a8315efaa509e1ff16026adb3c36`
- **Avalonia target ref**: `agy/base` @ `ab1886865dc0654fd70e156242bf79562fd8ac83`

---

#### 1. Ledger Summary (`docs/avalonia-parity.html` on `agy/base`)

Two duplicate `<tr>` rows exist on `agy/base` (deduplication is open in `#3433`):

| Occurrence | Line | Status | WPF Reference | Avalonia Counterpart | Key Notes |
|---|---:|---|---|---|---|
| #1 | `docs/avalonia-parity.html:393` | `stub` | `ConditioningControlPanel/Views/Tabs/AvailableSubjectsTabView.xaml`, `.xaml.cs` | `CCP.Avalonia/Views/Tabs/AvailableSubjectsTabView.axaml`, `.axaml.cs` | Cumulative restack ledger: `LobbyPoll` + `RemoteLobbyApi` (`CCP.Core/Services/Lobby/LobbyPoll.cs`, `RemoteLobbyApi.cs`), `RemoteDirectoryClaimClient` + merged-account recovery, `LobbyGlass`/`LobbyRim` pills & cards, hover sheen/pink rim/150 ms lift sharing pop scale + ring isolation (`LobbyHoverTests`), Remote row Join claim/open/refresh (`PressRemoteRow`). Notes Goon host/join doors remain disabled (`#4693`) pending Goon host. |
| #2 | `docs/avalonia-parity.html:411` | `stub` | `ConditioningControlPanel/Views/Tabs/AvailableSubjectsTabView.xaml`, `.xaml.cs` | `CCP.Avalonia/Views/Tabs/AvailableSubjectsTabView.axaml`, `.axaml.cs` | Older reconcile copy: notes Lobby main-sync folds (`LobbyModel`, `LobbyService`, `MainWindow.Lobby.cs`, `LobbyRowView`, 3 columns, `lobby_remote.png`), Fluent icon decision (`fluent-icons 2026-10-10`), shared section palette (`TabSwitchPaletteTests`). Several "missing" items in this older copy (polling, Remote claim/join, host gate paint, hover lift) are now landed on `agy/base`. |

---

#### 2. Runtime Hooks & Wiring Checked

##### WPF (`origin/main`)
- **`App.xaml.cs:707-709,2647-2648`**: Constructs single app-wide `App.AvailableSubjects` (`AvailableSubjectsService`) and `App.Lobby` (`Services.Lobby.LobbyService`), shared across `MainWindow`, `LauncherWindow.Lobby.cs`, and `LiveProvider`. No Lobby-specific `RegisterClassHandler` entries (`App.xaml.cs:1518,2117` are ComboBox/Window generic handlers).
- **`MainWindow.SocialTabs.cs:23`**: Startup calls `HookLobbyBadge()` (`MainWindow.Lobby.cs:43-72`), binding `IsVisibleChanged`, `StateChanged`, and `Closed` to acquire/release a **slow 2-minute** `App.Lobby.WatchBadge()` lease while visible and not minimized, updating `NavBadges.Set(NavSections.Social, snap.OpenCount)`.
- **`MainWindow.TabNavigation.cs:387,391-392,663-669`**: `ShowTab` collapses `AvailableSubjectsTab`, calls `App.AvailableSubjects?.StopPolling()` + `LeaveLobbyTab()`, and on `case "availablesubjects"` shows/animates the tab and calls `EnterLobbyTab()` (`MainWindow.Lobby.cs:83-89`: hooks `App.Lobby.Changed`, paints `App.Lobby.Snapshot`, acquires full-pace `App.Lobby.Watch()` lease).
- **`MainWindow.Patreon.cs:483` -> `MainWindow.Lobby.cs:107-111`**: Tier/account changes call `RefreshBecomeASubjectCta()` -> `PaintLobbyHostBar(CurrentLobbyGates())`.
- **`AvailableSubjectsTabView.xaml.cs:14-16,60-91`**: `IsVisibleChanged` -> `mw.OnAvailableSubjectsTabVisibilityChanged(IsVisible)` (`MainWindow.SubjectsFx.cs:45-130`: registers `SubjectsAmbientFx` fog drift with `RegisterTabFx("availablesubjects", canvas)`, staggers `AvailableSubjectsList` cards); `SizeChanged` -> `SetNarrow(IsNarrowWidth(...))`; `MouseEnter`/`MouseLeave` -> `MotionFx.HoverLift`; button clicks forward to `MainWindow.OnLobbyRowClick` and `MainWindow.LobbyHost`.
- **`MainWindow.Lobby.cs:127-238`**: `PaintLobbyInto` binds 3 `LobbyRowView` lists, counts, empty states, narrow tab labels, error banner, host locks/opacities, first-fill stagger (`MotionFx.StaggerIn`), and subsequent new-row pop (`BackEase 0.5`, 320 ms) + pink ring (`520 ms`, `MotionFx.AllowParticles`).
- **`Services/Lobby/LobbyService.cs:58-252`**: Full `Watch()` (10 s base, 10->60 s backoff, resets race tier-lock hold on first full watcher) vs slow `WatchBadge()` (2 min `LobbyPollPlan.Badge`, immediate fetch only when `BadgeWantsRoundNow` is true, downgrades to 2 min when last full lease drops while badge lease remains); `SafeRace()` caches `RaceOpenReply.TierLocked` for `LobbyPollPlan.TierLockHold` (30 min).
- **Panic / Lockdown / Leash**: `MainWindow.Lobby.cs` has no separate panic hook (Lockdown blocks tab nav; `ClaimRemoteSubjectAsync` at `MainWindow.RemoteControl.cs:499-513` has no cancellation token; `LauncherWindow.Lobby.cs:260,264` checks `LeashBlocksGames`). `MainWindow.SubjectsFx.cs:136` (`OnSubjectConnectPress`) has 0 callers on `origin/main`.

##### Avalonia (`agy/base`)
- **View & visual parity already landed**: `AvailableSubjectsTabView.axaml:1-184`, `.axaml.cs:1-330`, `.Fx.cs:1-218` match WPF's 3-column layout, responsive `< 900` px tab switcher (`LobbyPageRules`), `LobbyGlass`/`LobbyRim` gradients, depth paint (`DepthWellFloorBrush`, `DepthPressedBevel`, `CardShadow`, `CardRim`, `ButtonBevel`, `ButtonSheen`), game art + host look (`FaceBrush`, `FrameArt`, `FrameSize`/`FrameMargin`, all 4 `Assets/features/*.png` present), diagonal hover sheen + pink rim + 150 ms hover lift sharing pop scale + Motion Off snap (`LobbyHoverTests.cs`), first-fill 3-column stagger + new-row pop & pink ring (`AvailableSubjectsTabView.Fx.cs:56-102,182-195`), Fluent `LockClosed` icons (`fluent-icons 2026-10-10` decision).
- **Live actions already landed**:
  - Chess Host (`BtnHostChess`/`BtnEmptyHostChess` -> `GameWindow.OpenChessLobby("host")`, `AvailableSubjectsTabView.axaml.cs:183-188`, `GameWindow.Lobby.cs:8-35`).
  - Chess Join & Watch/Spectate (`BtnLobbyRow_Click` -> `GameWindow.OpenChessLobby("join"|"spectate", key)`, `AvailableSubjectsTabView.axaml.cs:190-199`, `GameWindow.Lobby.cs:8-35`, `GameWindow.Pbp.cs:267,280`).
  - Race Join (`PressRaceRow` -> `RaceJoinLink.IsRoomId` -> `GameWindow.LaunchFriendRace`, `AvailableSubjectsTabView.axaml.cs:33,193,202-213`, `GameWindow.cs:112-121`).
  - Remote Join/Claim (`PressRemoteRow` -> `RemoteDirectoryClaimClient`, button disabled while claiming, opens returned URL, refreshes roster on `Success`/`Conflict`, merged-account recovery, `AvailableSubjectsTabView.axaml.cs:217-250`, `CCP.Core/Services/Lobby/RemoteDirectoryClaimClient.cs:23-65`).
  - Remote Host (`BtnBecomeASubject_Click` -> sign-in -> `TierGate.RequiresPremium(..., "remote")` -> `ShowTab("remotecontrol")`, `AvailableSubjectsTabView.axaml.cs:252-259`).
- **Shell wiring already landed**:
  - `MainShellWindow.TabNavigation.cs:94` maps `"availablesubjects"` -> `AvailableSubjectsTab`.
  - `MainShellWindow.AmbientFx.cs:66` + `MainShellWindow.SubjectsFx.cs:36-50` register `SubjectsAmbientFx` with `RegisterTabFx("availablesubjects", canvas)`.
  - `MainShellWindow.Patreon.cs:36` calls `AvailableSubjectsTab?.Repaint()` on every `RefreshEntitlementVeils()` (login/logout/tier/daily-free changes).
  - `AvailableSubjectsTabView.axaml.cs:55-73` manages visibility-driven `Repaint()` and `_lease = _lobby.Watch()`, plus `Unloaded` cleanup.
  - `LauncherWindow.Lobby.cs:164-183` + `PanicSurfaces.cs:207` + `LauncherWindow.Veil.cs:86` cancel launcher Remote claims and close the dropdown on panic/Lockdown.
- **Note on superseded open PRs**: `#4131` (first-fill stagger), `#4345` (chess hosting), `#4346` (launcher/Pbp/Glassroad lobby join), and `#4347` (new-row pop & ring) are already superseded on `agy/base` by landed code in `AvailableSubjectsTabView.axaml.cs`, `AvailableSubjectsTabView.Fx.cs`, `GameWindow.Lobby.cs`, and `LauncherWindow.Lobby.cs`.

---

#### 3. `TAKEN` / Upstream-Blocked Gaps

1. **Shared app-level Lobby feed (`App.Lobby`) & Shell Social rail badge lease (`HookLobbyBadge` / `NavBadges.Set(NavSections.Social, ...)`)** — **TAKEN (`#5395`, `#5122`, `#4279`, `#3514`, `#4046`, `#5437`)**
   - **WPF (`origin/main`)**: `App.xaml.cs:709,2648`, `MainWindow.SocialTabs.cs:23`, `MainWindow.Lobby.cs:39-104`, `MainWindow.TabNavigation.cs:392,669`.
   - **Avalonia (`agy/base`)**: `AvailableSubjectsTabView.axaml.cs:58-61,71,75-85` and `LauncherWindow.Lobby.cs:24,42-46` each create a separate `LobbyPoll`; `MainShellWindow.NavRail.cs:11-12` has no Lobby producer feeding `NavBadges.Set(NavSections.Social, ...)`.
   - **Open PR diff evidence**:
     - `#5395` (`avalonia-port/cloud-r72-s9-shell-nav-rail-1` -> `port/7.2`): adds `AvailableSubjectsTabView.SharedLobby()`, shares it with `LauncherWindow.Lobby.cs`, and adds `CCP.Avalonia/Views/Windows/MainShellWindow.LobbyBadge.cs` (`HookLobbyBadge`, `SyncLobbyBadgeLease`, `NavBadges.Set(NavSections.Social, snapshot.OpenCount)`).
     - `#5122` (`avalonia-port/cloud-r72-row8-shell-nav-rail--shell-lobby-badge-lease`): adds `MainShellWindow.LobbyBadge.cs` wired into `MainShellWindow.NavRail.cs:98` using `LobbyHead.Service` (from `#4279`).
     - `#4279` (`avalonia-port/cloud-r72-row6-feat-friends-open-tables--launcher-lobby-chip` -> `port/7.2`): adds `CCP.Avalonia/Platform/LobbyHead.cs` shared feed and updates `AvailableSubjectsTabView.axaml.cs` to share it.
     - `#3514` (`avalonia-port/cloud-r72-pb-fin4-views-tab-available-subjects`): adds `Platform/LobbyHead.cs` + `MainShellWindow.Lobby.cs` (`HookLobbyBadge`) + `App.axaml.cs` `LobbyHead.Stop()` on exit.
     - `#4046` (`avalonia-port/cloud-r72-row4-shell-tab-navigation`): adds `Platform/LobbyService.cs` + `MainShellWindow.Lobby.cs` (`EnterLobbyTab`/`LeaveLobbyTab`/`SyncLobbyBadge`) + `MainShellWindow.TabNavigation.cs` hooks.
     - `#5437` (`avalonia-port/cloud-r72-s9-win-launcher-1` -> `port/7.2`): feeds `NavBadges.Set`/`MarkSeen` from `LauncherWindow.Lobby.cs`.

2. **Account-switch stale snapshot guard in `LobbyPoll` (`SnapshotIsCurrent`)** — **TAKEN (`#4279`)**
   - **WPF (`origin/main`)**: `Services/Friends/FriendsService.cs` clears snapshot on account switch; `LobbyService` merges fresh per-account reads.
   - **Avalonia (`agy/base`)**: `CCP.Core/Services/Lobby/LobbyPoll.cs:23,85` clears on sign-out during a round, but does not tag `Snapshot` by account ID across an A->B account switch.
   - **Open PR diff evidence**: `#4279` (`CCP.Core/Services/Lobby/LobbyPoll.cs`, `CCP.Core/Services/Friends/FriendsService.cs`, `CCP.Avalonia/Views/Tabs/AvailableSubjectsTabView.axaml.cs`, `Tests/CCP.Core.Tests/LobbyAccountSwitchTests.cs`) adds `_account` / `SnapshotIsCurrent` and `FriendsService.SnapshotAccount`.

3. **Goon Game doors in Lobby (`BtnHostGoon`, `BtnEmptyHostGoon`, and Goon row Join)** — **TAKEN / BLOCKED UPSTREAM (`#5489`, `#5743`; documented in `#5864`, `#5872`)**
   - **WPF (`origin/main`)**: `AvailableSubjectsTabView.xaml:255-256,304-305`, `AvailableSubjectsTabView.xaml.cs:83-86`, `MainWindow.Lobby.cs:265-267,300-303`, `Services/GoonGame/GoonHostService.cs:151,223`.
   - **Avalonia (`agy/base`)**: `AvailableSubjectsTabView.axaml:127,153` keep `BtnHostGoon`/`BtnEmptyHostGoon` disabled (`IsEnabled="False"`), and `AvailableSubjectsTabView.axaml.cs:195,304` (`LobbyCardView.DoorAvailable`) keeps Goon row Join disabled because `CCP.Avalonia/Views/Games/GameWindow.cs:73,79` declares `static partial void RegisterGoon(...)` with no implementation on `agy/base`.
   - **Open PR diff evidence**: `#5489` (`avalonia-port/cloud-r72-s9-views-tab-play-2`) implements `RegisterGoon` in `GameWindow.Goon.cs` for offline practice only (leaves `net-post` offline and `joinCode` empty); `#5743` (`avalonia-port/cloud-r72-s10-goon-media`) adds Goon media/relay on top of `#5489` while still lacking `joinCode`/`autoHost` handoff (tracked in `#5864`/`#5872`). Enabling Goon Lobby buttons before the Goon host + `autoHost`/`joinCode` handoff lands would violate `#4693` (no dead buttons).

4. **Duplicate ledger rows for `views-tab-available-subjects`** — **TAKEN (`#3433`)**
   - **Avalonia (`agy/base`)**: `docs/avalonia-parity.html:393,411`.
   - **Open PR diff evidence**: `#3433` (`avalonia-port/cloud-r72-parity-dedupe` -> `port/7.2`) consolidates duplicate parity rows in `docs/avalonia-parity.html`.

5. **Tab ambient FX registry proof test** — **TAKEN (`#5965`)**
   - **Avalonia (`agy/base`)**: `MainShellWindow.SubjectsFx.cs:36-50` already registers `SubjectsAmbientFx`.
   - **Open PR diff evidence**: `#5965` (`avalonia-port/s21-close-ambient-fx` -> `sync/73-linux`) adds `Tests/CCP.Avalonia.Tests/TabAmbientRegistryTests.cs` covering all registered tab ambient canvases.

---

#### 4. `SKIPPED` Owner-Area Gaps

None. (The Lobby tab touches none of Super, Brain Drain / Undertow, installer/signing/release, presets door, or pink comfort.)

---

#### 5. `FREE` Candidates

##### FREE #1 — Port WPF 7.3.0 `LobbyPoll` pacing (`WatchBadge()` slow 2-min badge lease & 30-min `TierLockHold` race-list refusal cache)

- **Title**: Port `WatchBadge()` slow 2-minute rail-badge pace and 30-minute `TierLockHold` race tier-refusal cache into Core `LobbyPoll`
- **WPF (`origin/main`)**:
  - `ConditioningControlPanel/Services/Lobby/LobbyService.cs:17-43` (pure `LobbyPollPlan` rules — already copied to Core `CCP.Core/Services/Lobby/LobbyModel.cs:13-39`).
  - `ConditioningControlPanel/Services/Lobby/LobbyService.cs:61-69,85-149,205-215`: Tracks separate `_watchers` (full-pace 10 s / 10->60 s backoff) and `_badgeWatchers` (`WatchBadge()` slow 2-minute `LobbyPollPlan.Badge` pace); exposes `IsWatched`, `BadgeOnly`, `CurrentInterval`; `WatchBadge()` only triggers an immediate round when `LobbyPollPlan.BadgeWantsRoundNow(NowMs(), _lastRoundMs)` is true; releasing the last full `Watch()` lease while a badge lease remains downgrades the timer to `LobbyPollPlan.Badge` instead of stopping it; `RunAsync()` records `_lastRoundMs` and computes the next interval with `LobbyPollPlan.Next(_interval, ok, BadgeOnly)`.
  - `ConditioningControlPanel/Services/Lobby/LobbyService.cs:104,235-252`: `SafeRace()` caches a `RaceOpenReply` with `TierLocked == true` for `LobbyPollPlan.TierLockHold` (30 minutes) so non-Prime accounts do not hammer `GET /v2/race/open` for a 403 every 10 s; taking the first full `Watch()` lease clears the cached refusal (`_raceLocked = null; _raceLockedUntilMs = 0;`) so opening the Lobby page or launcher dropdown asks the server again immediately.
  - `Tests/ConditioningControlPanel.Tests/LobbyPaceTests.cs:13-110`: Proves badge-only pace, stale-only immediate badge fetch, 30-min tier-lock hold, reset on full `Watch()`, and downgrade from full to badge-only pace.
- **Avalonia (`agy/base`)**:
  - `CCP.Core/Services/Lobby/LobbyModel.cs:13-39` already has `LobbyPollPlan.Badge`, `LobbyPollPlan.TierLockHold`, `LobbyPollPlan.Next(current, ok, badgeOnly)`, and `LobbyPollPlan.BadgeWantsRoundNow(nowMs, lastRoundMs)` ported, **with zero production callers** on `agy/base`.
  - `CCP.Core/Services/Lobby/LobbyPoll.cs:10-121` only supports full-pace `Watch()` (`:36-42`), lacks `WatchBadge()`, `_badgeWatchers`, `IsWatched`, `BadgeOnly`, `CurrentInterval`, `_lastRoundMs`, and `BadgeWantsRoundNow`; line `:97` calls `LobbyPollPlan.Next(_timer.Interval, success)` without `badgeOnly`; line `:77` invokes `_race` unconditionally every 10 s with no `TierLockHold` cache or reset on `Watch()`.
  - Confirmed **0 open PRs** implement `WatchBadge()` or `TierLockHold` in `LobbyPoll.cs` (every open badge-lease PR `#3514`, `#4046`, `#5122`, `#5395` currently calls full-pace `Watch()`, reproducing the Nov 2026 10 s proxy-cost bug that WPF 7.3.0 fixed; `#4279` only adds account-switch tracking to `LobbyPoll.cs`).
  - Adding an optional trailing `Func<long>? nowMs = null` constructor parameter (defaulting to `DateTimeOffset.UtcNow.ToUnixTimeMilliseconds`) keeps 100% source/binary compatibility with all existing callers (`AvailableSubjectsTabView.axaml.cs:78`, `LauncherWindow.Lobby.cs:24`, and all existing tests), immediately fixes the `/v2/race/open` 403 storm for `AvailableSubjectsTabView` and `LauncherWindow`, and provides `WatchBadge()` ready for the shell badge-lease PRs.
- **Files to change**:
  - `CCP.Core/Services/Lobby/LobbyPoll.cs`
  - `Tests/CCP.Core.Tests/LobbyPollTests.cs`
- **Est. lines**: `145` (~60 lines in `LobbyPoll.cs`, ~85 lines in `LobbyPollTests.cs` covering all 4 `LobbyPaceTests` service behaviors + `WatchBadge` staleness gate)
- **Safety-adjacent**: `no`


---

## Row 15: `views-tab-lockdown`

> **Verifier implementer tips (Wave 4 `_verify_wave4.md`):** PASS. For FREE #2, add `xmlns:rows` to `CCP.Avalonia/Theme/Styles.xaml` for `{x:Static rows:RowFonts.Nunito}`, and keep `Width="160"` on `CmbLockdownDuration` (WPF `rows:RowComboFit.Fit` is absent on `agy/base`).

### Parity Scout Report: `views-tab-lockdown`

- **Lane**: `agy3-scout4` (read-only)
- **Date**: 2026-11-29
- **WPF spec ref**: `origin/main` @ `3e548931e`
- **Avalonia target ref**: `agy/base` @ `ab1886865d`

---

#### 1. Ledger Summary (`docs/avalonia-parity.html` on `agy/base`)

`views-tab-lockdown` appears **2 times** on `agy/base` (duplicate row deduplication is taken by open PR `#3433`):

| Occurrence | Line | Row ID | Status | WPF Reference | Avalonia Target |
|---|---:|---|---|---|---|
| 1 | 419 | `views-tab-lockdown` | `stub` | `ConditioningControlPanel/Views/Tabs/LockdownTabView.xaml`, `ConditioningControlPanel/Views/Tabs/LockdownTabView.xaml.cs` | `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml`, `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml.cs` |
| 2 | 429 | `views-tab-lockdown` | `stub` | `ConditioningControlPanel/Views/Tabs/LockdownTabView.xaml`, `ConditioningControlPanel/Views/Tabs/LockdownTabView.xaml.cs` | `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml`, `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml.cs` |

**Complementary notes across both occurrences (reconciled against live `agy/base`):**
- **Occurrence 1 (line 419, 52.8 KB)**: Covers Core `LockdownService` wiring, double-warning consent, 5-tap secret phrase + wrong-phrase tripwire, title-bar `LockdownBadge`, quest-minimum hint, `HideLockdownTimer`, Emergency Exit idle breath & shared web games host, blood-red theme + 600 ms activation flash, shell-door refusals & toggle greying (`LockdownVeilTests`, 18 rows), Wayland panic-key rebind (Decision C), startup Dose crash recovery (`LockdownDoseRecovery`), shared Core `LockdownDoseRules`, and the Dose keeper **engine-only** half (`MainShellWindow.LockdownDose.cs`, `lockdown_dose_engine_warning`). Notes remaining Dose feature selection/recovery journal/conscription bark (`#4061`).
- **Occurrence 2 (line 429, 15.8 KB)**: Duplicates earlier history and adds Emergency Exit companion barks (`EmergencyExitWindow.cs:61,134`, `EmergencyExitBarkTests.cs`) plus the blocked note on the post-conscription `PulseEdges(0.8)` call (`LockdownDoseKeeper.cs:385`, blocked on `#4061` conscription).
- **Stale ledger notes verified already live on `agy/base`**: Possession director, rung readout (`TxtPossessionRung`, `PossessionPips`), first-run rules Inbox + bark (`MainShellWindow.Possession.cs:511-645`), Full Doki dialog effects (`DokiDialogEffect`, `DeleteDialogEffect`, `PossessionAvaloniaHead.HasFullDokiEffects()`), CC Labs button greying (`MainShellWindow.Lockdown.cs:76`), and side/hero/EE artwork (`LockdownTabView.axaml.cs:105-113`) are all already landed on `agy/base`.

---

#### 2. Runtime Hooks Checked (WPF `origin/main` vs Avalonia `agy/base`)

| Runtime Hook / Surface | WPF (`origin/main` @ `3e548931e`) | Avalonia (`agy/base` @ `ab1886865d`) | Status |
|---|---|---|---|
| Startup recovery & service init | `App.xaml.cs:2823,2839,2852-2857`: `LockdownService.RecoverIfNeeded()`, `Lockdown = new LockdownService()`, `LockdownDoseKeeper.RecoverIfNeeded()`, `LockdownDose.Install()`, `Quests.TrackLockdownCompleted(Lockdown.LastActiveDuration)`, `LauncherBoot.PanelStartsHidden(..., Lockdown.IsActive)` (`:3047`) | `App.axaml.cs:1157-1180,1732`: `LockdownService.RecoverIfNeeded()`, `LockdownDoseRecovery.RecoverIfNeeded()`, `LockdownService.Current = new LockdownService()`, `Quests.TrackLockdownCompleted(...)`, `LauncherBoot.PanelStartsHidden(...)`; `MainShellWindow.axaml.cs:162-163` runs `InitializeLockdownGreys()` & `InitializeLockdownDoseEngine()` | Parity (Dose conscription/journal part taken by `#4061`) |
| `LockdownTabView` lifecycle (`Loaded` / `IsVisibleChanged` / mod art) | `LockdownTabView.xaml.cs:30-31` re-reads settings on `Loaded` + `IsVisibleChanged`; `MainWindow.xaml.cs:2972` updates `ImgLockdownFeature` per mod | `LockdownTabView.axaml.cs:63-85,102-113`: `AttachedToVisualTree` / `DetachedFromVisualTree` / `PropertyChanged(IsVisible)` reload settings, refresh mod art (`ModArt.TryLoad("lockdown_icon.png")`), track host `WindowState` for EE breath | Parity |
| Possession host, rung readout, timer restart, first-run rules | `MainWindow.Lab.cs:42,688-690,720,884-1055,1104-1142` | `MainShellWindow.Possession.cs:79-108,511-645` (`HookPossessionLockdown`, `HookPossessionReadout`, `UpdatePossessionReadout`, `ShowPossessionRulesIfFirstTime`); `PossessionDirector.OnTimerRestarted` (`CCP.Core/Services/Possession/PossessionDirector.cs:747-763`) resets rung to `Settle` & raises `RungChanged`; `LockdownTabView.axaml.cs:94` & `MainShellWindow.Lockdown.cs:88,95` repaint page & badge clocks on `TimerRestarted` | Parity |
| Possession off-limits / `Exclude` on exit controls | `LockdownTabView.xaml:456,553` sets `poss:Possession.Exclude="True"` on `BtnEmergencyExit` and `TxtLockdownExit`; `MainWindow.xaml:331` excludes `LockdownBadge` | `MainShellWindow.axaml:408` sets `poss:PossessionTree.Exclude="True"` on `LockdownBadge`, **but `LockdownTabView.axaml:495,584` OMITS `poss:PossessionTree.Exclude="True"` on `BtnEmergencyExit` and `TxtLockdownExit`** (`PossessionPointer.Interesting` at `PossessionPointer.cs:93-96` only checks `PossessionTree.GetExclude`, not reserved names!) | **GAP → FREE #1 (safety-adjacent)** |
| Code-set Lockdown theme, flash, pulse & side art | `MainWindow.Lab.cs:1151-1290` (`ApplyLockdownTheme`, `RestoreLockdownTheme`, `PlayLockdownActivationAnimation`); `MainWindow.Animations.cs:83-113` (`StartLockdownPulse`/`StopLockdownPulse`) | `MainShellWindow.Lockdown.cs:122-217` (Animation-priority overrides + resource swap; `TxtPlayerTitle`/`LevelChip`/`XPBar`/`TxtBannerPrimary`/`TxtBannerSecondary` bind `DynamicResource PinkBrush`/`PinkButtonHoveredBrush` in `MainShellWindow.axaml:893,970,992,1708,1734`), `LockdownTabView.axaml.cs:317-328` (card crimson), `MainShellWindow.Animations.cs:44-110` + `MainShellWindow.AmbientFx.cs:88` | Parity |
| Shell doors, safeties, close/minimize/stop/panic/Win32 syskeys | `MainWindow.Lab.cs:611-664,707-746`; `MainWindow.StartStop.cs:45-49`; `MainWindow.WindowChrome.cs:62,130-135`; `MainWindow.Settings.cs:450`; `MainWindow.TabHistory.cs:84`; `MainWindow.TabNavigation.cs:135-140,270`; `GlobalKeyboardHook.cs:157` | `MainShellWindow.Lockdown.cs:20-83,238-246`; `HoldWhileLockdown` on `VideoFeatureControl.axaml.cs:96` & `BubbleCountFeatureControl.axaml.cs:43`; `DevicesSettingsSection.axaml.cs:127` (`ChkNoPanic`); `MainShellWindow.Tray.cs:183,209,236,257,277`; `MainShellWindow.WindowChrome.cs:165`; `MainShellWindow.TabHistory.cs:74`; `MainShellWindow.VoiceCommands.cs:45,119,183`; `Win32Input.cs:38-42,114-119` (`SuppressSystemKeys` + `SystemKeyBlocked` → `EscapeKinds.SystemKey`); `RefreshEntitlementVeils` calls `RefreshLockdownGate` on every nav (`MainShellWindow.Patreon.cs:53,119`) | Parity (Games pill refusal copy taken by `#5674`) |
| Emergency Exit host, Chaster, SuperPreview, EmiDesk, Barks | `EmergencyExitHostService.cs:87-193,235-282,365-369,427-576`: tripwire, `SuperPreview.End(panic: true)`, `App.Chaster.NoteSafetyExit()`, `App.EmiDesk.Fire("emergencyExitOpened")` / `ReleaseHold`, `ActiveGifs` disabled filter, barks, verdict odds, 8 s outro failsafe | `EmergencyExitWindow.cs:36-170`: tripwire, `ChasterHead.Service?.NoteSafetyExit()` (`:48`), `SuperPreview.End(panic: true)` (`:50`), `EmergencyExitOpened`/`EmergencyExitVerdict` barks (`:61,134`), Core `EmergencyExitRules` odds/address, 8 s deadline. Missing `DisabledAssetPaths` GIF filter (`#5793`) and `EmiDesk` hold (`#5241`) | All gaps TAKEN (`#5793`, `#5241`) |
| Core Lockdown rules (`LockdownService`, holds, credit) | `LockdownService.cs`, `LockdownPanicHold.cs`, `LockdownStrictHold.cs`, `LockdownExitRule.cs`, `LockdownPauseRule.cs`, `LockdownSessionCredit.cs` | Identical in `CCP.Core/Services/...` except `StopTrace` marks in `LockdownService.Deactivate` (`#5899`) | Parity (`StopTrace` TAKEN `#5899`) |
| Readable Rows & duration picker | `LockdownTabView.xaml:10,98,178-389` (`rows:RowHue.Hue="#FF8A5C"`, `rows:RowHue.TintSliders="True"`, 10 `rows:RowLabel` rows + `OptionRow` + `RowComboBoxStyle`, plus 40/50 min lengths) | `CCP.Avalonia/Controls/Rows/{RowLabel,RowHue,OptionEmblem,RowValue}.cs` & all 8 `EmblemKind`s are already on `agy/base`, **but `LockdownTabView.axaml:146,222-428` still uses plain `TextBlock`s + fixed heights + `DarkComboBoxStyle`**; 40/50 min lengths taken by `#5651` | 40/50 min TAKEN `#5651`; Readable Rows **FREE #2** |
| Dares Lockdown stake (`DareLockdownKeeper`) | `Services/Dares/DareLockdownKeeper.cs:1-129`, `App.xaml.cs:2859-2880` | Absent on `agy/base` | TAKEN (`#5738`, `#5911`, `#5912`, `#5917`, `#5935`) |

---

#### 3. `TAKEN` Gaps (Verified Against Open PR Diffs)

1. **40 and 50 minute duration presets** — **TAKEN (#5651, `avalonia-port/cloud-r72-s19-lockdown-lengths`, base `sync/73-linux`)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Views/Tabs/LockdownTabView.xaml:193-194` (`btn_40_minutes` / `40`, `btn_50_minutes` / `50`).
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml:238-239` (jumps from `30` to `60`).
   - **PR diff evidence**: `5651.diff` adds both `<ComboBoxItem>` entries to `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml` and `DurationPickerIncludesFortyAndFiftyMinutesInOrder` to `Tests/CCP.Avalonia.Tests/LockdownTests.cs`.

2. **Games pill Lockdown refusal copy (`PanelDoorLink.LockdownLineKey`)** — **TAKEN (#5674, `avalonia-port/cloud-r72-s19-games-pill-lockdown`, base `sync/73-linux`)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/MainWindow/MainWindow.TabNavigation.cs:135-140,270` shows `Loc.Get(PanelDoorLink.LockdownLineKey)`.
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:154-156` shows the moved note instead of the Lockdown refusal copy.
   - **PR diff evidence**: `5674.diff` updates `MainShellWindow.TabNavigation.cs`, `SectionTabStrip.cs`, `MainShellWindow.SectionChrome.cs`, and `PanelDoorLinkShellTests.cs` / `OpenPageRelabelTests.cs`.

3. **Dose keeper empty-dose feature conscription, starve tripwire, recovery journal writes, exit restoration, conscription bark, and full Dose consent copy** — **TAKEN (#4061, `avalonia-port/cloud-r72-row4-views-tab-lockdown`; bark whisper-exempt companion in #5994, `avalonia-port/gap-bark`)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Haptics/LockdownDoseKeeper.cs:217-538`, `ConditioningControlPanel/MainWindow/MainWindow.Lab.cs:90-92`.
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/MainShellWindow.LockdownDose.cs:1-89` (engine-only), `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml.cs:362-363` (`lockdown_dose_engine_warning`).
   - **PR diff evidence**: `4061.diff` adds `ConscriptLockdownDose()`, `EscapeKinds.Starve`, `WriteDoseRecovery()`/`DeleteDoseRecovery()`, exit `SetWallFeature(key, false)` + `TrySaveImmediate()`, `BarkDose` (`LockdownConscript`), updated consent copy across all 10 language JSONs, and tests in `LockdownDoseEngineTests.cs`. `5994.diff` adds `"LockdownConscript"` to `BarkEngine.WhisperExemptTriggers` (`CCP.Core/Services/Bark/BarkEngine.cs:45`).
   - **Blocked follow-up note (`PulseEdges(0.8)`)**: WPF `LockdownDoseKeeper.cs:385` calls `App.Possession?.PulseEdges(0.8)` after a nonempty conscription round (`CCP.Core/Services/Possession/PossessionDirector.cs:1068-1072` already implements `PulseEdges`). Open PR `#5186` (`avalonia-port/cloud-r72-row8-views-tab-lockdown--lockdown-dose-edge-pulse`) only adds a blocker note in `docs/avalonia-parity.html` + `PortalLinuxForTests` in `MainShellWindow.PanicKey.cs` (does **not** implement the pulse). Because conscription itself does not exist on `agy/base` (owned by `#4061`), `PulseEdges(0.8)` cannot ship independently on `agy/base` and must attach once `#4061` lands or is re-cut.

4. **Emergency Exit GIF filtering (`DisabledAssetPaths`)** — **TAKEN (#5793, `avalonia-port/cloud-r72-s20-exit-gifs`, base `sync/73-linux`)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/EmergencyExit/EmergencyExitHostService.cs:365-369` (`ActiveGifs` filters disabled asset paths via `IntakeHostService`).
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/EmergencyExitWindow.cs:155-169` (`Gifs()` enumerates all `*.gif` without filtering `CoreSettings.Current.DisabledAssetPaths`).
   - **PR diff evidence**: `5793.diff` adds `EmergencyExitWindow.ActiveGifs(...)` using `IntakeRun.DisabledAssetSet`/`IsAssetActive` + `Tests/CCP.Avalonia.Tests/EmergencyExitGifTests.cs`.

5. **Emergency Exit EMI Desk safety hold (`emergencyExitOpened`)** — **TAKEN (#5241, `avalonia-port/cloud-r72-row8-views-settings-emidesk--emi-safety-holds-video-attention-exit`, base `port/7.2`)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/EmergencyExit/EmergencyExitHostService.cs:134` (`App.EmiDesk?.Fire("emergencyExitOpened", null)`) and `:559` (`App.EmiDesk?.ReleaseHold("emergencyExitOpened")`).
   - **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/EmergencyExitWindow.cs:59-61,92-98` omits both calls.
   - **PR diff evidence**: `5241.diff` adds `EmiDeskService.Instance.Fire("emergencyExitOpened")` on open and `LineEngine.ReleaseHold("emergencyExitOpened")` on close in `EmergencyExitWindow.cs` + assertions in `Tests/CCP.Avalonia.Tests/EmergencyExitBarkTests.cs`.

6. **Dares Lockdown stake keeper & Lockdown debt flow** — **TAKEN (#5738, #5911, #5912, #5917, #5935)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Dares/DareLockdownKeeper.cs:1-129`, `ConditioningControlPanel/App.xaml.cs:2859-2880`.
   - **Avalonia (`agy/base`)**: absent on `agy/base`.
   - **PR diff evidence**: `#5738` (`avalonia-port/cloud-r72-s19-dares-host`) moves `DareLockdownKeeper.cs` to `CCP.Core/Services/Dares/` + `IDareHost.cs` + `DareLockdownKeeperTests.cs`; `#5911`/`#5912`/`#5917`/`#5935` wire `App.axaml.cs`, `DareDebtCard` (Lockdown after consent), slip look, and Friends drawer Dares strip.

7. **`LockdownService.Deactivate` `StopTrace` diagnostics** — **TAKEN (#5899, `avalonia-port/main-20261128-compat`)**
   - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Haptics/LockdownService.cs:231-264` (`StopTrace` marks).
   - **Avalonia (`agy/base`)**: `CCP.Core/Services/Haptics/LockdownService.cs:233-262` omits `StopTrace`.
   - **PR diff evidence**: `5899.diff` ports `CCP.Core/Services/Diagnostics/CoreStopTrace.cs` and adds `StopTrace` marks to `CCP.Core/Services/Haptics/LockdownService.cs`.

8. **Duplicate `views-tab-lockdown` ledger row** — **TAKEN (#3433, `avalonia-port/cloud-r72-parity-dedupe`)**
   - **Avalonia (`agy/base`)**: `docs/avalonia-parity.html:419,429`.
   - **PR diff evidence**: `#3433` deduplicates `docs/avalonia-parity.html` to one row per id.

---

#### 4. `SKIPPED` Owner-Area Gaps

None. (`EmergencyExitWindow.cs:50` already calls `SuperPreview.End(panic: true)` matching WPF `EmergencyExitHostService.cs:181`; `LockdownDoseRules` already counts `"braindrain"` in Core. No other Super, Brain Drain / Undertow, installer/signing/release, presets door, or pink comfort gaps exist on `views-tab-lockdown`.)

---

#### 5. `FREE` Candidates

##### FREE #1 — Mark `BtnEmergencyExit` and `TxtLockdownExit` with `poss:PossessionTree.Exclude="True"`
- **Title**: Exclude `BtnEmergencyExit` and `TxtLockdownExit` from Possession tree & pointer tracking
- **WPF (`origin/main`)**: `ConditioningControlPanel/Views/Tabs/LockdownTabView.xaml:455-456` (`BtnEmergencyExit`) and `ConditioningControlPanel/Views/Tabs/LockdownTabView.xaml:552-553` (`TxtLockdownExit`) both set `poss:Possession.Exclude="True"`, keeping both escape controls and their entire subtrees out of Possession hover/click tracking and container enrollment (`POSSESSION.md` hard rule: exit controls are never haunted).
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml:495-501` (`BtnEmergencyExit`) and `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml:584-587` (`TxtLockdownExit`) omit `poss:PossessionTree.Exclude="True"` (unlike `LockdownBadge` at `MainShellWindow.axaml:408`). Because `PossessionPointer.Interesting` (`CCP.Avalonia/Possession/PossessionPointer.cs:86-101`) checks `PossessionTree.GetExclude(c)` at `:93` and does **not** check `PossessionOffLimits.IsReservedName`, hovering or pressing `BtnEmergencyExit` or `TxtLockdownExit` currently registers them as `Hovered`/`LastClicked` and fires `HoverChanged` into `PossessionReactive` (`CCP.Avalonia/Possession/PossessionReactive.cs:22`), and `PossessionTree.ContainsExcluded` (`CCP.Avalonia/Possession/PossessionLease.cs:166,178-185`) likewise only walks `GetExclude(c)` on descendants.
- **Files to change**:
  - `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml` (add `poss:PossessionTree.Exclude="True"` to `BtnEmergencyExit` and `TxtLockdownExit`)
  - `Tests/CCP.Avalonia.Tests/LockdownTests.cs` (TDD test: verify `PossessionTree.GetExclude` is `true`, `PossessionTree.IsOffLimits` is `true` for both controls and descendants inside `BtnEmergencyExit`, and `PossessionPointer.Interesting` returns `null` when hit-testing `BtnEmergencyExit`, its inner `TextBlock`/`Border`, and `TxtLockdownExit`)
- **Est. lines**: ~35 (2 XAML lines + ~33 test lines)
- **Safety-adjacent**: `yes (Lockdown escape controls: Emergency Exit button & secret-phrase exit TextBox must never be targeted by Possession pointer/reactive haunts)`

##### FREE #2 — Port Readable Rows (`rows:RowLabel`, burnt-orange `RowHue`, `RowComboBoxStyle`) to `LockdownTabView`
- **Title**: Port WPF Readable Rows (`782ce07b79`) to `LockdownTabView.axaml`
- **WPF (`origin/main`)**: `ConditioningControlPanel/Views/Tabs/LockdownTabView.xaml:10,98,178-389` (commit `782ce07b79`, `feat(rows): Lockdown tab rows`) sets `rows:RowHue.TintSliders="True"` on the UserControl (`:10`), `rows:RowHue.Hue="#FF8A5C"` on the outer Grid (`:98`), `Style="{StaticResource OptionRow}"` (`MinHeight="46"`, `ConditioningControlPanel/Resources/Theme/MainWindow.xaml:639-641`) on all 10 option rows, `<rows:RowLabel>` with `Emblem` (`Long`, `When`, `Persona`, `Reacts`, `Persona`, `Gentle`, `Lock`, `Safe`, `Lock`, `Random`) and `IsOn` bound to each CheckBox's `IsChecked`, and `Style="{DynamicResource RowComboBoxStyle}"` (Nunito 14 Bold, `MinHeight="28"`, `MainWindow.xaml:1454-1464`) on `CmbLockdownDuration` (`:186`, no local `FontSize`).
- **Avalonia (`agy/base`)**: All Readable Rows primitives (`CCP.Avalonia/Controls/Rows/RowLabel.cs`, `RowHue.cs`, `OptionEmblem.cs`, `RowValue.cs`, `RowFonts.Nunito`) and all 8 `EmblemKind` values (`CCP.Core/Emblems/EmblemTypes.cs:10-19`) are already landed on `agy/base`, and no open PR implements `s20-rows-tabs`. However, `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml:146,222-428` still uses plain `<TextBlock>` labels, fixed `Height="36"/"28"/"32"/"40"` grids, `DarkComboBoxStyle` with `FontSize="13"`, and no `rows:RowHue.Hue="#FF8A5C"` / `rows:RowHue.TintSliders="True"`. *(Note: coordinate rebase with open PR `#5651`, which inserts the 40/50 min `ComboBoxItem`s at lines 238-239 inside `CmbLockdownDuration`.)*
- **Files to change**:
  - `CCP.Avalonia/Theme/Styles.xaml` (add reusable `ControlTheme x:Key="RowComboBoxStyle" TargetType="ComboBox" BasedOn="{StaticResource DarkComboBoxStyle}"` with `Foreground="{DynamicResource TextLightBrush}"`, `FontFamily="{x:Static rows:RowFonts.Nunito}"`, `FontSize="14"`, `FontWeight="Bold"`, `MinHeight="28"`)
  - `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml` (add `xmlns:rows`, `rows:RowHue.TintSliders="True"`, `rows:RowHue.Hue="#FF8A5C"`, switch all 10 option rows to `MinHeight="46"` + `<rows:RowLabel>` with WPF `Emblem` and `IsOn="{Binding #Chk....IsChecked, FallbackValue=False}"`, switch `CmbLockdownDuration` to `Theme="{StaticResource RowComboBoxStyle}"` without local `FontSize="13"`, preserving all `x:Name`, `poss:PossessionTree.*`, and event handlers)
  - `Tests/CCP.Avalonia.Tests/LockdownTests.cs` (headless test verifying `RowHue.GetHue` == `#FF8A5C`, `RowHue.GetTintSliders` == `true`, all 10 `RowLabel`s present with matching `EmblemKind`s, `IsOn` tracking toggle `IsChecked`, and `CmbLockdownDuration` using Nunito 14 Bold)
- **Est. lines**: ~115 (~10 `Styles.xaml` + ~65 `LockdownTabView.axaml` + ~40 test lines)
- **Safety-adjacent**: `yes (edits LockdownTabView.axaml including the 4 Lockdown safety toggle rows ChkLockdownStrict/ChkLockdownNoPanic/ChkLockdownSysKeys/ChkLockdownDose; must preserve all x:Name bindings, handlers, and PossessionTree tags)`


---

## Row 16: `win-feature-intro`

> **Verifier implementer tip (Wave 4 `_verify_wave4.md`):** PASS. For FREE #1, capture `var shell = (Owner as MainShellWindow) ?? MainShellWindow.Current;` in `RunAction()` **before** `TryClose()` so `Owner` is not cleared before the posted callback runs.

### Parity Scout Report: `win-feature-intro`

- **Lane**: `agy3-scout4` (read-only)
- **Date**: 2026-11-29
- **WPF spec ref**: `origin/main` @ `3e548931e9b4a8315efaa509e1ff16026adb3c36`
- **Avalonia base ref**: `agy/base` @ `ab1886865dc0654fd70e156242bf79562fd8ac83`

---

#### 1. Ledger Summary

Single occurrence in `docs/avalonia-parity.html` on `agy/base` (`line 239`; confirmed via `~/lane-cache/ledger_rows.json`):

- **Row ID**: `win-feature-intro`
- **Status**: `stub`
- **WPF ref**: `ConditioningControlPanel/Windows/FeatureIntroPopup.xaml.cs:133`, `MainWindow/MainWindow.Marquee.cs:296`, `Services/Startup/StartupPresenter.cs:42`
- **Avalonia ref**: `CCP.Avalonia/Views/Windows/FeatureIntroPopup.axaml.cs:174`, `MainShellWindow.UpgradeIntro.cs:22`, `MainShellWindow.Patreon.cs:270`
- **Ledger notes summary** (11,090 chars; many historical "Missing:" entries are **stale** vs live `agy/base` — verified below):
  - Notes claim missing: WPF release notes provider, remote-media empty-assets offer/callers (including wallpaper and first-run assets prompt), visible armed `descent-vat` trigger, `possession` rules card/bark, immediate premium-rise card/fanfare, `FirstShowService` suppression.
  - **Live `agy/base` reconciliation (already landed on `ab1886865d`)**:
    - Release notes provider is wired (`CCP.Avalonia/App.axaml.cs:912` -> `CCP.Core/ReleaseNotes.cs:6`, currently v7.4.1).
    - `remotemedia` consent caller (`CCP.Avalonia/Views/Tabs/AssetsTabView.MediaPicker.cs:210`), `flashes` (`CCP.Avalonia/Views/Overlays/FlashOverlay.cs:133`), `videos` (`CCP.Avalonia/Views/Overlays/MandatoryVideoOverlay.cs:1432`), `wallpaper` (`CCP.Avalonia/Platform/DesktopWallpaper.cs:114`), and `custom-assets-path-missing` (`CCP.Avalonia/App.axaml.cs:1923` + `MainShellWindow.axaml.cs:212`) are all live.
    - `descent-vat` armed+visible trigger is live (`CCP.Avalonia/Views/Windows/MainShellWindow.ProfileFaucet.cs:39`, invoked from `MainShellWindow.ProfileVat.cs:94,106`).
    - `possession` rules card + bark are live (`CCP.Avalonia/Views/Windows/MainShellWindow.Possession.cs:619-645`, invoked from `HookPossessionLockdown` `:527` <- `InitializePossessionHost` `:107` <- `MainShellWindow.axaml.cs:164`).
    - Immediate premium-rise celebration + profile bubble fanfare + `TierOnNoticePass` are live (`CCP.Avalonia/Views/Windows/MainShellWindow.Patreon.cs:245-346,381-409`, wired from `MainShellWindow.axaml.cs:167`).
    - `FirstShowService.IsActive` suppression is live (`CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:368`).
    - `PopupSwitches.ShippedRemoteMediaOffer = false` and `ShippedTierCelebration = false` match WPF (`ConditioningControlPanel/Services/Startup/PopupSwitches.cs:12,20` vs `CCP.Avalonia/Platform/PopupSwitches.cs:13,21`).
    - `WhatsNewDialog.UpgradeTourOffered = false` matches WPF (`ConditioningControlPanel/Dialogs/WhatsNewDialog.xaml.cs:25` vs `CCP.Avalonia/Views/Dialogs/WhatsNewDialog.axaml.cs:32`).
    - All 14 feature keys + 3 celebration keys in `FeatureIntros.All` match WPF copy verbatim (with emoji moved into Fluent `IconGlyph` per the documented 2026-10-10 fluent-icons decision).

---

#### 2. Runtime Hooks Checked

| Area | WPF (`origin/main`) | Avalonia (`agy/base`) | Verdict |
|---|---|---|---|
| `App.xaml.cs` class handlers | `App.xaml.cs:2117-2118` (`Window.LoadedEvent` -> `ApplyDarkTitleBar`, explicitly no-op on chromeless/transparent windows) | `StartupLadder` static ctor (`Platform/StartupLadder.cs:224-228`) registers `Window.WindowOpenedEvent` / `Window.WindowClosedEvent` class handlers tracking `IPassiveStartupSurface` | Equivalent / matches `StartupPresenter.PassiveWindowUp` |
| Chromeless drag & Escape | `FeatureIntroPopup.xaml:12-13`, `.xaml.cs:400-411` (`PreviewKeyDown` Escape -> `Close()`, `MouseLeftButtonDown` -> `DragMove()`) | `FeatureIntroPopup.axaml.cs:87-99` (`KeyDown` Escape -> `TryClose()`, `PointerPressed` left button -> `BeginMoveDrag(e)`) | Match |
| Code-set accent styles | `FeatureIntroPopup.xaml.cs:267-294` (`CardBorder.BorderBrush`, `TxtTitle`/`TxtRailTitle.Foreground`, `RailGlow.Fill`, `CardShadow.Color`, `RailSeam.Fill`, `BtnAction`/`BtnDismiss.Background` + `0x30` ghost) | `FeatureIntroPopup.axaml.cs:302-330` (same targets + `RailGlyph.Foreground = accent` per fluent-icons decision; `DropShadowEffect` reached via `CardBorder.Effect`) | Match |
| Bullet layout & typography | `FeatureIntroPopup.xaml.cs:301-333` (`FontSize = 15`, `LineHeight = 23`) | `FeatureIntroPopup.axaml.cs:337-370` (`FontSize = 13.5`, `LineHeight = 20`) | **Gap -> FREE #2** |
| `one-account` CTA (`OnAction`) | `FeatureIntroPopup.xaml.cs:726-730` (`BrowserLauncher.OpenUrlOrPrompt(MainWindow.WebAppUrl, "open the CC Labs web app")` + `RetireWebBannerBeat()`) | `FeatureIntroPopup.axaml.cs:757-768` discards `ExternalOpener.OpenAsync` bool (no `ShowLinkCopiedAsync` fallback when browser fails) and only checks `desktop.MainWindow` (ignores `Owner`) | **Gap -> FREE #1** |
| Shell startup / `Loaded` / `Opened` | `MainWindow.xaml.cs:643` (`ShowWhatsNewIfNeeded`), `:3974` (`CheckFirstRunAssetsPromptAsync`), `:3980` (`FlushPendingRemoteMediaOffer`), `SettingsTabView` `IsVisibleChanged` -> `OnDashboardTabVisibilityChanged` (`MainWindow.TabNavigation.cs:1039-1065`) | `MainShellWindow.FirstRun.cs:56` (`ArmUpgradeIntro` -> `Opened` -> `ShowWhatsNewIfNeeded`), `MainShellWindow.axaml.cs:164,167,212` (possession, celebration, `RemoteMediaOffer.FlushPending`), `SettingsTabView.axaml.cs:89` -> `OnDashboardTabVisibilityChanged` (`MainShellWindow.TabNavigation.cs:379-387`). Missing `CheckFirstRunAssetsPromptAsync` -> **TAKEN (#4809)** | Match except `#4809` |
| Modal & passive ladder | `Services/Startup/StartupPresenter.cs:89-608` (priority queue, `IsStartupDialogShowing`, `PresentOrInbox`, `Defer` vs `Inbox`, `PassiveWindowUp`, 1s passive watch, `Hold`/`Release`, `BeginFirstLaunchQuiet`) | `Platform/StartupLadder.cs:26-269` (same Core `StartupQueueCore` rules, `ModalSettle`/`ModalPoll`/`ModalMaxWait`, `IsStartupDialogShowing`, `RemoteMediaOffer.FlushPending()` on modal close, `CancelModal`, `CancelDeferred`) | Match (panic-flush guard **TAKEN #5973**) |
| Panic / Closing hooks | `MainWindow.xaml.cs:2096` (`PanicStopEverySurface` leaves intro cards & What's New open) | `PanicSurfaces.cs:56` (`"upgrade-intro"` -> `MainShellWindow.StopUpgradeIntroForPanic`), `MainShellWindow.UpgradeIntro.cs:27,100-110` closes `WhatsNewDialog`, cancels modal/deferred/settling. Closing live `FeatureIntroPopup`, cancelling queued CTA, cancelling queued `OnUpgradeShellOpened` post, and skipping `RemoteMediaOffer.FlushPending()` on panic-closed modal -> **TAKEN (#5973)** | Stricter than WPF; remaining panic gaps **TAKEN (#5973)** |
| Remote media dead-end hooks | `App.xaml.cs:244,287-370` (`UsesRemoteMedia` gate), `FlashService.cs:976`, `VideoService.cs:2604`, `WallpaperService.cs:203`, `MainWindow.xaml.cs:4224`, `MainWindow.Assets.cs:2434-2474` | `Platform/RemoteMediaOffer.cs:19-90`, `FlashOverlay.cs:133`, `MandatoryVideoOverlay.cs:1432`, `DesktopWallpaper.cs:114`, `App.axaml.cs:1923`, `AssetsTabView.MediaPicker.cs:187-219`. `UsesRemoteMedia` + live-chip consent **TAKEN (#5906)**; Scrolller consent copy **TAKEN (#5899)**; `first-run-assets-prompt` **TAKEN (#4809)** | All gaps **TAKEN** |

---

#### 3. `TAKEN` Gaps

1. **Panic closes live `FeatureIntroPopup` cards, drops queued CTA / `OnUpgradeShellOpened` post, and suppresses post-panic `RemoteMediaOffer.FlushPending()`** — **TAKEN (#5973)**
   - **PR**: `#5973` (`avalonia-port/agy-win-feature-intro` -> `sync/73-linux`)
   - **Diff evidence**:
     - `CCP.Avalonia/Views/Windows/FeatureIntroPopup.axaml.cs`: tracks `_openPopups` on `Opened`/`Closed`, closes them in `CancelPending()` and `ResetForTests()`, and guards `RunAction()` with `Platform.StartupLadder.PresentationGeneration`.
     - `CCP.Avalonia/Views/Windows/MainShellWindow.UpgradeIntro.cs`: guards `OnUpgradeShellOpened`'s posted `ShowWhatsNewIfNeeded()` with `PresentationGeneration`.
     - `CCP.Avalonia/Platform/StartupLadder.cs`: guards `RemoteMediaOffer.FlushPending()` in `PumpModalsAsync`'s `finally` with `if (generation == PresentationGeneration)`.
     - `Tests/CCP.Avalonia.Tests/FeatureIntroUpgradeTests.cs` (+107 lines, 3 regression tests) + `docs/avalonia-decisions.html`.
   - **WPF ref**: `ConditioningControlPanel/MainWindow/MainWindow.xaml.cs:2096` (stricter than WPF by owner panic rule).
   - **Avalonia base**: `CCP.Avalonia/Views/Windows/FeatureIntroPopup.axaml.cs:131-132,424-435`, `CCP.Avalonia/Views/Windows/MainShellWindow.UpgradeIntro.cs:30-34`, `CCP.Avalonia/Platform/StartupLadder.cs:109-119`.

2. **First-run assets folder prompt (`CheckFirstRunAssetsPromptAsync`) & `"first-run-assets-prompt"` remote-media offer caller** — **TAKEN (#4809)**
   - **PR**: `#4809` (`avalonia-port/cloud-r72-row7-win-feature-intro--first-run-assets-prompt-offer`)
   - **Diff evidence**:
     - Adds `CCP.Avalonia/Views/Windows/MainShellWindow.FirstRunAssetsPrompt.cs` (+91 lines: `NeedsFirstRunAssetsPrompt`, `ArmFirstRunAssetsPrompt`, `CheckFirstRunAssetsPromptAsync`, `HasAnyLocalMedia`, calls `RemoteMediaOffer.Offer("first-run-assets-prompt", this)`).
     - Modifies `CCP.Avalonia/Views/Windows/MainShellWindow.axaml.cs` (arms & awaits `CheckFirstRunAssetsPromptAsync` before `RemoteMediaOffer.FlushPending(this)`).
     - Modifies `CCP.Avalonia/Platform/RemoteMediaOffer.cs` (holds `FlushPending` while `MainShellWindow.FirstRunAssetsPromptPending`).
     - Adds 10-language `first_run_assets_title`/`first_run_assets_body` keys and `Tests/CCP.Avalonia.Tests/FirstRunAssetsPromptTests.cs` (+307 lines).
   - **WPF ref**: `ConditioningControlPanel/MainWindow/MainWindow.xaml.cs:3974,3980,4143-4240`.
   - **Avalonia base**: `CCP.Avalonia/Views/Windows/MainShellWindow.axaml.cs:212` (only calls `OnceOpened(() => Platform.RemoteMediaOffer.FlushPending(this))`, no first-run assets prompt).

3. **`RemoteMediaOffer.Offer` checks `UsesRemoteMedia` instead of `MediaSource == "local"`, and Assets live-chip consent asks & triggers `MaybeShowFeatureIntro("remotemedia")`** — **TAKEN (#5906)**
   - **PR**: `#5906` (`avalonia-port/cloud-r72-s21-fresh-install-media` -> `avalonia-port/main-20261128-compat`)
   - **Diff evidence**:
     - `CCP.Avalonia/Platform/RemoteMediaOffer.cs`: replaces both `!string.Equals(CoreSettings.Current.MediaSource, "local", ...)` checks (`:63`, `:79`) with `if (CoreSettings.Current.UsesRemoteMedia) return;`.
     - `CCP.Avalonia/Views/Tabs/AssetsTabView.MediaPicker.cs`: allows clicking the already-selected `"mixed"`/`"remote"` chip when `!s.HasRemoteMediaConsent` to prompt consent and call `MaybeShowFeatureIntro("remotemedia")`.
     - `CCP.Avalonia/Views/Windows/FirstRunWizard.axaml.cs`: defaults fresh installs to `"mixed"`.
     - `Tests/CCP.Avalonia.Tests/RemoteMediaOfferModalTests.cs`, `AssetsMediaPickerTests.cs`, `FreshInstallMediaTests.cs`.
   - **WPF ref**: `ConditioningControlPanel/App.xaml.cs:298-301`, `ConditioningControlPanel/MainWindow/MainWindow.Assets.cs:2434-2448,2473`.
   - **Avalonia base**: `CCP.Avalonia/Platform/RemoteMediaOffer.cs:63,79`, `CCP.Avalonia/Views/Tabs/AssetsTabView.MediaPicker.cs:195-211`.

4. **Shared Scrolller consent copy (`RemoteMediaConsentCopy`) used by `AskRemoteMediaConsentAsync` ahead of `MaybeShowFeatureIntro("remotemedia")`** — **TAKEN (#5899)**
   - **PR**: `#5899` (`avalonia-port/main-20261128-compat`)
   - **Diff evidence**: moves `RemoteMediaConsentCopy.cs` into `CCP.Core/Services/Fyp/Online/` and updates `CCP.Avalonia/Views/Tabs/AssetsTabView.MediaPicker.cs` to read it instead of the inline `"Use Reddit media?"` strings.
   - **WPF ref**: `ConditioningControlPanel/MainWindow/MainWindow.Assets.cs:2464-2466`.
   - **Avalonia base**: `CCP.Avalonia/Views/Tabs/AssetsTabView.MediaPicker.cs:233-240`.

*(Note on other open PRs checked: `#3954` was an older pre-7.2 branch wiring `RemoteMediaOffer` into `MandatoryVideoOverlay.ShowNoVideos`, which is already superseded on `agy/base` at `MandatoryVideoOverlay.cs:1432`; `#4769` is a recut of remote video pool / Scrolller credit cards only and does not touch `FeatureIntroPopup` or `RemoteMediaOffer`; `#3433` deduplicates `docs/avalonia-parity.html` rows.)*

---

#### 4. `SKIPPED` Owner-Area Gaps

- **`ReleaseNotes.Current` version content (v7.4.1 -> v7.4.2)** — **SKIPPED (owner area: release path / version bump)**
  - **WPF (`origin/main`)**: `ConditioningControlPanel/Services/Update/UpdateService.cs:23,29-57` (`AppVersion = "7.4.2"`, `CurrentPatchNotes` for v7.4.2).
  - **Avalonia (`agy/base`)**: `CCP.Core/ReleaseNotes.cs:6-68` (`Current` for v7.4.1; wired via `CCP.Avalonia/App.axaml.cs:912`). Updated with `Version.props` at release time (and `#5899` handles 7.4.2 packaging).

*(Non-gap / dead code intentionally not emitted per `ponytail`: `WhatsNewDialog.axaml.cs:63-66` hardcodes fallback `"Show me around (60s)"` instead of WPF `WhatsNewDialog.xaml.cs:49-59` `Loc.Get("wb_tour")`, but `UpgradeTourOffered = false` on both heads so the tour button is permanently retired and unreachable.)*

---

#### 5. `FREE` Candidates

##### FREE #1 — `one-account` intro CTA: fall back to `ShowLinkCopiedAsync` when no browser handles the URL

- **Title**: Route `FeatureIntroPopup` `"one-account"` CTA through `MainShellWindow.OpenPlayWebApp` for no-browser fallback parity
- **WPF (`origin/main`)**: `ConditioningControlPanel/Windows/FeatureIntroPopup.xaml.cs:723-730` + `ConditioningControlPanel/Helpers/BrowserLauncher.cs:62-82`. Clicking `"Open the web app"` calls `Helpers.BrowserLauncher.OpenUrlOrPrompt(MainWindow.WebAppUrl, "open the CC Labs web app")` (which copies the URL to clipboard and shows an info dialog if every browser launch strategy fails) and calls `RetireWebBannerBeat()`.
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/FeatureIntroPopup.axaml.cs:757-768` discards the `Task<bool>` returned by `Platform.ExternalOpener.OpenAsync(shell, "https://app.cclabs.app")`, so machines with no default browser silently see nothing instead of the link-copied fallback dialog. It also resolves `shell` only via `IClassicDesktopStyleApplicationLifetime.MainWindow` rather than falling back to the popup's `Owner` (`MainShellWindow`), whereas `MainShellWindow.OpenPlayWebApp()` (`CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:396-409`) already implements the exact WPF fallback (`OpenWebAppLink` -> `MessageDialog.ShowLinkCopiedAsync(this, url, "open the CC Labs web app")` -> `RetireWebBannerBeat()`) with a clean `OpenWebAppLink` test seam.
  - **Minimal ponytail design**: Keep `FeatureIntroContent.OnAction` (`Action?`) unchanged (zero break to existing callers or PR `#5973`'s panic test). Capture `var shell = (Owner as MainShellWindow) ?? MainShellWindow.Current;` in `RunAction()` (or add optional `Action<MainShellWindow?>? OnShellAction` alongside `OnAction`, used by `"one-account"` to call `shell.OpenPlayWebApp()` when `shell != null`, falling back to `ExternalOpener.OpenAsync(null, "https://app.cclabs.app")` when `shell == null`).
- **Files to change**:
  - `CCP.Avalonia/Views/Windows/FeatureIntroPopup.axaml.cs`
  - `Tests/CCP.Avalonia.Tests/FeatureIntroWiringTests.cs` (TDD test clicking `BtnAction` on `"one-account"` with `MainShellWindow.OpenWebAppLink` returning `false` -> asserts `MessageDialog` with `"https://app.cclabs.app"` opens and `WebBannerSeenKey` retires on close, plus positive control returning `true` -> no dialog and beat retired)
- **Est. lines**: 65
- **Safety-adjacent**: `no`

---

##### FREE #2 — `FeatureIntroPopup.BuildBullets` body typography parity (`FontSize = 15`, `LineHeight = 23`)

- **Title**: Match WPF `FeatureIntroPopup` bullet body typography (`FontSize = 15`, `LineHeight = 23`)
- **WPF (`origin/main`)**: `ConditioningControlPanel/Windows/FeatureIntroPopup.xaml.cs:320-327` builds each bullet's `TextBlock` with `FontSize = 15`, `TextWrapping = TextWrapping.Wrap`, `LineHeight = 23` (updated in WPF's readability pass; every other text element on the card — title 23, tagline 14/21, footer 13/18, rail title 14, buttons 14 — already matches).
- **Avalonia (`agy/base`)**: `CCP.Avalonia/Views/Windows/FeatureIntroPopup.axaml.cs:357-364` still builds each bullet's `TextBlock` with the pre-readability values `FontSize = 13.5` and `LineHeight = 20`. No test or decision pins `13.5`/`20` on `FeatureIntroPopup`, and `LongLockdownCardKeepsItsDismissButtonReachable` (`Tests/CCP.Avalonia.Tests/FeatureIntroWiringTests.cs:176-194`) already verifies the `ScrollViewer` keeps `BtnDismiss` reachable at `Height = 400`.
- **Files to change**:
  - `CCP.Avalonia/Views/Windows/FeatureIntroPopup.axaml.cs`
  - `Tests/CCP.Avalonia.Tests/FeatureIntroWiringTests.cs` (assert bullet `TextBlock` `FontSize == 15` and `LineHeight == 23` on a rendered intro card)
- **Est. lines**: 25
- **Safety-adjacent**: `no`


---

## Master Table of Verified `FREE` Candidates (41 Total)

| # | Row | Title | WPF `file:line` (`origin/main`) | Avalonia `file:line` (`agy/base`) | Files to Change | Est. Lines | Safety-Adjacent |
|---|---|---|---|---|---|---:|---|
| 1 | `chaos-dvd-overlay` | Forward `topmost: w.Topmost` in `ChaosDvdOverlay.PrepareWindow` so `ChaosPinOnTop = false` is honoured on Windows | `ConditioningControlPanel/Chaos/ChaosDvdOverlay.cs:164,473-486`; `ChaosDvdHostOverlay.cs:112,128-138`; `ChaosWindowZ.cs:31-35,47-53` | `CCP.Avalonia/Views/Chaos/ChaosDvdOverlay.cs:36-37,148,192`; `Platform/X11Overlay.cs:346`; `Platform/Win32Overlay.cs:235-241` | `CCP.Avalonia/Views/Chaos/ChaosDvdOverlay.cs`, `Tests/CCP.Avalonia.Tests/ChaosDvdOverlayTests.cs` | 45 | no |
| 2 | `chaos-dvd-overlay` | Include `LogoWindows` alongside `_window` in `ChaosDvdOverlay.Windows` for Spanker shared-host re-stacking above video | `ConditioningControlPanel/Chaos/ChaosDvdOverlay.cs:135-139,204-205`; `Services/Chaos/ChaosModeService.cs:757` | `CCP.Avalonia/Views/Chaos/ChaosDvdOverlay.cs:64,186-218`; `Views/Chaos/ChaosRunHost.cs:1114-1119` | `CCP.Avalonia/Views/Chaos/ChaosDvdOverlay.cs`, `Tests/CCP.Avalonia.Tests/ChaosDvdVideoRestackTests.cs` | 55 | no |
| 3 | `chaos-hud-window` | Restrict `ChaosHudWindow` strip expand (`Strip_Click`) and side-switch (`SideLeft_Click`/`SideRight_Click`) handlers to left mouse button | `ConditioningControlPanel/Chaos/ChaosHudWindow.xaml:151,162,167,303,308`; `ChaosHudWindow.xaml.cs:244-248,434-448` | `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml:174,185,190,305,310`; `ChaosHudWindow.axaml.cs:476-480,724-738` | `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs`, `Tests/CCP.Avalonia.Tests/ChaosHudInputTests.cs` | 60 | no |
| 4 | `chaos-hud-window` | Apply WPF `ChaosTips` 250 ms show delay and 30 s auto-dismiss to `ChaosHudWindow` hover cards | `ConditioningControlPanel/Chaos/ChaosHudWindow.xaml.cs:142-190`; `Services/Chaos/ChaosTips.cs:57-58` | `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs:245-255,376-395` | `CCP.Avalonia/Views/Chaos/ChaosHudWindow.axaml.cs`, `Tests/CCP.Avalonia.Tests/ChaosHudTooltipTests.cs` | 85 | no |
| 5 | `ctrl-ambient-fx-canvas` | Shared Skia `SKBlendMode.Plus` layer for `AuroraWash`, `FogDrift`, `GlowBreath`, `DustField`, `Embers`, `EdgeDrift`, `SheenSweep`, and `Burst` + standalone render proof | `ConditioningControlPanel/Controls/AmbientFxCanvas.cs:1199-1356` | `CCP.Avalonia/Controls/AmbientFxCanvas.cs:1175-1186,1194-1303`; `AmbientFxCanvas.Skia.cs:13-82` | `CCP.Avalonia/Controls/AmbientFxCanvas.Skia.cs`, `CCP.Avalonia/Controls/AmbientFxCanvas.cs`, `Tests/CCP.Avalonia.Tests/AmbientFxSkiaCompositingTests.cs` | 230 | no |
| 6 | `ctrl-ambient-fx-canvas` | Additive Skia (`SKBlendMode.Plus`) rendering for `VaultMotes` halo, diamond/circle core, and 4-point glint + `VaultMotes` layer guard | `ConditioningControlPanel/Controls/AmbientFxCanvas.Vault.cs:88,198-251`; `AmbientFxCanvas.cs:1226` | `CCP.Avalonia/Controls/AmbientFxCanvas.Vault.cs:128-170`; `AmbientFxCanvas.cs:1183` | `CCP.Avalonia/Controls/AmbientFxCanvas.Vault.cs`, `CCP.Avalonia/Controls/AmbientFxCanvas.cs`, `Tests/CCP.Avalonia.Tests/VaultMotesTests.cs` | 155 | no |
| 7 | `ctrl-ambient-fx-canvas` | Port `MotionFx.PanelQuiet` show stand-down, `AmbientFxConfig.RunDuringShow`, UI-thread `RaiseMotionGateChanged`, and `ChkAutoPerformance_Changed` live refresh (Part 3A — additive, before flipping `AllowAmbientLoops`) | `ConditioningControlPanel/Services/MotionFx.cs:64,75-131`; `Controls/AmbientFxCanvas.cs:198-200,768-795,863-864`; `App.xaml.cs:796,807`; `MainWindow/MainWindow.UiUpdates.cs:2536` | `CCP.Avalonia/Controls/AmbientFxCanvas.cs:40-95,808-812,1398-1400,1468-1469`; `Views/Controls/AppSettings/PerformanceSettingsSection.axaml.cs:211-217`; `Views/Windows/MainShellWindow.StartStop.cs:154-223`; `App.axaml.cs:1663-1666` | `CCP.Avalonia/Controls/AmbientFxCanvas.cs`, `CCP.Avalonia/Views/Controls/AppSettings/PerformanceSettingsSection.axaml.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.StartStop.cs`, `CCP.Avalonia/App.axaml.cs`, `Tests/CCP.Avalonia.Tests/AmbientFxPanelQuietTests.cs` | 160 | yes (touches `OnEngineStopped` invoked during panic teardown in `PanicSurfaces.cs:148`; must remain exception-safe) |
| 8 | `ctrl-ambient-fx-canvas` | Migrate all 12 non-panel show/launcher callers to `AmbientAllowedByLevel`/`ParticlesAllowedByLevel` (`RunDuringShow = true` on Launcher) and flip `Env.AllowAmbientLoops => AmbientAllowedByLevel && !PanelQuiet` (Part 3B) | `ConditioningControlPanel/Services/MotionFx.cs:88-107`; `Windows/Launcher/LauncherWindow.Fx.cs:260,268`; `RemoteHudWindow.cs:504`; `AvatarTubeWindow.DescentFuse.cs:100`; `TeaseRevealPopup.xaml.cs:105`; `TakeoverOrb.cs:332`; `FirstShowEffects.cs:162,203,249,251,313` | `CCP.Avalonia/Controls/AmbientFxCanvas.cs:1468-1469`; `Views/Windows/LauncherWindow.{Fx,BadgeMotion,Comets,Depth,Doors,Sheen,Veil}.cs`; `Views/Windows/RemoteHudWindow.cs:44`; `Views/AvatarTube/AvatarTubeWindow.DescentFuse.cs:51`; `Views/Windows/TeaseRevealPopup.axaml.cs:159`; `Controls/TakeoverOrb.cs:370`; `Views/Windows/WelcomeShow/FirstShowEffects.cs:65` | `CCP.Avalonia/Controls/AmbientFxCanvas.cs`, 7 `LauncherWindow.*.cs` files, `RemoteHudWindow.cs`, `AvatarTubeWindow.DescentFuse.cs`, `TeaseRevealPopup.axaml.cs`, `TakeoverOrb.cs`, `FirstShowEffects.cs`, `Tests/CCP.Avalonia.Tests/AmbientFxPanelQuietTests.cs` | 115 | no |
| 9 | `feat-companion-ai-cloud-chat` | Route Companion V2 `ConversationPageVm.OpenLink` through `CompanionLinkLauncher.OpenAsync` | `ConditioningControlPanel/Views/Controls/Companion/V2/ConversationPageVm.cs:225-229` | `CCP.Avalonia/Views/Controls/Companion/V2/ConversationPageVm.cs:198-201` | `CCP.Avalonia/Views/Controls/Companion/V2/ConversationPageVm.cs`, `Tests/CCP.Avalonia.Tests/ConversationPageTests.cs` | 55 | no |
| 10 | `feat-companion-ai-cloud-chat` | Unsubscribe `CoreModerationLog.Counter` cooldown handlers on `AvatarTubeWindow.OnClosed` (plus `_avatarSetsClosed` guard) | `ConditioningControlPanel/AvatarTube/AvatarTubeWindow.xaml.cs:374-394` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs:239-243,336-376` | `CCP.Avalonia/Views/AvatarTube/AvatarTubeWindow.axaml.cs`, `Tests/CCP.Avalonia.Tests/CompanionCloudModerationTests.cs` | 45 | yes (close — teardown of moderation cooldown handler & timer on closed tube) |
| 11 | `feat-leash` | Wire `LeashSound.Stamp`/`Done`/`CapReached`, gate completion/pardon/unplayable cues, and full `ReadLeashWorld` guards (reusing `StartupLadder.IsModalUp`) | `ConditioningControlPanel/Controls/Leash/LeashFx.cs:200-201,218-219,230-231`; `MainWindow/MainWindow.Leash.cs:176-179,251-252,276-278,294` | `CCP.Avalonia/Platform/LeashSound.cs:22-75`; `Views/Windows/MainShellWindow.LeashGate.cs:9,117-120,189-199,213-217,256-264`; `Platform/StartupLadder.cs:29,43` | `CCP.Avalonia/Platform/LeashSound.cs`, `CCP.Avalonia/Platform/StartupLadder.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.LeashGate.cs`, `Tests/CCP.Avalonia.Tests/LeashGateHooksTests.cs` | 115 | yes (touches `MainShellWindow.LeashGate.cs` alongside `LockdownActive` & panic snooze) |
| 12 | `feat-leash` | Add holder avatar photo, stand-up fade/thud, stamp slam & cue, and pip sparks to `LeashGateCard` | `ConditioningControlPanel/Controls/Leash/LeashGateCard.cs:29,62-65,83-95,102-122,153,287-303` | `CCP.Avalonia/Views/Controls/Leash/LeashGateCard.cs:7-8,63-64,74-105,121,126` | `CCP.Avalonia/Views/Controls/Leash/LeashGateCard.cs`, `CCP.Avalonia/Platform/LeashSound.cs`, `Tests/CCP.Avalonia.Tests/LeashGateFxTests.cs` | 230 | no |
| 13 | `feat-leash` | Port `LeashSelfCard` header details (avatar photo, `?` help, gold title, chain), waiting icons, DND lilac tint, card gradient, and fail-safe cut sparks | `ConditioningControlPanel/Controls/Leash/LeashSelfCard.cs:37,45-47,71-101,118,128,138,141-142,177-185,201-202` | `CCP.Avalonia/Views/Controls/Leash/LeashSelfCard.cs:39,45-46,55-102,183-198` | `CCP.Avalonia/Views/Controls/Leash/LeashSelfCard.cs`, `CCP.Avalonia/Views/Controls/Leash/LeashSnapCard.cs`, `Tests/CCP.Avalonia.Tests/LeashSelfCardDetailsTests.cs` | 210 | yes (sparks inside `CutAsync` alongside `CutLeashAsync`/`LeashCutSafety` Lockdown & panic-key restore) |
| 14 | `feat-leash` | Wire avatar photos on `LeashAskCard` & `LeashSnapCard`, level-up chip pop FX on `LeashAskCard`, and mint cut recap panel on `LeashSnapCard` | `ConditioningControlPanel/Controls/Leash/LeashAskCard.cs:78,231-239`; `LeashSnapCard.cs:57,68,100-113` | `CCP.Avalonia/Views/Controls/Leash/LeashAskCard.cs:62,177-181`; `LeashSnapCard.cs:5,53,59,85-89` | `CCP.Avalonia/Views/Controls/Leash/LeashAskCard.cs`, `CCP.Avalonia/Views/Controls/Leash/LeashSnapCard.cs`, `Tests/CCP.Avalonia.Tests/LeashAskSnapFxTests.cs` | 165 | no |
| 15 | `feat-leash` | Port drawn 4-step explainer art and entrance animation to leashed explainer (`LeashAskCard` & `LeashExplainWindow`) reusing `LeashHolderIntro` | `ConditioningControlPanel/Controls/Leash/Explain/LeashExplainArt.cs:19-200`; `LeashExplainCard.cs:74,96-180,266-390` | `CCP.Avalonia/Views/Controls/Leash/LeashHolderIntro.cs:49-145`; `LeashAskCard.cs:4,213-258`; `LeashExplainWindow.cs:4-5,62` | `CCP.Avalonia/Views/Controls/Leash/LeashHolderIntro.cs`, `CCP.Avalonia/Views/Controls/Leash/LeashAskCard.cs`, `CCP.Avalonia/Views/Controls/Leash/LeashExplainWindow.cs`, `Tests/CCP.Avalonia.Tests/LeashExplainArtTests.cs` | 235 | no |
| 16 | `feat-leash` | Port `LeashHolderCard` assignment status icon/color, active sheet border highlight, and gold-violet card gradient *(sequence after `#5975`)* | `ConditioningControlPanel/Controls/Leash/LeashHolderCard.cs:56-57,399-414,469` | `CCP.Avalonia/Views/Controls/Leash/LeashHolderCard.cs:59-60,133-134,167` | `CCP.Avalonia/Views/Controls/Leash/LeashHolderCard.cs`, `Tests/CCP.Avalonia.Tests/LeashCardsTests.cs` | 80 | no |
| 17 | `game-race` | Wire BambiCloud browser messages (`cloud-open`/`cloud-start`) and `CloudTrackClock` in Classic Race (Part 1/2) | `ConditioningControlPanel/Services/Chaos/CaucusHostService.cs:278,369-380,695-696,706-711,1096-1106,1117-1289` | `CCP.Avalonia/Views/Games/GameWindow.Race.cs:35,96-138,200`; `RaceCloudWindow.cs:15-307`; `CCP.Core/Services/Race/TrackClock.cs:87-120` | `CCP.Avalonia/Views/Games/GameWindow.Race.cs`, `CCP.Avalonia/Views/Games/GameWindow.RaceCloud.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.RaceCloud.cs` | 240 | yes (close/panic — `DisposeRace` must dispose `RaceCloudWindow` and stop cloud audio) |
| 18 | `game-race` | Connect `RaceCloudFetch` hash probe and chart analysis to Classic Race cloud tracks (Part 2/2) | `ConditioningControlPanel/Services/Chaos/CaucusHostService.cs:1301-1360` | `CCP.Core/Services/Race/RaceCloudFetch.cs:21-148`; `CCP.Avalonia/Views/Games/GameWindow.RaceTracks.cs` | `CCP.Avalonia/Views/Games/GameWindow.RaceCloud.cs`, `CCP.Avalonia/Views/Games/GameWindow.RaceTracks.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.RaceCloud.cs` | 150 | no |
| 19 | `game-race` | Compute Classic Race payout `skillMult` from `SkillTreeRules.GetTotalXpMultiplier` | `ConditioningControlPanel/Services/Chaos/CaucusHostService.cs:453-454,486-487` | `CCP.Avalonia/Views/Games/GameWindow.Race.cs:232` (unseeded `ChaosRunState.SkillMultProvider`) | `CCP.Avalonia/Views/Games/GameWindow.Race.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.cs` | 35 | no |
| 20 | `game-race` | Support Scrolller video clips (`clips = true`, `GoonOnlineMedia.ForGame`, `GlassroadPictures.Feed`) in Glassroad Pictures feed on non-Linux hosts *(omit `mediaOrigin = "https://ccp.assets"`)* | `ConditioningControlPanel/Services/Glassroad/GlassroadRules.cs:51,62,77-91` | `CCP.Avalonia/Views/Games/GlassroadHostRules.cs:58-60`; `GameWindow.GlassroadPictures.cs:37,159-176` | `CCP.Core/Services/Glassroad/GlassroadPictures.cs`, `CCP.Avalonia/Views/Games/GlassroadHostRules.cs`, `CCP.Avalonia/Views/Games/GameWindow.GlassroadPictures.cs`, `Tests/CCP.Avalonia.Tests/GlassroadPicturesTests.cs` | 115 | no |
| 21 | `game-race` | Route Prize Counter kart Wear back to Glassroad garage (`owned.wear` + focus) | `ConditioningControlPanel/Services/PrizeCounter/PrizeCounterHostService.cs:219,243-247,365`; `GlassroadHostService.cs` | `CCP.Avalonia/Views/Games/GameWindow.PrizeCounter.cs:145-159,196`; `GlassroadHostRules.cs:89-90`; `GameWindow.Glassroad.cs` | `CCP.Avalonia/Views/Games/GameWindow.PrizeCounter.cs`, `CCP.Avalonia/Views/Games/GlassroadHostRules.cs`, `CCP.Avalonia/Views/Games/GameWindow.Glassroad.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.cs` | 95 | yes (close — preserve panic/app-exit close suppression of owned re-send & focus) |
| 22 | `game-race` | Handle `report-bug` and `fire-payload` (video refusal + `AudioPayload` dispatch in `App.FireChaosPayload`) in Classic Race | `ConditioningControlPanel/Services/Chaos/CaucusHostService.cs:333-335,347-349,395-425,529-544` | `CCP.Avalonia/Views/Games/GameWindow.Race.cs:92-139`; `CCP.Avalonia/App.axaml.cs:603-665` | `CCP.Avalonia/Views/Games/GameWindow.Race.cs`, `CCP.Avalonia/App.axaml.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.cs` | 110 | yes (audio duck — `AudioPayload` playback/ducking in `App.FireChaosPayload`) |
| 23 | `game-race` | Set own Windows WebView2 profiles (`browser_data_glassroad`, `browser_data_race`) and `--autoplay-policy=no-user-gesture-required` | `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:114,121`; `Services/Chaos/CaucusHostService.cs` | `CCP.Avalonia/Views/Games/GameWindow.cs:270-393` | `CCP.Avalonia/Views/Games/GameWindow.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.RaceAutoplay.cs` | 55 | no |
| 24 | `game-race` | Attach `MainShellWindow` owner stacking (`OwnedByMainWindow`) to Glassroad and Classic Race *(sequence after `#5749`)* | `ConditioningControlPanel/Services/Glassroad/GlassroadHostService.cs:118`; `Services/Chaos/CaucusHostService.cs:203` | `CCP.Avalonia/Views/Games/GameWindow.cs:181-182` (`#5749` covers `JustDropId`/`DtrhId`/`PbpId` only) | `CCP.Avalonia/Views/Games/GameWindow.JustDropOwner.cs`, `CCP.Avalonia/Views/Games/GameWindow.cs`, `Tests/CCP.Avalonia.Tests/JustDropOwnerTests.cs` | 35 | yes (close — owner close closes owned game windows; panic close unaffected) |
| 25 | `game-race` | Pause Classic Race on `VideoStarted` and resume + refocus on mandatory video sequence end *(blocked on `#5382`/`#5978` sequence-end event)* | `ConditioningControlPanel/Services/Chaos/CaucusHostService.cs:217,558-594,705` | `CCP.Avalonia/Views/Games/GameWindow.Race.cs:58-76,345-362` | `CCP.Avalonia/Views/Games/GameWindow.Race.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.cs` | 75 | yes (close/panic — panic video stop must not refocus a closing/exiting race window) |
| 26 | `game-race` | Read `boot-error` `message` fallback and pass creator mod `modContent` (`DtrhModContent`) in Classic Race init | `ConditioningControlPanel/Services/Chaos/CaucusHostService.cs:285,345`; `GlassroadHostService.cs` | `CCP.Avalonia/Views/Games/GameWindow.cs:561`; `CCP.Avalonia/Views/Games/GameWindow.Race.cs:205` (`modContent = null`) | `CCP.Core/Services/Chaos/GameMediaManifest.cs`, `CCP.Avalonia/Views/Games/GameWindow.Race.cs`, `CCP.Avalonia/Views/Games/GameWindow.cs`, `Tests/CCP.Avalonia.Tests/GameWindowTests.cs` | 160 | no |
| 27 | `shell-deeper-tab` | Wire `SpeakActionDispatcher` on `ccp:` auto-discovered browser enhancements | `ConditioningControlPanel/App.xaml.cs:2800,2812`; `Services/Deeper/EnhancementHostService.cs:180`; `IActionDispatcher.cs:185,374-376`; `MainWindow.DeeperTab.cs:175-194` | `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserDiscovery.cs:109`; `Platform/Deeper/BrowserEnhancementRuntime.cs:90-98` | `CCP.Avalonia/Views/Tabs/SettingsTabView.BrowserDiscovery.cs`, `Tests/CCP.Avalonia.Tests/BrowserDiscoveryTests.cs` | 55 | yes (panic — discovered `SpeakActionDispatcher` session must cancel cleanly on `StopBrowserDiscoveryForPanic`) |
| 28 | `shell-deeper-tab` | Recover from stale editor handles in `OpenDeeperEditor`, surface hidden-shell `OpenDeeperFile`/`OpenDeeperBundledDemo` dialogs with panic close, and scan active library for bundled demo | `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs:97-118,576-585,705-722` | `CCP.Avalonia/Views/Windows/MainShellWindow.DeeperHub.cs:98-102,119-124,226-236` | `CCP.Avalonia/Views/Windows/MainShellWindow.DeeperHub.cs`, `Tests/CCP.Avalonia.Tests/DeeperHubTests.cs` | 95 | yes (panic — registers `OpenDeeperFile` warning dialogs in `DeeperEditorErrors` for `PanicSurfaces`) |
| 29 | `shell-deeper-tab` | Retire `HasSeenDeeperTab`, stop `"deeper"` nav-door pulse, and call `UpdateDeeperWelcomeCardVisibility()` in live `MainShellWindow.TabNavigation.cs:324` (`case "deeper"`), removing dead `BtnDeeper_Click` | `ConditioningControlPanel/MainWindow/MainWindow.DeeperTab.cs:39-52,145` | `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:324,350-358`; `MainShellWindow.DeeperTab.cs:63-76` (0 callers) | `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs`, `CCP.Avalonia/Views/Windows/MainShellWindow.DeeperTab.cs`, `Tests/CCP.Avalonia.Tests/TabTransitionsTests.cs` | 45 | no |
| 30 | `shell-marquee` | Raise `ProfileAdopt.SeasonAdvanced` after rolling-backup restore season rollover | `ConditioningControlPanel/Services/Settings/ProfileSyncService.cs:1076-1091,1420-1421`; `MainWindow/MainWindow.Marquee.cs:274-297` | `CCP.Core/Services/Account/RecoveredProfileReconcile.cs:15-31`; `SyncPush.cs:349-356`; `Views/Windows/MainShellWindow.FirstRun.cs:48,89-115` | `CCP.Core/Services/Account/RecoveredProfileReconcile.cs`, `CCP.Core/Services/Account/SyncPush.cs`, `Tests/CCP.Core.Tests/RecoveredProfileReconcileTests.cs` | 45 | no |
| 31 | `shell-marquee` | Dispose 3 s / 5 s server-banner startup `RunOnce` timers and guard closed shell on `MainShellWindow.ServerBanners` | `ConditioningControlPanel/MainWindow/MainWindow.Marquee.cs:702-719`; `MainWindow.WindowChrome.cs:197` | `CCP.Avalonia/Views/Windows/MainShellWindow.ServerBanners.cs:28-38,59-68,74-82` | `CCP.Avalonia/Views/Windows/MainShellWindow.ServerBanners.cs`, `Tests/CCP.Avalonia.Tests/ServerBannersLifecycleTests.cs` | 55 | yes (close — prevents post-close timers/callbacks firing on a closed shell window) |
| 32 | `shell-quests-tab` | Port weekly quest card hover cue (`WeeklyGoHint`, `WeeklyHoverRim`, and hover lift) | `ConditioningControlPanel/Views/Tabs/QuestsTabView.xaml:380-387,454-456`; `QuestsTabView.xaml.cs:37-38,64-108`; `MainWindow.QuestsTab.cs:322` | `CCP.Avalonia/Views/Tabs/QuestsTabView.axaml:336-440`; `QuestsTabView.Quests.cs:82-86,264` | `CCP.Avalonia/Views/Tabs/QuestsTabView.axaml`, `CCP.Avalonia/Views/Tabs/QuestsTabView.Quests.cs`, `Tests/CCP.Avalonia.Tests/WeeklyQuestHoverTests.cs` | 145 | no |
| 33 | `shell-quests-tab` | Port `QuestSfx.Open()` click sound on daily and weekly quest card navigation | `ConditioningControlPanel/Services/Progression/QuestSfx.cs:19-56`; `Views/Tabs/QuestsTabView.xaml.cs:53,80` | `CCP.Avalonia/Views/Tabs/QuestsTabView.Quests.cs:88-93` | `CCP.Avalonia/Platform/QuestSfx.cs`, `CCP.Avalonia/Views/Tabs/QuestsTabView.Quests.cs`, `Tests/CCP.Avalonia.Tests/QuestSfxTests.cs` | 115 | no |
| 34 | `shell-tab-navigation` | Add missing `"playeyes" -> "lab"` alias to `MainShellWindow.BarkTabAliases` | `ConditioningControlPanel/MainWindow/MainWindow.TabNavigation.cs:83-97,280,342` | `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs:123-129,161,185` | `CCP.Avalonia/Views/Windows/MainShellWindow.TabNavigation.cs`, `Tests/CCP.Avalonia.Tests/TabNavigationTests.cs` | 20 | no |
| 35 | `shell-tab-navigation` | Restore `StartupLadder.IsModalUp`, `RemoteControlOverlay`, and `_leashGate?.IsUp` guards in `MainShellWindow.TabHistory.cs` (`TabHistoryStep`) | `ConditioningControlPanel/MainWindow/MainWindow.TabHistory.cs:82-90` | `CCP.Avalonia/Views/Windows/MainShellWindow.TabHistory.cs:4-6,71-82`; `Platform/StartupLadder.cs:43,169`; `MainShellWindow.RemoteControl.cs:243`; `LeashGateCard.cs:67` | `CCP.Avalonia/Views/Windows/MainShellWindow.TabHistory.cs`, `CCP.Avalonia/Platform/StartupLadder.cs`, `Tests/CCP.Avalonia.Tests/TabHistoryTests.cs` | 65 | yes (blocks Back/Forward/mouse-side-button/Alt+arrow tab switches under `RemoteControlOverlay`, `LeashGate`, and `StartupLadder` modals alongside Lockdown) |
| 36 | `sparkles-claim` | Route `SparklesHead.AdoptSp` wallet writes through `SparklesLedger.Write(s, next, SparkleSource.Place)` | `ConditioningControlPanel/Services/Sparkles/SparklesClaimService.cs:176-188`; `Services/Prizes/SparklesLedger.cs:65-73` | `CCP.Avalonia/Platform/SparklesHead.cs:9,22,26-35`; `App.axaml.cs:1406` | `CCP.Avalonia/Platform/SparklesHead.cs`, `Tests/CCP.Avalonia.Tests/SparklesHeadTests.cs` | 15 | no |
| 37 | `views-tab-available-subjects` | Port `WatchBadge()` slow 2-minute rail-badge pace and 30-minute `TierLockHold` race tier-refusal cache into Core `LobbyPoll` | `ConditioningControlPanel/Services/Lobby/LobbyService.cs:17-43,61-69,85-149,205-215,235-252`; `Tests/ConditioningControlPanel.Tests/LobbyPaceTests.cs:13-110` | `CCP.Core/Services/Lobby/LobbyModel.cs:13-39` (0 prod callers); `CCP.Core/Services/Lobby/LobbyPoll.cs:10-121` | `CCP.Core/Services/Lobby/LobbyPoll.cs`, `Tests/CCP.Core.Tests/LobbyPollTests.cs` | 145 | no |
| 38 | `views-tab-lockdown` | Exclude `BtnEmergencyExit` and `TxtLockdownExit` from Possession tree & pointer tracking (`poss:PossessionTree.Exclude="True"`) | `ConditioningControlPanel/Views/Tabs/LockdownTabView.xaml:455-456,552-553` | `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml:495-501,584-587`; `PossessionPointer.cs:93-96` | `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml`, `Tests/CCP.Avalonia.Tests/LockdownTests.cs` | 35 | yes (Lockdown escape controls — Emergency Exit & safeword exit TextBox) |
| 39 | `views-tab-lockdown` | Port WPF Readable Rows (`782ce07b79`) to `LockdownTabView.axaml` *(coordinate rebase with `#5651`)* | `ConditioningControlPanel/Views/Tabs/LockdownTabView.xaml:10,98,178-389`; `Resources/Theme/MainWindow.xaml:639-641,1454-1464` | `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml:146,222-428`; `CCP.Avalonia/Controls/Rows/*`; `CCP.Core/Emblems/EmblemTypes.cs:10-19` | `CCP.Avalonia/Theme/Styles.xaml`, `CCP.Avalonia/Views/Tabs/LockdownTabView.axaml`, `Tests/CCP.Avalonia.Tests/LockdownTests.cs` | 115 | yes (edits Lockdown safety toggle rows `ChkLockdownStrict`/`NoPanic`/`SysKeys`/`Dose`) |
| 40 | `win-feature-intro` | Route `FeatureIntroPopup` `"one-account"` CTA through `MainShellWindow.OpenPlayWebApp` for no-browser fallback parity *(capture `shell` before `TryClose()`)* | `ConditioningControlPanel/Windows/FeatureIntroPopup.xaml.cs:723-730`; `Helpers/BrowserLauncher.cs:62-82` | `CCP.Avalonia/Views/Windows/FeatureIntroPopup.axaml.cs:757-768`; `Views/Windows/MainShellWindow.TabNavigation.cs:396-409` | `CCP.Avalonia/Views/Windows/FeatureIntroPopup.axaml.cs`, `Tests/CCP.Avalonia.Tests/FeatureIntroWiringTests.cs` | 65 | no |
| 41 | `win-feature-intro` | Match WPF `FeatureIntroPopup.BuildBullets` body typography (`FontSize = 15`, `LineHeight = 23`) | `ConditioningControlPanel/Windows/FeatureIntroPopup.xaml.cs:320-327` | `CCP.Avalonia/Views/Windows/FeatureIntroPopup.axaml.cs:357-364` | `CCP.Avalonia/Views/Windows/FeatureIntroPopup.axaml.cs`, `Tests/CCP.Avalonia.Tests/FeatureIntroWiringTests.cs` | 25 | no |
