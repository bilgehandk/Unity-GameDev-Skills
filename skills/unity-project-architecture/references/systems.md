# Systems

## Contents

- [Input System](#input-system)
- [Save and load](#save-and-load)
- [Asset loading](#asset-loading)
- [Version control](#version-control)
- [Sources](#sources)

## Input System

- Use project-wide actions (Project Settings → Input System Package). The default asset is `InputSystem_Actions`, with Player and UI maps, and its actions are enabled automatically.
- In code, cache the actions once and read them every frame:

```csharp
InputAction move, jump;
void Awake() { move = InputSystem.actions.FindAction("Move"); jump = InputSystem.actions.FindAction("Jump"); }
void Update() { Vector2 m = move.ReadValue<Vector2>(); if (jump.WasPressedThisFrame()) QueueJump(); }
```

- Use `PlayerInput` for local multiplayer (device assignment, split screen) or when designers wire callbacks. Actions declared inside a MonoBehaviour must be enabled and disabled by hand.
- Use `InputSystemUIInputModule` on the EventSystem, and remove `StandaloneInputModule`.

## Save and load

```csharp
public static class SaveSystem
{
    static string PathFor(string slot) => System.IO.Path.Combine(Application.persistentDataPath, slot + ".json");

    public static void Save<T>(string slot, T data)
    {
        string path = PathFor(slot), tmp = path + ".tmp";
        System.IO.File.WriteAllText(tmp, JsonUtility.ToJson(data));
        if (System.IO.File.Exists(path)) System.IO.File.Replace(tmp, path, path + ".bak");
        else System.IO.File.Move(tmp, path);
    }

    public static bool TryLoad<T>(string slot, out T data)
    {
        foreach (var p in new[] { PathFor(slot), PathFor(slot) + ".bak" })
        {
            try { if (System.IO.File.Exists(p)) { data = JsonUtility.FromJson<T>(System.IO.File.ReadAllText(p)); return data != null; } }
            catch (System.Exception e) { Debug.LogWarning($"Save '{p}' unreadable: {e.Message}"); }
        }
        data = default; return false;
    }
}
```

- `persistentDataPath` survives app updates. It depends on the bundle ID, so changing the ID loses saves. On Web, data lives in IndexedDB, keyed by the page's URL directory.
- Writing to `.tmp` and then replacing the file (with a `.bak`) protects against a crash in mid-write. This is a common pattern, not a Unity API.
- `JsonUtility` only serializes fields, following the Inspector's rules: no `Dictionary`, and no top-level array or primitive (wrap them in a `[Serializable]` class). For dictionaries or polymorphism, add `com.unity.nuget.newtonsoft-json` 3.2.x.
- Add a `version` int to save data, and migrate old versions on load.
- Save at safe points (level end, pause, `OnApplicationPause(true)` on mobile), not every frame.

## Asset loading

| Need | Use |
|---|---|
| Small game, fixed content | Direct references in scenes and prefabs |
| Prototype only | `Resources.Load`. Everything in Resources ships, is indexed at startup, and can't be unloaded per asset |
| Large, optional or remotely updated content | Addressables, with labels instead of `LoadAll`. Release every handle |

An asset referenced from a scene and also placed in Resources is duplicated in the build.

## Version control

- Editor → Project Settings → Version Control: **Visible Meta Files**. Editor settings: Asset Serialization **Force Text** (the default for new projects).
- Commit every `.meta` file. Ignore `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/` and build output: use [assets/unity.gitignore](../assets/unity.gitignore).
- Track large binaries (PSD, FBX, WAV, textures) with Git LFS: use [assets/unity.gitattributes](../assets/unity.gitattributes).
- Smart Merge for scenes and prefabs (`git config`):

```
[merge]
    tool = unityyamlmerge
[mergetool "unityyamlmerge"]
    trustExitCode = false
    cmd = '<Editor>/Data/Tools/UnityYAMLMerge' merge -p "$BASE" "$REMOTE" "$LOCAL" "$MERGED"
```

On macOS the tool is at `/Applications/Unity/Hub/Editor/<version>/Unity.app/Contents/Tools/UnityYAMLMerge`.

## Sources

- [Input System workflows](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.18/manual/Workflows.html)
- [Application.persistentDataPath](https://docs.unity.com/en-us/engine/current/script-reference/unityengine/application/persistentdatapath.md), [Newtonsoft Json package](https://docs.unity3d.com/Packages/com.unity.nuget.newtonsoft-json@3.2/manual/index.html)
- [Managing assets at runtime](https://docs.unity.com/en-us/engine/current/manual/assets-and-media/assets-managing-runtime/introduction.md)
- [Smart merge](https://docs.unity.com/en-us/engine/6000.0/manual/get-started/project-configuration/version-control/smart-merge.md), [Version control settings](https://docs.unity.com/en-us/engine/6000.0/manual/unity-editor/editor-settings-reference/comp-manager-group/class-version-control-settings.md)
- The atomic save pattern and the LFS patterns are common practice.
