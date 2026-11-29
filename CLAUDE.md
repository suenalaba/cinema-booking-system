# CLAUDE.md — Project Rules (Cinema Seat Booking)

These rules apply to every agent (main or sub-agent) working in this repository, in every session. They come from
the owner's instructions, which are kept verbatim in `docs/prompts/00-owner-instructions.md` and logged in
`docs/decisions.md`. An owner decision always overrides an agent decision.

## Sources of truth

| Path | Role |
|---|---|
| `test.md` | The original brief. Read-only, never edit. |
| `openspec/project.md` | Project context, tech stack and its justification, conventions |
| `openspec/specs/<capability>/spec.md` | **Normative**, language-neutral behaviour (current truth, after archive) |
| `openspec/changes/<change-id>/` | In-flight change: `proposal.md`, `design.md`, `tasks.md`, `specs/` deltas |
| `openspec/changes/archive/YYYY-MM-DD-<change-id>/` | Archived changes. Their `design.md` and `tasks.md` remain the C# design and task record. |
| `conformance/` | Language-neutral conformance suite: cases (input, expected stdout, expected exit code) plus the runner. Part of the spec. |
| `docs/requirements.md` | Overview for the assessor: scope, assumptions `A-NN` with rationale, traceability index into the specs |
| `docs/decisions.md` | Decision log `D-NNN` (owner, process, tooling) and the index of `A-NN` assumptions |
| `docs/open-questions.md` | Questions escalated to the owner only |
| `docs/reviews/` | Adversarial review and arbitration reports |
| `docs/prompts/` | Verbatim owner instructions and implementation prompts, in order |
| `tools/` | Dev-time spec tooling: `check_openspec.py`, `generate_conformance_cases.py` (D-018) |
| `.claude/skills/` | Repeatable procedures: `openspec-workflow`, `adversarial-review` |

## Rule 1 — No silent assumptions: decide, review, escalate (D-008, D-011)

- Every gap in the brief is closed by an explicit, documented decision with rationale and trade-off. Nothing is
  assumed silently.
- The agent decides tooling and process questions itself, logging each as a `D-NNN` with reason and trade-off.
- The agent drafts requirement decisions as assumptions `A-NN` (in `docs/requirements.md`) and writes them as specs.
- Every spec or instruction then goes through adversarial review (Rule 4). Disagreements that remain after review go
  to a fresh, independent **arbiter** sub-agent.
- Only if the arbiter cannot decide is the owner asked. This should be rare. When asking, ask conversationally: one
  question at a time, in plain text, no multiple-choice dialogs or batch lists, with follow-ups until the answer is
  clear.

## Rule 2 — Document every decision

- **Every final decision** (owner, agent, arbiter) MUST record **Why** (the reason) and **Trade-off** (what is given
  up, and the alternatives rejected) (D-023).
- Owner, process and tooling decisions are `D-NNN` entries in `docs/decisions.md`. Each has: date, decided by,
  decision, Why, Trade-off, and what it affects.
- Requirement assumptions are `A-NN` entries in `docs/requirements.md` §Assumptions, with the columns Why,
  Trade-off and Alternatives rejected. `docs/decisions.md` indexes them.
- Arbiter rulings are recorded as a `D-NNN` with Why and Trade-off.
- Decisions are never edited silently. A change is a new entry that supersedes the old one, which is marked as
  superseded.
- Every owner message is appended verbatim to `docs/prompts/00-owner-instructions.md`.

## Rule 3 — Spec-driven and reproducible across languages (D-011)

- All behaviour is specified in OpenSpec format before it is implemented. Follow the `openspec-workflow` skill.
- Specs are **language-neutral**: no language, runtime or library terms. Pin everything that differs between
  languages explicitly: character sets, whitespace, case folding, string length, newline handling, integer
  overflow, date ranges, decoding errors, TTY detection, sort orders, exact output text.
- **Reproducibility definition:** any two implementations of the same specs, in any language, produce byte-identical
  stdout and identical exit codes for every input. This is verified by the `conformance/` suite, which every
  implementation must pass.
- Language-specific choices (C# project layout, type names, packages) live only in `openspec/project.md` and the
  change's `design.md`.

## Rule 4 — Adversarial review (mandatory, via sub-agent) (D-001, D-010)

- **Before implementation:** every new or changed spec or instruction file (including this file and the skills) is
  reviewed by a fresh sub-agent using the `adversarial-review` skill, mode `spec`.
- **After implementation:** a different, fresh sub-agent reviews the code against the specs, mode `implementation`.
- The authoring agent triages each finding (accept and fix, or rebut in writing). Re-review in a new round, at most
  3 rounds. Remaining disputes go to an arbiter sub-agent, and only then to the owner (Rule 1).
- Mechanical fixes (typos, cross-references) need no re-review but are listed in the next review's inputs.

## Rule 5 — Gates

- Before every owner approval gate, an **independent sub-agent** traces every requirement and constraint in `test.md`
  to the specs and reports whether each is fulfilled (`docs/reviews/<YYYY-MM-DD>-brief-compliance.md`, D-028). Gaps
  are fixed and re-reviewed before the owner is asked.
- At every owner approval gate, the agent presents a **decision review pack**,
  `docs/reviews/owner-decision-review-<YYYY-MM-DD>.md`. It lists every final decision made since the last approval
  (and on first use, all decisions), each with its decision, Why, Trade-off and the review/arbitration trail (D-023).
- Implementation of a change starts only after (a) its proposal, spec deltas, design, tasks and the conformance
  cases have **PASSED** spec review, **and** (b) the owner has **explicitly approved** the OpenSpec functional and
  non-functional requirements (D-016). Passing review alone is not enough: present the reviewed specs to the owner
  and wait for approval. Never infer approval.
- A change is archived (its deltas merged into `openspec/specs/`) only after implementation review PASSES and all
  tests and conformance cases pass.

## Rule 6 — These rules are themselves documented

- Any new process instruction from the owner is added to this file, and to a skill if it is a repeatable procedure,
  and logged in `docs/decisions.md`.
