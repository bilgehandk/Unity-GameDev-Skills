---
name: unity-pixel-art
description: "Sets up crisp pixel-art rendering in Unity URP: Pixel Perfect Camera (assets PPU, reference resolution, crop frame, grid snapping, upscale render texture), sprite import (point filter, no compression, consistent PPU, pixel pivots), Cinemachine 3 pixel-perfect extension, and fixes for blurry, shimmering or jittering sprites. Use for retro or pixel-art 2D games. Not for HD 2D or UI mockups (unity-ui-from-reference)."
license: MIT
compatibility: Unity 6 (6000.0+) URP 2D; Built-in uses the com.unity.2d.pixel-perfect package. Works from files alone.
metadata:
  version: "1.0.1"
  unity: "6000.0+"
---

# Pixel-art setup

## Important

- **Assets PPU** is the one Pixels Per Unit value every sprite and the camera share (16, 32 or 100 are typical). One art pixel = 1/PPU world units.
- **Art resolution** is the game's virtual screen in art pixels (for example 320×180 or 640×360). It must divide cleanly into the target displays: 320×180 scales ×6 to 1920×1080.
- In URP, use the Pixel Perfect Camera built into URP. The `com.unity.2d.pixel-perfect` package is for the Built-in pipeline only.

## Full topic map

This skill has no reference files: every step is below. Unity docs behind it:

- [2D Pixel Perfect (URP): reference](https://docs.unity.com/en-us/engine/6000.0/manual/unity2d/2d-urp/2d-pixelperfect/ref.md), [prepare sprites](https://docs.unity.com/en-us/engine/6000.0/manual/unity2d/2d-urp/2d-pixelperfect/prep-sprites.md), [configure](https://docs.unity.com/en-us/engine/6000.0/manual/unity2d/2d-urp/2d-pixelperfect/configure.md)
- [Cinemachine Pixel Perfect](https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/CinemachinePixelPerfect.html)
- Frame rate or draw calls: the `unity-performance-profiling` skill. A UI built from a mockup: the `unity-ui-from-reference` skill.

## Procedure

1. **Decide** PPU and the art resolution with the user (or read them from existing sprites). Prefer resolutions that scale by whole numbers to 1080p and 1440p.
2. **Import** every sprite: Filter Mode **Point (no filter)**, Compression **None**, the same Pixels Per Unit = Assets PPU, Mipmaps off. Set pivots in the Sprite Editor with Pivot Unit Mode = Pixels on whole pixels. Use a Preset so new imports match.
3. **Camera:** add Pixel Perfect Camera to the Main Camera (orthographic). Set Assets Pixels Per Unit = PPU, Reference Resolution = the art resolution, and Crop Frame = `Windowbox` (letterbox and pillarbox with whole-number scaling) or `None`.
4. **Grid Snapping:**
   - `Pixel Snapping`: renders on the pixel grid without changing Transforms. Use it for most games.
   - `Upscale Render Texture`: renders at the art resolution and then upscales, which keeps rotated sprites pixelated. It costs fewer valid sizes and can make text blurry, so put UI on a separate canvas.
5. **Movement:** to stop jitter, keep the camera and the sprites moving in whole pixels. Use Pixel Snapping or round the positions of rendered children, and keep physics positions unrounded. Turn Rigidbody 2D interpolation on.
6. **Cinemachine 3:** add the Pixel Perfect extension to every `CinemachineCamera`. Expect non-pixel-perfect frames during blends.
7. **Scene editing:** set the grid size to 1/PPU (0.0625 for PPU 16) and turn on grid snapping.
8. **UI:** UI on a Screen Space Overlay canvas isn't affected by the Pixel Perfect Camera. For pixel fonts, use a TMP font asset made at the font's native size with Point sampling, and use whole-number scale factors.

## Final step

At the reference resolution and at ×2, ×3, ×4 window sizes, sprites look sharp, with no blur, no shimmer when moving slowly, and no half-pixel seams between tiles. The Console has zero errors.

## Final report

PPU, the art resolution, the crop frame, the grid snapping mode, the number of sprites reimported (and the Preset created), the Cinemachine changes, and any sprite whose PPU didn't match.
