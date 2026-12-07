# Profiling workflow

## Contents

- [Device setup](#device-setup)
- [Finding the bound](#finding-the-bound)
- [Markers and allocations](#markers-and-allocations)
- [Memory](#memory)
- [Other tools](#other-tools)
- [Sources](#sources)

## Device setup

1. File → Build Profiles → select the platform → **Development Build** on. Turn on **Autoconnect Profiler** to connect at launch. Use Deep Profiling Support only when you need to drill down.
2. Build And Run to the device. Open Window → Analysis → Profiler, and pick the device in Target Selection (or `<Enter IP>`). On Web, only Autoconnect works.
3. Turn on Player Settings → Run In Background on desktop so capture continues when the window loses focus.
4. Capture 30–60 s of real gameplay, including the worst moments (fights, spawning, scene loads). Save the capture (`.data`) for later comparison.
5. Deep Profiling instruments every method and distorts the relative costs. Use it for one short capture to find a call path, then go back to normal capture.

## Finding the bound

Open the CPU module in Timeline view and select a slow frame:

| What you see | Meaning | Next step |
|---|---|---|
| Main thread busy all frame with scripts, physics, animation or UI | **CPU-bound (main)** | Hierarchy view, sort by Self ms |
| `Gfx.WaitForPresentOnGfxThread` on the main thread | Render thread or GPU is slower | Check the render thread |
| `Gfx.PresentFrame` or `<API>.WaitForLastPresent` on the render thread | **GPU-bound** | Frame Debugger, resolution, shaders, overdraw |
| `WaitForJobGroupID` | Waiting for worker threads | Jobs and Burst |
| `WaitForTargetFPS` | Within budget, idling for vsync | Done for this frame |
| `GC.Collect` spikes | Allocation pressure | Find GC.Alloc sources |

If GPU timing isn't available, `FrameTimingManager` reports CPU and GPU frame times in builds.

## Markers and allocations

- Wrap suspect code in a `ProfilerMarker` (`static readonly ProfilerMarker s = new("Enemy.Tick"); using (s.Auto()) {...}`). It costs nothing in release builds.
- In the Hierarchy view, sort by GC Alloc and turn on call stacks for GC.Alloc. The time shown for GC.Alloc understates its real cost, because the collection comes later.

## Memory

- Memory Profiler package: take a snapshot after loading, and another after playing and returning to the menu. Compare them to find leaks (textures, meshes, managed objects that should be gone).
- Common causes: textures with Read/Write on (double memory), uncompressed audio, assets kept alive by static references or events, and Addressables that are loaded and never released.

## Other tools

- **Frame Debugger** (Window → Analysis): steps through draw calls, and shows why batches break and what each pass renders. It gives no GPU timing.
- **Rendering module**: batches, SetPass calls, triangles.
- **Project Auditor** (Unity 6.1+ as a package, built into later versions): static analysis for hot-path allocations, import settings and build size.
- **Profile Analyzer** package: compares two captures over many frames.
- Platform GPU tools: Xcode Instruments and Metal frame capture, Android GPU Inspector, RenderDoc.

## Sources

- [Best practices for profiling game performance](https://unity.com/how-to/best-practices-for-profiling-game-performance): budgets, the 65% mobile headroom, the bottleneck markers
- [Profiling on a target device](https://docs.unity.com/en-us/engine/6000.0/manual/analysis/profiler/profiling-applications/profiling-target-device.md)
- [ProfilerMarker](https://docs.unity.com/en-us/engine/6000.0/script-reference/unity/profiling/profilermarker.md)
- [Unity 6.1 mobile tools](https://unity.com/blog/mobile-recap-new-tools-for-performance-in-unity-6-1): Project Auditor. Its built-in status in later versions is unverified.
