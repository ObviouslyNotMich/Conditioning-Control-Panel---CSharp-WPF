# Retrospective — `agy-s20-free` (Worst Session: Worker `s20-lang-relabel`)

Dated: 2026-11-29.
Subject session: Worker `s20-lang-relabel` (`1c3d0a662185286474726e78b046960f`) on `CC-Labs-it/Conditioning-Control-Panel` (`6ff4dd4c5` -> `6f4968383`), plus coordinator/swarm friction observed across `agy-s20-free` (`ab1886865d`).

Findings ordered by severity (per `retro/SKILL.md` and `writing-for-agents/SKILL.md`).

## 1. [Automated check / Tool economy — High] `flock /tmp/dotnet.lock` deadlocks via inherited `VBCSCompiler` fd

- **What happened:** Following the lane brief's example (`flock /tmp/dotnet.lock dotnet test ...`), the first `dotnet test` run spawned a Roslyn `VBCSCompiler` daemon (PID 12189) that inherited the open lock file descriptor and kept holding an exclusive `WRITE` lock on `/tmp/dotnet.lock` after `dotnet test` exited. Worker `s20-lang-relabel`'s red test timed out after 10 minutes with 0 bytes output, and Worker `s20-browser-fullscreen-screen` blocked behind it until the coordinator ran `dotnet build-server shutdown` (~15 minutes lost across both lanes).
- **Root cause:** `flock` without `-o` (`--close`) passes the lock fd to child daemons, and `dotnet` enables shared compilation / build servers by default.
- **Suggested improvement:** Replace raw `flock /tmp/dotnet.lock` in lane briefs and add a tiny wrapper (or flag inside `.github/scripts/cloud-test-env.sh`, already referenced by `CLAUDE.md:87`):
  ```bash
  flock -o /tmp/dotnet.lock dotnet "$@" --disable-build-servers
  ```
  Mechanical guardrail: the wrapper closes the fd before `exec` and disables background build servers so no daemon can ever pin `/tmp/dotnet.lock`.

## 2. [Automated check / Information access — Medium] Lane pre-flight misses PR base mismatch, pre-existing line-cap overflow, and shallow-clone commits

- **What happened:**
  1. Row 3 (`s20-mod-creator-draft`) targeted PR #5776 (`avalonia-port/cloud-r72-s11-win-mod-creator-2` @ `a1f9086e5`), whose base is `port/7.2` (`8e67dba1d`) rather than `sync/73-linux` (`ab1886865d`), so `ModCreatorDraftStore.cs`, `ModCreatorDraftGate.cs`, `docs/avalonia-main-sync-20261125.html`, and the five `mod_draft_*` loc keys do not exist on the START ref — and PR #5776 already sits at `1134+ / 2-` lines (nearly 2× the 600-line cap) before adding ~400 lines.
  2. The VM clone was shallow, so 4 of 6 referenced WPF commit SHAs (`1769a45980`, `a24b6bd0c0`, `58c7a0c945`, `2e3b2465c1`) failed `git show` locally and had to be fetched via `gh api` into `~/lane-wiki/refs/*.diff`.
- **Suggested improvement:** Add a mechanical pre-flight check to the lane generator / dispatcher before assigning a row:
  - verify `git merge-base --is-ancestor <lane-base> origin/<START>` (or mark that a base merge is needed),
  - verify `(current PR diff lines + ledger estimate) <= 600` before queueing an extension row on an existing PR,
  - fetch or cache referenced WPF commit diffs before workers start so workers never burn turns chasing shallow-clone missing SHAs.

## 3. [Navigation — Medium] `CanOpenNavTab` hides the Games pill on the shell `Play` strip during Lockdown

- **What happened:** Worker `s20-lang-relabel`'s initial red test `LockdownGamesPillStaysRefusedAndRelabelsOnLanguageSwitch` threw `NullReferenceException` when locating the Games pill on `MainShellWindow`'s `Play` strip, because `MainShellWindow` filters tabs with `CanOpenNavTab` during Lockdown rather than rendering a disabled pill there (unlike a standalone `SectionTabStrip`).
- **Suggested improvement:** Add a one-line pointer comment beside `PanelDoorLinkShellTests` (or `SectionTabStrip.cs`) stating that `MainShellWindow` hides Lockdown-refused tabs via `CanOpenNavTab` while standalone `SectionTabStrip` renders the refused pill directly, so future nav/Lockdown tests hit the right surface on the first try.

## 4. [Tool economy — Low] Verifier re-compiles an already-built clean worktree

- **What happened:** Each worktree starts cold (~2–3 min Release compile of `CCP.Avalonia.Tests` on 2 CPUs under the global lock). After the worker finishes with a clean tree, running `dotnet test -c Release` without `--no-build` in the verifier re-runs MSBuild/Avalonia XAML checks under the global lock even when zero files changed since the worker's green run.
- **Suggested improvement:** In the verifier brief, check `git status --short` clean and run `dotnet test -c Release --no-build --disable-build-servers ...` first (falling back to a full build only if the assembly is missing or stale). Cuts verifier lock time from ~2m to ~10–30s.

## 5. [Global `CLAUDE.md` — Low] Always-loaded context size (299 lines / 18.5 KB at `ab1886865d`)

- **What happened:** `CLAUDE.md` carries 112 lines of WPF-to-Avalonia porting recipes (`## Porting a WPF view to Avalonia`, lines 121–232) on every single turn of every worker and verifier, including pure Core moves and review turns that never port a XAML view.
- **Suggested improvement:** Apply `writing-for-agents` progressive disclosure: move the XAML/view porting recipes into a sibling doc (e.g. `docs/avalonia-porting-guide.md`) behind a sharp two-line context pointer in `CLAUDE.md` that fires only when porting a WPF view/control. Keep architecture, invariants, and build traps inline.
