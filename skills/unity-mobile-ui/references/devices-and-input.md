# Devices and input

## Contents

- [Aspect ratios](#aspect-ratios)
- [Orientation](#orientation)
- [On-screen keyboard](#on-screen-keyboard)
- [Android back button](#android-back-button)
- [Frame rate and battery](#frame-rate-and-battery)
- [DPI](#dpi)
- [Sources](#sources)

## Aspect ratios

Support 4:3 (iPad) to about 21:9 (tall Android phones). Check them in the Device Simulator or with Game view sizes (see `unity-ui-from-reference`, verification). Android Player Settings → Aspect Ratio Mode: `Native` allows any ratio, while `Legacy Wide Screen (1.86)` puts black bars on modern phones.

## Orientation

- Player Settings → Resolution and Presentation → Default Orientation is shared by Android, iOS and UWP. Lock it (Portrait or Landscape Left) unless the game is designed for both.
- For `AutoRotation`, allow only the orientations you've tested with `Screen.autorotateToPortrait`, `autorotateToPortraitUpsideDown`, `autorotateToLandscapeLeft` and `autorotateToLandscapeRight`.
- Touch coordinates rotate with the screen. The safe area changes on rotation, and the safe-area fitter handles it.

## On-screen keyboard

- `TouchScreenKeyboard.area` gives the covered screen rect on iOS, but **returns `Rect(0,0,0,0)` on Android**. Check `TouchScreenKeyboard.visible`.
- Place input fields in the top half, or move the panel up while the keyboard is visible. On Android, move it up by an estimated 40% of the screen height when `area` is empty.
- `TMP_InputField`: set Content Type (`Email`, `Pin`, `IntegerNumber`) and Keyboard Type so the right keyboard opens. Turn on "Hide Mobile Input" for a cleaner look on Android.

## Android back button

- The Input Manager maps Back to `KeyCode.Escape` (`Input.GetKeyDown(KeyCode.Escape)`). `Input.backButtonLeavesApp` controls the default quit behaviour.
- In the Input System, bind an action to `<Keyboard>/escape`, which is the binding most reported to work for Android Back. Test it on a device, because `Back` and the UI `Cancel` bindings vary.
- Behaviour: close the top popup, then go back one screen, then show a quit confirmation on the root screen. Keep one stack of open screens so this stays in one place.

## Frame rate and battery

- `Application.targetFrameRate` defaults to -1. On mobile with `QualitySettings.vSyncCount = 0`, that means 30 fps. The value is rounded down to a divisor of the display refresh rate.
- Choose 60 for action games and 30 for puzzle and idle games. On full-screen menus and pause screens, drop to 30, or turn off the 3D camera behind an opaque menu.

## DPI

`Screen.dpi` can return 0 on some devices. Use it only for physical-size features such as drag thresholds, with a fallback of about 160 dpi.

## Sources

- [Screen.orientation](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/screen/orientation.md)
- [TouchScreenKeyboard.area](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/touchscreenkeyboard/area.md)
- [Application.targetFrameRate](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/application/targetframerate.md)
- [Android Player Settings](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/android/getting-started/class-player-settings.md)
- [Input System UI support](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.11/manual/UISupport.html)
- The Input System Back binding and the keyboard-height estimate come from forum and issue-tracker reports and are unverified.
