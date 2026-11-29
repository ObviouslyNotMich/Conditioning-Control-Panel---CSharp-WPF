# Swarm Operations & Lessons — `agy3-scout3`

## 2026-11-29 — Subagent Lifecycle & Sandbox Termination Root Cause
- **Observed:** On 2026-11-29, subagents hit `generic::failed_precondition: sandbox is terminating` at 18:40Z (`shell-presets`), 18:44Z (Wave 2 verifier + `shell-windows-win32-gaps` + `shell-presets` retry), 18:48Z (`shell-presets` v3), and 18:52Z (our own `view_file` + `shell-windows-win32-gaps` v2).
- **Root cause (confirmed at 18:52:24Z):** Calling `manage_subagents(Action="kill")` tears down the shared devbox sandbox session briefly, aborting in-flight tool calls of BOTH the coordinator and any concurrently running subagents!
- **Resolution:**
  1. **NEVER call `manage_subagents(kill)` while ANY other subagent or file tool is running.**
  2. When a subagent hits a transient `sandbox is terminating` error, simply resume it with `send_message` once the sandbox settles (no kill or fresh respawn needed; its context is preserved).
  3. Only clean up idle subagents at full wave boundaries when 0 subagents are running (if needed at all).

## 2026-11-29 — `origin/main` vs `agy/base` Divergence
- On `CC-Labs-it/Conditioning-Control-Panel`, `agy/base` (`ab1886865d`, `sync/73-linux`) and `origin/main` (`3e548931e`, `release/7.4.2`) differ in 22,352 files under `ConditioningControlPanel/`.
- Created a read-only detached worktree at `/home/antigravity/wpf-main-ref` (`origin/main`) so workers and verifiers cite exact `origin/main` `file:line` without switching branches in the primary repo.

## 2026-11-29 — Stale Parity Ledger Entries & Duplicate Rows
- Across Wave 1 + early Wave 2 rows on `CC-Labs-it/Conditioning-Control-Panel@ab1886865d`:
  - `docs/avalonia-parity.html` contains duplicate row entries (`chaos-webview-host` at `:607/:648`, `feat-fyp-host` at 5 lines, `shell-presets` at `:141/:147`, `views-companion-awareness-privacy` at `:342/:348`, `views-tab-leash` at `:418/:428`) — PR `#3433` already targets ledger dedupe for some.
  - Several ledger notes are stale (features already ported on `agy/base`, e.g., `chaos-cursor-glow` darter motion & video re-stack; `chaos-hub-window` equip cues, bench dimming, reveal flashes, stats refresh; `chaos-webview-host` audio sink routing, reduced-motion, 85% sizing; `feat-bubble-pop` 100-pop milestone popup; `feat-fyp-host` eye control & possession stand-down). Workers must always verify against actual code on `agy/base`, never trust ledger notes blindly.

## 2026-11-29 — Cross-Row Overlap Watchlist
- `chaos-webview-host` FREE #3 (native main-window ownership for remaining games + FYP `SuspendMainWindowGlue`) and `feat-fyp-host` FREE #3 (FYP main-window ownership + ghost suspend/resume) overlap on FYP ownership. Flagged for coordinator de-duplication / cross-reference in final report.
