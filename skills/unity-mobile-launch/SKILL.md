---
name: unity-mobile-launch
description: "Gets a Unity mobile game ready to ship: cold start time, reportFullyDrawn, deferring startup work, download size (AAB, ASTC, stripping, Play Asset Delivery, Addressables) and sustained performance under heat and battery saver (Adaptive Performance, Android game mode, soak tests). Use when a mobile game starts slowly, is too big, overheats in long sessions or is near store launch. Not for in-game frame spikes (unity-performance-profiling)."
license: MIT
compatibility: Unity 6 (6000.0+) for Android and iOS; 2022.3 compatible except where noted. Works from files alone; uses a Unity MCP server or the Unity CLI for builds when present.
metadata:
  version: "1.0.0"
  unity: "6000.0+"
---

# Mobile launch readiness

## Important

- **Three numbers decide it:** time to first interactive screen, download size, and frame rate after 10 minutes of play. Measure each on the lowest-spec device you support, in a release-like build (IL2CPP, development off), before and after every change.
- **The first scene is tiny.** A Boot scene with a logo or loading bar, no gameplay assets, no service SDK waiting on the network. Everything else loads after the first frame.
- **Sustained, not peak.** A phone that runs 60 fps for two minutes and 35 fps after ten is a 35 fps phone. Plan for heat from the start.
- Report findings before changing project-wide settings (stripping level, architectures, texture compression, Player settings), because they affect every build.

## Full topic map

Read the file for the number you are working on, and name it in your response.

- [Startup](references/startup.md): measuring cold start, `reportFullyDrawn`, the Boot scene, deferring SDKs and loading, shaders, stripping and engine modules, iOS notes.
- [Size](references/size.md): reading the build report, AAB and architectures, texture and audio compression, stripping, Play Asset Delivery, Addressables, iOS app thinning.
- [Sustained performance](references/sustained.md): thermal levels and Adaptive Performance, Android game mode, frame-rate policy, the 10-minute soak test, device matrix.
- [LaunchMetrics.cs](scripts/LaunchMetrics.cs): logs startup timings and calls `reportFullyDrawn` once on Android.
- Frame spikes and CPU/GPU bound diagnosis: `unity-performance-profiling`. Frame rate on menus: `unity-mobile-ui`. Save, onboarding and daily rewards: `unity-casual-meta`.

## Procedure

1. **Baseline.** Build a release-like build. Record cold start (launch to first interactive screen), install and download size from the store console or build output, and the frame rate at 1 and 10 minutes of play with the thermal level. Use [LaunchMetrics.cs](scripts/LaunchMetrics.cs) for the timing log.
2. **Startup.** Apply [startup.md](references/startup.md) in order: Boot scene, deferred SDK initialization, shader warm-up policy, stripping and modules. Rebuild and measure after each.
3. **Size.** Read the build report, then apply [size.md](references/size.md) from the largest item down.
4. **Sustained.** Add the thermal and battery responses from [sustained.md](references/sustained.md), then run the soak test.
5. **Report** before and after numbers for each step.

## Final step

1. Zero Console errors (through a Unity MCP server or the Unity CLI if connected, otherwise ask the user).
2. The release-like build was installed fresh and launched cold at least 3 times; the median is in the report.
3. After stripping changes, a full play-through on device shows no missing types or `MissingMethodException` in the device log.
4. The soak test ran for 10 minutes on the low-end device with the thermal level logged.

## Final report

```
Device: Galaxy A14 (low end), Pixel 7 (mid)
Cold start to interactive: 6.8 s → 3.1 s (Boot scene, ads and analytics deferred, stripping Medium)
Download size (AAB, arm64): 182 MB → 96 MB (ASTC 6x6, audio Vorbis 70, 2 levels to Play Asset Delivery)
Sustained fps at 10 min: 41 → 58 (Adaptive Performance: lower render scale at ThrottlingImminent, 30 fps in battery mode)
[!] Not done: iOS app thinning check (no Mac build machine)
```
