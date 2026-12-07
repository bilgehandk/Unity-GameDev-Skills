---
name: unity-desktop-settings
description: "Builds the graphics and display settings a Unity PC, Mac, Linux or Steam Deck game needs: window mode, resolution and refresh rate, vsync and frame cap, quality presets, render scale and upscaling (STP, FSR, DLSS), multi-monitor, ultrawide, apply and revert, and saved settings. Use when adding an options menu, display or graphics settings to a desktop game, or fixing resolution and fullscreen bugs. Not for key bindings (unity-input-rebinding)."
license: MIT
compatibility: Unity 6 (6000.0+) on Windows, macOS and Linux, URP-first with HDRP notes; 2022.3 notes where an API changed. Works from files alone.
metadata:
  version: "1.0.0"
  unity: "6000.0+"
---

# Desktop display and graphics settings

## Important

- **Apply, then confirm.** A display change (mode, resolution, refresh rate, monitor) applies at once and reverts after 15 s unless the player confirms. A black screen must never be permanent.
- **Presets plus custom.** Quality presets set every option at once. Changing one option after that shows the preset as "Custom". Don't overwrite the player's custom values when they open the menu.
- Settings are saved to a versioned file in `persistentDataPath` and applied at boot, before the first scene shows. Don't keep display values in `PlayerPrefs`: on Windows, Unity stores its own window size there too.
- Never change a render pipeline asset in place at runtime in the Editor: it edits the asset on disk. Use one asset per quality level, or work on an instance.
- Do only what's asked. Match the project's UI framework and its existing settings code.

## Full topic map

Read the file for the step you are on, and name it in your response.

- [Display](references/display.md): window modes by platform, resolution and refresh lists, vsync and frame cap, multi-monitor, ultrawide and 16:10, focus and cursor, Steam Deck.
- [Quality and scaling](references/quality-and-scaling.md): quality levels, which options to expose, render scale and upscalers per pipeline, Graphics Jobs, defaults by hardware.
- [DisplaySettingsService.cs](scripts/DisplaySettingsService.cs): settings model, load and save, apply with a revert countdown.
- Key bindings: `unity-input-rebinding`. Text size, subtitles and motion options: `unity-game-accessibility`. Measuring the effect of a setting: `unity-performance-profiling`.

## Rules

| id | Rule |
|---|---|
| `window-modes` | Offer Fullscreen Window, Windowed, and Exclusive Fullscreen on Windows only |
| `resolution-list` | List unique width×height pairs from `Screen.resolutions`, largest first, with the native one marked |
| `refresh-rate` | Refresh rate is its own option, filtered to the chosen resolution, using `RefreshRate` ratios |
| `apply-revert` | Display changes revert after 15 s without confirmation |
| `vsync-cap` | Vsync on/off plus a frame cap (30, 60, 120, 144, unlimited). The cap applies only with vsync off |
| `presets-custom` | Presets set every option; editing one switches the preset label to Custom |
| `render-scale` | Render scale and an upscaler the pipeline really ships, chosen per pipeline and version |
| `background` | Decide `runInBackground` and what happens on focus loss: pause, mute, or keep running |
| `persist` | Load and apply settings at boot from a versioned file |
| `defaults` | First launch: native resolution, Fullscreen Window, vsync on, preset from the hardware tier |

## Procedure

1. **Read the project:** `ProjectSettings/ProjectVersion.txt`, the render pipeline and its assets per quality level (`ProjectSettings/QualitySettings.asset`), Player settings for each desktop target (fullscreen mode, resizable window, run in background), and any existing options menu.
2. **Model and service.** Copy [DisplaySettingsService.cs](scripts/DisplaySettingsService.cs) or extend the project's settings code with its fields. Load and apply in the Boot scene.
3. **Display page:** mode, resolution, refresh rate, vsync, frame cap, monitor. Follow [display.md](references/display.md).
4. **Graphics page:** preset plus the options from [quality-and-scaling.md](references/quality-and-scaling.md) that the project's pipeline supports.
5. **Defaults:** choose the first-launch preset from the hardware tier rules in [quality-and-scaling.md](references/quality-and-scaling.md#defaults).
6. **Test** the matrix in [display.md](references/display.md#test-matrix).

## Final step

1. Zero Console errors (through a Unity MCP server or the Unity CLI if connected, otherwise ask the user).
2. A development build on each desktop target shows: every mode switch works, an unconfirmed change reverts after 15 s, and settings survive a restart.
3. Each preset was measured once in the heaviest scene, and the frame times are in the report.

## Final report

```
Display: Fullscreen Window / Windowed / Exclusive (Windows), 14 resolutions, refresh per resolution, vsync + cap, monitor select
Graphics: Low/Medium/High/Ultra + Custom; render scale 50–100% with STP (URP 17, DX12/Vulkan/Metal)
Saved to settings.json (v1), applied in Boot
[✓] Windows 11 2560×1440 165 Hz, macOS 3024×1964, Steam Deck 1280×800
Preset frame times (Forest scene, RTX 3060): Low 4.1 ms, Medium 6.0 ms, High 8.7 ms, Ultra 13.2 ms
```
