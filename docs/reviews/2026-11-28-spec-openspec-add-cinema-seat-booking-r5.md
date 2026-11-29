# Adversarial Review — mode `spec` — openspec-add-cinema-seat-booking — round 5

- **Date:** 2026-11-28
- **Reviewer:** fresh adversarial sub-agent (did not author the material)
- **Scope:** round 5 of the D-023 cycle. Verifies the round 4 triage (F-01 to F-15) and looks for anything the triage
  introduced: cases 024–028, the run-mode scenarios, design.md (App, Program, TestHarness, Tests), the generator, the
  runner, the decision log entries D-013 item 4, D-014, D-023 to D-026, and the decision review pack.

## Inputs (`shasum -a 256`)

| File | SHA-256 |
|---|---|
| docs/reviews/2026-11-28-spec-openspec-add-cinema-seat-booking-r4.md | 377f4b257f0fab360335345e857e7cdcdfc4a3f5ffed6d825b3649c2ee447e4d |
| docs/decisions.md | d3f4b3abef2fad3d51456c437f1a3981e930aa93a384c677f05adaac3065652e |
| docs/reviews/owner-decision-review-2026-11-28.md | 563c59dc1307590acc5954c6d7f76f3dd9acdceab413d171d83fdc38e73918b4 |
| docs/requirements.md | e3ca81c66c47aa9603a735813cefad3f1f6ae7abdc38ce4ba24068365998b960 |
| docs/prompts/00-owner-instructions.md | befc03fb4d817ed585fb3fb5f0e4923e9535544ce4c38d2339b8b64b1ce4a508 |
| openspec/project.md | 11e1b4f90e507dc80d4ca3b50444c68e869054856a6b72acaa37e82c8ea8d052 |
| .claude/skills/openspec-workflow/SKILL.md | 5713c70bb6b4645e6f3e6cf0fc2b736454ba141975fc30eeb7b1c4f61fad7f1e |
| .claude/skills/adversarial-review/SKILL.md | 6186ed9d41efeca70e58edf2cb6901019d7ab9e8b1a78f078b2c82832ed0a506 |
| openspec/changes/add-cinema-seat-booking/specs/console-session/spec.md | 963f3a10e464a806932562d821cbaf4d4b9ee539d01c8c91a7f7b72bc91a7e3d |
| openspec/changes/add-cinema-seat-booking/design.md | 023d2cebd26c7318b23c6cdbd80ea238801700d93e72211cbdf7dd8e35f1b4cc |
| .../specs/movies/spec.md (consulted for 025) | 90a8a9001be8b858cd71661cc47a92ec32e4b3545bc77721cd0bf989087f92f5 |
| .../specs/booking/spec.md (consulted for 025) | f001277fa9e7620e34eba6036eed7138a8b5074358185b77a608b5baed06c9eb |
| .../specs/showings/spec.md (consulted for 025) | 755066a595db1738449f5707de0ac370507eb990c3bf0593da0bcccd3059d389 |
| .../specs/seat-map/spec.md (consulted for 024) | 9d0359d04e192ea72735bea7fc82cc45fb56b2848b41907988a6d6847a72642e |
| tools/generate_conformance_cases.py | 48dc149d06bb0f81d901a170a262fba06a7e8ba7b76a5a819e953efdc51fc44a |
| tools/check_openspec.py | 3f2d5bada06918930a921be707c43a6161ae48751cb177417022310bcf05bfc4 |
| conformance/run.sh | 79225eba491cd52a34b8d5bac36cdcaf53e7e44dcbd42cf469ec7f128e2d9ca3 |
| conformance/cases/018-* to 028-* (49 files; hash of the sorted per-file `shasum -a 256` listing) | 404601c55b7743d9073879c3eab4b369ae36cbeb15212f7851a5d67d2ebf1842 |
| conformance/cases/** (101 files; same method) | a283df1d7e87d978374d22b00de8ff966c2d31821e8bff9851a5f614b87a2ac4 |

## Findings table

| ID | Severity | Location | Finding | Suggested fix or question |
|---|---|---|---|---|
| F-01 | major | design.md Tests: `TestHarness` signature vs. the paragraph on `FileModeRunsAScript` / `FileModeFromATerminalShowsNoPrompt` (r4 F-03 triage) | The design says these tests "use `TestHarness`" and that "stdin is a test stream that throws if read". But the exact `TestHarness.Run(string input, bool interactive = false, string[]? args = null, Action<string>? beforeExecute = null, string? baseDirectory = null)` and `RunBytes(byte[] input, ...)` always build stdin as a `MemoryStream` from `input`. They have no way to inject a throwing stream. An implementing agent has to choose between adding a parameter (name, type and position not given), adding a third harness method, or calling `App.Run` directly. Each choice breaks the "exact" harness signature or the "use TestHarness" sentence. Two agents would produce different test code, which is the reproducibility risk Rule 3 targets. The r4 F-03 fix is therefore not fully specified. | Pin it. For example, add `Stream? stdin = null` as the last parameter of both `Run` and `RunBytes` ("when given, used instead of `input`"). Or say these two tests call `App.Run` directly, with `openFile` resolving against a temp directory. |
| F-02 | minor | conformance cases 024/025; design.md `FileModeEqualsRedirectedInput` theory (r4 F-01 triage) | File-mode conformance reuses the 009 and 017 bytes, but not the 014 bytes. 014 carries the decoding traps that appear nowhere else: the leading `FF FE` (UTF-16 BOM non-detection), the overlong `C0 AF`, the surrogate `ED A0 80`, the out-of-range `F4 90 80 80`, VT/FF next to line ends, and a lone CR at EOF. The C# theory covers 014, so the C# reference is protected. A non-C# implementation is checked only by `run.sh`, and that runs these traps through stdin only. The triage itself counts 014 as relevant to "file mode equals stdin", so the conformance suite and the C# theory are inconsistent. The residual risk is small, because idiomatic Python/Java/Go/Node file APIs don't detect UTF-16 BOMs and 024/025 already kill strict decoding and `splitlines()`. | Add `029-file-mode-unicode-traps` built from the 014 bytes via the same `reuse()` loop. |
| F-03 | minor | docs/decisions.md D-023 "Why" | "the owner wants control and visibility over the choices made on their behalf." The owner gave no reason in prompt #10. This is the same mistake as r4 F-06(a), reintroduced in a new entry. The pack row for D-023 honestly says only "Owner request", so the log and the pack disagree. | "Owner gave no reason. Agent's understanding: …" (as D-024 does). |
| F-04 | minor | docs/decisions.md D-024 table rows D-007, D-002 | (a) D-007: "Owner choice. Far more public examples than v3." D-007 itself says the rationale was "not stated by owner. The agent noted …". By D-024's own rule, this reason must be marked "Owner gave no reason; agent's understanding". The pack row D-005/D-007 is labelled correctly, so the log and pack differ. (b) D-002: "Owner preference for a conversational clarification flow" restates the decision rather than giving a reason (r4 F-06(b) class). | (a) Relabel as in the pack. (b) "Owner gave no reason (stated preference only)." |
| F-05 | minor | docs/decisions.md D-009 table, row "Version control" | The trade-off "None significant" is boilerplate. Check 5 says none should remain. There are real costs: an extra init step, and a history that starts at implementation rather than at the spec. | Replace it with a specific cost, or with "Negligible because …". |
| F-06 | minor | docs/decisions.md D-026 Affects table; D-026 itself | (a) D-023 is grouped under "D-021–D-024: Process: CLAUDE.md, skills". That is untrue for D-023, which affects the console-session and showings specs, A-17/A-25/A-26, the banner, help, the date error, cases 010 and 018–028, design and tasks. (b) D-026 has no Affects of its own (Rule 2). | Give D-023 its own Affects row. Add an Affects line to D-026 (decision log, r4 report, cases 024–028). |
| F-07 | minor | owner-decision-review-2026-11-28.md l.12 and rows D-023, D-024, D-026 ("r5") | The pack records "r5 (verification of r4)" as part of the trail, and lists r5 as a review of these entries, before r5 existed and without its outcome. With this report's FAIL verdict, the pack currently implies a clean trail. | After triage, record r5's verdict (and any r6/verification) in the trail, or record the outcome next to "r5". |
| F-08 | minor | D-014 ("one argument per line"); run.sh header ("appends each line"); design.md ConformanceTests ("one per line") | Case 028 makes "an empty line in `args.txt` is an empty-string argument" load-bearing, but no document says so. `run.sh` behaves correctly (see check 3). An in-process reader that does `Split('\n')` on the file text gives three arguments (`--file`, `""`, `""`) and fails 028. The failure is self-correcting, but the format is underspecified for other-language harnesses. | State it in D-014, the run.sh header and ConformanceTests: "each `\n`-terminated line, including an empty one, is one argument (C#: `File.ReadAllLines`)". |

## Check 1 — r4 triage actions (F-01 to F-15)

| r4 | Triage action present? | Correct? | Contradictions / notes |
|---|---|---|---|
| F-01 | Yes: 024 = 009 bytes, 025 = 017 bytes (both `cmp`-identical to the source `input.txt`, with identical expected stdout and exit code). The C# theory covers 001, 009, 014 and 017. | Yes for what was proposed. | 014 is not in file-mode conformance (new F-02). |
| F-02 | Yes: 026 has `movies\n` in the script and `nope\nexit\n` on stdin, with expected banner + `No movies.` and exit 0. | Yes. It kills both "stdin first" (output would contain the `nope` error, exit 1) and "file then stdin". | None. |
| F-03 | Scenario "File mode from a terminal shows no prompt" added. The design describes throwing-stdin tests with `interactive: true`. | Scenario correct. Test mechanism underspecified. | Contradicts the exact `TestHarness` signature (new F-01). |
| F-04 | Run Modes: "Any second argument, including an empty string and `-`, is taken literally as a path." A-25 matches. Cases 027 and 028 added. | Yes. | None. No file named `-` exists in 027's directory, so the expected error is right. |
| F-05 | D-024 has its own Why and Trade-off. | Yes. Specific and true. | None. |
| F-06 | D-001, D-005, D-008, D-011 and D-016 relabelled. Real trade-offs for D-005, D-017, D-019 and D-022. | Mostly. | D-007 and D-002 rows still slip (F-04). The same error recurs in D-023's Why (F-03). D-009 "None significant" remains (F-05). |
| F-07 | Pack lists all 26 IDs (grouped). §1 covers D-023 to D-026. D-025 trail "first reviewed in r4". | Yes. | "r5" pre-recorded (F-07). |
| F-08 | D-013 item 4 marked SUPERSEDED in part by D-023. D-014 heading marked REVISED by D-025. Header lists the Rule 2 fields. Affects backfilled in D-026. | Mostly. | D-023's Affects is wrong and D-026 has none (F-06). |
| F-09 | A-17 ("silently ignoring the file and waiting for typed commands"), A-25 ("Short aliases such as `-f`"), A-26 ("e.g. UTC+07:30 in use until the end of 1981"). | Yes. | None. |
| F-10 | D-023 "Interpretation (agent, flagged)" plus pack §0 question. Run Modes says stdin "may also be redirected". | Yes. | None. |
| F-11 | project.md Covers: console-session "Run modes (interactive and file), input decoding, …". Showings: "Singapore Time (SGT), …". | Yes. | None. |
| F-12 | Generator comment cites D-025 (l.291). `args.txt` and `expected-exit-code.txt` are written with `newline="\n"`. | Yes. | None. Expected stdout and scripts are written as bytes. |
| F-13 | openspec-workflow step 2a "Owner gate". | Yes. | None. |
| F-14 | `Program.OpenForReading` uses `FileStream(..., FileShare.ReadWrite \| FileShare.Delete)`. | Yes. It throws for a directory, a missing path or an empty path (`ArgumentException`), and App catches any exception. | None. |
| F-15 | Scenario "Input read failure is fatal" now says "reading the command source (standard input, or the opened file in file mode)". Test `InputReadFailureIsFatalInFileMode` added. | Yes. | None. |

## Check 2 — expected output of 024–028 re-derived from the spec text alone

I built the expected bytes independently with `printf` from the spec text, then compared them with `diff <(xxd mine) <(xxd expected-stdout.txt)`.

| Case | Derivation | stdout (xxd) | Exit (derived / file) |
|---|---|---|---|
| 024 | Leading `EF BB BF` discarded. `movies\r\n` → `No movies.`. `Café\r\n` → unknown command `'Café'`. `x FF y` → `'x�y'`. `seats "E2 82"` → `E2 82` is one maximal subpart → token `�`. It fails the identifier pattern, so `Showing '�' not found.` (no hall needed). `a\rb\n` → a lone CR is ordinary, so `'a\rb'` is echoed raw. `exit\r\n` → `Goodbye.` | identical | 1 / 1 |
| 025 | `hall\t2\t3` (tab is whitespace) → 2x3. Quoted `\vUp` and ` Up` are not printable ASCII → title error ×2. `" Up\t"` trimmed → `Movie M1 added: Up (96 min).` `٩٠` and `+90` fail `^[0-9]+$` → duration error ×2. `M١` and `M+1` fail the id pattern → movie not found ×2. M1 10:00 + 96 → 11:36 SGT. `"\vBob"` → name error. `A١` and `A+1` → invalid seat (after the name check passes). `" Bob\t"` trimmed → B1 A1. `movies\r\r\n` → one CR removed → `'movies\r'`. Final `E2 82` at EOF with no newline → one U+FFFD, processed as a line. | identical | 1 / 1 |
| 026 | File mode, script `movies\n`, no exit. Stdin is not read. Banner + `No movies.` | identical | 0 / 0 |
| 027 | `-` is a literal path. No such file in the case directory → `Error: Cannot read file '-'.`, no banner. | identical | 2 / 2 |
| 028 | `""` is a literal path that cannot be opened → `Error: Cannot read file ''.`, no banner. | identical | 2 / 2 |

All five match byte for byte.

## Check 3 — `run.sh` passes an empty `args.txt` line as `""`

- **Reasoning:** `while IFS= read -r arg || [ -n "$arg" ]` on `--file\n\n`:
  - read 1 gives `--file` (status 0);
  - read 2 gives the empty string, still status 0 because the line is `\n`-terminated, so `set -- "$@" ""` runs;
  - read 3 hits EOF (status 1, `arg` empty), so the loop ends.

  The result is exactly two arguments. `"$@"` is quoted at the call site, so the empty argument survives.
- **Experiment:** I copied `run.sh` and cases 026, 027 and 028 into a scratch tree.
  - A stub that prints the banner + `No movies.` when `$2` is a readable file, and otherwise `Error: Cannot read file '$2'.` with exit 2, gives `PASS 026-z`, `PASS 027-y`, `PASS 028-x` (`Passed: 3, Failed: 0`, rc 0) under `/bin/sh`.
  - A capture stub recorded the argument vectors `[--file][script.txt]`, `[--file][-]`, `[--file][]`. The 028 vector has two arguments, the second one empty.
- **Note (not a finding):** in-process, the C# `openFile` resolves `""` against the case directory, giving the directory itself. That throws and gives the same output, but for a different reason than `Main` (where `FileStream("")` throws `ArgumentException`). Both give the specified result.
- The format gap is F-08.

## Check 4 — mechanical checks

```
$ python3 -I tools/check_openspec.py
39 requirements checked: OK                                    (rc=0)
$ python3 -I tools/generate_conformance_cases.py <scratch>/gen
ok                                                             (rc=0)
$ diff -r <scratch>/gen conformance/cases
(no output)                                                    (rc=0; 28 case directories)
```
`conformance/cases` was not written to.

## Check 5 — pack consistency

- **Every D-entry in pack §2:** D-001 to D-026 are all present: D-005/D-007, D-010/D-017, D-014/D-025 and D-021/D-022 are grouped rows, and D-003 is listed as withdrawn. None missing.
- **A rows byte-identical to requirements §5:** `cmp` of the 25 `| A-` rows extracted from each file shows them identical.
- **Honest Whys:** the pack is honest throughout, and every reason the owner didn't state is labelled. The log is not:
  D-023 (F-03), D-007 and D-002 (F-04).
- **Boilerplate "None" trade-offs:** none in the pack or in requirements §5. One remains in the log, D-009 "None significant" (F-05). D-009 "Coverage tool | None" is a choice, not a trade-off. Its trade-off is "No coverage report", which is fine.
- Also: D-023's Affects is wrong and D-026 has no Affects (F-06). The pack pre-records r5 (F-07).

## Check 6 — new scenario names map to design test names and classes

| Scenario (console-session) | Derived test name | Class per mapping | In design.md |
|---|---|---|---|
| File mode from a terminal shows no prompt | `FileModeFromATerminalShowsNoPrompt` | SessionTests (Run Modes) | yes |
| Input read failure is fatal (generalised) | `InputReadFailureIsFatal` (+ `InputReadFailureIsFatalInFileMode`) | SessionTests | yes |
| File mode runs a script | `FileModeRunsAScript` | SessionTests | yes |
| File mode equals redirected input | `FileModeEqualsRedirectedInput` (theory over 001/009/014/017) | SessionTests | yes |
| Banner is printed first, Missing file, Invalid arguments, Option is case-sensitive | `BannerIsPrintedFirst`, `MissingFile`, `InvalidArguments`, `OptionIsCaseSensitive` | SessionTests | yes (by the naming rule; the last three are named explicitly) |

All names follow the naming rule and the mapping. The mechanism for the throwing stdin conflicts with `TestHarness` (F-01).

## Mode `spec` checks 1–8

1. **Hidden assumptions:** None found.
2. **Ambiguity:** F-01 (test harness), F-08 (args format).
3. **Gaps:** F-02.
4. **Contradictions:** F-01 (design-internal). F-03 (log vs pack).
5. **Untestability:** None found. The "no prompt in file mode" and "stdin not read" rules are now testable once F-01 is pinned.
6. **Reproducibility risk:** F-01.
7. **Brief compliance:** None found. The program is still console-only, offline and needs no infrastructure.
8. **Decision documentation (D-023):** F-03, F-04, F-05, F-06, F-07.

## Counter-positions on assumptions

None. A-17, A-25 and A-26 as revised are accepted. The A-17 interpretation is correctly left to the owner (pack §0).

## Verdict

**FAIL.** There is 1 major finding (F-01) and 7 minor ones (F-02 to F-08), with no blockers. Every r4 triage action is present. Cases 024–028 match independent derivation byte for byte, the generator reproduces `conformance/cases` exactly, and the spec check passes. The major finding comes from the r4 F-03 fix: the throwing-stdin tests can't be written with the exact `TestHarness` signature. Pinning one parameter fixes it.

## Triage

### Triage entries (authoring agent, 2026-11-28)
| Finding | Response | Action |
|---|---|---|
| F-01 | Accept | `TestHarness.Run`/`RunBytes` gain `Stream? stdin = null`, which overrides the stream built from `input` |
| F-02 | Accept | Case 029-file-mode-unicode-traps (014 bytes via `--file`) |
| F-03 | Accept | D-023's Why relabelled as the agent's understanding |
| F-04 | Accept | D-007 row labelled. D-002 row now gives a reason. |
| F-05 | Accept | D-009 version-control trade-off stated |
| F-06 | Accept | D-023 Affects row corrected. D-026 has its own Affects. |
| F-07 | Accept | Pack trail shows the r5 result (FAIL, fixed mechanically under D-027) |
| F-08 | Accept | The empty line = empty argument rule is stated in run.sh, and design.md names `File.ReadAllLines` |
