# Startup

## Contents

- [What to measure](#what-to-measure)
- [The Boot scene](#the-boot-scene)
- [Deferring work](#deferring-work)
- [Shaders](#shaders)
- [Code and engine size](#code-and-engine-size)
- [iOS](#ios)
- [Sources](#sources)

## What to measure

| Moment | How |
|---|---|
| Time to initial display (TTID) | Android: logcat line `Displayed <package>/...: +Ns` on a cold start (`adb shell am force-stop <package>` first). Android vitals in Play Console for real users |
| Time to full display (TTFD) | Android: the activity's `reportFullyDrawn()`, called once when the first screen is interactive. Logcat shows `Fully drawn`. Vitals reports it |
| First interactive frame | Your own log: `Time.realtimeSinceStartup` when the menu accepts input ([LaunchMetrics.cs](../scripts/LaunchMetrics.cs)) |

- Android vitals treats a cold start of 5 s or more as slow. Aim well under it on the low-end device.
- Android only counts the first `reportFullyDrawn` call. Call it when the player can act, not when the splash ends.
- Measure cold starts: force-stop the app between runs, and take the median of 3 or more.

## The Boot scene

- Build index 0 is a Boot scene with one camera, a background colour or logo, and a loader. No gameplay prefabs, audio banks, fonts for every language, or large textures.
- Load the menu with `SceneManager.LoadSceneAsync` (or Addressables) and show progress. Don't block on `LoadScene` in `Awake`.
- Assets referenced by anything in the Boot scene load before it shows. Check the Boot scene's references, including ScriptableObjects that reference prefabs.
- Keep large content out of `Resources/`: the whole folder is indexed at startup.
- The Unity splash screen (Player Settings → Splash Image) adds its own time. With a plan that allows it off, show your logo in the Boot scene instead.

## Deferring work

- Initialize ads, analytics, attribution, remote config and cloud save **after** the first interactive frame, in sequence, without blocking input. Each SDK's own startup cost shows in the Profiler (`Initialize` markers) and in TTID.
- Never wait on the network before the first menu. Use cached or default values, then refresh.
- Spread one-time work across frames: object pools, data parsing, localization tables.
- `[RuntimeInitializeOnLoadMethod]` and static constructors run before the first scene. Keep them trivial.

## Shaders

- Shader variants compile or load the first time they're used, which shows as a hitch, not as startup time. Warming up everything at boot moves the cost into startup.
- Choose: warm up only the variants the first minutes need (a `ShaderVariantCollection` warmed in the loading screen), and let the rest load on use. In Unity 6, graphics-state warm-up uses `GraphicsStateCollection` on supported APIs (check the version's Manual before relying on it).
- Strip unused variants: URP asset features you don't use, and Graphics settings → Shader Stripping.

## Code and engine size

- IL2CPP with Managed Stripping Level **Medium** or **High**. Protect types used only by reflection (JSON, DI, some SDKs) with `link.xml` or `[Preserve]`, then test every screen on a device.
- Turn off built-in packages you don't use in Package Manager → Built-in (for example Physics 2D in a 3D game, Vehicles, Cloth, AI, Terrain): their engine code isn't linked.
- Unity 6.5 adds Link Time Optimization options for Android that reduced startup time in Unity's tests (forum report, unverified for stable releases).

## iOS

- iOS shows the Launch Screen storyboard while Unity starts. Match its look to the Boot scene so there is no flash.
- The system terminates an app that takes too long to launch (watchdog). Keep the main thread free during start-up for the same reasons as Android.
- Measure with Xcode Instruments (App Launch template) on a device.

## Sources

- Unity: [Optimize application startup (Android)](https://docs.unity3d.com/Manual/android-optimize-application-startup.html), [Android optimization](https://docs.unity3d.com/Manual/android-optimization.html), [Managed code stripping](https://docs.unity3d.com/Manual/ManagedCodeStripping.html), [Shader variant collections](https://docs.unity3d.com/Manual/shader-variant-collections.html)
- Android: [App startup time](https://developer.android.com/topic/performance/vitals/launch-time), [Android vitals](https://developer.android.com/topic/performance/vitals)
- Apple: [Reducing your app's launch time](https://developer.apple.com/documentation/xcode/reducing-your-app-s-launch-time)
- Unity forum: [LTO for Android in Unity 6.5](https://discussions.unity.com/t/boosting-android-performance-with-lto-optimizations-in-unity-6-5/1720008) (unverified)
- The Boot scene layout and SDK ordering are common practice.
