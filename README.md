# Cinema Seat Booking

A console application for booking seats for movie showings in a single rectangular cinema hall. No seat of a showing
can ever be booked twice, even under concurrent requests. All state is kept in memory, and nothing is persisted
between runs.

**All dates and times are Singapore Time (SGT), a fixed UTC+08:00 offset.** They are entered and displayed as SGT
wall-clock values. The host machine's time zone has no effect.

## Brief deliverables

| Brief deliverable | Location |
|---|---|
| Requirements document | `docs/requirements.md`, plus `openspec/` (normative specs) and `conformance/` (the byte-exact acceptance suite: data plus a POSIX `sh` runner; part of the spec, not product code) |
| Agent instructions | `CLAUDE.md`, `.claude/skills/`, `openspec/project.md`, `openspec/changes/**/design.md` and `tasks.md` (archived changes under `openspec/changes/archive/`), `docs/prompts/`, `docs/decisions.md` (decision log), and `tools/` (dev-time spec tooling: the spec checker and the conformance-case generator; **not product code**, and part of the instruction set for reproduction) |
| Source code + build/run instructions | `src/`, `tests/`, `README.md` (this file), plus `examples/` (usage examples, added after the archived change, D-037) |
| Assumptions & trade-offs note | `docs/assumptions-and-tradeoffs.md` |

## Prerequisites

- .NET 10 SDK (`global.json` pins 10.0.100 and rolls forward to later 10.0 feature bands).
- For the conformance suite: a POSIX `sh` (macOS, Linux, or Git Bash/WSL on Windows).

No network access, database or other service is needed at runtime.

## Build

```sh
dotnet build CinemaBooking.sln -c Release
```

## Test

```sh
dotnet test CinemaBooking.sln -c Release
```

The concurrency tests (multi-threaded proof of the no-double-booking guarantee at service level) can be run on their
own:

```sh
dotnet test CinemaBooking.sln -c Release --filter FullyQualifiedName~Concurrency
```

## Run

Interactive mode (commands are read from standard input; a `> ` prompt is shown when it is a terminal):

```sh
dotnet run --project src/CinemaBooking.Cli -c Release
```

File mode (commands are read from the file; standard input is not read and no prompt is shown):

```sh
dotnet run --project src/CinemaBooking.Cli -c Release -- --file script.txt
```

Type `help` for the list of commands, and `exit` to quit. An example session:

```
hall 3 5
add-movie "Inception" 148
add-showing M1 2026-12-01 19:00
book S1 "Jane Doe" A1 A2
seats S1
exit
```

The exit code is `0` if no command failed, `1` if at least one command produced an error, and `2` for invalid
command-line arguments, an unreadable file or a fatal failure.

### Running a setup script and then continuing interactively

A session reads from one source only: standard input or a file, not both. To run a setup script and then keep typing
commands, use either workaround:

- concatenate the script with the terminal: `cat setup.txt - | dotnet run --project src/CinemaBooking.Cli -c Release`
  (no prompt is shown, because standard input is then a pipe);
- or start interactive mode and paste the script's lines.

## Reproducing with an AI agent

This submission was built with **Claude Code** (Anthropic's agentic coding CLI), following `CLAUDE.md` and the skills
in `.claude/skills/`. Sub-agents did the adversarial reviews, the arbitration, the audits, and the clean-room
reproductions (`docs/reviews/`). To regenerate the code from the specs:
1. In a fresh copy of the repository, follow the post-archive note at the top of
   `docs/prompts/01-implement-add-cinema-seat-booking.md` (restore the change folder, untick its tasks, and remove the
   generated files it lists).
2. Give the prompt in that file, unchanged, to an agent such as Claude Code.
3. Verify with `dotnet test` and the conformance suite. The result should behave byte-identically, as shown in
   `docs/reviews/2026-11-29-reproducibility-csharp.md`. Any other language can be checked the same way
   (`docs/reviews/2026-11-29-reproducibility-python.md`).

## Examples

`examples/` holds 8 commented example scripts (quick start, hall setup, movies and showings, booking, cancellation,
error handling, a full day's schedule, help), each with its exact expected output. Run one with:

```sh
dotnet run --project src/CinemaBooking.Cli -c Release -- --file examples/01-quick-start.txt
```

See `examples/README.md` for the full list and a loop that checks every example against its expected output.

## Conformance suite

`conformance/` holds language-neutral cases (input, expected stdout, expected exit code). Any implementation of the
specs must pass all of them byte for byte. Build Release first, then run:

```sh
sh conformance/run.sh dotnet "$PWD/src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll"
```

The same cases also run in-process as part of `dotnet test` (`ConformanceTests`).

Optional: to show the application needs no network, run the suite with networking disabled, for example on Linux:

```sh
unshare -rn sh conformance/run.sh dotnet "$PWD/src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll"
```

or inside a container started with `docker run --network none`.

## Repository layout

- `src/CinemaBooking.Core`: domain types and `CinemaService` (all state, one lock).
- `src/CinemaBooking.Cli`: input decoding, tokenising, command processing, rendering and the session loop.
- `tests/CinemaBooking.Tests`: xUnit tests, including the concurrency and conformance tests.
- `openspec/`, `conformance/`, `docs/`, `tools/`: see "Brief deliverables" above.
