# Save and settings

## Contents

- [Save envelope](#save-envelope)
- [Migrations](#migrations)
- [Checksum and encryption](#checksum-and-encryption)
- [The ISaveStore seam](#the-isavestore-seam)
- [Merging two saves](#merging-two-saves)
- [Remote-tunable settings](#remote-tunable-settings)
- [Sources](#sources)

## Save envelope

Build on the atomic file save from `unity-project-architecture` (write to `.tmp`, replace, keep `.bak`). Wrap the game data in an envelope:

```csharp
[System.Serializable] public sealed class SaveEnvelope
{
    public int version;          // schema version of `data`
    public long savedAtUtcTicks; // DateTime.UtcNow.Ticks
    public string deviceId;      // SystemInfo.deviceUniqueIdentifier, for merge decisions
    public string data;          // JSON of the game's own save class
    public string checksum;      // hex HMAC-SHA256 of data
}
```

- Keep `data` as a JSON string, so the envelope can be read before you know which version of the game class to parse.
- One save class per concern if they change at different rates (progress, settings, inventory), each with its own version.
- Save at safe points: level end, purchase, reward claimed, and `OnApplicationPause(true)`. On mobile the OS can kill a paused app without warning.

## Migrations

- `version` goes up whenever a field is renamed, removed or changes meaning. Adding a field with a safe default doesn't need a bump with `JsonUtility`, but bump anyway if the default is wrong for old players.
- Keep one function per step, `MigrateTo2(JObject or class)`, `MigrateTo3(...)`, and run them in order from the stored version. Never edit an old step after release.
- A save from a **newer** version (the player downgraded, or synced from a newer device) is not loaded or overwritten: keep it and tell the player to update.
- Keep a sample save of every released version in the test folder, and load each in an edit-mode test.

## Checksum and encryption

- An HMAC-SHA256 of `data` with a key compiled into the game detects casual edits and corruption. On mismatch, load the `.bak`; if that fails too, start fresh only after asking (or flag the save, depending on the game).
- AES encryption of `data` (`System.Security.Cryptography.Aes`, random IV stored with the data) hides values from casual viewing. The key ships in the app, so it is obfuscation, not security.
- Real protection for anything with money or ranking value is a server that owns the value. Say this in the report when such values exist.

## The ISaveStore seam

```csharp
public interface ISaveStore
{
    bool TryLoad(string slot, out SaveEnvelope envelope);
    void Save(string slot, SaveEnvelope envelope);
}
```

- `LocalFileStore` is the default and always runs. A cloud store (platform saves or a backend) is a second implementation that syncs in the background. Gameplay only talks to a `SaveService` that uses the interface.
- Cloud sync never blocks start-up: load the local save first, then sync and merge.

## Merging two saves

When local and cloud differ:

1. Same `deviceId` and newer `savedAtUtcTicks` wins.
2. Different devices: compare a **progress score** you define (level reached, total stars, purchases), not only the time stamp. Device clocks are unreliable.
3. Close or conflicting: show both summaries ("Level 42, 3 days ago" vs "Level 40, today") and let the player choose. Never silently drop purchased items: merge them as a union.

## Remote-tunable settings

```csharp
public interface IRemoteSettings
{
    T Get<T>(string key, T fallback);
    event System.Action Updated;   // raised after a fetch; apply at the next safe point
}
```

- Every tunable value has a default in one ScriptableObject (`MetaDefaults`). The game runs on defaults with no network.
- Cache the last fetched values to a file and use them on the next start, before any fetch finishes.
- Apply new values at safe points (menu, level start), never in the middle of a level.
- Tune numbers (rewards, timers, prices, difficulty), not structure. Values that change save layout or remove content need an app update.
- A remote config service, if the project uses one, is one implementation of `IRemoteSettings`.

## Sources

- Unity: [Application.persistentDataPath](https://docs.unity.com/en-us/engine/current/script-reference/unityengine/application/persistentdatapath.md), [JsonUtility](https://docs.unity3d.com/ScriptReference/JsonUtility.html), [OnApplicationPause](https://docs.unity3d.com/ScriptReference/MonoBehaviour.OnApplicationPause.html), [SystemInfo.deviceUniqueIdentifier](https://docs.unity3d.com/ScriptReference/SystemInfo-deviceUniqueIdentifier.html), [Remote Config](https://docs.unity3d.com/Packages/com.unity.remote-config@4.2/manual/index.html)
- .NET: [HMACSHA256](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.hmacsha256), [Aes](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.aes)
- The envelope layout, merge order and safe-point rule are common practice.
