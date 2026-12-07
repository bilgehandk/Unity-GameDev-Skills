# References between objects

## Contents

- [Order of preference](#order-of-preference)
- [inspector-reference](#inspector-reference)
- [getcomponent-per-frame](#getcomponent-per-frame)
- [find-per-frame and obsolete-find-api](#find-per-frame-and-obsolete-find-api)
- [send-message and string-method-name](#send-message-and-string-method-name)
- [What you are likely to get wrong](#what-you-are-likely-to-get-wrong)
- [Sources](#sources)

## Order of preference

1. **Inspector field**: `[SerializeField] private` assigned on the prefab or scene. Costs nothing at runtime and shows the dependency.
2. **Cached lookup on self**: `GetComponent` or `TryGetComponent` once in `Awake`, guarded by `[RequireComponent]`.
3. **Registration**: objects register themselves with a manager or a `ScriptableObject` runtime set in `OnEnable` and unregister in `OnDisable`.
4. **Scene search** (`FindAnyObjectByType`, `GameObject.Find`): only in setup code, and cache the result.

## inspector-reference

```csharp
[SerializeField] Rigidbody body;   // assigned in the Inspector

void Reset()      => body = GetComponent<Rigidbody>();   // fills it when the component is added
void OnValidate() { if (!body) Debug.LogWarning($"{name}: body not set", this); }
```

- A field must be public or `[SerializeField]` to be serialized, and not `static`, `const`, or `readonly`. Dictionaries and multidimensional or jagged arrays aren't serialized. Use `[field: SerializeField]` for an auto-property.
- `OnValidate` is Editor-only, runs often, and may run off the main thread, so only check data there. Never create objects or call engine APIs that aren't thread-safe.
- `Reset` runs in Edit mode when the component is added or reset. It doesn't run for components added at runtime.
- When you rename a serialized field, add `[FormerlySerializedAs("oldName")]`, or every scene and prefab loses its value.

## getcomponent-per-frame

Look the component up once and keep it in a field:

```csharp
Rigidbody body;
void Awake() => body = GetComponent<Rigidbody>();
```

- Prefer `TryGetComponent(out T c)` when the component may be missing. Unlike `GetComponent`, it doesn't allocate in the Editor when the component isn't there. The generic version is faster than the version that takes a `Type`.
- Collision callbacks (`OnTriggerEnter`) that call `GetComponent` on the other object are fine when they fire rarely. For frequent contacts, use `TryGetComponent`, or map Collider to owner in a dictionary.
- `[RequireComponent(typeof(T))]` documents the dependency and adds `T` when the script is added. Objects that already exist are only checked at `AddComponent`, not fixed.

## find-per-frame and obsolete-find-api

- `GameObject.Find` searches every scene linearly with no caching. Never call it in `Update`.
- `FindObjectOfType` and `FindObjectsOfType` are deprecated. Use `FindAnyObjectByType` (faster, any instance) or `FindFirstObjectByType`. From 6000.4, the `FindObjectsByType` overloads that take `FindObjectsSortMode` are obsolete too.
- In Unity 6, `Camera.main` is cached and costs about as much as `GetComponent`. Cache it anyway where CPU time matters. It returns `null` when no enabled camera has the `MainCamera` tag.

## send-message and string-method-name

`SendMessage`, `BroadcastMessage`, `Invoke("Name")`, and `StartCoroutine("Name")` look methods up by string through reflection. They are slower, and a rename breaks them without a compile error. Call the method directly, use an interface or an event, or pass `nameof(Method)` when an API only accepts a string.

## What you are likely to get wrong

- Making a field `public` just so it shows in the Inspector. Use `[SerializeField] private` and expose a read-only property if others need it.
- Caching in `Start` something that another script's `Awake` needs.
- Replacing a `GetComponent` in `Awake` with an Inspector field without updating prefabs that rely on the lookup. Use `Reset` and say which prefabs need re-assignment.

## Sources

Replace `<VERSION>` with the major.minor version from `ProjectSettings/ProjectVersion.txt`, such as `6000.0`.

- [Script serialization rules](https://docs.unity.com/en-us/engine/<VERSION>/manual/programming-environment/code-reload-serialization/script-serialization/rules.md)
- [SerializeField](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/serializefield.md), [FormerlySerializedAsAttribute](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/serialization/formerlyserializedasattribute.md)
- [MonoBehaviour.OnValidate](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/monobehaviour/onvalidate.md), [Reset](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/monobehaviour/reset.md)
- [Component.TryGetComponent](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/component/trygetcomponent.md), [RequireComponent](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/requirecomponent.md)
- [GameObject.Find](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/gameobject/find.md), [Object.FindObjectOfType](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/object/findobjectoftype.md), [Object.FindObjectsByType](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/object/findobjectsbytype.md)
- [Camera.main](https://docs.unity.com/en-us/engine/<VERSION>/script-reference/unityengine/camera/main.md)
