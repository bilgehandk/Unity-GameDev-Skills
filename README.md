<div align="center">

# Unity GameDev Skills

**Agent Skills for Unity game development: Claude Code, Cursor, Codex, Gemini CLI, GitHub Copilot, Windsurf and 70+ AI coding agents.**

Clean C# and performance · uGUI built from a mockup · safe area and notch · mobile UI · accessibility · desktop settings · key rebinding · mobile launch · casual meta systems · game design docs · game feel · profiling · project architecture · pixel art

```bash
npx skills add bilgehandk/Unity-GameDev-Skills
```

[![Skills](https://img.shields.io/badge/skills-15-2b6cb0)](#skills)
[![Unity 6](https://img.shields.io/badge/Unity-6%20(6000.0%2B)-black?logo=unity)](https://unity.com/releases/unity-6)
[![Agent Skills](https://img.shields.io/badge/Agent%20Skills-SKILL.md-e0306b)](https://agentskills.io/specification)
[![Validate](https://github.com/bilgehandk/Unity-GameDev-Skills/actions/workflows/validate.yml/badge.svg)](https://github.com/bilgehandk/Unity-GameDev-Skills/actions/workflows/validate.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-green)](LICENSE)

[Website](https://bilgehandk.github.io/Unity-GameDev-Skills/) · [Türkçe](README.tr.md) · [Install](#install) · [Skills](#skills) · [How it saves tokens](#how-it-saves-tokens)

</div>

---

## Why

AI agents write Unity code that compiles but leaks events, calls `GetComponent` in `Update`, allocates every frame, ignores the notch, and stretches a mockup across a 21:9 phone. These skills give the agent the rules a senior Unity engineer applies. Each rule is checked against the official Unity 6 documentation and linked to it, and each skill ends with a check the agent runs before it reports back.

- **Unity-specific, not generic.** `Screen.safeArea` fitters, Canvas Scaler match values, Cinemachine 3 impulse, `Awaitable` cancellation, GPU Resident Drawer, Input System rebinding, Adaptive Performance.
- **Mobile casual and desktop.** Phone launch readiness, casual meta systems and touch UI on one side; display settings, key rebinding and mouse and gamepad UI on the other; accessibility for both.
- **Cheap on context.** About 1,700 tokens are always loaded for all fifteen skills. Bodies load only when a skill fires, and detail files only when a step needs them.
- **Works everywhere.** One `skills/` folder in the open [Agent Skills](https://agentskills.io) format, with no per-agent copies.
- **Runs without the Editor.** Skills work from files alone, and use a Unity MCP server or the Unity CLI when one is connected.

## Install

### Any agent: one command

```bash
npx skills add bilgehandk/Unity-GameDev-Skills            # pick agents interactively
npx skills add bilgehandk/Unity-GameDev-Skills -a cursor   # or name them: claude-code, codex, cursor, gemini-cli, github-copilot, windsurf, cline, roo, kiro-cli, amp, opencode
npx skills add bilgehandk/Unity-GameDev-Skills -g          # install for your user instead of the project
npx skills add bilgehandk/Unity-GameDev-Skills -s unity-safe-area   # only some skills
```

The [skills CLI](https://github.com/vercel-labs/skills) keeps one copy and links it into each agent's folder.

### Claude Code

```
/plugin marketplace add bilgehandk/Unity-GameDev-Skills
/plugin install unity-gamedev@unity-gamedev-skills
```

### Gemini CLI

```bash
gemini extensions install https://github.com/bilgehandk/Unity-GameDev-Skills
```

### Manual

Copy the folders from `skills/` into the folder your agent reads:

| Agent | Project folder | User folder |
|---|---|---|
| Claude Code | `.claude/skills/` | `~/.claude/skills/` |
| Codex, Cursor, Copilot, Gemini CLI, Amp, opencode, Roo, Kiro | `.agents/skills/` | `~/.agents/skills/` |
| Cursor | `.cursor/skills/` | `~/.cursor/skills/` |
| GitHub Copilot | `.github/skills/` | `~/.copilot/skills/` |
| Windsurf / Devin | `.windsurf/skills/` | `~/.config/devin/skills/` |
| Claude.ai | Settings → Capabilities → upload a skill folder as a zip | |

## Skills

| Skill | Use it when you say… |
|---|---|
| [`unity-gamedev`](skills/unity-gamedev/SKILL.md) | "Make me a Unity game", "where do I start". Routes to the one or two skills you need. |
| [`game-design-doc`](skills/game-design-doc/SKILL.md) | "I have a game idea", "write a GDD", "what's the core loop", "scope this" |
| [`unity-project-architecture`](skills/unity-project-architecture/SKILL.md) | "Set up the project", "folder structure", "save system", "boot scene", "Git for Unity" |
| [`unity-clean-code`](skills/unity-clean-code/SKILL.md) | "Write a player controller", "review my scripts", "why is this leaking", "GC spikes" |
| [`unity-ui-from-reference`](skills/unity-ui-from-reference/SKILL.md) | "Build this screen from the mockup", "UI is misaligned or stretched", "Canvas Scaler settings", "UI scale on PC" |
| [`unity-safe-area`](skills/unity-safe-area/SKILL.md) | "UI is under the notch", "Dynamic Island", "home indicator covers buttons" |
| [`unity-mobile-ui`](skills/unity-mobile-ui/SKILL.md) | "Buttons are hard to tap", "UI is laggy", "keyboard covers the input", "Android back button", "uGUI or UI Toolkit" |
| [`unity-game-accessibility`](skills/unity-game-accessibility/SKILL.md) | "Add subtitles", "bigger text", "colour-blind mode", "hold to toggle", "screen reader" |
| [`unity-desktop-settings`](skills/unity-desktop-settings/SKILL.md) | "Graphics settings menu", "resolution and fullscreen", "vsync and frame cap", "FSR / STP", "Steam Deck" |
| [`unity-input-rebinding`](skills/unity-input-rebinding/SKILL.md) | "Let players rebind keys", "controls menu", "gamepad prompts", "menus without a mouse" |
| [`unity-mobile-launch`](skills/unity-mobile-launch/SKILL.md) | "Game starts slowly", "APK is too big", "phone overheats after 10 minutes", "ready for store launch" |
| [`unity-casual-meta`](skills/unity-casual-meta/SKILL.md) | "Daily rewards", "onboarding tutorial", "save versions", "energy timers", "tune values remotely" |
| [`unity-game-feel`](skills/unity-game-feel/SKILL.md) | "It feels flat", "add juice", "hit stop", "screen shake", "coyote time" |
| [`unity-performance-profiling`](skills/unity-performance-profiling/SKILL.md) | "Low FPS", "stutters", "too many draw calls", "shader stutter on PC", "minimum spec" |
| [`unity-pixel-art`](skills/unity-pixel-art/SKILL.md) | "Pixel art is blurry", "sprites jitter", "Pixel Perfect Camera setup" |

Every task skill (all but the `unity-gamedev` router) follows the same shape: **Important** rules → **Full topic map** (which reference to read) → **Procedure** → **Final step** (checks) → **Final report** (format). Review skills report first and change code only when you ask.

## How it saves tokens

```
Always loaded   name + description of each skill          ≈ 1,700 tokens for all 15
On trigger      that skill's SKILL.md body (≤ 8 KB)        ≈ 600–1,900 tokens
On demand       one reference file for the current step   ≈ 350–2,300 tokens
Never read      scripts/ (run or copied, not read)         0 tokens
```

- The router loads one or two skills, never all of them.
- Descriptions end with "Not for … (other-skill)", so the agent picks the right one first time.
- `unity-clean-code` ships `scan.sh`, which prints a per-rule count, so a large project costs a few lines instead of every match.
- CI rejects any `SKILL.md` body over 8 KB or 500 lines, and any description over 450 characters. Every skill has trigger evals in [`evals/`](evals/README.md): prompts that should load it and near misses that should load another skill.

## Examples

> "Here's `menu.png` (1080×1920). Build it in uGUI." → `unity-ui-from-reference` writes an element table, sets the Canvas Scaler to 1080×1920 with match 0, builds anchors from the measurements, compares a screenshot within ±2 px, then hands off to `unity-safe-area`.

> "Review the scripts in Assets/Scripts/Enemy." → `unity-clean-code` runs the scan, confirms each candidate in context, and reports `[bug] EnemyAI.cs:24 event-no-unsubscribe…` with counts per severity.

> "Add a graphics menu to my Steam game." → `unity-desktop-settings` lists unique resolutions with refresh rates per resolution, adds window modes per platform, vsync and a frame cap, presets with Custom, render scale with STP, and a 15 s revert for display changes, then measures each preset.

> "The game takes 7 seconds to start on Android." → `unity-mobile-launch` measures cold start on a low-end phone, moves SDK start-up after the first frame, trims the Boot scene and stripping, and reports the before and after times.

> "The game drops to 40 fps on my Pixel 6." → `unity-performance-profiling` sets the 10.8 ms mobile budget, profiles a development build on the device, finds the bound, and reports before and after numbers for each fix.

## Contributing

Read [AGENTS.md](AGENTS.md). In short: only spec frontmatter, a description under 450 characters with triggers and "Not for", a body under 8 KB, an official source for every rule, an `evals/<skill>.json` file, and `python3 scripts/validate_skills.py` must pass.

## License

[MIT](LICENSE). Unity is a trademark of Unity Technologies. This project is not affiliated with or endorsed by Unity Technologies.
