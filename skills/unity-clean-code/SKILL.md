---
name: unity-clean-code
description: "Writes and reviews Unity C# gameplay code for performance and maintainability: event unsubscribe leaks, Inspector references vs GetComponent/Find, Update and per-frame cost, GC allocations, pooling, SOLID and ScriptableObject architecture. Use when writing a MonoBehaviour or gameplay script, or reviewing, refactoring or optimizing Unity C#. Not for profiling a slow build (unity-performance-profiling)."
license: MIT
compatibility: Unity 6 (6000.0+); notes for 2022.3. Works from files alone; uses a Unity MCP server or the Unity CLI when present.
metadata:
  version: "1.0.0"
  unity: "6000.0+"
---

# Write and review clean Unity C#

## Important

- **Hot path** means code that runs every frame or per object per frame: `Update`, `LateUpdate`, `FixedUpdate`, `OnGUI`, coroutine loops, and anything they call. Performance rules apply there. Everywhere else, choose the clearer code.
- **Measure before you optimise.** When the Profiler and a rule disagree, the Profiler wins. Say which one you relied on.
- In a review, don't edit the user's files unless they ask you to apply the fixes, because a change to a serialized field or a public API can break scenes and prefabs you can't see.
- When you rename a serialized field, add `[FormerlySerializedAs("oldName")]`.
- Do only what's asked. Leave formatting, naming, and unrelated files as they are.
- Keep explanations to one line per finding.

## Full topic map

Before you write or review code, read the reference file for each area the code touches, and name the file(s) you read in your response. Each file holds the rules, a short example, what you are likely to get wrong, and the official Unity pages behind each rule. Your training knowledge about Unity might be out of date, so when a rule depends on a specific API, fetch that page for the project's version. Get `<VERSION>` from `ProjectSettings/ProjectVersion.txt`, using only the major and minor parts, such as `6000.0`.

- [Lifecycle and events](references/lifecycle-and-events.md): `Awake`/`Start`/`OnEnable` order, subscribing and unsubscribing, `UnityEvent`, statics with domain reload off, `Awaitable` and `async`, Unity null checks.
- [References](references/references.md): Inspector fields, `GetComponent`, `TryGetComponent`, `Find`, `[RequireComponent]`, `OnValidate`, serialization rules.
- [Frame cost](references/frame-cost.md): `Update` and polling, cached IDs and tags, Transform, Rigidbody and physics queries, coroutines, uGUI, logging, jobs and Burst.
- [Allocations](references/allocations.md): GC, collections, LINQ and closures, strings, boxing, `NonAlloc` queries, array-returning APIs, object pooling.
- [Architecture](references/architecture.md): SOLID, `ScriptableObject` data and event channels, singletons, naming, assembly definitions.

## Procedure

### Write mode

1. Read the reference files for the areas the new code touches.
2. Write the code so it passes every [rule](#rules) that applies.
3. Run the [Final step](#final-step).

### Review mode

1. From the project root, run `sh <skill-dir>/scripts/scan.sh Assets 2>&1 >/dev/null`. It prints a count for each rule. Then print the hits one rule group at a time, for example `sh <skill-dir>/scripts/scan.sh Assets 'per-frame'`. The scan matches text, so every hit is a **candidate**.
2. For each rule group with hits, read its reference file once, then read the code around each hit. Keep a candidate only when the rule really applies. A per-frame rule found in a method that runs once is not a finding.
3. Read the scripts the user named, or the ones with the most candidates, end to end for the rules marked † below, which the scan can't see.
4. Write the [Final report](#final-report). Every candidate must be either reported or dismissed.
5. If the user asks you to apply fixes, apply them, then run the [Final step](#final-step).

## Rules

The `id` matches the scan output and the headings in the reference files. The scan doesn't detect rules marked †.

| id | Sev. | Rule | File |
|---|---|---|---|
| `event-no-unsubscribe` | bug | Every `+=` / `AddListener` has a `-=` / `RemoveListener`: `OnEnable`↔`OnDisable`, `Awake`↔`OnDestroy` | lifecycle |
| `lambda-subscription` | bug | Store the delegate if you'll ever unsubscribe it | lifecycle |
| `static-state-reset` † | bug | Reset statics and static events in `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` | lifecycle |
| `async-void` | bug | Return `Awaitable`, and pass `destroyCancellationToken` | lifecycle |
| `unity-null` † | bug | `== null` or `if (obj)` on `UnityEngine.Object`, never `?.`, `??`, or `is null` | lifecycle |
| `transform-in-physics` † | bug | Move Rigidbodies in `FixedUpdate` with forces, velocity, or `MovePosition` | frame-cost |
| `destroy-immediate` | bug | `Destroy` at runtime | frame-cost |
| `inspector-reference` † | design | `[SerializeField] private` references, filled in `Reset` and checked in `OnValidate` | references |
| `getcomponent-per-frame` | perf | Cache in `Awake`. `TryGetComponent` when it may be missing | references |
| `find-per-frame`, `obsolete-find-api` | perf | Inspector refs or registration. `FindAnyObjectByType` only in setup | references |
| `send-message`, `string-method-name` | perf | Direct calls, interfaces, events, `nameof` | references |
| `empty-unity-message` | perf | Delete empty `Update`/`Start`/... methods | frame-cost |
| `polling-in-update` † | perf | Events, intervals, or an update manager instead of checking every frame | frame-cost |
| `camera-main-per-frame`, `string-property-id`, `tag-string-compare` | perf | Cache `Camera.main`, `StringToHash`/`PropertyToID`. Use `CompareTag` | frame-cost |
| `log-per-frame`, `heavy-call-per-frame` | perf | No logging, `Instantiate`, `Destroy`, `AddComponent`, or `Resources.Load` per frame | frame-cost |
| `waitforseconds-alloc` | perf | Cache `WaitForSeconds` | frame-cost |
| `alloc-per-frame`, `linq-per-frame`, `string-alloc-per-frame` | perf | Reuse buffers, plain loops, `StringBuilder`, update text on change | allocations |
| `allocating-physics-query` | perf | `NonAlloc` versions with a reused buffer and a layer mask | allocations |
| `array-copy-per-frame` | perf | Read `mesh.vertices` and `materials` once, or use `GetVertices(list)` | allocations |
| `pool-spawned-objects` † | perf | `ObjectPool<T>` for objects spawned often | allocations |
| `single-responsibility` † | design | One component, one job | architecture |
| `data-in-scriptableobject` † | design | Shared config in `ScriptableObject` assets | architecture |
| `singleton-overuse` † | design | Inject or use event channels. Singletons only for true services | architecture |
| `public-field` † | design | `[SerializeField] private` plus a read-only property | architecture |

## Final step

Only after you have edited code:

1. Check the project compiles with zero Console errors: through a Unity MCP server or the Unity CLI (`unity command console status`) when one is connected, otherwise ask the user to check the Console.
2. Run the scan again on the files you changed, and check that the findings you fixed are gone.
3. If a check fails, reread the reference file for that rule, fix the code, and check again.

## Final report

For a review, one line per finding, most severe first, with repeats of a rule grouped. Then the counts per severity, and ask which fixes to apply. For example:

```
[bug]    Assets/Scripts/Player/PlayerHealth.cs:24 event-no-unsubscribe — subscribes to GameEvents.Died in OnEnable, never unsubscribes → add -= in OnDisable
[perf]   Assets/Scripts/Enemy/EnemyAI.cs:41,58 getcomponent-per-frame — GetComponent<Rigidbody>() in Update → cache in Awake
[design] Assets/Scripts/Player/Player.cs single-responsibility — movement, health, audio and UI in one 900-line class → split into four components

2 bug, 5 perf, 1 design. 14 scan candidates dismissed (run once at startup). Which fixes should I apply?
```

When you write or fix code, give a short checklist of what you did and why, including any serialized field you renamed and any prefab that needs a reference reassigned.
