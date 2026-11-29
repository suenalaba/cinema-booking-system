# Drift check: specs ↔ code (post-archive)

- **Date:** 2026-11-29
- **Auditor:** independent sub-agent with no prior involvement (D-037 item 1)
- **Scope:** both directions between the archived normative specs (`openspec/specs/*/spec.md`, 40 requirements, 99
  scenarios, 6 capabilities), the C# design (`openspec/changes/archive/2026-11-29-add-cinema-seat-booking/design.md`),
  the conformance suite, the code (`src/`, `tests/`) and the user-facing docs.
- **Constraints honoured:** no `dotnet build` was run. The existing Release build was used, and no source file is newer
  than `tests/CinemaBooking.Tests/bin/Release/net10.0/CinemaBooking.Tests.dll`, so the binaries match the sources
  hashed below. The only file this audit wrote is this report.
- Severity scale: `.claude/skills/adversarial-review/SKILL.md`. A **blocker** makes the implementation wrong or
  unbuildable, violates the brief, or lets agents diverge. A **major** is a gap affecting observable behaviour, tests
  or reproducibility in a limited area. A **minor** is wording or consistency with no behavioural effect.

## Inputs (`shasum -a 256`)

```
7df15e1aa7633ffbda6b9656b9729e404b543a37174a0612eb8e1be094c8effa  test.md
4e82e29a3c01797c46081fb90b36671870800075eb3d7b71a18f498c21c960cb  openspec/specs/booking/spec.md
1236efb067419684561f10ee2a06c560a22fae220fc87f7762e0e422d6556ff1  openspec/specs/console-session/spec.md
c37b849bc0326df1ad4b793a3b7e2eb562bcf9fc4a6714ed3610071e93390f60  openspec/specs/hall/spec.md
d9703ef87d12472a7ad86d3334de716f8a54322ed0c47555f9b98399512e7422  openspec/specs/movies/spec.md
d14e1c3f95b2249a5645f73332c0acda806b7eb2522381c6379c8ddf4151fa66  openspec/specs/seat-map/spec.md
0dc25c750d29a64ba7ff1a2698c338d1ce1138147d0b5f333853db2024248b95  openspec/specs/showings/spec.md
956b2e9e035bc9434c31837ccee0a1c6cd7158c289245e9265ab123c4b5e799b  openspec/changes/archive/2026-11-29-add-cinema-seat-booking/design.md
9e06f2cf71fa291bcd95004e800a93456301d6d5a1322ab77f11f3a65ab12e5e  openspec/changes/archive/2026-11-29-add-cinema-seat-booking/tasks.md
adf39aae57a667efad1ae18bef914f46056b59a91d4be14de7460bd37461c9cb  openspec/changes/archive/2026-11-29-add-cinema-seat-booking/proposal.md
a1178b5007a9b6760b76aa39722ccb90a4658453f6ac3466356fc8bd020fee34  openspec/project.md
30c73af3a3eb408fd4c84a3573822dd407f97354cf2200e118d3adae809f6c43  conformance/run.sh
d2cea3216dc6405e116c4617a8104588a523e4b4b50058f36de9f100a502fd60  conformance/cases/** (hash of the sorted per-file shasum list)
6d78ce28d80135c0ca80a01b8d5ef060d38256175f87529399c74ed3975703b7  tools/check_openspec.py
be983c8c0699eb0d1a632cc3f69efb1e51640a8be080a34816152dbfd3e9be61  tools/generate_conformance_cases.py
b48d6da8fa62c0da7cc8a2da4ea036ac55836660a448ba533135abb5b8451b73  global.json
9f3fa0a33fdbba0b1bd94eceb473733b4c4e3658eaf83215fd1ce78a7c3824d7  Directory.Build.props
1e8b80a111a16e1c1f62dcd2c83547841d160eef0c311dd5352f5e844c5fa5e7  CinemaBooking.sln
f9c3b86b958c3a5ea6710ca4787a165f2ca1e6d32c1b85174aa36584eee95a23  .editorconfig
bdb556754642d9ef2f1c4ffeacc435bf2b330ea2a030b6aa1cf9432dd7e2c017  .gitignore
bfdcaed37512f1662db387bb96d7ced825bd5d03ec45f3c262624817d6ccb03b  src/CinemaBooking.Cli/App.cs
667c6c708e05dcb4885d8d2fce9e7a139034f08da2ef1933043ff45e6427cf11  src/CinemaBooking.Cli/ArgumentParsers.cs
d07878de7960527ee74dadb84b578998b998ad0d3dc05e5b7762d84851c4a53e  src/CinemaBooking.Cli/CinemaBooking.Cli.csproj
3728272242654254755f7c9090f4af275755c786000a83064437949a819ce734  src/CinemaBooking.Cli/CommandProcessor.cs
d92f438e8e903cff472c99bffdc27fd6d67a6c1290b099dd846809d2bebb1ef3  src/CinemaBooking.Cli/CommandResult.cs
6292610637c63061b1363a95d09359c7094f483e64a01049bdc9155ea945dce3  src/CinemaBooking.Cli/InputReader.cs
b0d96f89942adeffb1a1aeb8e6475fc68441abd838e5f7df18ad52070c67cd01  src/CinemaBooking.Cli/PosixFdStream.cs
7c54e7f12eff1aac528da23be7b027739df70c26f52a9ffff33dd3efcab06307  src/CinemaBooking.Cli/Program.cs
921b70c90b1dfebe15fa865c9a370551993f5b2b51d597c63921944ab8ebefea  src/CinemaBooking.Cli/SeatMapRenderer.cs
651059b192128634751ffa539e44de9ca2bd9ad818cc6536c9705c2830952538  src/CinemaBooking.Cli/TokenizeException.cs
a19ca957fc4603f1ab828e8b333adfe02d93e9472287c812d05556ded053c712  src/CinemaBooking.Cli/Tokenizer.cs
f00b4988e22a0c8e464f342bb48f6d151de39d8e4ca6ba69b0e67d9f6f7d90b9  src/CinemaBooking.Cli/packages.lock.json
6ef848d5c297bab63ccbcad53c782af0bd87ec2c4c488e3c35edaf2d5143c961  src/CinemaBooking.Core/CinemaBooking.Core.csproj
e33eca677077d4731849efe1548d400384644db1a2edb07b2f9162689a3ec454  src/CinemaBooking.Core/CinemaException.cs
4dfce326109c509143435425063f82bbc06c2c2b1a43ca2325a0706e71df7f08  src/CinemaBooking.Core/CinemaService.cs
6d757a79b366fe8d064339a7976ef3c37a284f3d9691534ef53d59fd95c3a53f  src/CinemaBooking.Core/Domain/Booking.cs
8fb22008773f5c68eaa15299d50d1ceaed1a66bebfc4f7964d9368693b66c00b  src/CinemaBooking.Core/Domain/BookingStatus.cs
aa7f1dd44f5548bd76021b66543ebe4d933cdd4b308b9dbd4bcc91dd35543bce  src/CinemaBooking.Core/Domain/Hall.cs
2d7f6a6913d1910645725b1921540c48add48d72791645cb67b09b3b60fb57be  src/CinemaBooking.Core/Domain/Movie.cs
b808c5de3564742adb0fa10c001bca6321649e6780045d66a82fe3590031ef6c  src/CinemaBooking.Core/Domain/SeatId.cs
7d40521caf549aa0639ecb7052f615f70e1639cefa8a6d7797e65227e968b78f  src/CinemaBooking.Core/Domain/Showing.cs
e40cee3142555d8ffc7b993dc05f1e405188cde2b8148c9de8bfed246b21da4c  src/CinemaBooking.Core/Formatting.cs
226675e33d2e782b123cc36663b67b3c21aa90949bac1151f2ab431a754ce818  src/CinemaBooking.Core/Messages.cs
a29c6aa8cfb81874ff8bb78dc369d7416f28c9b8cc47e99592bfc019b20c41eb  src/CinemaBooking.Core/packages.lock.json
090e1398d1b6d1c7880d1bfdddcb6e1335d6530cfdf444dd3323a0591c9eb522  tests/CinemaBooking.Tests/ArgumentParsersTests.cs
e5a8732c690f9d967e72db223e0a62c790ab76629e9add5b5fb8b97e9164b5d5  tests/CinemaBooking.Tests/BookingCommandTests.cs
7c72002d32308d1feb7a272dcb121afaeaaf6dc35dd223d0d8f9c55b9c4382b3  tests/CinemaBooking.Tests/CinemaBooking.Tests.csproj
85f84d2e077521989d97010b0c2d0025509c7caa1d413e9f48b36efcc925bb87  tests/CinemaBooking.Tests/CinemaServiceConcurrencyTests.cs
d7db9dd48e778dc38cc1925e065894a4b833db6348ea3e587a19aeb657fede57  tests/CinemaBooking.Tests/CinemaServiceTests.cs
dcff1a2e85c8cc26f00c02106c210133509006fa05a7aeec61e9b58042c0bb67  tests/CinemaBooking.Tests/ConformanceTests.cs
4f9887d083847c6538d41399703c940fa3668f422de40b833331ef2b13e672d5  tests/CinemaBooking.Tests/HallCommandTests.cs
40528ddd2fd43e3020ef84ade107ff71f5f2e2ac6a0fa699049dde988c762206  tests/CinemaBooking.Tests/InputReaderTests.cs
4ccc393808bd5164c7020118b152ab203eba931508321a6fceefa4ef895b890b  tests/CinemaBooking.Tests/MovieCommandTests.cs
f6c9c22f8b9fbd392a4f3f1b6e4eba754708008cbc7e1306a4ededf1985d81ba  tests/CinemaBooking.Tests/SeatMapRendererTests.cs
d7ad9c8e69c6aa6401f2b2f920763d1c3df949bf9e1ec56bf4dceb16c3519cba  tests/CinemaBooking.Tests/SessionTests.cs
41fc77f6ca2fc03a1908787c5e12e0d9bc76d6767141c2bf9aebcd007fc4d49f  tests/CinemaBooking.Tests/ShowingCommandTests.cs
beff383e046e2ff290b1bfd1d34dc8ad16e761236ea94861a7b52794b6e65256  tests/CinemaBooking.Tests/TestHarness.cs
3ed1dd0492faa0d406dc4c46a8a8241fadcf0d30d6ad6a34948386a50b6a5d12  tests/CinemaBooking.Tests/TokenizerTests.cs
c3f44ea1b6d9527e569a94ea2e61ce2d5c0c00bcc1c77bdc678cd7dc920013bc  tests/CinemaBooking.Tests/packages.lock.json
83ba89ac87df525881d5514bb3c299ae3dcad99c5d478524c698cb29db528685  README.md
8489eddb3dd2687ad090ed168310f96f93e61503282435f226fc30e79a4e4ded  docs/requirements.md
5eac4952c245e8050486cb62265809c09f95b1146d9ad0da49d148b8b86bff12  docs/assumptions-and-tradeoffs.md
d14c0379c081a75fae394a7e4a08c954ff4e28624455385da7ac8366109562b5  docs/decisions.md
6186ed9d41efeca70e58edf2cb6901019d7ab9e8b1a78f078b2c82832ed0a506  .claude/skills/adversarial-review/SKILL.md
45cf766ff5cb6018f3603ce9d1fe6b2529751c730f72162fc5bbe61d01d7ddb8  docs/reviews/2026-11-28-implementation-add-cinema-seat-booking-r1.md
f75afc088ebe57525eeddea81e65b587d44c0c92e63d5222692b5eb117f3a5eb  docs/reviews/2026-11-29-implementation-add-cinema-seat-booking-r2.md
e4f4d3099ea39759dc8aaefc40dfda8ea432a68f07ac4a9db10a9d50c46e16c9  docs/reviews/2026-11-29-implementation-add-cinema-seat-booking-r3.md
702c40eaab90e037b830aa1ac5ccae8ffeec98b7b5128e8f066eeea8c767e659  examples/** (hash of the sorted per-file shasum list; written by a parallel agent during this audit, 11:47)
```

## Traceability (requirement → code → tests)

Paths are abbreviated: `CP` = `src/CinemaBooking.Cli/CommandProcessor.cs`, `AP` = `src/CinemaBooking.Cli/ArgumentParsers.cs`,
`CS` = `src/CinemaBooking.Core/CinemaService.cs`, `MS` = `src/CinemaBooking.Core/Messages.cs`,
`FM` = `src/CinemaBooking.Core/Formatting.cs`. Tests are named `Class.Method` (all in `tests/CinemaBooking.Tests/`).
Every scenario test exists under the derived name, in the class the design.md mapping table prescribes (99 of 99,
checked by script).

| Capability/Requirement | Code (file:line) | Tests | In sync? |
|---|---|---|---|
| hall/Hall Configuration | CP:93-110 (rows → seats → lock via CS:26-29), AP:30-52, FM:18, MS:22-24 | HallCommandTests.ConfigureHall, SingularNouns, RowsOutOfRange, RowsCheckedBeforeSeats, SeatsPerRowOutOfRange (+MixedNouns, LockCheckedAfterArguments) | Yes |
| hall/Hall Reconfiguration | CS:22-35 (replaces `_hall`) | HallCommandTests.ReconfigureBeforeShowings; CinemaServiceTests.ConfigureHallReplacesDimensions | Yes |
| hall/Hall Lock After Scheduling | CS:26-29, MS:26 | HallCommandTests.HallLocked (also asserts the map is unchanged) | Yes |
| hall/Hall Required For Scheduling | CS:83-86 (only `AddShowing` reads the hall to gate), MS:28 | HallCommandTests.MoviesWithoutHall; ShowingCommandTests.HallCheckedAfterDateTime | Yes |
| movies/Movie Creation | CP:112-127, AP:144, AP:148-164, AP:30-52, MS:30-32 | MovieCommandTests.AddMovieWithQuotedTitle, WhitespaceOnlyTitle, NonASCIITitleRejected, TitleCheckedBeforeDuration, DurationOutOfRange (+TitleLengthLimits) | Yes |
| movies/Unique Movie Titles | CS:45-53, FM:21-39, MS:34-35 | MovieCommandTests.CaseInsensitiveDuplicate, DurationCheckedBeforeDuplicate | Yes |
| movies/Movie Identifiers | CS:55-57 (counter advanced only on success), Domain/Movie.cs:5 | MovieCommandTests.FailedAddDoesNotConsumeAnID | Yes |
| movies/Movie Listing | CP:129-135, CS:70-76 | MovieCommandTests.ListMovies (+NoMovies) | Yes |
| showings/Singapore Time | FM:12-14 (invariant format, no TZ API anywhere in src/), App.cs:9-10 (banner), MS:39-40 | ShowingCommandTests.HostTimeZoneHasNoEffect (see F-03) | Yes |
| showings/Showing Summary | FM:12-14, Domain/Showing.cs:6 | ShowingCommandTests.YearBelow1000IsZeroPadded | Yes |
| showings/Showing Scheduling | CP:137-153 (movie → date-time → hall → overlap), AP:112-142, CS:78-104 | ShowingCommandTests.ScheduleShowing, CrossingMidnight, ImpossibleDate, LeapCenturies, UnpaddedTime, EndBeyondRepresentableRange, MovieCheckedFirst, HallCheckedAfterDateTime (+EndAtLastRepresentableMinute) | Yes |
| showings/Showing Overlap Prevention | CS:89-97 (half-open test, ordered by Start then Id), MS:42-43 | ShowingCommandTests.OverlapRejected, BackToBackAllowed (+OverlapReportsEarliestStart); CinemaServiceTests.AddShowingOverlapReportsEarliestConflict | Yes |
| showings/Showing Identifiers | CS:99-101, Domain/Showing.cs:8 | ShowingCommandTests.FailedShowingDoesNotConsumeAnID | Yes |
| showings/Showing Listing | CP:158-172, CS:114-129 | ShowingCommandTests.ListShowings (+ShowingsSortedByStart, NoShowings) | Yes |
| showings/No Current Time | no clock API in src/ (grep: no `DateTime.Now`, `TimeZoneInfo`, `ToLocalTime`, `ToUniversalTime`) | ShowingCommandTests.PastShowingAccepted | Yes |
| seat-map/Seat Map Display | Cli/SeatMapRenderer.cs:11-43, CP:174-184, MS:45 | SeatMapRendererTests.SeatMapWithBookings, NarrowHallHasNoSCREENIndent, TwoDigitSeatNumbers (see F-01), UnknownShowing | Yes |
| booking/Seat Notation And Order | Domain/SeatId.cs:7-14, FM:16, AP:72-91 (row uppercased) | BookingCommandTests.NumericSeatOrder | Yes |
| booking/Seat Booking | CP:186-236 (showing → name → all formats → all ranges → duplicates → availability), AP:72-110, CS:140-158, MS:47-61 | BookingCommandTests.BookSeveralSeats, SingleSeat, UnknownShowingCheckedFirst, InvalidName, FirstMalformedSeatReported, FormatCheckedBeforeRange, SeatOutsideTheHall, SeatOutsideAOneRowHall, HugeSeatNumber, DuplicateSeatDetectedCaseInsensitively, AllUnavailableSeatsReported (+NameIsTrimmed) | Yes |
| booking/All-Or-Nothing Booking | CS:146-155 (check first, mutate last) | BookingCommandTests.PartialAvailabilityBooksNothing; CinemaServiceTests.BookIsAllOrNothing | Yes |
| booking/Booking Identifiers | CS:152-155, CS:170-171 (cancel replaces in place, counter never rewinds) | BookingCommandTests.GlobalNumbering (+BookingIdsAreNotReused) | Yes |
| booking/No Double Booking | CS:12, every public method body in `lock (_gate)` (CS:24, 39, 47, …, 187); `_taken` per showing CS:16, CS:100 | CinemaServiceConcurrencyTests.ConcurrentCancellationAndBooking, ConcurrentRequestsForOneSeat, ConcurrentOverlappingMultiSeatRequests (+ConcurrentCancellationIsExactlyOnce); BookingCommandTests.SameSeatInDifferentShowings | Yes |
| booking/Booking Cancellation | CP:238-248, CS:160-175, MS:63-65 | BookingCommandTests.CancelFreesSeats, CancelTwice (+CancelUnknownBooking) | Yes |
| booking/Booking Lookup | CP:250-269 | BookingCommandTests.ShowCancelledBooking (+ShowActiveBooking) | Yes |
| booking/Booking Listing | CP:271-286, CS:185-197 | BookingCommandTests.ListActiveBookings, NoActiveBookings | Yes |
| console-session/Text Conventions | Tokenizer.cs:56, AP:144, FM:21-39, AP:12-28, AP:148-164 | SessionTests.NonASCIILookalikeIsNotFolded, VerticalTabIsNotWhitespace | Yes |
| console-session/Runtime Environment | no package references in Core/Cli (lockfiles empty), state only in CS fields, Program.cs:25-38 (std streams), Program.cs:64-65 (the file) | SessionTests.RunsOffline, StateIsNotPersisted (see F-03) | Yes |
| console-session/Run Modes | App.cs:14-52 (0 args / `--file` ordinal + 2 args / else exit 2; open failure → exit 2 without banner), App.cs:60-61 (banner after open), MS:15-18 | SessionTests.BannerIsPrintedFirst, FileModeRunsAScript, FileModeEqualsRedirectedInput, FileModeFromATerminalShowsNoPrompt, MissingFile, InvalidArguments, OptionIsCaseSensitive | Yes |
| console-session/Input Decoding And Line Splitting | Cli/InputReader.cs:10-87 (own decoder, no `StreamReader`, BOM only at start, `\n` split, one `\r` removed); Program.cs:10-14 (Windows console UTF-8) | InputReaderTests.CRLFLineEndingsAndBOM, UTF16ByteOrderMarkIsNotDetected, LastLineWithoutNewline (+7 unit tests) | Yes |
| console-session/Interactive Prompt | Program.cs:9 (`!Console.IsInputRedirected` = isatty / console handle), App.cs:65-70 | SessionTests.RedirectedInputHasNoPrompt, TerminalInputShowsPrompt | Yes |
| console-session/Incremental Processing | InputReader.cs:24-68 (returns at first `\n`), App.cs:61, 70, 84 (flush before each read) | SessionTests.ResponseAppearsBeforeTheNextLineIsTyped | Yes |
| console-session/Blank And Comment Lines | CP:32-36 | SessionTests.IgnoredLines | Yes |
| console-session/Tokenisation | Cli/Tokenizer.cs:6-56, TokenizeException.cs:5, CP:44-47 | TokenizerTests.QuotedTokenWithSpaces, UnterminatedQuote, QuoteInsideAnUnquotedToken, TextImmediatelyAfterClosingQuote | Yes |
| console-session/Command Dispatch | CP:14-28 (usage table), CP:58-91 (ASCII fold, count check before command checks, `book` ≥ 3), MS:8-11 | SessionTests.KeywordIsCaseInsensitive, UnknownCommand, EmptyQuotedKeyword, WrongArgumentCount, BookNeedsThreeArguments | Yes |
| console-session/Echoed Tokens | CP:64, 142, 148, 179, 191, 206, 243, 255, 276; App.cs:38 (raw token passed, no transformation) | SessionTests.EchoOfAQuotedToken | Yes |
| console-session/Entity Identifier Syntax | AP:54-70, CP:291-295, Domain/*.cs `Code` | ArgumentParsersTests.LowercaseIdentifierAccepted, LeadingZeroIsNotAnIdentifier, HugeNumberDoesNotOverflow | Yes |
| console-session/Whole Number Arguments | AP:30-52 | ArgumentParsersTests.LeadingZerosAllowed, VeryLargeNumber | Yes |
| console-session/Output Format | App.cs:22 (UTF-8 no BOM, `\n`), CP:299 (`Error: ` prefix), Program.cs:37 + PosixFdStream.cs (no terminal control sequences on POSIX), FM:12 | SessionTests.ErrorsGoToStandardOutput (+RedirectionSharesFileOffset) | Yes |
| console-session/Help | CP:14-28, CP:288-289 (`PadRight(46)`) | SessionTests.HelpOutput | Yes |
| console-session/Session End And Exit Code | CP:89 (`Goodbye.`), App.cs:72-93 (EOF ends, errors → 1), App.cs:40/50 (2), Program.cs:41-62 (`Fatal error.\n` on stderr, 2) | SessionTests.InputReadFailureIsFatal, ErrorsSetExitCode1, EndOfInputWithoutExit, LinesAfterExitAreNotRead (+InputReadFailureIsFatalInFileMode) | Yes |
| console-session/Unexpected Error Containment | CP:52-55, MS:20; atomic mutations CS:22-175 | SessionTests.InternalFaultIsContained | Yes |

## Findings

| ID | Severity | Direction | Finding | Suggested fix |
|---|---|---|---|---|
| F-01 | minor | spec→code (test strength) | `SeatMapRendererTests.TwoDigitSeatNumbers` (`SeatMapRendererTests.cs:54-59`) uses `Assert.Contains` on the three lines. The match is not anchored at a line start and doesn't check that they are lines 2 to 4, so it is weaker than the THEN ("lines 2 to 4 of the output are …"). Conformance case `013-wide-hall` does check the exact transcript, so the behaviour is covered. | Split stdout into lines and assert lines 2 to 4 of the `seats` output with `Assert.Equal`, or prefix the expected text with `"\n"`. |
| F-02 | minor | spec→code (test strength) | The `LastLine` helper in `HallCommandTests`, `MovieCommandTests`, `ShowingCommandTests` and `BookingCommandTests` asserts only the last stdout line. If a command printed an extra line before its expected one, these scenario tests would still pass. The conformance transcripts (001, 003-007, 015, 017) would catch that, so this is defence in depth only. | Have `LastLine` also assert the command's output has one line, e.g. compare with the output of the setup commands run alone. |
| F-03 | minor | spec→code (test strength), documented | `ShowingCommandTests.HostTimeZoneHasNoEffect` doesn't set up its GIVEN (host time zone UTC-05:00), and `SessionTests.RunsOffline` doesn't remove network access. Both assert only the THEN. design.md §Tests documents both as "guaranteed by construction" (no TZ or clock API, no network API), and a grep of `src/` confirms neither exists. | Optional: run the built CLI with `TZ=America/New_York` in a subprocess, the way `RedirectionSharesFileOffset` does. Otherwise accept as documented. |
| F-04 | minor | design | design.md describes itself as "exact", but these small deviations accepted in implementation review r1 §4 are not written into design.md: the `TestHarness.Banner` constant; `ConformanceTests.CasesDirectory()` being `internal static` and shared with `SessionTests`; the empty-path pass-through in the test `openFile` resolvers (`TestHarness.cs:37`, `ConformanceTests.cs:34`); and extra non-scenario tests. They are recorded only in the review report. None of them affects behaviour. | Add one sentence to design.md §Tests that allows these helpers and extra tests, or leave them recorded in r1 only. |
| F-05 | minor | docs | `docs/requirements.md:50` (§3 index) lists 6 showings requirements and leaves out **Singapore Time**. `openspec/specs/showings/spec.md` has 7. | Add "Singapore Time ·" at the start of the showings row. |
| F-06 | minor | docs | `docs/requirements.md:9-10` has two rows for the same path ("Normative specs (current truth)" and the stale "Normative specs (after archive)"). `docs/requirements.md:120-121` still says "(implementation phase)". | Delete the "(after archive)" row and the "(implementation phase)" suffixes. |
| F-07 | minor | docs | `docs/requirements.md:110` is a blank line inside the assumptions table, so row A-27 (line 111) is cut off from the table and renders as a stray paragraph of pipe-separated text. | Remove the blank line at 110. |
| F-08 | minor | docs | In the NFR "Where enforced" column, NFR-1 to NFR-4 point to requirements that exist in `openspec/specs/`. NFR-5 (CLAUDE.md Rule 3, `conformance/`), NFR-6 (`design.md`) and NFR-7 (`tasks.md 4.3`) point to artefacts outside the specs. `design.md` and `tasks.md` are also unqualified, and since D-036 they exist only under `openspec/changes/archive/2026-11-29-add-cinema-seat-booking/`. tasks.md 4.3 does exist there. | Qualify the two paths with the archive folder. Optionally note that NFR-5 to NFR-7 are process or quality requirements with no spec requirement of their own. |
| F-09 | minor | docs/design | `openspec/project.md:34-35` says "one public type per file", but design.md §Repository layout says "one top-level type per file" (all Cli types are `internal`). The code follows design.md. | Change project.md to "one top-level type per file". |

There are no blocker or major findings.

## 1. Spec → code

- For every SHALL/MUST in the 40 requirements, the implementing code is listed in the traceability table above. I read
  the code line by line against the spec text, in particular:
  - the validation orders of `hall`, `add-movie`, `add-showing` and `book`;
  - the overflow-free number handling (`AP:30-52`, `AP:93-110`);
  - the date rules (`AP:112-142`, which includes end ≤ 9999-12-31 23:59);
  - the overlap tie-break (`CS:89-93`);
  - all-or-nothing booking and the single lock (`CS`);
  - UTF-8 maximal-subpart decoding, BOM handling and `\r` handling (`InputReader.cs`);
  - prompt rules and flushing (`App.cs`);
  - raw token echo, and exit codes 0, 1 and 2 (including `Fatal error.` on stderr through `Program.Guard`).

  No deviation from the spec was found.
- Scenario coverage: a script derived the method name for all 99 `#### Scenario:` headings, using design.md's
  name-derivation rule and mapping table. All 99 exist in the prescribed class (`SessionTests` 30,
  `TokenizerTests` 4, `InputReaderTests` 3, `ArgumentParsersTests` 5, `HallCommandTests` 8, `MovieCommandTests` 9,
  `ShowingCommandTests` 15, `SeatMapRendererTests` 4, `BookingCommandTests` 18 including `SameSeatInDifferentShowings`,
  `CinemaServiceConcurrencyTests` 3).
- Assertion strength: every scenario test asserts its THEN, with the exact text, line(s) and exit code where the
  scenario names one. Exceptions are recorded as F-01 (unanchored `Contains`), F-02 (last line only) and F-03 (GIVEN
  not established, documented). The concurrency tests assert everything in their THEN:
  - 100 trials, 50/21/60 threads, exactly one or at most one winner;
  - the already-booked message;
  - taken seats equal to the active bookings' seats;
  - one triangle success and one {B1,B2} success.

## 2. Code → spec

- Commands, options and argument forms: the code has exactly the 12 keywords (`CP:14-28`) and the single `--file`
  option (`App.cs:29`). Accepted input forms are the ones the specs define: quoted tokens, a quoted keyword, lowercase
  IDs and seat rows, leading zeros in whole numbers only, CRLF, and BOM at the start only. No extra command, option or
  alias exists.
- Every user-visible string literal in `src/` traces to the specs:
  - **Banner** (`App.cs:10`): console-session/Run Modes.
  - **Prompt** `> ` (`App.cs:12`): console-session/Interactive Prompt.
  - **Usage and help table** (`CP:16-27`): console-session/Command Dispatch and Help.
  - **`Goodbye.`** (`CP:89`): console-session/Session End And Exit Code.
  - **`Hall configured: …`** with `row`/`rows`/`seat`/`seats` (`CP:107-109`): hall/Hall Configuration.
  - **`Movie … added: …`**, **`{ID} | {title} | {n} min`** and **`No movies.`**: movies.
  - **`Showing … added: …`**, the listing line and **`No showings.`**: showings.
  - **Seat map** (`Seat map for`, `SCREEN`, the `  .`/`  X` fields, the `Legend:` and `Available:` lines): seat-map.
  - **`Booking … confirmed`**, **`… cancelled. Seats released:`**, the five-line lookup, the listing line and
    **`No active bookings for …`**: booking.
  - **`Fatal error.\n`** (`Program.cs:51`): Session End And Exit Code.
  - **Every `MS` member**: its design.md `Messages` row and spec text, compared character for character.
- Not user-visible:
  - `PosixFdStream.cs:79` ("I/O error (errno …)") becomes `Fatal error.`.
  - `CS:200-206` ("Unknown … id") are `ArgumentException`s that the Cli can't reach. Even if reached, they would print
    `Error: An unexpected error occurred.`.
- Exit paths: return 0 or 1 from `App.RunSession`, 2 from the argument and file errors, and 2 from `Program.Guard`.
  There is no `Environment.Exit`, no `Console.Write`, and no stderr write except the fatal notice.
- Side effects: the code reads only fd 0 (or the named file), writes fd 1, and writes fd 2 only for the fatal notice.
  It makes no file writes, network calls or process starts in `src/`.
- None found.

## 3. Design → code

- **File layout:** matches design.md §Repository layout exactly, including `PosixFdStream.cs` and `packages.lock.json`
  in all three project folders. Namespaces are file-scoped and match folders, with one top-level type per file.
- **Build files:** `global.json`, `Directory.Build.props`, the three `.csproj` files, `.editorconfig` and `.gitignore`
  are byte-for-byte the content given in design.md. The solution lists Core, Cli, Tests in that order.
- **Lockfiles:** Core and Cli have no packages (Cli has only the Core project reference). Tests resolve
  `Microsoft.NET.Test.Sdk` 17.12.0, `xunit` 2.9.3 and `xunit.runner.visualstudio` 2.8.2, as pinned.
- **Forbidden constructs:** no `NoWarn` or `#pragma warning` anywhere, and no `StreamReader` or `int.Parse` in `src/`.
- **Types, visibility and signatures:**
  - Core types are `public` and match design.md: `SeatId` (record struct, `IComparable`), `Hall`
    (`Capacity`/`LastRow`/`Contains`), `Movie`, `Showing` (`End`, `Code`), `Booking`, `BookingStatus`,
    `CinemaException`, `Formatting` (5 members), and `Messages` (all 25 members in the table, same parameter types).
  - The `CinemaService` API matches the table, uses a single `_gate`, and locks every public method.
  - Cli types are `internal`. `Program`, `App.Run`, `InputReader`, `Tokenizer`, `TokenizeException`, `CommandResult`,
    `CommandProcessor` (step order: ignored lines, tokenise, `beforeExecute`, dispatch, count, checks),
    `ArgumentParsers` (all 11 members), `SeatMapRenderer` and `PosixFdStream` (`DllImport` `SysRead`/`SysWrite`,
    EINTR retry, EAGAIN fatal) all match.
- **Tests:**
  - The test class list matches.
  - `CinemaServiceTests` has exactly the 15 methods design.md lists.
  - `TestHarness.Run`/`RunBytes`/`Lines` signatures match.
  - The special tests (`ResponseAppearsBeforeTheNextLineIsTyped`, `InternalFaultIsContained`,
    `InputReadFailureIsFatal[InFileMode]`, the file-mode tests using a throwing stdin, `FileModeEqualsRedirectedInput`
    over cases 001/009/014/017, `RedirectionSharesFileOffset`, `StateIsNotPersisted`) follow their design notes.
  - `ConformanceTests` follows its design note.
- **Concurrency table:** all four tests match design.md. Each uses dedicated threads, `Barrier(threadCount)`,
  `try`/`catch` in workers, a `ConcurrentBag`, 30 s barrier and join checks asserted on the test thread, and 100
  trials. Setups, thread counts and assertions match the table rows, including seats 25-49 for threads 50-74 in
  `ConcurrentCancellationIsExactlyOnce`. The table's mutation claim ("removing the lock from `Cancel` must make it
  fail") was not re-run, because that needs a rebuild. Review r1's triage reports it as verified.
- **Deviations accepted in implementation reviews:**
  - r1 F-01/F-02, r2 F-01/F-02/F-03 and r3 F-01/F-02/F-03 were all written back into design.md (§Program,
    §PosixFdStream, the concurrency table and its order, the broken-pipe note, EAGAIN, and the
    `RedirectionSharesFileOffset` description). Each is consistent with the code.
  - r2 F-03 (not re-booking released seats in the 100-thread test) was partly rebutted. The rebuttal is recorded in
    r2's Triage, and design.md doesn't claim otherwise.
  - The small r1 §4 "self-reported deviations" are documented only in the r1 report (F-04).
  - The r1 F-03 spec change (a closed standard stream at startup is platform-defined) is in the archived spec, with
    owner approval in D-036.

## 4. Conformance ↔ spec

- `python3 -I tools/check_openspec.py`: `0 delta + 40 current requirements checked: OK` (exit 0).
- `python3 -I tools/generate_conformance_cases.py <scratch>/gen` followed by `diff -r <scratch>/gen conformance/cases`
  gives no differences (exit 0, 29 case directories).
- Five cases checked by hand against the archived spec text:
  - **001-golden.**
    - Banner: Run Modes.
    - `Hall configured: 3 rows x 5 seats (15 seats).`: Hall Configuration.
    - The quoted title `"Inception"` is stored without quotes: Tokenisation, Movie Creation.
    - `add-showing m2 … 20:00` gives the overlap message naming S1, because a lowercase ID is accepted (Entity
      Identifier Syntax, Showing Overlap Prevention).
    - 21:28 back-to-back is accepted.
    - `book S1 Bob a2 B3` lists only A2 (step 6 lists only unavailable seats).
    - Seat map: W = 16, so the SCREEN indent is floor(10/2) = 5.
    - `13 of 15 available`.
    - The cancel line, `No active bookings for S1.`, and the five-line lookup with `Status: Cancelled`.
    - Exit 1 because one line produced an error (Session End And Exit Code).
  - **003-hall.**
    - `hall 003 05` is accepted (Whole Number Arguments).
    - `27`, `0`, `x` and the 20-digit number give the rows error. `5 0`, `5 31` and `3 -1` give the seats-per-row
      error.
    - `hall 3` gives `Error: Usage: hall <rows> <seatsPerRow>`.
    - After S1, `hall 4 4` and `hall 3 5` give the lock error, while `hall 30 4` gives the rows error, because rows are
      checked before the lock (Hall Configuration).
  - **013-wide-hall.** W = 1 + 3·12 = 37, so the indent is floor(31/2) = 15 spaces. Two-digit numbers are right-aligned
    in 3-character fields. `Available: 12 of 12`. Exit 0. This is the seat-map/Two-digit seat numbers scenario.
  - **016-lowercase-not-found.** `m9`, `s9` and `b9` are echoed exactly as typed in each not-found error (Echoed
    Tokens, Entity Identifier Syntax).
  - **027-file-mode-dash-path.** The arguments are `--file` and `-`. `-` is a literal path (Run Modes), so the output is
    only `Error: Cannot read file '-'.`, with no banner and exit 2.

## 5. Docs ↔ spec/code

- **README.md:**
  - The build, test and run commands for interactive and file mode, the `--filter FullyQualifiedName~Concurrency`
    filter (it matches `CinemaServiceConcurrencyTests`), and the conformance command all match the project layout.
  - The exit-code description matches Session End And Exit Code.
  - The `cat setup.txt - | …` workaround matches Run Modes.
  - The `global.json` description (10.0.100, rolls forward to later feature bands) matches `latestFeature`.
  - The example session uses only specified commands.
  - The README refers to `examples/`, which a parallel agent created during this audit. I ran all 8 scripts in file
    mode against the Release DLL, and each one's stdout matched its `.expected.txt` byte for byte (exit codes 0, 1, 1,
    1, 1, 1, 1, 0).
  - No drift.
- **docs/assumptions-and-tradeoffs.md:**
  - A-02, A-11, A-17, A-25, A-26, A-21, A-22 and A-24 agree with their rows in `docs/requirements.md` §5 and with the
    specs.
  - The note's `§5` pointer is correct.
  - No drift.
- **NFR "where enforced" pointers:**
  - NFR-1, NFR-2 and NFR-3 point to console-session/Runtime Environment, and NFR-4 to booking/No Double Booking. All
    exist.
  - NFR-5, NFR-6 and NFR-7 point outside the specs, and two of them use unqualified paths (F-08).
- **Other requirements.md issues:** the index leaves out Singapore Time (F-05), two rows are stale (F-06), and A-27
  falls outside the table (F-07).
- **Stale paths:** I searched every file outside `docs/reviews/` for `openspec/changes/add-cinema-seat-booking`. The
  only hits are:
  - `docs/decisions.md:231`, an earlier D-entry, which is exempt;
  - `docs/prompts/01-implement-add-cinema-seat-booking.md:7,19`, a verbatim historical prompt. It has an explicit
    D-036 note telling the reader to restore the change folder or adapt the paths, so this is intentional.

  `README.md`, `openspec/project.md` and `docs/requirements.md` all use the archive path. None found.
- **project.md vs design.md:** one wording mismatch (F-09).

## 6. Runtime

- `dotnet test CinemaBooking.sln -c Release --no-build`: **Passed 217, Failed 0, Skipped 0** (2 s).
- `sh conformance/run.sh dotnet "$PWD/src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll"`: **Passed 29,
  Failed 0**. stderr was empty for every case.
- `dotnet build` was not run, per the instructions. The Release binaries are newer than every `.cs` file in `src/`
  and `tests/`.

## Verdict

**IN SYNC.** There are no blocker or major findings. The code implements all 40 requirements as specified, and all 99
scenarios have tests with the prescribed names and classes. The conformance suite regenerates identically from the
generator and passes 29/29. All 217 tests pass. The nine minor findings concern test-assertion tightness (F-01 to
F-03), design.md completeness (F-04), and wording or consistency in `docs/requirements.md` and `openspec/project.md`
(F-05 to F-09). None of them affects behaviour.

## Triage

### Triage entries (authoring agent, 2026-11-29)
| Finding | Response | Action |
|---|---|---|
| F-01 | Accept | `TwoDigitSeatNumbers` asserts the full map with `EndsWith` |
| F-02 | Accept | `LastLine` in all four command-test classes asserts that the last command printed exactly one line |
| F-03 | Accept | `HostTimeZoneHasNoEffect` also runs the real executable with `TZ=Pacific/Kiritimati` (POSIX only). Offline operation stays guaranteed by construction (documented). |
| F-04 | Accept | design.md §Tests lists the accepted test-side additions |
| F-05 | Accept | requirements §3 lists Singapore Time |
| F-06 | Accept | Duplicate row and "(implementation phase)" removed |
| F-07 | Accept | Blank line removed, so A-27 is back in the table |
| F-08 | Accept | NFR-5 to NFR-7 point to the archive paths, labelled as process, quality or documentation requirements |
| F-09 | Accept | project.md says "one top-level type per file" |
