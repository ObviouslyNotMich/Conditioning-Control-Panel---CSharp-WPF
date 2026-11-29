using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CCP.Avalonia.Testing;
using ConditioningControlPanel;
using ConditioningControlPanel.Avalonia.Platform;
using ConditioningControlPanel.Avalonia.Views.Deeper;
using ConditioningControlPanel.Avalonia.Views.Windows;
using ConditioningControlPanel.Localization;
using ConditioningControlPanel.Models.Deeper;
using ConditioningControlPanel.Services.Deeper;
using Xunit;

namespace CCP.Avalonia.Tests;

[Collection(RunsAloneCollection.Name)]
public sealed class DeeperEditorPartBTests
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static void Setup()
    {
        if (Application.Current is null)
            global::ConditioningControlPanel.Avalonia.Program.BuildAvaloniaApp().UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
    }
    private static object? Field(DeeperEditorWindow w, string n) => typeof(DeeperEditorWindow).GetField(n, Private)!.GetValue(w);
    private static void SetField(DeeperEditorWindow w, string n, object? v) => typeof(DeeperEditorWindow).GetField(n, Private)!.SetValue(w, v);
    private static void Call(DeeperEditorWindow w, string n, params object?[] a) { typeof(DeeperEditorWindow).GetMethod(n, Private)!.Invoke(w, a); Dispatcher.UIThread.RunJobs(); }
    private static Enhancement Model(DeeperEditorWindow w) => (Enhancement)Field(w, "_enhancement")!;
    private static void PressKey(Window w, Key k, KeyModifiers m = KeyModifiers.None) { w.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = k, KeyModifiers = m }); Dispatcher.UIThread.RunJobs(); }
    private static void Click(MenuItem item) { item.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent)); Dispatcher.UIThread.RunJobs(); }
    private static void RightPress(DeeperEditorWindow w, Control t)
    {
        var pt = t.TranslatePoint(new Point(2, 2), w) ?? default;
        t.RaiseEvent(new PointerPressedEventArgs(t, new global::Avalonia.Input.Pointer(global::Avalonia.Input.Pointer.GetNextFreeId(), PointerType.Mouse, true), w, pt, 0,
            new PointerPointProperties(RawInputModifiers.RightMouseButton, PointerUpdateKind.RightButtonPressed), KeyModifiers.None));
        Dispatcher.UIThread.RunJobs();
    }

    [Fact]
    public Task SpeakCorrectTooltipUsesActiveModPetName() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        Setup();
        var oldToken = CoreMods.ActiveModTokenProvider;
        var oldPet = CoreMods.PetNameOverrideProvider;
        var token = new object();
        CoreMods.ActiveModTokenProvider = () => token;
        CoreMods.PetNameOverrideProvider = () => "kitten";
        VocabTokens.Invalidate();
        var editor = new DeeperEditorWindow(new Enhancement { MediaSource = "*" }, null);
        try { Assert.Equal("Flashed after each correct rep, e.g. 'that's it, kitten'.", ToolTip.GetTip(editor.TxtSpeakCorrect)); }
        finally { editor.ForceClose(); CoreMods.ActiveModTokenProvider = oldToken; CoreMods.PetNameOverrideProvider = oldPet; VocabTokens.Invalidate(); }
        return Task.CompletedTask;
    });

    [Fact]
    public Task SaveRecordsMeasuredDurationAndShowsSavedStripMessage() => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        Setup();
        var dir = Directory.CreateTempSubdirectory("ccp-editor-save-").FullName;
        var path = System.IO.Path.Combine(dir, "saved.ccpenh.json");
        var editor = new DeeperEditorWindow(new Enhancement { MediaSource = "*", Metadata = new EnhancementMetadata { MediaDurationSeconds = 42.0 } }, null);
        try
        {
            editor.Show(); Dispatcher.UIThread.RunJobs();
            await (Task)typeof(DeeperEditorWindow).GetMethod("SaveToAsync", Private)!.Invoke(editor, new object[] { path })!;
            Assert.Equal(42.0, EnhancementSerializer.LoadFromFile(path)!.Metadata.MediaDurationSeconds);
            Assert.True(editor.TxtValidationSummary.IsVisible);
            Assert.False(editor.TxtValidationClean.IsVisible);
            Assert.Equal(Loc.Get("deeper_editor_saved_inline"), editor.TxtValidationSummary.Text);
            SetField(editor, "_totalSeconds", 123.46d);
            await (Task)typeof(DeeperEditorWindow).GetMethod("SaveToAsync", Private)!.Invoke(editor, new object[] { path })!;
            Assert.Equal(123.5, EnhancementSerializer.LoadFromFile(path)!.Metadata.MediaDurationSeconds);
        }
        finally { editor.ForceClose(); Directory.Delete(dir, true); }
    });

    [Fact]
    public Task DuplicateSelectionPlacesCopyAfterEndPreservesClipboardAndDuplicatesRule() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        Setup();
        var region = new Region { Id = "r1", Label = "A", Start = 10, End = 20 };
        var haptic = new HapticEvent { Start = 12, Duration = 3 };
        var track = new HapticTrack { Id = "primary", Events = new List<HapticEvent> { haptic } };
        var band = new Region { Id = "rb", Label = "Band", Start = 30, End = 35 };
        var rule = new EnhancementRule { Trigger = new TimeReachedTrigger { Time = 5 }, RegionConstraint = "rb" };
        var model = new Enhancement { MediaSource = "*" };
        model.Regions.Add(region); model.Regions.Add(band); model.HapticTracks.Add(track); model.Rules.Add(rule);
        var sentinel = new TimelineItem { Id = "keep", Kind = TimelineItemKind.Effect, Start = 1 };
        DeeperEditorWindow.DeeperClipboard.Items = new List<TimelineItem> { sentinel };
        DeeperEditorWindow.DeeperClipboard.Regions = new(); DeeperEditorWindow.DeeperClipboard.Haptics = new(); DeeperEditorWindow.DeeperClipboard.AnchorSeconds = 1;
        var editor = new DeeperEditorWindow(model, null);
        try
        {
            editor.Show(); SetField(editor, "_totalSeconds", 100d); editor.BtnPlayPause.Focus(); Dispatcher.UIThread.RunJobs();
            editor._selectionSet.Add(region); editor._selectionSet.Add(haptic);
            PressKey(editor, Key.D, KeyModifiers.Control);
            Assert.Equal(3, model.Regions.Count);
            Assert.Equal((20d, 30d), (model.Regions.Last().Start, model.Regions.Last().End));
            Assert.Equal(22d, track.Events.Last().Start, 6);
            Assert.Same(sentinel, Assert.Single(DeeperEditorWindow.DeeperClipboard.Items));
            editor._selectionSet.Clear(); Call(editor, "SelectRule", rule);
            PressKey(editor, Key.D, KeyModifiers.Control);
            Assert.Equal(2, model.Rules.Count);
            var dupRule = model.Rules[1];
            Assert.Equal(6d, ((TimeReachedTrigger)dupRule.Trigger).Time, 6);
            Assert.NotEqual("rb", dupRule.RegionConstraint);
            var dupBand = Assert.Single(model.Regions, r => r.Id == dupRule.RegionConstraint);
            Assert.Equal((35d, 40d), (dupBand.Start, dupBand.End));
            editor.Undo(); Assert.Single(Model(editor).Rules);
        }
        finally
        {
            editor.ForceClose();
            DeeperEditorWindow.DeeperClipboard.Items.Clear(); DeeperEditorWindow.DeeperClipboard.Regions.Clear(); DeeperEditorWindow.DeeperClipboard.Haptics.Clear();
        }
        return Task.CompletedTask;
    });

    [Fact]
    public Task RightClickOnItemsOpensItemMenuAndEmptyCanvasRestoresAddMenu() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        Setup();
        var region = new Region { Id = "r1", Label = "Band", Start = 10, End = 20 };
        var rule = new EnhancementRule { Trigger = new TimeReachedTrigger { Time = 3 } };
        var model = new Enhancement { MediaSource = "*" };
        model.Regions.Add(region); model.Rules.Add(rule);
        var editor = new DeeperEditorWindow(model, null);
        try
        {
            editor.Show(); SetField(editor, "_totalSeconds", 100d); SetField(editor, "_currentSeconds", 0d);
            editor.UpdateLayout(); Call(editor, "RebuildRegionVisuals"); Call(editor, "RebuildRuleVisuals");
            RightPress(editor, editor.TimelineCanvas.Children.OfType<Rectangle>().Single(r => ReferenceEquals(r.Tag, region)));
            var itemMenu = editor.TimelineCanvas.ContextMenu!;
            Assert.NotSame(editor.TimelineCtxMenu, itemMenu);
            Assert.Equal(0d, (double)Field(editor, "_currentSeconds")!, 6);
            var items = itemMenu.Items.OfType<MenuItem>().ToDictionary(m => m.Name ?? "");
            Assert.True(items["CtxItemCopy"].IsEnabled && items["CtxItemCut"].IsEnabled);
            Click(items["CtxItemJump"]); Assert.Equal(10d, (double)Field(editor, "_currentSeconds")!, 6);
            Click(items["CtxItemDuplicate"]); Assert.Equal(2, model.Regions.Count);
            Call(editor, "RebuildRuleVisuals");
            RightPress(editor, editor.TimelineCanvas.Children.OfType<Rectangle>().Single(r => ReferenceEquals(r.Tag, rule)));
            Assert.Same(itemMenu, editor.TimelineCanvas.ContextMenu);
            Assert.False(items["CtxItemCopy"].IsEnabled || items["CtxItemCut"].IsEnabled);
            Click(items["CtxItemDelete"]); Assert.Empty(model.Rules);
            RightPress(editor, editor.TimelineCanvas);
            Assert.Same(editor.TimelineCtxMenu, editor.TimelineCanvas.ContextMenu);
        }
        finally { editor.ForceClose(); }
        return Task.CompletedTask;
    });

    [Fact]
    public Task ApplyChangedMediaProbesLibraryAndHonorsYesNoCancel() => AvaloniaTestDispatcher.RunAsync(async () =>
    {
        Setup();
        var dir = Directory.CreateTempSubdirectory("ccp-editor-match-").FullName;
        var mediaPath = System.IO.Path.Combine(dir, "clip.mp3");
        var libEnhPath = System.IO.Path.Combine(dir, "other_folder_match.ccpenh.json");
        File.WriteAllBytes(mediaPath, Array.Empty<byte>());
        File.WriteAllText(libEnhPath, EnhancementSerializer.Save(new Enhancement { MediaSource = mediaPath, MediaType = MediaTypes.Audio, Metadata = new EnhancementMetadata { Name = "LibraryMatch" } }));
        var oldProvider = EnhancementResolver.LibraryMatchProvider;
        EnhancementResolver.LibraryMatchProvider = (src, _) => string.Equals(src, mediaPath, StringComparison.OrdinalIgnoreCase)
            ? new EnhancementLibraryEntry { FilePath = libEnhPath, Name = "LibraryMatch" } : null;
        var editor = new DeeperEditorWindow(new Enhancement { MediaSource = "original.mp3", Metadata = new EnhancementMetadata { Name = "Original" } }, null);
        try
        {
            editor.Show(); Dispatcher.UIThread.RunJobs();
            var apply = typeof(DeeperEditorWindow).GetMethod("ApplyChangedMediaAsync", Private)!;
            editor.ReplaceProjectPromptOverride = () => Task.FromResult(UnsavedChangesDialog.Choice.Cancel);
            await (Task)apply.Invoke(editor, new object[] { mediaPath, true })!;
            Assert.Equal(("Original", "original.mp3"), (Model(editor).Metadata.Name, Model(editor).MediaSource));
            editor.ReplaceProjectPromptOverride = () => Task.FromResult(UnsavedChangesDialog.Choice.Discard);
            await (Task)apply.Invoke(editor, new object[] { mediaPath, true })!;
            Assert.Equal(("Original", mediaPath), (Model(editor).Metadata.Name, Model(editor).MediaSource));
            SetField(editor, "_isDirty", false);
            editor.ReplaceProjectPromptOverride = () => Task.FromResult(UnsavedChangesDialog.Choice.Save);
            await (Task)apply.Invoke(editor, new object[] { mediaPath, true })!;
            Assert.Equal(("LibraryMatch", libEnhPath), (Model(editor).Metadata.Name, (string?)Field(editor, "_filePath")));
        }
        finally { EnhancementResolver.LibraryMatchProvider = oldProvider; editor.ForceClose(); Directory.Delete(dir, true); }
    });

    [Fact]
    public Task PreviewAcceleratorsRouteEditorShortcutsAndTranslateKeys() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        Setup();
        Assert.Equal((Key.Space, KeyModifiers.None), WebKeySignal.FromGdk(0x020, 0));
        Assert.Equal((Key.D, KeyModifiers.Control), WebKeySignal.FromGdk(0x064, 4));
        Assert.Equal((Key.Z, KeyModifiers.Control | KeyModifiers.Shift), WebKeySignal.FromGdk(0x05a, 5));
        Assert.Equal((Key.Right, KeyModifiers.Shift), WebKeySignal.FromGdk(0xff53, 1));
        Assert.Equal((Key.D, KeyModifiers.Control), WebKeySignal.FromVirtualKey(0x44, true, false, false));
        Assert.Equal((Key.End, KeyModifiers.None), WebKeySignal.FromVirtualKey(0x23, false, false, false));
        Assert.Equal(Key.None, WebKeySignal.FromVirtualKey(0x31, true, false, false).Item1);
        var editor = new DeeperEditorWindow(new Enhancement { MediaSource = "*" }, null);
        try
        {
            editor.Show(); SetField(editor, "_totalSeconds", 60d); SetField(editor, "_currentSeconds", 10d); Dispatcher.UIThread.RunJobs();
            var wants = editor.BrowserPreview.NativeKeyFilter!;
            Assert.True(wants(Key.Space, KeyModifiers.None) && wants(Key.R, KeyModifiers.None) && wants(Key.D, KeyModifiers.Control) && wants(Key.Right, KeyModifiers.Shift));
            Assert.False(wants(Key.D0, KeyModifiers.None) || wants(Key.D1, KeyModifiers.Control));
            editor.BrowserPreview.OnNativeKeyDown(Key.R, KeyModifiers.None); Assert.Single(Model(editor).Regions);
            editor.BrowserPreview.OnNativeKeyDown(Key.D, KeyModifiers.Control); Assert.Equal(2, Model(editor).Regions.Count);
            editor.BrowserPreview.OnNativeKeyDown(Key.Z, KeyModifiers.Control); Assert.Single(Model(editor).Regions);
            editor.BrowserPreview.OnNativeKeyDown(Key.A, KeyModifiers.Control);
            editor.BrowserPreview.OnNativeKeyDown(Key.Delete, KeyModifiers.None); Assert.Empty(Model(editor).Regions);
            editor.BrowserPreview.OnNativeKeyDown(Key.End, KeyModifiers.None); Assert.Equal(60d, (double)Field(editor, "_currentSeconds")!, 6);
            editor.BrowserPreview.OnWebMessage("ccp_editor_key:Home:0:0"); Assert.Equal(0d, (double)Field(editor, "_currentSeconds")!, 6);
            // Non-accelerator WPE messages must be rejected by IsPreviewAcceleratorKey.
            editor.BrowserPreview.OnWebMessage("ccp_editor_key:End:1:0"); Assert.Equal(0d, (double)Field(editor, "_currentSeconds")!, 6);
        }
        finally { editor.ForceClose(); }
        return Task.CompletedTask;
    });

    private sealed class Scope(Action onDispose) : IDisposable { public void Dispose() => onDispose(); }

    [Fact]
    public Task PreviewFullscreenReparentsAndExitsOnSignalMessageEscapeAndPanic() => AvaloniaTestDispatcher.RunAsync(() =>
    {
        Setup();
        var scripts = new List<string>();
        int reparentScopes = 0, activeScopes = 0;
        bool shownInsideReparentScope = false;
        var editor = new DeeperEditorWindow(new Enhancement { MediaSource = "https://example.com/video" }, null);
        try
        {
            editor.Show(); Dispatcher.UIThread.RunJobs();
            editor.BrowserPreview.ScriptInvoker = js => { scripts.Add(js); return Task.FromResult<string?>(null); };
            editor.PreviewMoveOverride = () =>
            {
                reparentScopes++; activeScopes++;
                return new Scope(() =>
                {
                    if (((Window?)Field(editor, "_previewFullscreenWindow"))?.IsVisible == true) shownInsideReparentScope = true;
                    activeScopes--;
                });
            };
            editor.BrowserPreview.OnNavigationCompleted(new Uri("https://example.com/video"));
            Assert.Contains(scripts, s => s.Contains("ccp_exit_fullscreen", StringComparison.Ordinal) && s.Contains("dblclick", StringComparison.Ordinal));
            editor.BrowserPreview.OnNativeFullscreenEntered(); Dispatcher.UIThread.RunJobs();
            var fsWin = Assert.IsType<Window>(Field(editor, "_previewFullscreenWindow"));
            Assert.True((bool)Field(editor, "_isPreviewFullscreen")! && fsWin.Topmost && fsWin.WindowDecorations == WindowDecorations.None);
            Assert.True(shownInsideReparentScope);
            Assert.Equal((1, 0), (reparentScopes, activeScopes));
            Assert.Same(editor.BrowserPreview, fsWin.Content);
            Assert.DoesNotContain(editor.BrowserPreview, editor.PreviewHost.Children);
            Assert.Contains(scripts, s => s.Contains("window._ccpForcedFs = true", StringComparison.Ordinal));
            editor.BrowserPreview.OnWebMessage("ccp_exit_fullscreen"); Dispatcher.UIThread.RunJobs();
            Assert.False((bool)Field(editor, "_isPreviewFullscreen")!);
            Assert.False(fsWin.Topmost);
            Assert.Null(Field(editor, "_previewFullscreenWindow"));
            Assert.Equal((2, 0), (reparentScopes, activeScopes));
            Assert.Same(editor.BrowserPreview, editor.PreviewHost.Children[0]);
            Assert.Contains(scripts, s => s.Contains("window._ccpForcedFs = false", StringComparison.Ordinal) && s.Contains("webkitExitFullscreen", StringComparison.Ordinal));
            editor.BrowserPreview.OnNativeFullscreenEntered(); Dispatcher.UIThread.RunJobs();
            PressKey(Assert.IsType<Window>(Field(editor, "_previewFullscreenWindow")), Key.Escape);
            Assert.Null(Field(editor, "_previewFullscreenWindow"));
            Assert.Same(editor.BrowserPreview, editor.PreviewHost.Children[0]);
            editor.BrowserPreview.OnNativeFullscreenEntered(); Dispatcher.UIThread.RunJobs();
            PanicSurfaces.StopAll("test"); Dispatcher.UIThread.RunJobs();
            Assert.False((bool)Field(editor, "_isPreviewFullscreen")!);
            Assert.Null(Field(editor, "_previewFullscreenWindow"));
            Assert.Same(editor.BrowserPreview, editor.PreviewHost.Children[0]);
        }
        finally { editor.ForceClose(); }
        return Task.CompletedTask;
    });
}
