# Desktop and Steam Deck

## Contents

- [Targets](#targets)
- [Hardware spread](#hardware-spread)
- [Shader and PSO stutter](#shader-and-pso-stutter)
- [CPU](#cpu)
- [GPU and resolution](#gpu-and-resolution)
- [Memory and VRAM](#memory-and-vram)
- [Sources](#sources)

## Targets

- Agree a **minimum** and a **recommended** spec (CPU, GPU, RAM, VRAM) with the user, and profile on hardware close to the minimum. A development workstation is not the target.
- Budgets: 16.7 ms at 60 fps, 8.3 ms at 120, 6.9 ms at 144. Players on high-refresh monitors notice uneven frame pacing more than a lower average: report the 95th and 99th percentile frame times, not only the median.
- Steam Deck: 1280×800, commonly 30, 40 or 60 fps (the system can limit refresh rate and power). Make it a named target if the game will be marketed for it.

## Hardware spread

- Test at least: a laptop integrated GPU, a mid-range discrete GPU, and the minimum spec. Integrated GPUs share memory bandwidth with the CPU and are often the bound.
- Each quality preset from `unity-desktop-settings` gets a frame-time measurement on the hardware it is meant for.

## Shader and PSO stutter

- On DirectX 12, Vulkan and Metal, the first use of a shader variant with a new render state builds a pipeline state object (PSO) and causes a hitch, often the most visible desktop stutter.
- Unity 6 can record the graphics states the game uses into a `GraphicsStateCollection` and warm them up during loading (check the Manual for the project's version). Otherwise, warm a `ShaderVariantCollection` during loading screens.
- Strip unused variants (URP features, Graphics settings → Shader Stripping) so there is less to warm.
- Find hitches in the Profiler as `Shader.CreateGPUProgram` or pipeline creation markers on the first visit to an area.

## CPU

- **Graphics Jobs** (Player Settings): moves render-command work to worker threads. Measure with and without; keep it only if the main and render threads both improve.
- The GPU Resident Drawer and GPU occlusion culling (URP, Forward+) cut CPU cost of many objects. See [fixes.md](fixes.md).
- Background CPU spikes on desktop often come from garbage collection, asset loading on the main thread, and physics with many bodies. Use the same tools as mobile: Timeline view, allocation markers.

## GPU and resolution

- 4K and 1440p screens raise pixel cost 2–4×. Render scale with an upscaler (STP or FSR in URP) is the main lever; see `unity-desktop-settings`.
- Check expensive full-screen passes at native 4K: SSAO, screen-space reflections, volumetrics, post-processing.
- Use the Frame Debugger and a GPU capture tool (RenderDoc, PIX, Nsight, Xcode for Metal) for GPU-bound frames.

## Memory and VRAM

- VRAM over the GPU's capacity causes hitches and texture swapping. Track it with the Memory Profiler and expose texture quality as a setting.
- Aim the minimum spec at the VRAM of the minimum GPU, and leave headroom for the OS and other apps.

## Sources

- Unity: [Windows Player settings (Graphics Jobs)](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/windows/playersettings.md), [GPU Resident Drawer](https://docs.unity.com/en-us/engine/6000.3/manual/analysis/graphics-performance-profiling/in-urp/reduce-draw-calls-urp/reduce-rendering-work-on-cpu/gpu-resident-drawer.md), [Shader variant collections](https://docs.unity3d.com/Manual/shader-variant-collections.html), [Introduction to changing resolution scale](https://docs.unity3d.com/Manual/resolution-scale-introduction.html)
- The percentile reporting, hardware spread and Steam Deck frame-rate targets are common practice.
