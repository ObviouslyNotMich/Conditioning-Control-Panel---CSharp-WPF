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

        /// <summary>Test seams: the relay's transport (null = shared client) and server (null = sandbox: offline).</summary>
        internal static Func<HttpClient?> CounterHttp { get; set; } = () => null;
        internal static Func<string?> CounterServerBase { get; set; } = () => PbpServerBase();
        internal static Action<string> CounterNoteEvent { get; set; } = key => App.FeatureDayLog?.Note(key);
        internal static Func<string, bool> CounterWearProfile { get; set; } = id => Windows.MainShellWindow.Current?.WearProfileItemFromCounter(id) == true;
        /// <summary>WPF RequestSignIn: the panel's account sign-in over the counter.</summary>
        internal static Func<Window, Task> CounterSignIn { get; set; } = owner =>
            Windows.MainShellWindow.Current?.OpenUnifiedLoginDialog(owner) ?? Task.CompletedTask;
        internal static bool? Force3DOverride { get; set; }
        internal static bool Force3D => Force3DOverride ?? (
#if DEBUG
            Environment.GetEnvironmentVariable("CCP_COUNTER_3D") == "1"
#else
            false
#endif
        );

        internal static Func<string?, GameWindow?> GameHostOf { get; set; } = from => from switch
        {
            "glassroad" => OpenGame(GlassroadId), "piecebypiece" => OpenGame(PbpId),
            "backroom" => OpenGame("backroom"), "rain-wardrobe" => OpenGame("rain-wardrobe"), _ => null,
        };
#if DEBUG
        internal static Func<bool> CounterPreviewOn { get; set; } = () => ShopPreviewBackend.Enabled;
        internal static Func<ShopPreviewBackend> CounterPreview { get; set; } = () => ShopPreviewBackend.Shared;
#endif

        private static readonly List<Action<string>> CounterOnClosed = new();
        private static ICounterSurface? _counterSheetHost;
        private static ICounterSheetView? _counterSheetView;
        private static GameCounterSheet? _counterGameSheet;
        private static PrizeCounterRelay? _counterSheetRelay;
        private static string _counterSheetFrom = "wallet";
        private static string? _counterSheetTab, _counterSheetOpener, _counterSheetUrl;
        private static int _counterSheetGeneration;
        private static bool _counterSheetIsWallet, _counterInGame, _counterSheetDisposing, _counterSheetSigningIn;

        private string _counterFrom = "wallet";
        private string? _counterTab, _counterOpener, _closeReason;
        private PrizeCounterRelay? _counterRelay;
        private int _counterGeneration; private bool _counterSigningIn;

        internal static bool IsCounterSheetOpen => _counterSheetHost != null;
        internal static CounterSheetRules.Surface OpenSurface => _counterSheetHost != null
            ? (_counterInGame ? CounterSheetRules.Surface.GameSheet : CounterSheetRules.Surface.DoorSheet)
            : OpenCounterWindow() != null ? CounterSheetRules.Surface.Window : CounterSheetRules.Surface.None;
        internal static bool IsCounterInFront => _counterSheetHost?.IsForeground ?? OpenCounterWindow() is { IsActive: true, _closing: false };
        internal static bool IsCounterReady => _counterSheetHost?.IsReady ?? OpenCounterWindow() is { KeptEscapeReady: true };

        private static GameWindow? OpenGame(string id) { lock (Open) return Open.FirstOrDefault(w => string.Equals(w.Spec.Id, id, StringComparison.OrdinalIgnoreCase) && !w._closing); }
        private static GameCounterSheet? GameSheetFor(string? from) { try { return GameHostOf(from) is { } g ? GameCounterSheet.For(g, from!) : null; } catch (Exception ex) { Log.Warning("PrizeCounter: game sheet lookup failed: {E}", ex.Message); return null; } }
        internal static void BringCounterForward() { if (_counterSheetHost != null) _counterSheetHost.FocusWeb(); else OpenCounterWindow()?.Activate(); }
        internal static void DetachCounterOpener(Action<string> onClosed) => CounterOnClosed.Remove(onClosed);
        private static Action<string>[] TakeCounterOpeners() { var list = CounterOnClosed.ToArray(); CounterOnClosed.Clear(); return list; }

        internal static void PostCounterKeptEscape()
        {
            if (_counterSheetHost is { } sheet) { try { sheet.Post(new { type = "kept-escape" }); sheet.FocusWeb(); } catch (Exception ex) { Log.Debug("PrizeCounter: kept Escape post failed: {E}", ex.Message); } return; }
            OpenCounterWindow()?.PostKeptEscape();
        }

        /// <summary>WPF Launch (:324): open the counter or bring it forward; game doors open the 2D sheet inside
        /// their own window and fall back to the standalone window when no sheet can mount or Force3D is on.</summary>
        internal static GameWindow? LaunchPrizeCounter(string from = "wallet", string? tab = null, Action<string>? onClosed = null)
        {
            tab = PrizeCounterRules.CounterTab(tab);
            var want = CounterSheetRules.PickSurface(from, onClosed != null, Force3D);
            var game = want == CounterSheetRules.Surface.GameSheet ? GameSheetFor(from) : null;
            if (want == CounterSheetRules.Surface.GameSheet && game == null) want = CounterSheetRules.Surface.Window;
            if (CounterSheetRules.ClosesOpenFirst(OpenSurface, want, game != null && ReferenceEquals(game.View, _counterSheetView))) CloseCounterFor(PrizeCounterRules.CloseBack);
            if (onClosed != null) CounterOnClosed.Add(onClosed);

            if (_counterSheetHost != null)
            {
                if (PrizeCounterRules.ReopensOnTab(_counterSheetTab, tab)) { (_counterSheetTab, _counterSheetFrom) = (tab, string.IsNullOrWhiteSpace(from) ? _counterSheetFrom : from); ReloadCounterSheet(_counterSheetOpener); }
                _counterSheetHost?.FocusWeb(); return null;
            }
            var w = OpenCounterWindow();
            if (w != null)
            {
                if (PrizeCounterRules.ReopensOnTab(w._counterTab, tab)) { (w._counterTab, w._counterFrom) = (tab, string.IsNullOrWhiteSpace(from) ? w._counterFrom : from); w.ReloadCounter(w._counterOpener); }
                w.Activate(); return w;
            }
            var doorFrom = string.IsNullOrWhiteSpace(from) ? "wallet" : from;
            if (game != null)
            {
                (_counterSheetFrom, _counterSheetTab) = (doorFrom, tab);
                if (TryLaunchSheet(game.View, ++_counterSheetGeneration, game)) return null;
                Log.Warning("PrizeCounter: no sheet over {From}, the counter window opens", doorFrom);
            }
            try
            {
                w = new GameWindow(Games[PrizeCounterId]) { _counterFrom = doorFrom, _counterTab = tab };
                w.Load(Server()); w.CenterDefaultFrame(onMain: true); w.Show(); return w;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "PrizeCounter: launch failed");
                PrizeCounterRules.NotifyOpeners(TakeCounterOpeners(), PrizeCounterRules.CloseFailed);
                return null;
            }
        }

        private static bool TryLaunchSheet(ICounterSheetView? view, int generation, GameCounterSheet? game)
        {
            if (view == null) return false;
            try
            {
                SheetCounterSurface? surface = null;
                surface = SheetCounterSurface.TryOpen(view, why => OnCounterSheetWantsClose(surface, why));
                if (surface == null) return false;
                (_counterSheetIsWallet, _counterSheetView, _counterGameSheet, _counterInGame, _counterSheetHost) = (game == null, view, game, game != null, surface);
                var url = _counterSheetUrl = Server().Url("prizecounter/sheet.html");
                (_counterSheetOpener, _counterSheetGeneration, _counterSheetRelay) = (FriendsHead.Identity()?.UnifiedId, generation, NewCounterRelay(() => _counterSheetOpener));
                game?.Freeze();
                if (view.DoorWindow is { IsActive: false } door) { try { door.Activate(); } catch (Exception ex) { Diag.Swallowed(ex); } }
                surface.NavigatePage(url, () =>
                {
                    if (generation != _counterSheetGeneration || !ReferenceEquals(surface, _counterSheetHost)) return;
                    surface.Post(BuildCounterInit(_counterSheetFrom, _counterSheetTab, _counterSheetIsWallet));
                    if (game != null) Dispatcher.UIThread.Post(() =>
                    {
                        try { if (ReferenceEquals(surface, _counterSheetHost)) _counterSheetHost?.FocusWeb(); }
                        catch (Exception ex) { Log.Debug("PrizeCounter: sheet focus failed: {E}", ex.Message); }
                    });
                }, m => OnCounterSheetMessage(m, generation));
                surface.FocusWeb();
                return true;
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "PrizeCounter: sheet launch failed");
                CloseCounterSheetFor(PrizeCounterRules.CloseFailed);
                game?.Thaw();
                return true;
            }
        }

        private static void OnCounterSheetWantsClose(ICounterSurface? surface, string why)
        {
            if (surface == null || !ReferenceEquals(surface, _counterSheetHost)) return;
            Dispatcher.UIThread.Post(() => { if (ReferenceEquals(surface, _counterSheetHost)) CloseCounterSheetFor(CounterSheetRules.SheetCloseReason(why)); });
        }

        private static void CloseCounterSheetFor(string reason)
        {
            if (_counterSheetDisposing) return;
            _counterSheetDisposing = true;
            Action<string>[] openers;
            try
            {
                ++_counterSheetGeneration;
                var host = _counterSheetHost;
                var game = _counterGameSheet;
                (_counterSheetHost, _counterSheetView, _counterGameSheet, _counterSheetRelay, _counterSheetOpener, _counterSheetUrl) = (null, null, null, null, null, null);
                (_counterSheetIsWallet, _counterInGame) = (false, false);
                game?.ArmFocusOnThaw(reason == PrizeCounterRules.CloseBack);
                if (host != null) { try { host.Close(animate: reason == PrizeCounterRules.CloseBack || reason == PrizeCounterRules.CloseWear); } catch (Exception ex) { Diag.Swallowed(ex); } }
            }
            finally { openers = TakeCounterOpeners(); _counterSheetDisposing = false; }
            PrizeCounterRules.NotifyOpeners(openers, reason);
        }

        /// <summary>WPF App.OnExit (:6433) CloseFor(CloseAppExit).</summary>
        internal static void CloseCounterForExit() => CloseCounterFor(PrizeCounterRules.CloseAppExit);
        internal static void CloseCounterFor(string reason) { if (_counterSheetHost != null) CloseCounterSheetFor(reason); else OpenCounterWindow()?.CloseFor(reason); }
        private static GameWindow? OpenCounterWindow() { lock (Open) return Open.Find(x => x.Spec.Id == PrizeCounterId); }

        /// <summary>WPF CloseFor (:412): the first reason named wins.</summary>
        internal void CloseFor(string reason) { _closeReason ??= reason; Close(); }
        private void WireCounter()
        {
            // The lifetime's own close at shutdown is an app exit, never a back to the game under it.
            Closing += (_, e) => { if (e.CloseReason == WindowCloseReason.ApplicationShutdown) _closeReason ??= PrizeCounterRules.CloseAppExit; };
            Closed += (_, _) => { ++_counterGeneration; (_counterRelay, _counterOpener) = (null, null); PrizeCounterRules.NotifyOpeners(TakeCounterOpeners(), _closeReason ?? PrizeCounterRules.CloseBack); };
        }

        private static PrizeCounterRelay NewCounterRelay(Func<string?> opener)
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

        private void StartCounter(string? opener) { _counterOpener = opener; ++_counterGeneration; _counterRelay = NewCounterRelay(() => _counterOpener); }
        private void ReloadCounter(string? opener) { StartCounter(opener); IsReady = false; if (PageUrl != null) Web.Navigate(PageUrl); }

        private static void ReloadCounterSheet(string? opener)
        {
            if (_counterSheetHost is not { } surface || _counterSheetUrl == null) return;
            var gen = ++_counterSheetGeneration;
            (_counterSheetOpener, _counterSheetRelay) = (opener, NewCounterRelay(() => _counterSheetOpener));
            try { surface.NavigatePage(_counterSheetUrl, () => { if (gen == _counterSheetGeneration && ReferenceEquals(surface, _counterSheetHost)) surface.Post(BuildCounterInit(_counterSheetFrom, _counterSheetTab, _counterSheetIsWallet)); }, m => OnCounterSheetMessage(m, gen)); }
            catch (Exception ex) { Log.Warning(ex, "PrizeCounter: sheet reload failed, closing"); CloseCounterSheetFor(PrizeCounterRules.CloseFailed); }
        }

        private void HandleCounter(JObject o)
        {
            if ((string?)o["type"] == "ready") { IsReady = true; Post(BuildCounterInit(_counterFrom, _counterTab, false)); try { Web.Focus(); } catch (Exception ex) { Log.Debug("PrizeCounter: focus: {E}", ex.Message); } return; }
            HandleCounterCommon(o, _counterRelay, _counterGeneration, () => !_closing && _counterRelay != null, () => _counterGeneration, Post, CloseFor, () => Dispatcher.UIThread.Post(() => _ = SignInFromCounterPage()));
        }

        private static void OnCounterSheetMessage(JObject o, int gen)
        {
            if (gen != _counterSheetGeneration || _counterSheetHost is not { } surface) return;
            HandleCounterCommon(o, _counterSheetRelay, gen, () => ReferenceEquals(surface, _counterSheetHost), () => _counterSheetGeneration, surface.Post,
                r => Dispatcher.UIThread.Post(() => { if (gen == _counterSheetGeneration) CloseCounterSheetFor(r); }),
                () => Dispatcher.UIThread.Post(() => _ = SignInFromCounterSheetAsync(gen)));
        }

        private static void HandleCounterCommon(JObject o, PrizeCounterRelay? relay, int generation, Func<bool> alive,
            Func<int> currentGen, Action<object> post, Action<string> close, Action signIn)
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
                        try
                        {
                            var rainOn = RainV2Gate.On;
                            var reply = PrizeCounterRules.RefusesBuy(op, body, rainOn) ? PrizeCounterRelay.Refusal("unavailable")
                                : PrizeCounterRules.HideRain(await relay.RelayAsync(op, body, idem).ConfigureAwait(false), rainOn);
                            Dispatcher.UIThread.Post(() =>
                            {
                                try { if (generation == currentGen() && alive()) post(new { type = "reply", reqId, body = reply }); }
                                catch (Exception ex) { Log.Debug("PrizeCounter: reply post failed: {E}", ex.Message); }
                            });
                        }
                        catch (Exception ex) { Log.Warning(ex, "PrizeCounter: request relay failed"); }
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
                    if (CounterPreviewOn()) { post(new { type = "worn", id = wearId, ok = !IsProfileWearId(wearId) || CounterPreview().WearProfile(wearId) }); break; }
#endif
                    Dispatcher.UIThread.Post(() =>
                    {
                        if (!alive() || generation != currentGen() || !IsProfileWearId(wearId)) return;
                        bool ok = false;
                        try { ok = CounterWearProfile(wearId!); } catch (Exception ex) { Log.Warning(ex, "PrizeCounter: profile wear failed"); }
                        try { post(new { type = "worn", id = wearId, ok }); } catch (Exception ex) { Log.Debug("PrizeCounter: worn post failed: {E}", ex.Message); }
                    });
                    break;
                case "signin": signIn(); break;
                default: Log.Debug("PrizeCounter: page message '{Type}' {Msg}", (string?)o["type"], (string?)o["msg"]); break;
            }
        }

        private async Task SignInFromCounterPage()
        {
            if (_counterSigningIn || _closing) return;
            if (!PrizeCounterRules.SignedInSince(_counterOpener, FriendsHead.Identity()?.UnifiedId))
            {
                _counterSigningIn = true;
                try { await CounterSignIn(this); } catch (Exception ex) { Log.Warning(ex, "PrizeCounter: sign-in failed"); }
                finally { _counterSigningIn = false; }
            }
            var now = FriendsHead.Identity()?.UnifiedId;
            if (!_closing && PrizeCounterRules.SignedInSince(_counterOpener, now)) ReloadCounter(now);
        }

        private static async Task SignInFromCounterSheetAsync(int generation)
        {
            if (_counterSheetSigningIn || _counterSheetHost == null || generation != _counterSheetGeneration) return;
            if (!PrizeCounterRules.SignedInSince(_counterSheetOpener, FriendsHead.Identity()?.UnifiedId))
            {
                _counterSheetSigningIn = true;
                try { if (_counterSheetHost.Window is Window owner) await CounterSignIn(owner); } catch (Exception ex) { Log.Warning(ex, "PrizeCounter: sign-in failed"); }
                finally { _counterSheetSigningIn = false; }
            }
            var now = FriendsHead.Identity()?.UnifiedId;
            if (_counterSheetHost != null && generation == _counterSheetGeneration && PrizeCounterRules.SignedInSince(_counterSheetOpener, now)) ReloadCounterSheet(now);
        }

        private static bool IsProfileWearId(string? wearId) =>
            wearId != null && (wearId.StartsWith("profile.frame.", StringComparison.Ordinal) ||
                wearId.StartsWith("profile.avatar.", StringComparison.Ordinal) ||
                wearId.StartsWith("prime.frame.", StringComparison.Ordinal));

        /// <summary>WPF BuildInit (:599). Never the token. A wallet sheet sets init.sheet = true; a game sheet omits it.</summary>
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
