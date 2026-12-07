# Fixes by bound

## Contents

- [CPU: scripts, physics, animation, UI](#cpu-scripts-physics-animation-ui)
- [CPU: rendering submission](#cpu-rendering-submission)
- [GPU](#gpu)
- [Textures and memory](#textures-and-memory)
- [Thermal and battery](#thermal-and-battery)
- [Build size](#build-size)
- [Sources](#sources)

## CPU: scripts, physics, animation, UI

- Scripts: apply `unity-clean-code` (allocations, `Update` cost, pooling, cached lookups). Time-slice heavy AI or pathfinding across frames. Move large math loops to Jobs and Burst.
- Physics: trim the Layer Collision Matrix, use simple colliders, add kinematic Rigidbodies to colliders that move, use the `NonAlloc` queries with layer masks, and set Fixed Timestep to match the target (for example 0.0333 at 30 fps) with a lower Maximum Allowed Timestep.
- Animation: set Animator Culling Mode to `CullUpdateTransforms` or `CullCompletely` for characters that go off screen. Use tweens instead of Animators for simple motion.
- UI: apply `unity-mobile-ui` (split canvases, raycast targets, layout).

## CPU: rendering submission

- URP: keep the **SRP Batcher** on, and use SRP Batcher-compatible shaders (all URP Lit and Unlit shaders are).
- **GPU Resident Drawer** (Unity 6, URP): needs the Forward+ path and compute-capable graphics APIs (not GLES). Set BatchRendererGroup Variants to Keep All, keep the SRP Batcher on, and set GPU Resident Drawer to Instanced Drawing. Verify in the Frame Debugger ("Hybrid Batch Group"). It helps scenes with many objects that share a mesh, and adds a little GPU cost, so measure it when you're GPU-bound.
- Use GPU instancing for many identical objects that aren't covered above, a Sprite Atlas for 2D, and static batching for static level geometry (it costs memory).
- Each extra camera can cost up to about 1 ms of CPU on low-end devices. Merge cameras, or use camera stacking sparingly.
- Use `renderer.sharedMaterial` or a `MaterialPropertyBlock`, never `.material` per object, because `.material` breaks batching and leaks material instances.

## GPU

- Resolution: lower the render scale in the URP asset (0.7–0.85) on high-DPI phones, which is often the biggest single gain.
- Overdraw: reduce stacked transparent particles and full-screen UI images. Check with the Scene view Overdraw mode.
- Shaders: use Simple Lit or Unlit on mobile where you can. Cut real-time lights and shadows, and shorten the shadow distance and cascade count.
- Post-processing: bloom and depth of field are expensive on mobile. Use the cheapest settings or turn them off per quality tier.

## Textures and memory

- Compression: **ASTC** on iOS and Android, ETC2 only for very old Android. Choose the block size per texture (4×4 for UI, 6×6 to 8×8 for environment).
- Use the lowest Max Size that looks right on the target screen. Turn Read/Write off unless scripts need the pixels. Turn mipmaps off for UI and 2D sprites, and on for 3D textures.
- Audio: long music as Streaming (Vorbis), short SFX as Decompress On Load (ADPCM), and Force To Mono for 3D sounds.
- Use Addressables for large or optional content. Release handles you no longer need.

## Thermal and battery

Sustained performance matters more than peak performance. Target the 65% headroom budget, cap `Application.targetFrameRate`, and lower quality when the device warms up. The Adaptive Performance package (Android 12+ via ADPF) reports thermal warning levels (`ThermalMetrics.WarningLevel`). Its API details are unverified, so check them against the package docs. The full thermal and battery workflow, with Android game mode and a soak test, is in `unity-mobile-launch`.

## Build size

Read the Editor log's build report, or a build-report tool, for the largest assets. Then compress textures and audio, remove unused assets and Resources-folder content, set Managed Stripping Level to Medium or High (protect reflection targets with `link.xml` or `[Preserve]`), and split optional content into Addressables. For mobile download size (AAB, ASTC, Play Asset Delivery), see `unity-mobile-launch`.

## Sources

- [Mobile graphics and assets tips](https://unity.com/blog/games/optimize-your-mobile-game-performance-expert-tips-on-graphics-and-assets)
- [GPU Resident Drawer](https://docs.unity.com/en-us/engine/6000.3/manual/analysis/graphics-performance-profiling/in-urp/reduce-draw-calls-urp/reduce-rendering-work-on-cpu/gpu-resident-drawer.md)
- [Physics optimization](https://unity.com/vn/blog/games/optimize-your-mobile-game-performance-get-expert-tips-on-physics-ui-and-audio-settings)
- [Performance optimization e-book (Unity 6)](https://unity.com/resources/mobile-xr-web-game-performance-optimization-unity-6)
- Render scale and the ASTC block sizes are common practice. Measure them per project.
