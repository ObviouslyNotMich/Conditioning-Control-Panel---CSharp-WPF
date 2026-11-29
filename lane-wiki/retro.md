# Retrospective — agy3-scout5 (Worst Worker Session)

Date: 2026-11-29
Commits audited: `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`agy/base`) vs `CC-Labs-it/Conditioning-Control-Panel@3e548931e9` (`origin/main`)

## Session Selected
**`win-launcher`** — first attempt (`30c9056e395176ea36b7b2ab42a03db6`, evicted by `sandbox is terminating` after reading 20+ files and 13 PRs with zero persisted output) + retry (`389a9319f6ff69f8c204c84745f9d958`, which produced the highest-severity verifier corrections in `verify-batch4.md`).

Primary sources inspected:
- Worker completion messages for `30c9056e395176ea36b7b2ab42a03db6` and `389a9319f6ff69f8c204c84745f9d958`
- `/home/antigravity/scout-results/win-launcher.md` (before and after Batch 4 fixes)
- `/home/antigravity/scout-results/verify-batch4.md` (plus cross-batch failure patterns in `verify-batch1.md`–`verify-batch3.md`)
- `/home/antigravity/pr-cache/pr_helper.py`

---

## Improvement Candidates (Ordered by Severity)

### 1. [Automated Checks / Verification] Verify file total line count and `using System.Windows` before proposing `git mv` or sizing candidates
- **What went wrong**: In `win-launcher` retry (`389a9319f6ff69f8c204c84745f9d958`), Candidate 10 read only the first 220 lines of `ConditioningControlPanel/Controls/CounterSheetView.cs` (citing `:42-220` when the file on `origin/main` is **1,019 lines**) and proposed a verbatim `git mv` of `ConditioningControlPanel/Services/PrizeCounter/CounterSheetRules.cs` into `CCP.Core` despite `using System.Windows;` (`Size`/`Rect` at `:2,106,115`). That underestimated a 3-part ~640-line feature as one ~270-line candidate.
- **Root cause**: `view_file` slices cap at 200–800 lines, and workers had no mechanical pre-flight check on proposed `git mv` targets or cited WPF file sizes.
- **Concrete environment fix**: Add a 20-line scout linter script (`check_scout_report.py`) run before reporting back that mechanically checks:
  1. Every cited `ConditioningControlPanel/...:start-end` exists on `origin/main` (`wc -l`) and warns if a candidate claims to port a file whose total line count exceeds `300` while only citing `<30%` of the file.
  2. Any `git mv ... CCP.Core/...` target is grepped for `using System.Windows` / `System.Drawing` / `WindowsBase` so non-compiling moves are flagged immediately.
  3. Any candidate touching safety-critical files (`*Panic*`, `LockCard*`, `Chaster*`, `RemoteHud*`, `RemoteCommands*`, `App.axaml.cs`, `LibVlcAudio*`, `*Webcam*`) fails the check if `Safety-adjacent` is `no` (would also have caught `shell-global-hotkeys` C5 and `shell-remote-control` C7 automatically).

### 2. [Tool Economy / Information Access] Emit real PR file line numbers (not unified-diff line numbers) in `pr_helper.py grep`
- **What went wrong**: Across 3 separate workers (`shell-takeaway` `#5645/#5749/#4048`, `views-tab-chaster` `#4509`, `views-tab-play` `#3553`), `pr_helper.py grep` output `L<diff_line> [diff --git a/path b/path]: <text>` caused workers to cite diff line numbers as source file line numbers (e.g. citing `ChasterTabView.Menu.cs:536-551` on a 242-line file).
- **Root cause**: `pr_helper.py:72` enumerated raw lines of the `.diff` file instead of tracking unified-diff `@@ -a,b +c,d @@` hunk offsets.
- **Concrete environment fix**: Update `pr_helper.py grep` to parse `@@` hunk headers and emit `PR#<N> <path>:+<new_line> (diff L<diff_line>): <text>`, removing the ambiguity at the tool seam instead of adding prose warnings to prompts.

### 3. [Concurrency & Resource Hygiene] Cap concurrent subagents to 3 and reap idle subagents immediately on 2-CPU / 8-GB VMs
- **What went wrong**: Four subagent invocations (`8df8e9d15fc02443f3bf5113bdb540cf` on `views-deeper-editor-window`, `2237f6477b2333603d28eb7db21cda06` on `views-tab-chaster`, `30c9056e395176ea36b7b2ab42a03db6` on `win-launcher`, and `be59f804c310f9b83775400fcd407ae2` on `Verify Batch 3`) hit `generic::failed_precondition: sandbox is terminating` when 5 concurrent subagents ran or >10 idle subagents were left un-reaped. Once concurrency was capped at 3 and completed subagents were killed immediately on completion, every remaining worker and verifier succeeded on the first try.
- **Concrete environment fix**:
  1. Coordinator rule: on 2-CPU / 8-GB sandboxes, cap active subagents at **3** (`2 workers + 1 verifier` or `3 workers`) and call `manage_subagents(kill)` immediately upon receiving each completion message.
  2. Worker checkpointing: for large rows (>10 files, like `win-launcher`), write incremental notes to `/home/antigravity/scout-results/<row-id>.draft.md` after PR discovery so a retry never re-reads 20+ files from scratch.

### 4. [Navigation / Coordination] Pre-compute a cross-row symbol overlap map before dispatching workers
- **What went wrong**: Two real cross-row overlaps surfaced only during verification (`shell-autonomy` C1 vs `shell-multi-monitor` C3 on `BrowserFullscreenGate`; `svc-discord-rich-presence` C1 vs `views-tab-play` C9 on Goon `rp-state`/`discord-prefs`), and `feat-companion-brain` C2 accidentally cited `CCP.Core`'s shifted line range (`:95-102`) as `origin/main` (`:82-89`).
- **Concrete environment fix**:
  1. Include a 1-line "shared seam owners" table in the coordinator's `setup.md` pointer when two rows in the same lane share a subsystem (`BrowserFullscreenGate` -> `shell-autonomy`, Goon Discord RPC -> `svc-discord-rich-presence`).
  2. Have `check_scout_report.py` cross-check `origin/main` citations against `/home/antigravity/wpf-main` line content (printing the enclosing method signature for each cited range) so `CCP.Core` vs `origin/main` line-shift errors and wrong-method citations (`BubbleService.cs:1500` vs `:1719`, `MainWindow.xaml.cs:554` vs `MainWindow.WindowChrome.cs:318`) are caught before verification.

### 5. [Coding Standards / Judgement Calls] Standardize stale open-PR classification in `scout-worker` brief
- **What went wrong**: `shell-autonomy` marked stale `cloud-r72-row6` open PRs (`#4609`, `#4655`, `#4621`) as `TAKEN` with a re-cut note, while `shell-multi-monitor` marked an identical stale `cloud-r72-row6` open PR (`#4423`) as `FREE`, requiring a verifier reclassification.
- **Concrete environment fix**: Add one positive rule to the `scout-worker` prompt: *"Any OPEN PR whose diff implements the symbol/behaviour is marked `TAKEN (#<PR>)`; if its base branch is stale/conflicting, add a one-line `re-cut caveat` inside the `TAKEN` entry rather than listing it under `FREE`."*
