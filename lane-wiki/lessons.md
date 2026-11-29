# Recurring Lessons & Verification Patterns (`agy3-scout4`)

Dated log of lessons ingested from scout workers and verifiers, citing commits.

## 2026-11-29 — Duplicate Ledger Rows on `agy/base` (`ab1886865d`)
- Seven of our 16 target row IDs appear 2–3 times in `docs/avalonia-parity.html` on `agy/base` (`ab1886865d`). Open PR `#3433` (`avalonia-port/cloud-r72-parity-dedupe`) deduplicates them.
- **Rule**: Always inspect ALL `<tr>` occurrences for a row ID (via `~/lane-cache/ledger_rows.json`); never stop at the first match.

## 2026-11-29 — Check Callers Before Emitting a FREE Candidate (`agy/base` @ `ab1886865d`)
- In Wave 1 verification (`_verify_wave1.md`), `chaos-hud-window` FREE #3 proposed replacing `Topmost = false; Topmost = true;` inside `ChaosHudWindow.RaiseToTopmost()` (`ChaosHudWindow.axaml.cs:1264-1272`) with `X11Overlay.RaiseManaged(this)`.
- Verifier ran `git grep -n "RaiseToTopmost" agy/base -- CCP.Avalonia/ Tests/` and found **0 callers**; `ChaosRunHost.KeepChromeTopmost` (`ChaosRunHost.cs:1097-1101`) already calls `X11Overlay.RaiseManaged(_hud)` directly.
- **Rule**: Before emitting a FREE candidate for a method mismatch, `git grep` its callers on `agy/base`. Drop dead-code candidates per `ponytail-review`.

## 2026-11-29 — Audit All Callers of Shared Static Gates (`agy/base` @ `ab1886865d` vs `origin/main` @ `3e548931`)
- In Wave 1 verification (`_verify_wave1.md`), `ctrl-ambient-fx-canvas` FREE #3 proposed flipping `Env.AllowAmbientLoops` to `AmbientAllowedByLevel && !PanelQuiet` while migrating only `LauncherWindow.Fx.cs`.
- Verifier grepped all callers and found **11 additional non-panel show/launcher callers** (`RemoteHudWindow`, `AvatarTubeWindow.DescentFuse`, `TeaseRevealPopup`, `TakeoverOrb`, `FirstShowEffects`, and 6 `LauncherWindow` partials) that `origin/main` (`3e548931`) explicitly switched to `AmbientAllowedByLevel`/`ParticlesAllowedByLevel`. Leaving them on `AllowAmbientLoops` would silently park them during shows.
- **Rule**: When a FREE candidate changes semantics of a shared static flag/gate, grep every caller across `CCP.Avalonia/` and `CCP.Core/` and either include all caller updates or split into safe sequenced parts (`Part A` additive properties/hooks without flipping the shared gate; `Part B` caller migration + gate flip).

## 2026-11-29 — Stale Ledger Notes vs Live `agy/base` (`ab1886865d`)
- Multiple `docs/avalonia-parity.html` rows on `agy/base` still carry `stub` notes for work that already landed on `agy/base` (e.g., `chaos-dvd-overlay` thought-sweep snap; `ctrl-ambient-fx-canvas` `AmbientFxCanvas.Env` auto-tier & OS reduced-motion detection; `feat-leash` `#4060` incoming asks/hold hint).
- **Rule**: Treat ledger notes as leads only; always verify live `agy/base` code before reporting a gap.

## 2026-11-29 — Inspect Open PR Diffs, Not Just Titles
- Open PR titles frequently look broader or narrower than their diffs (e.g., `#5749` *"keep game windows above panel"* covers only `JustDropId`/`DtrhId`/`PbpId` and omits Glassroad/Classic Race; `#5893` and `#4339` are docs-only blocker notes; `#5767` merges mod images/videos but leaves `modContent = null`; `#5671` reorders Motion card XAML without adding `PanelQuiet`).
- **Rule**: Never mark `TAKEN` from PR title alone; inspect changed files and diff lines via `~/lane-cache/pr_helper.py`.

## 2026-11-29 — Verify Avalonia Head Differences Before Blindly Porting WPF Constants & Dispatchers (`agy/base` @ `ab1886865d`)
- Wave 2 verification (`_verify_wave2.md`) caught three subtle traps:
  1. **Loopback `WebAssetServer` vs WPF `https://ccp.assets`**: In `game-race` FREE-4, porting WPF's `mediaOrigin = "https://ccp.assets"` (`GlassroadRules.cs:51,62`) would break Scrolller pictures on Avalonia because `Assets/web/glassroad/boot.js:471` enforces `^https://...` while Avalonia serves assets over `http://127.0.0.1:<Port>/ccp.assets/...` (`WebAssetServer.AssetUrl`).
  2. **End-to-end dispatcher check**: In `game-race` FREE-6, wiring `EffectPayloadFactory.Build(EffectBubblePayloadKind.Audio)` without checking `App.FireChaosPayload` (`CCP.Avalonia/App.axaml.cs:603-665`) missed that `AudioPayload` currently falls through to a no-op stub on `agy/base`.
  3. **Live tab entry vs orphaned `Btn*_Click` stubs**: In `shell-deeper-tab` Candidate 3, `MainShellWindow.DeeperTab.cs:63-76` (`BtnDeeper_Click`) has 0 callers; live navigation enters via `MainShellWindow.TabNavigation.cs:324` (`case "deeper"`). Always trace the live navigation path (`ShowTab` / rail click) rather than assuming legacy `Btn*_Click` methods are invoked.

## 2026-11-29 — DevBox Concurrency Cap (2 CPUs / 8 GB RAM)
- Running 5 concurrent subagents triggered transient `generic::failed_precondition: sandbox is terminating` errors twice (interrupting Wave 2 verifier attempt 1 and `sparkles-claim` attempt 1 & 2).
- **Rule**: Cap active subagents at **3** concurrently and immediately kill completed idle subagents (`manage_subagents kill`) to keep VM memory lean while preserving transcripts and cached reports.

## 2026-11-29 — Filter Out Dormant / Compile-Time-Disabled WPF Features (`origin/main` @ `3e548931`)
- Wave 3 verification (`_verify_wave3.md`) caught two dormant YAGNI candidates in `shell-quests-tab`:
  1. `RemoteControlService.ReportCommandIssued` (`origin/main:RemoteControlService.cs:35-47,795-801`): 0 callers in WPF and `QuestCategory.RemoteIssue` (`take_the_reins_d`) is excluded from quest rolling (`QuestService.cs:988-991`).
  2. `IntakePunchCardService.UiEnabled` (`origin/main:60` & `agy/base:61`): `public static readonly bool UiEnabled = false;` — `RefreshPunchCard` is unreachable behind a compile-time `false` while Avalonia already keeps `PunchCardPanel` `IsVisible="False"`.
- **Rule**: Verify WPF features are actually reachable at runtime (`git grep` callers and feature flags on `origin/main`) before proposing FREE candidates; demote compile-time-disabled / 0-caller WPF seams to deferred notes per `ponytail-review`.
