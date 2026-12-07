---
name: unity-project-architecture
description: "Sets up or restructures a Unity project's foundation: folder layout and naming, assembly definitions, bootstrap and additive scenes, ScriptableObject data and event channels, Input System actions, saves to persistentDataPath, Addressables vs Resources, and Git with Smart Merge and LFS. Use when starting or organizing a Unity project, adding saves, scenes or input, or setting up version control. Not for C# code review (unity-clean-code)."
license: MIT
compatibility: Unity 6 (6000.0+); 2022.3 compatible. Works from files alone; uses a Unity MCP server or the Unity CLI to create assets when present.
metadata:
  version: "1.1.0"
  unity: "6000.0+"
---

# Unity project architecture

## Important

- Match what exists. In an existing project, follow its folders, namespaces and patterns. Propose a restructure in the report, and move files only when the user agrees.
- Move or rename assets **inside the Editor** (or through a tool that keeps the `.meta` file with the asset), never with a bare `mv` that drops the `.meta`, or references break.
- Keep the structure as small as the game needs. A jam game needs one assembly and two scenes, not a dependency-injection framework.
- Do only what's asked.

## Full topic map

- [Structure](references/structure.md): folders, naming, assembly definitions, scene flow and bootstrap, ScriptableObject data and channels.
- [Systems](references/systems.md): Input System, save and load, asset loading (Addressables vs Resources), version control.
- [Platforms](references/platforms.md): Unity 6 Build Profiles, platform code behind interfaces, assemblies per platform, per-platform defaults.
- [.gitignore template](assets/unity.gitignore) and [.gitattributes template](assets/unity.gitattributes).
- Code-level rules (lifecycle, references, SOLID) are in the `unity-clean-code` skill.

## Procedure

1. **Read the project:** `ProjectSettings/ProjectVersion.txt`, `Packages/manifest.json` (render pipeline, Input System, Addressables, TextMeshPro), the `Assets/` tree two levels deep, and any `.asmdef` files and scenes in Build Profiles.
2. **New project:** create the folder layout and assemblies from [structure.md](references/structure.md), the Boot scene, the Input actions, the `.gitignore`/`.gitattributes`, and Editor → Version Control settings (Visible Meta Files, Force Text).
3. **Existing project:** compare it with [structure.md](references/structure.md) and [systems.md](references/systems.md), and report the gaps by risk: version control first (missing `.meta` files or a binary serialization mode), then saves, then scene flow, then folders.
4. **Systems on request:** add save/load, scene loading or input with the patterns in [systems.md](references/systems.md).

## Final step

1. Zero Console errors (through a Unity MCP server or the Unity CLI if connected, otherwise ask the user).
2. Every moved asset kept its `.meta` file (`git status` shows renames, not delete plus add), and no reference shows "Missing".
3. The game starts from the Boot scene, and from any gameplay scene opened directly in the Editor.

## Final report

List the folders and assemblies created, the scenes and the load order, the systems added with their files, the version-control files written, and the restructuring suggestions not yet applied.
