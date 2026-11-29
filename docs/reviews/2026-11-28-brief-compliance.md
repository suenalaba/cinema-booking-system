# Brief compliance review: `test.md` vs. OpenSpec change `add-cinema-seat-booking`

- **Date:** 2026-11-28
- **Reviewer:** independent sub-agent. It authored and reviewed nothing earlier in this project (D-028, CLAUDE.md Rule 5).
- **Question:** does the OpenSpec specification fulfil every requirement in the original brief `test.md`?
- **Severity definitions:** `.claude/skills/adversarial-review/SKILL.md` (D-010).
  - **blocker:** wrong or unbuildable, violates the brief, or lets two agents diverge on observable behaviour.
  - **major:** a gap or ambiguity that affects observable behaviour, tests or reproducibility in a limited area.
  - **minor:** wording or consistency, with no behavioural effect.

## Inputs

| File | SHA-256 |
|---|---|
| `test.md` (yardstick) | `7df15e1aa7633ffbda6b9656b9729e404b543a37174a0612eb8e1be094c8effa` |
| `openspec/changes/add-cinema-seat-booking/specs/booking/spec.md` | `f001277fa9e7620e34eba6036eed7138a8b5074358185b77a608b5baed06c9eb` |
| `openspec/changes/add-cinema-seat-booking/specs/console-session/spec.md` | `963f3a10e464a806932562d821cbaf4d4b9ee539d01c8c91a7f7b72bc91a7e3d` |
| `openspec/changes/add-cinema-seat-booking/specs/hall/spec.md` | `93524c0135014115c83a4edad640978069eb05e167911dd4f41319b125986319` |
| `openspec/changes/add-cinema-seat-booking/specs/movies/spec.md` | `90a8a9001be8b858cd71661cc47a92ec32e4b3545bc77721cd0bf989087f92f5` |
| `openspec/changes/add-cinema-seat-booking/specs/seat-map/spec.md` | `9d0359d04e192ea72735bea7fc82cc45fb56b2848b41907988a6d6847a72642e` |
| `openspec/changes/add-cinema-seat-booking/specs/showings/spec.md` | `755066a595db1738449f5707de0ac370507eb990c3bf0593da0bcccd3059d389` |
| `openspec/changes/add-cinema-seat-booking/proposal.md` | `adf39aae57a667efad1ae18bef914f46056b59a91d4be14de7460bd37461c9cb` |
| `openspec/changes/add-cinema-seat-booking/design.md` | `d669e1f6debc58e5ea24ad5b2cdcc35cdb8b8b1507a8c8280708d3ec1306d458` |
| `openspec/changes/add-cinema-seat-booking/tasks.md` | `7d5c819e60c39a83ff356261bf8570322f15c6e3c5b15a2c9c115f10beab653d` |
| `openspec/project.md` | `11e1b4f90e507dc80d4ca3b50444c68e869054856a6b72acaa37e82c8ea8d052` |
| `conformance/run.sh` | `30c73af3a3eb408fd4c84a3573822dd407f97354cf2200e118d3adae809f6c43` |
| `conformance/cases/**` (106 files, 29 cases; hash of the `LC_ALL=C`-sorted `shasum -a 256` listing) | `d2cea3216dc6405e116c4617a8104588a523e4b4b50058f36de9f100a502fd60` |
| `docs/requirements.md` | `e3ca81c66c47aa9603a735813cefad3f1f6ae7abdc38ce4ba24068365998b960` |
| `docs/decisions.md` | `8ea4497170f816d1373f3ecb9db0c5af2a660310707f38cabac468d4d13e815b` |
| `docs/open-questions.md` | `9674a29f2e21fb6366565eedc627cd211fd9e7ca8afed10ae151a6059cbca6a2` |
| `docs/prompts/00-owner-instructions.md` | `98c591a18502b0cafad4ba5e1464d697310e16196710cb92e212638db0f2b4f2` |
| `CLAUDE.md` | `ede2dde4c148da0d61f4c857394d9acd420046b369487b9ef74dc2ab7cee6119` |
| `.claude/skills/adversarial-review/SKILL.md` | `6186ed9d41efeca70e58edf2cb6901019d7ab9e8b1a78f078b2c82832ed0a506` |
| `.claude/skills/openspec-workflow/SKILL.md` | `8bdc0b4e91f411b482584c7b58f3b361608331bff7139047ea6a8ecc95f2a58a` |
| `tools/check_openspec.py` | `3f2d5bada06918930a921be707c43a6161ae48751cb177417022310bcf05bfc4` |
| `tools/generate_conformance_cases.py` | `be983c8c0699eb0d1a632cc3f69efb1e51640a8be080a34816152dbfd3e9be61` |

**Checks run by this reviewer:**
- `python3 tools/check_openspec.py` reports `39 requirements checked: OK`.
- `python3 tools/generate_conformance_cases.py <scratch dir>` followed by `diff -r <scratch dir> conformance/cases`
  shows no difference, so the committed cases match the generator.
- No implementation exists yet, and `dotnet` is not installed on this machine, so `conformance/run.sh` was not run.

## Traceability

Status key:
- **F**: fulfilled.
- **P**: partially fulfilled.
- **NF**: not fulfilled.
- **NYA**: not yet applicable. Only an implementation can satisfy the item; the Notes column checks that the plan
  for it is concrete.

### The Brief paragraph

| ID | Brief requirement (quote) | Where fulfilled | Status | Notes |
|---|---|---|---|---|
| B-01 | "Build a system letting customers book seats for a movie showing" | booking/Seat Booking (`book <showingId> <name> <seat> [<seat> ...]`); A-10, A-12 | F | Bookings are entered by one trusted operator acting for any customer (booking/Seat Notation And Order, A-12, A-14). This is a stated assumption and a normal box-office model. |
| B-02 | "ensuring no two customers can ever book the same seat" | booking/No Double Booking (explicit synchronisation, atomic check-and-reserve, multi-threaded tests required); booking/Seat Booking check 6; booking/All-Or-Nothing Booking; design.md "CinemaService — thread safety" (one lock for every public method, readers included); design.md `CinemaServiceConcurrencyTests` (dedicated threads, barrier start, 100 trials, three scenarios); conformance 001/006 (taken-seat rejection) | F | The guarantee holds in substance: one coarse lock, availability computed and seats reserved in one critical section, cancellation under the same lock, and seat labels scoped per showing. Two limits are stated or implied but not prominent: the guarantee covers seats held by **active** bookings, so a cancelled seat can be booked again (F-04), and it holds **within one process**, so two running instances keep separate state (F-05). |
| B-03 | "single, rectangular cinema hall with one screen" | hall/Hall Configuration (rows × seats per row, a single hall); proposal out-of-scope "multiple halls"; seat-map/Seat Map Display (one `SCREEN` line) | F | |
| B-04 | "The hall is used to show different movie titles at different times" | showings/Showing Scheduling; showings/Showing Overlap Prevention (half-open intervals); A-08 | F | Overlap prevention correctly follows from "one hall". |
| B-05 | "let you specify the hall's seating dimensions" | hall/Hall Configuration (`hall <rows> <seatsPerRow>`, 1–26 × 1–30); hall/Hall Reconfiguration; hall/Hall Lock After Scheduling; A-03 | F | Two bounds: at most 26 × 30, and no change after the first showing. Both are stated assumptions with a Why and a Trade-off (A-03), so they are legitimate. |
| B-06 | "define a number of movie titles" | movies/Movie Creation, Unique Movie Titles, Movie Identifiers, Movie Listing; A-05, A-06 | F | There is no limit on the number of movies. |
| B-07 | "...and showtimes" | showings/Singapore Time, Showing Summary, Showing Scheduling, Showing Listing, No Current Time; A-07, A-26 | F | Any number of showings over multiple dates. |
| B-08 | "let customers book seats for whichever showing they choose" | booking/Seat Booking (showing chosen by ID); showings/Showing Listing (availability per showing); seat-map/Seat Map Display; booking/No Double Booking "Same seat in different showings" | F | Every existing showing can be booked, including past ones (A-02, stated). |
| B-09 | "resolving the ambiguity yourself, and documenting how you resolved it, is part of the assessment" | docs/requirements.md §4–§5 (A-01 to A-26, each with Why, Trade-off and Alternatives rejected); docs/decisions.md D-001 to D-028 | F | |

### Constraints

| ID | Brief requirement (quote) | Where fulfilled | Status | Notes |
|---|---|---|---|---|
| B-10 | "The solution must be a console application" | console-session (Run Modes, Interactive Prompt, Tokenisation, Command Dispatch, Output Format); NFR-1; design.md (`OutputType` `Exe`, `Program.Main`) | F | |
| B-11 | "no GUI, no web front end" | NFR-1; design.md "Repository layout (exact)" (Core, Cli and Tests only, no UI project); the specs define stdin, stdout, stderr and one named file as the only interfaces | F | The prohibition appears only in the NFR table, not as a normative SHALL (F-01). The exact file layout and the interface definitions leave no room for a GUI in the reference implementation. |
| B-12 | "It must run without external infrastructure: no database server, no message broker, no cache server, no third-party service dependency at runtime" | openspec/project.md Conventions ("No runtime network access, no external services, state in memory only"); design.md Context; NFR-2; A-21; design.md csproj files (Core and Cli have **no** `PackageReference`; test packages only in the Tests project) | F | Guaranteed in substance by the specified dependencies. Not stated as a normative spec requirement (F-01). |
| B-13 | "If you need persistence or state, use something self-contained (in-memory, an embedded/file-based store, etc.)" | A-21 (in memory only); design.md `CinemaService` state; hall/Hall Required For Scheduling and the `M1`/`S1`/`B1` numbering imply every run starts with empty state | F | |
| B-14 | "It must run without network connectivity ... the running application itself must work fully offline" | NFR-3; openspec/project.md Conventions; showings/No Current Time (no clock or time sync); design.md `InvariantGlobalization=true`, no runtime packages | F | No specified behaviour reads anything except standard input or one named file, and nothing writes anywhere except stdout or stderr, so nothing needs a network. Not stated as a normative SHALL (F-01). |
| B-15 | "Network access is assumed available while you build the app and while you run your AI coding agent(s)" | NFR-3 ("Network is used only to restore packages at build time. Tests run offline after restore."); tasks.md 1.4 (`dotnet restore`, lock files) | F | |

### What You Must Do

| ID | Brief requirement (quote) | Where fulfilled | Status | Notes |
|---|---|---|---|---|
| B-16 | Step 1: "Read the brief above. It is the entire specification" | CLAUDE.md "Sources of truth" (`test.md` read-only); proposal.md "Why" | F | |
| B-17 | Step 2: "Decide, in writing, what the system actually needs to do. Resolve every ambiguity you find with a stated assumption." | docs/requirements.md §1, §3 to §5; six capability specs (39 requirements, each with scenarios); docs/open-questions.md (no open escalations) | F | Spot checks for unresolved gaps found none that affect the brief: past showings (A-02), seat limits per booking (Seat Booking: none), identity (A-12), cleaning gaps (A-08), time zone (A-26), and hall changes after scheduling (A-03). |
| B-18 | Step 3: "Direct an AI coding agent to implement it, using instructions, rules, or skill files you author" | CLAUDE.md; `.claude/skills/openspec-workflow`, `.claude/skills/adversarial-review`; openspec/project.md; design.md; tasks.md; docs/prompts/00-owner-instructions.md; tasks.md 1.0 (save the implementation prompt) | F | |
| B-19 | Step 4: "Submit the requirements doc, the agent instructions, the resulting code, and a short assumptions note" | docs/requirements.md §6; tasks.md 4.3 (README labels the four deliverables), 4.4 (assumptions note) | NYA | Planned concretely. The labelling has a gap (F-02). |

### Deliverables

| ID | Brief requirement (quote) | Where fulfilled | Status | Notes |
|---|---|---|---|---|
| B-20 | "Requirements document — your interpretation of the brief: the assumptions you made, the scope you chose, and why. This is the artifact we read first." | docs/requirements.md (states it is the document to read first; §4 Scope; §5 Assumptions with Why and Trade-off; §2 stack) | F | The out-of-scope list is justified collectively by A-01, with specific rows for some items (A-11, A-21). Adequate. |
| B-21 | "Agent instructions — the actual prompts, system/instruction files, rules files, or skill files ... handed only your requirements document and these instruction files — no code — an agent should be able to rebuild an equivalent submission." | docs/requirements.md §6 row "Agent instructions"; CLAUDE.md; skills; project.md; design.md (exact build files, types, API, test list); tasks.md; docs/prompts/00 (verbatim) plus tasks.md 1.0 (implementation prompt) | P | The instruction set is very detailed and makes rebuilding feasible. Gap: the §6 list of what to hand over omits `conformance/` and `tools/`, which tasks 4.1, 4.2 and 4.5 and the console-session/Help scenario depend on (F-02). |
| B-22 | "Source code — the resulting implementation, in a runnable state, with build/run instructions." | design.md (exact layout and build files); tasks.md 1–3, 4.2, 4.3 (README: prerequisites, build, test, both run modes, conformance); openspec/project.md Commands | NYA | Planned concretely. |
| B-23 | "Assumptions & tradeoffs note (~half a page) — the handful of decisions where you know a reasonable person could have gone another way" | tasks.md 4.4 (`docs/assumptions-and-tradeoffs.md`, about half a page, naming A-02, A-11, A-17/A-25, A-26, A-21, A-22, A-24); docs/requirements.md §6 | NYA | Planned concretely, with a named list of topics. |

### Logistics and Submission

| ID | Brief requirement (quote) | Where fulfilled | Status | Notes |
|---|---|---|---|---|
| B-24 | "Time allowed: 1 week (7 calendar days) from receipt" | none (a process item) | NYA | Outside what a spec can fulfil. Noted for completeness. |
| B-25 | "AI agent use: Required — submissions without agent instructions on file are not evaluated" | CLAUDE.md, `.claude/skills/*`, docs/prompts/ | F | The instructions are on file now. |
| B-26 | "Language / stack: Candidate's choice — state and justify it" / "State what you picked and why in the requirements document." | docs/requirements.md §2 (C# on .NET 10: LTS, strong typing, a simple `lock` for the concurrency guarantee, no runtime infrastructure; xUnit v2 with the reason); openspec/project.md Tech stack; D-004 to D-009 | F | It is stated **in the requirements document**, as the brief asks, and the justification goes beyond "the owner chose it". The word "self-contained" in project.md is inaccurate (F-03). |
| B-27 | "Runtime form: Console application — no external infrastructure, no network connectivity required to run" | see B-10 to B-14 | F | See F-01. |
| B-28 | "Clarifications: None will be given" / "do not ask us to clarify it" | All gaps are closed by A-NN or D-NNN entries. The owner instructions come from the candidate's own principal, not from the assessor. | F | |
| B-29 | "Submit as a single archive or a link to a private repository containing all four deliverables above, clearly labeled." | tasks.md 1.1 (`git init`), 4.3 (README section labelling the four deliverables); docs/requirements.md §6 | NYA | Planned. The labelling needs to cover `conformance/` and `tools/` (F-02). |

### Things Candidates Often Have to Decide

| ID | Brief question (quote) | Where resolved, with a stated assumption | Status | Notes |
|---|---|---|---|---|
| B-30 | "How do you prevent two simultaneous requests from both succeeding on the same seat?" | A-22; NFR-4; booking/No Double Booking (with concurrent scenarios); design.md single lock and concurrency tests; docs/requirements.md §1 "Concurrency scope" | F | Resolved explicitly. The console is sequential, so the guarantee is enforced and proved at the service level. The per-process scope is not spelled out (F-05). |
| B-31 | "What does the seat map look like, and is it configurable per screen?" | seat-map/Seat Map Display (byte-exact layout); A-16; A-03 (dimensions configurable); proposal out-of-scope "multiple halls" | F | There is one screen, so "per screen" reduces to configuring the hall's dimensions. That is stated. |
| B-32 | "Do showtimes span a single day, or multiple dates?" | A-07 (multiple dates, years 0001–9999); showings/Showing Scheduling ("Crossing midnight"); A-26 (SGT) | F | |
| B-33 | "Is there pricing, seat categories, or group bookings?" | A-01 (no pricing or categories); A-10 and A-13 (group booking = 1..n seats, all-or-nothing); booking/Seat Booking, All-Or-Nothing Booking | F | |
| B-34 | "Can a booking be cancelled or held temporarily before confirmation?" | A-14 and booking/Booking Cancellation (whole-booking cancel); A-01 (no holds or expiry) | F | |
| B-35 | "How is the console app exercised — an interactive prompt loop, or a scripted sequence of commands?" | A-17, A-25; console-session/Run Modes (interactive mode, or file mode with `--file`, identical output); conformance cases 018–029 for file mode | F | Both are supported, and the choice is made at startup (D-028). |

### How This Is Assessed

| ID | Criterion (quote) | Where addressed | Status | Notes |
|---|---|---|---|---|
| B-36 | "Requirement interpretation — Are the assumptions reasonable, internally consistent, and clearly written down?" | docs/requirements.md §5; specs; docs/decisions.md | F | Consistency spot checks passed: A-03's "≤ 91 columns" matches seat-map W = 1 + 3·30; the proposal's out-of-scope list matches requirements §4; A-17 and A-25 match console-session/Run Modes; A-26 matches showings/Singapore Time. Minor gaps: F-04, F-05. |
| B-37 | "AI agent direction & reproducibility — Could another engineer hand your requirements doc and agent instructions to an agent and get an equivalent result?" | CLAUDE.md, skills, design.md (exact files, packages, types, method names and test names), tasks.md (ordered), byte-exact conformance suite, generator verified to reproduce the committed cases | P | Nearly everything needed is present. What to hand over is not labelled completely (F-02). |
| B-38 | "Code quality — Architecture, tests, idiomatic style, error handling." | design.md (Core/Cli layering, immutable domain, warnings as errors, nullable, exact test list, scenario-to-test naming rule); console-session/Unexpected Error Containment; tasks.md 4.5 (`dotnet format`, zero warnings), 5.1 (implementation review) | NYA | Planned concretely. |
| B-39 | "Completeness vs. stated scope — Does the code deliver what the candidate's own requirements document promised" | design.md "Scenario coverage" (one test per scenario); conformance suite (29 cases); tasks.md 4.1, 4.2, 5.1 | NYA | Planned concretely, with mechanical checks. |

### Additional Note

| ID | Brief requirement (quote) | Where fulfilled | Status | Notes |
|---|---|---|---|---|
| B-40 | "you can use anything that you adopt from elsewhere, properly attributed" | `.claude/skills/openspec-workflow/SKILL.md` and openspec/project.md attribute OpenSpec by Fission AI (URL, MIT licence) and mark project additions `[project]` | F | No other adopted material was found. The adversarial-review skill and CLAUDE.md are self-authored. |

### Summary

| Status | Count | Items |
|---|---|---|
| FULFILLED | 31 | B-01 to B-18, B-20, B-25 to B-28, B-30 to B-36, B-40 |
| PARTIALLY FULFILLED | 2 | B-21, B-37 (both F-02) |
| NOT FULFILLED | 0 | none |
| NOT YET APPLICABLE (all planned concretely) | 7 | B-19, B-22, B-23, B-24, B-29, B-38, B-39 |

**Contradictions with the brief:** none found.

**Scope choices an assessor might question:** none of these fails the brief. Each is a stated assumption with a Why
and a Trade-off.
- Operator-mediated booking rather than customer self-service (A-12, A-14).
- The hall capped at 26 × 30 and locked once the first showing exists (A-03).
- ASCII-only titles and names (A-24).
- Concurrency demonstrated only by service-level tests (A-22).

## Findings

| ID | Severity | Finding | Suggested fix |
|---|---|---|---|
| F-01 | minor | The brief's three hard runtime constraints (console only with no GUI or web; no external infrastructure; fully offline), plus in-memory state with no persistence between runs, appear only in non-normative places: `openspec/project.md` Conventions, design.md Context, the proposal's out-of-scope list, and the NFR-1 to NFR-3 table in docs/requirements.md. NFR-2 and NFR-3 name `openspec/project.md` as their "Where enforced" entry. No spec has a SHALL requirement or scenario for them, yet docs/requirements.md says normative behaviour lives in the specs, and D-011 lets an implementation in another language follow the specs alone. In substance the constraints are met: the only I/O is standard input, standard output, standard error and one named file; the runtime projects have no package references; there is no clock. So there is no behavioural effect on the reference implementation. | Add a console-session requirement (e.g. "Runtime Environment") saying the system SHALL be a console program with no graphical or web interface, SHALL need no network access, external service or server at runtime, and SHALL keep all state in memory so that each run starts empty. Add a scenario (e.g. "runs with networking disabled"). Point NFR-1 to NFR-3 at it. |
| F-02 | major | The brief's reproducibility test hands over "only your requirements document and these instruction files — no code". The docs/requirements.md §6 deliverables table lists only "this file + `openspec/`" under Requirements document. Under Agent instructions it lists `CLAUDE.md`, `.claude/skills/`, `project.md`, `design.md`, `tasks.md` and `docs/prompts/`. Neither row includes `conformance/` (cases and `run.sh`) or `tools/` (`check_openspec.py`, `generate_conformance_cases.py`). Several parts of the instruction set depend on them: console-session/Help's scenario points to `conformance/cases/002-session/expected-stdout.txt`; tasks.md 4.1 and 4.2 run the cases; tasks.md 4.5 runs both tools; the openspec-workflow skill requires the generator. `tools/*.py` is executable code, so an assessor applying "no code" literally may leave it out unless it is explicitly classified. `docs/decisions.md`, which CLAUDE.md Rule 2 and tasks.md 5.2 write to, is also unlisted. An engineer who follows §6 exactly would hand over an incomplete set, and the rebuilding agent could not complete tasks 4.1, 4.2 and 4.5. | In docs/requirements.md §6, add `conformance/` to the Requirements document row (it is the normative acceptance suite). Add `tools/` (labelled "dev-time spec tooling, not product code") and `docs/decisions.md` to the Agent instructions row. Say the same in the README deliverables section (tasks.md 4.3). |
| F-03 | minor | `openspec/project.md` Tech stack says .NET 10 "builds a self-contained console app". design.md builds a framework-dependent app: no `SelfContained` and no publish step, so running it needs the .NET 10 SDK or runtime (tasks.md 4.3 already lists the .NET 10 SDK as a prerequisite). The stack justification in the requirements material is therefore slightly inaccurate. | Reword to "builds a standalone console app that needs only the .NET runtime (no servers or services)", or add a self-contained publish step if that is what was meant. |
| F-04 | minor | The brief says "no two customers can **ever** book the same seat". The specs read this as "no seat is ever held by two **active** bookings", so a cancelled seat can be booked by someone else (booking/No Double Booking, booking/Booking Cancellation). The reading is reasonable, but no A-NN states it. A-13 and A-14 cover all-or-nothing and cancellation, not this reading of "ever". | Add one sentence to A-14, or a new A-NN, saying the guarantee applies to seats held by active bookings and that cancellation releases seats for rebooking. Give the Why and the Trade-off. |
| F-05 | minor | The concurrency guarantee holds within one process. State is in memory per process (A-21), so two operators running two instances at once keep separate, unsynchronised seat inventories for what is conceptually the same hall. A-22 rejects "multi-process safety" as an alternative, but neither its Trade-off nor A-21's says what follows: the brief's "ever" holds only for a single running instance. An assessor probing "simultaneous requests" may raise this. | State it in A-21 or A-22 (Trade-off: "two simultaneously running instances do not share state; run one instance per hall"), and in the assumptions note (tasks.md 4.4 already covers A-21 and A-22). |

## Verdict

**FAIL.** No brief item is NOT FULFILLED, and nothing in the spec contradicts the brief. One **major** finding
remains: F-02, the incomplete labelling of the reproducibility hand-over set. It leaves B-21 and B-37 partially
fulfilled. Fixing it is a documentation edit to docs/requirements.md §6 and tasks.md 4.3; no behaviour changes.
F-01 and F-03 to F-05 are minor and do not block. Once F-02 is fixed, every applicable item would be FULFILLED, and
the remaining items are planned concretely in tasks.md.

## Triage

### Triage entries (authoring agent, 2026-11-28)
| Finding | Response | Action |
|---|---|---|
| F-01 | Accept | New requirement console-session/Runtime Environment, with scenarios "Runs offline" and "State is not persisted". NFR-1 to NFR-3 now point to it. |
| F-02 | Accept | requirements §6: `conformance/` is part of the requirements document. `tools/` (dev-time, not product code) and `docs/decisions.md` are part of the agent instructions. Task 4.3 repeats this in the README. |
| F-03 | Accept | project.md now says framework-dependent (needs the .NET 10 runtime) |
| F-04 | Accept | A-27 added, with Why and Trade-off |
| F-05 | Accept | A-21 trade-off states the single-instance limit |

## Re-check (2026-11-28)

Same independent reviewer. This section checks the fixes listed under "Triage entries" above and in
`docs/decisions.md` D-029.

**Files re-read:**
- `specs/console-session/spec.md` (new requirement Runtime Environment);
- `design.md` (`SessionTests.RunsOffline`, `StateIsNotPersisted`);
- `openspec/project.md` (Tech stack);
- `docs/requirements.md` (§3 index and NFR table, §5 A-21 and A-27, §6 deliverables);
- `tasks.md` 4.3;
- `docs/reviews/owner-decision-review-2026-11-28.md` (A-21 and A-27 rows, D-029 row);
- `conformance/cases/001-golden/expected-exit-code.txt`.

**Check run:** `python3 -I tools/check_openspec.py` reports `40 requirements checked: OK`.

### Per-finding status

| Finding | Status | Evidence | Contradicts `test.md` or other specs? |
|---|---|---|---|
| F-01 | Resolved | console-session/Runtime Environment adds binding SHALL requirements. The system is a console program with no GUI or web interface; it needs no network, server process or third-party service at runtime; state is in memory and does not persist. There are two scenarios, "Runs offline" and "State is not persisted". NFR-1 to NFR-3 now point to the new requirement, and the §3 index lists it. design.md maps both scenarios to `SessionTests` tests. | No. It restates the brief's constraints. The "Runs offline" expected exit code `1` matches the golden case, which contains an overlap error. "State is not persisted" agrees with hall/Hall Required For Scheduling and with A-21. |
| F-02 | Resolved | §6 now places `conformance/` under Requirements document (as part of the spec, not product code). It places `docs/decisions.md` and `tools/` under Agent instructions, with `tools/` labelled dev-time tooling, not product code. tasks.md 4.3 tells the README to label the deliverables exactly as §6 does. | No. Classing `tools/` as instruction material rather than code is a stated, reasonable reading of "no code". |
| F-03 | Resolved | project.md now says "framework-dependent console app that needs only the .NET 10 runtime (included in the SDK)". This agrees with design.md and with tasks.md 4.3, which lists the .NET 10 SDK as a prerequisite. | No. |
| F-04 | Resolved | A-27 states the "active bookings" reading of "ever", with a Why, a Trade-off and rejected alternatives. The decision review pack copies it verbatim. | No. It agrees with booking/No Double Booking and booking/Booking Cancellation. |
| F-05 | Resolved | A-21's Trade-off now says two running copies keep separate, unsynchronised inventories and that single-instance use is assumed. The decision review pack copies it verbatim. tasks.md 4.4 already covers A-21 in the assumptions note. | No. |

### Re-classification

- **B-21** (agent-instructions deliverable): PARTIALLY FULFILLED → **FULFILLED** (F-02 resolved).
- **B-37** (reproducibility criterion): PARTIALLY FULFILLED → **FULFILLED** (F-02 resolved).
- B-11, B-12 and B-14 stay FULFILLED. Their F-01 caveat is removed, because the constraints are now binding spec
  requirements.

| Status | Count | Items |
|---|---|---|
| FULFILLED | 33 | B-01 to B-18, B-20, B-21, B-25 to B-28, B-30 to B-37, B-40 |
| PARTIALLY FULFILLED | 0 | none |
| NOT FULFILLED | 0 | none |
| NOT YET APPLICABLE (planned concretely) | 7 | B-19, B-22, B-23, B-24, B-29, B-38, B-39 |

### New issues

| ID | Severity | Finding | Suggested fix |
|---|---|---|---|
| N-01 | minor | `docs/decisions.md` D-015's assumptions index still says "A-01 to A-22 and A-24 live in `docs/requirements.md` §5". It leaves out A-25, A-26 and the new A-27. CLAUDE.md Rule 2 says `docs/decisions.md` indexes the A-NN entries. The gap existed before this fix round, and adding A-27 widens it. | Add a new decision entry, or an index line, that supersedes the D-015 index and covers A-01 to A-27 (A-23 withdrawn). Do not edit D-015 silently. |
| N-02 | minor | Runtime Environment says "The only external resources it SHALL use are standard input, standard output, standard error and, in file mode, the named file." Read literally, "SHALL use" obliges the program to use all four. In fact standard error is written only on a fatal failure, and the file is read only in file mode. The sentence also leaves unstated that the language runtime and its standard library are not "external resources". There is no behavioural effect. | Reword: "It SHALL NOT use any external resource other than standard input, standard output, standard error and, in file mode, the named file. The language runtime and its standard library are not external resources." |
| N-03 | minor | The GIVEN of the "Runs offline" scenario ("the machine has no network connectivity") is not reproduced by the planned test. design.md's `SessionTests.RunsOffline` runs the golden input in-process on whatever machine runs the tests, and relies on the program being offline by construction. The design is honest about this, but the scenario's precondition is never exercised. | Either reword the design note to say the test checks the output and that offline operation is guaranteed by construction (no runtime package references and no network APIs), or add an optional manual check to the README (run the conformance suite with networking disabled). |

None of the new issues contradicts `test.md` or the other specs, and none affects observable behaviour.

### Verdict

**PASS.** All five original findings are resolved. Every applicable brief item is FULFILLED (33). The 7 not-yet-applicable
items are planned concretely. No blocker or major findings remain; the three new findings (N-01 to N-03) are minor.
