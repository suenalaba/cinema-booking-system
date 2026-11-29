# Adversarial review: mode `spec`, subject `requirements-v0.2`, round 1

- **Date:** 2026-11-28
- **Reviewer:** fresh sub-agent (did not author the material)
- **Skill:** `.claude/skills/adversarial-review/SKILL.md`, mode `spec`, severity per D-010

## Inputs

| File | shasum -a 256 |
|---|---|
| `test.md` | `7df15e1aa7633ffbda6b9656b9729e404b543a37174a0612eb8e1be094c8effa` |
| `CLAUDE.md` | `7872412d32178c22627c209f4fce5f86daa7931210255c421df3607faa99310d` |
| `docs/decisions.md` | `555fd96088b10bce27f0e59388390862dec79a24ef2ff4f2f31c29468a2ac42b` |
| `docs/open-questions.md` | `9674a29f2e21fb6366565eedc627cd211fd9e7ca8afed10ae151a6059cbca6a2` |
| `docs/prompts/00-owner-instructions.md` | `bb734084a3a46702a3c883726085402ca3233e71a33bb2aef238b57bfdc284e7` |
| `.claude/skills/adversarial-review/SKILL.md` | `d2b1ffbcfbd6a77fac80ec7067cb76f30b14b9d71542a635a4b39846cad369ff` |
| `docs/requirements.md` (v0.2) | `6f73c2cc568bf99e35d355a79482357fe785304ebf6280d30bf2d9921512aeea` |

`docs/design.md` does not exist yet. Per the review brief, its absence is not a finding.

## Findings table

| ID | Severity | Location | Finding | Suggested fix or question |
|---|---|---|---|---|
| F-01 | blocker | requirements.md NFR-4 (l.307); test.md "Submission" | The brief says: "State what you picked and why in the requirements document." NFR-4 states C#/.NET 10 and xUnit but gives no reason. It only points to `decisions.md`. The requirements document itself does not say why. | Add a short justification to NFR-4, e.g. ".NET 10 is the current LTS release (owner, D-004); xUnit v2 with built-in Assert is chosen because agents generate it most reliably (D-005 to D-007)". |
| F-02 | major | A-23, NFR-9, D-010 item 8 vs D-001 item 3, CLAUDE.md Rule 1 last bullet, Rule 3 | The owner's words (D-001 item 3, verbatim) are "the exact same set of code needs to be generated". A-23, an agent assumption, turns this into "the same observable behaviour, layout, names and test list". D-010 item 8, an agent decision, leaves private details to the implementing agent. But CLAUDE.md says "An owner decision always overrides an agent decision", and Rule 3 still says "leave no implementation choice open". An agent assumption is weakening an owner instruction without the owner agreeing. The instruction set also contradicts itself: Rule 3 vs D-010.8. | Counter-position below (A-23). Either get the owner to confirm the reading (this is exactly the "rare case" for escalation, because the agent cannot override the owner), or change Rule 3 so it matches D-010.8 and record that change as superseding D-001 item 3 with owner approval. |
| F-03 | major | §6 E-INTERNAL (l.266); NFR-6 | `Unexpected error: {exception message}`: the exception message text depends on the runtime and the culture, and it can contain newlines, which breaks the "every error is one line" rule. Not specified: whether E-INTERNAL counts towards exit code 1, and how NFR-6 ("every error code" tested) can test it without a defined fault injection point. | Use fixed text, e.g. `Error: An unexpected error occurred.`, with no exception message. State that it counts as an error for the exit code. Say that the test injects a faulting service through a seam named in design.md, or exempt E-INTERNAL from NFR-6 explicitly. |
| F-04 | major | FR-8, §5.1 showing summary | End-time overflow is not defined. `add-showing M1 9999-12-31 23:00` with duration 148 gives `start + duration` > `DateTime.MaxValue`. In .NET this throws, so the result is E-INTERNAL with runtime text (F-03), or something else, depending on the implementer. | Add a rule. For example: the year must be 2000–2099, or "if start + duration is later than 9999-12-31 23:59, then E-DATETIME". Give the exact message. |
| F-05 | major | §4.1 (l.122), §6 last sentence (l.270) | Entity ID leading zeros and size are not defined. Does `S01` (or `s001`) resolve to `S1`, or count as not found? What about `S0`, or `S99999999999` (beyond int)? "`M`/`S`/`B` + digits form" allows all of these. | Fix the ID pattern as `^[MmSsBb][1-9][0-9]*$`, so that anything else (including leading zeros and `0`) is not found. State that lookup must not overflow (compare as a string, or treat numbers that don't fit in int as not found). Also say "digits" means ASCII `0-9`. |
| F-06 | major | FR-18 step 6 (l.90) | "with the first repeated seat reported" is ambiguous. For `book S1 X A1 B1 B1 A1`: is it A1 (the seat whose first occurrence comes earliest among the duplicated seats) or B1 (the first token that repeats an earlier one)? Also not stated: duplicates are found by canonical seat (so that `a1 A1` is a duplicate). | Say: "scan left to right and report the first token whose canonical seat equals that of an earlier token" (gives B1). Add the `a1 A1` case to the tests. |
| F-07 | major | §6 precedence (l.268–270), FR-4/FR-5 | For `add-movie`, the order of E-MOVIE-DUP relative to E-DURATION is not stated. For `add-movie Inception 0` when "Inception" already exists, one reading of "argument checks left to right" gives E-MOVIE-DUP (it is about the title argument). Another reading checks the duplicate as a state check after all format checks, like `hall` does with lock state and `add-showing` with overlap, and gives E-DURATION. | Say it explicitly: "`add-movie` checks title length, then duration, then duplicate" (consistent with hall/add-showing, where state checks come last), or the other order. |
| F-08 | major | FR-4, FR-15, FR-27, §4.1 | "Trimmed", "characters" and "whitespace" are not defined. (a) Trim: .NET `string.Trim()` removes all Unicode white space (U+00A0, U+2003, U+3000, `\v`, `\f`...), while the tokeniser splits only on space and tab. (b) Length: UTF-16 code units, code points, or text elements? A title of 60 emoji is 60 by one count and 120 by another. (c) FR-27 "first non-whitespace character" and "blank line": is a line made only of `\f`, `\v` or U+00A0 blank (ignored), or an unknown command? | Define them: "trim = remove leading/trailing U+0020 and U+0009 only" (or "`string.Trim()` with no arguments"). "Length = number of UTF-16 code units (`string.Length`)". "Blank = empty after removing spaces and tabs. Comment = first character other than space/tab is `#`." |
| F-09 | major | §5.1 (l.152), §5.2, FR-25 | Only the output encoding is fixed. The input encoding is not. On Windows, redirected stdin is decoded with the console/OEM code page by default, so a UTF-8 script with `add-movie "Amélie" 122` produces different bytes on different OSes. Line splitting is also unspecified (`\r\n`, a lone `\r`, a final line with no terminator). | Add: "standard input is decoded as UTF-8 (a BOM is ignored if present). A line ends at `\n`, and a trailing `\r` is removed. The last line may have no terminator." |
| F-10 | major | §5.1 (l.157), §6 placeholders (l.240) | "echo it exactly as typed" is ambiguous for quoted tokens. `seats "s 1"`: is the output `Showing 's 1' not found.` (token after quote removal) or `Showing '"s 1"' not found.` (raw text)? The same question applies to E-UNKNOWN with a quoted keyword, and to E-DATETIME and E-SEAT-FORMAT. | Define `{token}` as "the token's value after quote removal (§4.1)", and give one example. |
| F-11 | major | §5.3 table (l.175–182) | The success formats for `movies` and `bookings` are given only with `·` standing in for ` \| `. In raw Markdown the code span shows a backslash (`` ` \| ` ``). Appendix A shows the literal separator only for `showings`. No golden line covers `movies` or a non-empty `bookings`. An agent reading the raw file could print `·` or `\|`. | Give the literal lines in a fenced block outside the table, e.g. `M1 \| Inception \| 148 min` and `B1 \| Alice Tan \| A1, A2` written with a plain pipe. Add `movies`, `help`, a non-empty `bookings`, an E-USAGE case and a comment line to Appendix A (or to a second golden transcript). |
| F-12 | major | FR-25, §5.2 | The spec says nothing about command-line arguments. One agent may ignore them, another may treat `args[0]` as a script path, another may reject them with an error and an exit code. That is observable. | Add: "The program takes no command-line arguments. Any it is given are ignored." (or another fixed rule). |
| F-13 | major | A-22, A-21, NFR-5 | The brief's central guarantee, and its first illustrative question ("two simultaneous requests"), are met only inside unit tests. As shipped, the product has no concurrent path at all: one sequential stdin loop, one process. An assessor running the app cannot observe the guarantee. See the counter-position below. | Arbiter to decide. Minimum fix: state plainly in §1/NFR-5 and DL-4 that the shipped console is sequential and that the guarantee is proved at the service level by tests. Stronger option: see the counter-position. |
| F-14 | major | CLAUDE.md Rule 4, last bullet | "Review findings are triaged with the owner" contradicts D-008/D-010 and the skill's "After the review" section (the author triages, an arbiter breaks deadlocks, and the owner is asked only as a last resort). CLAUDE.md was updated for D-008 in Rule 1 but not in Rule 4. | Change it to: "Findings are triaged by the authoring agent per the skill. Deadlocks go to an arbiter, then the owner (Rule 1)." |
| F-15 | minor | §4.1 (l.119–120) | "titles and names cannot contain `"`" contradicts "A `"` inside an unquoted token is a literal character": `add-movie ab"cd 5` produces the title `ab"cd`. | Change it to "cannot contain `"` when quoted", or reject `"` inside unquoted tokens with E-QUOTE. |
| F-16 | minor | §4.1 | Leading and trailing spaces/tabs on a line are presumably ignored (no empty tokens), but this is not stated. | Add one sentence. |
| F-17 | minor | §5.3 `hall`, E-SEAT-RANGE, E-SEAT-TAKEN | No plural handling: `hall 1 1` → `Hall configured: 1 rows x 1 seats (1 seats).`; E-SEAT-RANGE gives `rows A-A, seats 1-1`. The output is fully determined, just clumsy. | Accept as is (and state that no pluralisation is intended), or define singular forms. |
| F-18 | minor | §5.2 | In interactive mode at EOF (Ctrl+D), the last `> ` is left with no newline, so the output does not end in `\n`. The spec does not say whether a newline is printed. Not stated either: every output line, including the last, ends with `\n`. | State both. |
| F-19 | minor | §5.1 (l.150–151) | "a crash outside the command loop" goes to stderr, but its text and exit code are not specified. | Fix them (e.g. message `Fatal error.` and exit code 2), or define them as out of contract. |
| F-20 | minor | FR-16, FR-18 step 5 | A seat token like `A99999999999` matches the pattern, so it must produce E-SEAT-RANGE. The spec should say the range check must not depend on an `int.Parse` that could overflow (otherwise E-INTERNAL). The same applies to whole-number arguments (already covered by §4.1). | Add: "a seat number that doesn't fit in an int is out of range". |
| F-21 | minor | FR-13, FR-23 | It is not said directly that `seats`/`bookings` with an unknown showing give E-SHOWING-NOT-FOUND. This is only implied by the general precedence rule. | State it in FR-13/FR-23. |
| F-22 | minor | FR-8 | "parsed exactly with the invariant culture" depends on `DateTime.ParseExact` quirks (how many digits `yyyy` accepts, year 0001). | Add explicit regexes `^[0-9]{4}-[0-9]{2}-[0-9]{2}$` and `^[0-9]{2}:[0-9]{2}$`, then a calendar-validity check. |
| F-23 | minor | FR-4, FR-15, §5.1 | Titles and names may contain control characters (ESC, etc.) and ` \| `. These are echoed raw, so ANSI sequences can reach stdout and list lines can become ambiguous. The output is still determined. | Optionally reject control characters (E-TITLE/E-NAME). Otherwise, accept and note it. |
| F-24 | minor | A-14 | Counter-position below: cancelling with no identity check, combined with sequential booking IDs, means anyone can cancel anyone's booking by guessing B1, B2, … | Arbiter. |
| F-25 | minor | A-06 | Counter-position below: unique titles block real cases (remakes with the same title), and the M-IDs already disambiguate. | Arbiter. |
| F-26 | minor | A-21, A-17 | Counter-position below: with in-memory state and a single stdin, nobody can load a setup script and then continue interactively. Every interactive demo has to retype the hall, movies and showings. | Arbiter. |
| F-27 | minor | CLAUDE.md Rules 1 and 2 | Rule 1 puts requirement decisions in `requirements.md` as `A-NN`. Rule 2 says *every* decision is recorded in `decisions.md` as `D-NNN`, with date, decided-by and affected requirements. The A-NN rows have none of those fields. Rule 2 also says to "keep the Q-NNN reference", but open-questions.md says only "Q-000 to Q-145 resolved by D-004 to D-010 and A-01 to A-23", with no Q→A mapping. | Make Rule 2 accept A-NN as the record for requirement assumptions (or add D entries). Add a Q→A/D mapping, or state that it is intentionally dropped. |
| F-28 | minor | decisions.md | D-003 is missing (the log goes D-002 → D-004), which looks like a silently removed decision (Rule 2). D-004 and D-005 still list "Still open" items that D-007 and D-009 have since resolved, and they are not marked updated. | Add a D-003 placeholder ("withdrawn/unused, reason") and annotate D-004/D-005. |
| F-29 | minor | CLAUDE.md | The D-010 item 9 gate ("implementation starts only after requirements.md and design.md PASS") and the 3-round limit are not in CLAUDE.md. "Source of truth" does not list `docs/design.md` or `docs/reviews/`. An agent that reads only CLAUDE.md and the skill could start implementing early. | Add both to CLAUDE.md Rule 4 and to Source of truth. |
| F-30 | minor | SKILL.md | (a) "Items already listed in open-questions.md don't count against a draft" is a loophole: an author could park a finding there to get a PASS. Under D-008, that file is meant only for owner escalations. (b) The output format has no "Triage" section, even though "After the review" step 1 expects one. (c) The earlier report `2026-11-28-spec-initial-drafts.md` does not follow the naming rule (it predates D-010, but is not noted). | (a) Limit the exemption to entries under "Escalations to owner". (b) Add an empty "Triage (author)" section to the template. (c) Note the legacy name in that report or in D-010. |
| F-31 | minor | D-008 "Interpretation", D-010 header | Both say the process-delegation interpretation was "flagged to the owner for possible override", but nothing tracks whether the owner saw it or answered. open-questions.md lists no escalations. | Record the flag as a tracked item, or record the owner's acknowledgement. |

## Mandatory check 1: Appendix A golden transcript walk-through

I checked every line against §3 to §6, byte-checking the spec file with `od -c`.

| Input | Expected line | Check | Result |
|---|---|---|---|
| (start) | `Cinema Seat Booking. Type 'help' for a list of commands.` | §5.2, printed even when redirected, no prompt | OK |
| `hall 3 5` | `Hall configured: 3 rows x 5 seats (15 seats).` | 3×5 = 15, §5.3 | OK |
| `add-movie "Inception" 148` | `Movie M1 added: Inception (148 min).` | quotes removed, M1 | OK |
| `add-movie Up 96` | `Movie M2 added: Up (96 min).` | M2 | OK |
| `add-showing M1 2026-12-01 19:00` | `Showing S1 added: Inception, 2026-12-01 19:00 to 2026-12-01 21:28.` | 19:00 + 148 min = 21:28 | OK |
| `add-showing m2 2026-12-01 20:00` | `Error: Showing overlaps with S1: Inception, 2026-12-01 19:00 to 2026-12-01 21:28.` | `m2` matched case-insensitively. [20:00, 21:36) overlaps [19:00, 21:28). The ID is shown in canonical form. No S-ID used up. | OK |
| `add-showing M2 2026-12-01 21:28` | `Showing S2 added: Up, 2026-12-01 21:28 to 2026-12-01 23:04.` | half-open, touching is allowed. 21:28 + 96 = 23:04. S2 because the failed command did not use up an ID (FR-10/A-09) | OK |
| `book S1 "Alice Tan" A2 a1` | `Booking B1 confirmed: Alice Tan, S1, seats A1, A2.` | sorted per FR-24, `a1`→`A1` | OK |
| `book S1 Bob a2 B3` | `Error: Seat(s) already booked: A2.` | B3 exists (rows A–C). A2 is canonical in E-SEAT-TAKEN. All-or-nothing, so B3 stays free | OK |
| `seats S1` | 8 lines | W = 1 + 3·5 = 16. SCREEN indent = floor((16−6)/2) = 5 spaces (verified). Header `" "+"  1  2  3  4  5"` (16 chars, verified). Row A `A  X  X  .  .  .`. No trailing spaces. Available 15 − 2 = 13 | OK |
| `showings` | `S1 \| … \| 13 of 15 available`, `S2 \| … \| 15 of 15 available` | ordered by start (S1 19:00 < S2 21:28). Counts are correct. Separator ` \| ` | OK |
| `cancel B1` | `Booking B1 cancelled. Seats released: A1, A2.` | | OK |
| `bookings S1` | `No active bookings for S1.` | B1 cancelled, B2 never created | OK |
| `booking b1` | 5 lines, `Status: Cancelled`, `Seats: A1, A2` | `b1` matched, output canonical, seats kept | OK |
| `exit` | `Goodbye.` | | OK |
| exit code | 1 | two `Error:` lines | OK |

No mismatch found. Gaps in what the transcript covers are listed in F-11.

## Mandatory check 2: help-line formatting

Usage lengths (counted by script): hall 25, add-movie 27, movies 6, add-showing 42, showings 8, seats 17, **book 43**, cancel 18, booking 19, bookings 20, help 4, exit 4. The longest is 43, as stated, so `PadRight(46)` always leaves at least 3 spaces (exactly 3 for `book`, 4 for `add-showing`). No line has trailing spaces, because every description is non-empty. **None found.**

## Mandatory check 3: inputs whose output the spec does not determine

| Input | Determined? |
|---|---|
| `hall x y` | Yes: E-ROWS (rows checked first). |
| `hall 3 5` after a showing exists | Yes: E-HALL-LOCKED after range checks. |
| `hall 0 99` | Yes: E-ROWS. |
| Tabs between tokens | Yes. Tabs inside quotes are kept and echoed raw. |
| `add-movie ab"cd" 5` / `"ab"cd` | Yes: literal / E-QUOTE. Contradicts the "cannot contain" note (F-15). |
| `""` as keyword | Yes: `Unknown command ''. …` |
| `add-movie "   " 5` | Yes: E-TITLE. |
| Line `#` or `   #x` | Yes: ignored. `"#x"` → E-UNKNOWN. |
| Line made only of `\f`, `\v`, or NBSP | **No** (F-08). |
| Unicode title length / trim | **No** (F-08), and input decoding (F-09). |
| `exit now` | Yes: `Error: Usage: exit`, session continues, exit code becomes 1. |
| `book` with malformed showing ID `book X1 Bob A1` | Yes: `Showing 'X1' not found.` |
| `seats S01` / `seats S0` / huge ID | **No** (F-05). |
| `seats "s 1"`: echo with or without quotes | **No** (F-10). |
| `book S1 X A1 B1 B1 A1` | **No** (F-06). |
| `add-movie <dup title> 0` | **No** (F-07). |
| `add-showing M1 9999-12-31 23:00` | **No** (F-04). |
| E-INTERNAL wording | **No** (F-03). |
| CLI arguments | **No** (F-12). |
| CRLF / UTF-8 input on Windows | **No** (F-09). |
| EOF mid-session exit code | Yes (same rule as `exit`). Trailing newline after the prompt **not** determined (F-18). |
| Prompt when stdin is a TTY and stdout is redirected | Yes: prompt is written to stdout. |
| Very long lines / many seat tokens | Yes (no limits; full token echoed). |
| `A99999999999` seat | Determined (E-SEAT-RANGE), but an overflow-crash risk is worth stating (F-20). |
| Hall with 1 seat per row: SCREEN indent | Yes: W = 4, max(0, −1) = 0. C# truncation and floor agree for all S (3S − 5 is even when negative). |

## Check 1: Hidden assumptions

- A-23 restates an owner instruction (F-02).
- "No other command needs the hall" (FR-3) is only true because no showings can exist without a hall. Fine.
- The brief requires the stack *reason* in the requirements doc (F-01).
- Otherwise every statement carries a tag. None further found.

## Check 2: Ambiguity

F-05, F-06, F-07, F-08, F-10, F-11, F-16, F-22.

## Check 3: Gaps

F-03, F-04, F-09, F-12, F-18, F-19, F-20, F-21.

## Check 4: Contradictions

F-02 (A-23/D-010.8 vs owner D-001 item 3 and CLAUDE.md Rule 3), F-14 (CLAUDE.md Rule 4 vs D-008/D-010), F-15 (quote rule), F-27 (Rule 1 vs Rule 2). FRs vs §4/§5/§6/§7: cross-references checked (FR-1…FR-28 ↔ §4.2 table ↔ §6 codes ↔ A-tags). All error codes are reachable, and every code referenced in the FRs exists in §6. No other contradiction found.

## Check 5: Untestability

E-INTERNAL cannot be triggered through the public interface yet, while NFR-6 requires a test for every error code (F-03). The concurrency iteration counts are deferred to design.md (accepted). None further found.

## Check 6: Reproducibility risk

All majors above. Also F-11: the golden transcript covers only about half of the output formats (no `help`, `movies`, non-empty `bookings`, E-USAGE, E-UNKNOWN, E-QUOTE, comments, prompt mode).

## Check 7: Brief compliance

Console-only, no infrastructure, offline: compliant (NFR-1 to NFR-3). All four deliverables are listed (DL-1 to DL-4). Not compliant: the stack justification is missing from the requirements document (F-01). The concurrency guarantee is only visible at the test level (F-13, a judgement call).

## Process check (CLAUDE.md and skill after D-008 and D-010)

F-02, F-14, F-27, F-28, F-29, F-30, F-31.

## Counter-positions on assumptions

Assumptions I accept without counter: A-01, A-02, A-03, A-04, A-05, A-07, A-08, A-09, A-10, A-11, A-12, A-13, A-15, A-16, A-17 (apart from the precision fixes above), A-18, A-19, A-20.

**A-22 (concurrency within one process, proved only by tests): counter-position.**
The brief's single hard requirement is "ensuring no two customers can ever book the same seat", and its first listed question is about *simultaneous requests*. Under A-22 together with the sequential console loop, the running product never processes two requests at once, so the guarantee holds trivially for any user of the deliverable. The real proof lives only in the test suite. An assessor judging "completeness vs stated scope" may read this as dodging the question. Alternatives, from cheapest up:
(a) Keep A-22, but say explicitly in §1, NFR-5 and DL-4 that the console is sequential and the service-level guarantee is what is being claimed. This is a wording change only.
(b) Add a deterministic demo command, e.g. `simulate <showingId> <seat> <attempts>`, which starts N parallel book attempts on the same seat and prints `Simulation: 1 of N attempts succeeded (B7).`. The count is deterministic even though the winner is not. The booking ID, though, comes from a shared counter, so the output would need to leave out the ID or make its assignment deterministic.
(c) Multi-process safety with a file-backed store and file locking. Rejected by me as too much scope.
I recommend at least (a), and suggest the arbiter consider (b).

**A-23 (reproducibility read as observable behaviour): counter-position.**
I agree with the substance (LLM output cannot be byte-deterministic). But the owner's instruction is verbatim "the exact same set of code". CLAUDE.md says an owner decision always overrides an agent decision, and Rule 3 still demands "no implementation choice open". An agent assumption cannot lawfully downgrade an owner instruction. The correct route is to escalate it to the owner as a single plain-text question (D-002), since this is precisely the "rare case" D-008 keeps for the owner. Until then, A-23 and D-010 item 8 should be marked "pending owner confirmation", and CLAUDE.md Rule 3 must be reconciled with whatever the owner says.

**A-14 (cancel with no identity check): counter-position.**
The rationale "No auth exists, so no check is possible" is wrong: a name check *is* possible and costs nothing. With sequential IDs (A-09), `cancel B1`, `cancel B2`… lets anyone cancel every booking. Alternative: `cancel <bookingId> <name>`, where the name must equal the booking's customer name (ordinal, case-insensitive, after trimming), with a new error E-NOT-OWNER. It is not security, but it is the same level of identity the system already uses for booking. The trade-off is one more argument and one more error code.

**A-06 (unique titles): counter-position.**
Every command refers to movies by `M`-ID, so duplicate titles create no ambiguity in input. Real programmes do repeat titles (remakes, re-releases such as "Dune" 1984 and 2021). The rule adds an error path, E-MOVIE-DUP, and a precedence question (F-07) for little benefit. Alternative: allow duplicates. Only display could be ambiguous, and the ID shown on every line already resolves that. Weak preference: I accept A-06 if F-07 is fixed.

**A-21 (in-memory only) together with A-17 (single stdin): counter-position.**
Because state is lost at exit and stdin is either a script or a terminal, a user cannot load a prepared setup and then book interactively. Every interactive demo must start by retyping `hall`, `add-movie` and `add-showing`. Cheap alternative that keeps everything in memory and offline: an optional command-line argument `<scriptPath>` that is run first (its lines echoed or not, as specified), followed by the interactive loop. Or a `run <path>` command. This also closes F-12. The trade-off is a little more surface and new error messages for a missing file.

## Verdict

**FAIL**: 1 blocker (F-01) and 13 major findings (F-02 to F-14). Nothing in `docs/open-questions.md` exempts any of them, since that file lists no escalations.

## Triage (author)

(to be completed by the authoring agent)

---

## Triage (authoring agent, 2026-11-28)

| Finding | Response | Action |
|---|---|---|
| F-01 | Accept | The stack and its justification go in `openspec/project.md` and `docs/requirements.md` |
| F-02 | Resolved by owner | D-011 (owner) redefines reproducibility as cross-language byte-identical behaviour. A-23 is withdrawn. CLAUDE.md Rule 3 is aligned. |
| F-03 | Accept | Fixed text `An unexpected error occurred.` It counts as an error for the exit code and is tested through a fault-injection seam (C# design) |
| F-04 | Accept | Start and end must both be ≤ 9999-12-31 23:59, otherwise E-DATETIME |
| F-05 | Accept | ID pattern `^[MSBmsb][1-9][0-9]*$` (ASCII). The number is compared at arbitrary precision. Anything else is not found. |
| F-06 | Accept | Duplicate = the first token whose canonical seat equals that of an earlier token |
| F-07 | Accept | add-movie order: title format, then duration, then duplicate |
| F-08 | Accept | Whitespace = U+0020 and U+0009 only. Titles and names are restricted to printable ASCII (U+0020 to U+007E), so length and case are unambiguous in any language. |
| F-09 | Accept | Input is decoded as UTF-8 (invalid bytes become U+FFFD), a leading BOM is dropped, `\n` is the terminator, one trailing `\r` is removed, and a final line without a terminator is processed |
| F-10 | Accept | The echoed token is its value after quotes are removed |
| F-11 | Accept | Literal examples in scenarios, plus a language-neutral conformance suite covering every command and error |
| F-12 | Accept | Command-line arguments are ignored |
| F-13 | Partially accept | State explicitly that concurrency is exercised only by automated tests. The `simulate` command is disputed and goes to arbitration. |
| F-14 | Accept | CLAUDE.md Rule 4 rewritten |
| F-15 | Accept | A `"` anywhere other than opening or closing a quoted token gives E-QUOTE |
| F-16 | Accept | Leading and trailing whitespace on a line is ignored |
| F-17 | Accept | Singular nouns when the count is 1 (`row`/`seat`) |
| F-18 | Accept | Nothing is printed at EOF. Every output line ends with `\n`; the prompt does not. |
| F-19 | Accept | A failure outside command processing writes `Fatal error.` to stderr and exits with code 2 |
| F-20 | Accept | Seat number compared at arbitrary precision, giving E-SEAT-RANGE |
| F-21 | Accept | Explicit not-found scenarios |
| F-22 | Accept | Explicit regexes, then a calendar check |
| F-23 | Accept (via F-08) | Printable ASCII only. ` \| ` is allowed in names and titles (noted). |
| F-24 | Dispute | Arbitration |
| F-25 | Dispute | Arbitration |
| F-26 | Dispute | Arbitration |
| F-27 | Accept | Rule 2: decisions are D-NNN (process/tooling/owner) or A-NN (requirement assumptions, in `docs/requirements.md`). `decisions.md` keeps an index of A-NN entries. |
| F-28 | Accept | D-003 marked withdrawn. D-004 and D-005 annotated. |
| F-29 | Accept | CLAUDE.md updated |
| F-30 | Accept | Exemption limited to owner escalations, triage section added to the skill, legacy report name noted |
| F-31 | Resolved by owner | D-011 confirms that process questions are delegated |
