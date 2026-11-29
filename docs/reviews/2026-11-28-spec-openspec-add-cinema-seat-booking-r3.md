# Adversarial review: mode `spec`, subject `openspec-add-cinema-seat-booking`, round 3

- **Date:** 2026-11-28
- **Reviewer:** fresh sub-agent (did not author the material, did not write r1 or r2)
- **Skill:** `.claude/skills/adversarial-review/SKILL.md`, mode `spec`, severity per D-010
- **Round:** 3 of 3 (final). Disputes left after this round go to an arbiter (D-010 item 3, CLAUDE.md Rule 4).
- **Owner standard applied (D-011):** for the same specs, an implementation in another language (e.g. Python) behaves
  exactly the same: byte-identical stdout and identical exit codes, verified by `conformance/`.

## Inputs

| File | shasum -a 256 |
|---|---|
| `test.md` | `7df15e1aa7633ffbda6b9656b9729e404b543a37174a0612eb8e1be094c8effa` |
| `CLAUDE.md` | `2a23d3e256c1c42191fe3056f3238e0e1c7e52fb2f254a886461ba7d0e091cc4` |
| `docs/prompts/00-owner-instructions.md` | `0b43ac6daa257c79fdd84b0f1449bab33843eaae72de248dcc213d0e7922465c` |
| `docs/decisions.md` | `b6abac784549e7b7c30cb5e944319e9c8d72acce1843dde7c699b51d9c69467f` |
| `docs/open-questions.md` | `9674a29f2e21fb6366565eedc627cd211fd9e7ca8afed10ae151a6059cbca6a2` |
| `docs/requirements.md` (v0.3) | `8c4a4a273a7d6ebdbe827304b03997832ad9e3000da5a6cd9be198d804f6d9ed` |
| `.claude/skills/adversarial-review/SKILL.md` | `d42f1d43217fe193078662d3944b5faf249d021f205bd9a0fded840a26b79254` |
| `.claude/skills/openspec-workflow/SKILL.md` | `be16be6c3e085e5b7017cfcdc93896206b84e4cef2427aced41cfe34dbaf77ef` |
| `openspec/project.md` | `3a7ab453dbc6ed944983787e41d1f2f042745ebb6057bf6a8750e4701c171a17` |
| `openspec/changes/add-cinema-seat-booking/proposal.md` | `2f6b65e54ed4b319f982d3f2f615db38c6575ba996f76ea82d712f59976c0aec` |
| `openspec/changes/add-cinema-seat-booking/design.md` | `3d6c9c8af8f73c257833697f7ad8808db21b56217b336fb6f7c22c19bdb7313e` |
| `openspec/changes/add-cinema-seat-booking/tasks.md` | `a3cb77abd5e82f425a5d793902964e856b7971aeb4c7080fe8badf252a6a023c` |
| `.../specs/booking/spec.md` | `fb3c2c119eb08837a19ba5b3924d0a778b1fed21a2ccd7dd33de688549594ce8` |
| `.../specs/console-session/spec.md` | `f3014e1fe60e285a2293d324634f2c8138444998ff83b99616b01b45fa1d107b` |
| `.../specs/hall/spec.md` | `93524c0135014115c83a4edad640978069eb05e167911dd4f41319b125986319` |
| `.../specs/movies/spec.md` | `90a8a9001be8b858cd71661cc47a92ec32e4b3545bc77721cd0bf989087f92f5` |
| `.../specs/seat-map/spec.md` | `fccb96bd6d427a141ec8dbed4b0fa4e057aa2658cd4fc6ba7cb273ed6c32c86c` |
| `.../specs/showings/spec.md` | `dbbcb86b4695652ee89f8acc31b2130ff0358a83f449fe1e4393b1c2db303615` |
| `conformance/run.sh` | `8689c30082b264129b1c3c37bcbf7728e34b38c0c5a1ea3021fe1df54ea77afa` |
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
| `conformance/cases/014-unicode-traps/input.txt` | `d8ae703e0b6b24eba8500bfbbbce1ddc091da5de73497434eff2debfaf3f96c0` |
| `conformance/cases/014-unicode-traps/expected-stdout.txt` | `d6ade4e14567a4c0a2c2bce527e3be48426e6c7915cee8d3a44645e319e528aa` |
| `conformance/cases/015-dates/input.txt` | `29bb3ef5038b953a14bf505a2440178e97480209d53148205d9b9d7e608a9633` |
| `conformance/cases/015-dates/expected-stdout.txt` | `8527e076a455b24d2dd988de48ce3bcef93bf920aba19a2f6597e907cbf9b5ba` |
| `conformance/cases/016-lowercase-not-found/input.txt` | `39872573140516beb854746f65702b27ce6668fd44409fd74383e7d8d91c4773` |
| `conformance/cases/016-lowercase-not-found/expected-stdout.txt` | `24d0bfd3e7c7b3ff60619a885621a7212af1b377f5a230ca70c25678894e448f` |
| `expected-exit-code.txt` = `1` (001–007, 009, 014, 015, 016) | `4355a46b19d348dc2f57c046f8ef63d4538ebb936000f3c9ee954a27460dd865` |
| `expected-exit-code.txt` = `0` (008, 011, 012, 013) | `9a271f2a916b0b6ee6cecb2426f0b3206ef074578be55d9bc94f6f3fe3ab86aa` |
| `expected-exit-code.txt` = `2` (010) | `53c234e5e8472b6ac51c1ae1cab3fe06fad053beb8ebfd8977b010655bfdd3c3` |
| `tools/check_openspec.py` | `3f2d5bada06918930a921be707c43a6161ae48751cb177417022310bcf05bfc4` |
| `tools/generate_conformance_cases.py` | `d8dfa76edb81745b626e0e07e46da10b0b5193148698b525b9ed69b20c76a06b` |
| `docs/reviews/2026-11-28-spec-openspec-add-cinema-seat-booking-r2.md` (incl. Triage) | `70136cf96ea876a9d99d2ae5291af4148e5ee4e12c8fc4c40af125851f9e1278` |

### Tool runs

```
$ python3 tools/check_openspec.py
38 requirements checked: OK                      (exit 0)

$ python3 tools/generate_conformance_cases.py <scratchpad>/regen
ok                                               (exit 0)
$ diff -r <scratchpad>/regen conformance/cases && echo IDENTICAL
IDENTICAL
```

`conformance/cases` was not overwritten.

## Findings table

| ID | Severity | Location | Finding | Suggested fix or question |
|---|---|---|---|---|
| F-01 | major | design.md Program (l.304–308); console-session/Session End And Exit Code (l.266–269) | **The design's broken-pipe mechanism is wrong, so a C# build that follows it violates the fatal-failure rule.** design.md says ".NET ignores SIGPIPE, so a closed stdout surfaces as an `IOException`, giving exit code 2." The first half is true. The second half is not true for the stream the design actually uses, `Console.OpenStandardOutput()`. .NET's console stream deliberately swallows broken-pipe errors. On Unix, `ConsolePal.Unix` `Write` returns silently on `EPIPE` ("pretend we were successful"). On Windows, the console stream treats `ERROR_BROKEN_PIPE`/`ERROR_NO_DATA` as success. So `app < script.txt \| head -n 1` makes the C# build carry on and exit 0 or 1 with empty stderr. A spec-faithful Python build (`BrokenPipeError` caught) exits 2 and writes `Fatal error.` to stderr. Exit codes diverge. Separately, the fatal-failure rule has **no scenario**, so under design.md's "every scenario has a test" rule no implementation tests it, and the conformance runner cannot reach it. | Pick one. (a) Keep the spec: design.md opens stdout as a plain `FileStream` over the OS handle, not as the console stream (Unix: `new FileStream(new SafeFileHandle(1, ownsHandle: false), FileAccess.Write, 1)`; Windows: the `GetStdHandle(STD_OUTPUT_HANDLE)` handle), so `EPIPE`/`ERROR_NO_DATA` raise `IOException`. Delete the incorrect sentence. (b) Or relax the spec: on a closed standard-output pipe the exit code is platform-defined. Either way, add a scenario to Session End And Exit Code, e.g. "WHEN standard output is a pipe whose reader has exited and a line produces output THEN the process exits with code 2, is not terminated by a signal, and attempts `Fatal error.\n` on standard error". Add a C# test: an `App.Run` stdout stream whose `Write`/`Flush` throws `IOException` must propagate, plus a test of the Program-level mapping to exit 2 (e.g. extract `Program.Run(args, stdin, stdout, stderr, interactive)`). |
| F-02 | major | tasks.md 3.4; design.md layout (l.27–31), Formatting (l.163–168) | **r2 triage residue: tasks.md still tasks a type that the design removed, and never tasks one the design added.** Task 3.4 says "`OutputFormatter`, `SeatMapRenderer` + `SeatMapRendererTests`". design.md's "exact" layout has no `OutputFormatter`. Its replacement is `Formatting.cs` in **Core**, which no task (2.x or 3.x) creates. An agent working "in order" (tasks.md l.3) creates `src/CinemaBooking.Cli/OutputFormatter.cs`, and an agent following the layout does not, so the code layouts diverge. r2 F-13 named `OutputFormatter` and its triage reported design changes, but the tasks were not updated. | Task 2.2 → "`Messages`, `Formatting` and `CinemaException`". Task 3.4 → "`SeatMapRenderer` + `SeatMapRendererTests`". |
| F-03 | major | conformance/cases (014); r2 F-06(b)(c)(d)(e) and its triage | **The conformance suite still misses several pinned cross-language traps that r2 F-06 listed. F-06 was accepted, but only part of it was applied.** Case 014 covers keyword folding, Unicode/`+`/`_` digits **in `hall` only**, VT/FF/NBSP **in keywords only**, three ill-formed sequences, `FF FE`, `\r` at EOF and a quoted `"exit"`. Still untested, though each is pinned by the spec and is a typical divergence: (1) **title/name trimming with non-spec whitespace.** Python `str.strip()` turns `"Up\x0b"`/`"Up "` into `Up` (valid); the spec says invalid. A tokenizer test does not catch this, because the title is quoted. (2) **Tab as token separator** (`hall\t2\t3`). A `split(' ')` tokenizer passes every current case. (3) **Unicode/`+` digits in IDs, seat numbers and minutes.** `seats S١`, `book S1 Bob A١`, `add-movie X +5`, `add-movie X ٥`: Python `str.isdigit()`/`int()` accept them, and only the `hall` path is tested. (4) A truncated sequence at end of input with no terminator (decoder flush). (5) `\r\r\n`. Because all of this is pinned in the spec, a Python build can pass 16/16 cases and still diverge on stdout. | Add a case (e.g. `017-trim-and-digit-traps`), generated, with expected results derived from the spec: `hall 2 3` then `add-movie "Up\x0b" 96` → title error; `add-movie "Up " 96` → title error; `add-movie "\tUp\t" 96` → `Movie M1 added: Up (96 min).`; `add-movie X +5` and `add-movie X ٥` → duration error; `hall\t2\t3` → configured (before any showing); `add-showing M1 2026-12-01 10:00`; `seats S١` → `Error: Showing 'S١' not found.`; `book S1 Bob A١` → invalid-seat error; `book S1 "Bob\x0b" A1` → name error; `movies\r\r\n` → `Error: Unknown command 'movies\r'. …`; final unterminated line `x` + `E2 82` → `Error: Unknown command 'x�'. …`. |
| F-04 | minor | console-session/Output Format (l.224, l.231–233) vs Session End And Exit Code (l.267) | Output Format: "The system SHALL write **all** output, including error messages, to standard output", and its scenario says "nothing is written to standard error". The fatal-failure rule writes `Fatal error.` to standard error. The specific rule obviously wins, but the text contradicts itself. | Output Format: "…to standard output. The only exception is the fatal-failure notice (Session End And Exit Code)." |
| F-05 | minor | design.md Tests (l.315–330), Exact build files (l.116–124), layout (l.18–36) | **Places where the C# code could still be regenerated differently.** (a) console-session scenarios may live in any of four classes (`SessionTests`, `TokenizerTests`, `InputReaderTests`, `ArgumentParsersTests`), with no mapping, e.g. `CRLFLineEndingsAndBOM`. (b) Whether `SameSeatInDifferentShowings` (a console scenario under No Double Booking) goes in `BookingCommandTests` or `CinemaServiceConcurrencyTests` is ambiguous. (c) `CinemaServiceTests` is "direct unit tests of each method's success and failure paths", with no list. (d) `.editorconfig` and `.gitignore` are under "Create these files with exactly this content" but are given as prose, so section order and formatting can differ. (e) The `packages.lock.json` files (task 1.4) are missing from the "exact" layout. No observable effect. | Add a scenario → class table (or a rule such as "console-session scenarios go in `SessionTests` unless they name a tokenizer or decoder rule"). Give `.editorconfig`/`.gitignore` as literal blocks. Add the lock files to the layout. List the `CinemaServiceTests` method names. |
| F-06 | minor | design.md CinemaServiceConcurrencyTests (l.331–340) | "The test asserts every `SignalAndWait(...)` returns `true`." If an agent writes `Assert.True` **inside** the worker `Thread`, a failure becomes an unhandled exception on a dedicated thread and kills the test host instead of failing the test. The same happens if `Book`/`Cancel` throws anything other than `CinemaException` and the worker body doesn't catch everything. The Barrier participant count (threads only, or threads + test thread) is also unstated. Only failure paths are affected. | "Each worker body catches every exception and records it (and the `SignalAndWait` result) in the `ConcurrentBag`. All assertions run on the test thread after the `Join`s. `new Barrier(threadCount)`." |
| F-07 | minor | design.md Exact build files + `TreatWarningsAsErrors` (l.63); test packages | `xunit` 2.9.3 brings `xunit.analyzers`. Several of its rules are **Warning** severity, so they break the build here: xUnit2013 (`Assert.Equal(1, bag.Count)` → use `Assert.Single`), xUnit2000 (literal as the *actual* argument), xUnit2017/xUnit2012 (`Assert.True(x.Contains(...))`/`Any`). xUnit1031 is not triggered by `Thread.Join`/`Barrier`, which is good. Agents will fix these by trial and error in different ways, and some may add `<NoWarn>`. I found no other build breaker: the csproj contents, `InternalsVisibleTo` items, a test project referencing an Exe project, `dotnet new sln --format sln` and the Formatting method named `DateTime` (type-name lookup ignores methods) all work on the .NET 10 SDK. | Add one line to the Tests section: "Use the assertion forms that xunit.analyzers requires (`Assert.Single`, `Assert.Empty`, `Assert.Contains`, expected value first). Never suppress analyzer warnings." |
| F-08 | minor | design.md CommandProcessor step 4 (l.267–268) | Keyword dispatch uses `StringComparison.OrdinalIgnoreCase`, "valid because … every non-ASCII character fails the comparison anyway". That holds only because the .NET runtime's ordinal casing tables special-case U+0131 and U+017F (their Unicode simple uppercase is `I`/`S`), and here those tables come from managed invariant-mode data (`InvariantGlobalization=true`). This is a runtime-version detail. r2 F-06 suggested "pin keyword comparison to an explicit ASCII fold (not OrdinalIgnoreCase …)". The triage didn't adopt or rebut that part. Case 014 (`exıt`, `ſeats`) will catch a regression in `ConformanceTests`, so the observable risk is low. | Use an explicit ASCII fold helper (e.g. `ArgumentParsers.AsciiEqualsIgnoreCase`) for keywords. That also states Text Conventions literally. Titles can keep `OrdinalIgnoreCase`, since they are proven ASCII. |
| F-09 | minor | tasks.md 3.5, 3.6, 4.1, 4.5 | (a) Order: the command tests in 3.5 (`HallCommandTests` … `BookingCommandTests`) can only run through `TestHarness`/`App`, which are created in 3.6 and 4.1. "Do these in order" can't be followed literally. (b) 4.5: "reproduces `conformance/cases` with no diff (`git status` clean)". Under D-009 and `project.md`, nothing is committed unless the owner asks, so `git status` is never clean (everything is untracked). | Move `TestHarness` to 3.0 (or before 3.5), and `App` before the command tests. In 4.5, replace the `git status` check with "regenerate into a temp directory and `diff -r` against `conformance/cases`". |
| F-10 | minor | movies/Movie Creation; docs/requirements.md A-05 | Hidden assumption: the title length limit (1–100) and the duration range (1–600 minutes) are normative but have no `A-NN` rationale. A-05 only says "a title and a duration in minutes". A-12 does give a rationale for the name limit (1–50). | Extend A-05: why 100 characters (fits seat-map and listing lines) and why 600 minutes (longest real features are about 4–5 h, plus headroom), with the alternatives. |
| F-11 | minor | docs/decisions.md D-009 "Shared build settings"; CLAUDE.md "Sources of truth" | design.md's `Directory.Build.props` adds `<InvariantGlobalization>true</InvariantGlobalization>`. D-009 lists the shared settings without it, and no later D-entry records the change (CLAUDE.md Rule 2: no silent edits; a change is a new entry). CLAUDE.md's sources table also omits `tools/` (D-018), now a spec-maintenance source. | Add a D-entry, or a dated update line on D-009, for `InvariantGlobalization` (reason: no ICU dependency, culture-free behaviour). Add `tools/` to the CLAUDE.md table. |

## Check 1 — Hidden assumptions

- F-10 (title and duration limits without rationale).
- Everything else stated as fact traces to `test.md`, a D-entry or an A-entry. None found beyond F-10.

## Check 2 — Ambiguity

- Spec text: none found that changes observable bytes. I re-read the new Text Conventions (whitespace, ASCII-only
  regex with an end-only `$`, ASCII folding, printable ASCII, length, arbitrary precision, output numbers),
  Incremental Processing, the fatal-failure and terminal rules, and every validation order. Each case I constructed
  has one reading.
- Design: F-05, F-06 (reproducibility of the C# code, not of behaviour).

## Check 3 — Gaps

- The fatal-failure path has no scenario, so no test (F-01).
- Conformance coverage gaps (F-03).

## Check 4 — Contradictions

- design.md vs spec on the broken-pipe outcome (F-01).
- Output Format "all output to stdout" vs the stderr fatal notice (F-04).
- tasks.md vs design.md layout (F-02).
- D-009 vs design.md build props (F-11).

## Check 5 — Untestability

- Fatal failure: untestable through `conformance/`, and no scenario exists (F-01).
- Incremental Processing: has a scenario and a concrete design test (`ResponseAppearsBeforeTheNextLineIsTyped`). I checked that `InputReader` returns after the first chunk without a second `Read`, so the test is sound. Acceptable.
- Terminal behaviour: scoped out of the byte contract, with a harness test for the prompt bytes. Acceptable.
- "Lines after exit are not read" / "SHALL NOT read standard input": not observable through stdout, but harmless.

## Check 6 — Reproducibility risk

### Mandatory check 1: expected outputs re-derived from the spec alone

I derived each line from the spec text first, then compared with the case files' bytes (`xxd` for 009, 014 and 015).

| Case | Derivation highlights (spec rule) | Exit | Byte match |
|---|---|---|---|
| 014-unicode-traps | `FF FE` → two U+FFFD (no UTF-16 detection) → unknown `'��movies'`; `exıt` (C4 B1), `ſeats` (C5 BF), `booKings` (E2 84 AA): ASCII-only fold → unknown, echoed raw; `hall ٣ 5` (D9 A3), `+5`, `1_0` → not `^[0-9]+$` → rows error ×3; `movies\x0b` / `\x0cmovies` / `movies `: not whitespace → part of the keyword → unknown, raw echo (0B, 0C, C2 A0); `C0 AF` → 2, `ED A0 80` → 3, `F4 90 80 80` → 4 U+FFFD (maximal subparts); `hall 3 5` ok; final `"exit"\r` with no LF: the CR at end of input is removed, the quoted keyword is `exit` → `Goodbye.` | 1 | Yes |
| 015-dates | `0001-01-01 00:00` + 96 → `0001-01-01 01:36` (4-digit zero-padded year); 1900-02-29 invalid (century); 2000-02-29 valid (400-rule), no overlap in the 1x1 hall; 2100-02-29 invalid; 2024-02-29 23:00 + 96 → `2024-03-01 00:36`; Arabic-Indic year `٢٠٢٦` (D9 A2 D9 A0 D9 A2 D9 A6) fails the ASCII pattern, echoed raw; `2026-1-01` fails the shape; listing by start S1, S2, S3, `1 of 1 available` | 1 | Yes |
| 016-lowercase-not-found | `m9` matches `^[Mm]…` but names nothing → `Movie 'm9' not found` (raw token, lower case); `seats s9`, `bookings s9`, `book s9 Bob A1` → `Showing 's9' not found` (showing checked first); `booking b9`, `cancel b9` → `Booking 'b9' not found` | 1 | Yes |
| 001-golden (spot) | `m2` lowercase; [20:00,21:36) overlaps S1, no ID consumed; S2 back-to-back at 21:28; sorted A1, A2; `a2 B3` → only A2 reported; SCREEN indent floor((16−6)/2)=5; cancel; no active; Cancelled lookup | 1 | Yes |
| 002-session (spot) | help padding (`ljust(46)`, longest usage 43); blank/comment ignored; `HELP extra` → `Usage: help`; `""` → `''`; tokenizer rules 5/4/3; `seats "s 1"` raw echo; `MoViEs` | 1 | Yes |
| 003-hall (spot) | singular nouns; `003 05`; 27/0/x/huge → rows; 0/31/`-1` → seats; usage; `hall 30 4` after lock → rows error (range before lock); `hall 3 5` → locked | 1 | Yes |
| 006-booking (spot, changed since r2) | `S9 "" ZZ` → showing first; `S01` not an ID; `"  "`, `"Ébène"` → name; `A01` first malformed; `Z9 A0` → A0 (format pass before range pass); `a11` → canonical `A11`, `rows A-C, seats 1-10`; huge seat; `b1` duplicate → `B1`; B1–B4 with seat order `B10, C2, C10`; unavailable list `A1, A2, A10`; SCREEN 12 spaces (W=31); `23 of 30` | 1 | Yes |
| 007-cancel-lookup (spot) | already-cancelled uses canonical `B1` without quotes; `X1`, `B0` not found; Active/Cancelled lookups; rebook A1 → B4; SCREEN floor(4/2)=2 | 1 | Yes |
| 009-encoding (bytes) | BOM dropped; CRLF; `Café`; `x FF y` → 1 U+FFFD; `"E2 82"` → 1 U+FFFD; mid-line CR kept and echoed (`61 0D 62`) | 1 | Yes |

**No mismatch.** Generator regeneration is byte-identical.

### Mandatory check 2: remaining cross-language divergence

| Area | Determined? | Verdict |
|---|---|---|
| Text Conventions (whitespace, ASCII regex, `$`, fold, length, precision) | Yes, and consistent with every requirement that uses them | None found in the spec. Coverage gaps: F-03 |
| Incremental Processing | Yes (flush before each read; execute each complete line) | None found |
| Terminal scope, TTY definition (`isatty` / console-mode query, NUL not a terminal) | Yes | None found |
| Fatal failure / closed pipe | Spec yes; **C# design contradicts it** | F-01 |
| Echo of control characters / U+FFFD | Yes (raw echo takes precedence) | None found |
| Trailing whitespace in output | Every echo is followed by `'`, titles and names are trimmed | None found |
| Sort stability | All sort keys unique | None found |
| Date formatting / range / Gregorian rules | Yes; 015 covers year padding and the leap rules | None found |
| Keyword folding in the C# design | Relies on runtime casing tables | F-08 (caught by 014) |
| SIGINT | Explicitly out of contract | None found |

New rules introduce no contradictions except F-04 (wording) and none that are untestable except the fatal path (F-01).

### Mandatory check 3: design.md

- **Regeneration:** the layout, namespaces, type signatures, the full `Messages` table (every spec error text maps to
  one member; I checked all 23), service API, Cli responsibilities and validation ownership are precise. The ID-token
  resolution in the Cli correctly yields the raw-token echo that 016 tests. Residual variance: F-05.
- **Build files:** valid for the .NET 10 SDK with xUnit v2. `dotnet new sln --format sln` exists. `InternalsVisibleTo`
  items are supported. No `dotnet new` templates. Under `TreatWarningsAsErrors`, the default-level CA rules don't
  apply to this code. xunit.analyzers warnings are the realistic breaker (F-07). NuGet audit: with a `net10.0` target,
  .NET 10 package pruning removes the old `System.*` 4.3.0 transitive packages that triggered NU190x on .NET 9, so I
  found no issue there.
- **API vs specs:** consistent. Check order hall→rows→seats→lock, add-showing movie→date-time→end-range→hall→overlap,
  and book showing→name→format→range→duplicate→availability (service) all match.
  `EndsInRange` (`<=` 9999-12-31 23:59 − duration) matches "no later than". The `yyyy` format with InvariantCulture
  gives `0001`.
- **Test list vs scenarios:** I derived all 90 scenario names with the stated naming rule. They produce 90 distinct
  method names with no collisions. Placement ambiguity: F-05.
- **Concurrency test design:** sound. Dedicated threads, a Barrier, asserted timeouts, 100 fresh trials, an
  "exactly 2" assertion for the triangle plus pair, and "≤ 1" for cancel-vs-book are all correct. Robustness
  gap: F-06.

### Mandatory check 4: tasks.md

F-02 (phantom `OutputFormatter`, missing `Formatting`), F-09 (order; `git status` clean). Otherwise complete: prompt
saving (1.0), exact files (1.1–1.2), sln (1.3), lock files (1.4), the README deliverables index (4.3), the trade-off
note naming the script-then-interactive limitation (4.4), the checker and generator (4.5), and review/archive (5.x).

## Check 7 — Brief compliance

Console only, no infrastructure, offline at runtime, state in memory. All four deliverables are mapped
(`docs/requirements.md` §6). Source code and the assumptions note are pending by design (tasks 4.3/4.4). The stack is
stated and justified. None found.

## Process docs consistency (mandatory check 5)

- CLAUDE.md, both skills, D-010/D-016/D-017/D-018/D-019 agree on severity, 3 rounds, arbiter, owner as last resort,
  the gate (review PASS **and** explicit owner approval), and report naming.
- F-11: D-009 vs `InvariantGlobalization`; `tools/` missing from the CLAUDE.md table.
- F-09(b): task 4.5 vs the "commit only when the owner asks" rule.

## Prior round (r2 triage) verification

| r2 finding | Triage claim | Reflected in files? |
|---|---|---|
| F-01 | Incremental Processing + design flushing | Yes |
| F-02 | Byte contract scoped; terminal UTF-8; EOF key platform-defined | Yes |
| F-03 | Operational TTY definition | Yes |
| F-04 | Fatal rule, no signal death, I/O-pure CommandProcessor | Spec yes; **design mechanism incorrect** (F-01) |
| F-05 | Raw echo precedence | Yes |
| F-06 | 014 with listed traps; ASCII regex/`$`; no StreamReader/regex | Yes for every item the triage listed. **Not applied:** title/name trimming traps, tab separators, digits outside `hall`, truncated EOF sequence, `\r\r\n` (F-03); explicit ASCII fold suggestion neither applied nor rebutted (F-08) |
| F-07 | Showing Summary, leap-century scenario, 015 | Yes |
| F-08 | Cli owns not-found; 016 | Yes |
| F-09 | Dedicated threads, timeouts, sync tests, exactly-2 | Yes |
| F-10 | New scenario + exact test row | Yes |
| F-11 | HTML comments → requirements; Purpose rule; checker rejects comments | Yes (checker l.15) |
| F-12 | Exact build files; no templates; tasks updated | Yes |
| F-13 | Full Messages table, visibilities | Design yes; **tasks.md still names `OutputFormatter`** (F-02) |
| F-14 | Empty remainder = 0 | Yes |
| F-15 | D-017 | Yes |
| F-16 | tools added (D-018), tasks check both | Yes; both run clean |
| F-17 | Output numbers without leading zeros; row position case-insensitive | Yes |
| F-18 | `"` notes | Yes |
| F-19 | Runner requires empty stderr; no-timeout documented | Yes |
| F-20 | SIGINT out of contract | Yes |
| F-21 | §1 concurrency scope, remake example, task 4.4 | Yes |
| F-22 | Tasks 1.0 and 4.3 | Yes |
| F-23 | A-24 rationale corrected | Yes |

## Assumption counter-positions

None. I do not dispute any `A-NN`. A-10's "no limit on seats per request" and A-24's ASCII-only text are defensible
as written.

## Verdict

**FAIL.** There are no blockers, and mandatory check 1 found no mismatch. The draft fails on three major findings
(F-01, F-02, F-03). None of them is an owner escalation in `docs/open-questions.md`. All three have mechanical
fixes. This was the final allowed round, so any finding the author rebuts goes to an arbiter (D-010 item 3).

## Triage

### Triage entries (authoring agent, 2026-11-28)

| Finding | Response | Action |
|---|---|---|
| F-01 | Accept (reviewer's alternative: relax) | console-session: a closed or unwritable stdout and SIGINT are platform-defined, outside the contract. Fatal failure = stdin read failure or another failure outside command processing. New scenario "Input read failure is fatal". Design: `Program.Guard` plus the `SessionTests.InputReadFailureIsFatal` test. The design notes .NET's EPIPE behaviour. |
| F-02 | Accept | tasks 2.2 adds `Formatting`; 3.4 lists only `SeatMapRenderer` |
| F-03 | Accept | New case 017-more-traps: VT/NBSP in titles and names, tab separators, Unicode and `+` digits in minutes/IDs/seats, `\r\r\n`, truncated UTF-8 at EOF |
| F-04 | Accept | Output Format names the fatal notice as the only stderr exception |
| F-05 | Accept | Scenario-to-class table, exact `CinemaServiceTests` method list, literal `.editorconfig` and `.gitignore`, lock files in the layout |
| F-06 | Accept | Workers catch and record; asserts only on the test thread; `new Barrier(threadCount)` |
| F-07 | Accept | Analyzer-preferred assertion forms; warnings are never suppressed |
| F-08 | Accept | Explicit `AsciiEqualsIgnoreCase` helper (Core `Formatting`, delegated from Cli) for keywords and titles |
| F-09 | Accept | Tasks reordered (TestHarness, App and Program before the command tests). The generator check uses `diff -r` against a temp dir. |
| F-10 | Accept | A-05 extended with the rationale for 1–100 and 1–600 |
| F-11 | Accept | D-020 (InvariantGlobalization). `tools/` added to the CLAUDE.md sources table. |
