# AAG SMP — Kick.com + Streamer.bot + Store Setup Guide

## 1. Kick Channel Name Set Karna
`server/config.json` me `"kick"` section me apna exact Kick channel slug daal do:
```json
"kick": {
  "enabled": true,
  "channel": "aagop04",
  "rewardPerClaim": 5,
  "cooldownMinutes": 5
}
```

## 2. Streamer.bot v1.0.7 Me Kick Connect Karna
1. `D:\SOFTWARE FILES\Streamer.bot-x64-1.0.7\Streamer.bot.exe` open karo.
2. **Platforms -> Kick** me jaakar apna Kick account login/connect karo.

## 3. Streamer.bot Me 3 Simple Actions Banao
`streamerbot/KickRewardsBridge.cs` file ke andar 4 ready-made C# methods hain:

1. **Action: `Kick !link`**
   - **Trigger:** `Commands -> Command Triggered` (Command: `!link`)
   - **Sub-Action:** `Core -> C# -> Execute C# Code` ➡️ `KickRewardsBridge.cs` ka `KickLinkCommand()` paste karo (Method name: `KickLinkCommand` ya `Execute` me call karo).
2. **Action: `Kick !claim`**
   - **Trigger:** `Commands -> Command Triggered` (Command: `!claim`)
   - **Sub-Action:** `Core -> C# -> Execute C# Code` ➡️ `KickClaimCommand()` paste karo.
3. **Action: `Kick Channel Reward`** (Optional, recommended!)
   - **Trigger:** `Kick -> Channel Reward -> Reward Redeemed`
   - **Sub-Action:** `Core -> Arguments -> Set Argument` (`shards` = `25`) + `Execute C# Code` ➡️ `KickChannelReward()`.
4. **Action: `Kick Live / Offline Sync`**
   - **Triggers:** `Kick -> Channel -> Stream Online` (arg `isLive` = `true`) aur `Stream Offline` (arg `isLive` = `false`)
   - **Sub-Action:** `Execute C# Code` ➡️ `KickStreamStatus()`.

## 4. Kick Developer Tab (`kick.com/settings/developer`) Kya Hai?
- Kick Developer App (`+ Create new`) sirf tab zaroori hota hai jab tumhe apni khud ki standalone OAuth bot app banani ho.
- Kyunki **Streamer.bot** already officially Kick se connected hai, isliye **Streamer.bot** ye saara kaam bina kisi alag OAuth app banaye kar deta hai!
