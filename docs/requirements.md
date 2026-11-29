# Requirements — Cinema Seat Booking (v0.4)

This is the document to read first. It explains how the brief (`test.md`) was interpreted: the scope, the tech
stack and why, and every assumption with its rationale. The **normative** behaviour is in the language-neutral
OpenSpec specs and the conformance suite, which this document indexes. If the two ever disagree, the specs win.

| What | Where |
|---|---|
| Normative specs (current truth) | `openspec/specs/<capability>/spec.md` (archived from change `add-cinema-seat-booking`, D-036) |
| Conformance suite (byte-exact acceptance tests, any language) | `conformance/` |
| Project context, stack, conventions | `openspec/project.md` |
| C# design (layout, types, test list) | `openspec/changes/archive/2026-11-29-add-cinema-seat-booking/design.md` |
| Decision log (owner, process, tooling) | `docs/decisions.md` |
| Agent instructions | `CLAUDE.md`, `.claude/skills/`, `docs/prompts/`, `docs/decisions.md`, `tools/`, and the archived `design.md`/`tasks.md` (full list in §6) |

## 1. Interpretation in one paragraph
A single console program reads text commands in one of two user-selected **run modes**: **interactive mode**
(no arguments; commands come from standard input, with a `> ` prompt on a terminal) or **file mode**
(`--file <path>`; commands come from a script file). An operator uses these commands to:
- configure the hall's rows and seats per row;
- add movies, each with a title and duration;
- schedule showings on any date, in **Singapore Time (SGT, fixed UTC+08:00)**, with no overlaps in the one hall;
- book specific seats for a customer, one or more per booking, all-or-nothing;
- view seat maps, cancel bookings and look bookings up.

**Concurrency scope:** the console reads and executes one line at a time, so "simultaneous requests" can't arise
from a single console session. The guarantee is enforced inside the booking service with explicit locking, and proved
by multi-threaded automated tests that every implementation must include (D-013).

State lives in memory for the duration of the run. The core service is thread-safe, so no seat of a showing can ever
be held by two active bookings, even under concurrent requests. Every output byte is specified, so implementations in
any language behave identically (owner decision D-011).

## 2. Tech stack and justification
- **C# on .NET 10.** The owner chose it because .NET 10 is the current LTS release (D-004). It also suits the task:
  strong typing, a simple and reliable `lock` primitive for the concurrency guarantee, and a console app that needs
  no runtime infrastructure.
- **xUnit v2 with built-in `Assert`** (D-005, D-006, D-007). The most widely used .NET test stack, which AI agents
  generate most reliably.
- Exact pins and minor tooling: D-009. Conformance runner: POSIX `sh` (D-014).

## 3. Capabilities and requirements index

| Capability | Requirements |
|---|---|
| console-session | Text Conventions · Runtime Environment · Run Modes · Input Decoding And Line Splitting · Interactive Prompt · Incremental Processing · Blank And Comment Lines · Tokenisation · Command Dispatch · Echoed Tokens · Entity Identifier Syntax · Whole Number Arguments · Output Format · Help · Session End And Exit Code · Unexpected Error Containment |
| hall | Hall Configuration · Hall Reconfiguration · Hall Lock After Scheduling · Hall Required For Scheduling |
| movies | Movie Creation · Unique Movie Titles · Movie Identifiers · Movie Listing |
| showings | Singapore Time · Showing Summary · Showing Scheduling · Showing Overlap Prevention · Showing Identifiers · Showing Listing · No Current Time |
| seat-map | Seat Map Display |
| booking | Seat Notation And Order · Seat Booking · All-Or-Nothing Booking · Booking Identifiers · No Double Booking · Booking Cancellation · Booking Lookup · Booking Listing |

### Non-functional requirements
| ID | Requirement | Where enforced |
|---|---|---|
| NFR-1 | Console application only, no GUI or web [BRIEF] | console-session/Runtime Environment |
| NFR-2 | No external infrastructure at runtime. State is in memory only (A-21). [BRIEF] | console-session/Runtime Environment |
| NFR-3 | Fully offline at runtime. Network is used only to restore packages at build time. Tests run offline after restore. [BRIEF] | console-session/Runtime Environment |
| NFR-4 | Thread-safe, atomic booking with explicit synchronisation, and multi-threaded tests in every implementation [BRIEF; D-013] | booking/No Double Booking |
| NFR-5 | Cross-language reproducibility: byte-identical stdout and exit codes, verified by `conformance/` [OWNER D-011]. A regeneration in the same language must also have the same structure (files, build files, types, signatures per design.md). Identical method bodies are not required [OWNER D-043]. | CLAUDE.md Rule 3, `conformance/` (process/quality requirement, not a behaviour spec) |
| NFR-6 | Code quality: warning-free build, nullable enabled, layered design, tests for every scenario [BRIEF] | `openspec/changes/archive/2026-11-29-add-cinema-seat-booking/design.md` (quality requirement, not a behaviour spec) |
| NFR-7 | `README.md` with build, test, run (interactive and scripted), conformance, concurrency tests and setup-script workarounds [BRIEF; D-013] | `openspec/changes/archive/2026-11-29-add-cinema-seat-booking/tasks.md` 4.3 (documentation requirement) |

## 4. Scope
**In scope:**
- hall configuration, movies, showings over multiple dates;
- seat maps, multi-seat booking, cancellation, booking lookup and listing.

**Out of scope:**
- pricing, payment, seat categories, seat holds or expiry;
- automatic seat allocation;
- editing or deleting movies and showings, multiple halls;
- users, roles, authentication;
- persistence between runs, time-zone conversion (all times are fixed SGT), a clock;
- running a file and then continuing interactively in the same session.

## 5. Assumptions
Each assumption was drafted by the agent under the owner's delegated model (D-008), challenged by an adversarial
reviewer sub-agent, and arbitrated where disputed (D-013). Under D-023, each one states **Why** and **Trade-off**. The
owner reviews them in the decision review pack.

| ID | Assumption | Why | Trade-off (what is given up) | Alternatives rejected |
|---|---|---|---|---|
| A-01 | The out-of-scope list in §4 | Keeps the system small, complete and fully specifiable. The brief requires only hall setup, titles, showtimes and safe booking. | Features a real cinema would want (pricing, holds, auto-allocation) are missing | Pricing or categories; holds; auto-allocation |
| A-02 | No notion of current time; past start times are accepted | A clock makes output depend on the run date, which breaks byte-exact reproducibility | The system can't stop bookings for showings that have already happened | An injectable clock that rejects the past |
| A-03 | Rows 1–26, seats 1–30. The hall can be reconfigured until the first showing and is required only for scheduling. | 26 = single-letter rows. 30 keeps the map ≤ 91 columns. The lock prevents orphaned booked seats. | Very large halls (more than 26 rows or 30 seats) can't be modelled. The hall can't be resized later. | Multi-letter rows; a set-once hall; hall as a CLI argument |
| A-04 | `A1` style seats, case-insensitive input, no leading zeros, row A nearest the screen, seat 1 leftmost | The common cinema convention, quick to type | `A01` is rejected, not accepted | Numeric (row, col) pairs |
| A-05 | A movie has a title (1–100 characters) and a duration of 1–600 minutes | Duration is needed to prevent overlaps. 100 characters fits a terminal line. 600 minutes covers the longest screenings and rejects typos. | No other metadata (rating, genre). Screenings longer than 10 hours are impossible. | Title only; unbounded values |
| A-06 | Titles are unique, compared case-insensitively on ASCII letters only | The showing summary has no movie ID, so duplicate titles would be ambiguous. ASCII folding is identical in every language. | Remakes need a distinguishing title, e.g. `Dune (2021)` | Allowing duplicates; Unicode case folding |
| A-07 | Multiple dates, entered as `yyyy-MM-dd HH:mm` (24-hour) SGT wall-clock time, years 0001–9999, end ≤ 9999-12-31 23:59 | Unambiguous, sortable, representable in common date libraries | No 12-hour or other date formats are accepted | A single day; free-form dates |
| A-08 | No overlapping showings (half-open intervals). No cleaning gap. | One hall can't show two films at once. Any gap length would be arbitrary. | Back-to-back showings leave no time to clean the hall | Allowing overlap; a fixed gap |
| A-09 | Sequential per-type IDs `M`/`S`/`B` + n, assigned only on success, never reused | Deterministic and short | IDs are guessable (acceptable: there is a single trusted operator) | GUIDs; one global counter |
| A-10 | One booking = 1..n chosen seats of one showing, no adjacency rule | The brief says "book seats" (plural). Group booking needs no allocation policy. | Groups can be split across the hall if the operator picks seats that way | One seat per booking; forced adjacency |
| A-11 | No automatic allocation | See A-01. Avoids picking one of many competing "best seat" policies. | The operator must choose seats by hand | "Best available" algorithms |
| A-12 | Customer identified by name only (1–50 printable ASCII characters), not unique | Enough to label a booking. There is no authentication requirement. | Two customers with the same name can't be told apart except by booking ID | Email; accounts |
| A-13 | All-or-nothing bookings | A group wants all of its seats or none | A partly available request must be retried with other seats | Partial bookings |
| A-14 | Whole-booking cancellation with no identity check | One trusted operator acts for every customer. A name check would be pointless, since `bookings` shows the names (D-013). | Anyone at the console can cancel any booking. Individual seats can't be cancelled. | Cancel requiring a name; per-seat cancel |
| A-15 | Fixed sort orders for every listing and seat list | Deterministic output | No custom sorting | Insertion order |
| A-16 | Fixed-width ASCII seat map with the screen at the top | Deterministic and portable | Plain look, no box-drawing or colour | Box-drawing or coloured maps |
| A-17 | **Revised (D-023):** commands come from one source per session: standard input in interactive mode, or a file in file mode. Any argument list other than none or `--file <path>` is rejected with exit code 2. | The owner asked for a user choice of interactive or file mode. One interpreter serves both, so behaviour is identical. Rejecting unknown arguments stops `app setup.txt` from silently ignoring the file and waiting for typed commands. | A file can't be run and then continued interactively in the same session (workarounds: `cat setup.txt - \| app`, or pasting lines). Only one option exists. | A menu UI; a separate script language; combined file-then-interactive mode; ignoring unknown arguments |
| A-18 | Errors never end the session. Exit code 0 if no errors, 1 if any error, 2 for invalid arguments, an unreadable file or a fatal failure. | Interactive users can fix typos, and scripts can still detect failure | A script keeps running after an error, so later commands may act on unexpected state | Fail-fast file mode |
| A-19 | All output goes to stdout (the only exception is the `Fatal error.` notice on stderr), as UTF-8 with `\n` line endings, culture-free formatting and singular/plural nouns | Byte-identical transcripts on every OS and in every language | Errors can't be separated from normal output by stream | Errors on stderr |
| A-20 | A closed set of exact error messages and a fixed validation order per command | Reproducibility and testability | Only the first error is reported per command (except taken seats, which are all listed) | Free-form messages; reporting every error |
| A-21 | In-memory state only | The brief allows it, and it removes file I/O failure modes. File mode makes setup repeatable. | Everything is lost when the program exits. Two copies of the program running at the same time keep separate, unsynchronised seat inventories: single-instance use is assumed. | SQLite or JSON persistence |
| A-22 | Concurrency is enforced and tested at service level. The console is sequential. | In-memory state belongs to one process, and tests can produce truly simultaneous requests (D-013) | Concurrency can't be demonstrated from the console itself | Multi-process safety; a console simulate command |
| A-24 | Titles and names are printable ASCII. Whitespace means only space and tab. UTF-8 is decoded with maximal-subpart replacement. Numbers are compared at arbitrary precision. | Pins every behaviour that differs between languages (D-011). ASCII is a simplicity choice that avoids normalisation and invisible-character issues (r2 F-23). | No accented or non-Latin titles or names. Titles and names may contain the output separators (` \| `, `, `, ` to `), so listing lines are for people to read and can't always be split back into fields by a machine (edge-case testing F-02). | Code-point length; full Unicode; forbidding separator characters |
| A-25 | **File mode (D-023):** `--file <path>` (exact, case-sensitive; any second argument, including empty or `-`, is a literal path) reads the file with the same decoding as stdin. No prompt, no echo of commands. Output and exit code are identical to `app < file`. An unopenable file prints `Error: Cannot read file '<path>'.` and exits 2, with no banner. | One output contract for both ways of running a script, so conformance covers both. It also works where `<` redirection isn't available (e.g. PowerShell). | The output doesn't show which command produced which line. Short aliases such as `-f` aren't accepted, and there's no option to echo each command. Non-ASCII paths display as the platform supplies them. | Echoing each command (or an `--echo` option); a positional path argument; `-f` aliases |
| A-26 | **SGT (D-023):** every date-time is Singapore Time, a fixed UTC+08:00 offset for all dates, entered and displayed as wall-clock time. Every range is labelled `SGT`, the banner states it, and the date error names it. Nothing is converted, and the host time zone has no effect. | The owner requires SGT and wants it explicit. A fixed offset with no DST needs no time-zone database and is identical in every language. | Singapore's historical offsets (e.g. UTC+07:30 in use until the end of 1981) are deliberately ignored. Times can't be entered in other zones. Output lines are 4 characters longer. | Using the host's local time; a tz-database zone (`Asia/Singapore`); showing a UTC offset in each line |
| A-27 | "No two customers can ever book the same seat" means a seat of a showing is never held by two **active** bookings at the same time. Once a booking is cancelled, its seats can be booked again. | Cancellation (A-14) must return seats to sale, otherwise a cancelled seat would be lost for the showing. The cancelled booking record stays visible (`booking <id>`). | A seat can have several bookings over time (at most one active). There's no history beyond the cancelled booking records. | Seats permanently blocked after cancellation; no cancellation |

(A-23 was withdrawn and replaced by owner decision D-011.)

## 6. Deliverables
| Brief deliverable | Location |
|---|---|
| Requirements document | this file, plus `openspec/` (normative specs) and `conformance/` (the byte-exact acceptance suite: data plus a POSIX `sh` runner; part of the spec, not product code) |
| Agent instructions | `CLAUDE.md`, `.claude/skills/`, `openspec/project.md`, `openspec/changes/**/design.md` and `tasks.md` (archived changes under `openspec/changes/archive/`), `docs/prompts/`, `docs/decisions.md` (decision log), and `tools/` (dev-time spec tooling: the spec checker and the conformance-case generator; **not product code**, and part of the instruction set for reproduction) |
| Source code + build/run instructions | `src/`, `tests/`, `README.md`, plus `examples/` (usage examples, added after the archived change, D-037) |
| Assumptions & trade-offs note | `docs/assumptions-and-tradeoffs.md` |
