---
name: unity-game-feel
description: "Adds juice and game feel in Unity: hit stop with Time.timeScale and unscaled time, Cinemachine 3 impulse screen shake, squash and stretch, tweens and easing, particles, audio pitch variation, haptics, coyote time and input buffering, with accessibility toggles. Use when the game feels flat, stiff, floaty or unresponsive, or when adding impact and feedback to actions. Not for frame-rate problems (unity-performance-profiling)."
license: MIT
compatibility: Unity 6 (6000.0+); Cinemachine 3.x (namespace Unity.Cinemachine). Works from files alone.
metadata:
  version: "1.0.0"
  unity: "6000.0+"
---

# Game feel and juice

## Important

- **Juice** is feedback added on top of a working mechanic: motion, sound, particles, camera and haptics that react to the player within the same frame. Juice can't fix a broken mechanic, so check that the core loop works first.
- Layer feedback per event: one event gets 3–5 small responses at once (sound + particles + a scale punch + a light shake), not one big one.
- Scale feedback with importance. Small hits get small feedback, and big moments get the full stack.
- Every shake, flash and vibration goes through a settings multiplier the player can set to 0 (see [feedback.md](references/feedback.md#accessibility)).
- Match the project: reuse its tween library (DOTween, PrimeTween, LitMotion) and its Cinemachine version before you add a dependency.

## Full topic map

- [Feedback](references/feedback.md): hit stop, screen shake with Cinemachine Impulse, squash and stretch, tweens, particles, audio, haptics, accessibility.
- [Controls feel](references/controls-feel.md): coyote time, jump buffering, acceleration curves, input latency.
- [Feedback.cs](scripts/Feedback.cs): a zero-dependency helper for hit stop, scale punch and pitch-varied sounds, with a global intensity setting.

## Procedure

1. **List events.** Ask, or read the code to find, the moments that need feedback: hit, kill, pickup, jump, land, button press, level complete, damage taken.
2. **Plan.** For each event, write one line with its layers and strength, for example: `Enemy hit: 60 ms hit stop, white flash 0.05 s, impulse 0.3, hit SFX pitch 0.9–1.1, 6 spark particles`.
3. **Implement** the cheap layers first: sound, particles, scale punch, then hit stop, then camera shake, then haptics. Hook them to existing events, not to new checks in `Update`.
4. **Controls.** For platformers and action games, apply [controls-feel.md](references/controls-feel.md).
5. **Accessibility.** Add the intensity settings and check flashes against the limits in [feedback.md](references/feedback.md#accessibility).

## Final step

1. Zero Console errors (through a Unity MCP server or the Unity CLI if connected, otherwise ask the user).
2. Hit stop always ends, even when the object is destroyed during it, because it uses unscaled time and a `try`/`finally` or `OnDisable` reset.
3. With every intensity setting at 0, the game shows no shake, flashes or vibration.

## Final report

Write a table of event → layers added → tuning values. List the new settings, and any package you added with its reason.
