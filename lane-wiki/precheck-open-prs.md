# Open PR and Fork Pre-Check (2026-12-01)

Checked on 2026-12-01 against `CC-Labs-it/Conditioning-Control-Panel` open PRs and `ObviouslyNotMich/Conditioning-Control-Panel---CSharp-WPF` fork refs.

## Fork branch check (`git ls-remote fork`)
- `refs/heads/agy/s14-assets-packs-strip`: absent
- `refs/heads/agy/s14-assets-packs-preview`: absent
- `refs/heads/agy/s14-quests-weekly-hover`: absent
- `refs/heads/agy/s14-quests-open-sfx`: absent

## Open PR overlap check (touching target files)
- PR #5802 (`avalonia-port/cloud-r72-s20-quest-video-copy`, base `sync/73-linux`): touches `QuestsTabView.Quests.cs` only for video quest copy clarification. Does not implement weekly hover or QuestSfx.
- PR #5902 (`avalonia-port/cloud-r72-s19-quest-hover`, base `sync/73-linux`): touches `DailyQuestCard.axaml` and `DailyQuestCard.axaml.cs` for daily card navigation hint only. Does not touch `QuestsTabView.axaml` or `QuestsTabView.Quests.cs` (weekly hover). Useful style reference for GoHint pattern.
- PR #5980 (`avalonia-port/agy-shell-ui-updates`, base `sync/73-linux`): touches `AssetsTabView.axaml.cs` for Assets Refresh queue reset. Does not touch Content Packs strip or preview.
- PR #6040 (`avalonia-port/agy-s14-assets-source-switch`, base `sync/73-linux`): touches `AssetsTabView.axaml.cs` for source switch and preset writes reloading asset pools. Does not touch Content Packs strip or preview.
- PR #3653 (`avalonia-port/cloud-r72-need-sync7-scrolller-g`, base `port/7.2`): touches `AssetsTabView.axaml` for OnlineMeterRing. Unrelated to Content Packs strip.

Conclusion: all four rows are unclaimed and not implemented by any open PR as of 2026-12-01.
