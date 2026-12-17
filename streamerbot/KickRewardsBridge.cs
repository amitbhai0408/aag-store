// ============================================================================
// AAG SMP - STREAMER.BOT <-> KICK REWARDS BRIDGE (Streamer.bot v1.0.7+)
// ============================================================================
// Paste any of these methods into Streamer.bot -> Actions -> Core -> C# -> Execute C# Code
// Make sure to add reference: System.Net.Http (if not auto-referenced)
// ============================================================================

using System;
using System.Net.Http;
using System.Text;

public class CPHInline
{
    private static readonly HttpClient http = new HttpClient();
    private const string API_BASE = "https://store.aagmc.fun";
    private const string ADMIN_KEY = "aag_super_secret_admin_key_2026";
    private const string KICK_CHANNEL = "aagop04"; // Change if your Kick slug is different

    // 1. Trigger: Kick Chat Command "!link"
    public bool KickLinkCommand()
    {
        string kickUser = GetArg("userName", GetArg("user", ""));
        string player = GetArg("rawInput", "").Trim();
        if (string.IsNullOrEmpty(player))
        {
            ReplyKick($"@{kickUser} Use: !link YourMinecraftName (Example: !link AAGOP_)");
            return true;
        }

        string json = $"{{\"kickUser\":\"{Esc(kickUser)}\",\"player\":\"{Esc(player)}\"}}";
        string resp = PostJson("/api/kick/link", json);
        string msg = ExtractJsonString(resp, "message");
        if (string.IsNullOrEmpty(msg)) msg = ExtractJsonString(resp, "error");
        if (!string.IsNullOrEmpty(msg)) ReplyKick(msg);
        return true;
    }

    // 2. Trigger: Kick Chat Command "!claim" (supports "!claim" OR 1-step "!claim PlayerName")
    public bool KickClaimCommand()
    {
        string kickUser = GetArg("userName", GetArg("user", ""));
        string playerArg = GetArg("rawInput", "").Trim();
        string json = string.IsNullOrEmpty(playerArg)
            ? $"{{\"kickUser\":\"{Esc(kickUser)}\",\"reason\":\"Kick !claim\"}}"
            : $"{{\"kickUser\":\"{Esc(kickUser)}\",\"player\":\"{Esc(playerArg)}\",\"reason\":\"Kick !claim\"}}";
        string resp = PostJson("/api/kick/reward", json);
        string msg = ExtractJsonString(resp, "message");
        if (string.IsNullOrEmpty(msg)) msg = ExtractJsonString(resp, "error");
        if (!string.IsNullOrEmpty(msg)) ReplyKick(msg);
        return true;
    }

    // 2b. AUTO-REWARD (Recommended!): Trigger on "Kick -> Chat -> Chat Message"
    // Linked viewers just chat normally (no !claim needed!). Every 5 mins they auto-receive +5 Shards silently!
    public bool KickAutoChatReward()
    {
        string kickUser = GetArg("userName", GetArg("user", ""));
        if (string.IsNullOrEmpty(kickUser)) return true;
        string json = $"{{\"kickUser\":\"{Esc(kickUser)}\",\"reason\":\"Kick Live Watch & Chat\"}}";
        string resp = PostJson("/api/kick/reward", json);
        if (resp.Contains("\"ok\":true"))
        {
            string msg = ExtractJsonString(resp, "message");
            if (!string.IsNullOrEmpty(msg)) ReplyKick(msg);
        }
        return true;
    }

    // 3. Trigger: Kick Channel Reward Redemption (Channel Points)
    // Set reward cost/shards via rewardShards argument or default 25
    public bool KickChannelReward()
    {
        string kickUser = GetArg("userName", GetArg("user", ""));
        string rewardName = GetArg("rewardName", "Kick Channel Reward");
        int shards = 25;
        int.TryParse(GetArg("shards", "25"), out shards);
        if (shards <= 0) shards = 25;

        string json = $"{{\"kickUser\":\"{Esc(kickUser)}\",\"shards\":{shards},\"bypassCooldown\":true,\"reason\":\"{Esc(rewardName)}\"}}";
        string resp = PostJson("/api/kick/reward", json);
        string msg = ExtractJsonString(resp, "message");
        if (string.IsNullOrEmpty(msg)) msg = ExtractJsonString(resp, "error");
        if (!string.IsNullOrEmpty(msg)) ReplyKick(msg);
        return true;
    }

    // 4. Trigger: Kick Stream Online / Offline
    // Set argument "isLive" = "true" for Stream Online action, "false" for Stream Offline action
    public bool KickStreamStatus()
    {
        bool isLive = GetArg("isLive", "true").Equals("true", StringComparison.OrdinalIgnoreCase);
        string title = GetArg("streamTitle", GetArg("title", ""));
        string json = $"{{\"isLive\":{(isLive ? "true" : "false")},\"channel\":\"{Esc(KICK_CHANNEL)}\",\"title\":\"{Esc(title)}\"}}";
        PostJson("/api/kick/status", json);
        return true;
    }

    private string GetArg(string key, string fallback)
    {
        if (args.ContainsKey(key) && args[key] != null) return args[key].ToString();
        return fallback;
    }

    private void ReplyKick(string message)
    {
        try { CPH.SendKickMessage(message, true, true); } catch { }
    }

    private string PostJson(string path, string json)
    {
        try
        {
            var req = new HttpRequestMessage(HttpMethod.Post, API_BASE + path);
            req.Headers.Add("x-admin-key", ADMIN_KEY);
            req.Content = new StringContent(json, Encoding.UTF8, "application/json");
            var res = http.SendAsync(req).GetAwaiter().GetResult();
            return res.Content.ReadAsStringAsync().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            CPH.LogError("AAG Kick API Error: " + ex.Message);
            return "{\"ok\":false,\"error\":\"Store server se connect nahi ho paya.\"}";
        }
    }

    private static string Esc(string s)
    {
        return (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"");
    }

    private static string ExtractJsonString(string json, string key)
    {
        string pattern = "\"" + key + "\":\"";
        int idx = json.IndexOf(pattern, StringComparison.Ordinal);
        if (idx < 0) return "";
        int start = idx + pattern.Length;
        int end = json.IndexOf("\"", start, StringComparison.Ordinal);
        if (end < 0) return "";
        return json.Substring(start, end - start).Replace("\\\"", "\"");
    }
}
