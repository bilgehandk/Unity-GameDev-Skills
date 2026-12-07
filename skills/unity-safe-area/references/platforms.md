# Platforms

## Contents

- [iOS](#ios)
- [Android cutouts](#android-cutouts)
- [Screen.cutouts](#screencutouts)
- [Device Simulator](#device-simulator)
- [Test matrix](#test-matrix)
- [Sources](#sources)

## iOS

- The safe area covers the status bar or Dynamic Island, the rounded corners, and the home indicator at the bottom. Apple's guidance: keep controls inside it and extend backgrounds to every edge.
- Keep interactive controls out of the bottom inset, because swiping up there goes home. If a fast game needs that zone, defer the system gesture with Player Settings → iOS → "Defer system gestures on edges", so the first swipe is ignored.
- Hide the status bar only for full-screen games. The safe area still excludes the Dynamic Island.

## Android cutouts

Player Settings → Android → Resolution and Presentation → **Render outside safe area** (`PlayerSettings.Android.renderOutsideSafeArea`):

| Android | On | Off |
|---|---|---|
| 15+ (target SDK 35) | Always edge-to-edge, whatever the setting. `Screen.safeArea` excludes the cutout. | Same |
| 11–14 | Full screen, and the app draws behind the cutout | Black bars beside the cutout, unless the cutout is in a system bar |
| ≤ 10 | Draws into short-edge cutouts | Letterboxed |

Turn it **on**, and rely on `Screen.safeArea`. Touch near a cutout is less precise, so keep small controls away from it. Test on a phone with Developer options → "Simulate a display with a cutout".

Aspect Ratio Mode (Native, or a Custom maximum) decides whether very tall screens get black bars. Use Native for new games.

## Screen.cutouts

`Screen.cutouts` returns a `Rect[]` in pixels with the camera holes. Use it only to place decoration around a hole. Layout should use `Screen.safeArea`.

## Device Simulator

Window → General → Device Simulator. It simulates the screen, safe area, auto-rotation and single touch, and it respects Player Settings (fullscreen mode, default orientation, render outside safe area). Turn on the **Safe Area** outline in the toolbar and use **Rotate**. It doesn't simulate performance, multitouch, gyro or `UNITY_IOS` defines, so do a final check on a device.

## Test matrix

| Device | Why |
|---|---|
| iPhone with Dynamic Island (14 Pro or later) | Top island, home indicator |
| iPhone SE | No notch, 16:9, catches layouts that depend on insets |
| Pixel (punch-hole) | Android cutout, gesture bar |
| Tall Android (20:9 or 21:9) | Extra height |
| Foldable, folded and unfolded | Size changes at runtime |
| iPad | 4:3, small insets |

Rotate each device through every orientation the game allows.

## Sources

- [Screen.safeArea](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/screen/safearea.md), [Screen.cutouts](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/screen/cutouts.md)
- [Android Player Settings](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/android/getting-started/class-player-settings.md)
- [Android: display cutouts](https://developer.android.com/develop/ui/views/layout/display-cutout)
- [Device Simulator](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/cross-platform-features/device-simulator/introduction.md)
- [Apple HIG: Layout](https://developer.apple.com/design/human-interface-guidelines/layout)
- "Defer system gestures on edges" is in the iOS Player Settings. The behaviour described is from Apple's `preferredScreenEdgesDeferringSystemGestures` and is unverified in Unity's docs.
