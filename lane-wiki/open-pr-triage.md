# Open-PR Triage Notes (`agy3-scout6`)

Tracks recurring open-PR overlaps and patterns across the 558 open PRs fetched from `CC-Labs-it/Conditioning-Control-Panel` on 2026-11-29 (index at `/tmp/scout6_prs/pr_files_index.json`).

## Entries
- On 2026-11-29, initial title/branch scan flagged active open PRs touching several target rows on `port/7.2` and `sync/73-linux` (including `#5989`, `#5980`, `#5967`, `#5966`, `#5962`, `#5953`, `#5882`, `#5879`, `#5878`, `#5776`, `#5758`, `#5704`, `#5182`). Each worker verifies against actual unified diffs before marking a gap `TAKEN` or `FREE`.
- On 2026-11-29, adopted a uniform policy for open PR `#2224` (`avalonia-port/rows-companion-tab <- parity/trunk`, draft, 2026-10-09, 1,925 files): because `#2224` is still open on `CC-Labs-it/Conditioning-Control-Panel`, any symbol verified in `#2224`'s diff (`FontPicker.Resolve`, `setting_subliminal_solid_mode`, `tooltip_subliminal_font_any_installed`, `NavEdgeSpur` template anchor, 3-stop `BuildNavDoorGlow` halo) is marked `TAKEN (#2224)` with an explicit stale-7.1.5-draft caveat for maintainers.
- On 2026-11-29, verified PR `#5871` (`port/7.2 <- avalonia-port/cloud-r72-s12-shell-ui-updates-1`) against its actual net diff (`8dbd2ad6c0`): despite its title ("refresh ambient loops on auto performance changes"), the head commit reverted `RaiseMotionGateChanged()` and asserts `Assert.Equal(0, gates)`. Lesson: never trust PR titles — always inspect the actual unified diff (`pr_tools.py grep` / `git diff`).
- On 2026-11-29, verified several open PRs are docs-only and do NOT take code gaps: `#5800` (`SubliminalPreviewScene`), `#5897` (Readable Rows), `#5909` (`AssetsNudge`), `#5142` (Gaze Brain Drain pulse).
