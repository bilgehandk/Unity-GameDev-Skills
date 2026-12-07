# Trigger evals

Each skill has `evals/<skill>.json`:

```json
{
  "skill": "unity-safe-area",
  "should_trigger": ["The pause button is hidden under the notch", "..."],
  "should_not_trigger": [
    { "prompt": "Buttons are hard to tap", "route_to": "unity-mobile-ui" },
    { "prompt": "CSS env(safe-area-inset-top) not working", "route_to": null }
  ]
}
```

- `should_trigger`: at least 10 prompts in the user's own words, including a couple in Turkish, that must load this skill.
- `should_not_trigger`: at least 10 near misses. `route_to` names the skill that should load instead, or `null` when no skill in this repo applies.
- `python3 scripts/validate_skills.py` checks the format, the counts, that `route_to` names a real skill, and that no prompt is claimed by two skills.

## Running them

The evals measure the description, which is the only part of a skill an agent sees before deciding to load it. Run every prompt in a fresh session with all skills installed, and record which skill (if any) loaded.

With Claude Code, for example:

```bash
claude -p "The pause button is hidden under the notch" --output-format stream-json --verbose \
  | grep -o '"skill":"[^"]*"' | head -1
```

Install the skills into the session first (`npx skills add bilgehandk/Unity-GameDev-Skills -a claude-code` in a scratch project). Other agents expose skill loading differently: check their logs for which `SKILL.md` was read.

Score each skill:

- **Recall** = should-trigger prompts that loaded this skill / all should-trigger prompts.
- **Precision** = near misses that did **not** load this skill / all near misses, and for those with `route_to`, how many loaded the named skill.

Run the set three times; models aren't deterministic. When you change a description, run that skill's file and the files of every skill named in its "Not for" before and after, and keep the change only if neither score drops.

To compare with a baseline, run the should-trigger prompts once with the skill removed and check that the answers with the skill follow its procedure and final report.
