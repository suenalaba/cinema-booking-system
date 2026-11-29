# Owner Decision Review — 2026-11-28

Required by D-023 and CLAUDE.md Rule 5. This is the first pack, so it lists **all** final decisions. Full text:
`docs/decisions.md` (D-NNN) and `docs/requirements.md` §5 (A-NN). The normative behaviour is in
`openspec/changes/add-cinema-seat-booking/specs/`.

**Review trail:**
- r1 and arbitration;
- r2;
- r3 and its verification;
- r4 (owner change requests);
- r5 (verification of r4): FAIL, with 1 major and 7 minor findings, all fixed mechanically (D-027).
- Brief compliance, an independent `test.md` vs specs check (D-028): see `docs/reviews/2026-11-28-brief-compliance.md` and its re-check.

All are in `docs/reviews/`.

## 0. Owner answer recorded
The owner confirmed that the run mode is chosen at startup (D-028). A-17 and A-25 stand.

## 1. What changed since the last presentation (D-023 to D-026)
| Change | Decision | Why | Trade-off |
|---|---|---|---|
| Run modes (A-17) | No arguments = interactive mode (stdin, prompt only on a terminal). `--file <path>` = file mode. Any other argument list is an error (exit 2). | Owner asked for a user choice. One interpreter serves both, so output is identical. | A file can't be run and then continued interactively in one session |
| File-mode details (A-25) | Any second argument is a literal path. No command echo. Output identical to `app < file`. Unopenable file: `Error: Cannot read file '<path>'.`, exit 2, no banner. Stdin is never read and no prompt is shown, even from a terminal. | One output contract, covered by conformance cases 018 and 024 to 028. Works in shells without `<` (PowerShell). | Output doesn't show which command produced each line. No `--echo` or `-f`. |
| SGT (A-26) | All times are Singapore Time, fixed UTC+08:00 for every date. Ranges are printed `... to ... SGT`. The banner says `All times are SGT (UTC+08:00).` The date error says `(SGT)`. The host time zone is ignored. | Owner requirement, made explicit. A fixed offset needs no tz database and is identical in every language. | Singapore's historical offsets (UTC+07:30 until 1981) are ignored. No input in other zones. |
| Decision documentation (D-023, D-024, D-026) | Every decision has a Why and a Trade-off. Reasons the owner didn't give are labelled as the agent's understanding. This pack is presented at every approval gate. | Owner request | More documentation. Backfilled reasons are partly interpretation. |
| Runner (D-025) | Conformance cases run inside their own directory | File-mode paths stay machine-independent | The runner command needs absolute paths |

## 2. Decision log (D-NNN)
| ID | Decided by | Decision | Why | Trade-off | Reviewed in |
|---|---|---|---|---|---|
| D-001 | Owner | Never assume; document every decision; reproducible code; adversarial review before and after implementation | Owner gave no reason. Agent's understanding: the brief assesses written assumptions and reproducibility. | Slower progress, more agent cost | — |
| D-002 | Owner | Ask clarifications one at a time, in plain text | Owner's stated preference | More turns | — |
| D-003 | — | Withdrawn (a proposal had been logged as a decision) | Proposals don't belong in the log | — | initial review |
| D-004 | Owner | C# on .NET 10 | Owner: "because it's the LTS" | .NET SDK needed (not installed yet). More verbose than scripting languages. | — |
| D-005 / D-007 | Owner | xUnit v2 | Owner gave no reason. Agent's understanding: most examples available, so AI generates it reliably. | NUnit's constraint model and xUnit v3 features are given up | — |
| D-006 | Agent (delegated) | Built-in xUnit `Assert` only | Owner's criterion: what AI generates most reliably. No dependency or licence risk. | Less fluent failure messages | — |
| D-008 | Owner | Agent decides; sub-agent reviews; arbiter on deadlock; owner asked only rarely | Owner gave no reason. Agent's understanding: speed, with the owner involved only on deadlock. | Owner sees decisions later (this pack mitigates that) | — |
| D-009 | Agent | Tooling: `global.json` 10.0.100 (roll forward), classic `.sln`, Core/Cli/Tests projects, warnings as errors, lockfiles, pinned xUnit packages, `dotnet format` | Reproducible builds, the formats agents know best | Not the newest `.slnx` or xUnit runner 3.x | r1 to r3 |
| D-010 / D-017 | Agent | Review mechanics: severities, 3-round cap, arbiter, report naming, triage section | Consistent, comparable reviews with a stopping rule | The cap may end discussion early (mitigated by a focused verification) | r1 to r3 |
| D-011 | Owner | OpenSpec format; language-neutral specs; identical behaviour in any language, checked by the conformance suite | Owner gave no reason. Agent's understanding: the spec as single source of truth proves reproducibility. | Large spec effort, ASCII-only text, very exact rules | r2, r3 |
| D-012 | Agent | OpenSpec format without its CLI | The CLI needs Node ≥ 22.20 (this machine has Node 18) | No `openspec validate`. Replaced by `tools/check_openspec.py`. | r2 |
| D-013 | Arbiter | No console concurrency demo; no cancel name check; unique titles; arguments rejected (item 4 since superseded in part by D-023) | Determinism and scope versus usability, weighed per item | Listed per item in the ruling | arbitration report |
| D-014 / D-025 | Agent | Conformance cases (input, exact stdout, exit code, optional args); POSIX `sh` runner run inside each case directory | Language-neutral; relative paths keep expected output machine-independent | Needs a POSIX shell. The runner command needs absolute paths. | D-014: r2, r3. D-025: first reviewed in r4. |
| D-015 | Agent | Normative requirements moved into OpenSpec; `docs/requirements.md` becomes the assessor overview | Required by D-011 | Two documents to keep consistent | r2 |
| D-016 | Owner | No implementation before the owner explicitly approves the requirements | Owner gave no reason. Agent's understanding: validate scope before code. | Waiting | — |
| D-018 | Agent | Dev-time Python tools: spec checker and case generator | The promised checks become reproducible | Python needed for spec maintenance (not at runtime) | r3 |
| D-019 | Agent | Accept all r2 findings; keep ASCII (A-24) with a corrected rationale | Every finding was valid | Bigger, stricter spec. The code-point alternative is given up. | r3 |
| D-020 | Agent | `InvariantGlobalization=true` | No culture or ICU influence on output | No culture-specific formatting (none is needed) | verify-r3 |
| D-021 / D-022 | Agent | Focused verification after round 3; spec gate passed | Substantive fixes still need independent checking | One extra sub-agent run. Minor notes fixed without re-review. | verify-r3: PASS |
| D-023 | Owner | Interactive and file modes; SGT; every decision with Why and Trade-off, presented for review | Owner request | More documentation; see A-17, A-25, A-26 | r4; r5 (fixed, D-027) |
| D-024 | Agent | Why/Trade-off backfill for older entries | Required by D-023 | Reasons added after the fact are partly the agent's interpretation | r4; r5 (fixed, D-027) |
| D-026 | Agent | Affects backfill; accept all r4 findings | Every finding was valid | 28 conformance cases to maintain | r5 (fixed, D-027) |
| D-028 | Owner | Mode chosen at startup is confirmed. An independent brief-compliance check runs before every owner approval. | Owner request. Agent's understanding of the reason: nobody had yet checked the specs against the original brief. | One more sub-agent run per approval gate | — |
| D-029 | Agent | Apply all brief-compliance findings: Runtime Environment requirement, deliverables classification (`conformance/`, `tools/`), A-27, A-21 single-instance trade-off | Each closes a traceability gap against the brief | One more requirement and two scenarios | brief-compliance re-check |
| D-030 | Agent | Complete assumptions index (A-01 to A-27); Runtime Environment wording; RunsOffline note | Log completeness, precise SHALL | Offline operation guaranteed by construction, not by an automated network-off test | brief re-check |
| D-027 | Agent | Accept all r5 findings, fixed mechanically with no further review round (Rule 4) | Every finding was valid and none involved a choice | These edits get no independent re-check before owner review (the implementation review re-reads them) | — |

## 3. Requirement assumptions (A-NN), copied from `docs/requirements.md` §5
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
| A-24 | Titles and names are printable ASCII. Whitespace means only space and tab. UTF-8 is decoded with maximal-subpart replacement. Numbers are compared at arbitrary precision. | Pins every behaviour that differs between languages (D-011). ASCII is a simplicity choice that avoids normalisation and invisible-character issues (r2 F-23). | No accented or non-Latin titles or names | Code-point length; full Unicode |
| A-25 | **File mode (D-023):** `--file <path>` (exact, case-sensitive; any second argument, including empty or `-`, is a literal path) reads the file with the same decoding as stdin. No prompt, no echo of commands. Output and exit code are identical to `app < file`. An unopenable file prints `Error: Cannot read file '<path>'.` and exits 2, with no banner. | One output contract for both ways of running a script, so conformance covers both. It also works where `<` redirection isn't available (e.g. PowerShell). | The output doesn't show which command produced which line. Short aliases such as `-f` aren't accepted, and there's no option to echo each command. Non-ASCII paths display as the platform supplies them. | Echoing each command (or an `--echo` option); a positional path argument; `-f` aliases |
| A-26 | **SGT (D-023):** every date-time is Singapore Time, a fixed UTC+08:00 offset for all dates, entered and displayed as wall-clock time. Every range is labelled `SGT`, the banner states it, and the date error names it. Nothing is converted, and the host time zone has no effect. | The owner requires SGT and wants it explicit. A fixed offset with no DST needs no time-zone database and is identical in every language. | Singapore's historical offsets (e.g. UTC+07:30 in use until the end of 1981) are deliberately ignored. Times can't be entered in other zones. Output lines are 4 characters longer. | Using the host's local time; a tz-database zone (`Asia/Singapore`); showing a UTC offset in each line |
| A-27 | "No two customers can ever book the same seat" means a seat of a showing is never held by two **active** bookings at the same time. Once a booking is cancelled, its seats can be booked again. | Cancellation (A-14) must return seats to sale, otherwise a cancelled seat would be lost for the showing. The cancelled booking record stays visible (`booking <id>`). | A seat can have several bookings over time (at most one active). There's no history beyond the cancelled booking records. | Seats permanently blocked after cancellation; no cancellation |

## 4. What the owner is asked to do
Review the decisions above and the specs, then either approve the OpenSpec functional and non-functional
   requirements (which unlocks implementation under D-016) or name the decisions to change.
