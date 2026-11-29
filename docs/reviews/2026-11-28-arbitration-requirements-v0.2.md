# Arbitration: requirements v0.2, disputes on A-22, A-14, A-06, A-21/A-17

- **Date:** 2026-11-28
- **Arbiter:** independent sub-agent (wrote none of the material), per D-008 and D-010 item 3
- **Inputs read:** `test.md`, `docs/requirements.md` (v0.2), `docs/reviews/2026-11-28-spec-requirements-v0.2-r1.md`,
  `docs/decisions.md` (D-008, D-010, D-011 in particular)
- **Binding constraints applied:** the spec is fully deterministic; the same spec implemented in any language gives
  byte-identical stdout and identical exit codes, checked by a language-neutral conformance suite (D-011); console
  only, in-memory state, no external infrastructure; the brief rewards reasonable, consistent, clearly written
  assumptions and code that delivers its own stated scope.

**Where the changes go.** The spec text below is written against `docs/requirements.md` v0.2 section numbers. D-011
moves the spec to OpenSpec; when that migration happens, the same text goes into the matching
`### Requirement:` / `#### Scenario:` entries. All proposed text is language-neutral, as D-011 item 3 requires.

## Summary

| Dispute | Ruling |
|---|---|
| 1. A-22 / F-13, concurrency visibility | **Author**, plus the reviewer's minimum wording made binding, plus one added language-neutral pin. No `simulate` command. |
| 2. A-14 / F-24, cancel identity check | **Author.** No name check. The A-14 rationale must be corrected, and the operator model stated. |
| 3. A-06 / F-25, unique movie titles | **Author**, on condition that the comparison is pinned to ASCII-only case folding and F-07 is fixed. |
| 4. A-21 + A-17 / F-26, script then interactive | **Third option.** Author's scope (stdin only, no script argument, no `run` command), but command-line arguments are **rejected** with a fixed message and exit code 2 rather than silently ignored. |

None of the four is escalated to the owner.

---

## Dispute 1: A-22 / F-13, concurrency visibility

**Decision: author's position, with the reviewer's option (a) made binding and one added pin. Reviewer's option (b)
(`simulate`) is rejected.**

**Reasoning.**
The reviewer is right that the shipped console never runs two requests at once, so leaving that unstated would let an
assessor think the brief's central question was dodged. The fix for that is honesty in the scope, which the author
already accepts. A `simulate` command does not earn its place. Its one deterministic output line ("1 of N
succeeded") is printed by a correct implementation and is *usually* printed by a racy one too, so a conformance
pass proves nothing. When a racy implementation does print something else, the output is nondeterministic, which is
the property the conformance suite exists to forbid. It would also bring threads into the console layer, a synthetic
customer name, and new argument limits and error codes, all for demonstration only. The real evidence is the
multi-threaded test suite. The spec should make that suite mandatory for *every* implementation, because the
language-neutral conformance suite (stdin in, stdout out) cannot exercise concurrency at all. It should also forbid
relying on incidental runtime atomicity (for example a Python GIL), so that a port in another language cannot pass by
accident.

**Spec changes.**

1. §1, after the "Out of scope" paragraph, add:
   > **Concurrency scope** [A-22]: the console reads and executes one command at a time, so console use never issues
   > two requests at once. The no-double-booking guarantee is provided by the booking service, which is safe under
   > concurrent calls from many threads in one process (NFR-5), and is demonstrated by automated multi-threaded
   > tests (NFR-6), not by any console command.

2. NFR-5: append:
   > The guarantee MUST come from explicit synchronisation in the service (for example a lock around the whole
   > check-and-commit of a booking or cancellation). It MUST NOT depend on incidental atomicity of the language
   > runtime. The console loop itself is sequential.

3. NFR-6, concurrency bullet: append:
   > These tests are part of every implementation's own test suite, in its own language. The language-neutral
   > conformance suite cannot exercise concurrency and does not replace them.

4. §7, A-22 row, replace the Rationale cell with:
   > In-memory state means only one process can hold it. The console is sequential, so the guarantee is claimed and
   > proved at the service level by multi-threaded tests, which can make "simultaneous" requests real. A console
   > demo command was rejected: its output is either nondeterministic (breaks conformance) or does not prove safety.

   and add to the Alternatives cell: `; a console "simulate" command`.

5. NFR-8 (README): append "including how to run the concurrency tests". DL-4 already lists A-22; no change.

---

## Dispute 2: A-14 / F-24, cancel identity check

**Decision: author's position. `cancel <bookingId>` has no identity check. The A-14 rationale is reworded, because the
reviewer is right that the current wording is wrong.**

**Reasoning.**
A name check would be deterministic and cheap. That is not the issue. The issue is that it protects nothing *inside
this same application*: `bookings <showingId>` prints every active booking's ID next to its customer name
(`B1 | Alice Tan | A1, A2`), so anyone at the console can read the pair needed to pass the check. Names are also not
unique (FR-15), so the check does not even identify a person. Adding it would cost an argument, a new error code, a
new precedence rule and an extra comparison rule to pin across languages. In return it would give the false sense of
security the author describes, and an assessor could fairly call that inconsistent. The consistent model is the one
the spec already implies: the console is operated by one actor (in effect a box-office operator) acting for any
customer, and authentication is explicitly out of scope (A-01). The reviewer's point that "no check is possible" is
false still stands, so the rationale must say why a check is *pointless*, not that it is impossible.

**Spec changes.**

1. §2 Glossary, add a row:
   > | Operator | The single person using the console. The operator acts on behalf of any customer; the system does
   > not authenticate or distinguish operators or customers. [A-01, A-14] |

2. §7, A-14 row, replace the Rationale cell with:
   > Cheap and useful. A name check would not protect anything: `bookings` shows every booking ID next to its
   > customer name, and names are not unique, so it would only suggest security that does not exist. The console is
   > a single trusted operator (§2), and authentication is out of scope (A-01).

   and add to the Alternatives cell: `; cancel requiring the customer name`.

3. FR-21: no behavioural change. Optionally replace "There is no identity check." with "There is no identity check
   (see A-14)."

---

## Dispute 3: A-06 / F-25, unique movie titles

**Decision: author's position (titles unique), on two conditions: the comparison is pinned to ASCII-only case folding,
and F-07 (precedence of E-MOVIE-DUP against E-DURATION) is resolved.**

**Reasoning.**
The reviewer's argument that M-IDs disambiguate holds for *input*, but not for all output. The showing summary used
by `showings`, `seats`, `booking`, E-OVERLAP and the add-showing confirmation is `{title}, {start} to {end}` and
carries no M-ID. With duplicate titles, two "Dune" showings would be told apart only by their end times. So uniqueness
buys real clarity in the lists people read most. The remake workaround ("Dune (2021)") is natural and is what cinema
listings do anyway. The reviewer called this a weak preference and accepts A-06 once F-07 is fixed, so that condition
is part of the ruling. The one real cross-language risk is "case-insensitive". Full Unicode case folding differs
between runtimes (for example `ß`, dotted/dotless `i`, and the difference between `casefold()` and
`OrdinalIgnoreCase`). Pinning folding to ASCII letters only removes that risk completely.

**Spec changes.**

1. FR-5, replace with:
   > **FR-5** Titles are unique. Two titles are the same if, after trimming (as defined for FR-4), they have the
   > same length and are equal character by character, where ASCII letters `A`–`Z` and `a`–`z` compare equal to
   > their other-case counterpart and every other character compares equal only to itself (by code point). No
   > Unicode case folding or normalisation is applied. A duplicate is rejected (E-MOVIE-DUP). [A-06]

2. §6 precedence paragraph: add, in whatever order the author chooses when fixing F-07, an explicit sentence. The
   arbiter recommends the following, for consistency with `hall` (lock last) and `add-showing` (overlap last):
   > `add-movie` checks title length, then duration, then duplicate title.

3. §7, A-06 row, replace the Rationale cell with:
   > Showing summaries (`showings`, `seats`, `booking`, E-OVERLAP) display the title without the movie ID, so
   > duplicate titles would make those lines ambiguous. A remake includes its year in the title, e.g.
   > `Dune (2021)`. Case folding is ASCII-only so every language compares identically.

   and replace the Alternatives cell with: `Allowing duplicates (IDs disambiguate input but not showing summaries);
   full Unicode case-insensitive comparison (differs between languages)`.

4. Conformance suite: include a case that `add-movie "dune" 155` after `add-movie "Dune" 137` gives E-MOVIE-DUP, and a
   case that a non-ASCII case variant (e.g. `"Ébène"` then `"ébène"`) is **accepted** as a different title.

---

## Dispute 4: A-21 + A-17 / F-26, script then continue interactively

**Decision: third option. The author's scope stands: one input path (standard input), no script-path argument, no
`run` command, and the trade-off is accepted and documented. But command-line arguments are rejected with a fixed
message and exit code 2, instead of being silently ignored.**

**Reasoning.**
The reviewer's feature is a demo convenience, not something the brief asks for. The brief only asks how the app is
exercised, and the spec already answers "both, through one interpreter". Cross-language byte-identity makes the
feature costlier than it looks. File-not-found and unreadable-file messages, file encoding, whether script lines are
echoed, whether the prompt appears, what `exit` inside the script does, and how script errors feed the exit code
would all have to be pinned. The conformance harness would also need to supply files and arguments. Workarounds
exist on every platform: `cat setup.txt - | app` on POSIX shells, or simply pasting the setup lines into the
interactive prompt, which works anywhere because the interpreter is line-oriented. The author's choice to *ignore*
arguments is the one part I do not accept. The user most likely to pass an argument is exactly the one this dispute
is about (`app setup.txt`). Silently ignoring it hands them an empty interactive session that looks like the script
loaded, which is a trap. A fixed one-line rejection is just as deterministic, costs one sentence, and turns the
unsupported case into a clear message. This also closes F-12.

**Spec changes.**

1. §5.2, add before the startup banner rule:
   > **Command-line arguments:** the program takes none. If it is started with one or more arguments, it writes
   > exactly `Error: Command-line arguments are not supported. Commands are read from standard input.` followed by
   > `\n` to standard output, prints nothing else (no banner, no prompt), does not read standard input, and exits
   > with code `2`. [A-17]

2. §5.2 exit-code rule, replace with:
   > **Exit code:** `2` if command-line arguments were given (above). Otherwise `0` if no command in the session
   > produced an error, and `1` if at least one did. [A-17, A-18]

3. FR-25: append "Commands are read only from standard input; there is no script-file argument and no command to run
   a file (A-17)."

4. §7, A-17 row: add to the Rationale cell:
   > Loading a setup script and then continuing interactively is not supported directly. This is accepted for
   > simplicity. Workarounds: `cat setup.txt - | app` (POSIX shells; the prompt is then not shown, because input is
   > redirected), or paste the setup lines at the interactive prompt. Command-line arguments are rejected, not
   > ignored, so `app setup.txt` cannot silently start an empty session.

   and add to the Alternatives cell: `; optional script-path argument or "run <path>" command (more surface to pin
   across languages: file errors, encoding, echo, prompt)`.

5. §7, A-21 row: no change.

6. NFR-8 (README): document both workarounds. DL-4 already lists A-17 and A-21; the trade-off note should name this
   limitation explicitly.

7. Conformance suite: one case that starts the program with one argument and expects the exact line above and exit
   code 2. The suite's case format therefore needs an optional "arguments" field, used by this case only.

---

## Status after arbitration

All four disputes are settled at arbiter level. Under D-010 item 3, nothing goes to the owner. The spec changes above
are mechanical once accepted. They should be listed in the inputs of the next review round (D-010 item 3), together
with the author's fixes for the remaining findings (F-01 to F-12, F-14 onwards).
