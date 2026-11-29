---
name: adversarial-review
description: Run an adversarial review of a spec/instruction file (before implementation) or of code against its spec (after implementation) in a separate sub-agent. Use whenever a spec, requirement, decision, prompt or instruction file is created or changed, and after every implementation step.
---

# Adversarial Review

Mandated by `CLAUDE.md` Rule 4. The review is always done by a **fresh sub-agent** that has not authored the
material, so its reading is not anchored on the author's intent. Pass it the file paths, not a summary or
your own conclusions.

## Modes

### Mode `spec` (before implementation)

Inputs: `test.md`, `CLAUDE.md`, and the spec/instruction files under review (plus `docs/decisions.md`,
`docs/open-questions.md`).

The reviewer must try to break the spec. Check for:

1. **Hidden assumptions** — anything stated as fact that is not in `test.md` and not in `docs/decisions.md`.
2. **Ambiguity** — any statement two competent engineers could implement differently (names, formats, ordering,
   edge cases, error messages, numeric limits, time zones, input validation).
3. **Gaps** — behaviour the brief implies but the spec does not cover (including failure paths).
4. **Contradictions** — between requirements, decisions, and the brief.
5. **Untestability** — requirements without objective acceptance criteria.
6. **Reproducibility risk** — places where an agent regenerating from the docs alone would produce different code.
7. **Brief compliance** — console-only, no external infrastructure, offline at runtime, all four deliverables.
8. **Decision documentation** (D-023) — every `D-NNN` and `A-NN` touched by the material states a Why and a Trade-off
   that are specific and true (not boilerplate), and the decision review pack, if present, matches the decision log.

### Mode `implementation` (after implementation)

Inputs: everything from `spec` mode plus the source tree and tests. Use a different sub-agent from any earlier
review.

Check for:

1. Each requirement ID → is it implemented, and is there a test proving it? Produce a traceability table.
2. Behaviour present in code that is NOT in the spec (scope creep or undocumented assumptions).
3. Correctness bugs, especially the no-double-booking guarantee under concurrency.
4. Error handling, input validation, idiomatic style, architecture.
5. Build/run instructions actually work from a clean checkout; tests pass.
6. Offline/no-infrastructure compliance.

## Severity (D-010)

- **blocker**: would make the implementation wrong or unbuildable, violates the brief, or lets two agents diverge
  on observable behaviour.
- **major**: a gap or ambiguity that affects observable behaviour, tests or reproducibility in a limited area.
- **minor**: wording or consistency, with no behavioural effect.

## Output format (both modes)

Save the report to `docs/reviews/YYYY-MM-DD-<mode>-<subject>-r<N>.md` (`<subject>` is a short kebab-case name of the
artefact, `<N>` is the review round). It contains:

- **Inputs:** each file reviewed with its `shasum -a 256` hash.
- **Findings table:** `ID (F-NN, restarting per report) | Severity | Location (file:line or req ID) | Finding | Suggested fix or question`.
- One section per check listed in the mode. Write "None found" when a check produced nothing.
- For every assumption (`A-NN`) you disagree with: give your counter-position and reasoning, so an arbiter can
  compare the two.
- **Verdict:** `PASS` (no blocker or major findings) or `FAIL`. The only items that don't count against a draft are
  questions formally escalated to the owner in `docs/open-questions.md`.
- **Triage:** an empty section headed `## Triage`. The authoring agent fills it in afterwards, accepting or rebutting
  each finding.
- `implementation` mode only: run the build and tests yourself and attach the command output.

## After the review (main agent, per CLAUDE.md Rule 1 and D-008/D-010)

1. For each finding, the authoring agent either accepts it (and fixes it) or rebuts it in writing in the report's
   triage section.
2. Re-review in a new round with a fresh sub-agent, up to 3 rounds.
3. When a disagreement remains, spawn a fresh **arbiter** sub-agent. Give it both positions verbatim plus the
   relevant files. Its decision is recorded as a `D-NNN`.
4. Only if the arbiter can't decide does the question go to the owner: one question at a time, in plain text.
5. Mechanical fixes (typos, cross-references) can be applied without re-review, but list them in the next review's
   inputs.

Note: `docs/reviews/2026-11-28-spec-initial-drafts.md` predates the naming rule (legacy name).

## Reviewer prompt template

> You are an adversarial reviewer. You did not write this material and must try to break it. Read
> `.claude/skills/adversarial-review/SKILL.md` and follow mode `<mode>` exactly. Inputs: `test.md`, `CLAUDE.md`,
> `docs/decisions.md`, `docs/open-questions.md`, `<artefacts>`. Edit nothing except your report under `docs/reviews/`.
> Return the report path, the verdict and the findings table.
