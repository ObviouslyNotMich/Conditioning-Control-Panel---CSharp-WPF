using System;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Platform;
using ConditioningControlPanel.Avalonia.Views.Windows.EmiDesk;
using ConditioningControlPanel.Models;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.EmiDesk;
using Xunit;

namespace CCP.Avalonia.Tests;

public class EmiDeskPropTests
{
    private static T Field<T>(EmiDeskWindow d, string n) =>
        (T)typeof(EmiDeskWindow).GetField(n, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(d)!;

    private static Task WithDesk(Func<EmiDeskWindow, Task> body) => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        if (Application.Current is null)
            global::ConditioningControlPanel.Avalonia.Program.BuildAvaloniaApp().UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
        using var scope = new EmiTestScope();
        var (oldSet, oldProbe) = (CoreSettings.ServiceProvider, UiMotionPreference.OsProbe);
        var settings = new SettingsService();
        CoreSettings.ServiceProvider = () => settings;
        UiMotionPreference.OsProbe = () => true; UiMotionPreference.CacheStamp = long.MinValue;
        (CoreSettings.Current.MotionLevel, CoreSettings.Current.GentleVisuals) = (MotionLevel.Full, false);
        var desk = new EmiDeskWindow { AlivePointer = () => null };
        try { desk.Show(); Dispatcher.UIThread.RunJobs(); await body(desk); }
        finally { desk.ShutDown(); UiMotionPreference.OsProbe = oldProbe; UiMotionPreference.CacheStamp = long.MinValue; CoreSettings.ServiceProvider = oldSet; }
    });

    [Fact]
    public Task ShowPropLoadsSizesAnchorsTiltsResizesAndIgnoresUnknownKeys() => WithDesk(desk =>
    {
        var img = Field<Image>(desk, "_propImage");
        var tg = Assert.IsType<TransformGroup>(img.RenderTransform);
        var (tilt, rise) = (Assert.IsType<RotateTransform>(tg.Children[0]), Assert.IsType<TranslateTransform>(tg.Children[1]));

        desk.ShowProp("phone", 5000);
        double bw = desk.BodyWidth, bh = bw * EmiDeskWindow.BodyAspect;
        Assert.True(desk.PropUp); Assert.True(img.IsVisible); Assert.NotNull(img.Source);
        Assert.Equal(bh * 0.26, img.Height, 2); Assert.Equal(img.Height * (98.0 / 170.0), img.Width, 2);
        Assert.Equal(bw * (1 - EmiProps.RightFrac), img.Margin.Right, 2); Assert.Equal(bh * (1 - EmiProps.BottomFrac), img.Margin.Bottom, 2);
        Assert.Equal(7, tilt.Angle, 2);

        desk.ShowProp("punchcard", 5000);
        Assert.Equal(bw * 0.25, img.Width, 2); Assert.Equal(4, tilt.Angle, 2);
        var src = img.Source;
        desk.ShowProp("unknown-key"); desk.ShowProp(null);
        Assert.True(desk.PropUp); Assert.Same(src, img.Source); Assert.Equal(4, tilt.Angle, 2);

        desk.ApplyBodyWidth(300);
        Assert.Equal(300 * 0.25, img.Width, 2); Assert.Equal(300 * (1 - EmiProps.RightFrac), img.Margin.Right, 2);

        CoreSettings.Current.MotionLevel = MotionLevel.Off;
        desk.ShowProp("clipboard", 5000);
        Assert.True(desk.PropUp); Assert.True(img.IsVisible); Assert.Equal(0, rise.Y);
        return Task.CompletedTask;
    });

    [Fact]
    public Task PlayChainHideStopAliveAndPanicClearActiveProp() => WithDesk(async desk =>
    {
        var img = Field<Image>(desk, "_propImage");
        var rise = (TranslateTransform)((TransformGroup)img.RenderTransform!).Children[1];

        desk.ShowProp("phone", 5000);
        desk.PlayChain(new EmiChain("prop", "test", new[] { new EmiFrame("-_-", 500) }, BodyFrame: "idle"));
        Assert.True(desk.PropUp); Assert.True(img.IsVisible);

        desk.PlayChain("glance");
        Assert.False(desk.PropUp);
        for (int i = 0; i < 30 && img.IsVisible; i++) { await Task.Delay(20); Dispatcher.UIThread.RunJobs(); }
        Assert.False(img.IsVisible); Assert.Null(img.Source); desk.CancelChain();

        desk.ShowProp("clipboard", 5000); desk.HideProp(animate: false); desk.HideProp(animate: false);
        Assert.False(desk.PropUp); Assert.False(img.IsVisible); Assert.Null(img.Source); Assert.Equal(0, rise.Y);

        desk.ShowProp("phone", 5000); desk.Hide(); Dispatcher.UIThread.RunJobs();
        Assert.False(desk.PropUp); Assert.False(img.IsVisible); Assert.Null(img.Source);

        desk.Show(); Dispatcher.UIThread.RunJobs(); desk.ShowProp("phone", 5000); desk.StopChainForPanic();
        Assert.False(desk.PropUp); Assert.False(img.IsVisible); Assert.Null(img.Source);
    });

    [Fact]
    public Task FidgetPropBeatRunsRealPropChainNudgesGazeAndAvoidsImmediateRepeat() => WithDesk(desk =>
    {
        var now = DateTime.UtcNow;
        var img = Field<Image>(desk, "_propImage");
        desk.AliveUtcNow = () => now; desk.StretchDue = DateTime.MaxValue;
        desk.PropBeatOverride = null; desk.FidgetPickOverride = () => EmiFidget.Prop;

        desk.FidgetDue = now; desk.PollGaze();
        Assert.True(desk.PropUp); Assert.True(img.IsVisible);
        var chain = desk.ChainPlayer.Current;
        Assert.NotNull(chain); Assert.Equal("prop", chain.Id); Assert.Equal("idle", chain.BodyFrame);
        Assert.Equal(EmiProps.Face, desk.Face); Assert.Equal(2, chain.Seq.Count);
        Assert.Equal(EmiProps.Face, chain.Seq[0].Text); Assert.Equal(EmiProps.DoneFace, chain.Seq[1].Text);

        desk.CancelChain(); now = now.AddMilliseconds(100); desk.PollGaze();
        Assert.True(desk.AliveGazeX > 0 && desk.AliveGazeY > 0);

        string prev = Field<string>(desk, "_propKey");
        for (int i = 0; i < 5; i++)
        {
            desk.HideProp(animate: false); now = now.AddSeconds(1); desk.FidgetDue = now; desk.PollGaze();
            string next = Field<string>(desk, "_propKey");
            Assert.NotEqual(prev, next); prev = next; desk.CancelChain();
        }
        return Task.CompletedTask;
    });
}
