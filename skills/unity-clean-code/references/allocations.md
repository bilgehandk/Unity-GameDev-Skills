# Allocations

## Contents

- [Why it matters](#why-it-matters)
- [alloc-per-frame](#alloc-per-frame)
- [linq-per-frame and closures](#linq-per-frame-and-closures)
- [string-alloc-per-frame](#string-alloc-per-frame)
- [Boxing](#boxing)
- [allocating-physics-query](#allocating-physics-query)
- [array-copy-per-frame](#array-copy-per-frame)
- [pool-spawned-objects](#pool-spawned-objects)
- [What you are likely to get wrong](#what-you-are-likely-to-get-wrong)
- [Sources](#sources)

## Why it matters

Unity's garbage collector is not generational, so every managed allocation adds to the next collection. Incremental GC is on by default. It spreads the collection over several frames to cut spikes, but the total work is the same, and it isn't supported on Web. The Profiler's GC.Alloc column shows the bytes allocated, and the time it shows understates the real cost. The goal is **zero bytes allocated per frame** in a hot path. Setup code can allocate freely.

## alloc-per-frame

Make collections and arrays once, then `Clear()` and reuse them:

```csharp
readonly List<Enemy> inRange = new();
void Update() { inRange.Clear(); CollectInRange(inRange); }
```

Return a cached `static readonly T[] Empty = System.Array.Empty<T>()` (or `Array.Empty<T>()`) instead of `new T[0]`. For arrays over about 10k elements, or for data passed to jobs, use `NativeArray<T>`.

## linq-per-frame and closures

Unity's programming best practices rule out LINQ and reflection in hot paths. LINQ allocates through iterators and delegates. Lambdas that capture locals (closures), method-group conversions, and `params` arrays also allocate. Write a plain `for` or `foreach` loop over a `List<T>` or an array. LINQ is fine in setup, Editor, and tool code.

## string-alloc-per-frame

Every concatenation, interpolation, `string.Format`, and `ToString()` makes a new string. For UI text that changes every frame:

- Update text only when the value changes.
- Reuse one `StringBuilder` (`Clear()` each time) and pass it to `TMP_Text.SetText(StringBuilder)`, or use `SetText("Score: {0}", score)`. Check for allocations in a build, not the Editor.
- Wrap debug logging in `[System.Diagnostics.Conditional("ENABLE_LOGS")]` so the calls and their string arguments are removed from builds.

## Boxing

Boxing is among the most common sources of hidden allocation, and the compiler gives no warning. It happens when a value type is passed as `object` or through an interface, for example a struct passed as `IComparable` or a value given to `string.Format`. In the Profiler, look for `Box(...)` calls, or for the IL `box` instruction.

## allocating-physics-query

`Physics.RaycastAll`, `OverlapSphere`, `SphereCastAll`, and their 2D versions return a new array on each call. Use the `NonAlloc` versions with a reused buffer:

```csharp
readonly Collider[] hits = new Collider[16];
int n = Physics.OverlapSphereNonAlloc(pos, radius, hits, enemyMask);
for (int i = 0; i < n; i++) { /* hits[i] */ }
```

The result order is undefined, and a full buffer doesn't guarantee you got the closest hits, so size the buffer for the worst case. Always pass a layer mask.

## array-copy-per-frame

Every Unity API that returns an array makes a new copy on each access, for example `mesh.vertices`, `mesh.triangles`, `renderer.materials`, `renderer.sharedMaterials`, and `Input.touches`. Read it once into a local, or use the version that fills a list or takes an index: `mesh.GetVertices(list)`, `renderer.GetSharedMaterials(list)`, `Input.GetTouch(i)`. Reading `renderer.material` also clones the material, which creates an instance you have to destroy. Use `sharedMaterial` or a `MaterialPropertyBlock` to change per-object values.

## pool-spawned-objects

Bullets, VFX, damage numbers, and other objects created and destroyed often should be pooled with `UnityEngine.Pool.ObjectPool<T>`:

```csharp
ObjectPool<Bullet> pool;
void Awake() => pool = new ObjectPool<Bullet>(
    () => Instantiate(prefab), b => b.gameObject.SetActive(true),
    b => b.gameObject.SetActive(false), b => Destroy(b.gameObject),
    collectionCheck: true, defaultCapacity: 32, maxSize: 256);
```

- `Release` into a full pool destroys the item. The pool isn't thread-safe. `collectionCheck`, which catches a double release, only runs in the Editor.
- Reset each item's state in `actionOnGet` or `actionOnRelease`: velocity, timers, and event subscriptions.
- `ListPool<T>`, `HashSetPool<T>`, and `DictionaryPool<K,V>` lend temporary collections: `using (ListPool<int>.Get(out var tmp)) { ... }`.

## What you are likely to get wrong

- Claiming `foreach` over `List<T>` or an array allocates. It doesn't in current Unity. Going through an interface (`IEnumerable<T>`, `IReadOnlyList<T>`) can.
- Optimising an allocation that happens once at load time.
- Caching a `NonAlloc` buffer that is too small, and silently dropping hits.
- Pooling an object without resetting the state it carries from its last use.

## Sources

Replace `<VERSION>` with the major.minor version from `ProjectSettings/ProjectVersion.txt`, such as `6000.0`.

- [Programming best practices](https://docs.unity.com/en-us/engine/<VERSION>/manual/scripting/get-started/programming-best-practices.md): no LINQ or reflection in hot paths
- [Optimizing code for managed memory](https://docs.unity.com/en-us/engine/<VERSION>/manual/analysis/performance-memory/managed-memory/optimizing-code-managed-memory.md): sections on arrays, reference types, and reusable code
- [Incremental garbage collection](https://docs.unity.com/en-us/engine/<VERSION>/manual/analysis/performance-memory/managed-memory/incremental-garbage-collection.md)
- [ObjectPool&lt;T&gt;](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/pool/objectpool1.md), [Unity Learn: object pooling](https://learn.unity.com/tutorial/use-object-pooling-to-boost-performance-of-c-scripts-in-unity)
- [Physics.RaycastNonAlloc](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/physics/raycastnonalloc.md)
- [Advanced programming and code architecture (how-to)](https://unity.com/how-to/advanced-programming-and-code-architecture): `[Conditional]` logging, `UnityEngine.Pool`
- [Best practices for profiling](https://unity.com/how-to/best-practices-for-profiling-game-performance): GC.Alloc time understates its cost
