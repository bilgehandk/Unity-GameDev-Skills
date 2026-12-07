# Display

## Contents

- [Window modes](#window-modes)
- [Resolutions and refresh rates](#resolutions-and-refresh-rates)
- [Vsync and frame cap](#vsync-and-frame-cap)
- [Multiple monitors](#multiple-monitors)
- [Aspect ratios](#aspect-ratios)
- [Focus, background and cursor](#focus-background-and-cursor)
- [Steam Deck](#steam-deck)
- [Test matrix](#test-matrix)
- [Sources](#sources)

## Window modes

| `FullScreenMode` | Platforms | Notes |
|---|---|---|
| `FullScreenWindow` | All | Borderless window at the desktop resolution. Unity renders at the chosen resolution and scales it to fill. The best default: fast alt-tab, works with overlays |
| `ExclusiveFullScreen` | Windows only | Changes the OS display mode to the chosen resolution and refresh rate |
| `MaximizedWindow` | macOS | A maximized window. On Windows it acts like Fullscreen Window |
| `Windowed` | All | Resizable when Player Settings → Resolution → Resizable Window is on |

Hide modes the current platform doesn't support. Player Settings sets the mode at first launch; after that, apply the saved one.

## Resolutions and refresh rates

- `Screen.resolutions` lists every mode the monitor reports, with one entry per refresh rate. Build the resolution list from unique `width × height` pairs, and the refresh list from the entries that match the chosen pair.
- Since 2022.2, refresh rates are `RefreshRate` ratios (`refreshRateRatio.value`), because 59.94 Hz is not 60 Hz. Compare and store the numerator and denominator, not a rounded int.
- Apply with `Screen.SetResolution(width, height, mode, refreshRate)`. The change happens at the end of the frame: read `Screen.width` and `Screen.height` on the next frame, not right after the call.
- In Windowed mode, the list is a list of window sizes. Cap it below the desktop size (`Screen.currentResolution` is the desktop mode) so the title bar stays on screen.
- Mark the native resolution ("Native" or "Recommended") and put it first.

## Vsync and frame cap

- `QualitySettings.vSyncCount = 1` syncs to every vertical blank. On desktop, `Application.targetFrameRate` is ignored while vsync is on.
- With vsync off, set `Application.targetFrameRate` to the player's cap (30, 60, 120, 144, or -1 for unlimited). Unlimited in menus wastes power and can cause coil whine: cap menus at the display rate or 60.
- Store vsync per quality level only if the project already does; otherwise make it a separate option that a preset doesn't change.

## Multiple monitors

- `Screen.GetDisplayLayout(list)` fills a list of `DisplayInfo` (name, size, refresh rate). Offer the names as a "Monitor" option.
- `Screen.MoveMainWindowTo(display, position)` moves the window and returns an `AsyncOperation`: wait for it before reading the new resolution list.
- `Screen.mainWindowDisplayInfo` is the current monitor. Save the monitor's name and fall back to the primary one if it's missing on the next launch.
- `Display.displays` is for multi-display rendering (extra cameras on extra monitors), which is a different feature.

## Aspect ratios

- Test 16:9, 16:10 (Steam Deck, many laptops), 21:9 and 32:9.
- Gameplay cameras: decide whether wider screens see more (Hor+, the usual PC choice) or get pillarboxed. Competitive games often cap the visible area.
- UI: anchor HUD to the edges, and keep important UI within a 16:9 safe column on 32:9, or make that an option. Canvas Scaler: Match Width Or Height with match 1 (height) for landscape games keeps text the same size on wider screens. See `unity-ui-from-reference`.

## Focus, background and cursor

- `Application.runInBackground` (Player Settings → Run In Background) keeps the game updating without focus. Without it, Unity pauses when the window loses focus.
- `OnApplicationFocus(false)`: pause single-player games, mute or lower audio, and release the cursor.
- `Cursor.lockState = CursorLockMode.Locked` for mouse-look; `Confined` to keep the cursor inside the window in strategy games. Unlock it in menus.

## Steam Deck

- The screen is 1280×800 (16:10) at 60 Hz. Make it a tested target: text sizes, 16:10 UI, and the default preset.
- It runs Windows builds through Proton, or native Linux builds. Test the one you ship.
- Players use the gamepad: every menu must work without a mouse (see `unity-input-rebinding` and `unity-game-accessibility`).
- Valve's Steam Deck compatibility review checks controller support, text legibility and default settings (verify the current criteria on Steamworks).

## Test matrix

| Case | Pass when |
|---|---|
| Each mode → each other mode | No black screen, correct size, mouse works |
| Unconfirmed change | Reverts after 15 s |
| Resolution at 125% and 150% Windows scaling | Window fits, UI crisp |
| Unplug the saved monitor, relaunch | Starts on the primary monitor |
| Alt-tab in each mode | Game pauses or keeps running as designed, no lost device |
| Restart | Every setting restored |

## Sources

- Unity Script Reference: [FullScreenMode](https://docs.unity3d.com/ScriptReference/FullScreenMode.html), [Screen.SetResolution](https://docs.unity3d.com/ScriptReference/Screen.SetResolution.html), [Screen.resolutions](https://docs.unity3d.com/ScriptReference/Screen-resolutions.html), [RefreshRate](https://docs.unity3d.com/ScriptReference/RefreshRate.html), [Screen.MoveMainWindowTo](https://docs.unity3d.com/ScriptReference/Screen.MoveMainWindowTo.html), [QualitySettings.vSyncCount](https://docs.unity3d.com/ScriptReference/QualitySettings-vSyncCount.html), [Application.targetFrameRate](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/application/targetframerate.md), [Cursor.lockState](https://docs.unity3d.com/ScriptReference/Cursor-lockState.html)
- Unity Manual: [Windows Player settings](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/windows/playersettings.md), [Linux Player settings](https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/linux/player-settings.md)
- [Steamworks: Steam Deck compatibility](https://partner.steamgames.com/doc/steamdeck/compat)
- The 15 s revert, the Hor+ choice and the test matrix are common practice.
