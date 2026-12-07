#!/usr/bin/env python3
"""Validate every skills/<name>/SKILL.md against the Agent Skills spec and this repo's token budget.

Checks: frontmatter parses; only spec keys; name matches folder and the spec's charset;
description 1-450 chars (spec allows 1024; this repo keeps it shorter); body <= 500 lines and <= 8 KB; every relative markdown link resolves;
reference files over 100 lines have a Contents section; every skill has evals/<name>.json with
at least 10 should-trigger and 10 should-not-trigger prompts whose route_to names a real skill. Standard library only.

Usage: python3 scripts/validate_skills.py [skills_dir]
"""
import json
import re
import sys
from pathlib import Path

SPEC_KEYS = {"name", "description", "license", "compatibility", "metadata", "allowed-tools"}
NAME_RE = re.compile(r"^[a-z0-9]+(-[a-z0-9]+)*$")
LINK_RE = re.compile(r"\]\(([^)#\s]+)(#[^)\s]*)?\)")
MAX_BODY_LINES = 500
MAX_BODY_BYTES = 8192
MAX_DESC_CHARS = 450
MIN_EVAL_PROMPTS = 10


def parse_frontmatter(text):
    m = re.match(r"^---\r?\n(.*?)\r?\n---\r?\n?(.*)$", text, re.S)
    if not m:
        return None, text
    data, current = {}, None
    for raw in m.group(1).splitlines():
        if not raw.strip() or raw.lstrip().startswith("#"):
            continue
        if raw.startswith((" ", "\t")):
            if current is None:
                raise ValueError(f"indented line without a parent key: {raw!r}")
            k, _, v = raw.strip().partition(":")
            data[current][k.strip()] = v.strip().strip('"\'')
            continue
        k, sep, v = raw.partition(":")
        if not sep:
            raise ValueError(f"not a key: value line: {raw!r}")
        k, v = k.strip(), v.strip()
        if v == "":
            data[k], current = {}, k
        else:
            data[k], current = v.strip('"\''), None
    return data, m.group(2)


def check_links(md_path, text, problems):
    for target, _ in LINK_RE.findall(text):
        if re.match(r"^[a-z]+:", target):
            continue
        if not (md_path.parent / target).exists():
            problems.append(f"{md_path}: broken link -> {target}")


def check_evals(evals_dir, names, problems):
    seen = {}
    for name in sorted(names):
        path = evals_dir / f"{name}.json"
        if not path.exists():
            problems.append(f"{path}: missing (every skill needs trigger evals)")
            continue
        try:
            data = json.loads(path.read_text(encoding="utf-8"))
        except ValueError as e:
            problems.append(f"{path}: invalid JSON: {e}")
            continue
        if data.get("skill") != name:
            problems.append(f"{path}: 'skill' must be {name!r}")
        pos, neg = data.get("should_trigger", []), data.get("should_not_trigger", [])
        if len(pos) < MIN_EVAL_PROMPTS or len(neg) < MIN_EVAL_PROMPTS:
            problems.append(f"{path}: needs >= {MIN_EVAL_PROMPTS} should_trigger and should_not_trigger prompts")
        for p in pos:
            if not isinstance(p, str) or not p.strip():
                problems.append(f"{path}: empty should_trigger prompt")
            elif p in seen:
                problems.append(f"{path}: {p!r} also triggers {seen[p]}")
            else:
                seen[p] = name
        for item in neg:
            route = item.get("route_to") if isinstance(item, dict) else "?"
            if not isinstance(item, dict) or not str(item.get("prompt", "")).strip():
                problems.append(f"{path}: should_not_trigger items need a prompt")
            elif route is not None and (route not in names or route == name):
                problems.append(f"{path}: route_to {route!r} is not another skill")
    for extra in sorted(p.stem for p in evals_dir.glob("*.json")):
        if extra not in names:
            problems.append(f"{evals_dir / extra}.json: no skill named {extra!r}")


def main():
    root = Path(sys.argv[1] if len(sys.argv) > 1 else "skills")
    problems, count = [], 0
    for skill_dir in sorted(p for p in root.iterdir() if p.is_dir()):
        skill = skill_dir / "SKILL.md"
        if not skill.exists():
            problems.append(f"{skill}: missing")
            continue
        count += 1
        text = skill.read_text(encoding="utf-8")
        try:
            fm, body = parse_frontmatter(text)
        except ValueError as e:
            problems.append(f"{skill}: {e}")
            continue
        if fm is None:
            problems.append(f"{skill}: no frontmatter")
            continue
        extra = set(fm) - SPEC_KEYS
        if extra:
            problems.append(f"{skill}: non-spec keys {sorted(extra)}")
        name = fm.get("name", "")
        if name != skill_dir.name or not NAME_RE.match(name) or len(name) > 64:
            problems.append(f"{skill}: name {name!r} must match folder and [a-z0-9-], <= 64 chars")
        desc = fm.get("description", "")
        if not isinstance(desc, str) or not 1 <= len(desc) <= MAX_DESC_CHARS:
            problems.append(f"{skill}: description must be 1-{MAX_DESC_CHARS} chars (is {len(desc)})")
        if body.count("\n") > MAX_BODY_LINES:
            problems.append(f"{skill}: body over {MAX_BODY_LINES} lines")
        if len(body.encode("utf-8")) > MAX_BODY_BYTES:
            problems.append(f"{skill}: body {len(body.encode('utf-8'))} bytes > {MAX_BODY_BYTES}; move detail to references/")
        check_links(skill, body, problems)
        for ref in sorted(skill_dir.rglob("*.md")):
            if ref == skill:
                continue
            rtext = ref.read_text(encoding="utf-8")
            check_links(ref, rtext, problems)
            if rtext.count("\n") > 100 and "## Contents" not in rtext:
                problems.append(f"{ref}: over 100 lines without a '## Contents' section")
    evals_dir = root.parent / "evals"
    if evals_dir.is_dir():
        check_evals(evals_dir, {p.name for p in root.iterdir() if p.is_dir()}, problems)
    if problems:
        print(f"{len(problems)} problem(s) in {count} skill(s):", file=sys.stderr)
        for p in problems:
            print(f"  {p}", file=sys.stderr)
        return 1
    print(f"{count} skills OK")
    return 0


if __name__ == "__main__":
    sys.exit(main())
