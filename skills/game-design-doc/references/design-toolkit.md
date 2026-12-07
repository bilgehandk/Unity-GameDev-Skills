# Design toolkit

## Contents

- [MDA](#mda)
- [Pillars](#pillars)
- [MoSCoW scope](#moscow-scope)
- [Economy](#economy)
- [Difficulty curve](#difficulty-curve)
- [Vertical slice](#vertical-slice)
- [Playtesting](#playtesting)
- [Sources](#sources)

## MDA

Mechanics (rules and actions) produce Dynamics (behaviour while playing), which produce Aesthetics (what the player feels). Designers build from mechanics outward, while players experience aesthetics first. Pick one or two target aesthetics and judge each mechanic by whether it serves them: Sensation, Fantasy, Narrative, Challenge, Fellowship, Discovery, Expression, Submission.

## Pillars

Three or fewer short statements that a feature must support ("Every run feels different", "One thumb, no tutorial"). A pillar is useful only if it can reject a feature. Check every new request against them.

## MoSCoW scope

- **Must**: the game doesn't work without it.
- **Should**: important, but the loop survives without it.
- **Could**: nice to have if time is left.
- **Won't (this time)**: write it down on purpose, so it doesn't creep back in.

A first playable needs only the Musts. A jam game needs fewer Musts than you think.

## Economy

- Each currency or resource has at least one **source** (how it's earned) and one **sink** (how it's spent).
- Write the expected net flow per session. An economy where sources exceed sinks inflates, and the reverse means players stall.
- Tie upgrades to the core loop, so spending makes the next loop feel different.
- Keep tuning numbers in data (ScriptableObjects or a spreadsheet), not in code. See `unity-project-architecture`.

## Difficulty curve

Use a sawtooth: ramp the challenge up, give a relief beat, then introduce **one** new element at a time. Teach each mechanic in a safe space before testing it under pressure. Use playtest data, such as where players die or quit, to place the steps.

## Vertical slice

One level or one complete session with final-quality art, audio and game feel, running on the target device. It proves the game is fun and shows the real production cost per level. Build it only after the core loop plays well with placeholder art.

## Playtesting

- Test early with people who haven't seen the game. Watch without helping, and write down where they hesitate, get lost or quit.
- Ask open questions afterwards ("What was the goal?", "What was frustrating?"). Measure where you can: time to first failure, session length, retry rate.
- Change one thing per test round, so you know what helped.

## Sources

- [Unity: one-page game design document](https://unity.com/blog/one-page-game-design-document): the one-page rule, MoSCoW, "done means", milestones
- Hunicke, LeBlanc, Zubek, "MDA: A Formal Approach to Game Design and Game Research" (AAAI 2004), summarised at [Wikipedia: MDA framework](https://en.wikipedia.org/wiki/MDA_framework)
- Pillars, the economy, the sawtooth curve and the playtest practices are common industry practice, not from a single official source.
