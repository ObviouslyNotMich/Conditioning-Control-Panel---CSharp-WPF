# Row 3: s16-coreflash-disabled-recheck (2026-12-02)

- Status: done (verified PASS and pushed to `fork`)
- Branch: `agy/s16-coreflash-disabled-recheck`
- START: `origin/avalonia-port/agy-s12-flash-natasha-dodge` (`ad7690b5531913017879da38ba3a513c2677a9a7`)
- Pushed commit: `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF@3b91a4e3adddba16ec863bee9999989c4af5dde3` (author-amended from verified commit `a759234333a7110d74d97d4171be889c7d18db1e` after fixing `~/.gitconfig`)
- Diff size: 6 files changed, 230 insertions(+), 16 deletions(-) (246 changed lines)

## Decisions and Findings
- On 2026-12-02, verified no open PR (`#6005`, `#6006`, `#5997`, `#5977`, `#6229`, `#6194`, `#5931`, `#3999`, `#5327`) already ported `CoreFlash` #1377 disabled recheck or `FlashOverlay.ReloadAssets` pool reset.
- Kept `DisabledRecheck` (5 s), `MinIntervalSeconds` (3), and `NextIntervalSeconds` on `CoreFlash` rather than duplicating WPF's `ConditioningControlPanel.Services.FlashScheduleRule` across `InternalsVisibleTo`.
- `ReloadAssets()` clears `VoiceQueue` under lock, resets `DiskBag` under lock, calls `PackImages.ResetShuffle()`, and sweeps pack temps via `PackImages.CleanupTemps()`.
- Verified tests on 2026-12-02: `CoreFlashScheduleTests` 17/17 pass; `FlashPickTests` 4/4 pass; `core-guards.sh` passed.
- WPF references checked on `origin/main` (`5c1cbd82f`): `ConditioningControlPanel/Services/Flash/FlashScheduleRule.cs:13-34` and `ConditioningControlPanel/Services/Flash/FlashService.cs:525-531,884-896,915-946`.
