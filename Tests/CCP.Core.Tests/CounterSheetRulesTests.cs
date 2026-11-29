using ConditioningControlPanel.Models;
using ConditioningControlPanel.Services.PrizeCounter;
using Xunit;

namespace CCP.Core.Tests;

/// <summary>Core CounterSheetRules: door routing, frame bounds, second press, motion curves, and reuse rules.</summary>
public sealed class CounterSheetRulesTests
{
    [Theory]
    [InlineData("launcher", false, true), InlineData("wallet", false, true), InlineData("wallet", true, false)]
    [InlineData("glassroad", false, false), InlineData("piecebypiece", false, false), InlineData("backroom", false, false)]
    [InlineData("rain-wardrobe", false, false), InlineData(null, false, false)]
    public void GetsSheet_MatchesWalletDoorsWithoutOpener(string? from, bool hasOpener, bool expected)
        => Assert.Equal(expected, CounterSheetRules.GetsSheet(from, hasOpener));

    [Fact]
    public void GameDoorsAndSurfaceArbitration_FollowContract()
    {
        Assert.Equal(new[] { "glassroad", "piecebypiece", "backroom", "rain-wardrobe" }, PrizeCounterRules.GameDoors);
        foreach (var door in PrizeCounterRules.GameDoors)
        {
            Assert.True(CounterSheetRules.IsGameDoor(door));
            Assert.Equal(CounterSheetRules.Surface.GameSheet, CounterSheetRules.PickSurface(door, true, false));
            Assert.Equal(CounterSheetRules.Surface.Window, CounterSheetRules.PickSurface(door, true, true));
            Assert.Equal(CounterSheetRules.Door.None, CounterSheetRules.PickDoor(door, true, true));
        }
        Assert.Equal(CounterSheetRules.Surface.DoorSheet, CounterSheetRules.PickSurface("wallet", false, false));
        Assert.Equal(CounterSheetRules.Surface.Window, CounterSheetRules.PickSurface("wallet", true, false));
        Assert.True(CounterSheetRules.ClosesOpenFirst(CounterSheetRules.Surface.Window, CounterSheetRules.Surface.GameSheet, false));
        Assert.False(CounterSheetRules.ClosesOpenFirst(CounterSheetRules.Surface.Window, CounterSheetRules.Surface.DoorSheet, false));
        Assert.True(CounterSheetRules.ClosesOpenFirst(CounterSheetRules.Surface.DoorSheet, CounterSheetRules.Surface.Window, false));
        Assert.False(CounterSheetRules.ClosesOpenFirst(CounterSheetRules.Surface.DoorSheet, CounterSheetRules.Surface.DoorSheet, true));
        Assert.Equal(("failed", PrizeCounterRules.CloseFailed, PrizeCounterRules.CloseBack),
            (CounterSheetRules.WhyFailed, CounterSheetRules.SheetCloseReason(CounterSheetRules.WhyFailed), CounterSheetRules.SheetCloseReason("scrim")));
    }

    [Theory]
    [InlineData("launcher", true, true, "Launcher"), InlineData("launcher", false, true, "Panel")]
    [InlineData("wallet", true, true, "Panel"), InlineData("wallet", true, false, "Launcher")]
    [InlineData("wallet", false, false, "None"), InlineData("backroom", true, true, "None")]
    public void PickDoor_PrefersOwnWindowThenFallsBack(string from, bool launcherUp, bool panelUp, string expected)
        => Assert.Equal(expected, CounterSheetRules.PickDoor(from, launcherUp, panelUp).ToString());

    [Fact]
    public void FrameAndPress_ComputeBoundsAndToggleOnSecondPress()
    {
        Assert.Equal(new SheetRect(8, 48, 1264, 740), CounterSheetRules.Frame(new SheetSize(1280, 800), new SheetRect(0, 0, 1280, 48), 8, 12, 360, 240)!.Value);
        var panel = CounterSheetRules.Frame(new SheetSize(1500, 900), new SheetRect(100, 40, 1400, 50), 8, 12, 360, 240)!.Value;
        Assert.Equal((100.0, 90.0, 1492.0, 888.0), (panel.Left, panel.Top, panel.Right, panel.Bottom));
        Assert.NotNull(CounterSheetRules.Frame(new SheetSize(800, 300), new SheetRect(0, 0, 800, 48), 8, 12, 360, 240));
        Assert.Null(CounterSheetRules.Frame(new SheetSize(800, 299), new SheetRect(0, 0, 800, 48), 8, 12, 360, 240));
        Assert.Null(CounterSheetRules.Frame(new SheetSize(370, 600), new SheetRect(0, 0, 370, 48), 8, 12, 360, 240));
        Assert.Null(CounterSheetRules.Frame(new SheetSize(0, 0), new SheetRect(0, 0, 10, 10), 8, 12, 360, 240));
        Assert.Null(CounterSheetRules.Frame(new SheetSize(800, 600), SheetRect.Empty, 8, 12, 360, 240));
        Assert.Null(CounterSheetRules.Frame(new SheetSize(double.NaN, 600), new SheetRect(0, 0, 800, 48), 8, 12, 360, 240));
        Assert.Equal((CounterSheetRules.Press.Close, CounterSheetRules.Press.Open), (CounterSheetRules.OnPress(true), CounterSheetRules.OnPress(false)));
    }

    [Theory]
    [InlineData(MotionLevel.Full, false, 280, 280, 120), InlineData(MotionLevel.Reduced, false, 140, 140, 60)]
    [InlineData(MotionLevel.Off, false, 0, 0, 0), InlineData(MotionLevel.Off, true, 0, 0, 0), InlineData(MotionLevel.Reduced, true, 0, 300, 300)]
    public void MotionDurations_RespectLevelAndGentle(MotionLevel level, bool gentle, int slideMs, int scrimMs, int edgeMs)
        => Assert.Equal((slideMs, scrimMs, edgeMs),
            (CounterSheetRules.SlideDurationMs(level, gentle), CounterSheetRules.ScrimMs(level, gentle), CounterSheetRules.EdgeFadeMs(level, gentle)));

    [Fact]
    public void CurvesConstantsAndReuseHelpers_HoldExpectedBounds()
    {
        Assert.Equal("https://ccp.game/prizecounter/sheet.html", CounterSheetRules.SheetUrl);
        Assert.Equal((44.0, 40.0, 28.0), (CounterSheetRules.SideInsetDip, CounterSheetRules.BottomInsetDip, CounterSheetRules.GameTopDip));
        Assert.Equal((0.0, 1.0, 1.0), (CounterSheetRules.EaseOut(0), CounterSheetRules.EaseOut(1), CounterSheetRules.EaseOut(double.NaN)));
        Assert.Equal((600.0, 150.0, 0.0), (CounterSheetRules.SlideOffset(0, 600), CounterSheetRules.SlideOffset(0.75, 600), CounterSheetRules.SlideOffset(1, 600)));
        Assert.Equal(0.0, CounterSheetRules.OvershootDip(MotionLevel.Off, false, 500));
        Assert.True(CounterSheetRules.OvershootDip(MotionLevel.Full, false, 500) > 0);
        Assert.Equal(0.0, CounterSheetRules.OpenOffset(1, 500, 10), precision: 6);
        Assert.Equal((true, false), (CounterSheetRules.NeedsReset(true, true), CounterSheetRules.NeedsReset(true, false)));
        Assert.Equal((true, false), (CounterSheetRules.HoldsSlide(true, true, false, true, 0), CounterSheetRules.HoldsSlide(false, true, false, true, 0)));
        Assert.Equal(((0.0, 0), (0.12, 700)), (CounterSheetRules.StarPulse(MotionLevel.Off, false), CounterSheetRules.StarPulse(MotionLevel.Full, false)));
    }
}
