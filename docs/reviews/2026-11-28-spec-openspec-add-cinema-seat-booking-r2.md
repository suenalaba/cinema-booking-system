# Adversarial review: mode `spec`, subject `openspec-add-cinema-seat-booking`, round 2

- **Date:** 2026-11-28
- **Reviewer:** fresh sub-agent (did not author the material)
- **Skill:** `.claude/skills/adversarial-review/SKILL.md`, mode `spec`, severity per D-010
- **Owner standard applied (D-011, owner message #8):** "for the same specs, if coded in a different language (e.g.
  python) the functionality should be exactly the same."

## Inputs

| File | shasum -a 256 |
|---|---|
| `test.md` | `7df15e1aa7633ffbda6b9656b9729e404b543a37174a0612eb8e1be094c8effa` |
| `CLAUDE.md` | `2a23d3e256c1c42191fe3056f3238e0e1c7e52fb2f254a886461ba7d0e091cc4` |
| `docs/prompts/00-owner-instructions.md` | `0b43ac6daa257c79fdd84b0f1449bab33843eaae72de248dcc213d0e7922465c` |
| `docs/decisions.md` | `c77ed0e48d34c4b473950791ad8e6444217c99404c49c87b5638fb8405d6b4fc` |
| `docs/open-questions.md` | `9674a29f2e21fb6366565eedc627cd211fd9e7ca8afed10ae151a6059cbca6a2` |
| `docs/requirements.md` (v0.3) | `382a9d521c300a538ec0d409ce5a0da9d5f6c82cb1addf693bc215972e6d8c89` |
| `.claude/skills/openspec-workflow/SKILL.md` | `cce4902d512bfe8637f7ae49213346f9bc042dda32365e78940db908f51b9457` |
| `.claude/skills/adversarial-review/SKILL.md` | `d42f1d43217fe193078662d3944b5faf249d021f205bd9a0fded840a26b79254` |
| `openspec/project.md` | `7b74f3e801785e6b45e4a238ea93e5b78a5eaa877bf031a543cdcfa18e046765` |
| `openspec/changes/add-cinema-seat-booking/proposal.md` | `2f6b65e54ed4b319f982d3f2f615db38c6575ba996f76ea82d712f59976c0aec` |
| `openspec/changes/add-cinema-seat-booking/design.md` | `1c2f3619536a6e3e62a2a8ab4163ebe983f98e9c867fa3a8bc3f4fdcb037a1a0` |
| `openspec/changes/add-cinema-seat-booking/tasks.md` | `60e0694acc8272f556b4f0b9bcb20f26659eb6945d9e23ae53c41ef53c074376` |
| `.../specs/booking/spec.md` | `cbd8f40461a943a02577a3f6c10b5108e2bb949010fb58eb972514edba179a92` |
| `.../specs/console-session/spec.md` | `2daea3c61ba78d3e79d53bf31075355409d6c95878f3f37619124baa34b25b52` |
| `.../specs/hall/spec.md` | `83e81ece9e173b65e3e244a54b7e952047dfaae297d6b7a2e80f36d031026f37` |
| `.../specs/movies/spec.md` | `4a2fc044a733eeb4b8444b77a1adaf2e4a542d20f1670bf719033e134f8b5923` |
| `.../specs/seat-map/spec.md` | `fccb96bd6d427a141ec8dbed4b0fa4e057aa2658cd4fc6ba7cb273ed6c32c86c` |
| `.../specs/showings/spec.md` | `df735b618cec2c27de9063a037f3541d0d03e2b63b6d081375966db72e065854` |
| `conformance/run.sh` | `712d2bcf8ee5fdb346bf080fb91d901acf4ac687fc945bc60e2a9821fb9972a0` |
| `conformance/cases/001-golden/input.txt` | `23be797c1096ef88331223fdb9de493959c586c2fb2ea141ed9e396b1f54ef29` |
| `conformance/cases/001-golden/expected-stdout.txt` | `0334bc0cc1f55c90110106a10c2f2b3f9014d68a82ff72c6564854479ceb2f5b` |
| `conformance/cases/002-session/input.txt` | `f9a8584bac1dcb1e1e5d101bb68a25b9eb5d7b9cf1bea5101d1a4372e57fffc1` |
| `conformance/cases/002-session/expected-stdout.txt` | `b0e52636cee1a75d159606ae13765fbfde6983b68300e396fdfd48136a9f7642` |
| `conformance/cases/003-hall/input.txt` | `cb380152a6e00a5d71c9d175daadf11c4e484307a62323afcdd4c70ad8c72c13` |
| `conformance/cases/003-hall/expected-stdout.txt` | `78f002c2d3855ca747f68f6550794453cee6dff51e4ed94ddde45372940cdc8a` |
| `conformance/cases/004-movies/input.txt` | `b9d36941b1cea663e8c1580b7ec865676ef0e886aa92c56f772680fed21959f0` |
| `conformance/cases/004-movies/expected-stdout.txt` | `fdb8e03123203698f9a7103d39dc186d0064ec7ff56de87e6fdbf636a3d23e16` |
| `conformance/cases/005-showings/input.txt` | `0d0dc903020cfcfec81bd2919571473197b23dadbc25f4fa688803d4204aca06` |
| `conformance/cases/005-showings/expected-stdout.txt` | `2730236130ef4f6c08b1996fe4bbe3c341f604d8811c296ad8442df814cc0952` |
| `conformance/cases/006-booking/input.txt` | `beb84b24d265aa613ff89bc202088c11b27b34917ad8c7beded29b8c4577bf02` |
| `conformance/cases/006-booking/expected-stdout.txt` | `5cbc538fab0f4b62a0fcaea568fd10759965884aef5c6b68aa777ced4b6fe6f5` |
| `conformance/cases/007-cancel-lookup/input.txt` | `0f9a1c72f9a436307088ace2e61e83b888ff62873983999f34d2a7fbaf6b637f` |
| `conformance/cases/007-cancel-lookup/expected-stdout.txt` | `6912a867a503b47006a58b9c412e95f30007e8eda34d1d7245c053d6912b7963` |
| `conformance/cases/008-eof-without-exit/input.txt` | `ed89d750b49ff4a18d48c93e9e4fae6de26a1f6e9d64f267bbf039be13c03984` |
| `conformance/cases/008-eof-without-exit/expected-stdout.txt` | `54f24abab0d105887097a6c0d009f874bdeb2d8ad3bf4e57fe95046fb4ed8ce5` |
| `conformance/cases/009-encoding/input.txt` | `cfd1f9fefdef043fbf4323a19d7c8e49ba1a283c8fe0f9a68b7f50349dba9c58` |
| `conformance/cases/009-encoding/expected-stdout.txt` | `dba1548490dd6f2500cc06d304a9db4d3b36a1735c818f7ed91e9a2e79847eb6` |
| `conformance/cases/010-arguments-rejected/args.txt` | `611a149373406e94eb5474be73383f4622047f3048d5a57cc95ad37f03495423` |
| `conformance/cases/010-arguments-rejected/input.txt` | `b57b46da11450659c4ca423c1a2d0a7193a59b2f370a3d1f256bb5dd7970dcd7` |
| `conformance/cases/010-arguments-rejected/expected-stdout.txt` | `f7533785c6e31484e6c6249965b68dea2b64c180a3537ca77fcf5e61269d6fb2` |
| `conformance/cases/011-lines-after-exit/input.txt` | `1eef87eda8160416e0eae6880172c12fddaa7ac5f8f712f1dfea5f1b509a5c94` |
| `conformance/cases/011-lines-after-exit/expected-stdout.txt` | `5c4768786c7123951148a7a135ca81ca82d459ce9847e2e2dd97f366a06f16f3` |
| `conformance/cases/012-empty-input/input.txt` | `e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855` (empty) |
| `conformance/cases/012-empty-input/expected-stdout.txt` | `42d4a3ae2971c93f7c7095732496495605ec20046479a5b4271ed628c4c7af13` |
| `conformance/cases/013-wide-hall/input.txt` | `8a0fb225a47a261e6a6c6bddf492424975466b450a3dbdea1b186d69d73ceec4` |
| `conformance/cases/013-wide-hall/expected-stdout.txt` | `ca9ab97ea90d1e50289ea07884d23e7d069cd745515d9948420cd716289cbbd7` |
| `expected-exit-code.txt` = `1` (001–007, 009) | `4355a46b19d348dc2f57c046f8ef63d4538ebb936000f3c9ee954a27460dd865` |
| `expected-exit-code.txt` = `0` (008, 011, 012, 013) | `9a271f2a916b0b6ee6cecb2426f0b3206ef074578be55d9bc94f6f3fe3ab86aa` |
| `expected-exit-code.txt` = `2` (010) | `53c234e5e8472b6ac51c1ae1cab3fe06fad053beb8ebfd8977b010655bfdd3c3` |
| `docs/reviews/2026-11-28-spec-requirements-v0.2-r1.md` | `94711db804da5d8b8a87dcb8d85d537ff92e3da06073d6ee76ff97cc2e15b3bf` |
| `docs/reviews/2026-11-28-arbitration-requirements-v0.2.md` | `6112936841ff468e539cc202e60ed8340e4fd9054914ead43a5a799dec1ab297` |

## Findings table

| ID | Severity | Location | Finding | Suggested fix or question |
|---|---|---|---|---|
| F-01 | blocker | console-session/Interactive Prompt (l.41–54); console-session/Session End And Exit Code | **Flushing and write-before-read ordering are not specified.** The spec fixes only *which* bytes appear. It never says that the prompt and every command's output must be written out (flushed) before the next line is read. Some implementations follow the spec and still diverge: (a) a Python implementation that uses `sys.stdout.buffer.write` on a TTY (line-buffered) leaves `> ` in the buffer while blocked on `sys.stdin.buffer.readline()`, so the user never sees a prompt; (b) an implementation that reads stdin to EOF and then processes everything produces exactly `banner\n> No movies.\n> ` and passes the "Terminal input shows prompt" scenario, yet is unusable interactively. Interactive use is the primary way an assessor runs the app, and two agents can diverge here on observable behaviour, so this is a blocker under D-010. Only design.md (`AutoFlush = true`, "interactive use must not wait for EOF") pins it, and design.md is C#-only. | Add to Interactive Prompt: "Before reading each line, the system SHALL have written all output produced so far, including the prompt, to standard output, with no buffered output withheld. Each line SHALL be executed as soon as its terminator (or end of input) is read; the system SHALL NOT wait for further input before executing a complete line." Add a scenario. |
| F-02 | major | console-session/Input Decoding And Line Splitting, Output Format; design.md InputReader/App/Program | **The byte contract is undefined when stdin/stdout is a Windows console.** On a Windows console, `Console.OpenStandardInput()` returns bytes in the console input code page (e.g. 437/850), not UTF-8. Python 3.6+ uses `WindowsConsoleIO`, so `sys.stdin.buffer` delivers UTF-8. So typing `Café` interactively gives `Error: Unknown command 'Caf�'…` in C# and `'Café'` in Python. Output is the same in reverse: raw UTF-8 bytes written to a console with a non-UTF-8 code page show mojibake in C#, while Python renders them correctly. End of input is unspecified too: Ctrl+Z+Enter on Windows versus Ctrl+D on POSIX. | Either scope the byte contract explicitly ("The byte-exact rules apply when standard input and output are files or pipes. When they are a terminal, the text SHALL be exchanged as Unicode characters with the same content"), and tell design.md to set `Console.InputEncoding`/`OutputEncoding` to UTF-8 for TTYs. Or declare Windows-console interactive non-ASCII out of contract, in A-19/A-24. State the EOF key per platform in the README task. |
| F-03 | major | console-session/Interactive Prompt ("interactive terminal") | **TTY detection is not pinned and differs in practice.** On Windows, `app < NUL`: Python's `sys.stdin.isatty()` returns **True** for the NUL character device (a known CPython/MSVCRT behaviour), so it prints `> `. .NET `Console.IsInputRedirected` checks `GetConsoleMode`, which fails for NUL, so it prints no prompt. Same spec, different stdout. | Define "interactive terminal" operationally: "standard input is a terminal: on POSIX, `isatty(0)` is true; on Windows, the handle is a console input handle (the console-mode query succeeds)". Note the NUL case explicitly. |
| F-04 | major | console-session/Session End And Exit Code (l.218–220) vs Unexpected Error Containment (l.235–238) | **Output-write failures fall between two rules.** "A failure outside command processing (e.g. standard output cannot be written)" → `Fatal error.`, exit 2. But stdout is almost always written *during* command processing, which Unexpected Error Containment covers: print `Error: An unexpected error occurred.`, "leave all state as it was before the command", continue. Consequences: (a) after `book` has committed, a write failure cannot honour "leave all state as it was", so the rule is unimplementable; (b) under design.md, the C# CommandProcessor catches the IOException and tries to write the unexpected-error line, which throws again, so the result is exit 2 only by accident. If the failure is transient (e.g. ENOSPC on a file), the session continues with exit 1. (c) A naive Python implementation gets `BrokenPipeError`, and if the final flush at interpreter shutdown also fails, CPython exits with **120**. A C implementation dies by SIGPIPE (shell sees 141). | State: "Any failure to write standard output, at any point, is fatal: the system SHALL stop immediately, write `Fatal error.\n` to standard error (ignoring failures doing so), and exit with code 2, regardless of earlier errors. A broken pipe SHALL be treated the same way (the process SHALL NOT terminate by signal)." Restrict "leave all state as it was" to failures before any state change, or drop it. |
| F-05 | major | console-session/Echoed Tokens (l.138–141) vs console-session/Output Format (l.184) | **Contradiction.** Output Format: "There SHALL be no colour or other terminal control sequences." Echoed Tokens: echo the token "character for character". Input `\x1b[31mred` → the unknown-command error echoes an ESC sequence. Conformance case 009 already pins an echoed raw U+000D (`Error: Unknown command 'a\rb'…`), which is itself a control character mid-line. One careful implementer will sanitise and another will not. | Decide on one rule. Either "Echoed tokens are emitted unchanged even if they contain control characters; the Output Format prohibition applies only to text the system generates", or define an escaping rule (e.g. U+0000–U+001F, U+007F → `\xHH`) and update 009. |
| F-06 | major | conformance/cases (all); console-session definitions comment (l.3–6) | **The conformance suite misses the traps most likely to make a Python and a C# implementation diverge.** The spec pins each of these, but nothing verifies them. Python behaviours below were verified locally. (a) **Non-ASCII case folding in keywords:** Python `'exıt'.upper()=='EXIT'` (U+0131), `'ſeats'.upper()=='SEATS'` (U+017F), `'booKings'.lower()=='bookings'` (Kelvin sign U+212A). (b) **Digits:** Python `int('٣')==3`, `'٣'.isdigit()`, `re.match(r'^\d+$','٣')`; `int('+5')`, `int('1_0')`; C# `int.TryParse("+5")` succeeds. Only `-1` and `x` are tested. (c) **Whitespace classes:** a line made only of `\x0c`, `\x0b`, U+00A0 or U+3000 (spec: an unknown command; Python `str.strip()`/C# `IsNullOrWhiteSpace`: blank). Titles with a trailing `\x0b`/NBSP (Python `strip()` → `'Up'`, valid; spec: invalid). Tokens separated by tab are not covered either. (d) **Decoding:** only `FF` and a truncated `E2 82` are tested. Overlong `C0 AF` (→2 U+FFFD), surrogate `ED A0 80` (→3), `F4 90 80 80` (→4), a truncated sequence at EOF, and a leading `FF FE` (a C# `StreamReader` with default `detectEncodingFromByteOrderMarks: true` would decode the stream as UTF-16) are untested. (e) A lone `\r` at the end of input, and `\r\r\n`. (f) Quoted keyword `"exit"`, `"seats" S1`. | Add cases, e.g. `014-unicode-traps` (a, c), `015-number-traps` (b), `016-decoding-traps` (d, e), and extend 002 with (f) and tab separators. In design.md, pin keyword comparison to an explicit ASCII fold (not `OrdinalIgnoreCase` or `ToUpperInvariant`), and pin `detectEncodingFromByteOrderMarks: false` if a `StreamReader` is used. |
| F-07 | major | showings/Showing Scheduling, console-session/Output Format; conformance/cases/005-showings | **Zero-padding of years 0001–0999 is untested.** The spec says "4-digit year … zero-padded", and the accepted range starts at 0001. With glibc, Python's `datetime(1,1,1).strftime('%Y')` gives `1`, not `0001`, so a Linux Python implementation prints `Up, 1-01-01 10:00 to …`. 005 tests the rejection of `0000` but no successful showing before year 1000. Leap-century rules (1900-02-29 invalid, 2000-02-29 valid) are untested too. | Add to 005, or a new case: `add-showing M2 0001-01-01 00:00` → `Showing Sn added: Up, 0001-01-01 00:00 to 0001-01-01 01:36.`, plus `1900-02-29` (rejected) and `2000-02-29` (accepted). |
| F-08 | major | design.md CinemaService `Cancel(int bookingId)` (l.105–106), `ArgumentParsers.TryParseEntityId`; booking/Booking Cancellation; conformance 007 | **Who formats the not-found message for an ID that matches the pattern but names nothing?** The spec echoes the token as typed: `cancel b9` → `Error: Booking 'b9' not found.` design.md says `Cancel(int)` "throws for an unknown … booking". The service has only the int, so the natural `Messages.BookingNotFound($"B{id}")` prints `'B9'`. The same risk applies to `seats s9`, `bookings s9`, `booking b9`, `add-showing m9 …`, `book s9 …`. Every not-found case in the suite uses either uppercase (`S9`, `B9`, `M7`) or a non-matching token (`X1`, `S01`, `B0`, `M0`), so the divergence would pass conformance. | design.md: "The CLI resolves every entity token first (FindX) and produces the not-found message with the raw token; service methods never produce not-found texts." Add conformance lines `cancel b9`, `seats s9`, `booking b9`, `add-showing m9 2026-12-01 10:00`. |
| F-09 | major | design.md Tests → `CinemaServiceConcurrencyTests` (l.174–182); booking/No Double Booking scenario ("50 threads") | **The concurrency test design is flawed.** (a) 50 thread-pool *tasks* blocking in `Barrier.SignalAndWait` starve the pool. The pool starts with about one thread per core and injects more slowly (roughly 1–2 per second), so the first trial takes tens of seconds, and xUnit's parallel test collections make this worse. The spec scenario says 50 **threads**; pool tasks are not guaranteed to be distinct threads running at once. (b) `SignalAndWait()` without a timeout hangs the test run forever if any participant faults before reaching the barrier. (c) Under `TreatWarningsAsErrors`, xunit.analyzers rule xUnit1031 (blocking task operations such as `Task.WaitAll` or `.Result` in a test) can break the build, and agents will work around it in different ways. (d) `ConcurrentOverlappingMultiSeatRequests` does not say whether a Barrier is used. Its assertions are weaker than what the design permits: with sets {A1,A2},{A2,A3},{A3,A1},{B1,B2}, exactly 2 bookings must succeed in every trial. | Specify: dedicated `Thread`s (or `TaskCreationOptions.LongRunning`), `new Barrier(n)` with n equal to the thread count, `SignalAndWait(TimeSpan.FromSeconds(10))` asserted true, joins with a timeout, `async Task` tests using `await Task.WhenAll`. Assert "exactly 2 successes" for the overlap test, and assert the already-booked message text for failures. |
| F-10 | major | design.md `ConcurrentBookAndCancel` (l.181–182); booking/No Double Booking | **ConcurrentBookAndCancel is too vague to reproduce, and its spec scenario is missing.** The task count, the ratio of book to cancel, and how a cancel task learns a booking ID that may not exist yet are all unstated. So is which exceptions are expected and tolerated (unknown booking, already cancelled, seat taken), and whether a Barrier is used. Two agents will write materially different tests, and D-010 item 8 fixes "the test list". The requirement covers concurrent cancellation, but no `#### Scenario:` does, so a Python implementer following only the specs may not test it at all. | Specify, e.g.: pre-create booking B1 on A1, then N=50 threads (Barrier): 25 call `Cancel(1)` (expect exactly 1 success, 24 already-cancelled), 25 call `Book(A1)` (at most 1 success). Assert the invariant and that successes ≤ 1 for each operation type. Add a matching scenario to booking/No Double Booking. |
| F-11 | major | All spec deltas: HTML comments at console-session l.3–6, booking l.3–6, showings l.3–5, hall l.3; openspec-workflow SKILL Archive step | **Normative definitions sit in HTML comments outside any requirement.** "Whitespace = space and tab", "case-insensitive = ASCII only", "printable ASCII", "arbitrary precision", the **showing summary format** (used by 7 outputs), "seat order", "canonical seat", "proleptic Gregorian" and the operator model are all inside `<!-- -->`. They are (a) invisible in rendered Markdown, (b) carry no SHALL, and (c) are not requirement blocks, so the archive procedure ("ADDED: append" requirements) gives no rule for carrying them into `openspec/specs/`. After archive, the current-truth specs could lose the definition of the showing summary. The archived format also needs `## Purpose`, which no delta provides. | Move the definitions into requirements, e.g. `### Requirement: Text And Number Conventions` (console-session), `### Requirement: Showing Summary Format` (showings), `### Requirement: Seat Notation And Order` (booking), each with SHALL and a scenario. Add a Purpose paragraph per capability to proposal.md or the skill's archive step. |
| F-12 | major | tasks.md 1.3–1.4; D-009 "Coverage tool: None" | **`dotnet new xunit` output varies, and tasks don't normalise it.** The template adds `coverlet.collector`, a global `<Using Include="Xunit" />`, and template-band-specific package versions. Depending on the SDK band, it may target a different xunit line. Task 1.4 says only to "pin the test package versions" and delete `UnitTest1.cs`. One agent keeps coverlet (contradicting D-009) and another removes it, which gives different csproj files and lockfiles. `dotnet new console` on .NET 10 also generates top-level statements, while design.md requires `Program.Main`. | Give the exact csproj contents (PackageReferences, Usings, `IsPackable`, etc.) for all three projects in design.md, or state "remove `coverlet.collector`; keep or remove the global Using `Xunit`" and "replace the top-level statements with `static int Main(string[] args)` in `Program`". |
| F-13 | minor | design.md Layering/Messages, Cli types | D-010 item 8 says public type and member names are fixed. But `Messages` names only 4 of its factory methods (HallLocked, NoHall, Overlap, SeatsTaken). The visibility (public or internal) of `App`, `InputReader`, `Tokenizer`, `ArgumentParsers`, `OutputFormatter` and `SeatMapRenderer` is unstated; only `CommandProcessor` is declared `internal sealed`. | List all `Messages` members, and state the visibility of each Cli type. |
| F-14 | minor | design.md `TryParseWholeNumber` (l.120–124) | "strips leading zeros; remaining length over 9 means out of range; otherwise parses manually" leaves an all-zero input (`0`, `000`) as the empty string. Conformance `hall 0 5` would catch a crash, but the behaviour is unspecified. | "If nothing remains, the value is 0." |
| F-15 | minor | decisions.md D-010 items 8 and 9 | Both are stale. "The spec (`requirements.md` and `design.md`) fixes all observable behaviour" and "implementation starts only after `requirements.md` and `design.md` both PASS" contradict D-011/D-015 (the OpenSpec deltas and conformance are normative) and CLAUDE.md Rule 5 (the gate covers proposal, deltas, design, tasks and conformance). Neither item is marked superseded, which CLAUDE.md Rule 2 requires. | Add a D-entry superseding D-010 items 8 and 9, or annotate them, pointing to Rule 5 and D-015. |
| F-16 | minor | D-012 ("a small check script added during implementation"), D-014 ("cases are generated from a script") | Neither script exists in the repo. Neither appears in design.md's "exact" layout or in tasks.md. An agent that follows D-012 adds a file that another agent following tasks.md does not. | Add both to the layout and tasks (with paths), or reword D-012/D-014. |
| F-17 | minor | hall/Hall Configuration l.10; booking/Seat Booking step 4 | Hall output does not say that `{R}`/`{S}` are printed without leading zeros (only the scenario `hall 003 05` shows it; movies states it explicitly). "The row letter's position (A=1)" doesn't say how lowercase letters map. | Add "decimal without leading zeros" and "case-insensitively (a=A=1)". |
| F-18 | minor | movies/Movie Creation, booking/Seat Booking | Titles and names "valid if every character is printable ASCII (U+0020–U+007E)", but `"` can never reach them, because the tokeniser rejects it everywhere except as a delimiter. The help text and error message imply it is allowed. | Add a note: "`\"` cannot appear in a title or name (see Tokenisation)". |
| F-19 | minor | conformance/run.sh l.34; console-session/Output Format scenario "Errors go to standard output" | run.sh discards stderr, so "nothing is written to standard error" is never verified. Stray warnings or debug output on stderr pass. There is also no per-case timeout, so an implementation that blocks hangs the runner. | Capture stderr and require it to be empty unless `expected-stderr.txt` exists. Optionally add a timeout if `timeout` is available. |
| F-20 | minor | console-session/Session End And Exit Code | SIGINT/Ctrl+C behaviour (message, exit code) is unspecified. By default, Python prints a `KeyboardInterrupt` traceback to stderr and the process dies by SIGINT. .NET terminates the process. | Declare it out of contract, or specify it (e.g. no stdout output, exit code 130). |
| F-21 | minor | docs/requirements.md §1; A-06; tasks.md 4.4 | Some arbitration text is only partly applied. Dispute 1, change 1 required a §1 "Concurrency scope" statement that the console is sequential; §1 only says the service is thread-safe (the point appears in A-22 and the booking spec). Dispute 3, change 3 wanted the remake example ("Dune (2021)") in the A-06 rationale; it is absent. Dispute 4, item 6 wants the trade-off note to name the script-then-interactive limitation; task 4.4 doesn't say so. | Apply the three text changes. |
| F-22 | minor | tasks.md 4.3–4.4; D-010 item 6; test.md "Submission" | Two gaps against the brief. Nothing tasks the creation of the implementation prompt(s) (`docs/prompts/01-…`), which are the reproduction entry point the brief's reproducibility test needs. And the README is not tasked to list and label the four deliverables. | Add a task: "save the implementation prompt verbatim as `docs/prompts/01-implement.md`". Add "Deliverables index" to the README contents in 4.3. |
| F-23 | minor | A-24 | Counter-position (see below): restricting titles and names to ASCII is not needed for cross-language determinism. | Arbiter. |

## Mandatory check 1: Conformance vs specs (each case derived from the spec text alone)

I derived every expected line from the spec text before comparing. I compared bytes with `xxd`: every file ends in `0A` except `008` and `013` `input.txt`, which have no final newline by design, and `012` `input.txt`, which is empty. No `\r` appears in any expected-stdout except the deliberate one in 009. Help padding was checked by script: each description starts at column 49 (2 + 46), the longest usage is 43, and there are no trailing spaces. The 004 long titles are 101 and 100 `A`s.

| Case | Derivation highlights (spec rule) | Exit (derived) | Match |
|---|---|---|---|
| 001-golden | `m2` lowercase ID (Entity Identifier Syntax); [20:00,21:36) overlaps S1, ID not consumed; seat sort A1, A2; `a2 B3` → only A2 reported (all-or-nothing); SCREEN indent floor((16−6)/2)=5; listing by start; cancel; no active; lookup with Cancelled | 1 | Yes |
| 002-session | help lines 2–14; blank, `   \t`, `#`, `   #` ignored; `HELP extra` → `Usage: help` (count check after case-insensitive match); `Delete`; `""` → `''`; `exit now`; 3 tokeniser errors (rules 5, 4, 3); `book S1 Bob` usage; `seats "s 1"` echo after quote removal; `MoViEs` | 1 | Yes |
| 003-hall | singular nouns; `003 05` leading zeros; 27/0/x/huge → rows; 0/31/`-1` → seats; `hall 3` usage; showing on the 3x5 hall; `hall 4 4` locked; `hall 30 4` → rows error (range before lock); `hall 3 5` locked | 1 | Yes |
| 004-movies | `"  The Matrix " 0136` trimmed, 136; `"   "`; `Ébène` (bytes `C3 89 62 C3 A8 6E 65`) → title error; `"" 0` title first; 601/0 duration; `dune 166` dup shows stored `Dune (M2)`; `dune 0` duration before dup; `"the matrix"` dup M1; `Pipe \| Dream`; 101 chars rejected, 100 accepted; `"Tab\tTitle"` (byte `09`) → not printable | 1 | Yes |
| 005-showings | movie first (`M7 bad bad`); hall after date-time; `M0` pattern fail → not found; Feb 29 2026; `9:00`; month 13; `24:00`; `10:60`; year 0000; end overflow 9999-12-31 23:00+148; `17:30`+96=19:06 overlaps; `17:24` back-to-back; `18:00` overlaps S2 and S1 → earliest start S2; midnight crossing; 2001; 2028-02-29; 22:23+96=23:59 (limit inclusive); list by start | 1 | Yes |
| 006-booking | S9; `S01`; `"  "`; `"Ébène"`; first malformed `A01`; format before range (`Z9 A0` → A0); `a11` → canonical `A11`, `rows A-C, seats 1-10`; D1; huge; dup `b1` → `B1`; success sorted; all-unavailable `A1, A2, A10` (seat order numeric); `B10, C2, C10`; SCREEN floor(25/2)=12; 23 of 30 | 1 | Yes |
| 007-cancel-lookup | `cancel b1`; already-cancelled message uses canonical `B1` without quotes; `B9`/`X1`/`B0` not found with token; lookups Active/Cancelled; `bookings s1`; `S3`; rebook released A1 → B4; SCREEN floor(4/2)=2 | 1 | Yes |
| 008-eof-without-exit | final line without terminator processed; 1x1 SCREEN max(0, floor(−1))=0; nothing after EOF | 0 | Yes |
| 009-encoding | BOM `EF BB BF` dropped; CRLF stripped; `Café`; `x FF y` → 1 U+FFFD; `"E2 82"` → maximal subpart = 1 U+FFFD → not found `'�'` (`EF BF BD`); `a\rb` mid-line CR kept and echoed; `exit\r\n` | 1 | Yes |
| 010-arguments-rejected | one argument → exact line, no banner, exit 2 | 2 | Yes |
| 011-lines-after-exit | `nope` never read | 0 | Yes |
| 012-empty-input | banner only | 0 | Yes |
| 013-wide-hall | W=37, floor(31/2)=15; two-digit fields ` 10 11 12` | 0 | Yes |

**Result: no mismatch, and every case's output is fully determined by the specs.** "Not read" in 010/011 is unobservable through stdout, which is acceptable. Coverage gaps are F-06, F-07 and F-08.

## Mandatory check 2: Cross-language determinism (C# vs Python)

| Area | Determined by spec? | Divergence risk | Finding |
|---|---|---|---|
| UTF-8 decoding / replacement counts | Yes (maximal subparts). CPython ≥3.3 and .NET Core ≥3.0 both comply (Python verified: `ED A0 80`→3, `C0 AF`→2, `F4 90 80 80`→4, `E2 82`→1). Go-style per-byte loops would differ. | Untested variants; UTF-16 BOM auto-detect in C# `StreamReader` | F-06 |
| Line splitting per line vs whole stream | Equivalent, because `0A` terminates any ill-formed subpart | None found | — |
| Python text-mode stdin (universal newlines splits on bare `\r`) | Spec says read bytes; 009 `a\rb` catches it | Covered | — |
| C# Console encoding (redirected) | design uses raw streams | None found for pipes and files | — |
| Console encoding (terminal, Windows) | **No** | Real divergence | F-02 |
| TTY detection | Loosely | `< NUL` on Windows | F-03 |
| Output flushing / write-before-read | **No** | Real divergence | F-01 |
| stdout vs stderr ordering | Only `Fatal error.` goes to stderr; relative order is not compared | Acceptable | — |
| Broken pipe / stdout write failure | Contradictory | Exit 2 vs 1 vs 120 vs 141 | F-04 |
| Date validation, proleptic Gregorian, range | Yes | Year padding (glibc `%Y`); Python `OverflowError` on `+timedelta` if checked late (spec orders the check, conformance covers it) | F-07 |
| Regex `$` before trailing `\n` | Tokens can never contain `\n` (split first) | None found | — |
| `\d` Unicode-aware | Spec uses explicit `[0-9]` | Untested (`٣`, fullwidth) | F-06 |
| Case folding | Pinned ASCII-only | Untested for keywords (`ı`, `ſ`, Kelvin) | F-06 |
| Trimming / whitespace | Pinned to space and tab | Untested (`\x0b`, `\x0c`, NBSP) | F-06 |
| String length | Titles and names are ASCII, so code units = code points | None found | — |
| Sort stability | Every sort key is unique (IDs; showings cannot share a start; seats are deduplicated before sorting) | None found | — |
| Integer overflow | Arbitrary precision pinned; tested for hall, ID and seat | `+5`, `1_0` untested | F-06 |
| `exit` with surrounding whitespace / quoted / mixed case | Determined (trimmed, quote-removed, ASCII fold) | `"exit"` untested | F-06 |
| Echo of control characters | Contradictory | Sanitise or not | F-05 |
| Unknown-ID echo case | Determined (raw token) | C# design pulls toward canonical | F-08 |
| SIGINT | No | Different stderr and exit | F-20 |

## Mandatory check 3: Validation order completeness

| Command | Order | Complete? |
|---|---|---|
| (all) | ignore blank/comment → tokenise (error stops) → keyword match → argument count → command-specific | Yes |
| hall | rows → seats → lock | Yes (003 covers it) |
| add-movie | title → minutes → duplicate | Yes |
| add-showing | movie → date-time (format, calendar, end limit) → hall → overlap (earliest start) | Yes. The date error message is the same for every sub-condition, so the sub-order doesn't matter. |
| seats / bookings / booking | single not-found check | Yes |
| book | showing → name → all formats (input order) → all ranges (input order) → duplicates (first repeated token) → availability (all, seat order) | Yes. `A1 A1 Z1` → range error for Z1, because existence comes before the duplicate check. |
| cancel | not found → already cancelled | Yes |
| help / exit / movies / showings | count only | Yes |

None found.

## Mandatory check 4: OpenSpec format

- **Structural self-check (scripted):** every delta has only `## ADDED Requirements`. All 34 `### Requirement:` blocks contain SHALL or MUST in the statement and have at least one `#### Scenario:`. Every scenario has `**WHEN**` and `**THEN**`. No stray headings. **Pass.**
- **Unique requirement names:** 34 names, none duplicated. They match the index in `docs/requirements.md` §3 (13/4/4/5/1/7).
- **Language-specific terms in the specs:** a grep for C#, .NET, Console, Culture, DateTime, PadRight, regex and library names found none. "global interpreter lock" appears only as a prohibited example, which is acceptable.
- **Format issue:** normative content in HTML comments, and no Purpose for archive (F-11).

## Mandatory check 5: design.md and tasks.md

- The layout, namespaces, types, API signatures and test list are mostly precise enough to regenerate the C# code. Gaps: F-12 (template output), F-13 (visibility and Messages members), F-14 (all-zero parse), F-16 (scripts missing from the layout).
- Contradictions with the specs: none in behaviour. F-08 is a design-induced risk of diverging from the spec's echo rule.
- Concurrency test design: F-09 (pool starvation, Barrier with no timeout, xUnit1031, weak assertions) and F-10 (ConcurrentBookAndCancel underspecified).
- design.md requires `Program.Main` (`static int`), which conflicts with the default top-level-statements template (F-12).

## Mandatory check 6: Brief and deliverables

- Four deliverables are mapped in `docs/requirements.md` §6. Code and the assumptions note are pending (tasks 4.3/4.4), which is expected at this stage. The README is not tasked to label the deliverables, and there is no task for the reproduction prompt (F-22).
- Stack stated and justified in the requirements document (§2), which closes r1 F-01.
- Console-only, offline, no infrastructure: compliant (NFR-1 to NFR-3; in-memory state; packages restored at build time only).

## Mandatory check 7: Process docs

- D-010 items 8 and 9 are stale against CLAUDE.md Rule 5 and D-011/D-015, and not marked superseded (F-15).
- D-012 and D-014 promise scripts that exist nowhere (F-16).
- CLAUDE.md, adversarial-review SKILL and openspec-workflow SKILL are otherwise consistent: severity, 3 rounds, arbiter, owner as last resort, the triage section, and the exemption limited to owner escalations. r1 F-14, F-27, F-29 and F-30 are verified fixed.

## Prior round reflection (r1 triage and arbitration)

| Item | Reflected? |
|---|---|
| r1 F-01 stack justification | Yes (requirements §2, project.md) |
| F-02 / F-31 | Yes (D-011) |
| F-03 fixed internal-error text, counts as error, seam | Yes |
| F-04 end overflow | Yes (Showing Scheduling, 005) |
| F-05 ID pattern | Yes, stricter per-prefix `^[Pp]…`, which is acceptable |
| F-06 / F-07 | Yes |
| F-08 / F-23 whitespace, ASCII text | Yes |
| F-09 input decoding | Yes, and extended with maximal subparts |
| F-10 echo after quote removal | Yes |
| F-11 literal formats and conformance | Yes |
| F-12 arguments | Superseded by D-013 (rejected, exit 2), applied |
| F-13 / Dispute 1 | Mostly. §1 sentence missing (F-21) |
| F-14, F-27 to F-30 | Yes |
| F-15 to F-22 | Yes |
| Dispute 2 (cancel, no check, operator model) | Yes (A-14; booking comment, but the operator model is in an HTML comment, see F-11) |
| Dispute 3 (ASCII folding, add-movie order, dup case) | Yes. The "Ébène vs ébène accepted" case is correctly reconciled to "rejected", because titles are ASCII-only. The no-Unicode-folding intent is now testable only through keywords, which are untested (F-06). The remake example is missing (F-21). |
| Dispute 4 (arguments rejected, README workarounds, case with args) | Yes (Session Start, 010, run.sh `args.txt`, task 4.3). The trade-off note item is missing (F-21). |

## Skill check 1: Hidden assumptions

- design.md assumes thread-pool tasks behave as "simultaneous threads" (F-09).
- The spec implicitly assumes stdin and stdout are byte streams even on a terminal (F-02).
- Otherwise every rule traces to an A-NN or D-NNN. None further found.

## Skill check 2: Ambiguity

F-01, F-03, F-04, F-05, F-08, F-10, F-13, F-14, F-17.

## Skill check 3: Gaps

F-01, F-02, F-06, F-07, F-12, F-16, F-19, F-20, F-22.

## Skill check 4: Contradictions

F-04 (Fatal vs Containment), F-05 (echo vs no control sequences), F-15 (D-010.8/9 vs Rule 5), F-12 (D-009 no coverage vs template).

## Skill check 5: Untestability

"SHALL NOT read standard input" (Session Start) and "lines after exit are not read" are not observable through stdout. That is acceptable, because the outcome is observable. Unexpected Error Containment is testable only through implementation hooks, which is acceptable and declared. Concurrent cancellation has no scenario (F-10). The stderr-empty scenario is not checked by run.sh (F-19).

## Skill check 6: Reproducibility risk

F-01, F-02, F-03, F-04, F-06, F-07, F-08, F-09, F-10, F-11, F-12.

## Skill check 7: Brief compliance

Console-only, no infrastructure, offline, stack stated and justified: compliant. Four deliverables mapped, with two tasking gaps (F-22).

## Counter-positions on assumptions

Assumptions accepted without counter: A-01 to A-22 (A-06, A-14, A-17 and A-22 as arbitrated in D-013).

**A-24 (titles and names restricted to printable ASCII): counter-position.**
The stated rationale is that ASCII "removes every behaviour that differs between languages: Unicode length, case folding, trimming, decoding". The decoding, trimming and folding parts are already pinned independently of the character set: UTF-8 with maximal subparts, space/tab-only trimming, and ASCII-only folding (which compares non-ASCII by code point). The only thing left is length, and that can be pinned just as precisely: "length = number of Unicode scalar values (code points)". In Python that is `len(str)`; in C# it is `s.EnumerateRunes().Count()`. After UTF-8 decoding with replacement there are no lone surrogates, so the count is unambiguous. So a rule such as "every character is a Unicode scalar value that is not a control character (general category Cc), 1–100 code points" is fully deterministic across languages. It keeps titles like `Amélie` and `Léon`, which a real cinema system would list. The cost is one pinned length rule, one `Cc` check, and the remaining risk that an implementer uses UTF-16 length in C#. That risk can be caught by a conformance case (an emoji title of exactly 100 code points). Normalisation (NFC vs NFD) must then be explicitly "none": `Amélie` composed and `Amélie` decomposed are different titles. Recommendation for the arbiter: either keep A-24 but correct its rationale (ASCII is a simplicity choice, not a determinism necessity), or adopt the code-point rule. I rate this minor because A-24 as written is deterministic and testable.

## Verdict

**FAIL**: 1 blocker (F-01) and 11 major findings (F-02 to F-12). `docs/open-questions.md` lists no escalations, so none are exempt.

## Triage

### Triage entries (authoring agent, 2026-11-28)

Note: CLAUDE.md changed during this review (D-016 owner approval gate), so its input hash above is stale.

| Finding | Response | Action |
|---|---|---|
| F-01 | Accept | New requirement console-session/Incremental Processing (flush before each read, execute each line at once) with a scenario. Design: `App` flushes explicitly; `InputReader` reads incrementally. |
| F-02 | Accept | The byte contract is scoped to files and pipes. On terminals, implementations configure UTF-8 where the platform allows. The EOF key is platform-defined (Input Decoding). Design sets the console encodings on Windows when interactive. |
| F-03 | Accept | Terminal defined operationally: POSIX `isatty(0)`; on Windows, a console handle (console-mode query). The null device is never a terminal. |
| F-04 | Accept | Any stdin or stdout I/O failure is fatal (exit 2, `Fatal error.` attempted on stderr, never killed by a signal). Containment is narrowed to atomic operations. Design: `CommandProcessor` is I/O-pure, so output failures can't be mistaken for command errors. |
| F-05 | Accept | Raw echo is explicit and takes precedence. The control-sequence rule applies only to text the system generates. |
| F-06 | Accept | Case 014-unicode-traps: lookalike folding, Unicode digits, `+5`, `1_0`, VT/FF/NBSP, `C0 AF` / `ED A0 80` / `F4 90 80 80` / `FF FE`, `\r` at EOF, quoted `"exit"`. Text Conventions pins ASCII-only regex and `$`. Design forbids `StreamReader` and regex, using explicit char tests instead. |
| F-07 | Accept | Showing Summary requirement (zero-padded year) plus a leap-century scenario. Case 015-dates. |
| F-08 | Accept | The Cli owns ID resolution and not-found messages. The service takes resolved IDs. Case 016-lowercase-not-found. |
| F-09 | Accept | Dedicated threads, barrier and join timeouts asserted, synchronous tests, exactly-2 assertion for overlapping sets. |
| F-10 | Accept | New scenario booking/No Double Booking "Concurrent cancellation and booking". The design table specifies the test exactly. |
| F-11 | Accept | HTML comments replaced by requirements: Text Conventions, Showing Summary, Seat Notation And Order. The skill defines the Purpose source at archive. The checker rejects HTML comments. |
| F-12 | Accept | Exact build-file contents in design. No project templates. Tasks updated. |
| F-13 | Accept | Full `Messages` member table and visibilities in design. |
| F-14 | Accept | Empty remainder means 0. |
| F-15 | Accept | D-017 supersedes D-010 items 8 and 9. |
| F-16 | Accept | `tools/check_openspec.py` and `tools/generate_conformance_cases.py` added (D-018). Tasks check both. |
| F-17 | Accept | Text Conventions: output numbers have no leading zeros. Seat Notation And Order defines the case-insensitive row position. |
| F-18 | Accept | Notes added to movies and booking. |
| F-19 | Accept | The runner requires empty stderr. The lack of a timeout is documented. |
| F-20 | Accept | SIGINT is declared outside the contract. |
| F-21 | Accept | §1 concurrency scope paragraph, remake example in A-06, and task 4.4 names the limitation. |
| F-22 | Accept | Tasks 1.0 (save the implementation prompt) and 4.3 (label the deliverables). |
| F-23 | Accept, option 1 | A-24 kept. Rationale corrected: ASCII is a simplicity choice (normalisation, invisible characters, width), not a determinism necessity. |
