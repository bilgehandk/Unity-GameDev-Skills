# Architecture

## Contents

- [single-responsibility](#single-responsibility)
- [Open/closed, Liskov, interface segregation, dependency inversion](#openclosed-liskov-interface-segregation-dependency-inversion)
- [data-in-scriptableobject](#data-in-scriptableobject)
- [singleton-overuse](#singleton-overuse)
- [public-field and naming](#public-field-and-naming)
- [Assembly definitions](#assembly-definitions)
- [What you are likely to get wrong](#what-you-are-likely-to-get-wrong)
- [Sources](#sources)

Apply these to new code and to code the user asked you to restructure. In a review, report them as **design** findings, and never restructure working code that the user didn't ask about.

## single-responsibility

A component does one job that its name can say: `PlayerMovement`, `PlayerHealth`, `PlayerAudio`, not `Player` with 1,000 lines. Signs of a "god" MonoBehaviour: several unrelated `[Header]` groups, an `Update` that switches on state for different features, or a name that ends in Manager and owns everything. Split it so each piece can be added, removed, or tested on its own. Its partners talk through events or interfaces.

## Open/closed, Liskov, interface segregation, dependency inversion

- **Open/closed**: add behaviour with new types, not with longer `switch` statements. `abstract class Ability : ScriptableObject { public abstract void Use(GameObject user); }` lets designers add abilities as assets.
- **Liskov**: a subclass must work wherever its base works. Don't override a method only to throw `NotImplementedException`.
- **Interface segregation**: keep interfaces small (`IDamageable`, `IInteractable`). Find them with `TryGetComponent<IDamageable>(out var d)`.
- **Dependency inversion**: high-level code depends on interfaces or `ScriptableObject` assets, assigned in the Inspector or passed in. Keep it off concrete singletons. Plain C# classes (non-MonoBehaviour) hold the logic that can run and be tested without a scene.

Use patterns from Unity's design-patterns e-book when they remove a real duplication: State, Observer, Command, Strategy, Object Pool, MVP, Flyweight, Dirty Flag. Leave a pattern out when nothing in the code needs it.

## data-in-scriptableobject

- Shared config and tuning data (enemy stats, weapon tables, audio settings) belongs in `ScriptableObject` assets. Prefab instances then reference one asset instead of each carrying a copy (the Flyweight pattern), and designers tune it in one place.
- **Event channel**: a `ScriptableObject` that holds an `event Action<T>`. Senders and listeners reference the asset, not each other, which decouples scenes and prefabs.
- **Runtime set**: a `ScriptableObject` list that objects add themselves to in `OnEnable` and remove themselves from in `OnDisable`. It replaces `FindObjectsByType`.
- In the Editor, changes to a `ScriptableObject` made in Play mode persist after Play mode ends. Keep runtime state in fields marked `[NonSerialized]`, or copy the data when you start.

## singleton-overuse

A singleton hides the dependency, fixes the order objects initialise in, and makes tests and additive scenes harder. Use one only for a true app-wide service (audio, save system). Then guard duplicates in `Awake`, reset the static as described in [static-state-reset](lifecycle-and-events.md#static-state-reset), and access it through an interface where you can. Everything else gets its dependencies from the Inspector, from event channels, or as constructor or `Init` parameters.

## public-field and naming

- `[SerializeField] private float moveSpeed;` plus `public float MoveSpeed => moveSpeed;`. Make a field public only for plain data structs.
- Follow the project's existing naming convention. If there isn't one, use Unity's C# style guide: PascalCase for types, methods, properties, and events; camelCase for fields, with an optional `m_`, `s_`, or `k_` prefix for member, static, and constant fields; booleans named as questions (`isGrounded`, `hasKey`); event names as verbs (`Died`, `ScoreChanged`) with `On…` for the raising method.
- One class per file, with the file named after the class. A MonoBehaviour can't be added to a GameObject otherwise.

## Assembly definitions

Split large projects into `.asmdef` assemblies by feature or layer, such as Runtime, Editor, and Tests. Code that changes then recompiles only its own assembly and those that depend on it. References can't be cyclic, and an asmdef can't reference the predefined `Assembly-CSharp`. Turning off Auto Referenced keeps the predefined assemblies from recompiling.

## What you are likely to get wrong

- Adding interfaces, factories, or DI containers to a small game that doesn't need them. Match the structure to the project's size.
- Writing runtime state into a `ScriptableObject` asset and shipping a changed asset.
- Renaming public members or serialized fields during a "cleanup" the user didn't ask for.

## Sources

Replace `<VERSION>` with the major.minor version from `ProjectSettings/ProjectVersion.txt`, such as `6000.0`.

- [Level up your code with design patterns and SOLID (Unity 6 e-book)](https://unity.com/resources/design-patterns-solid-ebook), [Learn course](https://learn.unity.com/course/design-patterns-unity-6)
- [Create modular game architecture with ScriptableObjects (Unity 6 e-book)](https://unity.com/resources/create-modular-game-architecture-scriptableobjects-unity-6)
- [C# style guide (Unity 6 e-book)](https://unity.com/resources/c-sharp-style-guide-unity-6), [Naming and code style tips](https://unity.com/how-to/naming-and-code-style-tips-c-scripting-unity)
- [Assembly definitions](https://docs.unity.com/en-us/engine/<VERSION>/manual/programming-environment/script-compilation/assembly-definition-files.md), [Referencing](https://docs.unity.com/en-us/engine/<VERSION>/manual/programming-environment/script-compilation/assembly-definition-files/assembly-definitions-referencing.md)
