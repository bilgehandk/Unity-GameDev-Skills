---
name: unity-mobile-ui
description: "Makes Unity UI work well on phones and tablets: touch target sizes, thumb reach, aspect ratios from 4:3 to 21:9, orientation, keyboard, Android back button, readable text and contrast, frame rate, and uGUI performance (canvas rebuilds, raycast targets, masks, pooled lists). Use when building or reviewing mobile UI, or when UI lags, is hard to tap or breaks on some devices. Not for notches (unity-safe-area) or mockups (unity-ui-from-reference)."
license: MIT
compatibility: Unity 6 (6000.0+) with uGUI; UI Toolkit notes; 2022.3 compatible. Works from files alone.
metadata:
  version: "1.1.0"
  unity: "6000.0+"
---

# Mobile UI for Unity

## Important

- **Canvas units** are pixels at the Canvas Scaler's reference resolution. Every size below is given in them for a 1080-wide portrait reference (or 1080-high landscape). Scale proportionally for other references.
- The notch and home indicator are handled by the `unity-safe-area` skill. Building a screen from a mockup is the `unity-ui-from-reference` skill.
- Check on a real device before calling touch and performance work done. The Editor doesn't show real finger size or GPU cost.
- In a review, report first and change code or prefabs only when the user asks.

## Full topic map

- [Touch and readability](references/touch-and-text.md): target sizes, spacing, thumb reach, text size, contrast, localization.
- [Devices and input](references/devices-and-input.md): aspect ratios, orientation, keyboard, back button, frame rate, DPI.
- [UI performance](references/ui-performance.md): canvas splitting, raycasts, Layout Groups, masks, scroll list pooling, hiding screens, UI Toolkit notes.
- [UI Toolkit at runtime](references/ui-toolkit-runtime.md): choosing uGUI or UI Toolkit for the version, runtime data binding, batching and masks, low-end devices.
- Accessibility options (text scaling, subtitles, colour cues): `unity-game-accessibility`.

## Rules

| id | Rule |
|---|---|
| `touch-target` | Interactive hit areas at least **120 canvas units** (≈ 44 pt iOS, 48 dp Android), with at least 24 units between them |
| `thumb-reach` | Primary actions in the bottom half of the screen, destructive actions away from primary ones |
| `text-size` | Body text at least 40 units (≈ 14–17 pt), and never under 30 |
| `contrast` | 4.5:1 for normal text, 3:1 for large or bold text |
| `aspect-range` | Layout holds from 4:3 to 21:9 in every allowed orientation |
| `keyboard` | Input fields stay visible above the keyboard. Don't rely on `TouchScreenKeyboard.area` on Android |
| `back-button` | Android back closes the top popup, then goes back one screen, then asks before quitting |
| `canvas-split` | UI that changes every frame lives in its own child Canvas |
| `raycast-target` | `raycastTarget` is off on everything that isn't interactive |
| `layout-groups` | No Layout Groups on UI that changes often. Pooled, virtualized scroll lists for long lists |
| `mask` | `RectMask2D` for rectangular clipping, `Mask` only for shaped masks |
| `hide-canvas` | Hide screens with `canvas.enabled = false` |
| `frame-rate` | Set `Application.targetFrameRate` deliberately (30 or 60), and lower it on static full-screen menus |

## Procedure

1. Read the project's Canvas Scaler reference resolution and orientation settings, and convert the unit thresholds if the reference isn't 1080 wide.
2. Write mode: build so every rule above holds, using the reference files for the details.
3. Review mode: for each screen, check every rule. Measure hit areas from the RectTransform sizes, including any invisible padding Image. Report one line per finding: `[rule-id] Screen/Element: value → fix`.
4. Check the aspect matrix and the safe area through the Device Simulator.

## Final step

1. Zero Console errors (through a Unity MCP server or the Unity CLI if connected, otherwise ask the user).
2. Every rule in the table is either met or listed in the report with the reason it was left.
3. When performance work was done, the Profiler's UI markers (`Canvas.SendWillRenderCanvases`, `Canvas.BuildBatch`, `Layout`) were compared before and after, on a device if possible.

## Final report

```
MainMenu, Shop, HUD reviewed (reference 1080x1920)
[touch-target] Shop/CloseButton: 72x72 → enlarge hit area to 120x120 with a transparent Image
[raycast-target] HUD: 23 decorative Images/Texts block raycasts → turn off
[canvas-split] HUD/Timer updates every frame inside the main HUD canvas → move to a child Canvas
Fixed 3 of 3. Profiler: Canvas.BuildBatch 1.9 ms → 0.3 ms (Pixel 6)
```
