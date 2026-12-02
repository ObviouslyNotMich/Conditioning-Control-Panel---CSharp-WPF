# Baseline Test Run on `agy/base`

Date: 2026-12-02
Commit: `CC-Labs-it/Conditioning-Control-Panel@ab1886865dc0654fd70e156242bf79562fd8ac83` (`sync/73-linux`)

Command:
`flock /tmp/dotnet.lock dotnet test Tests/CCP.Avalonia.Tests/CCP.Avalonia.Tests.csproj -c Release --filter "FullyQualifiedName~ChaosDvdOverlayTests|FullyQualifiedName~ChaosDvdVideoRestackTests|FullyQualifiedName~AmbientFxAdditiveTests|FullyQualifiedName~VaultMotesTests"`

Result: 14 passed, 1 failed, 0 skipped (15 total).

Pre-existing failure observed in combined run:
- `CCP.Avalonia.Tests.ChaosDvdVideoRestackTests.VideoEventsAndPlayingTicksKeepDvdBelowClockChromeAndBubbles`
  `Assert.Contains() Failure: Item not found in collection (Collection: [], Not found: "watch")` at `Tests/CCP.Avalonia.Tests/ChaosDvdVideoRestackTests.cs:146` (invoked from `:173`).
  Follow-up check on 2026-12-02: running `ChaosDvdVideoRestackTests` standalone on `agy/base` passed 2/2 (`Passed: 2, Failed: 0, Skipped: 0, Total: 2`), confirming this is a pre-existing cross-class test isolation interaction when run in the same `testhost` process as `AmbientFxAdditiveTests`/`VaultMotesTests`.
