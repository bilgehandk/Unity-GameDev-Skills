---
name: unity-casual-meta
description: "Builds the meta layer of a mobile casual game, local-first and backend-agnostic: versioned saves with migration and tamper checks, remote-tunable settings with offline defaults, onboarding that teaches the core loop, daily rewards and timers that survive clock changes, local notifications. Use when adding progression, onboarding, daily rewards, timers or live tuning. Not for backends or ads, or basic saves (unity-project-architecture)."
license: MIT
compatibility: Unity 6 (6000.0+) for Android and iOS; 2022.3 compatible. Pure C# logic with no service SDK. Works from files alone.
metadata:
  version: "1.0.0"
  unity: "6000.0+"
---

# Casual game meta systems

## Important

- **Local first.** The game is fully playable offline. Every remote value has a local default, and every service sits behind an interface the game owns (`ISaveStore`, `IRemoteSettings`). Swapping or adding a backend later doesn't touch gameplay code.
- **The client can be edited.** Encryption and checksums on a local save stop casual editing, not a determined player. Anything worth money (purchases, competitive rewards) is validated on a server. Say so in the report.
- **Time comes from one clock.** All timers, streaks and cooldowns read one `IClock` that returns UTC. Never mix `DateTime.Now` and `DateTime.UtcNow`, and never trust that time only moves forward.
- **Teach by playing.** Onboarding teaches the core loop's verbs in the first session through play, then gets out of the way.
- Out of scope: backend integration, ad SDKs, ad placement and frequency, and retention targets. Don't give numbers for those without an official source.

## Full topic map

Read the file for the system you are building, and name it in your response.

- [Save and settings](references/save-and-settings.md): versioned envelope, migrations, checksum and encryption, the `ISaveStore` seam for cloud saves and merging, `IRemoteSettings` with defaults and safe-point apply.
- [FTUE, rewards and timers](references/ftue-rewards-timers.md): onboarding steps and skip rules, funnel events, daily reward calendar rules, energy and offline timers, local notifications and permissions.
- [DailyRewardCalendar.cs](scripts/DailyRewardCalendar.cs): calendar logic with an injectable clock, ready for unit tests.
- Basic atomic save and load: `unity-project-architecture` (this skill builds on it). The core loop and economy design: `game-design-doc`. Start-up cost of SDKs: `unity-mobile-launch`.

## Procedure

1. **Read the project:** the GDD (`Docs/GDD.md`) for the core loop and economy, the existing save code, and which SDKs are already installed. Ask which systems the user wants; build only those.
2. **Save envelope.** Wrap the existing save in a versioned envelope with a migration list and a checksum ([save-and-settings.md](references/save-and-settings.md)). Write a test that loads every older version.
3. **Remote settings.** Put tunable numbers (rewards, timers, difficulty) in one defaults asset behind `IRemoteSettings`. Apply fetched values only at safe points.
4. **FTUE.** List the core-loop verbs, give each one step taught by play, and add a funnel event per step ([ftue-rewards-timers.md](references/ftue-rewards-timers.md)).
5. **Rewards and timers.** Use [DailyRewardCalendar.cs](scripts/DailyRewardCalendar.cs) and the timer rules. Test clock changes in edit-mode tests with a fake clock.
6. **Notifications** only with a clear player benefit, after the player has seen why, and with an in-game off switch.

## Final step

1. Zero Console errors (through a Unity MCP server or the Unity CLI if connected, otherwise ask the user).
2. Edit-mode tests pass for: loading each old save version, a corrupt save falling back to the backup, the clock moving back, a missed day, and a time-zone change.
3. With the network off, a fresh install starts, finishes onboarding and claims a reward.

## Final report

```
Save: envelope v3 (migrations 1→2→3, SHA-256 checksum, backup), ISaveStore: LocalFileStore
Remote settings: 18 tunables in MetaDefaults.asset, applied at level end; offline: defaults
FTUE: 4 steps (tap, merge, upgrade, claim), funnel events ftue_step_1..4, skip for returning players
Daily rewards: 7-day calendar, UTC days, clock-back guard, streak kept for 1 missed day
Tests: 9 edit-mode tests passing
[!] Purchases and leaderboard rewards need server validation (not built)
```
