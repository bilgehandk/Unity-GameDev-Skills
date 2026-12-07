# Frame cost

## Contents

- [Measure first](#measure-first)
- [empty-unity-message](#empty-unity-message)
- [polling-in-update](#polling-in-update)
- [Cached IDs and tags](#cached-ids-and-tags)
- [Transform](#transform)
- [transform-in-physics and physics queries](#transform-in-physics-and-physics-queries)
- [Coroutines](#coroutines)
- [UI (uGUI)](#ui-ugui)
- [log-per-frame and heavy-call-per-frame](#log-per-frame-and-heavy-call-per-frame)
- [Heavy work: jobs and Burst](#heavy-work-jobs-and-burst)
- [What you are likely to get wrong](#what-you-are-likely-to-get-wrong)
- [Sources](#sources)

## Measure first

Profile on the target device. Editor timings and Deep Profiling distort the numbers. To time your own code, use a marker:

```csharp
static readonly ProfilerMarker s_Tick = new("Enemy.Tick");
void Update() { using (s_Tick.Auto()) { Tick(); } }
```

`ProfilerMarker` sends an integer ID where `Profiler.BeginSample` sends a string. It compiles away in release builds and works inside jobs.

## empty-unity-message

Unity calls `Update`, `LateUpdate`, `FixedUpdate`, and `Start` through a native-to-managed switch whenever they exist, even when they are empty or return early. Delete empty message methods, and wrap test-only ones in `#if UNITY_EDITOR`.

## polling-in-update

Most `Update` methods check something that rarely changes. Choose, in this order:

1. **Event**: run the code when the value changes (`HealthChanged`, a collision callback, an input action callback).
2. **Interval**: a long-lived coroutine with a cached `WaitForSeconds`, or time slicing with `if (Time.frameCount % 10 == id % 10)`.
3. **Update manager**: with hundreds or thousands of similar objects, one MonoBehaviour loops over a `List<IUpdatable>` of plain objects. Objects that are idle unregister instead of returning early. Unity only recommends this at that scale.
4. Turn the component off (`enabled = false`) while it has nothing to do. Unity stops calling its `Update` and `LateUpdate`.

## Cached IDs and tags

```csharp
static readonly int SpeedId = Animator.StringToHash("Speed");
static readonly int ColorId = Shader.PropertyToID("_BaseColor");
animator.SetFloat(SpeedId, speed);
block.SetColor(ColorId, color);
```

`PropertyToID` values change between runs and machines, so never save them or send them over the network. Compare tags with `other.CompareTag("Enemy")`. A `TagHandle` (`TagHandle.GetExistingTag`) is faster still for hot comparisons. Reading `.tag` returns a new string. Cache `Camera.main` in a field.

## Transform

- Set position and rotation together with `SetPositionAndRotation`, or `SetLocalPositionAndRotation`, instead of two assignments.
- Every move notifies the whole hierarchy below that transform. Keep moving objects shallow. Spawn runtime objects at the scene root unless they need a parent. Under a moving parent, keep only children that move with it for rendering, physics, or audio.
- `transform.hasChanged` is never reset by Unity, so set it to `false` yourself after reading it.
- Compare distances with `(a - b).sqrMagnitude < range * range`, not `Vector3.Distance` or `.magnitude`, to skip the square root.

## transform-in-physics and physics queries

- Move a non-kinematic Rigidbody with forces or `linearVelocity` (Unity 6; `velocity` before that) in `FixedUpdate`. Move a kinematic one with `MovePosition` and `MoveRotation`. Writing `transform.position` on a body teleports it and skips interpolation and collisions.
- A collider that moves often needs a kinematic Rigidbody.
- Keep `Physics.autoSyncTransforms` off. If you move a Transform and then query physics in the same frame, call `Physics.SyncTransforms()` once.
- Pass a layer mask to every query, and set `QueryTriggerInteraction` when triggers shouldn't count. Turn off layer pairs you don't need in the Layer Collision Matrix.
- Read input in `Update` and apply it in `FixedUpdate`.

## Coroutines

- `yield return null` doesn't allocate. `new WaitForSeconds(x)` does, so cache it in a field when `x` is fixed.
- Starting a coroutine allocates. Prefer one long-lived loop over starting many short ones.
- `enabled = false` doesn't stop coroutines. Deactivating the GameObject or destroying it does. Keep the `Coroutine` handle and use `StopCoroutine(handle)`, not the overload that takes a string.
- `Awaitable` is the Unity 6 alternative. Its instances are pooled. See [async-void](lifecycle-and-events.md#async-void).

## UI (uGUI)

- One changed element rebuilds its whole Canvas, so put UI that changes often in its own nested Canvas.
- Turn off `raycastTarget` on non-interactive Graphics, and remove `GraphicRaycaster` from Canvases that aren't interactive.
- Avoid Layout Groups on UI that changes often, especially nested ones. Use anchors.
- Hide a screen with `canvas.enabled = false`, not `SetActive(false)`. It keeps the geometry and skips `OnEnable` and `OnDisable`.
- Change a text or a bar only when the value changes, never every frame. Use tweens or code rather than an Animator for simple UI motion.
- Set the Event Camera on World Space canvases.
- For UI Toolkit, use the `ui-uitk` skill.

## log-per-frame and heavy-call-per-frame

- `Debug.Log` builds a string and a stack trace, even in builds. Strip it with `[Conditional]` (see [allocations](allocations.md#string-alloc-per-frame)), and set stack trace logging to None for release.
- `Instantiate`, `Destroy`, and `AddComponent` in a hot path: pool objects instead, and instantiate prefabs rather than calling `AddComponent` at runtime.
- `Resources.Load`: load in setup. Avoid large Resources folders, because they're indexed at startup. Use direct references or Addressables.
- Use `Destroy`, never `DestroyImmediate`, at runtime.
- Never block the main thread with `Task.Result` or `.Wait()`, which can deadlock. Never call Unity APIs from a background thread.

## Heavy work: jobs and Burst

For heavy math on many items (boids, pathfinding grids, mesh generation), move the loop into an `IJobParallelFor` compiled with `[BurstCompile]`. Use `NativeArray<T>` and `Unity.Mathematics` (`float3`, `math.*`). Jobs only take blittable data. Reach for this after the Profiler shows the loop is the cost, not before.

## What you are likely to get wrong

- Claiming `GetComponent`, `Find`, or `Camera.main` are expensive in Unity 6 in absolute terms. They became much cheaper in 2020.2. The rule is still to keep them out of per-frame code.
- Adding an update manager to a project with 20 MonoBehaviours.
- Using `Vector3.Distance` in a one-off check and calling it a finding. Only hot paths count.
- Treating `return` at the top of `Update` as free. The call itself is the cost.

## Sources

Replace `<VERSION>` with the major.minor version from `ProjectSettings/ProjectVersion.txt`, such as `6000.0`.

- [Programming best practices (Unity 6)](https://docs.unity.com/en-us/engine/<VERSION>/manual/scripting/get-started/programming-best-practices.md): no LINQ or reflection in hot paths, `Destroy` over `DestroyImmediate`, no `Task.Result` on the main thread
- [Optimize per-frame events](https://docs.unity.com/en-us/engine/<VERSION>/manual/scripting/managing-update-order/events-per-frame-optimization.md)
- [Performance optimization best practices (how-to)](https://unity.com/how-to/best-practices-performance-optimization-unity)
- [ProfilerMarker](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unity/profiling/profilermarker.md), [Profiling best practices](https://unity.com/how-to/best-practices-for-profiling-game-performance)
- [Animator.StringToHash](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/animator/stringtohash.md), [Shader.PropertyToID](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/shader/propertytoid.md), [GameObject.CompareTag](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/gameobject/comparetag.md)
- [Transform.SetPositionAndRotation](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/transform/setpositionandrotation.md), [Optimizing the hierarchy (blog)](https://unity.com/blog/engine-platform/best-practices-from-the-spotlight-team-optimizing-the-hierarchy), [Vector3.sqrMagnitude](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/vector3/sqrmagnitude.md)
- [Rigidbody.MovePosition](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/rigidbody/moveposition.md), [Physics optimization: transform sync](https://docs.unity.com/en-us/engine/<VERSION>/manual/physics-section/physics-overview/physics-optimization/cpu/transform-sync.md), [collision layers](https://docs.unity.com/en-us/engine/<VERSION>/manual/physics-section/physics-overview/physics-optimization/cpu/collision-layers.md)
- [Coroutines](https://docs.unity.com/en-us/engine/<VERSION>/manual/scripting/coroutines-section/coroutines.md)
- [Unity UI optimization tips](https://unity.com/how-to/unity-ui-optimization-tips)
- [Loading Resources at runtime](https://docs.unity.com/en-us/engine/<VERSION>/manual/assets-and-media/assets-managing-runtime/assets-resources-system/loading-resourcesat-runtime.md)
- [Job system overview](https://docs.unity.com/en-us/engine/<VERSION>/manual/scripting/programming-distribute-work-threads/job-system/overview.md)
