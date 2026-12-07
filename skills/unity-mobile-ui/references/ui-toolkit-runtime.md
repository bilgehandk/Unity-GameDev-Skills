# UI Toolkit at runtime

## Contents

- [Choosing uGUI or UI Toolkit](#choosing-ugui-or-ui-toolkit)
- [Runtime data binding](#runtime-data-binding)
- [Batching, atlases and masks](#batching-atlases-and-masks)
- [Low-end mobile](#low-end-mobile)
- [Safe area and scaling](#safe-area-and-scaling)
- [Sources](#sources)

## Choosing uGUI or UI Toolkit

- Unity's recommendation has changed between Unity 6 releases: the 6.1 comparison suggested UI Toolkit for multi-resolution menus and HUDs, while the 6.6 page lists uGUI as the recommended runtime system with UI Toolkit as the alternative. Read the "Comparison of UI systems" page for the project's exact version and quote it.
- Keep what the project uses. Mixing both in one screen doubles the cost of every UI rule.
- uGUI only: world-space UI on older versions, custom UI shaders, UI driven by Animator or Timeline.
- UI Toolkit strengths: runtime data binding, USS styling shared across screens, virtualized `ListView`, editor and runtime UI from one skill set.

## Runtime data binding

Unity 6 binds UI Toolkit elements to C# data at runtime:

```csharp
using Unity.Properties;
using UnityEngine.UIElements;

public sealed class HudModel
{
    [CreateProperty] public int Coins { get; set; }
    [CreateProperty] public string CoinsText => Coins.ToString("N0");
}

// Once, when the screen opens:
var label = root.Q<Label>("coins");
label.dataSource = hudModel;
label.SetBinding("text", new DataBinding
{
    dataSourcePath = new PropertyPath(nameof(HudModel.CoinsText)),
    bindingMode = BindingMode.ToTarget,
});
```

- Bindings can also be authored in UI Builder (UXML) with `data-source` and binding paths.
- Set `dataSource` on a parent and children inherit it; bind child paths relative to it.
- By default a binding checks its source every update. For values that change rarely, set `updateTrigger = BindingUpdateTrigger.WhenDirty` and mark the binding dirty when the value changes, or notify through `INotifyBindablePropertyChanged`, so idle screens cost nothing.
- Format numbers in the model (`CoinsText`) or with a converter, not by rebuilding strings every frame.

## Batching, atlases and masks

- UI Toolkit packs sprites and textures it uses into a dynamic atlas, so many images draw in one batch. Large textures skip the atlas: keep icons small and in sprite atlases.
- Masks with rounded corners or non-rectangular shapes use the stencil and break batches; rectangular `overflow: hidden` is cheap.
- Changing layout properties (`width`, `height`, `top`, flex values) relayouts the subtree. Animate `translate`, `scale`, `rotate` and `opacity` instead, with `UsageHints.DynamicTransform` on moving elements.
- Hide with `DisplayStyle.None`. Keep one `UIDocument` per independent layer (HUD, popups) rather than one per widget.

## Low-end mobile

- Unity notes that on older or low-end devices UI Toolkit still works but may perform worse, and recommends profiling on device. Forum reports point at GPU-bound low-end Android devices.
- Profile on the lowest device: the UI Toolkit markers in the Profiler's CPU and GPU modules, and the Frame Debugger's draw count for the panel.
- If a UI Toolkit screen is too slow there, simplify the visual tree (fewer nested elements, fewer rounded masks) before switching systems.

## Safe area and scaling

- `PanelSettings` scales with screen size like the Canvas Scaler (see `unity-ui-from-reference`, Canvas Scaler).
- Safe area: pad the root element from `Screen.safeArea` (see `unity-safe-area`, `SafeAreaPanel.cs`).

## Sources

- Unity Manual: [Comparison of UI systems (6.3)](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/ui-system-compare.md), [Runtime data binding](https://docs.unity3d.com/Manual/UIE-runtime-binding.html), [UI Toolkit performance best practices](https://docs.unity3d.com/Manual/best-practice-guides/ui-toolkit-for-advanced-unity-developers/optimizing-performance.html), [UI Toolkit platform and mesh notes](https://docs.unity3d.com/Manual/UIE-platform-and-mesh.html)
- Unity forum: [UI Toolkit rendering on older Android devices](https://discussions.unity.com/t/uitoolkit-rendering-is-extremely-slow-on-older-android-devices/1561024) (community report)
