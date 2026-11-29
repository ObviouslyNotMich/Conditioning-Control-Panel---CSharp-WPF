# Setup & Operating Rules — agy3-scout5

Date: 2026-11-29

## Commits & Worktrees
- Primary repo (`/home/antigravity/CC-Labs-it/Conditioning-Control-Panel`): checked out branch `agy/base` at `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`).
- Remote `fork`: `https://github.com/ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF.git`.
- Sparse read-only worktree (`/home/antigravity/wpf-main`): detached at `CC-Labs-it/Conditioning-Control-Panel@3e548931e9b4a8315efaa509e1ff16026adb3c36` (`origin/main`, release 7.4.2). Created because 1,121 C#/XAML files in `ConditioningControlPanel/` differ between `agy/base` and `origin/main`, and step 5 requires citing WPF `file:line` on `origin/main`.
- Skills unpacked on 2026-11-29 from `origin/chore/agents-skills-port` into `~/.agents/skills/` and `~/.gemini/skills/` (never committed into repo branches).

## Open PR Cache
- Fetched all 558 open PRs on `CC-Labs-it/Conditioning-Control-Panel` via GraphQL (30 PRs/page with changed file lists) on 2026-11-29 into `/home/antigravity/pr-cache/open_prs_with_files.json`.
- Note on friction: initial GraphQL query with `first: 100` + `files(first: 100)` returned HTTP 502 from GitHub; reducing batch size to `first: 30` + `files(first: 50)` succeeded cleanly in 19 pages.
- Helper `/home/antigravity/pr-cache/pr_helper.py` supports `find <regex...>`, `diff <pr_num...>`, and `grep <regex> <pr_num...>` with local diff caching in `/home/antigravity/pr-cache/diffs/`.
- Note: initial `git fetch origin chore/agents-skills-port` raced `FETCH_HEAD` with concurrent `git fetch origin sync/73-linux`; running sequentially resolved it.

## Lane Rules (agy3-scout5)
- Read-only scout lane: zero edits to repo working tree (`CC-Labs-it/Conditioning-Control-Panel` stays clean on `agy/base`).
- 16 rows in exact order: `chaos-estim-overlay`, `chaos-overlay-window`, `ctrl-friends-drawer`, `feat-companion-brain`, `feat-spiral`, `host-wallpaper-service`, `shell-autonomy`, `shell-global-hotkeys`, `shell-multi-monitor`, `shell-remote-control`, `shell-takeaway`, `svc-discord-rich-presence`, `views-deeper-editor-window`, `views-tab-chaster`, `views-tab-play`, `win-launcher`.
- Owner-area exclusions (skip): Super, Brain Drain or Undertow, installer, signing, release path, presets door, pink comfort.
- Candidate cap: split any FREE gap estimated >300 changed lines (including test) into independently working parts.
- Safety-adjacent categories: panic, Lockdown, safeword, close, webcam, audio duck, Chaster.
- Output: `/home/antigravity/scout-results/<row-id>.md` per worker -> verified by `scout-verifier` -> assembled into `swarm-report-agy3-scout5.md` and pushed with `lane-wiki/` on orphan branch `agy/report-agy3-scout5` to `fork`.
