# Contributing guide for agents

This repo is a collection of Agent Skills for Unity game development. `skills/<name>/SKILL.md` is the only source of truth. Claude Code (`.claude-plugin/`), Gemini CLI (`gemini-extension.json`) and `npx skills` all read the same folders. Never create per-agent copies.

## Rules for a skill

- Frontmatter has only `name`, `description`, `license`, `compatibility` and `metadata`. `name` equals the folder name.
- `description`: what it does, then "Use when …" with the user's own trigger words, then "Not for … (other-skill)". Keep it under 450 characters. It is loaded in every session.
- Keep the body under 8 KB. Detail goes to `references/*.md`, one level deep, each with a `## Contents` section if it runs over 100 lines.
- Each rule cites an official source (Unity docs for the version, Apple HIG, Android docs). Mark anything unverified.
- Write C# for Unity 6. Note 2022.3 differences only where an API changed.
- State the target behaviour, and keep prohibitions for real guardrails.

## Check before you commit

```bash
python3 scripts/validate_skills.py
```
