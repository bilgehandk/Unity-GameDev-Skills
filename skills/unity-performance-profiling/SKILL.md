---
name: unity-performance-profiling
description: "Finds and fixes Unity performance problems by measurement: frame budgets, on-device Profiler, CPU vs GPU bound diagnosis, Frame Debugger, Memory Profiler, draw calls, SRP Batcher and GPU Resident Drawer, textures, mobile thermal headroom and build size. Use when the game is slow, stutters, spikes, overheats, runs out of memory or has a large build. Not for writing new code (unity-clean-code) or mobile launch prep (unity-mobile-launch)."
license: MIT
compatibility: Unity 6 (6000.0+), URP-first; Built-in notes. Works from files alone; uses a Unity MCP server or the Unity CLI for Profiler data when present.
metadata:
  version: "1.1.0"
  unity: "6000.0+"
---

# Profile and optimize a Unity game

## Important

- **Measure, change one thing, measure again.** Every fix in the report needs a before and after number in milliseconds, not fps.
- Profile a **Development Build on the target device**, the lowest-spec device you support. Editor numbers only point you to where to look.
- **Frame budget** = 1000 / target fps. On mobile, use about 65% of it and leave 35% for thermal headroom: about 21.7 ms at 30 fps and 10.8 ms at 60 fps.
- Find the bound first (CPU main thread, render thread, GPU, or memory), then optimise only that.
- Do only what's asked. Report findings before you change project-wide settings such as quality, the render pipeline asset or import defaults.

## Full topic map

- [Workflow](references/workflow.md): device profiling setup, reading the Timeline, markers, the bottleneck table, Memory Profiler, Project Auditor.
- [Fixes](references/fixes.md): CPU (scripts, physics, UI), rendering (batching, SRP Batcher, GPU Resident Drawer, overdraw, cameras), textures, audio, build size, thermal.
- [Desktop and Steam Deck](references/desktop.md): minimum and recommended specs, frame pacing, PSO and shader stutter, Graphics Jobs, resolution cost, VRAM.
- For script-level fixes, such as allocations and `Update` cost, use the `unity-clean-code` skill. For UI rebuilds, use `unity-mobile-ui`.
- Mobile start-up time, download size and heat over long sessions: `unity-mobile-launch`. Desktop quality presets and render scale: `unity-desktop-settings`.

## Procedure

1. **Target.** Agree the target fps and devices with the user. Write the budget.
2. **Baseline.** Profile a representative 30–60 s on the device, following [workflow.md](references/workflow.md). Record the median and the 95th percentile frame time, GC allocations per frame, batches and SetPass calls, and memory.
3. **Bound.** Use the bottleneck table in [workflow.md](references/workflow.md#finding-the-bound) to decide CPU, GPU or memory.
4. **Hot spots.** List the top 3 costs in the bound area, with their markers and ms.
5. **Fix** the most expensive first, using [fixes.md](references/fixes.md). Make one change per measurement.
6. **Verify** on the same device, scene and duration. Keep a change only if the numbers improve.

## Final step

1. Zero Console errors (through a Unity MCP server or the Unity CLI if connected, otherwise ask the user).
2. Before and after numbers come from the same device, build type and scene.
3. The frame time is within budget, or the remaining gap is listed with the next candidate fix.

## Final report

```
Target: 60 fps on Pixel 6 → budget 16.7 ms, mobile headroom target 10.8 ms
Bound: CPU main thread
| Fix                                  | Before   | After   |
| Pooled bullets (Instantiate/Destroy) | 4.1 ms   | 0.6 ms  |
| HUD timer moved to child Canvas      | 1.9 ms   | 0.3 ms  |
| Median frame                         | 15.8 ms  | 10.2 ms |
GC alloc/frame: 3.2 KB → 0 B. Next: shadow distance (GPU 9.4 ms).
```
