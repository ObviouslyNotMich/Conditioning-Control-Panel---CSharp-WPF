# Row 3 (`s20-mod-creator-draft`) Blocked on PR #5776

Dated: 2026-11-29 (inspected `CC-Labs-it/Conditioning-Control-Panel` PR #5776 `a1f9086e5` vs `origin/port/7.2@8e67dba1d` and `origin/sync/73-linux@ab1886865d`).

## Findings
1. **Exceeds ~600-line PR cap before any new work**: PR #5776 (`avalonia-port/cloud-r72-s11-win-mod-creator-2`) already has `17 files changed, 1134 insertions(+), 2 deletions(-)` (1,136 changed lines) against its merge-base `origin/port/7.2` (`8e67dba1d`). Adding `s20-mod-creator-draft` (~400+ lines across `ModCreatorDraftStore`, `ModCreatorDraftGate`, `ModCreatorWindow.Draft`, `ModManagerDialog`, tests) would push the PR to ~1,550+ lines, far above the ~600-line limit in rule 5.
2. **PR base mismatch (`port/7.2` vs `sync/73-linux`)**: Unlike PR #5905 and PR #5674 (both already merged with `sync/73-linux` and targeting `sync/73-linux`), PR #5776 targets `port/7.2`. Its head `a1f9086e5` does not contain `sync/73-linux` (`ab1886865d`), so `ConditioningControlPanel/Services/ModCreatorDraftStore.cs`, `ConditioningControlPanel/Services/ModCreatorDraftGate.cs`, `docs/avalonia-main-sync-20261125.html`, and the five `mod_draft_*` localization keys do not exist on the START ref. Rule 6 permits merging `origin/<PR base>` (`origin/port/7.2`, which also lacks them), not `origin/sync/73-linux`.

## Decision
On 2026-11-29, stopped `s20-mod-creator-draft` as `blocked` per rule 5 ("if a row cannot fit, stop it and say so in the report") rather than pushing a broken or >1,500-line PR. To unblock later: either land PR #5776 first and start `s20-mod-creator-draft` fresh from `sync/73-linux`, or restack PR #5776 onto `sync/73-linux` with an explicit waiver on the 600-line cap.
