# Decision Log

Format (since D-023): each entry has an ID, date, who decided, decision, **Why**, **Trade-off** (including
alternatives rejected), and Affects. Entries D-001 to D-022 got their Why and Trade-off later, in D-024; their Affects
are listed in D-026. Superseded entries stay in place and are marked as superseded with a pointer.
Reasons written as "agent's understanding" were not stated by the owner.

---

## D-001 — Project working process

- **Date:** 2026-11-28
- **Decided by:** Project owner (instruction given at project start)
- **Decision:**
  1. Never make assumptions. Clarify anything uncertain with the owner first.
  2. Document every decision in a Markdown file (this log).
  3. Reproducibility (verbatim): "Eventually, from a given set of prompts together with instructions, the exact same set of code needs to be generated."
  4. Before implementation, a sub-agent performs an adversarial review of every spec/instruction generated.
  5. After implementation, another sub-agent performs an adversarial review.
  6. These process instructions are documented in a Markdown file or skill and used for the whole project.
- **Rationale / alternatives:** not stated by owner.
- **Recorded in:** `CLAUDE.md` (rules), `.claude/skills/adversarial-review/SKILL.md` (review procedure).
- **Affects:** all work.

## D-002 — Questions are asked in plain text

- **Date:** 2026-11-28
- **Decided by:** Project owner (rejected the multiple-choice question dialog and re-issued the request)
- **Decision:** Clarifying questions are asked as plain text in the conversation and tracked in
  `docs/open-questions.md`.
- **Update 2026-11-28 (owner):** "Ask each question interactively, I'll answer, clarify so on and forth like a
  conversation." Questions are asked one at a time, with follow-ups until each is resolved. Recorded in CLAUDE.md Rule 1.

## D-003 — (withdrawn)

- Originally a proposed documentation layout. Withdrawn because proposals do not belong in this log. Superseded by
  D-011/D-013.

## D-004 — Language and runtime: C# on .NET 10 (Q-070, partial)

- **Date:** 2026-11-28
- **Decided by:** Project owner
- **Decision:** C# on .NET 10.
- **Rationale (owner):** ".NET 10 because it's the LTS" (Long-Term Support release).
- **Alternatives considered:** Python 3.12, Java 21, TypeScript/Node 20, Go (offered by the agent).
- **Still open (at the time):** SDK pin and test framework. Later resolved by D-005, D-007 and D-009.
- **Observation:** The `dotnet` CLI is not currently installed on the development machine.
- **Affects:** NFR-6, Q-127 (justification text), Q-134.

## D-005 — Test framework: xUnit (Q-070, partial)

- **Date:** 2026-11-28
- **Decided by:** Project owner
- **Decision:** xUnit.
- **Rationale:** not stated by owner.
- **Alternatives considered:** NUnit, MSTest.
- **Still open (at the time):** xUnit version and assertion library. Later resolved by D-006 and D-007.
- **Affects:** NFR-6, Q-071.

## D-006 — Assertions: xUnit built-in `Assert` only (Q-070, partial)

- **Date:** 2026-11-28
- **Decided by:** Agent, on authority delegated by the owner for this item only. Owner's words: "You can make this
  decision. The library used should be one where the AI interprets the best."
- **Decision:** Use xUnit's built-in `Assert` class only. No third-party assertion library.
- **Rationale:** Against the owner's criterion (the option an AI agent interprets and generates most reliably):
  1. xUnit `Assert` is the most widely used assertion style in public .NET code. Agents produce it most
     consistently and with the fewest API mistakes.
  2. Fewer dependencies give a coding agent fewer choices to make, which helps reproducibility (Rule 3).
  3. No licence risk. FluentAssertions v8+ uses a commercial licence.
- **Alternatives considered:** Shouldly (readable, but less common, so more variance in what agents generate),
  FluentAssertions (licence concern).
- **Affects:** NFR-6.

## D-007 — xUnit major version: v2 (Q-070, partial)

- **Date:** 2026-11-28
- **Decided by:** Project owner
- **Decision:** xUnit v2 (packages `xunit`, `xunit.runner.visualstudio`). The exact package versions get pinned later
  (see Q-134).
- **Rationale:** not stated by owner. The agent noted v2 has far more public examples, so agents generate it more
  reliably.
- **Alternatives considered:** xUnit v3.
- **Affects:** NFR-6.

## D-008 — Delegated decision-making model (supersedes D-001 item 1 and the one-question-at-a-time default in D-002)

- **Date:** 2026-11-28
- **Decided by:** Project owner. Verbatim: "Make minor tooling choices on your own, documenting the reason for your
  choice and trade-off. As for every other question, regarding functional and non-functional requirement. You can
  first come up with them, documenting you assumptions. Then spin a subagent to adversarially review the
  requirement specs. Only ask for clarifications from me, in the event where both agent and sub-agent cannot reach
  a decision. This should be a rare case. Harness a 3rd independent agent whenever necessary."
- **Decision:** The agent decides minor tooling. The agent drafts requirement decisions as documented assumptions,
  and a sub-agent reviews them adversarially. A third arbiter agent settles deadlocks. The owner is asked only when
  the deadlock still stands, one question at a time (D-002 still governs *how* to ask).
- **Interpretation (agent):** The owner's message lists two categories, tooling and requirements. Process questions
  about instructions and the review skill (Q-140 to Q-145) were not named. The agent treats them under the same
  delegated model, since they are of the same kind ("minor" process mechanics), and flags this to the owner for
  possible override.
- **Recorded in:** CLAUDE.md Rule 1.

## D-009 — Minor tooling choices (agent, under D-008)

- **Date:** 2026-11-28
- **Decided by:** Agent (delegated by the owner in D-008). Each choice states its reason and trade-off. The owner may
  override any of them.

| Item | Choice | Reason | Trade-off |
|---|---|---|---|
| SDK pin | `global.json` → `"version": "10.0.100"`, `"rollForward": "latestFeature"` | Pins .NET 10 but accepts any newer 10.0.x patch/feature band, so builds don't fail on a slightly different install | Different patch bands could in theory change analyzer warnings. Mitigated by keeping default analysis level. |
| Solution format | Classic `CinemaBooking.sln` (created with `dotnet new sln --format sln`) | Far more common in public code than `.slnx`, so agents handle it most reliably | `.slnx` is the .NET 10 default. We give that up. |
| Projects | `src/CinemaBooking.Core` (class library), `src/CinemaBooking.Cli` (console exe), `tests/CinemaBooking.Tests` (xUnit) | Separates domain and service logic from console I/O (NFR-7). This is the conventional src/tests split. | One more project than a single-project design |
| Shared build settings | `Directory.Build.props`: `TargetFramework=net10.0`, `Nullable=enable`, `ImplicitUsings=enable`, `TreatWarningsAsErrors=true`, `RestorePackagesWithLockFile=true` | One place for settings. Lockfiles pin transitive packages (reproducibility). | Lockfiles must be regenerated when packages change |
| Test packages | `Microsoft.NET.Test.Sdk` 17.12.0, `xunit` 2.9.3, `xunit.runner.visualstudio` 2.8.2 | Last stable xUnit v2 line (D-007). Widely used versions. | Not the newest runner (3.x). Chosen for familiarity. |
| Coverage tool | None | No numeric coverage target (NFR-6) | No coverage report |
| Analyzers | Built-in .NET SDK analyzers at default level | Stable across SDK patches. No extra package. | Fewer rules than `latest-recommended` |
| Formatter | `dotnet format` with a repo `.editorconfig` (standard .NET conventions: 4-space indent, file-scoped namespaces, `var` when type is apparent) | Built into the SDK. No extra tool. | Less opinionated than third-party formatters |
| Version control | `git init` at the start of implementation. Commits only when the owner asks. | Needed for "clean checkout" checks and submission | Work stays uncommitted until the owner asks, so there is no history to roll back to between steps |

## D-010 — Process mechanics (agent, under D-008; resolves review findings F-04, F-41 to F-57)

- **Date:** 2026-11-28
- **Decided by:** Agent. Flagged to the owner because process questions were not explicitly named in D-008.
- **Decisions:**
  1. **Severity:**
     - *blocker* = would make the implementation wrong or unbuildable, violates the brief, or lets two agents
       diverge on observable behaviour.
     - *major* = a gap or ambiguity that affects observable behaviour, tests or reproducibility in a limited area.
     - *minor* = wording or consistency with no behavioural effect.
  2. **Verdict:** PASS means no open blocker or major findings. Items already listed in `docs/open-questions.md`
     don't count against a draft.
  3. **Review loop:** at most 3 author↔reviewer rounds per artefact. A disagreement left after that goes to a fresh
     arbiter sub-agent, given both positions verbatim. If the arbiter can't decide, the question goes to the owner.
     Mechanical fixes don't need re-review but must be listed in the next review's inputs.
  4. Changes to `CLAUDE.md` and to skills are spec-reviewed like any other instruction.
  5. **Report naming:** `docs/reviews/YYYY-MM-DD-<mode>-<subject>-r<N>.md`. Finding IDs `F-NN` restart in each
     report. Each report lists the files it reviewed, with their `shasum -a 256` hashes.
  6. **Prompts:** owner messages are saved verbatim in `docs/prompts/00-owner-instructions.md`. Prompts used to drive
     implementation go in `docs/prompts/NN-<name>.md`, in order of use.
  7. **Reproduction target:** Claude Code with model `claude-opus-5-5`.
  8. **Detail boundary:** the spec (`requirements.md` and `design.md`) fixes all observable behaviour, the project
     layout, public type and member names, and the test list. Private implementation details are the implementing
     agent's choice but must not add observable behaviour.
  9. **Gate:** implementation starts only after `requirements.md` and `design.md` both PASS spec review.

## D-011 — Process delegated; OpenSpec format; cross-language reproducibility (owner)

- **Date:** 2026-11-28
- **Decided by:** Project owner. Verbatim: "You can decide on process questions as well. However, everything needs to
  be spec (like in openspec) and reproducible. Reproducible in the sense that, for the same specs, if coded in a
  different language (e.g. python) the functionality should be exactly the same."
- **Decisions:**
  1. The agent may decide process questions under the D-008 model. This confirms the interpretation in D-008 and
     D-010.
  2. All behaviour is specified in the **OpenSpec** format and workflow (https://github.com/Fission-AI/OpenSpec, MIT
     licence, attributed):
     - `openspec/specs/<capability>/spec.md` holds the current truth.
     - `openspec/changes/<change-id>/` holds `proposal.md`, `design.md`, `tasks.md` and spec deltas
       (`## ADDED|MODIFIED|REMOVED|RENAMED Requirements`).
     - `### Requirement:` headings carry SHALL/MUST text.
     - `#### Scenario:` headings carry **WHEN**/**THEN** bullets.
     - Completed changes are archived to `openspec/changes/archive/YYYY-MM-DD-<change-id>/`.
  3. Specs are **language-neutral**. They contain no C#, .NET or library-specific terms (e.g. no `PadRight`,
     `CultureInfo`, `Console.IsInputRedirected`, exception text). Anything that differs between languages (Unicode
     case folding, string length units, whitespace classes, newline handling, integer overflow, date range, UTF-8
     decoding errors, TTY detection) is pinned explicitly.
  4. **Reproducibility definition** (supersedes A-23): two implementations built from the same specs, in any
     languages, produce byte-identical stdout and identical exit codes for every input. This is verified by a
     language-neutral **conformance suite** (input file, expected stdout, expected exit code) that is part of the
     spec and runs against the built executable. C#-specific layout and type names live only in the
     language-specific design (`openspec/changes/<id>/design.md`) and project conventions (`openspec/project.md`).

## D-012 — OpenSpec tooling: format only, no CLI (agent, under D-008)

- **Date:** 2026-11-28
- **Decided by:** Agent
- **Decision:** Follow OpenSpec's directory layout and file formats by hand. Don't install the `@fission-ai/openspec`
  CLI.
- **Reason:** The CLI needs Node.js ≥ 22.20, and the machine has Node 18.17.1. Upgrading the developer's Node is an
  environment change outside this project. Structural validity (every requirement has SHALL/MUST and at least one
  scenario, delta headers are correct) is checked instead by the adversarial reviewer and by a small check script
  added during implementation.
- **Trade-off:** We lose `openspec validate --strict` and the CLI's archive automation. Format drift is possible but is
  mitigated by the review.

## D-013 — Arbitration ruling on requirements v0.2 disputes (arbiter sub-agent, under D-008/D-010)

- **Date:** 2026-11-28
- **Decided by:** Independent arbiter sub-agent. Full ruling: `docs/reviews/2026-11-28-arbitration-requirements-v0.2.md`.
- **Decisions:**
  1. **Concurrency (A-22 / F-13):** no console `simulate` command. The spec states plainly that the console is
     sequential and that the guarantee is proved at the service level. Every implementation must use explicit
     synchronisation (not rely on runtime properties such as a GIL) and must ship multi-threaded tests in its own
     test suite. The conformance suite does not replace them.
  2. **Cancel identity (A-14 / F-24):** no name check. The rationale is corrected: a check is possible but pointless,
     because `bookings` already shows names next to booking IDs and names are not unique. There is a single trusted
     operator.
  3. **Unique titles (A-06 / F-25):** kept. Comparison folds ASCII letters only. `add-movie` checks title, then
     duration, then duplicate.
  4. **[SUPERSEDED in part by D-023: arguments are no longer all rejected. `--file <path>` selects file mode, and other
     argument lists get the new invalid-arguments message.]** **Script then interactive (A-17/A-21 / F-26):** no script argument and no `run` command. Command-line arguments
     are **rejected**: the program prints `Error: Command-line arguments are not supported. Commands are read from
     standard input.` to stdout, with no banner, does not read stdin, and exits with code 2. This supersedes the
     F-12 triage ("ignored"). The README documents the workarounds `cat setup.txt - | app` and pasting setup lines
     at the prompt.
- **Reconciliation by author:** the arbiter's suggested conformance case "`Ébène` vs `ébène` accepted as different"
  assumed Unicode titles. Under the F-08 triage, titles are restricted to printable ASCII, so `Ébène` is rejected
  with the title error. The ruling's intent (no Unicode case folding) is fully met. This will be checked by the round 2
  review.

## D-014 — Conformance suite format and runner (agent, under D-008/D-011) [REVISED by D-025: cases run inside their directory]

- **Date:** 2026-11-28
- **Decided by:** Agent
- **Decision:**
  - Cases live in `conformance/cases/<NNN-name>/` with `input.txt` (raw bytes), `expected-stdout.txt` (exact bytes),
    `expected-exit-code.txt` and an optional `args.txt` (one argument per line).
  - The runner is a POSIX `sh` script, `conformance/run.sh <command...>`. It compares bytes with `cmp`.
  - The C# test suite also runs every case in-process (`ConformanceTests`).
  - The cases are generated from a script during spec authoring and are reviewed as part of the spec.
- **Reason:** language-neutral, no dependencies, works with any implementation's launch command.
- **Trade-off:** needs a POSIX shell (Git Bash or WSL on Windows). Interactive-prompt behaviour can't be covered,
  because the runner redirects stdin. That part is covered by each implementation's unit tests.

## D-015 — Requirements restructured into OpenSpec (agent, under D-011)

- **Date:** 2026-11-28
- **Decision:**
  - Normative behaviour moved from `docs/requirements.md` v0.2 into the change
    `openspec/changes/add-cinema-seat-booking/`, with capabilities console-session, hall, movies, showings, seat-map
    and booking.
  - `docs/requirements.md` v0.3 is now the assessor-facing overview and holds the assumptions table.
  - Review r1 findings and the D-013 arbitration are incorporated (see the triage in
    `docs/reviews/2026-11-28-spec-requirements-v0.2-r1.md`).
- **Assumptions index:** A-01 to A-22 and A-24 live in `docs/requirements.md` §5. A-23 was withdrawn (superseded by
  D-011).

## D-016 — Owner approval gate before implementation (owner)

- **Date:** 2026-11-28
- **Decided by:** Project owner. Verbatim: "only start implementation when i approve the openspec func and non-func
  requirements"
- **Decision:** Implementation (any source code, project scaffolding or `dotnet` setup) starts only after the owner
  explicitly approves the OpenSpec functional and non-functional requirements. This is in addition to the
  adversarial-review PASS gate in D-010 item 9. Approval is never inferred from silence, from sub-agent output, or
  from review verdicts.
- **Recorded in:** CLAUDE.md Rule 5.
- **Affects:** all implementation work.

## D-017 — Supersedes D-010 items 8 and 9 (agent)

- **Date:** 2026-11-28
- **Decision:**
  - D-010 item 8 (detail boundary) is superseded by D-011: the language-neutral specs and `conformance/` fix all
    observable behaviour, and the C# `design.md` fixes the layout, build files, public surface and test list.
  - D-010 item 9 (gate) is superseded by CLAUDE.md Rule 5 together with D-016: implementation needs a spec-review PASS
    **and** the owner's explicit approval.
  - D-010 item 5's report naming still applies. The legacy report name is noted in the skill.
- **Reason:** review r2 F-15. Under CLAUDE.md Rule 2, stale decisions are superseded explicitly.

## D-018 — Dev-time Python tools (agent, under D-008)

- **Date:** 2026-11-28
- **Decision:** two dev-time tools live in `tools/` and need python3 (already present on the dev machine):
  - `tools/check_openspec.py` is the structural spec check, standing in for `openspec validate --strict` (D-012);
  - `tools/generate_conformance_cases.py` is the single source of the conformance case files. Cases are never
    hand-edited.
  Neither is used at runtime or by the C# build.
- **Reason:** review r2 F-16. The check script and generator that D-012 and D-014 promised now exist in the repo, so
  they can be reproduced.
- **Trade-off:** spec maintenance needs python3. It's acceptable because it's dev-time only and doesn't affect the
  runtime constraints.

## D-019 — Review r2 triage outcome (agent)

- **Date:** 2026-11-28
- **Decision:** all 23 findings of `docs/reviews/2026-11-28-spec-openspec-add-cinema-seat-booking-r2.md` were
  accepted. For F-23 (the A-24 counter-position), the reviewer's first option was taken: keep ASCII and correct the
  rationale. There was no dispute, so no arbitration. Details are in the report's Triage section.

## D-020 — `InvariantGlobalization=true` (agent, tooling, supplements D-009)

- **Date:** 2026-11-28
- **Decision:** `Directory.Build.props` sets `<InvariantGlobalization>true</InvariantGlobalization>`.
- **Reason:** no output may depend on the machine's culture or ICU version (D-011). It also removes the ICU runtime
  dependency.
- **Trade-off:** culture-specific formatting isn't available. None is used.

## D-021 — Review r3 triage outcome and closing verification (agent, under D-010)

- **Date:** 2026-11-28
- **Decision:** all 11 findings of `docs/reviews/2026-11-28-spec-openspec-add-cinema-seat-booking-r3.md` were
  accepted, so there was no dispute and no arbitration.
  - F-01 took the reviewer's alternative: a closed or unwritable stdout is outside the contract. The fatal rule now
    covers input read failures (with a scenario and a C# test via `Program.Guard`).
  - Round 3 was the last full round allowed (D-010). Because the fixes include substantive changes (F-01's narrower
    contract, F-03's new case 017), a fresh sub-agent does a **focused verification** of the r3 triage: confirm each
    fix is applied correctly and introduces no new contradiction. This is not a new full review round.

## D-022 — Spec gate (review) passed; awaiting owner approval (agent)

- **Date:** 2026-11-28
- **Decision:** the r3 triage verification (`docs/reviews/2026-11-28-verify-r3-triage.md`) gave **PASS**. Its three
  minor notes (N-01 task order, N-02 a stale CinemaServiceTests sentence, N-03 the A-19 wording) were fixed
  mechanically. The spec-review half of the CLAUDE.md Rule 5 gate is met. Under D-016, implementation now waits for
  the owner's explicit approval of the OpenSpec functional and non-functional requirements.

## D-023 — Owner change requests: run modes, SGT, decision review (owner)

- **Date:** 2026-11-28
- **Decided by:** Project owner (at the approval gate; the requirements were **not** approved). Verbatim:
  "Can the program accept both interactive mode vs file mode? Let user have the option. Also, the showings of the
  movie time should be in SGT. Make it more explicit. Also, in the agent deliberaiton, every final decision shuld be
  documented with the why and trade off and presented for review."
- **Decisions:**
  1. The program offers the user a choice of **interactive mode** or **file mode**. This supersedes the part of
     D-013 item 4 / A-17 that rejected all command-line arguments. The details are agent decisions: A-17 (revised)
     and A-25.
  2. Showing times are in **Singapore Time (SGT)**, stated explicitly in input rules and output. The details are
     agent decisions in A-26.
  3. Every final decision (owner `D-NNN`, agent `D-NNN`, assumption `A-NN`, arbiter ruling) is documented with
     **Why** and **Trade-off**. The decisions are presented to the owner for review in a decision review pack
     (`docs/reviews/owner-decision-review-<date>.md`) at each approval gate.
- **Interpretation (agent, flagged):** "let user have the option" is implemented as a choice made at startup by
  command-line argument (none = interactive, `--file <path>` = file mode), not as a choice made inside a running
  session (review r4 F-10; this is flagged to the owner in the decision review pack).
- **Interpretation (agent, flagged):** "presented for review" is read as presented to the **owner**. Agent decisions
  already go through sub-agent adversarial review, and the request came at the owner approval gate.
- **Why:** the owner gave no reason. Agent's understanding: the owner wants control over, and visibility of, the
  choices made on their behalf. (Relabelled after review r5 F-03.)
- **Trade-off:** more documentation per decision and longer approval packs, in exchange for full transparency.

## D-024 — Why / Trade-off backfill for earlier decisions (agent, under D-023)

- **Date:** 2026-11-28
- **Decision:** the entries below lacked an explicit Why or Trade-off. This adds them; nothing else changes. For
  owner decisions, the Why quotes the owner's stated reason where one was given. Otherwise it is marked "Owner gave no
  reason; agent's understanding". All trade-offs are the agent's analysis. (Wording corrected after review r4 F-05/F-06.)
- **Why (of D-024 itself):** D-023 requires every final decision to carry Why and Trade-off, including older ones.
- **Trade-off:** reasons added after the fact are partly the agent's interpretation and may not match what the owner
  intended. The owner can correct them through the decision review pack.

| Entry | Why | Trade-off |
|---|---|---|
| D-001 process | Owner gave no reason. Agent's understanding: the brief assesses written assumptions and reproducibility, so every step must be traceable and independently checked. | Slower progress and more agent and token cost per step |
| D-002 asking style | Owner gave no reason. Agent's understanding: a batched list of about 25 questions was hard to answer, and one at a time lets each answer shape the next question. | Clarification takes more turns than a batched list |
| D-004 C# / .NET 10 | Owner: ".NET 10 because it's the LTS" | Requires installing the .NET SDK (not on this machine yet). More verbose than a scripting language. |
| D-005 xUnit | Owner gave no reason. Agent's understanding: the most common .NET framework, so agents generate it reliably. | NUnit's richer built-in constraint model and MSTest's first-party tooling are given up |
| D-006 built-in Assert | Owner's criterion: what AI generates most reliably. No dependency, no licence risk. | Less fluent failure messages than Shouldly |
| D-007 xUnit v2 | Owner gave no reason. Agent's understanding: v2 has far more public examples than v3, so agents generate it reliably. | Misses v3 features (standalone test executables, newer APIs) |
| D-008 delegation | Owner gave no reason. Agent's understanding: faster progress, with the owner involved only when agents can't converge. | The owner sees decisions later, and agent choices may not match owner preferences until reviewed (mitigated by the pack, D-023) |
| D-010 process mechanics | Consistent, comparable reviews with a stopping rule | The 3-round cap may end discussion early. Remaining issues go to the arbiter or a focused verification. |
| D-011 OpenSpec + cross-language | Owner gave no reason. Agent's understanding: a spec that is the single source of truth proves reproducibility independently of one language or agent run. | Large specification effort. Text restricted to ASCII. Each implementation must follow very exact rules. |
| D-013 arbitration | See the ruling (`docs/reviews/2026-11-28-arbitration-requirements-v0.2.md`): each item weighed determinism and scope against usability | No console concurrency demo, no cancel identity check, unique titles only. (Item 4 has been partly superseded by D-023.) |
| D-015 OpenSpec restructure | Required by D-011. It separates normative specs from the assessor overview. | Two documents to keep consistent (requirements.md and the specs) |
| D-016 owner approval gate | Owner gave no reason. Agent's understanding: the owner wants to validate scope before code is written. | Implementation waits for the owner. Review-passed specs may sit idle. |
| D-017 supersede D-010 items 8 and 9 | Keeps the log consistent (Rule 2) | Readers must follow supersede chains across entries |
| D-019 r2 triage | Every finding was valid and had a clear fix | Accepting everything grew the spec's size and strictness. Keeping ASCII (A-24) gave up the reviewer's code-point alternative. |
| D-021 focused verification beyond 3 rounds | Substantive fixes after the final round still need independent checking | One extra sub-agent run |
| D-022 spec gate status | Records that the review half of the gate was met | The three minor verification notes were fixed mechanically, without re-review |

## D-025 — Conformance runner runs each case inside its case directory (agent, revises D-014)

- **Date:** 2026-11-28
- **Decision:** `conformance/run.sh` runs each case with the case directory as its working directory. File-mode cases
  use relative paths (`--file script.txt`). The command given to the runner must therefore use absolute paths
  (`"$PWD/..."`). The in-process C# conformance test mirrors this by resolving file paths relative to the case
  directory, without changing the process's working directory.
- **Why:** file-mode error messages echo the path as given. Relative paths keep the expected output identical on
  every machine, whereas absolute paths would embed the machine-specific location.
- **Trade-off:** invoking the runner is slightly less convenient (the command needs an absolute path), and the
  in-process test needs a path resolver.
- **Alternatives rejected:** a `{case_dir}` placeholder in `args.txt` (makes the expected output machine-specific);
  changing the working directory in tests (process-global, unsafe with parallel tests).

## D-026 — "Affects" backfill and review r4 triage (agent)

- **Date:** 2026-11-28
- **Affects backfill:**

| Entry | Affects |
|---|---|
| D-001, D-002, D-008, D-010, D-016, D-017, D-021, D-022, D-024 | Process: CLAUDE.md, skills |
| D-023 | Process (CLAUDE.md Rules 2 and 5, skills, decision review pack); console-session spec (Run Modes, Input Decoding, Interactive Prompt, Session End); showings spec (Singapore Time, Showing Summary); help, banner and date error text; A-07, A-17, A-25, A-26; conformance cases 010 and 018–029; design.md App, Program and tests |
| D-004–D-007, D-009, D-020 | NFR-6, `openspec/project.md`, design.md build files |
| D-011, D-012, D-015, D-018 | All specs, `conformance/`, `tools/` |
| D-013 | A-06, A-14, A-17, A-22, booking and console-session specs |
| D-014, D-025 | `conformance/run.sh`, cases, ConformanceTests |
| D-019 | All r2-touched artefacts |

- **r4 triage:** all 15 findings of `docs/reviews/2026-11-28-spec-openspec-add-cinema-seat-booking-r4.md` were
  accepted (details in its Triage section). The counter-position on A-17 (the mode might be chosen inside the program)
  is not disputed. It is flagged to the owner in D-023 and the pack, because only the owner can settle what they meant.
- **Why:** every finding was valid. The interpretation question belongs to the owner, not an arbiter.
- **Trade-off:** five more conformance cases (28 in total) and more test surface to maintain.
- **Affects:** `docs/decisions.md` and conformance cases 024–028 (029 came from r5), design.md tests, console-session
  spec, the decision review pack.

## D-027 — Review r5 triage (agent)

- **Date:** 2026-11-28
- **Decision:** all 8 findings of `docs/reviews/2026-11-28-spec-openspec-add-cinema-seat-booking-r5.md` were
  accepted and fixed mechanically:
  - `TestHarness` gains a `stdin` parameter;
  - case 029 (014 bytes in file mode);
  - labelling of reasons the owner didn't state;
  - the D-009 trade-off;
  - D-023's Affects;
  - the pack's review trail;
  - the empty-line rule for `args.txt`.
  Under CLAUDE.md Rule 4, mechanical fixes need no further review round. They are listed here and will be inputs to
  the implementation review.
- **Why:** every finding was valid, and none involved a choice.
- **Trade-off:** no independent re-check of these specific edits before the owner sees them. The owner reviews the
  pack, and the implementation review re-reads every artefact.
- **Affects:** design.md tests, `conformance/` (029 and the run.sh header), `docs/decisions.md`, the pack.

## D-028 — Startup mode choice confirmed; brief-compliance review before owner approval (owner)

- **Date:** 2026-11-28
- **Decided by:** Project owner. Verbatim: "Yes choosing mode at startup like you mentioned. Get an independent agent,
  compare the requirements specified in test.md against the spec. Review whether the requirements specified in
  test.md has been fulfilled in the openspecs  before letting me check and approve the implementation."
- **Decisions:**
  1. The D-023 interpretation is confirmed: the run mode is chosen at startup (no arguments = interactive,
     `--file <path>` = file mode). A-17 and A-25 stand.
  2. Before the owner approval gate, an **independent sub-agent** (one that authored and reviewed nothing so far)
     traces every requirement and constraint in `test.md` to the OpenSpec specs and reports whether each is fulfilled.
     Report: `docs/reviews/<date>-brief-compliance.md`.
- **Interpretation (agent, flagged):** the check is treated as a standing gate step for every future owner approval,
  not a one-off (CLAUDE.md Rule 5, openspec-workflow step 2a).
- **Why:** the owner gave no reason. Agent's understanding: review rounds so far checked the specs for internal
  consistency and determinism. Nobody has independently confirmed that the specs still satisfy the original brief.
- **Trade-off:** one more sub-agent run per approval gate, and approval waits for it.
- **Affects:** CLAUDE.md Rule 5, the openspec-workflow skill, the decision review pack.

## D-029 — Brief-compliance findings applied (agent)

- **Date:** 2026-11-28
- **Decision:** all 5 findings of `docs/reviews/2026-11-28-brief-compliance.md` were accepted:
  - F-01: new requirement console-session/Runtime Environment (console only, offline, no servers or services,
    in-memory, no persistence), with scenarios and tests. NFR-1 to NFR-3 point to it.
  - F-02: the deliverables table classifies `conformance/` as part of the requirements, and `tools/` and
    `docs/decisions.md` as part of the agent instructions (dev-time, not product code). The README task repeats this.
  - F-03: `project.md` wording corrected (framework-dependent app).
  - F-04: new assumption A-27 (cancelled seats can be rebooked).
  - F-05: A-21 trade-off states the single-instance limit.
- **Why:** each closes a real traceability or wording gap against the brief. None changes existing behaviour.
- **Trade-off:** one more requirement (40) and two scenarios to implement and test.
- **Affects:** console-session spec, design.md tests, `docs/requirements.md` §3, §5 and §6, project.md, tasks 4.3,
  the decision review pack.

## D-030 — Assumptions index (supersedes the D-015 index) and brief re-check notes (agent)

- **Date:** 2026-11-28
- **Assumptions index:** A-01 to A-22 and A-24 to A-27, all in `docs/requirements.md` §5. A-23 was withdrawn
  (superseded by D-011). This replaces the index line in D-015.
- **Brief re-check minor notes applied mechanically:**
  - N-02: Runtime Environment reworded to "SHALL NOT use any external resource other than…". The language runtime is
    not an external resource.
  - N-03: design notes that `RunsOffline` checks output only, with offline guaranteed by construction. The README task
    adds an optional networking-off conformance run.
- **Why:** keeps the log's index complete (CLAUDE.md Rule 2) and removes an over-literal SHALL.
- **Trade-off:** none for behaviour. Offline operation is still guaranteed by construction rather than proven by an
  automated test.
- **Affects:** `docs/decisions.md`, console-session spec, design.md, tasks 4.3.

## D-031 — Owner approval of the OpenSpec requirements (owner)

- **Date:** 2026-11-28
- **Decided by:** Project owner. Verbatim: "I approve the openspec. .net sdk is installed please check."
- **Decision:** the OpenSpec functional and non-functional requirements of change `add-cinema-seat-booking`, as they
  stood after D-030, are approved. This is the D-016 gate.
- **Why:** both halves of the CLAUDE.md Rule 5 gate are met: spec review PASS plus brief-compliance PASS, and explicit
  owner approval.
- **Trade-off:** later changes to the approved specs need a new review cycle and a new approval.
- **Environment finding (agent check, same day):** the machine has **.NET SDK 11.0.100 and runtime 11.0.0 only**.
  The .NET 10 SDK and runtime are not installed. The specs pin .NET 10 (owner D-004, `global.json` 10.0.100 with
  `rollForward: latestFeature`, which does not roll forward to SDK 11). Implementation is blocked on an owner
  decision (escalation, see `docs/open-questions.md`).
- **Affects:** implementation start.

## D-032 — .NET 10 SDK confirmed; Q-201 resolved (agent)

- **Date:** 2026-11-28
- **Finding:** `dotnet --list-sdks` shows 10.0.404 and 11.0.100. The runtimes are 10.0.15 and 11.0.0. With the
  project's `global.json` (10.0.100, `rollForward: latestFeature`), `dotnet --version` resolves to **10.0.404**. The
  D-031 environment note is superseded: the earlier check ran before .NET 10 was installed.
- **Why:** the D-004 target can be built and run as specified, with no spec change.
- **Trade-off:** none. SDK 11 remains installed but is not used, because the pin selects 10.0.404.
- **Affects:** implementation start. Q-201 is closed.

## D-033 — Implementation review r1 triage (agent)

- **Date:** 2026-11-29
- **Decision:** all 6 findings of `docs/reviews/2026-11-28-implementation-add-cinema-seat-booking-r1.md` were
  accepted (see its Triage section). Code and design.md were changed for F-01 and F-02. One approved-spec sentence
  was changed for F-03: a standard stream closed at startup is platform-defined.
- **Why:** F-01 was a real byte-contract violation on terminals. F-02 showed a test that couldn't catch a real bug.
  F-03 can't be implemented in .NET (the runtime reuses fd 0), so pinning it as fatal would make the reference
  implementation non-conforming.
- **Trade-off:** F-03 gives up cross-language agreement for a rare misuse (starting the program with a standard stream
  closed). The alternative, requiring `Fatal error.` with exit 2, was rejected because .NET can't detect the condition.
  Under D-016 the owner must approve this spec change before archive.
- **Affects:** `Program.cs`, the concurrency tests, the InputReader literals, two tests, a CommandProcessor comment,
  design.md §Program and the concurrency table, console-session/Session End And Exit Code.

## D-034 — Implementation review r2 triage: POSIX standard streams via libc read/write (agent)

- **Date:** 2026-11-29
- **Decision:** on non-Windows, the standard streams use the new `PosixFdStream` (libc `read`/`write`). This
  replaces the r1 `FileStream`-over-descriptor fix. design.md notes are updated, and a process-level redirection test
  is added. r2 F-03 is partly rebutted (see the triage).
- **Why:** `FileStream` uses its own position (`pread`/`pwrite`), which overwrote output under `>>` and `2>&1`. The
  console streams write terminal escape codes. Only plain `read`/`write` satisfies both the byte contract and
  ordinary shell semantics. This matches what Python's `sys.stdout.buffer` does.
- **Trade-off:** a small platform-interop class (P/Invoke to libc) in place of pure BCL APIs. `DllImport` was chosen
  over `LibraryImport` because `LibraryImport` would need `AllowUnsafeBlocks`, a change to the exact build files.
  `app | head` now exits 2 with `Fatal error.` (allowed: a closed stdout is platform-defined).
- **Affects:** `src/CinemaBooking.Cli/PosixFdStream.cs`, `Program.cs`, `SessionTests`, design.md.

## D-035 — Implementation review r3 PASS; minor fixes (agent)

- **Date:** 2026-11-29
- **Decision:** r3 passed. Its 3 minor findings were fixed mechanically (see its Triage section). For F-01, `EAGAIN`
  on a non-blocking standard stream is documented as fatal rather than retried.
- **Why:** Python's `sys.stdout.buffer` and `cat` behave the same way, so cross-language behaviour stays aligned, and
  the spec already leaves an unwritable stdout platform-defined. Retrying would need a `poll` P/Invoke and
  platform-specific errno values (35 on macOS, 11 on Linux).
- **Trade-off:** output to a stdout that another process made non-blocking can fail with exit 2, where the old
  console stream would have retried.
- **Affects:** design.md, `SessionTests.RedirectionSharesFileOffset`.

## D-036 — Owner approval of the r1 spec change; change archived (owner + agent)

- **Date:** 2026-11-29
- **Owner decision:** "approve". This approves the console-session/Session End And Exit Code change from D-033 (a
  standard stream closed at startup is platform-defined).
- **Agent action (tasks 5.2):**
  - Archived `add-cinema-seat-booking` to `openspec/changes/archive/2026-11-29-add-cinema-seat-booking/`. Its ADDED
    deltas are merged into `openspec/specs/<capability>/spec.md` (booking 8, console-session 16, hall 4, movies 4,
    seat-map 1, showings 7: 40 requirements). Each spec has `## Purpose` taken from the project.md "Covers" text.
  - `tools/check_openspec.py` now also validates archived specs (Purpose and Requirements sections only).
  - The documents still in use are updated to the new paths. Review reports and earlier decisions keep their
    original paths as a historical record.
- **Why:** both archive conditions of CLAUDE.md Rule 5 were met: implementation review PASS (r3), with all tests and
  conformance cases passing. The one post-approval spec change now has owner approval.
- **Trade-off:** reproducing from the saved implementation prompt now means restoring the change folder or adapting
  its paths (noted in `docs/prompts/01-…`). Moving the files was preferred to leaving the change unarchived, because
  the OpenSpec workflow requires `openspec/specs/` to hold the current truth.
- **Affects:** `openspec/specs/`, `openspec/changes/archive/`, `tools/check_openspec.py`, `docs/requirements.md`,
  README.md, project.md, `docs/prompts/01-…`.

## D-037 — Post-archive drift check, edge-case testing and sample inputs (owner)

- **Date:** 2026-11-29
- **Decided by:** Project owner (instruction 15, verbatim in `docs/prompts/00-owner-instructions.md`).
- **Decision:** three independent sub-agents, run in parallel:
  1. a spec↔code drift audit (report `docs/reviews/2026-11-29-drift-check.md`);
  2. edge-case testing of the built program (report `docs/reviews/2026-11-29-edge-case-testing.md`);
  3. sample input files in `examples/`, each with its verified expected output and an `examples/README.md`.
- **Agent choices:**
  - The two audit agents are read-only and report findings. Fixes follow the usual triage (Rule 4), and any
    behaviour change goes back to the owner (D-016).
  - All three use the existing Release build and don't rebuild, so parallel builds can't clash.
  - Examples are documentation only and must not rely on behaviour that isn't specified.
- **Why:** the owner gave no reason. Agent's understanding: the owner wants independent assurance that the archived
  specs and the code agree, that unusual inputs behave as specified, and that assessors get ready-to-run usage
  examples.
- **Trade-off:** three more sub-agent runs. The examples add files that must stay in sync with the specs. That is
  mitigated by storing each example's expected output, which can be checked with `diff`.
- **Affects:** `docs/reviews/`, `examples/`, README.md (a link to the examples).

## D-038 — Triage of the drift check, edge-case testing and examples (agent)

- **Date:** 2026-11-29
- **Results:**
  - drift check: IN SYNC, 9 minor findings, all fixed;
  - edge-case testing: PASS, 334/334 probes, 2 minor findings documented;
  - examples: 8 scripts in `examples/`, each verified against its stored expected output, linked from README.md.
- **Decision:** three test-strength fixes (tests only, no product change), plus documentation fixes. The edge-case
  findings and the 8 spec-silence items are documented rather than specified.
- **Why:** no product behaviour was wrong. Pinning the silent cases or forbidding separator characters would change
  approved behaviour and need owner approval (D-016). The value is low for a console booking app.
- **Trade-off:** the 8 silent cases remain implementation-defined. A Python port could differ there without failing
  conformance (e.g. `--file /dev/stdin`). Linear lookups were kept over hash maps, so sessions of 100k+ entries are
  slow.
- **Affects:** tests (four command-test classes, SeatMapRendererTests, ShowingCommandTests), `docs/requirements.md`,
  project.md, the archived design.md, README.md.

## D-039 — Reproducibility proof: independent Python port and clean-room C# regeneration (owner + agent)

- **Date:** 2026-11-29
- **Owner instruction:** 16, verbatim in `docs/prompts/00-owner-instructions.md`.
- **Agent setup:**
  1. **Python port.** An independent sub-agent works in an isolated scratch workspace that holds only the
     language-neutral material: `test.md`, `openspec/specs/`, `conformance/` and `docs/requirements.md`. No C# code,
     no design.md. It implements the specs in Python 3.12 (standard library only) and runs the same `conformance/`
     suite. It reports every point where the specs were insufficient or ambiguous.
  2. **C# clean-room regeneration.** A second sub-agent works in a scratch copy of the repo as it stood before
     implementation:
     - no `src/`, `tests/`, solution, build files, README or assumptions note;
     - no implementation-review reports, which quote the code;
     - the change folder restored to its in-flight path, with its tasks unticked.
     It receives the saved prompt `docs/prompts/01-…`, unchanged. The agent then compares the result with the
     repository's code: build, tests, conformance, plus a textual diff.
- **Interpretation (agent, flagged):** "the code should be deterministic based on the spec" is measured on two levels.
  - **Behaviour** (the D-011 definition): byte-identical stdout and exit codes. This must hold.
  - **Source text:** the same files, types, signatures and messages (pinned by design.md), with method bodies expected
    to be close but not byte-identical. LLM generation is not bit-deterministic, and the specs deliberately pin
    behaviour, not every line of code. Any textual differences are reported honestly.
- **Why:** this is a direct test of NFR-5 and of the brief's reproducibility criterion.
- **Trade-off:** two large sub-agent runs. Clean-room isolation relies on file removal in the scratch copies; the
  agents are told not to read the original repository.
- **Affects:** `docs/reviews/2026-11-29-reproducibility-*.md`.

## D-040 — Reproducibility results (agent)

- **Date:** 2026-11-29
- **Results:**
  - **Python port:** YES. Conformance 29/29, examples 8/8, 300-script differential fuzz with 0 differences
    (`docs/reviews/2026-11-29-reproducibility-python.md`).
  - **C# clean-room regeneration:**
    - behaviour identical: conformance 29/29, examples 8/8, fuzz with 0 differences against the original;
    - structure, build files and all 91 declarations identical;
    - method bodies about 79% line-identical (`docs/reviews/2026-11-29-reproducibility-csharp.md`).
  - Evidence (the Python port, the diff, the fuzz script) is in `docs/reviews/2026-11-29-reproducibility-evidence/`.
- **Decision:** no change. Reproducibility stays defined as byte-identical behaviour (D-011), and that is
  demonstrated. Byte-identical source is not a goal.
- **Why:** pinning method bodies would turn design.md into the code itself. The owner can ask for that; it is flagged
  in the report to the owner.
- **Trade-off:** two generations from the same specs produce different-looking code, so any code review must compare
  behaviour (conformance, fuzz), not text.
- **Affects:** documentation only.

## D-041 — Final brief-compliance audit of specs + code (owner)

- **Date:** 2026-11-29
- **Decided by:** Project owner (instruction 17, verbatim in `docs/prompts/00-owner-instructions.md`).
- **Decision:** a fresh, independent sub-agent audits the **final** deliverables (specs, code, tests and docs) against
  `test.md`, verifying every requirement against running code and confirming the agent instructions are present and
  usable. Report: `docs/reviews/2026-11-29-final-brief-compliance.md`.
- **Why:** the D-028 audit checked the specs before any code existed. Seven items were then "not yet applicable"
  (code, README, assumptions note). Only a final audit can close them.
- **Trade-off:** one more sub-agent run, and it partly repeats the earlier check, so earlier findings are checked again.
- **Affects:** `docs/reviews/`.

## D-042 — Final brief-compliance audit triage (agent)

- **Date:** 2026-11-29
- **Result:** PASS. 39/40 brief items met; B-24 (the 7-day deadline) can't be shown by any artefact. 8 minor
  findings.
- **Decision:**
  - F-01 to F-06 fixed (documentation and instructions only).
  - F-07 rebutted: service-level seat guards are not added.
  - F-08 is the owner's call (commit).
- **Why:** F-01 to F-06 close real gaps in the agent instructions and reproduction steps. F-07 has no observable
  benefit, and the double-booking invariant is already enforced in the service.
- **Trade-off:** a direct caller of `CinemaService.Book`, such as future code that bypasses the Cli, must validate
  seat ranges and duplicates itself.
- **Affects:** README.md, `docs/requirements.md`, `docs/prompts/01-…`, CLAUDE.md, the Python reproducibility report.

## D-043 — Determinism definition confirmed (owner)

- **Date:** 2026-11-29
- **Decided by:** Project owner. Verbatim: "Identical behavior, same structure is deterministic enough".
- **Decision:** code generated from the specs counts as deterministic when it has:
  - **identical behaviour:** byte-identical stdout and stderr, and identical exit codes, verified by `conformance/`,
    examples and differential fuzzing (D-011);
  - **the same structure:** the same files, build files, types and signatures, as pinned by design.md.
  Byte-identical method bodies are not required. This confirms the interpretation flagged in D-039 and the outcome
  in D-040.
- **Why:** owner decision. It matches the D-040 evidence: the clean-room C# rebuild had identical behaviour, identical
  files and build files, and 91/91 identical declarations.
- **Trade-off:** two generations look different inside methods, so any review compares behaviour and structure, not
  text. Putting method bodies into design.md, which would make the spec a copy of the code, is rejected.
- **Affects:** NFR-5 interpretation, `docs/reviews/2026-11-29-reproducibility-csharp.md`.

## D-044 — Initial commit and push (owner)

- **Date:** 2026-11-29
- **Decided by:** Project owner (instruction 19).
- **Decision:** a single initial commit of the whole repository on the local default branch `master`, pushed to
  `https://github.com/suenalaba/cinema-booking-system.git` (empty before the push), with upstream tracking set.
- **Agent choices:**
  - Python `__pycache__` files in the reproducibility evidence were deleted rather than ignored, because `.gitignore`
    content is pinned exactly by design.md.
  - The branch name was kept as `master`, as created by `git init`, rather than renamed.
- **Why:** the owner asked. One commit gives a clean submission snapshot. Keeping the branch name avoids an
  unrequested change.
- **Trade-off:** the development history (review rounds, fixes) lives in `docs/` rather than in git history.
  GitHub's usual default name is `main`; the branch can be renamed later if the owner prefers.
- **Affects:** git repository.
