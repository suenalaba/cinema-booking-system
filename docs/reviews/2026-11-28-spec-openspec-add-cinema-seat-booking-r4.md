# Adversarial Review — mode `spec` — openspec-add-cinema-seat-booking — round 4

- **Date:** 2026-11-28
- **Reviewer:** fresh adversarial sub-agent (did not author the material)
- **Trigger:** owner change requests D-023 (prompt #10). New review cycle: the 3-round cap restarts with this round.
- **Scope:** D-023 implementation: A-17 (rev.), A-25, A-26, D-024, D-025, console-session (Run Modes, Input Decoding,
  Interactive Prompt, Session End), showings (Singapore Time, SGT in summary and error text), banner, help, design, tasks,
  conformance cases 010 and 018–023, the generator, `run.sh`, the decision review pack, CLAUDE.md Rules 2 and 5, and
  adversarial-review check 8.

## Inputs (`shasum -a 256`)

| File | SHA-256 |
|---|---|
| test.md | 7df15e1aa7633ffbda6b9656b9729e404b543a37174a0612eb8e1be094c8effa |
| CLAUDE.md | 5733d44c908a028356aa2c9d716e61d433107372c8ebdc4aa983b9c4cf5ee6f7 |
| docs/prompts/00-owner-instructions.md | befc03fb4d817ed585fb3fb5f0e4923e9535544ce4c38d2339b8b64b1ce4a508 |
| docs/decisions.md | cb3582083a78d19fcc26ec04d948836ce00c6b97b98c03c499e2c3c48ff7d1e6 |
| docs/open-questions.md | 9674a29f2e21fb6366565eedc627cd211fd9e7ca8afed10ae151a6059cbca6a2 |
| docs/requirements.md | 688b01f3c960150430fa0728fb5fe9f5da1f4913e91623fde8533473c9a0407a |
| docs/reviews/owner-decision-review-2026-11-28.md | 9c8c553ea3e3b4767af3f778a219547818715232b28d2ac3b13104f075a29b6f |
| .claude/skills/adversarial-review/SKILL.md | 6186ed9d41efeca70e58edf2cb6901019d7ab9e8b1a78f078b2c82832ed0a506 |
| .claude/skills/openspec-workflow/SKILL.md | be16be6c3e085e5b7017cfcdc93896206b84e4cef2427aced41cfe34dbaf77ef |
| openspec/project.md | f40a1a196a4ebe0d4d4c3f6569360628be3c36734afd5de4fc2a79b06c656aab |
| openspec/changes/add-cinema-seat-booking/design.md | 49c30d3522dbd1b68e259b2b8cf967e603fab16ad37bfcb3031d00594b184a3b |
| openspec/changes/add-cinema-seat-booking/proposal.md | adf39aae57a667efad1ae18bef914f46056b59a91d4be14de7460bd37461c9cb |
| openspec/changes/add-cinema-seat-booking/tasks.md | 7d5c819e60c39a83ff356261bf8570322f15c6e3c5b15a2c9c115f10beab653d |
| .../specs/booking/spec.md | f001277fa9e7620e34eba6036eed7138a8b5074358185b77a608b5baed06c9eb |
| .../specs/console-session/spec.md | b48729a61dd169cb30270629b7ac83ca7e7f17068178d99861859a47f9b33cc7 |
| .../specs/hall/spec.md | 93524c0135014115c83a4edad640978069eb05e167911dd4f41319b125986319 |
| .../specs/movies/spec.md | 90a8a9001be8b858cd71661cc47a92ec32e4b3545bc77721cd0bf989087f92f5 |
| .../specs/seat-map/spec.md | 9d0359d04e192ea72735bea7fc82cc45fb56b2848b41907988a6d6847a72642e |
| .../specs/showings/spec.md | 755066a595db1738449f5707de0ac370507eb990c3bf0593da0bcccd3059d389 |
| conformance/run.sh | 79225eba491cd52a34b8d5bac36cdcaf53e7e44dcbd42cf469ec7f128e2d9ca3 |
| tools/check_openspec.py | 3f2d5bada06918930a921be707c43a6161ae48751cb177417022310bcf05bfc4 |
| tools/generate_conformance_cases.py | 6e929461f16c971e81ac8a0811b1ffc33b74b3f3b819210b635c3bf848afb6aa |
| conformance/cases/** (78 files; hash of the sorted per-file `shasum -a 256` listing) | abe8a095f29d4e68bb8fbeebe5e9577080b9f7c25c6695d04a3f4bca4bd57256 |

## Mechanical checks run

```
$ python3 -I tools/check_openspec.py
39 requirements checked: OK                                   (rc=0)

$ python3 -I tools/generate_conformance_cases.py <scratch>/gen   -> ok (rc=0)
$ diff -r <scratch>/gen conformance/cases                         -> no output (rc=0)

$ sh conformance/run.sh true
FAIL 001-golden ... FAIL 023-file-mode-directory
Passed: 0, Failed: 23                                          (rc=1; no cd or runner errors; every case FAILs as expected)
```

## Findings table

| ID | Severity | Location | Finding | Suggested fix or question |
|---|---|---|---|---|
| F-01 | major | conformance/cases/018-file-mode; console-session/Run Modes ("decoded and split exactly as ..."); generator l.290–303 | Every byte-level decoding trap (BOM, CRLF, lone CR, invalid UTF-8, truncated sequence at EOF, missing final newline) is tested **only via stdin** (009, 014, 017). The only successful file-mode case (018) uses the golden script: plain ASCII with LF endings. The idiomatic Python file-mode code, `open(path, encoding="utf-8")` or `"utf-8-sig"`, uses universal newlines (it turns lone `\r` into a line break) and strict decoding (invalid bytes raise an exception, which becomes a fatal error). It would pass all 23 cases yet break the rule "identical to redirected stdin". The C# test `FileModeEqualsRedirectedInput` also only uses the ASCII golden input. This is exactly the kind of cross-language divergence D-011 exists to catch. | Add a case (e.g. `024-file-mode-encoding`): `script.txt` = the 009 input bytes plus the 017 tail (lone CR, `\xe2\x82` at EOF without newline). Expected output = the matching stdin expectations; stdin = empty. Make `FileModeEqualsRedirectedInput` a theory over 009, 014 and 017 inputs as well as golden. |
| F-02 | major | 018-file-mode (script ends with `exit`, expected exit 1 already); Run Modes "standard input SHALL NOT be read"; A-17 | No conformance case can detect an implementation that reads stdin in file mode, either before the file or **after the file ends** (the "file then interactive" behaviour A-17 explicitly rejects). In 018 the script ends with `exit`, so a file-then-stdin implementation never reaches stdin. And because 018 already expects exit code 1, the stdin line `nope` wouldn't change the exit code even if it were read. | Add a case whose script has **no** `exit` (e.g. `movies\n`) and whose stdin is `nope\nexit\n`. Expected: banner + `No movies.\n`, exit `0`. This kills both "stdin first" and "file then stdin". |
| F-03 | major | console-session/Interactive Prompt, Run Modes; design.md Tests (SessionTests list) | "No prompt in file mode" matters most when stdin **is a terminal**, which is the normal way a human runs `app --file x`. No scenario covers it, and the runner can't (stdin is never a TTY). No listed test covers it either: `TestHarness` defaults to `interactive=false`, and the file-mode tests listed don't set it. An implementation that shows the prompt iff `isatty(0)`, regardless of mode, would print `> ` before every file line and pass everything. The same gap means "standard input is not read" (scenario *File mode runs a script*, AND clause) has no defined assertion mechanism in design.md. | Add a scenario: "File mode from a terminal shows no prompt". GIVEN stdin is a terminal; WHEN `--file script.txt` (`movies\nexit\n`); THEN stdout has no `> ` and stdin is not read. In design.md, have `SessionTests.FileModeFromATerminalShowsNoPrompt` and `FileModeRunsAScript` pass `interactive: true` and a stdin stream whose `Read` throws (or records calls), then assert no read. |
| F-04 | minor | console-session/Run Modes | Edge arguments aren't pinned explicitly. `--file ""`: is the empty string "a file path" (giving `Error: Cannot read file ''.`) or invalid arguments? `--file -`: the common CLI convention means stdin, which this spec forbids, but the spec doesn't say so. Most runtimes would converge (C# design catches any exception, including .NET's `ArgumentException` for `""`; Python, Go, Rust and Java all fail to open `""`), so this is minor. | Add one sentence: "Any second argument, including the empty string and `-`, is taken literally as a path." Optionally add a case with an empty line in `args.txt` (the runner passes it as `""`). |
| F-05 | minor | docs/decisions.md D-024; pack §2 row D-024 | D-024 is itself a final agent decision, but its log entry has no Why or Trade-off (check 8, Rule 2). The pack gives "Why: Required by D-023 / Trade-off: None". "None" isn't true. Backfilling rationale after the fact risks rationalisation, and the owner is presented reasons they never gave (see F-06). | Add Why and Trade-off to D-024 in the log, e.g. "Trade-off: retrospective reasons are reconstructions, so they are labelled as agent analysis rather than owner words." |
| F-06 | minor | D-024 table rows D-001, D-008, D-011, D-016; D-005, D-017, D-019, D-022; pack §2 | Check 8 (specific and true, not boilerplate) is only partly met. (a) D-024's own rule is "the Why is the owner's stated reason where one was given", yet several rows are labelled "Owner:" with motives the owner never stated: D-008 "fewer interruptions", D-016 "Owner wants control" (pack: "Owner control"). (b) The D-001 and D-011 Why entries just restate the decision ("Owner: everything specified, identical behaviour in any language"), which isn't a reason. (c) The trade-offs "None" / "None significant" for D-005, D-017, D-019, D-022 are boilerplate. D-005 has real trade-offs: no built-in fluent assertions or parametrised setup like NUnit's, and the xUnit v2 line is in maintenance. D-019 cost a full re-review. | For owner decisions without a stated reason, write "Owner gave no reason. Agent's understanding: …". Replace "None" with the real cost, or "Negligible because …" with a specific reason. |
| F-07 | minor | docs/reviews/owner-decision-review-2026-11-28.md §1, §2 | The pack says it lists **all** decisions, but D-015 (OpenSpec restructure) and D-019 (r2 triage) are missing from §2. §1 ("What changed since the last presentation") leaves out D-024 and D-025, which are both new in this cycle. The row "D-014 / D-025 … Reviewed in r2, r3" is wrong for D-025, which is reviewed here (r4) for the first time. | Add D-015 and D-019. Add D-024 and D-025 to §1. Change the D-025 trail to r4. |
| F-08 | minor | docs/decisions.md l.3, D-013 item 4 (l.199–203), D-014 | Rule 2 says a superseded entry "is marked as superseded". D-013 item 4 still reads, unmarked, that arguments are rejected with `Error: Command-line arguments are not supported. Commands are read from standard input.` (the only remaining stale copy of the old message; mandatory check 6). D-014 is revised by D-025 but not marked. The log header (l.3, "rationale, alternatives") predates Rule 2's Why/Trade-off/Affects format. Several entries (D-012, D-014, D-018 to D-025) lack the "Affects" field Rule 2 requires. | Add "(item 4 superseded by D-023)" in place at D-013 and "(revised by D-025)" at D-014. Update the header to the Rule 2 field list. Add "Affects" where it is missing. |
| F-09 | minor | requirements.md A-17, A-25, A-26 (same text in pack §3) | Factual or wording slips in Why and Trade-off (check 8, "true"). (a) A-25: "Long options like `-f` aren't accepted": `-f` is a *short* option. (b) A-17: "stops `app setup.txt` from silently opening an empty session": ignoring the argument would actually open a normal session reading stdin (waiting at a terminal), not an "empty" one. (c) A-26: "Historical Singapore offsets before 1982 (UTC+07:30)": Singapore used several earlier offsets (UTC+07:30 until 1981-12-31, and before that UTC+07:20, +07:00 and +09:00 in 1942–45). | (a) "Short aliases such as `-f`". (b) "…from silently ignoring the file and waiting for stdin". (c) "Historical offsets before 1982 (e.g. UTC+07:30) are ignored". |
| F-10 | minor | D-023 "Interpretation"; A-17; console-session/Run Modes naming | Two interpretations of the owner's words are not flagged. (1) "Let user have the option" is implemented as a command-line flag. An in-program choice (asking at start-up) is listed under A-17 alternatives as "A menu UI", but D-023 flags only the "presented for review" interpretation. (2) "Interactive mode" also covers `app < file` (stdin redirected, no prompt). The owner may find calling that mode "interactive" confusing. | Add to D-023's flagged interpretations: "option = command-line flag, not a start-up menu", and point the owner to it in pack §1. Consider naming the modes "standard-input mode (interactive on a terminal)" and "file mode", or say in Run Modes that "interactive mode" is a name, not a guarantee of a terminal. See the counter-position below. |
| F-11 | minor | openspec/project.md Capabilities table; openspec-workflow skill step 5 | At archive time, each capability's `## Purpose` is copied from the project.md "Covers" text. That text says `console-session` covers "Startup, …" (no run modes or file mode), and `showings` doesn't mention Singapore Time. The archived Purpose would therefore be stale. | Update Covers: console-session "Run modes (interactive / file), input decoding, …"; showings "Singapore Time, scheduling, …". |
| F-12 | minor | tools/generate_conformance_cases.py l.43, 45, 291 | (a) The comment cites "D-014 rev." but the decision is D-025. (b) `args.txt` and `expected-exit-code.txt` are written in text mode, so a generator run on Windows would emit CRLF. `run.sh`'s `read -r` would then pass `script.txt\r` as the path, which now matters because args carry file paths. | (a) Cite D-025. (b) Open with `"w", newline="\n"` or write bytes. |
| F-13 | minor | CLAUDE.md Rule 6; .claude/skills/* | The decision review pack is a repeatable procedure (Rule 5: "at every owner approval gate"), but no skill describes it: what it must contain, the "since last approval" cut-off, and keeping §3 identical to requirements §5. Rule 6 requires repeatable owner procedures to go into a skill. The openspec-workflow Steps have no gate or pack step. | Add a "Gate" step to openspec-workflow (or a short `owner-gate` skill) that lists how to build the pack and its consistency checks. |
| F-14 | minor | design.md Program (`File.OpenRead`) | `File.OpenRead` opens with `FileShare.Read`. On Windows it fails (giving "Cannot read file") while another process holds the file open for writing. Python's `open` succeeds in that case. This is a platform edge, but it's observable. | Use `new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite \| FileShare.Delete)` as the resolver, or declare share conflicts platform-defined in Run Modes. |
| F-15 | minor | console-session/Session End And Exit Code (scenario *Input read failure is fatal*); design.md SessionTests | The fatal-failure rule now covers "the command source", but the only scenario and test cover stdin. File mode's read-after-open failure path (banner written, then `Fatal error.`, exit 2) has no scenario. | Generalise the scenario to "reading the command source fails…", or add a file-mode variant. In C#, `InputReadFailureIsFatal` can pass an `openFile` that returns a throwing stream. |

## 1. Hidden assumptions
- Calling a command-line flag "the option" (F-10).
- Literal treatment of `""` and `-` as paths (F-04).
- Windows file-share semantics (F-14).

Otherwise none found: SGT (A-26), the run modes (A-17, A-25) and the runner cwd (D-025) are all documented.

## 2. Ambiguity
F-04, plus the naming confusion in F-10. Everything else in the new behaviour is pinned:
- argument matching: exact two-argument form, ordinal `--file`, so `--file=x`, `--FILE` and extra arguments are all invalid;
- order of checks: invalid arguments, then open, then banner;
- path echo "exactly as given", with non-ASCII paths declared platform-defined;
- directories classed as unopenable explicitly. This matters because `open(2)`, Go `os.Open`, Rust `File::open` and Node `fs.openSync` all *succeed* on a directory under POSIX; the spec's explicit wording, plus case 023, forces a stat or classification step;
- SGT formatting and the label position.

## 3. Gaps
F-02, F-03, F-15 (behaviour that is specified but unverifiable or unscenarioed in the new area).

Cross-language determinism walk-through (mandatory check 2):

| Item | Result |
|---|---|
| Argument parsing | Deterministic. Cases 010, 020, 021 and 022 cover one arg, a lone `--file`, the case variant and an extra arg. F-04 covers the edges. |
| Open failures | Spec classes are explicit. C# catches *any* exception from `openFile`: `FileNotFoundException`, `DirectoryNotFoundException`, `UnauthorizedAccessException` (also .NET's error for a directory on Unix and Windows) and `ArgumentException` for `""`. Python's `FileNotFoundError`, `IsADirectoryError`, `PermissionError` (and `PermissionError` for a directory on Windows) are all `OSError`. Both converge. Permission-denied can't be a portable conformance case (git and root ignore modes), which is acceptable. |
| Path echo | Raw, as given. Case 019 includes a `/` separator, which both runtimes accept on Windows. |
| File decoding same as stdin | Specified, but not conformance-tested (F-01). |
| BOM in files | Specified ("start of the command source"), but not tested in file mode (F-01). |
| stdin not read in file mode | Specified, but not detectable by the suite (F-02) or by the listed tests (F-03). |
| No prompt in file mode | Specified, but untested (F-03). |
| SGT formatting | `{title}, {start} to {end} SGT`, then `.` on add and overlap lines. Every date-time line in every expected file contains `SGT` (grep-verified). |
| TZ has no effect | Satisfied by design: an `Unspecified` `DateTime` and banned APIs. A Python naive `datetime` is likewise unaffected. Using an offset-aware type (C# `DateTimeOffset` with +08:00) would throw at `0001-01-01 00:00`, but case 015 already catches that. |
| End-time overflow | Unchanged: `9999-12-31 23:59` wall-clock bound, `EndsInRange` subtracts from the max. Cases 005 (`9999-12-31 23:00` rejected, `22:23` gives `23:59` accepted) and 015 still hold. |

## 4. Contradictions
None in the normative text. The stale non-normative text in D-013 item 4 is F-08.

## 5. Untestability
- F-03: "no prompt in file mode" and "stdin not read" have no objective test as specified.
- F-02: the suite can't distinguish file-then-stdin.

## 6. Reproducibility risk
- F-01: the most likely real divergence is a Python text-mode file read.
- F-12(b): Windows generator output.

### Mandatory check 3 — expected output re-derived from the spec text alone
I derived each of the following independently from the spec text and compared it byte for byte (via `od -c` / `cat -vet`) with `expected-stdout.txt` / `expected-exit-code.txt`. **All match; no mismatch.**

| Case | Re-derivation notes | Result |
|---|---|---|
| 002 (help line for add-showing) | `"  " + "add-showing <movieId> <yyyy-MM-dd> <HH:mm>"` is 42 characters, padded to 46 (4 spaces), then `Schedule a showing of a movie (date and time in SGT).` No trailing whitespace. The longest usage (`book …`, 43 characters) gets 3 spaces. Help occupies lines 2–14 as the Help scenario says. | match |
| 010 | One argument, `setup.txt`: only the invalid-arguments line, no banner, exit 2 | match |
| 018 | `--file script.txt`. Script = golden input, so output = 001 expected, exit 1. stdin `nope` is not reached. | match (cmp-identical to 001) |
| 019 | `Error: Cannot read file 'no-such-dir/missing.txt'.`, exit 2, no banner | match |
| 020 | `--file` alone (one argument): invalid arguments, exit 2 | match |
| 021 | `--FILE x.txt`: invalid arguments (case-sensitive), exit 2 | match |
| 022 | Three arguments: invalid arguments, exit 2 | match |
| 023 | `subdir` is a directory, so `Error: Cannot read file 'subdir'.`, exit 2 | match |
| 001 | Banner with SGT. Every summary has ` SGT` before `.` / ` \|`. The booking detail line is `Showing: S1, Inception, … 21:28 SGT`. The seat map header ends with `SGT`. Exit 1 (overlap and taken errors). | match |
| 005 | Overlap targets re-checked: M1 18:00 overlaps S2 (17:24) and S1, and the earliest start, S2, is reported. 9999-12-31 23:00 + 148 min is out of range. 22:23 + 96 min = 23:59 is accepted. Listing sorted by start. All errors end `(SGT).` | match |

## 7. Brief compliance
Still console-only, offline and with no infrastructure. File mode reads a local file only, which is allowed. All four deliverables are still planned (tasks 4.3 and 4.4 updated for run modes and SGT). None found.

## 8. Decision documentation (D-023)
- **Owner request 1 (interactive vs file mode, user's choice):** met. No arguments gives interactive mode; `--file <path>` gives file mode. A-17 and A-25 give specific reasons and trade-offs. Interpretation caveats are in F-10. The verification gaps (F-01 to F-03) matter for whether the choice behaves as promised across languages.
- **Owner request 2 (SGT, more explicit):** met. It appears in:
  - the input rules (Singapore Time requirement, the A-07 wording);
  - output (every range ends `SGT`);
  - the banner (`All times are SGT (UTC+08:00).`);
  - help (`date and time in SGT`);
  - the date error (`Use yyyy-MM-dd HH:mm (SGT).`);
  - requirements §1 and §4, the proposal, and tasks 4.3 and 4.4.

  No stale `Use yyyy-MM-dd HH:mm.` (without `(SGT)`), no summary missing `SGT`, and no old banner remain anywhere (repo-wide grep). Only the usage string `add-showing <movieId> <yyyy-MM-dd> <HH:mm>` omits SGT, which is acceptable because the help description carries it.
- **Owner request 3 (every final decision with Why and Trade-off, presented for review):** largely met. CLAUDE.md Rules 2 and 5 are updated, the D-024 backfill was done, and the pack exists. The A-NN table in pack §3 is **byte-identical** to requirements §5 (diff-verified). Gaps: F-05 (D-024 has no Why or Trade-off of its own), F-06 (attributed or boilerplate reasons), F-07 (pack incomplete), F-08 (superseded entries not marked), F-13 (procedure not in a skill).
- **Mandatory check 5 (design and tasks):**
  - `App.Run(string[] args, Stream stdin, Stream stdout, bool stdinIsTerminal, Func<string, Stream> openFile, Action<string>? beforeExecute)` is used consistently by Program, `InputReadFailureIsFatal`, TestHarness and ConformanceTests.
  - The `openFile` resolver: `File.OpenRead` in Main, and relative to `baseDirectory` or the case directory in tests, with no `chdir`. This mirrors `run.sh`, as D-025 says.
  - New scenario test names follow the naming rule: `BannerIsPrintedFirst`, `FileModeRunsAScript`, `FileModeEqualsRedirectedInput`, `MissingFile`, `InvalidArguments`, `OptionIsCaseSensitive` (SessionTests), `HostTimeZoneHasNoEffect` (ShowingCommandTests).
  - tasks 4.2, 4.3 and 4.5 are consistent with D-025 (absolute path in the runner command) and D-018.
  - Gaps are F-03 and F-15.
- **Mandatory check 6 (stale references):**
  - "Session Start": none.
  - "ArgumentsNotSupported": none.
  - "arguments are not supported": only D-013 item 4 (F-08), plus older review reports, which are historical and acceptable.
  - Old banner: none.
  - Summaries without SGT: none.
  - `HH:mm.` without `(SGT)`: none.
  - Generator comment: F-12(a).

## Counter-positions on assumptions (for an arbiter)

**A-17 (revised): "option" = a command-line flag.**
- *Author's position:* a flag keeps one interpreter, is scriptable and conformance-testable, and a menu adds untestable interactive UI.
- *Counter-position:* the owner said "Let user have the option" while reviewing an interactive program. A non-technical reading is that the user picks the mode inside the program (e.g. a first line `file <path>` or a start-up question). A flag-only design hides the option from users who just double-click or run `app`.
- *Middle ground that keeps determinism:* keep the flag, and also print the hint "(Run with --file <path> to execute a script.)" in `help`, or add a `run <path>` command. The second is rejected today under D-013 item 4, which D-023 partly superseded, so it is worth re-asking.
- I don't insist on the menu, but the interpretation should be flagged to the owner in the pack (F-10), not decided silently.

**A-25: no command echo in file mode.**
- I agree with the author: output identical to `app < file` is the stronger contract.
- Minor counter-point: the stated trade-off "output doesn't show which command produced which line" is real, and an `--echo` option was not listed among the alternatives rejected. Optional addition.

**A-26:** agree (fixed UTC+08:00, no tz database). Only the wording fix in F-09(c).

## Verdict

**FAIL.** There are 3 major findings (F-01, F-02, F-03) and no blockers. All re-derived expected outputs match byte for byte, the generator reproduces `conformance/cases` exactly, the spec check passes, and the runner runs cleanly. The majors are all verification gaps in the new file-mode behaviour: the spec text is right, but neither the conformance suite nor the listed tests would catch the most likely cross-language deviations. Fixing them takes two new generated cases and one new scenario plus test.

## Triage


### Triage entries (authoring agent, 2026-11-28)

| Finding | Response | Action |
|---|---|---|
| F-01 | Accept | Cases 024 (009 bytes) and 025 (017 bytes) in file mode. `FileModeEqualsRedirectedInput` is a theory over cases 001, 009, 014 and 017. |
| F-02 | Accept | Case 026: the script has no `exit`, stdin holds `nope\nexit\n`, expected output is the banner plus `No movies.`, exit 0 |
| F-03 | Accept | New scenario "File mode from a terminal shows no prompt". Tests use `interactive: true` and a stdin that throws if read. |
| F-04 | Accept | Any second argument is a literal path. Cases 027 (`-`) and 028 (empty). |
| F-05 | Accept | D-024 now has its own Why and Trade-off |
| F-06 | Accept | Reasons the owner didn't give are relabelled as the agent's understanding. Real trade-offs replace "None". |
| F-07 | Accept | Pack regenerated: lists all D entries, §1 includes D-024 to D-026, D-025's trail corrected |
| F-08 | Accept | D-013 item 4 and D-014 marked in place. Header format updated. Affects backfilled in D-026. |
| F-09 | Accept | A-17, A-25 and A-26 wording corrected |
| F-10 | Accept (flag) | The interpretation is flagged in D-023 and the pack for the owner to settle |
| F-11 | Accept | project.md "Covers" text mentions run modes and SGT |
| F-12 | Accept | Generator cites D-025 and writes with `newline="\n"` |
| F-13 | Accept | openspec-workflow step 2a covers the owner gate and the decision review pack |
| F-14 | Accept | `Program.OpenForReading` uses a `FileStream` with `FileShare.ReadWrite \| FileShare.Delete` |
| F-15 | Accept | Read-failure scenario generalised to the command source. Test `InputReadFailureIsFatalInFileMode` added. |
