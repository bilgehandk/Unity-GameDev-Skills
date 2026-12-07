# Rebinding

## Contents

- [The rebind operation](#the-rebind-operation)
- [Choosing the binding](#choosing-the-binding)
- [Composites](#composites)
- [Conflicts](#conflicts)
- [Reset](#reset)
- [Saving and loading](#saving-and-loading)
- [Sources](#sources)

## The rebind operation

```csharp
action.Disable();
var op = action.PerformInteractiveRebinding(bindingIndex)
    .WithControlsExcluding("<Mouse>/position")
    .WithControlsExcluding("<Mouse>/delta")
    .WithControlsExcluding("<Gamepad>/start")
    .WithCancelingThrough("<Keyboard>/escape")
    .OnMatchWaitForAnother(0.1f)
    .OnCancel(o => { o.Dispose(); action.Enable(); ShowCurrent(); })
    .OnComplete(o => { o.Dispose(); action.Enable(); CheckConflicts(); ShowCurrent(); Save(); })
    .Start();
```

- `PerformInteractiveRebinding(bindingIndex)` listens for the next control the player actuates and writes it as the binding's **override path**. The original path stays in the asset.
- Exclude controls that fire on their own: mouse position and delta, and any always-noisy sensor. Exclude the pause/menu button if it must never move.
- `WithCancelingThrough("<Keyboard>/escape")` cancels instead of binding Escape. Give gamepad players a cancel too: a timeout (`WithTimeout`) or a cancel button on screen.
- `OnMatchWaitForAnother(0.1f)` waits briefly so a stronger match (a full press after a light touch) wins.
- To bind only devices of the column's scheme, add `WithBindingGroup("Gamepad")` or `WithControlsHavingToMatchPath("<Gamepad>")`.
- Dispose the operation in **both** callbacks.

## Choosing the binding

- `action.GetBindingIndex(group: "Keyboard&Mouse")` finds the first binding of a control scheme. Store the index in the UI cell, or store the binding ID (`action.bindings[i].id`) and look the index up when the screen opens, because indexes shift when bindings are added.
- `InputBinding.effectivePath` is the override if there is one, otherwise the path.

## Composites

A composite (WASD Move, a 1D axis) has a header binding with `isComposite` true, followed by parts with `isPartOfComposite` true. Rebind the parts one after another: start at `headerIndex + 1`, and in `OnComplete` start the next part while `bindings[next].isPartOfComposite`. Show "Press key for Up / Down / Left / Right" so the player knows which part is next.

## Conflicts

After completion, compare the new `effectivePath` with every other binding in the same control scheme (same `groups`) across the maps that are active together (Player with Player; UI may share keys on purpose):

- **Swap:** give the other binding the old path of this one with `ApplyBindingOverride(otherIndex, oldPath)`.
- **Cancel:** `RemoveBindingOverride(index)` or re-apply the previous override, and tell the player which action uses the key.

Keep a short list of keys that are never rebindable (the pause key, Alt+F4 / Cmd+Q) and exclude them in the operation.

## Reset

- One binding: `action.RemoveBindingOverride(bindingIndex)`; for a composite, every part.
- Everything: `asset.RemoveAllBindingOverrides()`, then save (an empty overrides file is valid).

## Saving and loading

- `asset.SaveBindingOverridesAsJson()` returns only the overrides as JSON, and `asset.LoadBindingOverridesFromJson(json)` applies them. They work on an `InputActionAsset` or an action map. Check the exact names and the `removeExisting` parameter in the docs for the package version.
- Wrap the load in `try`/`catch`: saved overrides for an action that was later removed or renamed can throw. On failure, log it, delete the file and keep the defaults.
- Store the JSON in a file in `persistentDataPath` (see [BindingOverrides.cs](../scripts/BindingOverrides.cs)) or inside the game's settings file. Save after every change, not on quit.
- For `PlayerInput`, call these on `playerInput.actions`, which is an instance of the asset.

**Rebinding UI sample.** The Input System package has a "Rebinding UI" sample (Package Manager → Input System → Samples) with a full controls screen. Import it to compare, then adapt it to the project's UI rather than shipping it as is.

## Sources

- [InputActionRebindingExtensions](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.8/api/UnityEngine.InputSystem.InputActionRebindingExtensions.html), [RebindingOperation](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.9/api/UnityEngine.InputSystem.InputActionRebindingExtensions.RebindingOperation.html)
- [Input System manual: Action bindings and interactive rebinding](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.11/manual/ActionBindings.html)
- The swap-or-cancel conflict policy and the never-rebindable list are common practice. The load exception on removed actions is reported on the Unity forum (unverified for current versions).
