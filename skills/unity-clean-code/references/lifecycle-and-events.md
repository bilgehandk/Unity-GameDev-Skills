# Lifecycle and events

## Contents

- [Lifecycle order](#lifecycle-order)
- [event-no-unsubscribe](#event-no-unsubscribe)
- [lambda-subscription](#lambda-subscription)
- [static-state-reset](#static-state-reset)
- [async-void](#async-void)
- [unity-null](#unity-null)
- [What you are likely to get wrong](#what-you-are-likely-to-get-wrong)
- [Sources](#sources)

## Lifecycle order

- `Awake` runs once, even if the component is disabled, as long as its GameObject is active. Use it to set up the object's own references.
- `Start` runs once, after every `Awake` and before the first `Update`, and only if the script is enabled. Use it to talk to other objects.
- `Awake` order across GameObjects is not deterministic. Never let one object's `Awake` read another object's state. When order matters, set Script Execution Order or `[DefaultExecutionOrder]`.
- `OnEnable` and `OnDisable` run every time the component is toggled. Pair work that has to undo itself here.
- `OnDestroy` only runs on GameObjects that were active at some point. On mobile, apps can be killed without it, so save state in `OnApplicationFocus` or `OnApplicationPause`.
- `Destroy` takes effect after the current Update loop, not right away. The object still exists for the rest of this frame.

## event-no-unsubscribe

Every `+=` or `AddListener` needs a matching `-=` or `RemoveListener` in the opposite callback:

| Subscribe in | Unsubscribe in |
|---|---|
| `OnEnable` | `OnDisable` |
| `Awake` / `Start` | `OnDestroy` |

An event holds a reference to its subscriber. Without the unsubscribe, a destroyed component stays reachable, its handler still runs, and it throws `MissingReferenceException` or acts on dead state. Static events and long-lived services (`GameManager.OnScore`, `SceneManager.sceneLoaded`) make this a leak for the rest of the session.

```csharp
void OnEnable()  => health.Died += HandleDied;
void OnDisable() => health.Died -= HandleDied;
```

C# `event Action` is the default choice. Use `UnityEvent` when designers need to wire listeners in the Inspector. Unity Learn notes that it may be slower than C# events.

## lambda-subscription

`-=` with a new lambda removes nothing, because every lambda is a new delegate instance. Lambdas also allocate a closure when they capture variables. If you need to unsubscribe, store the delegate in a field or subscribe with a method group. A lambda is fine when the publisher and the subscriber have the same lifetime, such as a Button on the same prefab.

```csharp
UnityAction onClick;
void Awake()     => onClick = () => Buy(itemId);
void OnEnable()  => button.onClick.AddListener(onClick);
void OnDisable() => button.onClick.RemoveListener(onClick);
```

## static-state-reset

With domain reload off, static fields keep their values and static event subscribers stay attached, so handlers fire twice. Unity 6.6 turns domain reload off by default ("Reload Scene only"), and earlier projects often turn it off to enter Play mode faster. Reset statics at startup:

```csharp
[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
static void ResetStatics() { Instance = null; ScoreChanged = null; }
```

## async-void

Return `Awaitable` (or `Awaitable<T>`) from async methods. An exception in `async void` can't be caught by the caller. Async code keeps running after its object is destroyed, so pass `destroyCancellationToken`. Read the token while the object is still alive. Use `Application.exitCancellationToken` for work that has to stop when Play mode ends.

```csharp
async Awaitable FadeOut(CancellationToken ct) {
    while (alpha > 0f) { alpha -= Time.deltaTime; await Awaitable.NextFrameAsync(ct); }
}
// caller: _ = FadeOut(destroyCancellationToken);
```

Awaitable instances are pooled. Await each one exactly once. Use `Task` when several callers need to await the same result. Unity event methods (`async void Start`) are the only acceptable `async void`.

## unity-null

A destroyed `UnityEngine.Object` compares equal to `null` only through Unity's overloaded `==`, `!=`, and `bool`. `?.`, `??`, `??=`, `is null`, and `ReferenceEquals` skip that check and treat a destroyed object as alive. On any `UnityEngine.Object` (components, GameObjects, assets), write `if (target != null)` or `if (target)`. Plain C# objects can use `?.`.

## What you are likely to get wrong

- Subscribing in `Start` and unsubscribing in `OnDisable`. After the component is disabled and enabled again, it no longer receives events.
- Treating `OnDestroy` as guaranteed on mobile quit.
- Using `target?.DoThing()` on a component that may have been destroyed.
- Assuming `Destroy(obj)` followed by `FindObjectsByType` in the same frame won't see `obj`.

## Sources

Replace `<VERSION>` with the major.minor version from `ProjectSettings/ProjectVersion.txt`, such as `6000.0`.

- [Event function execution order](https://docs.unity.com/en-us/engine/<VERSION>/manual/scripting/managing-update-order/execution-order.md)
- [MonoBehaviour.Awake](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/monobehaviour/awake.md), [Start](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/monobehaviour/start.md), [OnDestroy](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/monobehaviour/ondestroy.md)
- [Object.Destroy](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/object/destroy.md): runs after the Update loop
- [UnityEngine.Object](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/object.md): `?.` and `??` aren't supported with Unity Objects
- [Awaitable introduction](https://docs.unity.com/en-us/engine/<VERSION>/manual/scripting/programming-distribute-work-threads/async-await-support/async-awaitable-introduction.md), [destroyCancellationToken](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/monobehaviour/destroycancellationtoken.md), [exitCancellationToken](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/application/exitcancellationtoken.md)
- [Domain reloading](https://docs.unity.com/en-us/engine/<VERSION>/manual/programming-environment/code-reload-serialization/code-reloading-editor/domain-reloading.md): resetting static fields and events
- [Unity Learn: events and UnityEvents](https://learn.unity.com/tutorial/65de086fedbc2a06ac2aca58)
