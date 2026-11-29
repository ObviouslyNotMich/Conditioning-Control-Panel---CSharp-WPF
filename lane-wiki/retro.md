# Retrospective — Worst Worker Session (`chaos-skia-fx`, `f91e798d`)

- **Date**: 2026-11-29
- **Repo / Base**: `CC-Labs-it/Conditioning-Control-Panel@ab1886865d` (`agy/base`), WPF spec `origin/main@3e548931e9`
- **Primary source reviewed**: Scout report `/home/antigravity/scout-cache/reports/chaos-skia-fx.md` (pre-fix draft from worker `f91e798d`), Batch 1 verification report `/home/antigravity/scout-cache/verifications/batch1.md` (`ea5ec3be`), and lane friction records (`e09d0534`, `c28389b3`, `f18e4d3e`, `94e34396`).
- **Why this session went worst**: Worker `f91e798d` reported 3 FREE candidates for `chaos-skia-fx`, and Batch 1 citation verification (`ea5ec3be`) found that **2 of the 3 (67%)** were already implemented in open PR `#5296` (`port(chaos): feed rabbit trails`, branch `avalonia-port/cloud-r72-row8-chaos-field-fx--rabbit-trail-feed -> port/7.2`).

## Improvement Candidates (Ordered by Severity)

### 1. [Automated check / Tooling] Enforce target-file PR collision lookup mechanically in `check_prs.py`
- **What happened**: Worker `f91e798d` searched open PRs by row name (`chaos-skia-fx`) and feature keyword (`Spanker`, `FlingFrom`), catching `#5976`, `#3983`, `#5449`, and `#5989` — but completely missed `#5296`, whose branch and title belonged to sibling row `chaos-field-fx` (`rabbit-trail-feed`) while modifying the exact files (`CCP.Avalonia/Views/Overlays/BubbleOverlay.cs`, `CCP.Core/Services/AmbientBubbles.cs`) targeted by Candidates 2 and 3.
- **Root cause**: Relying on a worker to remember to query PRs by every *secondary* modified file is a judgement step that fails when a gap crosses row boundaries. When we added an explicit `by-file` instruction to Batch 2–4 worker briefs, open-PR collisions dropped from 2/16 (Batch 1) to **0/75 (Batches 2–4)** — proving the fix works, and showing it should be a mechanical check rather than prompt prose.
- **Concrete change**: Add a `check_prs.py check-report <report.md>` subcommand (or pre-handoff lint script) that parses the `files` column of every FREE candidate row, runs `by-file` against `open_prs_files.json`, and fails if any open PR touching a listed production file was not cited in the report's TAKEN/checked section.

### 2. [Tool economy / Automated check] Validate `open_prs_files.json` schema and null fields at index build time
- **What happened**: During Batch 1, `chaos-flash-overlay` (`e09d0534`) crashed `check_prs.py by-file` with an `AttributeError` because one open PR returned `"files": null` from GitHub GraphQL; separately, the initial GraphQL query (`first: 100` with `files(first: 100)`) failed with HTTP 502 and had to be retried at `first: 25`.
- **Root cause**: Cache generation wrote raw GraphQL payloads directly without normalizing missing/null `files` nodes or running a smoke test (`check_prs.py by-file MainWindow`) before launching Batch 1 workers.
- **Concrete change**: Normalize `files` to `[]` during index creation and run a one-line smoke check on every subcommand (`search`, `by-file`, `files`) before dispatching workers.

### 3. [Information access / Resource guardrail] Cap concurrent subagents to 3 on 2-CPU / 8-GB VMs
- **What happened**: Three subagents (`rt-engine-fetch` `c28389b3`, `views-settings-emidesk` `f18e4d3e`, and `Batch 3 verifier` `94e34396`) failed mid-run with `generic::failed_precondition: sandbox is terminating` when 4–5 subagents ran concurrently, wasting wall-clock time and forcing respawns. Zero subagents terminated once concurrency was capped at 3.
- **Concrete change**: Record a hard concurrency cap of 3 active subagents for 2-CPU / 8-GB scout VMs in coordinator startup instructions, and kill idle completed subagents immediately after reading their summary.

### 4. [Coding standards / Verifier checklist] Cross-row prerequisite & symbol-existence verification
- **What happened**: Two secondary defects slipped past scout workers and were caught by Batch 2–3 verifiers (`2f3fe25e`, `70618bd2`):
  1. `feat-flash` (`ae3e559a`) and `feat-video` (`4c88cf35`) both independently proposed the same two shared prerequisites (`OptionSection.cs`, `EffectPreview.cs`) and both misnamed `AppSettings.StudioSectionsOpen` (`CCP.Core/Models/AppSettings.cs:10884`) — `feat-video` copied a stale XML doc comment (`OptionSectionState`), `feat-flash` dropped the plural `s` (`StudioSectionOpen`).
  2. `shell-video-playback` (`89a5bfd2`) misnamed `player.js:767`'s wire message `attentionMove` (`xPct, yPct, wPct, hPct`) as `attentionMoved` (`x, y, w, h`) and cited shifted line ranges in `player.js` / `AttentionTargets.cs`.
  3. Safety-adjacent flags were missed twice (`avatar-tube-window` C2 modifying `AvatarTubeWindow.Panic.cs`; `feat-video` C5 extending `SafetyDeadline` / intercepting `ended`).
- **Concrete change**: Keep a lightweight verifier script that checks (a) every `file:line` cited exists within the file's actual line count (catches `:1-41` on 40-line files and `:1-25` on 24-line files mechanically), (b) every candidate touching `*Panic*`, `*Lockdown*`, `*Safeword*`, `*Duck*`, `*Chaster*`, or `SafetyDeadline` is auto-flagged `Safety: Yes`, and (c) duplicate target-file creation across rows triggers a cross-row consolidation check.

Related: [index.md](index.md), [lane-setup.md](lane-setup.md), [open-pr-collisions.md](open-pr-collisions.md), [row-findings.md](row-findings.md).
