# Lane Wiki: agy17-ledger-stale

Started 2026-12-05 on `CC-Labs-it/Conditioning-Control-Panel@be9ccf902a08f0beaad164fef369ffb3eee2e085` (`sync/73-linux`, local branch `agy/base`).

## Reference & Rules
- [setup-and-rules.md](setup-and-rules.md): Base SHAs, CB and open-PR exclusions, ledger formatting and verification rules, and python check commands.
- [decisions.md](decisions.md): Stacked 3-branch split (`-a`, `-b`, `-c`), CB exclusions (`s20-invite-dates`/`s20-quest-video-copy` non-CB), and strict `stub` vs `wired` criteria.

## Scout Findings (all read-only against `be9ccf902a` vs `origin/main@19cf63a29d`)
- [scout-a-shell.md](scout-a-shell.md): Bucket A (`shell-platform`, 37 unique IDs): 2 `stub`->`wired` stale duplicates, 27 stale `stub` IDs, 8 accurate.
- [scout-b-views.md](scout-b-views.md): Bucket B (`windows` + `views`, 24 unique IDs): 2 `stub`->`wired` candidates, 20 stale `stub` IDs, 2 accurate.
- [scout-c-features.md](scout-c-features.md): Bucket C (`features-controls` + `main-sync-2`, 35 unique IDs): 2 `stub`->`wired` candidates, 24 primary stale `stub` IDs, 4 duplicate-only stale `stub` IDs, 5 accurate.
- [scout-d-sync1920.md](scout-d-sync1920.md): Bucket D (`main-sync-19` + `main-sync-20`, 66 unique IDs): 19 `stub`->`wired`, 5 partial `stub` updates, 4 CB/7.4 skipped, 38 accurate.

## Row Decisions & Pushed Branches (Stacked Plan)
- `agy/s21-ledger-stale-a` (base `sync/73-linux@be9ccf902a`): pushed `bc43cecf18484cb1e742003b20d5fd0909af6d46` (24 rows, +24/-24, 17 `stub`->`wired`, 7 `stub`-updated, verifier PASS).
- `agy/s21-ledger-stale-b` (stacked on `-a`): pushed `f31b8139e460374b93d947a6db9f9708823534cd` (51 IDs / 72 rows, +72/-72, 5 `stub`->`wired`, 67 `stub`-updated, verifier PASS after L79 fix).
- `agy/s21-ledger-stale-c` (stacked on `-b`): pushed `97d09ddf259992b50ab67080e72441cd64cba4c8` (30 IDs / 60 rows, +60/-60, 0 `stub`->`wired`, 60 `stub`-updated, verifier PASS on first try).

## Friction & Retro
- [friction-html-tags.md](friction-html-tags.md): Pre-existing stray mid-note `</td>` on L79 (`shell-browser`) caught by verifier; added 5-`<td>`/5-`</td>` + `parse_row` assertion for `-c`.
- [retro.md](retro.md): End-of-lane retrospective on `worker-b` (`agy/s21-ledger-stale-b`), identifying 4 concrete environment and process improvements.
