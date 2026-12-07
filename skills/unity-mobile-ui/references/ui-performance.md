# UI performance

## Contents

- [Canvas rebuilds](#canvas-rebuilds)
- [Raycasts](#raycasts)
- [Layout](#layout)
- [Masks and overdraw](#masks-and-overdraw)
- [Scroll lists](#scroll-lists)
- [Showing and hiding](#showing-and-hiding)
- [Text updates](#text-updates)
- [UI Toolkit](#ui-toolkit)
- [Sources](#sources)

## Canvas rebuilds

Any change to a Graphic (position, colour, text, enabling it) dirties its whole Canvas, which then rebuilds its geometry and batches. Split UI by how often it changes:

```
Canvas (static: frames, labels, icons)
├─ Canvas (dynamic: timer, health bar, combo text)
└─ Canvas (popups: enabled only while shown)
```

Keep elements that should batch together on the same material and the same atlas texture, with nothing between them in draw order.

## Raycasts

- Turn off `raycastTarget` on decorative Images and on button labels. Only the button's target graphic needs it.
- Remove `GraphicRaycaster` from canvases that have no interactive elements.
- On World Space canvases, assign the Event Camera. Otherwise Unity looks up `Camera.main`.

## Layout

Layout Groups and ContentSizeFitter run `GetComponent` on dirtied children and rebuild the chain, and nesting multiplies the cost. Use anchors for fixed screens. Use Layout Groups only where the item count changes, and avoid them on elements that animate.

## Masks and overdraw

- `RectMask2D` clips without the stencil buffer, with no extra draw calls or material changes. Use it for scroll views and rectangles.
- `Mask` uses the stencil buffer and adds draw calls. Use it only for non-rectangular shapes.
- Full-screen transparent Images (dimmers, vignettes) add overdraw. Merge stacked decorative images into one sprite, and disable screens hidden behind an opaque one.

## Scroll lists

For lists over about 30 items, recycle rows. Create only the visible rows plus one or two spare, then rebind data as they scroll out (a virtualized list). When pooling UI items, disable the item first and then reparent it into the pool. When taking one out, reparent it, set its data, then enable it. This avoids extra rebuilds.

## Showing and hiding

Hide a screen with `canvas.enabled = false` (and `GraphicRaycaster.enabled = false`). This keeps its geometry, so nothing rebuilds when it comes back, and it skips the `OnEnable`/`OnDisable` cascade. Use `SetActive(false)` only for screens you rarely show. Avoid Animators on UI, because they dirty the canvas every frame. Use tweens for transitions.

## Text updates

Change text only when the value changes. Use `TMP_Text.SetText("{0}", value)` instead of string concatenation, and check allocations in a device build.

## UI Toolkit

- Hide with `style.display = DisplayStyle.None`, not opacity 0.
- Use `ListView` (virtualized) for long lists.
- Animate `translate`, `scale` and `rotate`, not `width` or `top`. Set the `UsageHints.DynamicTransform` hint on moving elements.
- Rectangular masks are cheap. Rounded masks use the stencil, with at most 7 nested.
- Data binding, batching and low-end device notes: [ui-toolkit-runtime.md](ui-toolkit-runtime.md).

## Sources

- [Unity UI optimization tips](https://unity.com/how-to/unity-ui-optimization-tips)
- [RectMask2D](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-RectMask2D.html), [Mask](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-Mask.html)
- [UI Toolkit performance (Unity 6 best-practice guide)](https://docs.unity.com/en-us/engine/6000.0/manual/best-practice-guides/bpg-uiad-index/optimizing-performance.md)
