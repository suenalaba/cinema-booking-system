# Implementation review: add-cinema-seat-booking, round 1

- Mode: `implementation` (`.claude/skills/adversarial-review/SKILL.md`)
- Reviewer: fresh, independent sub-agent (did not author the code)
- Date: 2026-11-28
- Subject: C# implementation in `src/`, `tests/`, plus `README.md` and `docs/assumptions-and-tradeoffs.md`

## Inputs (shasum -a 256)

```
7df15e1aa7633ffbda6b9656b9729e404b543a37174a0612eb8e1be094c8effa  test.md
ede2dde4c148da0d61f4c857394d9acd420046b369487b9ef74dc2ab7cee6119  CLAUDE.md
6186ed9d41efeca70e58edf2cb6901019d7ab9e8b1a78f078b2c82832ed0a506  .claude/skills/adversarial-review/SKILL.md
9b453f7e84f8d280340e098b85b981b2dd1a60b9b741a4e352321ecae69ae40b  docs/decisions.md
7c9b8da4b692f956dcfb26658fc18017ff69d8285cd74a8a4d73ee2fed3a72f4  docs/open-questions.md
d4b0a898d3ab48f6ae937af2068ebf21be901832c26df1846c0d0b7bb1a715ee  docs/requirements.md
f001277fa9e7620e34eba6036eed7138a8b5074358185b77a608b5baed06c9eb  openspec/changes/add-cinema-seat-booking/specs/booking/spec.md
b419107aec19883a29b489f4405f5560bb525fb9ed086fc2621cdb4299c67102  openspec/changes/add-cinema-seat-booking/specs/console-session/spec.md
93524c0135014115c83a4edad640978069eb05e167911dd4f41319b125986319  openspec/changes/add-cinema-seat-booking/specs/hall/spec.md
90a8a9001be8b858cd71661cc47a92ec32e4b3545bc77721cd0bf989087f92f5  openspec/changes/add-cinema-seat-booking/specs/movies/spec.md
9d0359d04e192ea72735bea7fc82cc45fb56b2848b41907988a6d6847a72642e  openspec/changes/add-cinema-seat-booking/specs/seat-map/spec.md
755066a595db1738449f5707de0ac370507eb990c3bf0593da0bcccd3059d389  openspec/changes/add-cinema-seat-booking/specs/showings/spec.md
1b7b9a506f7b06150154cf524ffb9521d01297a8846f13eb5b1de1b8316a5353  openspec/changes/add-cinema-seat-booking/design.md
c49ed4632bfe50119a5010c6230bfe1b49d9ea2881d6d8d8d26f06dc0422c3fa  openspec/changes/add-cinema-seat-booking/tasks.md
30c73af3a3eb408fd4c84a3573822dd407f97354cf2200e118d3adae809f6c43  conformance/run.sh
cd96600159b402ad648930a93dbb4248aecbc072f52d50bc6ecce5a07e541702  conformance/cases (all files concatenated in sorted path order)
a1a57ab8844d57d354b009fb3af06db1ce9ffd2c0485b03c74e38d42847ff145  README.md
5eac4952c245e8050486cb62265809c09f95b1146d9ad0da49d148b8b86bff12  docs/assumptions-and-tradeoffs.md
b48d6da8fa62c0da7cc8a2da4ea036ac55836660a448ba533135abb5b8451b73  global.json
9f3fa0a33fdbba0b1bd94eceb473733b4c4e3658eaf83215fd1ce78a7c3824d7  Directory.Build.props
1e8b80a111a16e1c1f62dcd2c83547841d160eef0c311dd5352f5e844c5fa5e7  CinemaBooking.sln
f9c3b86b958c3a5ea6710ca4787a165f2ca1e6d32c1b85174aa36584eee95a23  .editorconfig
bdb556754642d9ef2f1c4ffeacc435bf2b330ea2a030b6aa1cf9432dd7e2c017  .gitignore
d07878de7960527ee74dadb84b578998b998ad0d3dc05e5b7762d84851c4a53e  src/CinemaBooking.Cli/CinemaBooking.Cli.csproj
6ef848d5c297bab63ccbcad53c782af0bd87ec2c4c488e3c35edaf2d5143c961  src/CinemaBooking.Core/CinemaBooking.Core.csproj
f00b4988e22a0c8e464f342bb48f6d151de39d8e4ca6ba69b0e67d9f6f7d90b9  src/CinemaBooking.Cli/packages.lock.json
a29c6aa8cfb81874ff8bb78dc369d7416f28c9b8cc47e99592bfc019b20c41eb  src/CinemaBooking.Core/packages.lock.json
bfdcaed37512f1662db387bb96d7ced825bd5d03ec45f3c262624817d6ccb03b  src/CinemaBooking.Cli/App.cs
667c6c708e05dcb4885d8d2fce9e7a139034f08da2ef1933043ff45e6427cf11  src/CinemaBooking.Cli/ArgumentParsers.cs
c212bc0f327406ccbc34d5472b9ccfa0bec2e48aac5db33006351179160cc2b5  src/CinemaBooking.Cli/CommandProcessor.cs
d92f438e8e903cff472c99bffdc27fd6d67a6c1290b099dd846809d2bebb1ef3  src/CinemaBooking.Cli/CommandResult.cs
32f26978ad2b2a195c746dee1fa621fbb9f725f5234e9430a0a7c19feab4e1a0  src/CinemaBooking.Cli/InputReader.cs
9c474244d59e93863c929fc52b115a7fb7fe311ef782e1f50dfcbde2ad661f9d  src/CinemaBooking.Cli/Program.cs
921b70c90b1dfebe15fa865c9a370551993f5b2b51d597c63921944ab8ebefea  src/CinemaBooking.Cli/SeatMapRenderer.cs
651059b192128634751ffa539e44de9ca2bd9ad818cc6536c9705c2830952538  src/CinemaBooking.Cli/TokenizeException.cs
a19ca957fc4603f1ab828e8b333adfe02d93e9472287c812d05556ded053c712  src/CinemaBooking.Cli/Tokenizer.cs
e33eca677077d4731849efe1548d400384644db1a2edb07b2f9162689a3ec454  src/CinemaBooking.Core/CinemaException.cs
4dfce326109c509143435425063f82bbc06c2c2b1a43ca2325a0706e71df7f08  src/CinemaBooking.Core/CinemaService.cs
e40cee3142555d8ffc7b993dc05f1e405188cde2b8148c9de8bfed246b21da4c  src/CinemaBooking.Core/Formatting.cs
226675e33d2e782b123cc36663b67b3c21aa90949bac1151f2ab431a754ce818  src/CinemaBooking.Core/Messages.cs
6d757a79b366fe8d064339a7976ef3c37a284f3d9691534ef53d59fd95c3a53f  src/CinemaBooking.Core/Domain/Booking.cs
8fb22008773f5c68eaa15299d50d1ceaed1a66bebfc4f7964d9368693b66c00b  src/CinemaBooking.Core/Domain/BookingStatus.cs
aa7f1dd44f5548bd76021b66543ebe4d933cdd4b308b9dbd4bcc91dd35543bce  src/CinemaBooking.Core/Domain/Hall.cs
2d7f6a6913d1910645725b1921540c48add48d72791645cb67b09b3b60fb57be  src/CinemaBooking.Core/Domain/Movie.cs
b808c5de3564742adb0fa10c001bca6321649e6780045d66a82fe3590031ef6c  src/CinemaBooking.Core/Domain/SeatId.cs
7d40521caf549aa0639ecb7052f615f70e1639cefa8a6d7797e65227e968b78f  src/CinemaBooking.Core/Domain/Showing.cs
7c72002d32308d1feb7a272dcb121afaeaaf6dc35dd223d0d8f9c55b9c4382b3  tests/CinemaBooking.Tests/CinemaBooking.Tests.csproj
c3f44ea1b6d9527e569a94ea2e61ce2d5c0c00bcc1c77bdc678cd7dc920013bc  tests/CinemaBooking.Tests/packages.lock.json
15e4ccb8206d007f8746a6bbaba4f33e461a4722df0dc84ee1a3815c88364c76  tests/CinemaBooking.Tests/ArgumentParsersTests.cs
e5a8732c690f9d967e72db223e0a62c790ab76629e9add5b5fb8b97e9164b5d5  tests/CinemaBooking.Tests/BookingCommandTests.cs
1875a13a89907c3ca277a22157ab8bb0c875cde6eaa1271c4a2da0b56e5efd8a  tests/CinemaBooking.Tests/CinemaServiceConcurrencyTests.cs
d7db9dd48e778dc38cc1925e065894a4b833db6348ea3e587a19aeb657fede57  tests/CinemaBooking.Tests/CinemaServiceTests.cs
dcff1a2e85c8cc26f00c02106c210133509006fa05a7aeec61e9b58042c0bb67  tests/CinemaBooking.Tests/ConformanceTests.cs
4f9887d083847c6538d41399703c940fa3668f422de40b833331ef2b13e672d5  tests/CinemaBooking.Tests/HallCommandTests.cs
5a305f66286f61e8c7cdbe015d22c24258c25892501e0340c31470fb3b243c6e  tests/CinemaBooking.Tests/InputReaderTests.cs
4ccc393808bd5164c7020118b152ab203eba931508321a6fceefa4ef895b890b  tests/CinemaBooking.Tests/MovieCommandTests.cs
f6c9c22f8b9fbd392a4f3f1b6e4eba754708008cbc7e1306a4ededf1985d81ba  tests/CinemaBooking.Tests/SeatMapRendererTests.cs
f9a52fe271bf3694f874669152c6633bee5bd1705381e69b86f9de961cc7ed48  tests/CinemaBooking.Tests/SessionTests.cs
41fc77f6ca2fc03a1908787c5e12e0d9bc76d6767141c2bf9aebcd007fc4d49f  tests/CinemaBooking.Tests/ShowingCommandTests.cs
beff383e046e2ff290b1bfd1d34dc8ad16e761236ea94861a7b52794b6e65256  tests/CinemaBooking.Tests/TestHarness.cs
3ed1dd0492faa0d406dc4c46a8a8241fadcf0d30d6ad6a34948386a50b6a5d12  tests/CinemaBooking.Tests/TokenizerTests.cs
```

## Findings

| ID | Severity | Location | Finding | Suggested fix or question |
|---|---|---|---|---|
| F-01 | major | `src/CinemaBooking.Cli/Program.cs:17` (root cause `design.md:350`); console-session/Output Format, Runtime Environment, Run Modes | On POSIX, `Console.OpenStandardOutput()` makes .NET initialise the terminal when stdout is a TTY. It writes `ESC[?1h ESC=` (DECCKM plus keypad-transmit) before the banner, in **every** mode: interactive, file mode, and even on invalid arguments. It never writes the matching reset, so the user's terminal stays in application-keypad mode after the program exits (probes P-T2, P-T3, P-T4, P-T5). This breaks the unconditional SHALL "Text generated by the system SHALL contain no colour or other terminal control sequences". It also breaks the THEN of "Invalid arguments" ("standard output is exactly `Error: …\n`") and "File mode from a terminal shows no prompt" when they run on a terminal, which is the brief's primary use. The byte-exact exemption for terminals (Input Decoding, para 2) covers "the terminal's own text conversion", not escape sequences that the runtime emits. A Python implementation writing to `sys.stdout.buffer` emits nothing, so the two diverge. In-process tests can't see this, because they use `MemoryStream`s. | On non-Windows, open the standard streams as raw file descriptors: `new FileStream(new SafeFileHandle((IntPtr)1, ownsHandle: false), FileAccess.Write, 1)` (likewise fd 0 and fd 2), and keep `Console.Open*` only on Windows. Probe P-T6 confirms that raw-fd streams emit no sequence, and that `Console.IsInputRedirected` alone doesn't trigger it. Update `design.md` §Program to match (the spec wins over design.md). Consider adding a pty-based check to the README's manual verification. |
| F-02 | minor | `tests/CinemaBooking.Tests/CinemaServiceConcurrencyTests.cs:70-89` | `ConcurrentCancellationAndBooking` does not detect a missing lock in `Cancel`. With `lock (_gate)` removed from `CinemaService.Cancel`, all three concurrency tests still passed in 3 of 3 runs (probe P-M2). Removing the lock from `Book` is caught (P-M1). One cancel against a 1x1 hall gives an almost empty race window. No test runs readers (`GetTakenSeats`, `CountAvailable`, `GetActiveBookings`) concurrently with writers either. | Make the cancel/book race wider: for example, many bookings over several seats, with several threads cancelling different bookings while others re-book the released seats, plus reader threads that check `taken == union(active seats)` on each snapshot. Then confirm that the remove-lock-from-Cancel mutation is caught. |
| F-03 | minor | `src/CinemaBooking.Cli/Program.cs:9,17`; console-session/Session End And Exit Code | If the program is started in interactive mode with standard input **closed** (`<&-`), it hangs forever after the banner (probe P-n, killed after 120 s). The runtime reuses fd 0 for an internal handle and blocks reading it. A Python implementation gets `EBADF`, which leads to `Fatal error.` and exit 2. The spec doesn't pin a closed stdin explicitly ("failure to read the command source after it was opened" arguably covers it), so this is an unpinned cross-language divergence. File mode with stdin closed works correctly (P-m). | Either pin it in the spec (for example, "an invalid or closed standard input is a fatal failure") and check fd 0 before reading, or explicitly declare it platform-defined next to the closed-stdout clause. |
| F-04 | minor | `src/CinemaBooking.Cli/InputReader.cs:76`; `tests/CinemaBooking.Tests/InputReaderTests.cs:25,59,67,81` | The BOM check compares against an **invisible literal** U+FEFF character (`'﻿'`), and the tests embed literal U+FEFF and U+FFFD. Reviewers can't see the BOM. An editor or formatter that strips stray BOMs would silently turn the check into a compile error or a wrong character. | Use `'﻿'` and `"�"` escapes. |
| F-05 | minor | `tests/CinemaBooking.Tests/ArgumentParsersTests.cs:28`; `SessionTests.cs:221-228` | Some tests are weaker than their THEN. `LowercaseIdentifierAccepted` ("the seat map of S1 is printed") asserts only the map's first line. `ErrorsGoToStandardOutput` ("nothing is written to standard error") never observes stderr: it relies on `App.Run` having no stderr parameter. | Assert the full seat map. For stderr, run through `Program.Guard` with a captured stderr stream and assert that it is empty. |
| F-06 | minor | `src/CinemaBooking.Cli/CommandProcessor.cs:157-166,179` | `showings` and `seats` build one output from several separately locked service calls (`GetShowings`, then `CountAvailable` per showing; `GetHall` and `GetTakenSeats`), so the output is not a single atomic snapshot. This is harmless today: the console is sequential, showings are never deleted, and the hall is frozen once a showing exists. It is still a check-then-act pattern outside the single lock, against design.md's "readers never see a half-applied booking" intent if the service were ever shared. | Optional: add a service method that returns the listing data (or the hall and taken seats) in one lock, or document why separate calls are safe. |

## 1. Traceability (requirement → code → test)

Every `#### Scenario:` (99 in total) has a test with the exact derived method name in the class that design.md
prescribes. I checked this with a script over `specs/*/spec.md` and the test sources.

| Capability / Requirement | Implementing code | Tests |
|---|---|---|
| console-session/Text Conventions | `Tokenizer.IsWhitespace`, `Formatting.AsciiEqualsIgnoreCase`, `ArgumentParsers.*` | `SessionTests.NonASCIILookalikeIsNotFolded`, `VerticalTabIsNotWhitespace` |
| Runtime Environment | whole solution (no packages in Core/Cli) | `RunsOffline`, `StateIsNotPersisted` |
| Run Modes | `App.Run`, `Program.OpenForReading` | `BannerIsPrintedFirst`, `FileMode*`, `MissingFile`, `InvalidArguments`, `OptionIsCaseSensitive`; conformance 018-029 |
| Input Decoding And Line Splitting | `InputReader` | `InputReaderTests` (3 scenarios + 7 extra) |
| Interactive Prompt | `App.RunSession`, `Program.Main` | `RedirectedInputHasNoPrompt`, `TerminalInputShowsPrompt` (in-process; see F-01 for the real-TTY gap) |
| Incremental Processing | `InputReader.ReadLine`, flush before each read in `App` | `ResponseAppearsBeforeTheNextLineIsTyped`; probe P-fifo |
| Blank And Comment Lines | `CommandProcessor.Execute` | `IgnoredLines` |
| Tokenisation | `Tokenizer` | `TokenizerTests` |
| Command Dispatch, Echoed Tokens | `CommandProcessor.Dispatch`, `Messages` | `SessionTests` (5 + 1 scenarios) |
| Entity Identifier Syntax, Whole Number Arguments | `ArgumentParsers.TryParseEntityId`, `TryParseWholeNumber` | `ArgumentParsersTests` |
| Output Format | `App` writer (UTF-8 without BOM, `\n`) | `ErrorsGoToStandardOutput` (weak, F-05); F-01 |
| Help | `CommandProcessor.Help` | `HelpOutput` |
| Session End And Exit Code | `App`, `Program.Guard` | `InputReadFailureIsFatal(+InFileMode)`, `ErrorsSetExitCode1`, `EndOfInputWithoutExit`, `LinesAfterExitAreNotRead` |
| Unexpected Error Containment | `CommandProcessor.Execute` catch-all | `InternalFaultIsContained` |
| hall/* | `CommandProcessor.Hall`, `CinemaService.ConfigureHall` | `HallCommandTests` |
| movies/* | `CommandProcessor.AddMovie/Movies`, `CinemaService.AddMovie` | `MovieCommandTests` |
| showings/* | `CommandProcessor.AddShowing/Showings`, `ArgumentParsers.TryParseDateTime/EndsInRange`, `CinemaService.AddShowing` | `ShowingCommandTests` |
| seat-map/* | `SeatMapRenderer` | `SeatMapRendererTests` |
| booking/* | `CommandProcessor.Book/Cancel/ShowBooking/Bookings`, `CinemaService.Book/Cancel` | `BookingCommandTests`, `CinemaServiceConcurrencyTests` |

**Spec fidelity, checked SHALL by SHALL:**
- validation orders (hall: rows, seats, lock; add-movie: title, minutes, duplicate; add-showing: movie, date-time, hall, overlap; book: showing, name, format, range, duplicate, availability);
- exact message texts (`Messages.cs` against the spec text);
- plural rules;
- the SCREEN padding `max(0, floor((W-6)/2))`: C# truncation equals floor wherever the result is positive;
- half-open overlap, ties by Id;
- the max end 9999-12-31 23:59 inclusive;
- the 26x30 hall;
- no overflow (digit-length comparisons; IDs over 9 digits are not found);
- ASCII-only folding;
- whitespace = SP/TAB only;
- BOM only at the start;
- maximal-subpart U+FFFD (matches Python `errors='replace'`, probe P-b2);
- one CR removed;
- flush before each read;
- prompt only in interactive mode with a TTY;
- file mode never reads stdin;
- `Fatal error.\n` on stderr with exit 2;
- exit codes 0/1/2.

All were correct apart from F-01.

## 2. Behaviour not in the spec (scope creep)

None found. `CinemaService` doesn't itself validate hall ranges or seat membership. design.md puts that validation in the Cli, so it is not observable.

## 3. Correctness bugs, including no-double-booking under concurrency

- Every public `CinemaService` method runs its whole body under the single `_gate` lock. `Book` checks availability and reserves inside one critical section. `Cancel` re-checks the status inside the lock.
- Returned objects are immutable records. `Booking.Seats` is a collection-expression read-only list, and `GetTakenSeats` returns a copy. No mutable state leaks out of the lock.
- The Cli's pre-checks outside the lock (showing exists, hall dimensions, movie duration) depend only on data that can't change once it exists, so they are safe. See F-06 for the multi-call read pattern.
- Mutation testing: removing the lock from `Book` fails all 3 concurrency tests (P-M1). Removing it from `Cancel` is not detected (F-02).
- The concurrency tests do race: dedicated threads, a `Barrier`, outcomes recorded in workers, asserts after join, and checks on the barrier and join timeouts.

## 4. Error handling, input validation, style, architecture

- Architecture, layering, visibility and file layout match design.md. There is one top-level type per file. The nested private test types (`Outcome`, `ThrowingStream`, `ScriptedStream`, `OneByteStream`) are not top-level, so they are acceptable.
- Forbidden-API search: no `DateTime.Now/UtcNow/Today`, `TimeZoneInfo`, `ToLocalTime/ToUniversalTime`, culture-sensitive `ToUpper/ToLower`, `char.IsWhiteSpace`, `StreamReader`, `Console.ReadLine`, `#pragma` or `NoWarn` in `src/`.
  - `char.ToLowerInvariant(prefix)` in `ArgumentParsers.cs:57` is prescribed by design.md and only applies to ASCII `M/S/B`.
  - The one argument-less `.Trim()` is in `ConformanceTests.cs:38`, on the expected exit-code file (test code; the design says "trimmed"). Acceptable.
- Self-reported deviations:
  - `TestHarness.Banner` const: **acceptable** (a test helper that avoids repeating the literal).
  - Nested private test helper types: **acceptable** (not top-level).
  - `ConformanceTests.CasesDirectory()` as `internal static`: **acceptable** (shared by `SessionTests`, behaviour as designed).
  - Empty-path pass-through in the test `openFile` resolvers: **acceptable**. Without it, `Path.Combine(dir, "")` would open the directory. That gives the same error text, but the pass-through faithfully mirrors `run.sh` and the "empty string is a literal path" rule.
  - Extra tests (`InputReaderTests` extras, `InputReadFailureIsFatalInFileMode`, `ArgumentParsersTests` unit checks): **acceptable**. They add coverage and no behaviour.
  - Reworded README deliverables table: **acceptable**. It differs from requirements §6 only in "this file" → `docs/requirements.md`, and "(implementation phase)" → "(this file)" or removed. The content is otherwise identical.
  - Empty catch in `Program.Guard`: **acceptable**. design.md requires "tries (and ignores failures of)", and the catch carries a comment.

## 5. Build, run instructions, tests

- Build files, versions and lockfiles: `global.json`, `Directory.Build.props`, the three csproj files, `.editorconfig` and `.gitignore` are byte-for-byte the design.md content. The Core/Cli lockfiles have no packages. The Tests lockfile pins `Microsoft.NET.Test.Sdk 17.12.0`, `xunit 2.9.3` and `xunit.runner.visualstudio 2.8.2`. The sln lists Core, Cli, Tests in order.
- Command output:

```
$ dotnet build -c Release
Build succeeded.
    0 Warning(s)
    0 Error(s)
$ dotnet test -c Release --no-build
Passed!  - Failed:     0, Passed:   215, Skipped:     0, Total:   215, Duration: 1 s - CinemaBooking.Tests.dll (net10.0)
$ sh conformance/run.sh dotnet "$PWD/src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll"
...
PASS 029-file-mode-unicode-traps
Passed: 29, Failed: 0
$ dotnet format --verify-no-changes        (on a scratch copy)
exit 0
$ python3 tools/check_openspec.py
40 requirements checked: OK
$ python3 tools/generate_conformance_cases.py <tmp> && diff -r <tmp> conformance/cases
(no difference)
```

- I checked the README run commands from a clean scratch copy: `dotnet run` piped, the `cat setup.txt - |` workaround, and `-- --file setup.txt`. All produce the expected output.
- Tests are deterministic and offline: no clock, no network, temp directories via `Directory.CreateTempSubdirectory`, no change of current directory. The concurrency tests are probabilistic by nature, and they are bounded by timeouts.

## 6. Offline / no-infrastructure compliance

None found. Core and Cli have no package references. The only external resources are the std streams and the named file. Exception: the terminal initialisation side effect in F-01.

## Cross-language reproducibility (requested check 5)

- F-01: the .NET runtime writes terminal escape sequences, which a Python implementation wouldn't.
- F-03: a closed stdin hangs here, while Python raises a fatal error.
- Otherwise none found. Decoding matches Python's `errors='replace'` (P-b2). Date maths uses the proleptic Gregorian `DateTime`. Integer formatting is invariant (`InvariantGlobalization`). The host TZ and locale have no effect (P-s, `TZ=America/New_York LANG=tr_TR.UTF-8`).

## Docs (requested check 6)

- README covers:
  - the deliverables;
  - prerequisites;
  - build and test;
  - both run modes;
  - SGT (bold, at the top);
  - exit codes;
  - both workarounds;
  - the concurrency filter command;
  - the conformance run;
  - the optional networking-off step (`unshare -rn` / `docker --network none`).

  All of it is accurate against the code. None found.
- The assumptions note is 361 words (about half a page). It covers A-02, A-11, A-17/A-25 (with the workarounds), A-26, A-21, A-22 and A-24, as tasks 4.4 requires, and is accurate. None found.

## Brief (requested check 7)

None found. The program is console-only, has no infrastructure, works offline, and keeps state in memory. The solution includes the multi-threaded no-double-booking proof. Nothing contradicts `test.md`.

## Assumptions disagreed with

None.

## Probes run (actual output)

All probes ran against `dotnet src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll`, from the scratchpad.

**P1: limits, orders and messages** (stdin redirected; abridged — the omitted lines are the 26x30 seat map body and `help`, which were exactly as specified)
```
hall 26 30                         -> Hall configured: 26 rows x 30 seats (780 seats).
add-movie "  A  " 600              -> Movie M1 added: A (600 min).
add-movie a 1                      -> Error: A movie titled 'A' already exists (M1).
add-movie Max 600                  -> Movie M2 added: Max (600 min).
add-showing M2 9999-12-31 13:59    -> Showing S1 added: Max, 9999-12-31 13:59 to 9999-12-31 23:59 SGT.
add-showing M2 9999-12-31 14:00    -> Error: Invalid date/time '9999-12-31 14:00'. Use yyyy-MM-dd HH:mm (SGT).
add-showing m1 0001-01-01 00:00    -> Showing S2 added: A, 0001-01-01 00:00 to 0001-01-01 10:00 SGT.
add-showing M1 0001-01-01 09:59    -> Error: Showing overlaps with S2: A, 0001-01-01 00:00 to 0001-01-01 10:00 SGT.
add-showing M1 0001-01-01 10:00    -> Showing S3 added: A, 0001-01-01 10:00 to 0001-01-01 20:00 SGT.
book S1 "  Z  " z30 Z1 a01         -> Error: Invalid seat 'a01'. Use a row letter followed by a seat number, e.g. A1.
book S1 "  Z  " z30 Z1 a10         -> Booking B1 confirmed: Z, S1, seats A10, Z1, Z30.
book S1 x z31                      -> Error: Seat 'Z31' does not exist in this hall (rows A-Z, seats 1-30).
seats S1                           -> SCREEN preceded by 42 spaces (W=91); Available: 777 of 780
showings                           -> S2, S3, S1 (start order) ... 777 of 780 available
cancel B1 / cancel B1              -> Booking B1 cancelled. Seats released: A10, Z1, Z30. / Error: Booking B1 is already cancelled.
hall 1 1 / hall 0 1 / hall 1 31 / hall 1 1 1
  -> Error: The hall cannot be changed after showings have been added. / Error: Rows must be ... / Error: Seats per row must be ... / Error: Usage: hall <rows> <seatsPerRow>
book s9 "" ZZ                      -> Error: Showing 's9' not found.
booking B0 / b01 / B1000000000     -> Error: Booking 'B0' not found. / 'b01' / 'B1000000000'
exit                               -> Goodbye.   exit=1
```

**P-T2: stdin and stdout on a pty (`script`), stderr to a file; typed `movies`, then Ctrl-D** (od -c of the terminal capture)
```
033 [ ? 1 h 033 = C i n e m a   S e a t ... c o m m a n d s . \r \n >   m o v i e s \r \n N o   m o v i e s . \r \n >
stderr: (empty)
```

**P-T1: stdin on a pty, stdout redirected to a file**: the stdout file is exactly `banner\n> No movies.\n> ` (correct). `033[?1h033=` still went to the terminal.

**P-T3: `exit` on a pty, then the shell prints `AFTER`**: `... > exit\r\nGoodbye.\r\nAFTER`. No reset sequence (`ESC[?1l ESC>`) is ever written.

**P-T4: `--file script.txt` on a pty**: the capture starts `033 [ ? 1 h 033 = C i n e m a ...`, ends `N o   m o v i e s . \r \n`, exit=0.

**P-T5: invalid argument `bad` on a pty**: `033 [ ? 1 h 033 = E r r o r :   I n v a l i d ...`

**P-T6: isolation probe (a separate scratch console app on a pty)**:
```
Console.IsInputRedirected + raw fd 1 stream  -> "T\r\nE\r\n x\r\n F\r\n"        (no escape sequence)
raw fd 0 + raw fd 1 streams                  -> "E\r\n x\r\n F\r\n"             (no escape sequence)
Console.OpenStandardOutput()                 -> "033[?1h033=E\r\n x\r\n F\r\n"  (sequence emitted)
```

**P-fifo: incremental processing through a FIFO held open for 4 s**: after 2.5 s, stdout already held `banner\nNo movies.\n`. Final output: `... No movies.\nGoodbye.\n`.

**P-a to P-j: decoding**
```
movies\n EF BB BF movies\n   -> No movies. / Error: Unknown command '﻿movies'. ...   (BOM only stripped at start)
ED A0 80 ...                 -> keyword = 3 x U+FFFD
x C0 AF x / x F0 9F 98 x / x F0 9F 98(EOF) -> 'x��x' / 'x�x' / 'x�'  (identical to Python errors='replace')
movies\r (EOF)               -> No movies.
movies\r\r\n                 -> Error: Unknown command 'movies\r'. ...
mov\0ies, \fmovies           -> echoed raw in the unknown-command error
add-movie " Up" 5       -> Error: Title must be 1 to 100 printable ASCII characters.
add-movie "\tUp\t" 5         -> Movie M1 added: Up (5 min).
add-movie Kim 5 (after Kim) -> Error: Title must be 1 to 100 printable ASCII characters.
```

**P-k: stdin is a directory**: stdout = banner, stderr = `Fatal error.\n`, exit=2.

**P-l: `--file` on a mode-000 file**: `Error: Cannot read file 'noperm.txt'.`, exit=2.

**P-m: `--file script.txt <&-`**: banner, `No movies.`, exit=0.

**P-n: interactive with `<&-`**: banner, then hangs (killed after 120 s) → F-03.

**P-o, P-p: arguments**: `--file a b`, `--file`, `--file=script.txt` → invalid-arguments line, exit=2.

**P-q: `< /dev/null`**: banner only, exit=0 (no prompt).

**P-r: golden input, `--file` vs redirected**: byte-identical, exit codes 1 and 1.

**P-s: `TZ=America/New_York LANG=tr_TR.UTF-8`, showing on the US DST-change night**: `Showing S1 added: Up, 2026-03-08 01:30 to 2026-03-08 03:06 SGT.`

**P-t: 100/101-char title and 50/51-char name**: accepted / rejected as specified.

**P-u: IDs, duplicates, Unicode name**:
```
Booking B1 confirmed: A, S1, seats A1.
Booking B2 confirmed: B, S2, seats A1.
Booking B1 cancelled. Seats released: A1.
Error: Seat 'A1' was requested more than once.
Error: Seat 'B3' does not exist in this hall (rows A-B, seats 1-2).
Error: Customer name must be 1 to 50 printable ASCII characters.
Booking B3 confirmed: C, S1, seats A1.
B3 | C | A1
Error: Seat(s) already booked: A1.
(seat map, 2x2: SCREEN with 0 spaces, Available: 3 of 4)
```

**P-M1: lock removed from `CinemaService.Book`, on a scratch copy**: `Failed: 3, Passed: 0` (3 of 3 runs).

**P-M2: lock removed from `CinemaService.Cancel`, on a scratch copy**: `Passed: 3` (3 of 3 runs) → F-02.

## Verdict

**FAIL**: one major finding (F-01). F-02 to F-06 are minor.

## Triage

### Triage entries (authoring agent, 2026-11-29)
| Finding | Response | Action |
|---|---|---|
| F-01 | Accept | `Program.OpenStandard(fd, access)`: raw file-descriptor `FileStream` on non-Windows, console streams on Windows. design.md §Program updated. Pty probe: no ESC bytes in file or interactive mode. |
| F-02 | Accept | New test `ConcurrentCancellationIsExactlyOnce`: 100 threads doing duplicate cancels, bookings and readers. Mutation check: removing the lock from `Cancel` makes it fail in 3 of 3 runs. The design.md concurrency table is updated. |
| F-03 | Accept (spec) | Cannot be fixed in .NET: the runtime reuses descriptor 0 before `Main` runs. console-session/Session End And Exit Code now says a standard stream closed at startup is platform-defined, like a closed stdout. This changes an approved spec, so it goes to the owner for approval (D-016). |
| F-04 | Accept | `﻿` and `�` escapes in InputReader.cs and InputReaderTests.cs |
| F-05 | Accept | `LowercaseIdentifierAccepted` asserts the full map. `ErrorsGoToStandardOutput` runs through `Program.Guard` and asserts stderr is empty. |
| F-06 | Accept (comment) | A comment in CommandProcessor explains why non-atomic listings are safe (A-22, hall lock). The API is unchanged. |
