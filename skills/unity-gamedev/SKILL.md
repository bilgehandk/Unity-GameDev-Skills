---
name: unity-gamedev
description: "Entry point for Unity game development: picks which Unity skill to load for a game idea, a new feature, UI, performance or code-quality task. Use when the user asks to make or plan a Unity game or feature and no more specific Unity skill clearly applies. Not for a task one Unity skill already covers."
license: MIT
compatibility: Unity 6 (6000.0+). Any agent that reads Agent Skills (SKILL.md).
metadata:
  version: "1.0.0"
---

# Unity game development router

Load the **one or two** skills the task needs, never all of them. Each skill loads its own `references/` only when a step needs them.

| Task | Skill |
|---|---|
| A game idea, scope, core loop, GDD, balancing, playtest plan | `game-design-doc` |
| Folders, assemblies, scenes, save system, input, version control | `unity-project-architecture` |
| Writing or reviewing C#: leaks, `GetComponent`, `Update`, GC, SOLID | `unity-clean-code` |
| Building a screen from a mockup or screenshot, Canvas Scaler, anchors, 9-slice | `unity-ui-from-reference` |
| Notch, Dynamic Island, cutouts, home indicator, UI hidden under the edge | `unity-safe-area` |
| Phone and tablet UI: touch targets, aspect ratios, keyboard, back button, scroll lists | `unity-mobile-ui` |
| Hit stop, screen shake, tweens, feedback, "it feels flat" | `unity-game-feel` |
| Low FPS, spikes, memory, draw calls, thermal, build size | `unity-performance-profiling` |
| Pixel-art camera, blurry or jittering sprites | `unity-pixel-art` |

## Order for a new game

1. `game-design-doc`: one page, with the core loop and scope agreed with the user.
2. `unity-project-architecture`: the skeleton, before content.
3. Build features with `unity-clean-code` rules in force.
4. UI: `unity-ui-from-reference`, then `unity-safe-area` and `unity-mobile-ui` for mobile.
5. `unity-game-feel`, then `unity-performance-profiling` on the target device.

## Working rules for every Unity skill

- Read `ProjectSettings/ProjectVersion.txt` first. Use the APIs of that version, and say so when you assume one.
- Match what the project already uses (render pipeline, input system, UI framework, tween library) before you add a package.
- When a Unity MCP server or the Unity CLI is connected, use it to read the Console, take screenshots and inspect scenes. Otherwise edit files and ask the user to check in the Editor.
- Never hand-edit `.unity`, `.prefab` or `.meta` YAML when the Editor or a tool can make the change. If you must, keep `fileID` and `guid` values intact.
