# Open PR Overlap Checks

Checked on 2026-11-29 against `agy/base` (`ab1886865d`) by fetching PR head branches from `origin` and grepping their diffs against their merge-base with `agy/base`:

- **PR #5889** (`avalonia-port/cloud-r72-s12-shell-global-hotkeys-1`, OPEN): Wayland EMI summon shortcut (`PortalEmiHotkey`). Zero overlap with summon/dismiss beats or `EmiNudges`.
- **PR #3956** (`avalonia-port/cloud-r72-row3-win-tutorial-overlay`, OPEN): Summon EMI for shell guides (`TutorialService`). Zero overlap with summon/dismiss beats or `EmiNudges`.
- **PR #5276** (`avalonia-port/cloud-r72-row8-win-emi-desk--emi-no-media-yet`, OPEN): Empty local library announcement (`CancelEmptyLibraryBeat` and `EmiDeskSummonBeatsTests`). Does not add `backSoon`, `weekend`, `bedtimeBroken`, silent `dismissed` + `_lastDismissUtc`, or `EmiNudges`.
- **PR #4645** (`avalonia-port/cloud-r72-row7-shell-settings--tour-end-book-offer`, OPEN): Book offer after tours (`EmiBookOffer`). Only rewords the class comment in `EmiDeskService.cs` and filters `"dismissed"` in `EmiBookOffer`. Does not implement summon/dismiss beats or `EmiNudges`.
- **PR #4373** (`avalonia-port/cloud-r72-row6-shell-settings--tour-speech-voice`, OPEN): Tour typing ticks (`EmiDeskWindow.TourSpeech.cs`, `EmiVoxOutput`). Only rewords the class comment in `EmiDeskService.cs`. Does not implement summon/dismiss beats.

Conclusion on 2026-11-29: Both rows (`s12-emi-summon-beats` and `s12-emi-nudges`) are clear to implement.
