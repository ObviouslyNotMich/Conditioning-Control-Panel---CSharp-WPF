// THE PRIZE COUNTER (7.2 shop) on the shared GameWindow: WPF Services/PrizeCounter/PrizeCounterHostService.cs.
// Requests go through the Core PrizeCounterRelay pinned to the opener. Panic closes it (PanicSurfaces "games",
// WPF GameSurfaces.cs:66), app exit closes it (WPF App.xaml.cs:6433), a first Escape is the page's back
// (PanicPolicy.KeptEscapePage.Counter, WPF MainWindow.xaml.cs:1531). Openers hear the close once, with its reason.
// Part B: desk, chess, kart and Rain wear routing, remaining doors, Rain price cache, boot wallet read.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using ConditioningControlPanel.Avalonia.Platform;
using ConditioningControlPanel.Avalonia.Views.Controls;
using ConditioningControlPanel.Localization;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.Companion;
using ConditioningControlPanel.Services.PrizeCounter;
using ConditioningControlPanel.Services.Safety;
using Newtonsoft.Json.Linq;
using Serilog;

namespace ConditioningControlPanel.Avalonia.Views.Games
{
    internal sealed partial class GameWindow
    {
        internal const string PrizeCounterId = PrizeCounterRules.GameId;
        internal const string PrizeCounterSheetPage = "prizecounter/sheet.html";

        /// <summary>Test seams: the relay's transport (null = shared client) and server (null = sandbox: offline).</summary>
        internal static Func<HttpClient?> CounterHttp { get; set; } = () => null;
        internal static Func<string?> CounterServerBase { get; set; } = () => PbpServerBase();
        internal static Action<string> CounterNoteEvent { get; set; } = key => App.FeatureDayLog?.Note(key);
        internal static Func<string, bool> CounterWearProfile { get; set; } = id => Windows.MainShellWindow.Current?.WearProfileItemFromCounter(id) == true;
        /// <summary>WPF RequestSignIn: the panel's account sign-in over the counter.</summary>
        internal static Func<Window, Task> CounterSignIn { get; set; } = owner =>
            Windows.MainShellWindow.Current?.OpenUnifiedLoginDialog(owner) ?? Task.CompletedTask;
#if DEBUG
        internal static Func<bool> CounterPreviewOn { get; set; } = () => ShopPreviewBackend.Enabled;
        internal static Func<ShopPreviewBackend> CounterPreview { get; set; } = () => ShopPreviewBackend.Shared;
#endif

        private sealed class CounterSheetState(ICounterSheetView view, int session, string url, string from, string? tab, string? opener)
        {
            public readonly ICounterSheetView View = view;
            public readonly int Session = session;
            public readonly string Url = url, From = from;
            public readonly string? Tab = tab;
            public string? Opener = opener;
            public PrizeCounterRelay? Relay;
            public int Generation = 1;
            public bool SigningIn;
            public readonly List<Action<string>> OnClosed = new();
        }

        private static CounterSheetState? _counterSheet;
        private static bool _closingCounterSheet;
        internal static bool IsCounterSheetOpen => _counterSheet != null;

        private string _counterFrom = "wallet";
        private string? _counterTab, _counterOpener, _closeReason;
        private PrizeCounterRelay? _counterRelay;
        private int _counterGeneration; private bool _counterSigningIn;
        private readonly List<Action<string>> _counterOnClosed = new();

        /// <summary>WPF Launch (:324): wallet doors slide the 2D sheet down inside their own window (a second press
        /// closes it); without a mounted sheet view, or for game/opener doors, the standalone window opens.</summary>
        internal static GameWindow? LaunchPrizeCounter(string from = "wallet", string? tab = null, Action<string>? onClosed = null)
        {
            tab = PrizeCounterRules.CounterTab(tab);
            bool wantsSheet = CounterSheetRules.GetsSheet(from, onClosed != null);
            if (wantsSheet && CounterSheetRules.OnPress(IsCounterSheetOpen) == CounterSheetRules.Press.Close)
            {
                Log.Information("PrizeCounter: wallet pressed again, sheet closing");
                CloseCounterSheet(PrizeCounterRules.CloseBack);
                return null;
            }
            if (IsCounterSheetOpen) CloseCounterSheet(PrizeCounterRules.CloseBack);
            var w = OpenCounterWindow();
            if (w != null)
            {
                if (onClosed != null) w._counterOnClosed.Add(onClosed);
                if (PrizeCounterRules.ReopensOnTab(w._counterTab, tab))
                {
                    (w._counterTab, w._counterFrom) = (tab, string.IsNullOrWhiteSpace(from) ? w._counterFrom : from);   // WPF :320
                    w.ReloadCounter(w._counterOpener);
                }
                w.Activate(); return w;
            }
            var resolvedFrom = string.IsNullOrWhiteSpace(from) ? CounterSheetRules.FromWallet : from;
            try
            {
                if (wantsSheet && TryLaunchCounterSheet(resolvedFrom, tab, onClosed)) return null;
                w = new GameWindow(Games[PrizeCounterId]) { _counterFrom = resolvedFrom, _counterTab = tab };
                if (onClosed != null) w._counterOnClosed.Add(onClosed);
                w.Load(Server()); w.CenterDefaultFrame(onMain: true); w.Show(); return w;
            }
            catch (Exception ex)
            {
                // Clean up a sheet that threw mid-load (WPF PrizeCounterHostService.cs:398-402) and avoid double-notify.
                Log.Error(ex, "PrizeCounter: launch failed");
                if (_counterSheet != null) CloseCounterSheet(PrizeCounterRules.CloseFailed);
                else PrizeCounterRules.NotifyOpeners(onClosed == null ? Array.Empty<Action<string>>() : new[] { onClosed }, PrizeCounterRules.CloseFailed);
                return null;
            }
        }

        private static ICounterSheetView? SheetDoorView(string from)
        {
            var launcher = Windows.LauncherWindow.Instance;
            var panel = Windows.MainShellWindow.SheetDoorShell;
            bool launcherUp = launcher is ICounterSheetDoor && launcher.IsVisible && launcher.WindowState != WindowState.Minimized;
            bool panelUp = panel is ICounterSheetDoor && panel.IsVisible && panel.WindowState != WindowState.Minimized;
            Window? door = CounterSheetRules.PickDoor(from, launcherUp, panelUp) switch
            {
                CounterSheetRules.Door.Launcher => launcher,
                CounterSheetRules.Door.Panel => panel,
                _ => null,
            };
            return (door as ICounterSheetDoor)?.CounterSheet;
        }

        private static bool TryLaunchCounterSheet(string from, string? tab, Action<string>? onClosed)
        {
            if (SheetDoorView(from) is not { } view) return false;
            CounterSheetState? state = null;
            int session = view.Open(why => OnSheetWantsClose(state, why));
            if (session == 0) return false;
            state = new CounterSheetState(view, session, Server().Url(PrizeCounterSheetPage), from, tab, FriendsHead.Identity()?.UnifiedId);
            state.Relay = CreateCounterRelay(() => state.Opener);
            if (onClosed != null) state.OnClosed.Add(onClosed);
            _counterSheet = state;
            if (view.DoorWindow is { IsActive: false } dw) { try { dw.Activate(); } catch (Exception ex) { Diag.Swallowed(ex); } }
            LoadCounterSheetPage(state);
            view.FocusPage(session);
            Log.Information("PrizeCounter: sheet down from {From} on {Tab}", from, tab ?? "(first)");
            return true;
        }

        private static void LoadCounterSheetPage(CounterSheetState state)
        {
            var gen = state.Generation;
            state.View.Load(state.Session, state.Url,
                () => { if (ReferenceEquals(_counterSheet, state) && gen == state.Generation) state.View.Post(state.Session, BuildCounterInit(state.From, state.Tab, isSheet: true)); },
                msg => HandleSheetMessage(state, msg, gen));
        }

        private static void OnSheetWantsClose(CounterSheetState? state, string why)
        {
            if (state == null || !ReferenceEquals(state, _counterSheet)) return;
            Log.Information("PrizeCounter: sheet closing ({Why})", why);
            Dispatcher.UIThread.Post(() => { if (ReferenceEquals(state, _counterSheet)) CloseCounterSheet(CounterSheetRules.SheetCloseReason(why)); });
        }

        internal static void CloseCounterSheet(string reason)
        {
            if (_closingCounterSheet || _counterSheet is not { } state) return;
            _closingCounterSheet = true;
            Action<string>[] openers;
            try
            {
                state.Generation++; _counterSheet = null; (state.Relay, state.Opener) = (null, null);
                try { state.View.Close(state.Session, animate: reason == PrizeCounterRules.CloseBack || reason == PrizeCounterRules.CloseWear); }
                catch (Exception ex) { Diag.Swallowed(ex); }
            }
            finally { openers = state.OnClosed.ToArray(); state.OnClosed.Clear(); _closingCounterSheet = false; }
            PrizeCounterRules.NotifyOpeners(openers, reason);
        }

        /// <summary>WPF App.OnExit (:6433) CloseFor(CloseAppExit).</summary>
        internal static void CloseCounterForExit() { OpenCounterWindow()?.CloseFor(PrizeCounterRules.CloseAppExit); CloseCounterSheet(PrizeCounterRules.CloseAppExit); }
        private static GameWindow? OpenCounterWindow() { lock (Open) return Open.Find(x => x.Spec.Id == PrizeCounterId); }

        /// <summary>WPF CloseFor (:412): the first reason named wins.</summary>
        internal void CloseFor(string reason) { _closeReason ??= reason; Close(); }
        private void WireCounter()
        {
            // The lifetime's own close at shutdown is an app exit, never a back to the game under it.
            Closing += (_, e) => { if (e.CloseReason == WindowCloseReason.ApplicationShutdown) _closeReason ??= PrizeCounterRules.CloseAppExit; };
            Closed += (_, _) =>
            {
                ++_counterGeneration;
                (_counterRelay, _counterOpener) = (null, null);
                var openers = _counterOnClosed.ToArray();
                _counterOnClosed.Clear();
                PrizeCounterRules.NotifyOpeners(openers, _closeReason ?? PrizeCounterRules.CloseBack);
            };
        }

        private static PrizeCounterRelay CreateCounterRelay(Func<string?> opener)
        {
            var baseUrl = CounterServerBase();
            return new PrizeCounterRelay(CounterHttp(),
                () => FriendsHead.Identity() is { } id && id.UnifiedId == opener() ? id : null,
                () => baseUrl == null || CoreSettings.Current.OfflineMode,
                (account, fromBuy, sp) => Dispatcher.UIThread.Post(() => V2PurchaseHead.AdoptSp(account, fromBuy, sp)),
                PrizeOwnership.ApplySnapshot, baseUrl)
            {
                BuyLanded = () => Dispatcher.UIThread.Post(() => SeasonFeatureTracking.Track(CoreSettings.Current,
                    ConditioningControlPanel.Models.SeasonFeatureKeys.Shop, CounterNoteEvent, DateTime.UtcNow)),
            };
        }

        /// <summary>WPF :335 identity pin: a fresh relay for the opener and a new generation (a late reply reaches no new page).</summary>
        private void StartCounter(string? opener)
        {
            _counterOpener = opener; ++_counterGeneration;
            _counterRelay = CreateCounterRelay(() => _counterOpener);
        }

        /// <summary>WPF Reload (:376): the page again in the same window, with a fresh init.</summary>
        private void ReloadCounter(string? opener)
        {
            StartCounter(opener); IsReady = false;
            if (PageUrl != null) Web.Navigate(PageUrl);
        }

        /// <summary>WPF OnPageMessage (:441).</summary>
        private void HandleCounter(JObject o)
        {
            if ((string?)o["type"] == "ready")
            {
                IsReady = true;
                Post(CounterInit());
                try { Web.Focus(); } catch (Exception ex) { Log.Debug("PrizeCounter: focus: {E}", ex.Message); }
                return;
            }
            DispatchCounterMessage(o, _counterRelay, _counterGeneration, g => !_closing && g == _counterGeneration,
                Post, CloseFor, () => _ = SignInFromCounterPage());
        }

        private static void HandleSheetMessage(CounterSheetState state, JObject o, int generation)
        {
            if (!ReferenceEquals(_counterSheet, state) || generation != state.Generation) return;
            DispatchCounterMessage(o, state.Relay, generation, g => ReferenceEquals(_counterSheet, state) && g == state.Generation,
                msg => state.View.Post(state.Session, msg), CloseCounterSheet, () => _ = SignInFromCounterSheetAsync(state));
        }

        private static void DispatchCounterMessage(JObject o, PrizeCounterRelay? relay, int generation,
            Func<int, bool> alive, Action<object> post, Action<string> close, Action signIn)
        {
            switch ((string?)o["type"])
            {
                case "request":
                    var reqId = (string?)o["reqId"];
                    if (relay == null || string.IsNullOrEmpty(reqId)) return;
                    var (op, body) = ((string?)o["op"], o["body"] as JObject);
                    var idem = o["idem"]?.Type == JTokenType.String ? (string?)o["idem"] : null;
                    _ = Task.Run(async () =>
                    {
                        var rainOn = RainV2Gate.On;
                        var reply = PrizeCounterRules.RefusesBuy(op, body, rainOn) ? PrizeCounterRelay.Refusal("unavailable")
                            : PrizeCounterRules.HideRain(await relay.RelayAsync(op, body, idem).ConfigureAwait(false), rainOn);
                        Dispatcher.UIThread.Post(() => { if (alive(generation)) post(new { type = "reply", reqId, body = reply }); });
                    });
                    break;
                case "wallet":
                    if (o["sp"] is JValue { Type: JTokenType.Integer } sp && relay?.HandleWalletFrame(sp.Value<int>()) != true)
                        Log.Debug("PrizeCounter: wallet frame {Sp} names no receipt, ignored", sp);
                    break;
                case "close": close(PrizeCounterRules.PageCloseReason((string?)o["reason"])); break;
                case "wear":
                    var wearId = o["id"]?.Type == JTokenType.String ? (string?)o["id"] : null;
#if DEBUG
                    // WPF PrizeCounterHostService.cs:528-535: preview wear never reaches the real account.
                    // Profile rows wear in the preview file; non-profile rows answer worn ok:true.
                    if (CounterPreviewOn())
                    {
                        var worn = !IsProfileWearId(wearId) || CounterPreview().WearProfile(wearId);
                        post(new { type = "worn", id = wearId, ok = worn });
                        break;
                    }
#endif
                    Dispatcher.UIThread.Post(() =>
                    {
                        if (!alive(generation) || !IsProfileWearId(wearId)) return;
                        bool ok = false;
                        try { ok = CounterWearProfile(wearId!); }
                        catch (Exception ex) { Log.Warning(ex, "PrizeCounter: profile wear failed"); }
                        post(new { type = "worn", id = wearId, ok });
                    });
                    break;
                case "signin": Dispatcher.UIThread.Post(signIn); break;   // never inside the page's message callback
                default: Log.Debug("PrizeCounter: message '{Type}' {Msg}", (string?)o["type"], (string?)o["msg"]); break;
            }
        }

        /// <summary>WPF SignInFromPage (:501): somebody new signed in is pinned and the page reloads; cancelled or closed: nothing.</summary>
        private async Task SignInFromCounterPage()
        {
            if (_counterSigningIn || _closing) return;
            if (!PrizeCounterRules.SignedInSince(_counterOpener, FriendsHead.Identity()?.UnifiedId))
            {
                _counterSigningIn = true;
                try { await CounterSignIn(this); }
                catch (Exception ex) { Log.Warning(ex, "PrizeCounter: sign-in failed"); }
                finally { _counterSigningIn = false; }
            }
            var now = FriendsHead.Identity()?.UnifiedId;
            if (!_closing && PrizeCounterRules.SignedInSince(_counterOpener, now)) ReloadCounter(now);
        }

        private static async Task SignInFromCounterSheetAsync(CounterSheetState state)
        {
            if (state.SigningIn || !ReferenceEquals(_counterSheet, state)) return;
            if (!PrizeCounterRules.SignedInSince(state.Opener, FriendsHead.Identity()?.UnifiedId))
            {
                state.SigningIn = true;
                try { if ((state.View.DoorWindow ?? Windows.MainShellWindow.SheetDoorShell) is { } owner) await CounterSignIn(owner); }
                catch (Exception ex) { Log.Warning(ex, "PrizeCounter: sheet sign-in failed"); }
                finally { state.SigningIn = false; }
            }
            var now = FriendsHead.Identity()?.UnifiedId;
            if (!ReferenceEquals(_counterSheet, state) || !PrizeCounterRules.SignedInSince(state.Opener, now)) return;
            state.Opener = now; state.Generation++; state.Relay = CreateCounterRelay(() => state.Opener);
            LoadCounterSheetPage(state);
        }

        private static bool IsProfileWearId(string? wearId) =>
            wearId != null && (wearId.StartsWith("profile.frame.", StringComparison.Ordinal) ||
                wearId.StartsWith("profile.avatar.", StringComparison.Ordinal) ||
                wearId.StartsWith("prime.frame.", StringComparison.Ordinal));

        /// <summary>WPF BuildInit (:531). Never the token.</summary>
        private JObject CounterInit() => BuildCounterInit(_counterFrom, _counterTab, isSheet: false);

        private static JObject BuildCounterInit(string from, string? tab, bool isSheet)
        {
            var s = CoreSettings.Current;
            var id = FriendsHead.Identity();
            int sp = s.SkillPoints;
#if DEBUG
            if (CounterPreviewOn()) sp = CounterPreview().Sp;   // WPF :636: preview's own wallet, never the real one
#endif
            var init = JObject.FromObject(new
            {
                type = "init", protocol = 1, sp, locale = LocalizationManager.Instance.CurrentLanguage,
                identity = id == null ? null : new { unifiedId = id.Value.UnifiedId },
                lexicon = LocalizationManager.Instance.KeysWithPrefix("shop_").Distinct(StringComparer.Ordinal)
                    .ToDictionary(k => k, k => Loc.Get(k), StringComparer.Ordinal),
                motion = PrizeCounterRules.MotionWire(s.MotionLevel, GentleVisuals.On),
                gentle = GentleVisuals.On, reducedMotion = !UiMotionPreference.AnimationsEnabled,   // WPF :535 ClientAreaAnimation
                tab = !RainV2Gate.On && PrizeCounterRules.IsRainId(tab) ? null : tab,
                from, wears = new[] { "profile" }, platform = "desktop",
                companion = CompanionName.ForActiveMod(), rainV2 = RainV2Gate.On,
            });
            if (isSheet) init["sheet"] = true;
            return init;
        }
    }
}
