# Quality and scaling

## Contents

- [Quality levels](#quality-levels)
- [Options to expose](#options-to-expose)
- [Render scale and upscalers](#render-scale-and-upscalers)
- [CPU settings](#cpu-settings)
- [Defaults](#defaults)
- [Sources](#sources)

## Quality levels

- Keep 3–5 levels (Low, Medium, High, Ultra) in Project Settings → Quality, each with its own render pipeline asset in URP or HDRP. Switch with `QualitySettings.SetQualityLevel(index, applyExpensiveChanges: true)`.
- A level sets defaults. Individual options in the menu are applied **after** the level, so switching the preset first and then re-applying the player's custom values is the order on load.
- Changing a value on `GraphicsSettings.currentRenderPipeline` or a `QualitySettings.renderPipeline` asset at runtime changes that asset. In a player build that's only in memory, but in the Editor it is saved to disk. For per-option tweaks, prefer properties that live on `QualitySettings` or on the camera, or test only in builds.

## Options to expose

| Option | Where it lives (URP) | Cost it saves |
|---|---|---|
| Texture quality | `QualitySettings.globalTextureMipmapLimit` (0 full, 1 half…) | VRAM |
| Shadow quality and distance | URP asset: shadow resolution, `shadowDistance`, cascades | GPU |
| Anti-aliasing | URP asset MSAA, or camera post AA (FXAA, SMAA, TAA) | GPU |
| Render scale and upscaler | URP asset `renderScale`, upscaling filter | GPU |
| Post-processing extras | Volume overrides: bloom, motion blur, DOF | GPU |
| Effects density | Your own: particle counts, decal limits, foliage density | CPU and GPU |
| LOD bias | `QualitySettings.lodBias` | CPU and GPU |

Show the value and, where it helps, what it costs ("High: about 1 ms on mid-range GPUs") only after measuring it with `unity-performance-profiling`.

In 2022.3, `globalTextureMipmapLimit` is new; older code uses `QualitySettings.masterTextureLimit`, which is obsolete.

## Render scale and upscalers

**URP (Unity 6):** Render Scale below 1.0 renders the 3D scene at a lower resolution and upscales it with the Upscaling Filter on the URP asset:

| Filter | Notes |
|---|---|
| Automatic | Nearest-neighbour when the scale allows integer scaling, otherwise bilinear |
| Bilinear, Nearest-Neighbour | Cheapest. Nearest-neighbour doesn't work with post-processing on |
| FidelityFX Super Resolution 1.0 | Spatial, needs Shader Model 4.5; has a sharpness override |
| Spatial-Temporal Post-processing (STP) | Spatial and temporal, best quality in URP. Needs compute shaders (no OpenGL ES), turns TAA on, works with Render Scale but not with Dynamic Resolution |

UI on a Screen Space Overlay canvas is not scaled: it stays sharp.

**HDRP:** upscalers (DLSS, FSR 2 and others, depending on the version) run through Dynamic Resolution on the camera and the HDRP asset. Check which ones the project's Unity and HDRP version list in the Manual before you offer them, and say which version you checked.

**Steam Deck:** there is no DLSS; offer FSR or STP. **macOS:** STP works on Metal; DLSS is not available.

Expose render scale as a slider (50–100%) or as quality names (Performance 50%, Balanced 67%, Quality 77%, Native 100%), and the filter as a dropdown limited to what the platform supports.

## CPU settings

- **Graphics Jobs** (Player Settings, per platform) moves render work to worker threads and cuts main-thread `Camera.Render` time. Measure before and after: it doesn't help every project.
- Physics and AI budgets are game-specific: expose them only as part of "Effects density" if they show in the Profiler.

## Defaults

On first launch, pick a preset from `SystemInfo` and say it's a starting point:

- `SystemInfo.graphicsMemorySize` (MB) and `SystemInfo.processorCount` give a rough tier. For example: under 4 GB VRAM → Low or Medium, 4–8 GB → High, over 8 GB → Ultra. Calibrate the thresholds on real hardware: these numbers are placeholders (unverified).
- Steam Deck (`SystemInfo.deviceModel` or a 1280×800 native screen with a gamepad) → the preset you tested for it.
- Native resolution, Fullscreen Window, vsync on.

## Sources

- Unity Manual: [Quality settings](https://docs.unity3d.com/Manual/class-QualitySettings.html), [URP asset](https://docs.unity3d.com/6/Documentation/Manual/urp/universalrp-asset.html), [Introduction to changing resolution scale](https://docs.unity3d.com/Manual/resolution-scale-introduction.html), [Enable STP](https://docs.unity3d.com/6000.1/Documentation/Manual/urp/stp/stp-enable.html), [Windows Player settings: Graphics Jobs](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/windows/playersettings.md)
- Unity Script Reference: [QualitySettings.SetQualityLevel](https://docs.unity3d.com/ScriptReference/QualitySettings.SetQualityLevel.html), [QualitySettings.globalTextureMipmapLimit](https://docs.unity3d.com/ScriptReference/QualitySettings-globalTextureMipmapLimit.html), [SystemInfo](https://docs.unity3d.com/ScriptReference/SystemInfo.html)
- The tier thresholds and render-scale names are common practice, not Unity defaults.
