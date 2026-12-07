---
name: unity-input-rebinding
description: "Adds control remapping with the Unity Input System: interactive rebinding for keyboard, mouse and gamepad, composite bindings such as WASD, conflict detection, reset to default, saving overrides, device glyphs and prompts, and mouse-free menu navigation for gamepad and Steam Deck. Use when players need to change controls, a controls menu is missing, or button prompts show the wrong device. Not for project input setup (unity-project-architecture)."
license: MIT
compatibility: Unity 6 (6000.0+) with the Input System package 1.8+ (project-wide actions); 2022.3 with an InputActionAsset. Works from files alone.
metadata:
  version: "1.0.0"
  unity: "6000.0+"
---

# Control remapping

## Important

- **Overrides, not edits.** Rebinding writes an override path on the binding and leaves the original in the asset. Reset removes the override. Never change the `.inputactions` asset at runtime.
- **One binding at a time.** Rebind a specific binding index for a specific control scheme (Keyboard&Mouse, Gamepad), not "the action". Composites (WASD, a 2D vector) are rebound part by part.
- The action being rebound is disabled during the operation and enabled again after, and every `RebindingOperation` is disposed, on complete and on cancel. It holds unmanaged memory.
- Overrides are saved as JSON after every change and loaded before any gameplay reads input.
- Match the project: project-wide actions (`InputSystem.actions`), a `PlayerInput` component, or a generated C# class. Use what exists.

## Full topic map

- [Rebinding](references/rebinding.md): the rebind operation, excluded and cancel controls, composites, conflicts, reset, saving and loading, the package's Rebinding UI sample.
- [Devices and prompts](references/devices-and-prompts.md): control schemes, display strings and glyphs, switching prompts when the device changes, gamepad-only menus, Steam Deck and Steam Input, mobile.
- [RebindControl.cs](scripts/RebindControl.cs): a UI component that rebinds one binding (or one composite), shows its display string, resets it and reports conflicts.
- [BindingOverrides.cs](scripts/BindingOverrides.cs): saves and loads overrides safely.
- Hold and toggle alternatives and sensitivity: `unity-game-accessibility`. Initial action setup: `unity-project-architecture`.

## Procedure

1. **Read the project:** `Packages/manifest.json` for `com.unity.inputsystem` and its version, the actions asset and its control schemes, and whether input comes from `InputSystem.actions`, `PlayerInput` or a generated class. Check the API names below in the Input System docs for that version.
2. **Load overrides at boot.** Copy [BindingOverrides.cs](scripts/BindingOverrides.cs) and call `BindingOverrides.Load(asset)` before the first gameplay scene.
3. **Controls screen.** One row per rebindable action, one column per control scheme. Each cell is a [RebindControl.cs](scripts/RebindControl.cs) with the action reference and the binding chosen by scheme. Add "Reset all" and "Reset row".
4. **Conflicts.** On completion, check the new path against every other binding in the same scheme (see [rebinding.md](references/rebinding.md#conflicts)). Offer swap or cancel; never leave two actions silently on one key.
5. **Prompts.** Show button prompts from the binding display strings for the device in use, and switch them when the player changes device ([devices-and-prompts.md](references/devices-and-prompts.md)).
6. **Gamepad-only menus.** Every menu, including the controls screen, works with a gamepad and with a keyboard alone.

## Final step

1. Zero Console errors (through a Unity MCP server or the Unity CLI if connected, otherwise ask the user).
2. Rebind a key, a mouse button, a gamepad button and one WASD part; restart; all four are kept.
3. Binding a key already in use offers swap or cancel. Escape cancels a rebind without binding Escape.
4. Reset all restores the asset defaults, and the saved file is cleared.
5. Prompts show the right glyph after switching between keyboard and gamepad.

## Final report

```
Controls screen: 14 actions × 2 schemes (Keyboard&Mouse, Gamepad), composites for Move
Overrides saved to bindings.json, loaded in Boot
[✓] Rebind + restart, conflict swap, Escape cancels, reset all
Prompts switch on device change (keyboard ↔ gamepad)
Input System 1.11.2 (API names checked against its docs)
```
