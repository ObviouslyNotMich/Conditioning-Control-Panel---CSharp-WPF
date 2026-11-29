using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Serilog;
using ConditioningControlPanel.Services.BackRoom;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ConditioningControlPanel.Services.PieceByPiece;

/// <summary>The featured match as <c>GET /v2/pbp/featured</c> names it. Names are display names only.</summary>
public sealed record PbpFeaturedMatch(string Id, string White, string Black, int Moves, int Watchers);

/// <summary>One answer of the featured route: a match (or none), and whether an admin pinned it.</summary>
public sealed record PbpFeaturedReply(PbpFeaturedMatch? Match, bool Pinned)
{
    public static readonly PbpFeaturedReply None = new(null, false);
}

/// <summary>What a round came back as. Dark = the route is not deployed (PBP_WATCH off).</summary>
public enum PbpFeaturedOutcome { Ok, Dark, Error }

/// <summary>
/// The featured route's wire, pure. A 200 body must carry a <c>match</c> key (object or null);
/// a match needs a well-formed <c>m_</c> id and both names, or it is no match. A 404 that says
/// <c>not_deployed</c> is Dark; anything else that is not a 200 is an Error.
/// </summary>
public static class PbpFeaturedWire
{
    public const int MaxName = 32;

    private static readonly JsonSerializerSettings ReadSettings = new() { DateParseHandling = DateParseHandling.None };

    public static (PbpFeaturedOutcome Outcome, PbpFeaturedReply Reply) Parse(int status, string? body)
    {
        var o = Json(body);
        if (status == 404 && o != null && (o["error"]?.Type == JTokenType.String) && (string?)o["error"] == "not_deployed")
            return (PbpFeaturedOutcome.Dark, PbpFeaturedReply.None);
        if (status != 200 || o == null || !o.ContainsKey("match")) return (PbpFeaturedOutcome.Error, PbpFeaturedReply.None);

        if (o["match"] is not JObject m) return (PbpFeaturedOutcome.Ok, PbpFeaturedReply.None);
        var id = Str(m["id"]);
        var white = Name(m["white"]);
        var black = Name(m["black"]);
        if (!PbpWatchRules.IsMatchId(id) || white == null || black == null) return (PbpFeaturedOutcome.Ok, PbpFeaturedReply.None);

        var match = new PbpFeaturedMatch(id!, white, black,
            (int)Math.Clamp(Long(m["moves"]), 0, 9999), (int)Math.Clamp(Long(m["watchers"]), 0, 99999));
        bool pinned = o["pinned"]?.Type == JTokenType.Boolean && o.Value<bool>("pinned");
        return (PbpFeaturedOutcome.Ok, new PbpFeaturedReply(match, pinned));
    }

    private static JObject? Json(string? body)
    {
        try { return JsonConvert.DeserializeObject<JToken>(body ?? "", ReadSettings) as JObject; }
        catch { return null; }
    }

    /// <summary>A seat's display name: a string, or an object with display_name / name. Trimmed and capped.</summary>
    private static string? Name(JToken? t)
    {
        var s = t is JObject o ? Str(o["display_name"]) ?? Str(o["name"]) : Str(t);
        s = s?.Trim();
        if (string.IsNullOrEmpty(s)) return null;
        return s.Length > MaxName ? s.Substring(0, MaxName) : s;
    }

    private static string? Str(JToken? t) => t?.Type == JTokenType.String ? (string?)t : null;

    private static long Long(JToken? t) => t?.Type switch
    {
        JTokenType.Integer => t.Value<long>(),
        JTokenType.Float => (long)t.Value<double>(),
        _ => 0,
    };
}

/// <summary>When the featured poll runs, pure. Every 20 s while the board is on screen, doubling
/// to two minutes after a failed round; a dark route is asked again only every ten minutes.</summary>
public static class PbpFeaturedPoll
{
    public static readonly TimeSpan Base = TimeSpan.FromSeconds(20);
    public static readonly TimeSpan Max = TimeSpan.FromMinutes(2);
    public static readonly TimeSpan Dark = TimeSpan.FromMinutes(10);

    /// <summary>A failed round keeps the last match on the board only this long after the last good answer.</summary>
    public static readonly TimeSpan KeepOnError = TimeSpan.FromSeconds(60);

    /// <summary>The board is on screen: the Home card host is visible and the window is not minimised.</summary>
    public static bool ShouldRun(bool boardVisible, bool minimized) => boardVisible && !minimized;

    public static TimeSpan Next(TimeSpan current, PbpFeaturedOutcome outcome) => outcome switch
    {
        PbpFeaturedOutcome.Ok => Base,
        PbpFeaturedOutcome.Dark => Dark,
        _ => TimeSpan.FromTicks(Math.Min(Max.Ticks, Math.Max(Base.Ticks, current.Ticks) * 2)),
    };

    /// <summary>The reply the board shows after a round.</summary>
    public static PbpFeaturedReply After(PbpFeaturedReply last, PbpFeaturedOutcome outcome, PbpFeaturedReply fresh, TimeSpan sinceLastOk) =>
        outcome switch
        {
            PbpFeaturedOutcome.Ok => fresh,
            PbpFeaturedOutcome.Dark => PbpFeaturedReply.None,
            _ => sinceLastOk <= KeepOnError ? last : PbpFeaturedReply.None,
        };
}

/// <summary>
/// The Tonight Board's featured chess match (2026-10-14). Asks the PUBLIC <c>GET /v2/pbp/featured</c>
/// (no token) only while <see cref="SetActive"/> says the board is on screen; the server picks the
/// match (an admin pin, else a 20 s rotation over watchable games). Raises <see cref="Changed"/>
/// on the UI thread when the answer moves.
/// </summary>
public static class PbpFeaturedFeed
{
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(8);

    private static readonly HttpClient Http = new() { Timeout = System.Threading.Timeout.InfiniteTimeSpan };

    private static ITimer? _timer;
    private static TimeSpan _interval = PbpFeaturedPoll.Base;
    private static bool _active;
    private static bool _inflight;
    private static int _gen;
    private static DateTime _lastOkUtc = DateTime.MinValue;
    private static DateTime _lastAskUtc = DateTime.MinValue;

    /// <summary>The match the board should show, or <see cref="PbpFeaturedReply.None"/>.</summary>
    public static PbpFeaturedReply Current { get; private set; } = PbpFeaturedReply.None;

    internal static bool IsActive => _active;

    public static event Action? Changed;

    /// <summary>Seam: one round of the wire. The real GET by default.</summary>
    internal static Func<CancellationToken, Task<(int Status, string? Body)>> Fetch { get; set; } = HttpFetchAsync;

    internal static TimeProvider Time { get; set; } = TimeProvider.System;

    /// <summary>Starts or stops the poll. UI thread only (ticks hop through <see cref="CoreDispatch"/>).</summary>
    public static void SetActive(bool active)
    {
        if (active == _active) return;
        _active = active;
        if (!active) { _timer?.Change(System.Threading.Timeout.InfiniteTimeSpan, System.Threading.Timeout.InfiniteTimeSpan); return; }

        _timer ??= Time.CreateTimer(_ => CoreDispatch.Post(OnTick), null, System.Threading.Timeout.InfiniteTimeSpan, System.Threading.Timeout.InfiniteTimeSpan);
        // A quick tab hop does not ask again before the interval is up.
        var wait = _interval - (Time.GetUtcNow().UtcDateTime - _lastAskUtc);
        if (wait <= TimeSpan.Zero) { _timer.Change(_interval, _interval); _ = RoundAsync(); }
        else _timer.Change(wait, _interval);
    }

    private static void OnTick()
    {
        if (!_active) { _timer?.Change(System.Threading.Timeout.InfiniteTimeSpan, System.Threading.Timeout.InfiniteTimeSpan); return; }
        _timer?.Change(_interval, _interval);
        _ = RoundAsync();
    }

    private static async Task RoundAsync()
    {
        if (_inflight) return;
        _inflight = true;
        _lastAskUtc = Time.GetUtcNow().UtcDateTime;
        int gen = _gen;
        PbpFeaturedOutcome outcome;
        PbpFeaturedReply fresh;
        try
        {
            using var budget = new CancellationTokenSource(Timeout);
            var (status, body) = await Fetch(budget.Token).ConfigureAwait(false);
            (outcome, fresh) = PbpFeaturedWire.Parse(status, body);
        }
        catch (Exception ex)
        {
            Log.Debug("PbpFeatured: round failed: {E}", ex.Message);
            (outcome, fresh) = (PbpFeaturedOutcome.Error, PbpFeaturedReply.None);
        }
        CoreDispatch.Post(() => ApplyRound(gen, outcome, fresh));
    }

    private static void ApplyRound(int gen, PbpFeaturedOutcome outcome, PbpFeaturedReply fresh)
    {
        if (gen != _gen) return;
        _inflight = false;
        var now = Time.GetUtcNow().UtcDateTime;
        var next = PbpFeaturedPoll.After(Current, outcome, fresh, now - _lastOkUtc);
        if (outcome == PbpFeaturedOutcome.Ok) _lastOkUtc = now;
        _interval = PbpFeaturedPoll.Next(_interval, outcome);
        if (_active) _timer?.Change(_interval, _interval);

        if (next == Current) return;
        Current = next;
        try { Changed?.Invoke(); }
        catch (Exception ex) { Log.Debug("PbpFeatured: Changed handler threw: {E}", ex.Message); }
    }

    private static async Task<(int, string?)> HttpFetchAsync(CancellationToken ct)
    {
        using var res = await Http.GetAsync($"{BackRoomApi.BaseUrl}/v2/pbp/featured", ct).ConfigureAwait(false);
        var text = await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        return ((int)res.StatusCode, text.Length > 16 * 1024 ? null : text);
    }

    /// <summary>Test seam.</summary>
    internal static void ResetForTests()
    {
        _gen++;
        _active = false;
        _inflight = false;
        _timer?.Dispose();
        _timer = null;
        _interval = PbpFeaturedPoll.Base;
        _lastOkUtc = DateTime.MinValue;
        _lastAskUtc = DateTime.MinValue;
        Current = PbpFeaturedReply.None;
        Changed = null;
        Fetch = HttpFetchAsync;
        Time = TimeProvider.System;
    }
}
