using System;
using ConditioningControlPanel.Models;
using ConditioningControlPanel.Services.Tc;
using Newtonsoft.Json.Linq;
using Xunit;

namespace CCP.Core.Tests;

/// <summary>Pure T&amp;C desktop host rules in CCP.Core: edition, caps, frame gate, init, watchdog, close handshake.</summary>
public sealed class TcHostRulesTests
{
    [Theory]
    [InlineData(-1, "small")]
    [InlineData(0, "small")]
    [InlineData(1, "full")]
    [InlineData(2, "full")]
    public void Edition_any_subscriber_gets_full(int tier, string expected)
        => Assert.Equal(expected, TcRules.EditionFor(tier));

    [Fact]
    public void Edition_bool_and_subscriber_rules()
    {
        Assert.Equal("full", TcRules.EditionFor(true));
        Assert.Equal("small", TcRules.EditionFor(false));
        Assert.False(TcRules.IsSubscriber(false, false));
        Assert.False(TcRules.IsSubscriber(false, true));
        Assert.True(TcRules.IsSubscriber(true, false));
        Assert.True(TcRules.IsSubscriber(true, true));
        Assert.Equal("none", TcRules.MedalFor(false));
        Assert.Equal("gold", TcRules.MedalFor(true));
    }

    [Fact]
    public void Caps_carry_v2_fields_and_expo_only_for_full()
    {
        var small = TcRules.Caps("small", saveSlot: true, expoCap: new JObject { ["state"] = "ready" });
        Assert.Equal("small", (string?)small["edition"]);
        Assert.Equal("desktop", (string?)small["platform"]);
        Assert.True((bool)small["saveSlot"]!);
        Assert.Null(small["expo"]);

        var unknown = TcRules.Caps("gold", saveSlot: false, expoCap: new JObject { ["state"] = "ready" });
        Assert.Equal("small", (string?)unknown["edition"]);
        Assert.Null(unknown["expo"]);

        var full = TcRules.Caps("full", saveSlot: true, expoCap: new JObject { ["state"] = "absent", ["mb"] = 250 });
        Assert.Equal("full", (string?)full["edition"]);
        Assert.Equal("absent", (string?)full["expo"]!["state"]);
        Assert.Null(TcRules.Caps("full", saveSlot: false)["expo"]);
    }

    private static TcGateResult Gate(string json) => TcFrameGate.Check(JToken.Parse(json));

    [Theory]
    [InlineData("{\"type\":\"ready\",\"protocol\":1}")]
    [InlineData("{\"type\":\"heartbeat\"}")]
    [InlineData("{\"type\":\"exit-done\"}")]
    [InlineData("{\"type\":\"save-ask\"}")]
    [InlineData("{\"type\":\"expo-fetch\"}")]
    [InlineData("{\"type\":\"expo-cancel\"}")]
    [InlineData("{\"type\":\"tab\",\"title\":null}")]
    [InlineData("{\"type\":\"own-media-list\"}")]
    public void FrameGate_accepts_bare_contract_frames(string json) => Assert.True(Gate(json).Accepted);

    [Theory]
    [InlineData("{\"type\":\"net\",\"path\":\"/v2/admin\"}")]
    [InlineData("{\"type\":\"EXPO-FETCH\"}")]
    [InlineData("{\"type\":\"run-ended\"}")]
    [InlineData("{\"kind\":\"ready\"}")]
    [InlineData("[\"ready\"]")]
    [InlineData("\"ready\"")]
    public void FrameGate_refuses_unknown_or_bad_shapes(string json) => Assert.False(Gate(json).Accepted);

    [Fact]
    public void FrameGate_refuses_null() => Assert.False(TcFrameGate.Check(null).Accepted);

    [Theory]
    [InlineData("ending", "upgrade")]
    [InlineData("llama8", "upgrade")]
    [InlineData("transmission", "download")]
    [InlineData("locked-tile", "account")]
    [InlineData("pause", "upgrade")]
    [InlineData("save-sleep", "upgrade")]
    public void FrameGate_accepts_fixed_nudge_ids(string where, string want)
    {
        var r = Gate($"{{\"type\":\"nudge\",\"where\":\"{where}\",\"want\":\"{want}\"}}");
        Assert.True(r.Accepted);
        Assert.Equal(where, r.Frame!.Where);
        Assert.Equal(want, r.Frame.Want);
    }

    [Theory]
    [InlineData("{\"type\":\"nudge\",\"where\":\"shop\",\"want\":\"upgrade\"}")]
    [InlineData("{\"type\":\"nudge\",\"where\":\"ending\",\"want\":\"https://evil.example\"}")]
    [InlineData("{\"type\":\"nudge\",\"where\":\"ending\"}")]
    public void FrameGate_refuses_bad_nudge_ids(string json) => Assert.False(Gate(json).Accepted);

    [Fact]
    public void FrameGate_enforces_save_offer_char_and_byte_caps()
    {
        var ok = TcFrameGate.Check(new JObject { ["type"] = "save-offer", ["save"] = new string('a', TcRules.MaxSaveChars) });
        Assert.True(ok.Accepted);

        var overChars = TcFrameGate.Check(new JObject { ["type"] = "save-offer", ["save"] = new string('a', TcRules.MaxSaveChars + 1) });
        Assert.Equal(TcFrameGate.RefuseTooBig, overChars.Refusal);

        var overBytes = TcFrameGate.Check(new JObject { ["type"] = "save-offer", ["save"] = new string('é', 256_001) });
        Assert.Equal(TcFrameGate.RefuseTooBig, overBytes.Refusal);

        Assert.Equal(TcFrameGate.RefuseField, Gate("{\"type\":\"save-offer\",\"save\":\"\"}").Refusal);
    }

    [Theory]
    [InlineData("https://cclabs.app/")]
    [InlineData("https://www.cclabs.app/download")]
    [InlineData("https://app.cclabs.app/tc?from=desktop")]
    [InlineData("https://discord.gg/YxVAMt4qaZ")]
    [InlineData("https://neal.fun/")]
    [InlineData("https://neal.fun/stimulation-clicker/")]
    public void FrameGate_open_url_allows_contract_list(string url)
    {
        var r = TcFrameGate.Check(new JObject { ["type"] = "open-url", ["url"] = url });
        Assert.True(r.Accepted);
        Assert.Equal(url, r.Frame!.Url);
    }

    [Theory]
    [InlineData("http://cclabs.app/")]
    [InlineData("https://cclabs.app.evil.example/")]
    [InlineData("https://tc.cclabs.app/")]
    [InlineData("https://user@cclabs.app/")]
    [InlineData("https://cclabs.app:8443/")]
    [InlineData("https://neal.fun/other")]
    [InlineData("https://discord.gg/other")]
    [InlineData("https://cclabs.app/a b")]
    [InlineData("javascript:alert(1)")]
    [InlineData("file:///etc/passwd")]
    public void FrameGate_open_url_refuses_other_urls(string url)
    {
        var r = TcFrameGate.Check(new JObject { ["type"] = "open-url", ["url"] = url });
        Assert.False(r.Accepted);
        Assert.Equal(TcFrameGate.RefuseUrl, r.Refusal);
    }

    [Fact]
    public void FrameGate_checks_haptic_ending_achievement_exit_and_log()
    {
        var hap = Gate("{\"type\":\"haptic\",\"level\":5,\"ms\":99999,\"tag\":\"lucky\"}");
        Assert.True(hap.Accepted);
        Assert.Equal(1.0, hap.Frame!.Level);
        Assert.Equal(TcFrameGate.MaxHapticMs, hap.Frame.Ms);
        Assert.Equal("lucky", hap.Frame.Tag);

        Assert.False(Gate("{\"type\":\"fuzz-ended\",\"minutes\":30,\"ending\":\"ll_end\\n\"}").Accepted);
        var ended = Gate("{\"type\":\"fuzz-ended\",\"minutes\":71.5,\"ending\":\"llama_expo\"}");
        Assert.True(ended.Accepted);
        Assert.Equal(("llama_expo", 71), (ended.Frame!.Ending, ended.Frame.Minutes));

        Assert.False(Gate("{\"type\":\"achievement\",\"id\":\"ac_5k\\n\"}").Accepted);
        Assert.Equal("ac_5k", Gate("{\"type\":\"achievement\",\"id\":\"ac_5k\"}").Frame!.Id);

        Assert.Equal("key", Gate("{\"type\":\"exit\",\"reason\":\"key\"}").Frame!.Reason);
        Assert.Equal("back", Gate("{\"type\":\"exit\",\"reason\":\"panic\"}").Frame!.Reason);

        var log = TcFrameGate.Check(new JObject { ["type"] = "log", ["level"] = "loud", ["msg"] = new string('x', 2000) });
        Assert.Equal("info", log.Frame!.Reason);
        Assert.Equal(TcFrameGate.MaxLogChars, log.Frame.Save!.Length);
    }

    [Fact]
    public void InitFrame_carries_protocol_1_caps_and_does_not_mutate_input()
    {
        var v2 = TcRules.Caps("full", saveSlot: false);
        var init = TcHostRules.InitFrame("it", MotionLevel.Reduced, gentle: true, BuiltInMods.BambiSleepId, v2);
        Assert.Null(v2["sparkles"]);
        Assert.Equal("init", (string?)init["type"]);
        Assert.Equal(1, (int)init["protocol"]!);
        Assert.Equal("it", (string?)init["lang"]);
        Assert.True((bool)init["reduced"]!);
        Assert.Equal("reduced", (string?)init["motion"]);
        Assert.True((bool)init["gentle"]!);
        Assert.Equal("bambi", (string?)init["mod"]);
        var caps = (JObject)init["caps"]!;
        Assert.Equal("full", (string?)caps["edition"]);
        Assert.Equal("desktop", (string?)caps["platform"]);
        Assert.False((bool)caps["saveSlot"]!);
        Assert.False((bool)caps["scrolller"]!["consent"]!);
        Assert.False((bool)caps["sparkles"]!);
        Assert.False((bool)caps["toys"]!);
        Assert.False((bool)caps["toysConnected"]!);
        Assert.Equal("circe", (string?)caps["words"]!["bank"]);
        Assert.Null(caps["expo"]);
        Assert.Equal("en", (string?)TcHostRules.InitFrame(" ", MotionLevel.Full, false, null, TcRules.Caps("small", false))["lang"]);
    }

    [Theory]
    [InlineData(false, 44, 0, "Keep")]
    [InlineData(false, 45, 0, "Close")]
    [InlineData(true, 500, 89, "Keep")]
    [InlineData(true, 0, 90, "Close")]
    public void Watchdog_enforces_45s_before_ready_and_90s_after(bool ready, int sinceAny, int sinceBeat, string expected)
        => Assert.Equal(expected, TcHostRules.Watch(ready, TimeSpan.FromSeconds(sinceAny), TimeSpan.FromSeconds(sinceBeat)).ToString());

    [Fact]
    public void CloseNow_and_host_frames_match_contract()
    {
        Assert.True(TcHostRules.CloseNow(true, TimeSpan.Zero));
        Assert.False(TcHostRules.CloseNow(false, TimeSpan.FromMilliseconds(799)));
        Assert.True(TcHostRules.CloseNow(false, TimeSpan.FromMilliseconds(800)));

        var s = TcHostRules.Suspend(true, TcHostRules.ReasonPanic);
        Assert.Equal("suspend", (string?)s["type"]);
        Assert.True((bool)s["on"]!);
        Assert.Equal("panic", (string?)s["reason"]);
        Assert.Equal("focus", (string?)TcHostRules.Suspend(false, "other")["reason"]);

        var c = TcHostRules.Close("back");
        Assert.Equal("close", (string?)c["type"]);
        Assert.Equal("back", (string?)c["reason"]);
    }
}
