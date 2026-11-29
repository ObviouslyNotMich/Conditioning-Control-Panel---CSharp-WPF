// PORTED from ConditioningControlPanel/Services/Tc/TcHostService.cs (ledger commits 21899cde85,
// 876b22252d, f1b7924f4d, 15d5a5e50a): Terms & Conditioning (Resources/web/fuzz/index.html,
// wire fuzz/CONTRACT.md + Contract v2) on the shared GameWindow.
// One tile for everyone, never locked (shown only when fuzz/index.html is on disk); edition is read
// once at launch (any subscriber = full, else small). Every page frame passes TcFrameGate. Every
// ready frame gets a fresh init (Main menu location.reload()). Panic posts suspend panic and closes
// immediately; kept Escape routes to PanicPolicy.KeptEscapePage.Tc when in front and ready.
// Watchdog: 45 s before ready, 90 s without heartbeat after. Page exit ends on exit-done or 800 ms.
// Pictures, Sparkles, toys, save carry and Expo are later slices: their caps go out off here.
using System;
using System.IO;
using Avalonia.Threading;
using ConditioningControlPanel.Avalonia.Platform;
using ConditioningControlPanel.Localization;
using ConditioningControlPanel.Models;
using ConditioningControlPanel.Services;
using ConditioningControlPanel.Services.Safety;
using ConditioningControlPanel.Services.Tc;
using Newtonsoft.Json.Linq;
using Serilog;

namespace ConditioningControlPanel.Avalonia.Views.Games
{
    internal sealed partial class GameWindow
    {
        internal const string TcId = "tc";

        private bool IsTc => string.Equals(Spec.Id, TcId, StringComparison.OrdinalIgnoreCase);

        /// <summary>Test seam: override the web root probed by <see cref="TcTreePresent"/>.</summary>
        internal static Func<string?>? TcWebRootOverride { get; set; }

        /// <summary>Test seam: intercept the tier-card / reconnect open on a page <c>nudge</c> frame.</summary>
        internal static Action<bool>? TcOpenTierCardOverride { get; set; }

        /// <summary>The web root served for T&amp;C. DEBUG only: <c>CCP_TC_WEB_ROOT</c> points it at a checkout.</summary>
        internal static string TcWebRoot()
        {
            if (TcWebRootOverride?.Invoke() is { Length: > 0 } overridden) return overridden;
#if DEBUG
            var dev = Environment.GetEnvironmentVariable("CCP_TC_WEB_ROOT");
            if (!string.IsNullOrWhiteSpace(dev) && Directory.Exists(dev)) return dev;
#endif
            return Path.Combine(AppContext.BaseDirectory, "Resources", "web");
        }

        /// <summary>The launcher tile shows only when <c>fuzz/index.html</c> is present on disk.</summary>
        internal static bool TcTreePresent
        {
            get
            {
                try { return File.Exists(Path.Combine(TcWebRoot(), "fuzz", "index.html")); }
                catch (Exception ex) { Diag.Swallowed(ex); return false; }
            }
        }

        internal static bool TcGate()
        {
            if (TcTreePresent) return true;
            Log.Warning("TcHost: no game tree on disk, nothing to open");
            return false;
        }

        private string _tcEdition = TcRules.EditionSmall;
        private bool _tcOpen, _tcExiting, _tcFocusHeld, _tcPanicPosted;
        private DateTime _tcLastAnyUtc, _tcLastBeatUtc;
        private DateTime? _tcCloseAskedUtc;
        private DispatcherTimer? _tcWatch, _tcCloseClock;
        private WebAssetServer? _tcDevServer;

        /// <summary>The edition this window opened with (read once at launch).</summary>
        internal string TcEdition => _tcEdition;

        /// <summary>Clock seam for deterministic watchdog and close-handshake tests.</summary>
        internal Func<DateTime> TcClock { get; set; } = () => DateTime.UtcNow;

        private static string ReadTcEdition()
        {
            try
            {
                return TcRules.EditionFor(TcRules.IsSubscriber(
                    CoreAccount.HasPremiumAccess,
                    ProviderSubscription.IsInviteWeekOnly(AccountSeed.Patreon, AccountSeed.SubscribeStar, CoreSettings.Current)));
            }
            catch (Exception ex) { Diag.Swallowed(ex); return TcRules.EditionSmall; }
        }

        private void WireTc()
        {
            _tcEdition = ReadTcEdition();
            var profile = Path.Combine(CorePaths.UserData, "browser_data_tc");
            // fuzz/bridge.js uses window.chrome.webview; WebKitGTK/WPE needs the carrier shim.
            Web.InjectCarrier = true;
            Web.WindowsBrowserArguments = "--autoplay-policy=no-user-gesture-required";
            Web.WindowsUserDataFolder = profile;
            Web.PersistentUserDataFolder = profile;
            Web.BrowserProcessFailed += () => { if (!_closing) CloseTcImmediate(); };
            Opened += (_, _) => OpenTc();
            Activated += (_, _) => OnTcActivated();
            Closed += (_, _) => CloseTcCleanup();
        }

        private WebAssetServer? TryStartTcDevServer()
        {
#if DEBUG
            if (TcWebRootOverride != null) return null;
            var dev = Environment.GetEnvironmentVariable("CCP_TC_WEB_ROOT");
            if (!string.IsNullOrWhiteSpace(dev) && Directory.Exists(dev))
                return _tcDevServer ??= new WebAssetServer(dev) { AssetsRoot = () => CorePaths.EffectiveAssets };
#endif
            return null;
        }

        private void OpenTc()
        {
            if (_tcOpen) return;
            _tcOpen = true;
            _tcCloseAskedUtc = null;
            _tcFocusHeld = false;
            _tcExiting = false;
            _tcPanicPosted = false;
            _tcLastAnyUtc = _tcLastBeatUtc = TcClock();
            _tcWatch = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            _tcWatch.Tick += (_, _) => CheckTcWatch(TcClock());
            _tcWatch.Start();
            Log.Information("TcHost: launched ({Edition})", _tcEdition);
        }

        private void CloseTcCleanup()
        {
            _tcOpen = false;
            try { _tcWatch?.Stop(); } catch (Exception ex) { Diag.Swallowed(ex); }
            try { _tcCloseClock?.Stop(); } catch (Exception ex) { Diag.Swallowed(ex); }
            _tcWatch = _tcCloseClock = null;
            _tcCloseAskedUtc = null;
            _tcFocusHeld = false;
            try { _tcDevServer?.Dispose(); } catch (Exception ex) { Diag.Swallowed(ex); }
            _tcDevServer = null;
            Log.Information("TcHost: closed");
        }

        /// <summary>Hard exit funnel (panic, watchdog, boot-error, browser crash, exit completion).
        /// Posts <c>suspend panic</c> and closes immediately without waiting on the page.</summary>
        internal void CloseTcForPanic() => CloseTcImmediate();

        private void CloseTcImmediate()
        {
            try { _tcWatch?.Stop(); } catch (Exception ex) { Diag.Swallowed(ex); }
            try { _tcCloseClock?.Stop(); } catch (Exception ex) { Diag.Swallowed(ex); }
            _tcWatch = _tcCloseClock = null;
            _tcCloseAskedUtc = null;
            if (!_tcPanicPosted)
            {
                _tcPanicPosted = true;
                try { Post(TcHostRules.Suspend(true, TcHostRules.ReasonPanic)); } catch (Exception ex) { Diag.Swallowed(ex); }
            }
            if (!_closing) Close();
        }

        /// <summary>Graceful host-initiated close: posts <c>close {reason}</c>, then closes on
        /// <c>exit-done</c> or at <see cref="TcHostRules.CloseForce"/> (800 ms).</summary>
        internal void RequestTcClose(string reason)
        {
            if (_closing) return;
            try { Post(TcHostRules.Close(reason)); } catch (Exception ex) { Diag.Swallowed(ex); }
            _tcExiting = true;
            StartTcCloseClock();
        }

        private void OnTcReady()
        {
            IsReady = true;
            _tcLastAnyUtc = _tcLastBeatUtc = TcClock();
            try
            {
                var s = CoreSettings.Current;
                var caps = TcRules.Caps(_tcEdition, saveSlot: false);
                var init = TcHostRules.InitFrame(LocalizationManager.Instance.CurrentLanguage,
                    s.MotionLevel, GentleVisuals.On, App.Mods?.ActiveModId, caps);
                Post(init);
            }
            catch (Exception ex) { Log.Warning("Tc: init post failed: {E}", ex.Message); }
            Web.FocusPage();
        }

        private void HandleTc(JObject o)
        {
            if (_closing) return;
            _tcLastAnyUtc = TcClock();
            var gate = TcFrameGate.Check(o);
            if (!gate.Accepted || gate.Frame is not { } f)
            {
                Log.Debug("Tc: page frame refused ({Type}: {Why})", (string?)o["type"], gate.Refusal);
                return;
            }
            try
            {
                switch (f.Type)
                {
                    case "ready":
                        OnTcReady();
                        break;
                    case "heartbeat":
                        _tcLastBeatUtc = _tcLastAnyUtc;
                        break;
                    case "boot-error":
                        Log.Warning("Tc: page boot-error: {Msg}", f.Save);
                        CloseTcImmediate();
                        break;
                    case "exit":
                        // Page's own Leave: winds down and posts exit-done; Escape never sends this.
                        _tcExiting = true;
                        StartTcCloseClock();
                        break;
                    case "exit-done":
                        if (_tcCloseAskedUtc != null) CloseTcImmediate();
                        break;
                    case "open-url":
                        // Allow-list already enforced by TcFrameGate.OpenUrl.
                        ExternalOpener.Open(f.Url);
                        break;
                    case "nudge":
                        OpenTcTierCard();
                        break;
                    case "log":
                        switch (f.Reason)
                        {
                            case "error": Log.Error("[Page:tc] {Msg}", f.Save); break;
                            case "warn": Log.Warning("[Page:tc] {Msg}", f.Save); break;
                            case "info": Log.Information("[Page:tc] {Msg}", f.Save); break;
                            default: Log.Debug("[Page:tc] {Msg}", f.Save); break;
                        }
                        break;
                    default:
                        Log.Debug("Tc: {Type} not handled by this build yet", f.Type);
                        break;
                }
            }
            catch (Exception ex) { Log.Warning("Tc: message handler threw ({Type}): {E}", f.Type, ex.Message); }
        }

        private void OpenTcTierCard()
        {
            if (_closing) return;
            try
            {
                Post(TcHostRules.Suspend(true, TcHostRules.ReasonFocus));
                _tcFocusHeld = true;
                bool reconnect = TierGate.ReconnectIsTheAnswer();
                if (TcOpenTierCardOverride != null) { TcOpenTierCardOverride(reconnect); return; }
                if (reconnect) _ = Windows.MainShellWindow.Current?.StartPatreonReconnectFromGate();
                else Windows.MainShellWindow.Current?.ShowVaultGate(null, 1);
            }
            catch (Exception ex) { Log.Warning("Tc: tier card failed: {E}", ex.Message); }
        }

        private void OnTcActivated()
        {
            if (!_tcFocusHeld || _closing) return;
            _tcFocusHeld = false;
            try { Post(TcHostRules.Suspend(false, TcHostRules.ReasonFocus)); } catch (Exception ex) { Diag.Swallowed(ex); }
        }

        private void StartTcCloseClock()
        {
            if (_closing || _tcCloseAskedUtc != null) return;
            _tcCloseAskedUtc = TcClock();
            _tcCloseClock = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            _tcCloseClock.Tick += (_, _) => CheckTcCloseClock(TcClock());
            _tcCloseClock.Start();
        }

        private void CheckTcCloseClock(DateTime now)
        {
            if (!_closing && _tcCloseAskedUtc is { } asked && TcHostRules.CloseNow(false, now - asked))
                CloseTcImmediate();
        }

        private void CheckTcWatch(DateTime now)
        {
            if (_closing) return;
            if (TcHostRules.Watch(IsReady, now - _tcLastAnyUtc, now - _tcLastBeatUtc) == TcWatchVerdict.Close)
            {
                Log.Warning("Tc: page silent (ready={Ready}) - closing", IsReady);
                CloseTcImmediate();
            }
        }

        internal void SimulateTcActivatedForTests() => OnTcActivated();
        internal void ResetTcWatchForTests(DateTime now) { _tcLastAnyUtc = _tcLastBeatUtc = now; }
        internal void CheckTcWatchForTests(DateTime now) => CheckTcWatch(now);
        internal void CheckTcCloseClockForTests(DateTime now) => CheckTcCloseClock(now);
    }
}
