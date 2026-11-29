using System;
using Avalonia.Controls;
using Newtonsoft.Json.Linq;

namespace ConditioningControlPanel.Avalonia.Views.Controls
{
    /// <summary>Seam for the in-window 2D Prize Counter sheet (row #42 CounterSheetView.cs).</summary>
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

    /// <summary>A window carrying a Sparkles wallet bar that a counter sheet slides down under.</summary>
    internal interface ICounterSheetDoor
    {
        ICounterSheetView? CounterSheet { get; }
    }

    internal delegate ICounterSheetView? CounterSheetMountFactory(
        Window door, Panel host, Control bar, string from,
        int zIndex = 0, int insertAt = -1, Func<Control?>? walletChip = null, bool warm = true);

    /// <summary>Registration seam for CounterSheetView.Mount (row #42). Null falls back to the standalone window.</summary>
    internal static class CounterSheetHost
    {
        internal static CounterSheetMountFactory? MountFactory { get; set; }
    }
}
