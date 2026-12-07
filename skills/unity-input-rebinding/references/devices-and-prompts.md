# Devices and prompts

## Contents

- [Control schemes](#control-schemes)
- [Display strings and glyphs](#display-strings-and-glyphs)
- [Switching prompts](#switching-prompts)
- [Menus without a mouse](#menus-without-a-mouse)
- [Steam Deck and Steam Input](#steam-deck-and-steam-input)
- [Mobile](#mobile)
- [Sources](#sources)

## Control schemes

Define one control scheme per device family (Keyboard&Mouse, Gamepad, Touch) and put every binding in a group. The controls screen shows one column per scheme, and conflicts are checked within a scheme.

## Display strings and glyphs

```csharp
string text = action.GetBindingDisplayString(bindingIndex, out string layout, out string controlPath);
```

- `text` is the localized short name ("Space", "LMB", "A"). `layout` and `controlPath` identify the device and control, for example `DualShockGamepad` and `buttonSouth`.
- Map `(layout family, controlPath)` to a sprite: Xbox, PlayStation, Nintendo and generic gamepad sets, plus a keyboard key cap with the text drawn on it. Check `InputSystem.IsFirstLayoutBasedOnSecond(layout, "DualShockGamepad")` to group derived layouts.
- TextMeshPro: put the glyphs in a TMP sprite asset and insert `<sprite name="ps_cross">` in prompts, so prompts scale with text.
- Without a glyph for a control, fall back to the display string. Never show a raw path like `<Gamepad>/buttonSouth`.

## Switching prompts

Prompts follow the device the player used last:

- With `PlayerInput`: `onControlsChanged` and `currentControlScheme`.
- Without it: listen to `InputSystem.onActionChange` for `InputActionChange.ActionPerformed` and read the action's `activeControl.device`, or use `InputUser` events. Ignore tiny stick noise and mouse movement under a threshold, so prompts don't flicker.
- Raise one "prompt scheme changed" event; prompt widgets subscribe and refresh.

## Menus without a mouse

- Use `InputSystemUIInputModule` on the EventSystem with the UI action map. In uGUI, set the first selected object (`EventSystem.SetSelectedGameObject`) when a screen opens, and again when the player switches from mouse to gamepad.
- Show a clear selected state on every Selectable (not only a hover state).
- The controls screen itself must be usable by gamepad: confirm starts a rebind, a separate button resets.
- In UI Toolkit, focusable elements and `tabIndex` provide navigation; set focus with `element.Focus()` when a panel opens.

## Steam Deck and Steam Input

- With Steam Input on (the default for many games), Steam presents a virtual gamepad and may already remap buttons; the game sees an Xbox-style gamepad (verify on device). Show prompts for that layout, or read Steam Input's glyphs through Steamworks if the game integrates it.
- Every action needs a gamepad binding. Text entry opens the Steam on-screen keyboard only through Steamworks APIs (unverified for current SDKs): avoid required text entry, or give a default name.

## Mobile

Touch controls are UI, not rebinding: let players move and resize on-screen buttons, and save the layout. Gamepads connected to phones use the Gamepad scheme like on desktop.

## Sources

- [Input System: control schemes and devices](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.11/manual/ActionBindings.html), [UI support](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.11/manual/UISupport.html), [PlayerInput](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.11/manual/PlayerInput.html)
- [Steamworks: Steam Input](https://partner.steamgames.com/doc/features/steam_controller), [Steam Deck compatibility](https://partner.steamgames.com/doc/steamdeck/compat)
- Glyph mapping and the flicker threshold are common practice.
