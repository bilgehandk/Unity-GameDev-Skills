---
name: game-design-doc
description: "Turns a game idea into a one-page game design document before any code: concept, core loop verbs, win and lose conditions, MoSCoW scope, pillars, MDA aesthetics, economy sources and sinks, milestones and a playtest plan. Use when the user has a game idea, asks for a GDD, scope or core loop, wants to plan a prototype or vertical slice, or a project keeps growing without a goal. Not for project setup (unity-project-architecture)."
license: MIT
compatibility: Engine-agnostic design; milestones assume Unity 6. Any agent that reads Agent Skills.
metadata:
  version: "1.0.0"
---

# One-page game design document

## Important

- **One page.** If the game doesn't fit on one page, the scope is too big. Cut until it fits.
- **Core loop** means the 3–4 verbs the player repeats every minute (aim → shoot → collect → upgrade). Every feature must feed the loop or it goes to Won't-have.
- Ask, don't invent. Put unknowns to the user as short questions with your recommended answer, and write the document only after they answer.
- The document is a living file. Save it as `Docs/GDD.md` in the project (or where the user wants it) and update it when scope changes.

## Full topic map

- [GDD template](assets/GDD.md): the one-page template to fill in.
- [Design toolkit](references/design-toolkit.md): MDA, pillars, MoSCoW, economy, difficulty curve, vertical slice, playtesting.

## Procedure

1. **Questions.** Ask the user these, all in one message, with a recommended answer for each:
   1. The concept in one sentence: what does the player do and control?
   2. The core-loop verbs.
   3. The goal, plus the win and lose conditions.
   4. Platforms and input (touch, gamepad, mouse and keyboard).
   5. Art style and camera (2D pixel, 2D HD, 3D, and the view).
   6. Session length and audience.
   7. Monetization: premium, ads, IAP or none.
   8. Must-haves, and what is explicitly out.
   9. What does "done" mean? (a playable demo, a store release, a jam deadline)
2. **Fill in** [assets/GDD.md](assets/GDD.md) with the answers. Rank features with MoSCoW, and test each must-have by asking "what happens to the loop if it's missing?"
3. **Pillars.** Write up to three pillars that can veto features, and name the main MDA aesthetic (see [design-toolkit.md](references/design-toolkit.md)).
4. **Milestones.** Plan 3–4: core loop playable with placeholder art → vertical slice → content complete → release. Give each a "done means" checklist.
5. **Review** with the user. Cut anything that doesn't serve the loop or the pillars, and record what you cut under Won't-have.

## Final step

Check the document: it fits one page, the core loop is 3–4 verbs, every must-have traces to the loop, the win and lose conditions are testable, and each milestone has a checklist.

## Final report

Give the path of the GDD, the core loop in one line, the must-have count, the first milestone and its checklist. Then suggest `unity-project-architecture` as the next step.
