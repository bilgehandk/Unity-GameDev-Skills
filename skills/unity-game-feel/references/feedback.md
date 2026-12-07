# Feedback

## Contents

- [Hit stop](#hit-stop)
- [Screen shake (Cinemachine 3 Impulse)](#screen-shake-cinemachine-3-impulse)
- [Squash, stretch and punch](#squash-stretch-and-punch)
- [Tweens and easing](#tweens-and-easing)
- [Particles and flashes](#particles-and-flashes)
- [Audio](#audio)
- [Haptics](#haptics)
- [Accessibility](#accessibility)
- [Sources](#sources)

## Hit stop

Freeze or slow time for a moment on impact: about 2–6 frames (30–100 ms) for heavy hits, nothing for light ones. These values are common practice, so tune them by feel.

- Set `Time.timeScale = 0f` (or 0.05 for a slow-down), and time the hit stop with `Time.unscaledDeltaTime` or `WaitForSecondsRealtime`. With scaled time at 0, `WaitForSeconds` never resumes and `FixedUpdate` doesn't run.
- `timeScale` changes apply from the next frame. Restore the previous value, not a hard-coded 1, so you don't break pause menus. Don't start a hit stop while paused.
- UI, menus and the hit-stop timer itself must use unscaled time. Set Animators that must keep playing to `AnimatorUpdateMode.UnscaledTime`.
- For slow motion that keeps physics smooth, set `Time.fixedDeltaTime = baseFixedDelta * Time.timeScale`, and restore it afterwards.
- The bundled `Feedback.HitStop` does this safely.

## Screen shake (Cinemachine 3 Impulse)

Cinemachine 3 uses the namespace `Unity.Cinemachine`.

- Add `CinemachineImpulseSource` to the emitter (weapon, explosion). Set Impulse Shape (Recoil, Bump, Explosion, Rumble), Duration and Default Velocity.
- Add the `CinemachineImpulseListener` extension to the `CinemachineCamera`. Its **Gain** is your global shake setting, so set it from the player's option (0 turns shake off).
- Trigger with `source.GenerateImpulse()`, `GenerateImpulseWithForce(force)` or `GenerateImpulseWithVelocity(dir * force)`. Shake opposite to the direction of fire for recoil.
- For a 2D or orthographic camera, turn on Use 2D Distance.
- Without Cinemachine, shake a camera parent offset with a short decaying noise, never the camera's own Transform if anything else drives it.

## Squash, stretch and punch

- Keep the volume: when y scales by `s`, x (and z) scale by `1/s` (2D) or `1/√s` (3D).
- Jump: stretch on take-off (y 1.2), squash on landing (y 0.8), and ease back within about 0.15 s.
- UI and pickups: punch the scale to 1.15 and spring back. Animate a child visual, not the object with the collider or physics.

## Tweens and easing

- Ease out for things that arrive (UI entering, impacts settling), ease in for things that leave, and use back or elastic for playful UI.
- Libraries: PrimeTween and LitMotion (zero allocations), DOTween (mature, widely used). Without one, use an `AnimationCurve` and evaluate it in a coroutine or `Awaitable`.
- Kill tweens when their target is destroyed (each library has a link-to-GameObject option), so they don't run against destroyed objects.

## Particles and flashes

- Make short bursts on impact (6–20 particles, 0.2–0.5 s), pool them, and set the Particle System's Stop Action to Disable or Callback for the pool, not Destroy.
- Hit flash: set a `_FlashAmount` shader property for 1–3 frames through a `MaterialPropertyBlock` and a cached `Shader.PropertyToID`. Don't swap materials.

## Audio

- Vary the pitch (0.9–1.1) and volume on repeated sounds, and pick at random between 2 or 3 clips.
- Cap the number of the same sound playing at once (for example 4) so swarms don't clip.
- Play sound on the same frame as the visual. Audio that lags behind the visual feels wrong.

## Haptics

- `Handheld.Vibrate()` takes no parameters. The OS picks the duration, and you can't control intensity or pattern. Use it only as a fallback.
- Android: prefer `HapticFeedbackConstants` and the predefined `VibrationEffect` effects or composition primitives. Make clicks 10–20 ms. Avoid long buzzy one-shots. If only buzz is available, give no haptic for small taps.
- iOS: Core Haptics or `UIImpactFeedbackGenerator` through a native plugin or a haptics package.
- Match the strength to the event and sync it with the sound. Always add a toggle.

## Accessibility

- Add settings for **Screen shake** (0–100%), **Flashes** (on/off) and **Vibration** (on/off). Route every effect through them.
- Flashes: no more than 3 per second over 25% or more of the screen, and no flashing sequence longer than 5 s. Never call the game "epilepsy safe".
- These three settings belong in the game's accessibility options: see `unity-game-accessibility` (`GameAccessibilityOptions.cs`) for the full set and how consumers subscribe.

## Sources

- [Time.timeScale](https://docs.unity.com/en-us/engine/current/script-reference/unityengine/time/timescale.md), [Time.unscaledDeltaTime](https://docs.unity.com/en-us/engine/current/script-reference/unityengine/time/unscaleddeltatime.md)
- [CinemachineImpulseSource](https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/CinemachineImpulseSource.html), [CinemachineImpulseListener](https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/CinemachineImpulseListener.html)
- [Handheld.Vibrate](https://docs.unity.com/en-us/engine/current/script-reference/unityengine/handheld/vibrate.md), [Android haptics principles](https://developer.android.com/develop/ui/views/haptics/haptics-principles)
- [Game Accessibility Guidelines: flicker](https://gameaccessibilityguidelines.com/avoid-flickering-images-and-repetitive-patterns/)
- "Juice It or Lose It" (Jonasson & Purho, [GDC 2012](https://gdcvault.com/play/1016487/Juice-It-or-Lose)), "The Art of Screenshake" (Nijman, INDIGO 2013)
- The hit-stop lengths, squash values, particle counts and pitch ranges are common practice values. Tune them by feel.
