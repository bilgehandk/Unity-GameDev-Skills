# Controls feel

Responsive controls matter more than any effect.

**Unverified:** every number below is a common-practice starting value from platformer design talks and postmortems, not from an official source. Tune it in playtests. The API calls are from the [Input System](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.18/manual/Workflows.html) and [Time](https://docs.unity.com/en-us/engine/current/script-reference/unityengine/time.md) docs.

## Coyote time and jump buffer

- **Coyote time** (about 0.1 s): the player can still jump just after walking off a ledge.
- **Jump buffer** (about 0.1–0.15 s): a jump pressed just before landing still fires on landing.

```csharp
[SerializeField] float coyoteTime = 0.1f, jumpBuffer = 0.12f;
float lastGroundedTime = -1f, lastJumpPressedTime = -1f;

void Update()
{
    if (isGrounded) lastGroundedTime = Time.time;
    if (jumpAction.WasPressedThisFrame()) lastJumpPressedTime = Time.time;

    if (Time.time - lastJumpPressedTime <= jumpBuffer && Time.time - lastGroundedTime <= coyoteTime)
    {
        jumpQueued = true;               // apply the velocity in FixedUpdate
        lastJumpPressedTime = lastGroundedTime = -1f;
    }
}
```

## Variable jump height

When the player releases jump while rising, multiply the upward velocity by about 0.5. Use stronger gravity when falling than when rising (about 1.5–2.5×) so jumps feel snappy, not floaty.

## Acceleration

Reach top speed in about 0.05–0.15 s and stop faster than you start. Instant movement feels robotic, and slow movement feels icy unless the game is set on ice. Use an `AnimationCurve` or `Mathf.MoveTowards` on velocity.

## Latency

- Read input in `Update` and apply physics in `FixedUpdate`. A press must never be lost between the two, so queue it in a flag.
- Show the response (animation, sound) on the frame of the press, even if the physics result comes a step later.
- Use the Input System's `WasPressedThisFrame`/`WasReleasedThisFrame` on cached `InputAction`s.
