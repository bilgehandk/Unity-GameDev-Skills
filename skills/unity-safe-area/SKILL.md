---
name: unity-safe-area
description: "Keeps Unity UI clear of the notch, Dynamic Island, punch-hole camera, rounded corners and home indicator using Screen.safeArea, for uGUI and UI Toolkit, with Android cutout and Device Simulator setup. Use when UI is hidden under the notch or system bars, or when preparing a mobile game's UI for phones. Not for general layout (unity-ui-from-reference)."
license: MIT
compatibility: Unity 6 (6000.0+); uGUI 2.6+ has a built-in SafeArea component, older versions and 2022.3 use the bundled script. Works from files alone.
metadata:
  version: "1.0.0"
  unity: "6000.0+"
---

# Fit UI to the safe area

## Important

- **Safe area** is `Screen.safeArea`: a pixel `Rect` with its origin at the bottom-left, inside `(0, 0, Screen.width, Screen.height)`, that system UI and cutouts don't cover.
- Backgrounds go full-bleed to every edge. Controls, text and HUD go inside the safe area.
- Unity has no safe-area change event. The fitter checks each frame for changes in `Screen.safeArea`, size and orientation. The check is a few comparisons and costs almost nothing.
- Do only what's asked. Keep the existing hierarchy and add one safe-area root.

## Full topic map

- [Platforms](references/platforms.md): iOS home indicator and Dynamic Island, Android cutout modes by Android version, Player Settings, Device Simulator, test matrix.
- [SafeAreaFitter.cs](scripts/SafeAreaFitter.cs): uGUI fitter for uGUI before 2.6 and for 2022.3.
- [SafeAreaPanel.cs](scripts/SafeAreaPanel.cs): UI Toolkit padding on the root element.

Unity docs: [Screen.safeArea](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/screen/safearea.md), [uGUI SafeArea component (2.6)](https://docs.unity3d.com/Packages/com.unity.ugui@2.6/manual/script-SafeArea.html), [Device Simulator](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/cross-platform-features/device-simulator/introduction.md).

## Procedure

1. **Find the path.** Read `Packages/packages-lock.json` for the `com.unity.ugui` version, and check whether the screen is uGUI or UI Toolkit (`UIDocument`).
2. **Hierarchy (uGUI).** Under each screen-space Canvas:
   ```
   Canvas
   ├─ Background        (stretch to the full canvas, outside the safe area)
   └─ SafeAreaRoot      (stretch, zero offsets, safe-area component)
      └─ HUD / menus    (anchored as before)
   ```
   Move the existing content under `SafeAreaRoot` without changing its anchors. Don't put a Layout Group or ContentSizeFitter on `SafeAreaRoot` or its parent, because they fight over its RectTransform.
3. **Component.**
   - uGUI 2.6+: add the built-in `SafeArea` component to `SafeAreaRoot`. Set Edges (Top, Right, Bottom, Left) and Reference Orientation as needed.
   - Older uGUI or 2022.3: copy `scripts/SafeAreaFitter.cs` into the project (for example `Assets/Scripts/UI/`), and add it to `SafeAreaRoot`.
   - UI Toolkit: copy `scripts/SafeAreaPanel.cs`, and add it next to the `UIDocument`. Keep backgrounds in a separate full-screen element or `UIDocument`.
4. **Edges.** For portrait games, keep the top and bottom edges. Turn left and right off only when the content already has wide margins. For landscape, keep left and right for the notch and bottom for the home indicator. A bottom bar may extend into the bottom inset if its buttons sit above it.
5. **Player Settings.** Apply [platforms.md](references/platforms.md): Android "Render outside safe area", the iOS status bar, and orientation.
6. **Test** in the Device Simulator with the safe-area outline on, rotating each device in the matrix from [platforms.md](references/platforms.md#test-matrix).

## Final step

1. The project compiles with zero Console errors (through a Unity MCP server or the Unity CLI if connected, otherwise ask the user).
2. In the Device Simulator, for each device in the matrix and each orientation the game allows, no interactive element or text overlaps the safe-area outline, and the backgrounds still reach the screen edges.

## Final report

```
SafeAreaRoot added under Canvas/HUD and Canvas/Menus (uGUI 2.0 → SafeAreaFitter.cs)
Edges: top, bottom (portrait)
[✓] iPhone 15 Pro, iPhone SE, Pixel 8, Galaxy Z Fold (folded), iPad: nothing under the notch or home indicator
Player Settings: Android "Render outside safe area" on
```
