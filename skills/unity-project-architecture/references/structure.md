# Structure

## Contents

- [Folders](#folders)
- [Naming](#naming)
- [Assembly definitions](#assembly-definitions)
- [Scene flow](#scene-flow)
- [Data and channels](#data-and-channels)
- [Sources](#sources)

## Folders

Unity mandates no layout. Pick one, write it down, and keep your own content apart from third-party content:

```
Assets/
├─ _Game/                    # everything you own (the underscore sorts it first)
│  ├─ Art/ (Sprites, Models, Materials, Animations, VFX)
│  ├─ Audio/ (Music, SFX)
│  ├─ Data/                  # ScriptableObject assets: config, balance, channels
│  ├─ Prefabs/
│  ├─ Scenes/ (Boot, Menu, Game, …)
│  ├─ Scripts/
│  │  ├─ Runtime/            # Game.Runtime.asmdef
│  │  ├─ Editor/             # Game.Editor.asmdef (Editor platform only)
│  │  └─ Tests/              # Game.Tests.asmdef
│  ├─ Settings/              # URP assets, Input actions, Volume profiles
│  └─ UI/
├─ Plugins/ and ThirdParty/  # Asset Store and vendor packages, never edited
└─ Sandbox/                  # personal experiments, excluded from builds
```

Large games can group by feature instead (`_Game/Features/Inventory/{Scripts,Prefabs,UI}`), which works well with one assembly per feature.

## Naming

- No spaces. Use PascalCase for folders and assets (`EnemyGoblin.prefab`, `SFX_Coin_01.wav`).
- Namespaces mirror folders: `Game.Combat`, `Game.UI`.
- Use one class per file, named after the class. A MonoBehaviour's file name must match its class.
- Override `Assets/ScriptTemplates` to give new scripts the house namespace and layout.
- Use Presets (Project Settings → Preset Manager) for default import settings per folder type.

## Assembly definitions

- Start with `Game.Runtime`, `Game.Editor` (Editor platform only) and `Game.Tests`. Split further only when compile times hurt or a feature must stay isolated.
- References can't be cyclic. Point shared code at an interfaces or core assembly that depends on nothing.
- Turn off Auto Referenced on your assemblies, so the predefined `Assembly-CSharp` doesn't recompile with them.
- Third-party code without an asmdef goes in `Plugins/`, which compiles into `Assembly-CSharp-firstpass`.

## Scene flow

- **Boot scene** (build index 0): creates services that persist (save, audio, scene loader, settings) once, then loads the menu. Keep it nearly empty.
- Load with `SceneManager.LoadSceneAsync(name, LoadSceneMode.Additive)`. Split large levels into additive scenes (Level_Geometry, Level_Lighting, Level_Gameplay) so people can work in parallel and merges conflict less.
- Make gameplay scenes playable when opened directly in the Editor: a `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]` bootstrap that loads the services if they're missing.
- Use nested prefabs and prefab variants for reuse. Keep scene files thin.

## Data and channels

- **Config ScriptableObjects** hold tuning and balance data (`EnemyStats`, `WeaponData`). Prefabs reference one asset.
- **Event channels** are ScriptableObjects holding an `event Action<T>`. Senders and listeners reference the asset, not each other, so scenes stay decoupled.
- **Runtime sets** are ScriptableObject lists that objects join in `OnEnable` and leave in `OnDisable`. They replace `FindObjectsByType`.
- In the Editor, changes to a ScriptableObject in Play mode persist. Keep runtime state in `[NonSerialized]` fields, or copy the data at start.

## Sources

- [Organizing your Unity project](https://unity.com/how-to/organizing-your-project)
- [Assembly definitions](https://docs.unity.com/en-us/engine/6000.0/manual/programming-environment/script-compilation/assembly-definition-files.md)
- [ScriptableObjects architecture e-book (Unity 6)](https://unity.com/resources/create-modular-game-architecture-scriptableobjects-unity-6)
- The Boot-scene pattern and the `_Game` folder are common community practice.
