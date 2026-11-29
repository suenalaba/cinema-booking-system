# Implementation prompt: add-cinema-seat-booking

This is the exact prompt given to the implementing agent (tasks.md 1.0). Reproduce it by giving this text, unchanged,
to an agent working in a checkout that holds the approved specs.

**Note (2026-11-29, after archive, D-036):** the change now lives in `openspec/changes/archive/2026-11-29-add-cinema-seat-booking/`, and its specs are merged into
`openspec/specs/`. To reproduce from scratch, restore the change folder to `openspec/changes/add-cinema-seat-booking/`
(with its tasks unticked, except 1.0) and remove the generated files: `src/`, `tests/`, `CinemaBooking.sln`, `global.json`,
`Directory.Build.props`, `.editorconfig`, `.gitignore`, `README.md`, `docs/assumptions-and-tradeoffs.md` and `examples/`.
Also remove the implementation, drift and edge-case review reports, which quote the code, and `.git`. This is the
exact clean-room setup used in D-039. Alternatively, adapt the paths in the prompt below.

---

You are implementing the approved OpenSpec change `add-cinema-seat-booking` in this repository. The owner approved the
specs (D-031), and the .NET 10 SDK is installed (D-032).

Read and follow, in this order:
1. `CLAUDE.md` (project rules).
2. `.claude/skills/openspec-workflow/SKILL.md` (step 3 Implement and step 4 Verify).
3. `openspec/project.md`.
4. `openspec/changes/add-cinema-seat-booking/proposal.md`, then all of `specs/*/spec.md` (normative behaviour),
   `design.md` (exact C# layout, build files, types, APIs and test lists) and `tasks.md`.
5. `conformance/` (run.sh and cases). These are the byte-exact acceptance criteria.

Then work through `tasks.md` sections 1 to 4, in order, ticking each box (`- [x]`) as you finish it. Task 1.0 is
already done: this file is the prompt.

Rules:
- Implement exactly what the specs and design.md say. Don't add behaviour, commands, options, packages or files that
  they don't describe. Where design.md gives exact file content, names or signatures, use them verbatim.
- If a spec, the design or a conformance case is ambiguous, contradictory or impossible to satisfy, do **not** guess
  and do not edit any spec, design, case or generator file. Stop at that point and report the exact problem, with
  file and line, so it can be resolved under CLAUDE.md Rule 1.
- Never edit `test.md`, `openspec/changes/*/specs/`, `conformance/cases/` or `tools/`.
- Run `git init` (task 1.1), but do not commit.
- Task 4.5 must end fully green:
  - `dotnet build CinemaBooking.sln -c Release` with zero warnings;
  - `dotnet format --verify-no-changes`;
  - `dotnet test CinemaBooking.sln -c Release`;
  - `sh conformance/run.sh dotnet "$PWD/src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll"` with every
    case passing;
  - `python3 -I tools/check_openspec.py`;
  - the generator `diff -r` check.
- Do not do section 5 (review and archive). A different agent does the review.

Finish by reporting:
- each task's status;
- the exact output summaries of build, format, test (pass and fail counts) and the conformance run;
- any deviation from design.md, with the reason;
- any spec problem you stopped on.
