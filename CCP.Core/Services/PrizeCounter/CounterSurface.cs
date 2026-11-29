using System;
using Newtonsoft.Json.Linq;

namespace ConditioningControlPanel.Services.PrizeCounter;

/// <summary>Transport seam under the Prize Counter host: window or in-window 2D sheet.</summary>
internal interface ICounterSurface
{
    object? Window { get; }
    bool IsReady { get; }
    bool IsForeground { get; }
    void NavigatePage(string url, Action ready, Action<JObject> message);
    void Post(object msg);
    void FocusWeb();
    void Close(bool animate);
}
