# Retrospective — `agy3-scout3`

- **Date:** 2026-11-29
- **Refs:** `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`agy/base`) vs `3e548931e` (`origin/main`)
- **Sessions analyzed (worst runs):**
  1. `shell-presets` scout series (`4485088fd5d666722ea35e76b9bc8674`, `465806c75da3dc71f0e372eecb75c7c7`, `2c33d81f46a366b2bf7fd871a070875c`, `d0bee08c66512e24c132759214e726f7`) — required 4 dispatches due to repeated `generic::failed_precondition: sandbox is terminating` failures.
  2. `game-prize-counter` scout (`1eb9eeae5f9dab047abcea2371fea70e`) — produced the highest number of verifier corrections (3 citation/symbol fixes + 2 under-estimated >300-line splits caught in `verify-wave-2.md`).

Findings ranked by severity, following `~/.agents/skills/retro/SKILL.md` and `writing-for-agents`.

---

## 1. [HIGH — Tool Economy & Environment] `manage_subagents(kill)` & periodic shared-sandbox recycles abort concurrently running subagents
- **What went wrong:** On 2026-11-29, both mid-wave `manage_subagents(Action="kill")` calls and periodic shared-devbox recycles briefly emitted `generic::failed_precondition: sandbox is terminating`. Respawning fresh workers from scratch forced `shell-presets` through 4 sessions (`18:40Z`, `18:44Z`, `18:48Z`, `18:49Z`) and repeated file-reading work.
- **What fixed it mid-lane:** Stopping mid-wave `kill` calls and resuming paused subagents via `send_message` (which preserves their full context window) cut recovery time from ~4 minutes per respawn to <10 seconds.
- **Recommended improvement (Coordinator brief / `SCOUT_RULES.md`):**
  - Positive operational rule for coordinators: *"Resume paused subagents via `send_message`; clean up idle subagents only when zero subagents are running."*
  - Add a 1-line rule to `SCOUT_RULES.md`: *"If a tool call returns `sandbox is terminating`, pause immediately and report current progress so the coordinator can `send_message` a resume without burning retries."*

## 2. [MEDIUM — Automated Checks] Line-estimate sanity check & citation/safety linter before submitting scout reports
- **What went wrong:** In `game-prize-counter` (`1eb9eeae`), two FREE candidates were estimated just under the 300-line cap (`~290` for Counter Sheet Part 1; `~280` for Sparkle Star Flights Part 1) even though their cited WPF source files totaled 1,515 lines and 536+ lines respectively, requiring the Wave 2 verifier to split both into Parts `1a`/`1b`. Three line/symbol citations slipped by 1–4 lines or renamed a control (`TwoToneFogRow` vs `FogTwoToneBlock`; `App.xaml.cs:2299` vs `:2301` in `feat-bubble-pop`; `MainShellWindow.Notifications.cs:1-34` vs `:1-33` in `shell-main-window`). And `shell-main-window` marked Assets Nudge Parts 1 & 2 `Safety-adjacent: No` even while writing `(suppresses under Lockdown and Strict Lock)` in the same line.
- **Recommended improvement (Mechanical check over prose rule):**
  - Add a 30-line Python lint script (`check_scout_report.py`) run by each worker before reporting done:
    1. Verifies every cited `file:start-end` exists in `/home/antigravity/wpf-main-ref` (WPF) or `/home/antigravity/CC-Labs-it/Conditioning-Control-Panel` (Avalonia) and `end <= wc -l file`.
    2. Flags any FREE candidate whose cited WPF source span exceeds 400 lines while estimating `<= 300` changed lines.
    3. Flags any safety keyword (`Lockdown`, `Strict Lock`, `panic`, `safeword`, `close`, `webcam`, `audio duck`, `Chaster`) appearing in a candidate whose `Safety-adjacent` field is `No`.

## 3. [MEDIUM — Information Access] Open PR index should pre-index changed file paths to catch mega-sync PRs (`#5898`)
- **What went wrong:** Workers searched open PRs via `pr_search.py list <regex>` against PR titles, branches, and bodies. Because broad sync PRs (notably `#5898`, `sync: main sync #21, release/7.4.2 into the Linux line`) touch hundreds of files without naming individual symbols like `AssetsNudgeShown` in the PR title, `shell-main-window` and `views-tab-assets` missed `#5898`'s `AppSettings.AssetsNudgeShown` + loc key overlap until Wave 3 verification caught it. Similarly, `shell-main-window` missed `#5770`'s Arcademy-only `CounterClosesBeforeHandOff` call.
- **Recommended improvement:**
  - Extend the coordinator's one-time PR cache build (`~/open-prs-cache/`) to fetch the changed file list for all open PRs targeting `sync/73-linux` (64 PRs) and `port/7.2` (161 PRs) into an inverted index `file -> [PR numbers]`. Then `pr_search.py by-file <path>` finds every overlapping PR (including mega-sync PRs like `#5898`) in 10 ms with zero title-matching blind spots.

## 4. [LOW — Navigation] Stale and duplicate rows in `docs/avalonia-parity.html` cause wasted verification legwork
- **What went wrong:** On `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`, 5 of the 16 assigned rows appeared multiple times in `docs/avalonia-parity.html` (`feat-fyp-host` appeared 5 times; `views-companion-awareness-privacy` 3 times; `chaos-webview-host`, `shell-presets`, `views-tab-leash` twice each), and over half carried stale `MISSING:` notes for features already ported on `agy/base`. Workers spent significant early tool calls re-checking already-ported items from stale notes.
- **Recommended improvement:**
  - Keep the coordinator's per-row extractor (`~/open-prs-cache/rows/<row-id>.md`) and add a 1-line warning in `SCOUT_RULES.md`: *"Treat `docs/avalonia-parity.html` notes as historical leads, never proof of a gap; check `agy/base` code first."*

## 5. [LOW — Navigation] Cross-row ownership boundaries create duplicate FREE candidates across adjacent rows
- **What went wrong:** Several shared features appeared cleanly under two assigned rows (`AccountLookStore`/`LookWardrobe`/`LookRow` in `feat-bubble-pop` and `game-prize-counter`; FYP main-window ownership in `chaos-webview-host` and `feat-fyp-host`; `CounterClosesBeforeHandOff` in `feat-fyp-host` and `shell-main-window`; `Assets Nudge` in `shell-main-window` and `views-tab-assets`; `ShopTag` in `game-prize-counter` and `win-emi-desk`).
- **Recommended improvement:**
  - Maintain a live shared `cross-row-claims.md` pointer in `~/lane-wiki/` updated after each wave so later waves cross-reference already-filed shared candidates instead of re-specifying them from scratch.
