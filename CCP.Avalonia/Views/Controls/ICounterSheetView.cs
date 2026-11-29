using System;
using Avalonia.Controls;
using ConditioningControlPanel.Services.PrizeCounter;
using Newtonsoft.Json.Linq;

namespace ConditioningControlPanel.Avalonia.Views.Controls;

/// <summary>Seam for row #42 CounterSheetView.cs; null MountFactory keeps standalone window fallback.</summary>
internal interface ICounterSheetView
{
    Window? DoorWindow { get; }
    bool FocusDoorOnClose { get; set; }
    Control? ScrimLayer { get; }
    event Action? Retracted;
    int Open(Action<string> wantsClose);
    void Load(int session, string url, Action ready, Action<JObject> message);
    void Post(int session, object msg);
    bool IsPageReady(int session);
    bool IsForeground(int session);
    void FocusPage(int session);
    void Close(int session, bool animate);
}

internal interface ICounterSheetDoor
{
    ICounterSheetView? CounterSheet { get; }
}

internal static class CounterSheetHost
{
    internal delegate ICounterSheetView? MountDelegate(
        Window door, Panel host, Control bar, string from,
        int zIndex = 0, int insertAt = -1, Func<Control?>? walletChip = null, bool warm = true);

    internal static MountDelegate? MountFactory { get; set; }
}

internal sealed class SheetCounterSurface : ICounterSurface
{
    private readonly ICounterSheetView _view;
    private readonly int _session;
    private SheetCounterSurface(ICounterSheetView view, int session) => (_view, _session) = (view, session);

    internal static SheetCounterSurface? TryOpen(ICounterSheetView view, Action<string> wantsClose)
        => view.Open(wantsClose) is var session && session == 0 ? null : new SheetCounterSurface(view, session);

    public object? Window => _view.DoorWindow;
    public bool IsReady => _view.IsPageReady(_session);
    public bool IsForeground => _view.IsForeground(_session);
    public void NavigatePage(string url, Action ready, Action<JObject> message) => _view.Load(_session, url, ready, message);
    public void Post(object msg) => _view.Post(_session, msg);
    public void FocusWeb() => _view.FocusPage(_session);
    public void Close(bool animate) => _view.Close(_session, animate);
}
