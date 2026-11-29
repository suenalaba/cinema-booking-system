"""Structural self-check for OpenSpec spec files (stand-in for `openspec validate --strict`, D-012/D-018).

Checks in-flight delta files (openspec/changes/<id>/specs/*/spec.md) and archived current-truth specs
(openspec/specs/*/spec.md, which must have exactly the sections Purpose and Requirements, D-036).

Usage: python3 tools/check_openspec.py      Exit code 0 if every check passes.
Checks: allowed `##` sections only; every requirement has SHALL/MUST and >= 1 scenario; every scenario has WHEN and
THEN; requirement names unique across capabilities; no HTML comments (normative text must live in requirements).
"""
import glob, os, re, sys

ALLOWED = {"ADDED Requirements", "MODIFIED Requirements", "REMOVED Requirements", "RENAMED Requirements"}
root = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..")
CURRENT = ["Purpose", "Requirements"]
ok, seen = True, {}
deltas = sorted(glob.glob(os.path.join(root, "openspec", "changes", "*", "specs", "*", "spec.md")))
current = sorted(glob.glob(os.path.join(root, "openspec", "specs", "*", "spec.md")))
for path in deltas + current:
    rel = os.path.relpath(path, root)
    text = open(path, encoding="utf-8").read()
    is_current = path in current
    if "<!--" in text:
        print(f"{rel}: contains an HTML comment"); ok = False
    headers = re.findall(r"^## (.+)$", text, re.M)
    if is_current:
        cap = os.path.basename(os.path.dirname(path))
        if not text.startswith(f"# {cap} Specification\n") or headers != CURRENT:
            print(f"{rel}: must start with '# {cap} Specification' and have sections {CURRENT}"); ok = False
    else:
        for header in headers:
            if header not in ALLOWED:
                print(f"{rel}: disallowed section '{header}'"); ok = False
    for block in re.split(r"^### Requirement: ", text, flags=re.M)[1:]:
        name = block.splitlines()[0].strip()
        key = (name, is_current)
        if key in seen:
            print(f"{rel}: duplicate requirement name '{name}' (also in {seen[key]})"); ok = False
        seen[key] = rel
        if not re.search(r"\b(SHALL|MUST)\b", block.split("#### Scenario:")[0]):
            print(f"{rel}: '{name}' has no SHALL/MUST"); ok = False
        scenarios = re.split(r"^#### Scenario: ", block, flags=re.M)[1:]
        if not scenarios:
            print(f"{rel}: '{name}' has no scenario"); ok = False
        for s in scenarios:
            if "**WHEN**" not in s or "**THEN**" not in s:
                print(f"{rel}: '{name}' scenario '{s.splitlines()[0]}' lacks WHEN/THEN"); ok = False
n_cur = sum(1 for k in seen if k[1])
print(f"{len(seen) - n_cur} delta + {n_cur} current requirements checked: {'OK' if ok else 'FAIL'}")
sys.exit(0 if ok else 1)
