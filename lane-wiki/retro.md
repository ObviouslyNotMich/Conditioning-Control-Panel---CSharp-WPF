# Retrospective — Worst Worker Session (`shell-quests-tab`, 2026-11-29)

Follows `~/.agents/skills/retro/SKILL.md` and `writing-for-agents`.

- **Session reviewed:** `Scout shell-quests-tab` (`0060c5d57a733272f38e8615895953dc`, Wave 3, `agy/base` @ `ab1886865d`, `origin/main` @ `3e548931`)
- **Primary sources:**
  - Worker report: `~/lane-cache/rows/shell-quests-tab.md`
  - Worker task logs: `.../brain/0060c5d57a733272f38e8615895953dc/.system_generated/tasks/task-95.log` & `task-110.log`
  - Verifier audit: `~/lane-cache/rows/_verify_wave3.md`
  - Repo context: `CLAUDE.md` (299 lines), `.github/workflows/` (`build.yml`, `content-packs.yml`, `distro-check.yml`, `reference-render.yml`, `snapshot-lock.yml`), `~/lane-wiki/scout-protocol.md`, `~/lane-wiki/lessons.md`
- **Why this session went worst:** 2 of its 4 proposed `FREE` candidates (50%) failed verification and had to be dropped:
  1. `FREE-3` (`ReportCommandIssued` -> `TrackRemoteCommandIssued`) had a **wrong WPF line citation** (`RemoteControlService.cs:55-68` instead of `:35-47`, even though `task-95.log` printed line 35 directly) **and** targeted a 0-caller dormant WPF seam whose quest (`take_the_reins_d`) is explicitly excluded from rolling (`QuestService.cs:988-991`).
  2. `FREE-4` (`RefreshPunchCard` 8-hole painter) proposed porting ~175 lines of unreachable YAGNI UI behind `public static readonly bool UiEnabled = false` in both WPF (`origin/main:60`) and Avalonia (`agy/base:61`).
- *(Secondary lane friction noted below: Wave 2 `game-race` missed loopback `WebAssetServer` vs `https://ccp.assets` and unimplemented `App.FireChaosPayload` `AudioPayload`; 5-agent concurrency triggered `sandbox is terminating` twice on `sparkles-claim`.)*

---

## Improvement Candidates (Ordered by Severity)

### 1. Automated Checks — Mechanical Citation & Dead-Seam Pre-Check Script (High)
- **What went wrong:** `shell-quests-tab` mis-transcribed `RemoteControlService.cs:35-47` as `:55-68` from its own grep output (`task-95.log`), and across Waves 1–3 workers emitted 4 dead/dormant candidates (`ChaosHudWindow.RaiseToTopmost`, `MainShellWindow.BtnDeeper_Click`, `RemoteControlService.ReportCommandIssued`, `IntakePunchCardService.UiEnabled = false`).
- **Existing repo guardrails checked:** `.github/workflows/` covers C# build/tests (`build.yml`), visual rendering (`reference-render.yml`), distro checks, and snapshot locks, but no mechanical check exists for scout markdown reports or `file:line` citation accuracy.
- **Change:** Add a tiny deterministic validator script (`~/lane-cache/verify_report.py`, ~50 lines) run by each worker before returning:
  1. Parses every `` `path:start-end` `` citation in the row report and checks that the file and line range exist on `origin/main` (for `ConditioningControlPanel/`) or `agy/base` (for `CCP.Avalonia/` / `CCP.Core/`).
  2. Prints the first non-blank line at each cited line so mis-transcriptions (`:55-68` vs `:35-47`) fail immediately.
  3. Checks that every `FREE` candidate's `Est. lines` is `<= 300` and no owner-area keyword appears in `FREE` titles.
- **Why this wins:** Turns mechanical citation errors from verifier legwork into a 1-second deterministic check (`retro/SKILL.md`: build the check over writing another prose rule).

### 2. Coding Standards / Scout Protocol — Reachability Gate in `scout-protocol.md` (High)
- **What went wrong:** At the time `shell-quests-tab` was dispatched, `scout-protocol.md` required checking whether Avalonia differed from WPF, but did not require checking whether the WPF feature is **reachable at runtime** (live callers on `origin/main` and non-`false` feature flags) or whether the Avalonia target symbol has **live callers** on `agy/base`. Once `lessons.md` was updated and linked in Wave 4 worker briefs, verification jumped from 50% PASS (Waves 1–2) to **4/4 PASS (Wave 4)**.
- **Change:** Promote the three verified reachability checks directly into Step 3 of `scout-protocol.md` (single source of truth, eliminating drift between `scout-protocol.md` and `lessons.md`):
  - Grep callers of the **WPF** symbol/flag on `origin/main` (drop 0-caller / `static readonly false` dormant seams).
  - Grep callers of the **Avalonia** target symbol on `agy/base` (drop dead stubs like `RaiseToTopmost` / `BtnDeeper_Click`; trace live entry points like `TabNavigation.cs`).
  - Grep all callers of any shared static gate or dispatcher (`Env.AllowAmbientLoops`, `App.FireChaosPayload`) before proposing semantic changes.

### 3. Information Access & Environment — Concurrency Cap + Pre-Cached PR File Index (Medium)
- **What went wrong:**
  - Running 5 subagents concurrently on a 2-CPU / 8 GB RAM devbox triggered `generic::failed_precondition: sandbox is terminating` three times (`Verify Wave 2` attempt 1, `sparkles-claim` attempts 1–2, and end-of-run file write on `views-companion-chat-threshold`). Capping at **3 concurrent subagents** and killing idle workers immediately eliminated mid-run restarts.
  - Each worker ran `pr_helper.py search` + `files` + `diff` separately against 558 open PRs (`task-110.log` fetched 6 PR file lists).
- **Change:**
  - Hard-cap scout swarms to **<= 3 concurrent subagents** on 2-CPU / 8 GB machines and reap idle subagents on completion.
  - Pre-index open PR changed filenames once at coordinator startup (a single `pulls_files_index.json` or GraphQL batch query) so workers can grep open PRs by **touched file path** directly instead of guessing title/branch keywords.

### 4. Navigation — Avalonia Head Architectural Differences Pointer (Medium)
- **What went wrong:** In Wave 2 (`game-race`), the worker missed that Avalonia serves web game assets over loopback `http://127.0.0.1:<Port>/ccp.assets/...` (`WebAssetServer`) rather than WPF's `https://ccp.assets`, and that `App.FireChaosPayload` lacks an `AudioPayload` runner — proposing a change (`mediaOrigin = "https://ccp.assets"`) that would have broken Scrolller pictures.
- **Change:** Maintain a concise 10-line pointer list of known Avalonia-vs-WPF architectural seams (`WebAssetServer` loopback URLs, `App.FireChaosPayload` supported payload kinds, `MainShellWindow.TabNavigation.cs` live tab dispatch vs legacy `Btn*_Click` stubs, `BeatLoop` vs WPF Storyboards) in `~/lane-wiki/lessons.md` and point workers to it in every brief.

### 5. Tool Economy — Trim Redundant `pr_helper.py` Outputs (Low)
- **What went wrong:** Several workers pulled full PR diffs (`>15 KB`) to check one symbol when `pr_helper.py grep <term> <pr#>` was already available, increasing context pressure (`task-52.log` / `task-95.log` totaled ~45 KB across 5 commands).
- **Change:** Default workers to `pr_helper.py files <pr#>` + `pr_helper.py grep <symbol> <pr#>` and open full `.diff` files only on positive hits.
