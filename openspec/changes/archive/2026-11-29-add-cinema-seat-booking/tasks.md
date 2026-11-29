# Tasks: Add cinema seat booking

Do these in order. Tick each box when done. Do not add behaviour the specs don't describe.

## 1. Scaffold
- [x] 1.0 Save the exact prompt used to start implementation as `docs/prompts/01-implement-add-cinema-seat-booking.md`.
- [x] 1.1 `git init`. Create `.gitignore`, `global.json`, `Directory.Build.props` and `.editorconfig` with the exact
      content in design.md "Exact build files".
- [x] 1.2 Create the three `.csproj` files with the exact content in design.md. Do **not** use `dotnet new` project
      templates.
- [x] 1.3 `dotnet new sln --format sln -n CinemaBooking`, then `dotnet sln add` Core, Cli and Tests, in that order.
- [x] 1.4 `dotnet restore` to generate the `packages.lock.json` files.

## 2. Core
- [x] 2.1 Domain types (`SeatId`, `Hall`, `Movie`, `Showing`, `Booking`, `BookingStatus`).
- [x] 2.2 `Messages`, `Formatting` and `CinemaException`.
- [x] 2.3 `CinemaService` with a single lock, per design.md.
- [x] 2.4 `CinemaServiceTests` and `CinemaServiceConcurrencyTests`.

## 3. Cli
- [x] 3.1 `InputReader` + `InputReaderTests`.
- [x] 3.2 `Tokenizer`, `TokenizeException`.
- [x] 3.3 `ArgumentParsers`.
- [x] 3.4 `SeatMapRenderer`.
- [x] 3.5 `CommandResult`, `CommandProcessor` (all commands and validation orders), `App`, `Program`, and the test
      helper `TestHarness`.
- [x] 3.6 `TokenizerTests`, `ArgumentParsersTests`, `HallCommandTests`, `MovieCommandTests`, `ShowingCommandTests`, `SeatMapRendererTests`,
      `BookingCommandTests`, `SessionTests`.

## 4. Conformance and docs
- [x] 4.1 `ConformanceTests` (in-process, all cases).
- [x] 4.2 Build Release, then run `sh conformance/run.sh dotnet "$PWD/src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll"`.
      All cases must pass.
- [x] 4.3 `README.md`: a section labelling the four brief deliverables and where each lives (exactly as in
      `docs/requirements.md` §6, including `conformance/` with the requirements and `tools/` and `docs/decisions.md`
      with the agent instructions); prerequisites (.NET 10 SDK), build, test, run in interactive mode and in file mode (`--file script.txt`), conformance, that all times are SGT,
      the workarounds for running a setup script and then continuing interactively (`cat setup.txt - | ...`, or
      pasting lines), an optional step to run the conformance suite with networking disabled, and how to run the concurrency tests
      (`dotnet test --filter FullyQualifiedName~Concurrency`).
- [x] 4.4 `docs/assumptions-and-tradeoffs.md` (about half a page). Cover A-02 (no clock), A-11 (no
      auto-allocation), A-17/A-25 (interactive or file mode, not both in one session, so name the workarounds),
      A-26 (fixed-offset SGT), A-21 (in-memory only), A-22 (concurrency proved at service level,
      console sequential) and A-24 (ASCII text).
- [x] 4.5 `python3 tools/check_openspec.py` passes. `python3 tools/generate_conformance_cases.py <tempdir>` followed by
      `diff -r <tempdir> conformance/cases` shows no difference. `dotnet build -c Release` with zero warnings. `dotnet format --verify-no-changes` passes.
      `dotnet test` passes.

## 5. Review and archive
- [x] 5.1 Implementation review (adversarial-review skill, mode `implementation`, fresh sub-agent). Triage the
      findings.
- [x] 5.2 Archive per the openspec-workflow skill. Log it in `docs/decisions.md`.
