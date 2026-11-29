# Reproducibility: clean-room C# regeneration (2026-11-29)

**Question (owner instruction 16):** from the specs, can the exact same C# code be generated again?

**Verdict:**
- **Behaviour: deterministic.** Byte-identical stdout, stderr and exit codes on every check.
- **Structure and API: identical.**
- **Method bodies: similar, not byte-identical.** About 79% of production lines match.

## Setup (D-039)
- A fresh sub-agent worked in a scratch copy of the repository as it stood before implementation:
  - no `src/`, `tests/`, solution, build files, README or assumptions note;
  - no implementation-review reports;
  - the change folder restored to `openspec/changes/add-cinema-seat-booking/`, with tasks unticked.
- It received the saved prompt `docs/prompts/01-implement-add-cinema-seat-booking.md` unchanged, and was told not to
  read the original repository.
- It completed tasks 1.0–4.5 with every gate green: 0 warnings, format clean, **221/221** of its own tests, **29/29**
  conformance cases, spec checker OK, generator diff clean. It stopped on no spec problem.

## Comparison with the repository's code (performed by the authoring agent)
| Level | Result |
|---|---|
| Set of `.cs` files in `src/` and `tests/` | **Identical** (same paths and names) |
| Build files: `global.json`, `Directory.Build.props`, `.editorconfig`, `.gitignore`, 3 `.csproj`, lockfiles | **Byte-identical** |
| Public and internal declarations in `src/` (types, method and property signatures) | **91 / 91 identical** |
| Whole files byte-identical | 7 of 20 production files (`Booking`, `BookingStatus`, `Hall`, `Movie`, `Showing`, `CommandResult`, `TokenizeException`) |
| Line-level match, production code (`src/`) | **about 79%** (1022 of 1296 lines). `Messages` 97%, `Tokenizer` 95%, `SeatMapRenderer` 91%, `CinemaService` 86%, lowest `App` 46% and `Program` 56% |
| Line-level match, tests | about 40%. Test bodies are only constrained by name, class and the scenario's THEN. |
| Conformance suite on the regenerated binary | **29 / 29** |
| 8 `examples/` scripts on the regenerated binary | **8 / 8 byte-identical** to the stored expected outputs |
| Differential fuzz, regenerated vs original binary (300 random scripts, seed 20261129) | **0 differences** in stdout, stderr and exit code |

The full textual diff is in `docs/reviews/2026-11-29-reproducibility-evidence/csharp-regeneration.diff`.

## Where the text differs, and why
The specs and design.md deliberately pin **behaviour, structure and API**: files, types, signatures, messages,
validation order, build files and the test list. They don't pin method bodies. Inside a method, the same behaviour
can be written in many ways (local variable names, loop vs LINQ, helper decomposition, comment wording), and LLM
generation is not bit-deterministic. So the differences are in implementation style, not in what the program does.

Agent-reported deviations:
- The README omits `examples/`, which postdates the archived change (D-037).
- `Banner` is a const in `App` instead of `TestHarness`. Accepted test-side latitude (design.md §Tests).

## What byte-identical source would require
The only way to make regeneration produce the same text is to put the method bodies themselves into design.md, which
would make the spec a copy of the code. That defeats the point of a language-neutral spec, and D-011 defines
reproducibility as byte-identical **behaviour** (stdout and exit codes), verified by `conformance/`. On that
definition, both this regeneration and the independent Python port (`2026-11-29-reproducibility-python.md`) pass.

## Triage
