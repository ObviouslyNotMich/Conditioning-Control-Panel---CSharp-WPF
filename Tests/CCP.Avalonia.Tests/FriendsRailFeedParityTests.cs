using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.VisualTree;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Platform;
using ConditioningControlPanel.Avalonia.Views.Controls;
using ConditioningControlPanel.Models;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.Friends;
using Xunit;

namespace CCP.Avalonia.Tests;

public sealed partial class FriendsDrawerTests
{
    // WPF FriendsRailChip.cs:76-133,184,406-414: look and popup border wiring are set from construction,
    // and OpenDrawer refreshes the tier plate and name before opening.
    [Fact]
    public Task RailChipInitialLookAndOpenDrawerRefreshTier() => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        ChipApp();
        var (svc, _) = Service();
        await svc.RefreshAsync();
        var saved = new CueState();
        saved.Quiet();
        var chip = new FriendsRailChip(svc);
        var window = new Window { Content = chip, Width = 400, Height = 500 };
        try
        {
            FriendsLanding.SfxGate = new FriendsSfxGate();
            var pill = Tagged<Border>(chip, "friends-chip-online")!;
            var badge = Tagged<Border>(chip, "friends-chip-unread")!;
            var face = Assert.IsType<Border>(chip.Children[0]);

            // Before attaching to a window, WPF already dressed the pill ring, glows and face border.
            Assert.Equal(new Thickness(2), pill.BorderThickness);
            Assert.Equal(Color.FromRgb(0x0E, 0x09, 0x19), Assert.IsAssignableFrom<ISolidColorBrush>(pill.BorderBrush).Color);
            Assert.Equal(1, pill.BoxShadow.Count);
            Assert.Equal(8, pill.BoxShadow[0].Blur);
            Assert.Equal(Color.FromArgb(0xB3, 0x5F, 0xFF, 0xD0), pill.BoxShadow[0].Color);
            Assert.Equal(1, badge.BoxShadow.Count);
            Assert.Equal(8, badge.BoxShadow[0].Blur);
            Assert.Equal(Color.FromArgb(0xB3, 0xFF, 0x5F, 0xB4), badge.BoxShadow[0].Color);
            Assert.Equal(new Thickness(1), face.BorderThickness);
            Assert.Same(Brushes.Transparent, face.BorderBrush);

            window.Show();
            Assert.DoesNotContain(chip.GetVisualDescendants().OfType<Image>(), i => Equals(i.Tag, "friends-tier-2"));

            // Tier/name changed while attached; opening via OpenDrawer (corner notice / Inbox) refreshes them.
            chip.Drawer.MeTier = () => 2;
            chip.Drawer.MeName = () => "Updated";
            chip.OpenDrawer("u_on");
            Assert.True(chip.IsOpen);
            Assert.Same(FriendsDrawer.Line2, face.BorderBrush);
            Assert.Equal(13, chip.GetVisualDescendants().OfType<Image>().Single(i => Equals(i.Tag, "friends-tier-2")).Height);
            Assert.StartsWith("Updated\n", (string)ToolTip.GetTip(chip)!);
            Assert.Equal("u_on", chip.Drawer.OpenId);

            chip.CloseDrawer();
            Assert.False(chip.IsOpen);
            Assert.Same(Brushes.Transparent, face.BorderBrush);
        }
        finally
        {
            try { window.Close(); svc.Dispose(); }
            finally { saved.Restore(); }
        }
    });

    // WPF FriendsDrawer.Feed.cs:178,184,313 (now :227,233,347): more/less and friend-row opens click
    // through FriendsLanding.Sfx; non-friend/right-click do not; suppression keeps the gate unspent.
    [Fact]
    public Task RailFeedClickCuesPlayThroughGateAndRespectSuppression() => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        ChipApp();
        var (svc, _) = Service();
        await svc.RefreshAsync();
        var oldFeed = FriendsHead.Feed;
        var feed = new FriendsFeed(() => "u_feed_cues");
        FriendsHead.Feed = feed;
        var t0 = DateTime.UtcNow.AddMinutes(-10);
        FriendEvent Ev(string key, string id, string name, int min) =>
            new(FriendEventKind.PokeReceived, id, name, t0.AddMinutes(min), key, Detail: PokeSet.Shipped[0]);
        feed.Add(Ev("a", "u_on", "Mia", 1));
        feed.Add(Ev("b", "u_stranger", "Kit", 2));
        feed.Add(Ev("c", "u_stranger", "Kit", 3));
        feed.Add(Ev("d", "u_stranger", "Kit", 4));
        feed.MarkAllRead();

        var chip = new FriendsRailChip(svc);
        var d = chip.Drawer;
        var tags = new List<string>();
        var saved = new CueState();
        saved.Quiet();
        try
        {
            CoreAudio.IsOutputSuppressedProvider = () => false;
            CoreAudio.PlayOneShotProvider = (_, _, tag, _, _) => tags.Add(tag);
            CoreModArt.AudioOverridePathProvider = _ => typeof(FriendsDrawerTests).Assembly.Location;
            FriendsLanding.SfxGate = new FriendsSfxGate();
            FriendsLanding.SfxNow = SfxStep;
            CoreSettings.Current.MasterVolume = 50;

            d.OnOpened();
            Assert.Equal(FriendsFeedRules.FoldMin, d.FeedLineKeys.Count);

            Click(d, "friends-feed-more");
            Assert.Equal(4, d.FeedLineKeys.Count);
            Assert.Equal(new[] { "friends-click" }, tags);

            tags.Clear();
            Click(d, "friends-feed-less");
            Assert.Equal(FriendsFeedRules.FoldMin, d.FeedLineKeys.Count);
            Assert.Equal(new[] { "friends-click" }, tags);

            // Expand to reach both friend ("a" -> u_on) and non-friend ("b" -> u_stranger) rows.
            Click(d, "friends-feed-more");
            tags.Clear();

            var friendRow = Tagged<Border>(d, "friends-feed-line:a")!;
            var strangerRow = Tagged<Border>(d, "friends-feed-line:b")!;
            var pointer = new Pointer(Pointer.GetNextFreeId(), PointerType.Mouse, isPrimary: true);

            // Right-release on a friend row does not click or open.
            friendRow.RaiseEvent(new PointerReleasedEventArgs(
                friendRow, pointer, friendRow, new Point(2, 2), 0,
                new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.RightButtonReleased),
                KeyModifiers.None, MouseButton.Right));
            Assert.Empty(tags);
            Assert.Null(d.OpenId);

            // Left-release on a non-friend row does not click or open.
            strangerRow.RaiseEvent(new PointerReleasedEventArgs(
                strangerRow, pointer, strangerRow, new Point(2, 2), 0,
                new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased),
                KeyModifiers.None, MouseButton.Left));
            Assert.Empty(tags);
            Assert.Null(d.OpenId);

            // Left-release on a friend row plays friends-click and opens their card.
            friendRow.RaiseEvent(new PointerReleasedEventArgs(
                friendRow, pointer, friendRow, new Point(2, 2), 0,
                new PointerPointProperties(RawInputModifiers.None, PointerUpdateKind.LeftButtonReleased),
                KeyModifiers.None, MouseButton.Left));
            Assert.Equal(new[] { "friends-click" }, tags);
            Assert.Equal("u_on", d.OpenId);

            // Keyboard Enter and Space on a friend row also click and open.
            foreach (var key in new[] { Key.Enter, Key.Space })
            {
                d.Toggle("u_on");
                Assert.Null(d.OpenId);
                tags.Clear();
                friendRow = Tagged<Border>(d, "friends-feed-line:a")!;
                friendRow.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = key, Source = friendRow });
                Assert.Equal(new[] { "friends-click" }, tags);
                Assert.Equal("u_on", d.OpenId);
            }

            // Suppression and mute keep feed clicks silent without consuming the sound gate.
            tags.Clear();
            FriendsLanding.SfxGate = new FriendsSfxGate();
            CoreAudio.IsOutputSuppressedProvider = () => true;
            Click(d, "friends-feed-less");
            Assert.Empty(tags);
            Assert.True(FriendsLanding.SfxGate.TryPass(DateTime.MinValue.AddSeconds(1), false));

            CoreAudio.IsOutputSuppressedProvider = () => false;
            CoreSettings.Current.MasterVolume = 0;
            FriendsLanding.SfxGate = new FriendsSfxGate();
            Click(d, "friends-feed-more");
            Assert.Empty(tags);
            Assert.True(FriendsLanding.SfxGate.TryPass(DateTime.MinValue.AddSeconds(1), false));
        }
        finally
        {
            d.OnClosed();
            FriendsHead.Feed = oldFeed;
            svc.Dispose();
            saved.Restore();
        }
    });

    // WPF FriendsDrawer.Feed.cs:334-344 (now :368-378) and Juice.cs:24-29: Reduced/Gentle/OS-off
    // slide-in runs at half amplitude (-6 -> 0, BackEase 0.2) and settles cleanly.
    [Theory]
    [InlineData(MotionLevel.Reduced, false, true)]
    [InlineData(MotionLevel.Full, true, true)]
    [InlineData(MotionLevel.Full, false, false)]
    public Task RailFeedSlideInHonoursReducedAndGentleMotionPlayback(MotionLevel level, bool gentle, bool osAnimations) => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        ChipApp();
        var settings = CoreSettings.Current;
        var oldMotion = (settings.MotionLevel, settings.GentleVisuals, UiMotionPreference.OsProbe);
        var oldFeed = FriendsHead.Feed;
        settings.MotionLevel = level;
        settings.GentleVisuals = gentle;
        UiMotionPreference.OsProbe = () => osAnimations;
        UiMotionPreference.CacheStamp = long.MinValue;

        var rowClock = new FeedStepClock();
        var feed = new FriendsFeed(() => "u_reduced_slide");
        FriendsHead.Feed = feed;
        var (svc, _) = Service();
        await svc.RefreshAsync();
        var drawer = new FriendsDrawer(svc, asPage: true);
        drawer.SetValue(FeedStepClock.Property, rowClock.Instance);
        var window = new Window { Width = 800, Height = 600, Content = drawer };
        window.Show();
        var now = DateTime.UtcNow;
        FriendEvent Ev(string key, int seconds) =>
            new(FriendEventKind.PokeReceived, "u_on", "Mia", now.AddSeconds(seconds), key, Detail: PokeSet.Shipped[0]);
        try
        {
            feed.Add(Ev("first", 0));
            drawer.OnOpened();
            for (var pass = 0; pass < 3; pass++)
                foreach (var control in drawer.GetLogicalDescendants().OfType<global::Avalonia.Controls.Primitives.TemplatedControl>().ToArray())
                    control.ApplyTemplate();
            Assert.True(drawer.FeedSection.IsAttachedToVisualTree());

            feed.Add(Ev("second", 1));
            var row = Tagged<Border>(drawer, "friends-feed-line:second")!;
            rowClock.Step(0);
            Assert.Equal(-6, row.RenderTransform!.Value.M31, 4);
            Assert.Equal(0, row.Opacity, 4);

            // At t = 0.5, BackEaseOut(amplitude = 0.2): eased = 1 - (0.5^3 - 0.5*0.2*sin(0.5*pi)) = 0.975 -> X = -6 * (1 - 0.975) = -0.15.
            rowClock.Step(140);
            Assert.Equal(-0.15, row.RenderTransform!.Value.M31, 4);
            Assert.Equal(0.5, row.Opacity, 4);

            rowClock.Step(280);
            rowClock.Step(281);
            Assert.Equal(0, row.RenderTransform!.Value.M31, 6);
            Assert.Equal(1, row.Opacity, 6);
            Assert.False(rowClock.Watching);
        }
        finally
        {
            drawer.OnClosed();
            window.Close();
            svc.Dispose();
            FriendsHead.Feed = oldFeed;
            (settings.MotionLevel, settings.GentleVisuals, UiMotionPreference.OsProbe) = oldMotion;
            UiMotionPreference.CacheStamp = long.MinValue;
        }
    });
}
