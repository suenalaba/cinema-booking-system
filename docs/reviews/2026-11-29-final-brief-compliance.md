# Final brief-compliance audit: specs + code + docs + agent instructions (2026-11-29)

- **Auditor:** independent sub-agent with no prior involvement (D-041, owner instruction 17).
- **Question:** do the final deliverables meet every requirement in `test.md`, and are the agent instructions present,
  complete and usable?
- **Method:** every requirement, constraint, deliverable and assessment criterion in `test.md` was split into atomic
  items (B-01 to B-40, the same numbering as the 2026-11-28 spec-only audit so the two can be compared). Each was traced
  to the specs and to the code or docs, and demonstrated by running the program, the tests, the conformance suite, the
  examples and the reproduction evidence. Earlier review reports were used for context only; every claim taken from
  them below was re-checked.
- Severity scale: `.claude/skills/adversarial-review/SKILL.md` (blocker / major / minor).
- Status values: **MET**, **PARTIALLY MET**, **NOT MET**, and **N/A (process)** only for an item no artefact can show.
- Environment: macOS (Darwin 23.4.0), .NET SDK 10.0.404, Python 3.12.5. The only file this audit wrote in the repo is
  this report (scratch work went to the session scratchpad).

## Inputs (`shasum -a 256`)

```
7df15e1aa7633ffbda6b9656b9729e404b543a37174a0612eb8e1be094c8effa  test.md
ede2dde4c148da0d61f4c857394d9acd420046b369487b9ef74dc2ab7cee6119  CLAUDE.md
83ba89ac87df525881d5514bb3c299ae3dcad99c5d478524c698cb29db528685  README.md
6eb1a59ddb5b32da97edb997a23d24b7defdba693d1b3a44d9ce5b7a6851b4c1  openspec/project.md
4e82e29a3c01797c46081fb90b36671870800075eb3d7b71a18f498c21c960cb  openspec/specs/booking/spec.md
1236efb067419684561f10ee2a06c560a22fae220fc87f7762e0e422d6556ff1  openspec/specs/console-session/spec.md
c37b849bc0326df1ad4b793a3b7e2eb562bcf9fc4a6714ed3610071e93390f60  openspec/specs/hall/spec.md
d9703ef87d12472a7ad86d3334de716f8a54322ed0c47555f9b98399512e7422  openspec/specs/movies/spec.md
d14e1c3f95b2249a5645f73332c0acda806b7eb2522381c6379c8ddf4151fa66  openspec/specs/seat-map/spec.md
0dc25c750d29a64ba7ff1a2698c338d1ce1138147d0b5f333853db2024248b95  openspec/specs/showings/spec.md
4f01957dabc08e5780d8c247020c8169c9cdf525dbda41ab19ffa6da468fdd65  openspec/changes/archive/2026-11-29-add-cinema-seat-booking/design.md
adf39aae57a667efad1ae18bef914f46056b59a91d4be14de7460bd37461c9cb  openspec/changes/archive/2026-11-29-add-cinema-seat-booking/proposal.md
9e06f2cf71fa291bcd95004e800a93456301d6d5a1322ab77f11f3a65ab12e5e  openspec/changes/archive/2026-11-29-add-cinema-seat-booking/tasks.md
46a7a227d11181921e31d6fcfa667e81170ddff5f5fe46beb6c2f9208692214d  openspec/changes/archive/2026-11-29-add-cinema-seat-booking/specs/** (6 files, hash of sorted per-file shasum list)
30c73af3a3eb408fd4c84a3573822dd407f97354cf2200e118d3adae809f6c43  conformance/run.sh
d2cea3216dc6405e116c4617a8104588a523e4b4b50058f36de9f100a502fd60  conformance/cases/** (106 files, hash of sorted per-file shasum list)
afbc81b97bc1ab6763bf87ddfe54b3f4d6ab81b37ef5fd28e6b760a8102a75de  src/** (24 files excl. bin/obj, hash of sorted per-file shasum list)
d905851bf925c34d60485021785c0c0f35879414c671beedfad1c6e40e0e09f2  tests/CinemaBooking.Tests/** (15 files excl. bin/obj, hash of sorted per-file shasum list)
702c40eaab90e037b830aa1ac5ccae8ffeec98b7b5128e8f066eeea8c767e659  examples/** (17 files, hash of sorted per-file shasum list)
816c53999f83126a479d1f7e506140a93e616c14dcbbb3d00bc8da6d01fc943f  examples/README.md
feadb407a78808c4211bf043c81e8344a6705bb09b6adf22c9ce573a270c66b3  docs/requirements.md
5eac4952c245e8050486cb62265809c09f95b1146d9ad0da49d148b8b86bff12  docs/assumptions-and-tradeoffs.md
89ba7d34a692404ae9fd8b9cba350943100da2cde8289f5364b40824fb68cd3e  docs/decisions.md
7c9b8da4b692f956dcfb26658fc18017ff69d8285cd74a8a4d73ee2fed3a72f4  docs/open-questions.md
4b977745e10d57eb1dd1da413f5dc3cc9d8a4d373aba05581256e59701f1ab23  docs/prompts/00-owner-instructions.md
c41325728ae99deee5ccdb14125a7bb30096b9b0b6afd2ba52d9ad21b779b0ca  docs/prompts/01-implement-add-cinema-seat-booking.md
6186ed9d41efeca70e58edf2cb6901019d7ab9e8b1a78f078b2c82832ed0a506  .claude/skills/adversarial-review/SKILL.md
8bdc0b4e91f411b482584c7b58f3b361608331bff7139047ea6a8ecc95f2a58a  .claude/skills/openspec-workflow/SKILL.md
6d78ce28d80135c0ca80a01b8d5ef060d38256175f87529399c74ed3975703b7  tools/check_openspec.py
be983c8c0699eb0d1a632cc3f69efb1e51640a8be080a34816152dbfd3e9be61  tools/generate_conformance_cases.py
b48d6da8fa62c0da7cc8a2da4ea036ac55836660a448ba533135abb5b8451b73  global.json
9f3fa0a33fdbba0b1bd94eceb473733b4c4e3658eaf83215fd1ce78a7c3824d7  Directory.Build.props
1e8b80a111a16e1c1f62dcd2c83547841d160eef0c311dd5352f5e844c5fa5e7  CinemaBooking.sln
f9c3b86b958c3a5ea6710ca4787a165f2ca1e6d32c1b85174aa36584eee95a23  .editorconfig
bdb556754642d9ef2f1c4ffeacc435bf2b330ea2a030b6aa1cf9432dd7e2c017  .gitignore
d07878de7960527ee74dadb84b578998b998ad0d3dc05e5b7762d84851c4a53e  src/CinemaBooking.Cli/CinemaBooking.Cli.csproj
6ef848d5c297bab63ccbcad53c782af0bd87ec2c4c488e3c35edaf2d5143c961  src/CinemaBooking.Core/CinemaBooking.Core.csproj
7c72002d32308d1feb7a272dcb121afaeaaf6dc35dd223d0d8f9c55b9c4382b3  tests/CinemaBooking.Tests/CinemaBooking.Tests.csproj
7810044fc97af1ce7d695594972ea7d16c12cc646e27625bba0bfd96ad4ecc05  docs/reviews/2026-11-28-brief-compliance.md (context only)
5672f4c99dd71f17e7493b31378069159bb3580a96f3cdcd5986e53880a0eacd  docs/reviews/2026-11-29-reproducibility-csharp.md (context only)
d38a4b8fbaea096e5ed95c86fe43dbe1166a933cf4e59ac91db9d1592299e34e  docs/reviews/2026-11-29-reproducibility-python.md (context only)
365fd01f2423852ea1aea015e6b2ba5311aaa0bdaf9513429f3e34b9cd00937c  docs/reviews/2026-11-29-drift-check.md (context only)
960b6191b2ca8686b288af6d8df8c880126e8447721d8234170809173fdd7421  docs/reviews/2026-11-29-edge-case-testing.md (context only)
83fbe757e59cbcbead0ed6f8fcb4b5d1e9f3566c6b45e16bb651fb656e9a76d6  docs/reviews/2026-11-29-reproducibility-evidence/python/booking_service.py
79e63dab25ae6f3b47bbee84dfbcc6f90daffcb02596090da1e8bf07f25feddb  docs/reviews/2026-11-29-reproducibility-evidence/python/cinema.py
19d94a90ffeacf1b67f89b791d3a4b8566913bdb1e247a2847f132b6dbec999a  docs/reviews/2026-11-29-reproducibility-evidence/python/test_cinema.py
```

## Traceability table

Abbreviations: "conf NNN" = conformance case; "S1" = the interactive-style session in §Commands run, item 6.

### The brief

| ID | Brief requirement (quote) | Where met (spec / code / docs) | Demonstrated by | Status | Notes |
|---|---|---|---|---|---|
| B-01 | "Build a system letting customers book seats for a movie showing" | booking/Seat Booking, All-Or-Nothing Booking; `CinemaService.Book`, `CommandProcessor` `book`; A-10, A-12 | S1 (`Booking B1 confirmed: Jane Doe, S2, seats A1, A2, A3.`); conf 001, 006; `BookingCommandTests` | MET | Bookings are entered by one operator for any customer (A-12, A-14), a stated assumption. |
| B-02 | "ensuring no two customers can ever book the same seat" | booking/No Double Booking; `CinemaService` (one `_gate` lock around every public method; `Book` checks and reserves in one critical section; `Cancel` under the same lock); A-22, A-27 | S1: second booking of A3 and of B1 rejected (`Error: Seat(s) already booked: A3.`); duplicate seat in one request rejected; `--filter Concurrency` 4/4 passed (50-thread single-seat race, overlapping multi-seat race, cancel vs book race, double-cancel race, 100 trials each, barrier-released dedicated threads) | MET | Guarantee is per process and for **active** bookings (cancelled seats can be resold, A-27; two separate program instances do not share state, A-21). Both are stated. |
| B-03 | "a single, rectangular cinema hall with one screen" | hall/Hall Configuration; seat-map/Seat Map Display (one `SCREEN` line); proposal out-of-scope "multiple halls" | S1 seat maps (5 x 8 rectangle, `SCREEN` header) | MET | |
| B-04 | "used to show different movie titles at different times" | showings/Showing Scheduling, Showing Overlap Prevention (half-open); A-08 | S1: three movies, three showings over two dates; overlapping `add-showing M2 2026-12-01 11:00` rejected with `Error: Showing overlaps with S2: ...` | MET | |
| B-05 | "let you specify the hall's seating dimensions" | hall/Hall Configuration, Hall Reconfiguration, Hall Lock After Scheduling; A-03 | S1 `hall 5 8` -> `Hall configured: 5 rows x 8 seats (40 seats).`; `hall 3 3` after scheduling rejected; conf 003, 013 | MET | Bounds 1-26 x 1-30 are a stated assumption (A-03). |
| B-06 | "define a number of movie titles" | movies/* ; A-05, A-06 | S1 `add-movie` x3, `movies` listing; conf 004 | MET | |
| B-07 | "...and showtimes" | showings/* (SGT, multiple dates, No Current Time); A-07, A-26 | S1 `showings` listing sorted by start; conf 005, 015 | MET | |
| B-08 | "let customers book seats for whichever showing they choose" | booking/Seat Booking (showing by ID); showings/Showing Listing (availability); booking/No Double Booking "Same seat in different showings" | S1: A1 booked in S2 and independently in S1 (`Booking B3 confirmed: Jane Doe, S1, seats A1.`) | MET | |
| B-09 | "resolving the ambiguity yourself, and documenting how you resolved it, is part of the assessment" | docs/requirements.md §4-§5 (A-01..A-27, A-23 withdrawn, each with Why / Trade-off / Alternatives rejected); docs/decisions.md D-001..D-041 | Read in full; every D-NNN has Why and Trade-off inline or via the D-024 backfill table; open-questions.md has no open escalation | MET | |

### Constraints

| ID | Brief requirement (quote) | Where met | Demonstrated by | Status | Notes |
|---|---|---|---|---|---|
| B-10 | "The solution must be a console application" | console-session/*; NFR-1; `CinemaBooking.Cli` `OutputType Exe` | Ran the app via stdin, `--file`, and under a pseudo-terminal (`script`): banner then `> ` prompt shown | MET | |
| B-11 | "no GUI, no web front end" | NFR-1; repository layout (Core, Cli, Tests only) | Inspected csproj files: plain `Microsoft.NET.Sdk`, no ASP.NET / WinForms / WPF / MAUI | MET | |
| B-12 | "run without external infrastructure: no database server, no message broker, no cache server, no third-party service dependency at runtime" | NFR-2; A-21; project.md Conventions | Core and Cli csproj have **no** `PackageReference`; packages only in Tests (xunit, test SDK). grep of `src/` for `System.Net`, `HttpClient`, `Socket`, `Sql`, `DbConnection`, `Process.`, env-var reads: no hits. Only file API is a read-only `FileStream` for `--file` (`Program.OpenForReading`) | MET | |
| B-13 | "If you need persistence or state, use something self-contained (in-memory, ...)" | A-21; `CinemaService` in-memory collections | Each run starts empty (`M1`/`S1`/`B1` numbering restarts per run in every example) | MET | |
| B-14 | "must run without network connectivity ... the running application itself must work fully offline" | NFR-3; showings/No Current Time; `InvariantGlobalization=true` | Conformance run under `sandbox-exec -p '(version 1)(allow default)(deny network*)'`: **29/29 passed**; control: `curl https://example.com` in the same sandbox fails (`Could not resolve host`, rc 6) | MET | |
| B-15 | "Network access is assumed available while you build ... and while you run your AI coding agent(s)" | NFR-3; tasks.md 1.4 (`dotnet restore`, lock files) | `packages.lock.json` present in all three projects; `RestorePackagesWithLockFile=true` | MET | |

### What You Must Do

| ID | Brief requirement (quote) | Where met | Demonstrated by | Status | Notes |
|---|---|---|---|---|---|
| B-16 | Step 1: "Read the brief above. It is the entire specification" | CLAUDE.md Sources of truth (`test.md` read-only); proposal.md Why | `test.md` hash equals the one recorded in the 2026-11-29 drift check (unchanged) | MET | |
| B-17 | Step 2: "Decide, in writing, what the system actually needs to do. Resolve every ambiguity you find with a stated assumption." | docs/requirements.md; 6 capability specs, 40 requirements, 99 scenarios | `python3 -I tools/check_openspec.py` OK; every scenario has a matching test method (script check: 99/99) | MET | |
| B-18 | Step 3: "Direct an AI coding agent to implement it, using instructions, rules, or skill files you author" | CLAUDE.md; `.claude/skills/openspec-workflow`, `.claude/skills/adversarial-review`; docs/prompts/01; design.md; tasks.md (all ticked) | Clean-room regeneration from the prompt verified (see Agent instructions §Evidence) | MET | |
| B-19 | Step 4: "Submit the requirements doc, the agent instructions, the resulting code, and a short assumptions note" | README "Brief deliverables"; requirements.md §6 | Every path in the README table exists (checked) | MET | See F-01 (README row omits `examples/`). |

### Deliverables

| ID | Brief requirement (quote) | Where met | Demonstrated by | Status | Notes |
|---|---|---|---|---|---|
| B-20 | "Requirements document — ... the assumptions you made, the scope you chose, and why. This is the artifact we read first." | docs/requirements.md (says it is read first; §2 stack, §4 scope, §5 assumptions with Why / Trade-off / Alternatives) | Read in full; spot-checked consistency (A-03 vs seat-map width, A-17/A-25 vs Run Modes, A-26 vs Singapore Time) | MET | See F-02 (its top table understates the agent-instruction set). |
| B-21 | "Agent instructions — ... handed only your requirements document and these instruction files — no code — an agent should be able to rebuild an equivalent submission." | CLAUDE.md, skills, project.md, archived design.md / tasks.md, docs/prompts/, docs/decisions.md, tools/, conformance/ | Restored-change path re-checked; regenerated C# binary re-run 29/29; Python port re-run 29/29 (see Agent instructions section) | MET | Minor signposting gaps F-03, F-04, F-05. |
| B-22 | "Source code — the resulting implementation, in a runnable state, with build/run instructions." | src/, tests/, CinemaBooking.sln, README Build / Test / Run | README commands followed literally: build 0 warnings, test 217/217, `dotnet run ... -- --file examples/01-quick-start.txt` exit 0, README example session reproduced | MET | |
| B-23 | "Assumptions & tradeoffs note (~half a page)" | docs/assumptions-and-tradeoffs.md (361 words, 7 bullets: A-02, A-11, A-17/A-25, A-26, A-21, A-22, A-24) | Read | MET | Slightly over half a page, within reason. |

### Logistics and submission

| ID | Brief requirement (quote) | Where met | Demonstrated by | Status | Notes |
|---|---|---|---|---|---|
| B-24 | "Time allowed: 1 week (7 calendar days) from receipt" | none (process) | Cannot be shown by any artefact | N/A (process) | Decision log spans 2026-11-28 to 2026-11-29. |
| B-25 | "AI agent use: Required — submissions without agent instructions on file are not evaluated" | CLAUDE.md, `.claude/skills/*`, docs/prompts/00 (17 verbatim owner instructions), docs/prompts/01 | Files present and read | MET | The tool used (Claude Code) is implied by the file conventions but not named anywhere (F-03). |
| B-26 | "Language / stack: Candidate's choice — state and justify it" / "State what you picked and why in the requirements document." | requirements.md §2 (C# on .NET 10: LTS, strong typing, `lock`, no runtime infrastructure; xUnit v2 with reason); project.md Tech stack; D-004..D-009 | Read; `global.json` 10.0.100 latestFeature resolves to SDK 10.0.404 | MET | |
| B-27 | "Runtime form: Console application — no external infrastructure, no network connectivity required to run" | see B-10..B-14 | see B-10..B-14 | MET | |
| B-28 | "Clarifications: None will be given" / "do not ask us to clarify it" | All gaps closed by A-NN / D-NNN; owner questions went to the candidate's own principal only | open-questions.md: only Q-201 (SDK availability, resolved) | MET | |
| B-29 | "Submit as a single archive or a link to a private repository containing all four deliverables above, clearly labeled." | README "Brief deliverables" table; requirements.md §6 | Every labelled path exists; `.gitignore` excludes only bin/obj/*.user/.vs/TestResults | MET | `git init` done but no commit yet (F-08); fine for an archive submission. |

### Things Candidates Often Have to Decide

| ID | Brief requirement (quote) | Where met | Demonstrated by | Status | Notes |
|---|---|---|---|---|---|
| B-30 | "How do you prevent two simultaneous requests from both succeeding on the same seat?" | A-22; NFR-4; booking/No Double Booking; `CinemaService._gate` | Concurrency tests 4/4; code inspection of `Book` / `Cancel` | MET | Console is sequential; guarantee enforced and proved at service level (stated). |
| B-31 | "What does the seat map look like, and is it configurable per screen?" | seat-map/Seat Map Display; A-16; A-03 | S1 seat-map output; conf 013 (30-wide hall) | MET | One screen, so "per screen" = configurable hall dimensions. |
| B-32 | "Do showtimes span a single day, or multiple dates?" | A-07; showings/Showing Scheduling (crossing midnight); A-26 | S1 (two dates); conf 015 | MET | |
| B-33 | "Is there pricing, seat categories, or group bookings?" | A-01 (no pricing/categories); A-10, A-13 (group = 1..n seats, all-or-nothing) | S1 multi-seat booking; partial overlap `book S2 "John Roe" A3 A4` rejected entirely | MET | |
| B-34 | "Can a booking be cancelled or held temporarily before confirmation?" | A-14, booking/Booking Cancellation; A-01 (no holds) | S1 `cancel B1` releases seats, A1 rebooked by another customer, `booking B1` shows `Status: Cancelled` | MET | |
| B-35 | "How is the console app exercised — an interactive prompt loop, or a scripted sequence of commands?" | A-17, A-25; console-session/Run Modes | Interactive (pty, prompt shown), stdin pipe, `--file`; bad arguments -> exit 2; conf 018-029 | MET | |

### How This Is Assessed

| ID | Brief requirement (quote) | Where met | Demonstrated by | Status | Notes |
|---|---|---|---|---|---|
| B-36 | "Requirement interpretation — Are the assumptions reasonable, internally consistent, and clearly written down?" | requirements.md §5; specs; decisions.md | Read; archived deltas are byte-identical to the merged `openspec/specs/` requirement bodies (6/6) | MET | |
| B-37 | "AI agent direction & reproducibility — Could another engineer hand your requirements doc and agent instructions to an agent and get an equivalent result?" | Agent instructions (see section); conformance suite; generator | Regenerated C# binary 29/29; Python port 29/29 + 7/7 own tests; generator reproduces `conformance/cases` exactly | MET | F-03/F-04 would make the hand-over smoother. |
| B-38 | "Code quality — Architecture, tests, idiomatic style, error handling." | Core/Cli layering, immutable records, one lock, nullable, `TreatWarningsAsErrors`; 217 tests; `Program.Guard` fatal-error containment | Clean `--no-incremental` build 0 warnings; `dotnet format --verify-no-changes` clean; 217/217 tests | MET | F-07 (service trusts the CLI for seat validation), minor. |
| B-39 | "Completeness vs. stated scope — Does the code deliver what the candidate's own requirements document promised" | design.md Scenario coverage rule; conformance | 99/99 scenarios have a test with the derived name; 29/29 conformance; 8/8 examples byte-identical to expected output | MET | |

### Attribution note

| ID | Brief requirement (quote) | Where met | Demonstrated by | Status | Notes |
|---|---|---|---|---|---|
| B-40 | "you can use anything that you adopt from elsewhere, properly attributed" | `.claude/skills/openspec-workflow/SKILL.md` ("Adapted from OpenSpec by Fission AI (https://github.com/Fission-AI/OpenSpec, MIT licence)", project additions marked `[project]`); openspec/project.md Purpose | grep | MET | No other adopted material found; CLAUDE.md and the adversarial-review skill are self-authored. |

**Counts:** MET 39, PARTIALLY MET 0, NOT MET 0, N/A (process) 1 (B-24, the deadline).

## Agent instructions

### Presence
All exist and were read: `CLAUDE.md`; `.claude/skills/openspec-workflow/SKILL.md`; `.claude/skills/adversarial-review/SKILL.md`;
`docs/prompts/00-owner-instructions.md` (17 verbatim owner instructions, up to and including the one that ordered
this audit); `docs/prompts/01-implement-add-cinema-seat-booking.md`; `docs/decisions.md` (D-001..D-041);
`openspec/project.md`; the archived `proposal.md`, `design.md`, `tasks.md` and spec deltas; `tools/check_openspec.py`;
`tools/generate_conformance_cases.py`; `conformance/run.sh` plus 29 cases.

### Completeness
Together with the specs, they cover:
- **Process:** propose, spec review, owner gate, implement, verify, implementation review, archive (openspec-workflow
  steps 1-5; CLAUDE.md Rules 1-6).
- **Review steps:** the adversarial-review skill has two modes, a severity scale, an output format, a triage loop, an
  arbiter and a reviewer prompt template.
- **Build / test commands:** in project.md Commands, prompt 01 (task 4.5 gate list) and README.
- **What not to do:** prompt 01 Rules (no added behaviour, packages or files; never edit test.md, spec deltas, cases
  or tools; stop and report on ambiguity; no commits; no section 5). CLAUDE.md: never infer approval; never edit
  decisions silently.
- design.md pins the exact layout, build files, type names, signatures and test list. tasks.md orders the work.

What is not covered: no task produces `examples/` (added later under D-037), so a rebuild from the instructions
yields no examples and a README without them (the C# regeneration reported exactly this). The instructions also do
not name the agent tool or model used (F-03).

### Consistency
- After archiving, the only stale path is in prompt 01 (`openspec/changes/add-cinema-seat-booking/`). Its post-archive
  note (D-036) flags this. requirements.md, project.md, README and the skills all point at the archive path or at
  `openspec/specs/`. Checked by grep.
- `CLAUDE.md` Sources of truth lists `openspec/changes/<change-id>/` as the in-flight location but never mentions
  `openspec/changes/archive/`, which now holds the only design.md and tasks.md (F-05, minor).
- The repo follows its own rules where I checked them:
  - every D-NNN has a Why and a Trade-off (D-001..D-022 through the D-024 backfill table);
  - every owner message is logged verbatim (17 entries);
  - specs are language-neutral (grep for C#/.NET/dotnet/xunit/DateTime/Console terms in `openspec/specs/` found
    nothing);
  - the generator reproduces the case files exactly;
  - archived deltas are identical to the merged specs.
- requirements.md contradicts itself on what the agent instructions are: the top table lists only CLAUDE.md and the
  two skills, while §6 lists the full set (F-02). README's deliverables table drops `examples/` from the requirements.md
  §6 wording, although tasks.md 4.3 says "exactly as in docs/requirements.md §6" (F-01).

### Usability (the reproduction path in prompt 01)
I followed the post-archive note in a scratch copy:
1. copied CLAUDE.md, test.md, openspec, conformance, tools, docs and .claude;
2. moved the archived folder back to `openspec/changes/add-cinema-seat-booking/`;
3. unticked tasks.md with `sed`;
4. ran `python3 -I tools/check_openspec.py`.

Result: `40 delta + 40 current requirements checked: OK`. Restoring the change does not trip the uniqueness check, even
with `openspec/specs/` populated, and all paths in the prompt then resolve. The note's "remove the generated code" is
vague: it does not list README.md, docs/assumptions-and-tradeoffs.md, the build files, lockfiles or examples. D-039
has the precise list, but the prompt file does not point to it (F-04). I did not re-run a full agent regeneration
myself; the existing regeneration output was verified instead (below).

### Evidence (re-verified)
- **Clean-room C# regeneration** (`docs/reviews/2026-11-29-reproducibility-csharp.md`). The regenerated tree is still
  in the session scratchpad (`.../scratchpad/repro-cs`). I verified:
  - the set of `.cs` files under `src/` is identical to the repo's;
  - `global.json`, `Directory.Build.props`, `.editorconfig`, `.gitignore` and the 3 `.csproj` files are byte-identical;
  - its Release binary passes the conformance suite **29/29**.

  This is consistent with the report. I did not re-measure the 79% line-match figure or the 91/91 declarations.
- **Python port** (`docs/reviews/2026-11-29-reproducibility-python.md`):
  - `sh conformance/run.sh python3 "$PWD/docs/reviews/2026-11-29-reproducibility-evidence/python/cinema.py"` gives
    **29/29**;
  - `python3 -m unittest test_cinema` gives **7/7 OK**.

  Consistent with the report. Note: the port cannot run under `python3 -I` because `cinema.py` imports the sibling
  module `booking_service`; the report's own command (no `-I`) works.

### Attribution
OpenSpec (Fission AI, MIT, with URL) is credited in the openspec-workflow skill and in project.md; project-specific
additions are marked `[project]`. MET.

## README deliverable labels (step 5)
The README "Brief deliverables" table labels all four brief deliverables (Requirements document; Agent instructions;
Source code + build/run instructions; Assumptions & trade-offs note). Every path it names exists: docs/requirements.md,
openspec/, conformance/, CLAUDE.md, .claude/skills/, openspec/project.md, the archived design.md and tasks.md,
docs/prompts/, docs/decisions.md, tools/, src/, tests/, README.md, docs/assumptions-and-tradeoffs.md. `examples/` is
linked from its own README section but not listed in the table (F-01).

## Commands run (output summaries)

1. `dotnet build CinemaBooking.sln -c Release`, then again with `--no-incremental`: `Build succeeded. 0 Warning(s) 0 Error(s)`.
2. `dotnet test CinemaBooking.sln -c Release --no-build`: `Passed! Failed: 0, Passed: 217, Skipped: 0, Total: 217`.
3. `dotnet test CinemaBooking.sln -c Release --no-build --filter FullyQualifiedName~Concurrency`: `Passed: 4, Total: 4`.
4. `dotnet format CinemaBooking.sln --verify-no-changes`: exit 0.
5. `sh conformance/run.sh dotnet "$PWD/src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll"`: `Passed: 29, Failed: 0`.
6. Interactive-style session S1, piped to the DLL. It configured a 5 x 8 hall, added 3 movies and 3 showings over
   2 dates, and tried an overlapping showing (rejected). It then booked A1-A3 in S2 and tried to double-book A3
   (rejected). B1 was double-booked after another customer took it (rejected), and A1 was booked in a different
   showing (accepted). It also viewed the seat map and bookings, cancelled B1 and rebooked A1 for another customer
   (accepted). Finally it showed the cancelled booking and tried a hall change after scheduling, an unknown showing
   and an out-of-hall seat (all three rejected with exact messages). Output as specified; exit code 1, because errors
   occurred (A-18).
7. Duplicate seat in one request (`book S1 x A1 A1`): `Error: Seat 'A1' was requested more than once.` Lower-case seat
   input `a1` accepted.
8. Under a pseudo-terminal (`script -q /dev/null dotnet ... < in.txt`): banner followed by the `> ` prompt.
9. `dotnet <dll> foo`: invalid-arguments message, exit 2. `dotnet <dll> --file nope.txt`:
   `Error: Cannot read file 'nope.txt'.`, exit 2.
10. Offline check:
    - `sandbox-exec -p '(version 1)(allow default)(deny network*)' sh conformance/run.sh dotnet <dll>`: `Passed: 29, Failed: 0`.
    - Control: `curl https://example.com` in the same sandbox: `Could not resolve host`, rc 6.
11. Package and API scan:
    - csproj files: there are no runtime package references.
    - grep of `src/` for network, database, process and environment APIs: no hits.
    - The only file access is the read-only `FileStream` in `Program.OpenForReading`.
12. Examples loop (from examples/README.md), DLL in file mode: 8/8 byte-identical to `.expected.txt`. Exit codes:
    0 for 01 and 08, 1 for 02-07 (these deliberately include errors).
13. README literal: `dotnet run --project src/CinemaBooking.Cli -c Release -- --file examples/01-quick-start.txt` gives
    the expected output, exit 0. The README "example session" was piped in and gives the expected output, exit 0.
14. `python3 -I tools/check_openspec.py`: `0 delta + 40 current requirements checked: OK`.
15. `python3 -I tools/generate_conformance_cases.py <scratch>/gen && diff -r <scratch>/gen conformance/cases`: no difference.
16. Scenario-to-test check (script): 99 scenarios, 0 without a test method named per the design.md rule.
17. Archived deltas vs merged specs (requirement bodies): 6/6 capabilities identical.
18. Reproduction-path check (restored change in a scratch copy, tasks unticked): `40 delta + 40 current requirements checked: OK`.
19. Regenerated C# tree:
    - conformance: 29/29;
    - `.cs` file set: identical;
    - 7 build files: byte-identical.
20. Python port:
    - conformance (without `-I`): 29/29;
    - `python3 -m unittest test_cinema`: 7 tests OK.
    - With `python3 -I`, all 29 cases fail with `ModuleNotFoundError: booking_service`. This is caused by the isolation
      flag, not a defect.
21. Decision-log check (script plus reading): every D-NNN has Why and Trade-off, inline or through the D-024 backfill.
22. `git status` / `git log`: repo initialised, no commits. `.gitignore` excludes no deliverable.

## Findings

| ID | Severity | Finding | Suggested fix |
|---|---|---|---|
| F-01 | minor | README "Brief deliverables" row for Source code lists `src/`, `tests/`, `README.md` but omits `examples/`, which requirements.md §6 includes ("plus `examples/` (usage examples)"). tasks.md 4.3 requires the README table to match §6 exactly. No task generates `examples/`, so a rebuild from the instructions also lacks them. | Add `examples/` to the README row. Optionally note in requirements.md §6 or prompt 01 that `examples/` is post-archive documentation (D-037) that a rebuild does not regenerate. |
| F-02 | minor | requirements.md top table says "Agent instructions: `CLAUDE.md`, `.claude/skills/openspec-workflow/`, `.claude/skills/adversarial-review/`". That is narrower than §6 of the same file and than the README, which also list project.md, design.md/tasks.md, docs/prompts/, docs/decisions.md and tools/. The brief's reproducibility test hands over exactly this set, so the two lists should agree. | Make the top-table row match §6, or point it at §6. |
| F-03 | minor | Nowhere do the deliverables name the AI coding agent used (Claude Code, implied by `CLAUDE.md` and `.claude/skills/`), nor tell a reproducing engineer where to start: hand `docs/prompts/01-…` to an agent in a checkout prepared per its post-archive note. Someone using a different agent tool would have to infer that CLAUDE.md and the skills are the entry points. | Add a short "Reproducing with an AI agent" paragraph to README (or requirements.md §6). Name the tool and model, the entry prompt and the restore steps, and say that CLAUDE.md and the skills are auto-loaded by Claude Code (other tools must be pointed at them). |
| F-04 | minor | The post-archive note in `docs/prompts/01-…` says "remove the generated code" without listing what. A literal reader could keep README.md, docs/assumptions-and-tradeoffs.md, examples/, build files or lockfiles, which tasks 1.1-1.4, 4.3 and 4.4 recreate. D-039 has the precise list, but the note doesn't link to it. Unticking tasks is also left to the reader. | List the exact files and folders to remove (as in D-039), or reference D-039. Optionally give the one-line `sed` used to untick tasks. |
| F-05 | minor | CLAUDE.md "Sources of truth" lists only `openspec/changes/<change-id>/` (in-flight) and does not mention `openspec/changes/archive/`, where the only design.md and tasks.md now live. A fresh agent reading CLAUDE.md would find `openspec/changes/` empty apart from `archive/`. | Add a row or clause: "archived changes: `openspec/changes/archive/YYYY-MM-DD-<change-id>/` (historical design and tasks)". This is a CLAUDE.md change, so under Rule 4 it needs a spec-mode review. |
| F-06 | minor | Evidence usability: `docs/reviews/2026-11-29-reproducibility-evidence/python/cinema.py` fails under `python3 -I` (it imports the sibling `booking_service`). The report's own command, without `-I`, works (29/29). | Mention in the Python report that the port must run without `-I`, or make `cinema.py` add its own directory to the import path. Evidence only, not a deliverable. |
| F-07 | minor | `CinemaService.Book` does not itself reject seats outside the hall or duplicate seats in one request. It relies on `CommandProcessor` for that, as design.md specifies ("Ranges are validated by the Cli"). A direct API caller could create a booking whose seat list holds duplicates or non-existent seats. This cannot be reached from the console, and the no-double-booking invariant still holds. | Optional: add guard clauses (programming-error `ArgumentException`) in `Book` for out-of-hall or duplicate seats, matching how unknown IDs are already handled. That is a design.md change. |
| F-08 | minor | The repository has `git init` but no commits. The brief accepts "a single archive or a link to a private repository". A repository link would show an empty history. | Before submission, commit when the owner asks (project.md "Commit only when the owner asks"), or submit as an archive. |

No blocker or major findings.

## Verdict

**PASS.** 39 of 40 brief items are MET and demonstrated against the running code, tests, conformance suite, examples
or reproduction evidence. One item (B-24, the 7-day deadline) is a pure process item that no artefact can show. No
item is PARTIALLY MET or NOT MET, and all 8 findings are minor. The agent instructions are present, internally
consistent apart from minor signposting gaps (F-01..F-05), and usable. The restored-change path validates, the
recorded clean-room C# regeneration still passes 29/29, and the independent Python port passes 29/29.

## Triage

### Triage entries (authoring agent, 2026-11-29)
| Finding | Response | Action |
|---|---|---|
| F-01 | Accept | The README deliverables row lists `examples/` (added after the archive, D-037). requirements §6 has the same wording. |
| F-02 | Accept | The requirements.md top-table row matches §6 and points to it |
| F-03 | Accept | New README section "Reproducing with an AI agent": names Claude Code, the prompt file, and the verification steps |
| F-04 | Accept | The prompt's post-archive note lists the exact files to remove (the D-039 clean-room setup) |
| F-05 | Accept (mechanical) | CLAUDE.md sources-of-truth table has a row for archived changes. This is a cross-reference addition only, so under Rule 4 it needs no re-review; it is listed for the next review's inputs. |
| F-06 | Accept | The Python reproducibility report says to run without `-I`. The evidence code is unchanged. |
| F-07 | Rebut | Seat range and duplicate checks are the Cli's job in the approved design (the booking spec's validation order runs in the command layer). The console is the only entry point, and the no-double-booking invariant holds in the service whatever the input. Adding service guards would change the approved design for no observable benefit. |
| F-08 | Owner | Commits happen only when the owner asks (CLAUDE.md, project.md). This is raised with the owner. |
