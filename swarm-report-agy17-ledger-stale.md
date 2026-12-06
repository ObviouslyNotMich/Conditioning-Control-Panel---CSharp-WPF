# Swarm Report: agy17-ledger-stale

- Date: 2026-12-05
- Base (`agy/base` on `sync/73-linux`): `be9ccf902a08f0beaad164fef369ffb3eee2e085` (`Merge pull request #6236 from CC-Labs-it/merge/port72-fedora-into-sync73`)
- WPF reference (`origin/main`): `19cf63a29d66d4f54285c4a4170502e4cf887481`
- Scope: Docs-only rescout of stale `missing` / `stub` rows in `docs/avalonia-parity.html` (0 `missing`, 249 `stub` rows / 186 unique IDs on `be9ccf902a`), split cleanly across three stacked branches (`-a` -> `-b` -> `-c`), under 300 changed lines per branch, verified by dedicated verifier, pushed to `fork`.

## Completed Rows

| row id | branch | pushed commit SHA | status | files changed | test name with pass/fail count | notes |
| --- | --- | --- | --- | --- | --- | --- |
| s21-ledger-stale-a | `agy/s21-ledger-stale-a` | `bc43cecf18484cb1e742003b20d5fd0909af6d46` | done | `docs/avalonia-parity.html` (+24/-24, 48 lines) | `test_avalonia_coverage.py` 11/11 pass; `test-plan-coverage.sh` 494 IDs pass; `avalonia_docs.py` + `bad_lines` + `port-dashboard.py` pass (0 fail) | Rescouted 24 stale `main-sync-19` and `main-sync-20` rows (17 `stub` -> `wired`, 7 `stub`-updated; `s19-deeper-heatmap` and `s19-dares-rules` held at `stub` as Core-only without Avalonia host). |
| s21-ledger-stale-b | `agy/s21-ledger-stale-b` | `f31b8139e460374b93d947a6db9f9708823534cd` | done | `docs/avalonia-parity.html` (+72/-72, 144 lines vs `-a`) | `test_avalonia_coverage.py` 11/11 pass; `test-plan-coverage.sh` 494 IDs pass; `avalonia_docs.py` + `bad_lines` + `port-dashboard.py` pass (0 fail) | Stacked on `-a`; rescouted 51 unique IDs / 72 rows across `shell-platform`, `windows`, and `views` (5 `stub` -> `wired`: `shell-patreon` L127, `shell-windows-win32-gaps` L202, `views-companion-chat-threshold` L357/L363/L370; 67 `stub`-updated; fixed pre-existing stray mid-note `</td>` on L79 `shell-browser`). |
| s21-ledger-stale-c | `agy/s21-ledger-stale-c` | `97d09ddf259992b50ab67080e72441cd64cba4c8` | done | `docs/avalonia-parity.html` (+60/-60, 120 lines vs `-b`) | `test_avalonia_coverage.py` 11/11 pass; `test-plan-coverage.sh` 494 IDs pass; `avalonia_docs.py` + `bad_lines` + `port-dashboard.py` pass (0 fail) | Stacked on `-b`; rescouted 30 unique IDs / 60 rows across `features-controls` and `main-sync-2` (0 `stub` -> `wired`, 60 `stub`-updated; `theme-controls` and `feat-companion-ai-cloud-chat` held at `stub` for real WPF gaps tracked by open PRs #5182 and #5949). |

Totals across the stacked series (`be9ccf902a..97d09ddf25`): 105 unique stale IDs / 156 `<tr>` rows updated, 22 rows promoted `stub` -> `wired`, 134 `stub` rows updated with verified `sync/73-linux` and `origin/main` WPF `file:line` citations, 0 `verified` promotions, 0 CB rows touched.

## Skipped Rows With Reasons

1. **CB-owned areas excluded per brief (10 unique stub IDs)**:
   - Brain Drain (2): `views-studio-brain-drain-feature`, `feat-brain-drain-keep-clear` (`docs/avalonia-parity.html:447`).
   - Super / V2 (8): `super-preview-seed`, `super-corner`, `super-box`, `super-rows-b`, `super-stage`, `scrawl-a`, `froth-a`, `lights-down-a` (`docs/avalonia-parity.html:447,821,858`).
   - Note: 4 unported 7.4 lanes referenced in `docs/avalonia-main-sync-20261124.html:62` (`s20-friends-fold`, `s20-notification-history`, `s20-import-progress`, `s20-webcam-close`) are also unmerged on `sync/73-linux` with open PRs (#6075/#6115/#6149, #5937, #5939, #5804) and were left untouched. `s20-invite-dates` (PR #5792) and `s20-quest-video-copy` (PR #5802) were verified non-CB and already merged on `sync/73-linux` (`docs/avalonia-main-sync-20261125.html:93,185`) and updated on `-a`.
2. **Already rescouted on `sync/73-linux` or covered by open docs/rescout PRs (14 unique stub IDs)**:
   - Already rescouted in merged PR #5995 (`ab1886865d`): `shell-lab-tab`, `shell-audio-playback-devices`, `shell-webcam`, `views-tab-discord`, `views-tab-settings`, `chaos-effect-banner`.
   - Open PR #5991 (`avalonia-port/agy-rescout-1129`, base `sync/73-linux`): `shell-awareness`, `shell-exclusives`, `shell-keyword-triggers`, `shell-lab`, `shell-app-startup`, `barks-wpf-b`.
   - Open PR #5982 (`avalonia-port/agy-r3-5668-autonomy-docs`): `shell-autonomy`.
   - Open PR #5781 (`avalonia-port/s10-play-student-id`): `shell-play-tab`.
   - `docs/avalonia-main-sync-20261124.html` and `docs/avalonia-main-sync-20261125.html` were left untouched because open PR #6340 (`avalonia-port/agy-sync-ledger-totals`) edits those files.
3. **Audited and confirmed still accurate / not stale on `sync/73-linux` (53 unique stub IDs, left unchanged)**:
   - Bucket A `shell-platform` (8): `shell-ambient-fx`, `shell-just-drop`, `shell-remote-control`, `shell-spiral-room`, `shell-ui-updates`, `svc-discord-rich-presence`, `svc-media-session-watcher`, `game-prize-counter`.
   - Bucket B `windows` and `views` (2): `views-tab-graded-intake`, `host-wallpaper-service`.
   - Bucket C `features-controls` and `main-sync-2` (5): `ctrl-friends-rail-chip`, `chaos-flash-overlay`, `theme-inputs`, `feat-friends-open-tables`, `sparkles-claim`.
   - Bucket D `main-sync-19` and `main-sync-20` (38): `s19-dares-core-wire` (already updated by PR #5677) plus 37 unported `s19-*` / `s20-*` lanes (full list in `lane-wiki/scout-d-sync1920.md`).
4. **Already-accurate sibling duplicate rows left untouched (7 duplicate `<tr>` lines)**:
   - L131 (`ctrl-section-tab-strip`), L198 (`shell-clickthrough-overlays`), L530 (`feat-flash`), L561 (`ctrl-ambient-fx-canvas`), L610 (`chaos-gif-cascade`), L632 (`lab-gaze-minigame`), L664 (`chaos-estim-overlay`).

## Tests That Already Failed on `agy/base`

- None. All repo python3 ledger checks passed cleanly on `agy/base` (`be9ccf902a08f0beaad164fef369ffb3eee2e085`): `test_avalonia_coverage.py` (11/11 OK), `test-plan-coverage.sh` (494 distinct ledger IDs OK), `avalonia_docs.py` (self-check OK), `bad_lines` (port docs OK), and `port-dashboard.py` (OK). Because every branch is docs-only, no `dotnet test` run was required.
