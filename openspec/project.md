# Project Context — Cinema Seat Booking

## Purpose
A console application that lets customers book seats for movie showings in a single rectangular cinema hall,
guaranteeing that no seat of a showing is ever booked twice. It is built from the brief in `test.md`. Behaviour is
specified, language-neutrally, in OpenSpec format (format adapted from https://github.com/Fission-AI/OpenSpec, MIT
licence). See `.claude/skills/openspec-workflow/SKILL.md`.

## Capabilities
| Capability | Covers |
|---|---|
| `console-session` | Run modes (interactive and file), input decoding, prompt, tokenising, dispatch, output format, help, exit codes, error containment |
| `hall` | Hall dimensions, reconfiguration, lock |
| `movies` | Adding and listing movies, unique titles |
| `showings` | Singapore Time (SGT), scheduling, overlap prevention, listing, no current time |
| `seat-map` | Seat-map rendering |
| `booking` | Booking, all-or-nothing, no double booking (concurrency), cancellation, lookup, listing |

## Tech stack (reference implementation)
| Item | Choice | Justification |
|---|---|---|
| Language/runtime | C# on .NET 10 | Owner decision D-004: .NET 10 is the current Long-Term Support release. It has strong typing and mature concurrency primitives (`lock`), and builds a framework-dependent console app that needs only the .NET 10 runtime (included in the SDK), with no other runtime infrastructure. |
| Tests | xUnit v2 (`xunit` 2.9.3, `xunit.runner.visualstudio` 2.8.2, `Microsoft.NET.Test.Sdk` 17.12.0), built-in `Assert` only | Owner decisions D-005 and D-007, agent decisions D-006 and D-009. The most widely used .NET test stack, so agents generate it most reliably. |
| SDK pin | `global.json` 10.0.100, `rollForward: latestFeature` | D-009 |
| Conformance runner | POSIX `sh` script `conformance/run.sh` | Language-neutral, no dependencies (D-014) |
| Spec tooling (dev-time only) | `python3 tools/check_openspec.py`, `python3 tools/generate_conformance_cases.py` | D-018 |

The specs are language-neutral. A Python (or any other) implementation of the same specs must pass the same
`conformance/` suite byte for byte (D-011).

## Conventions
- Repository layout, type names and the test list for the C# implementation are fixed in
  `openspec/changes/archive/2026-11-29-add-cinema-seat-booking/design.md` (archived; the current specs are in `openspec/specs/`).
- Build is warning-free (`TreatWarningsAsErrors`), with nullable enabled, file-scoped namespaces, one top-level type per
  file, and file name = type name.
- No runtime network access, no external services, state in memory only.
- Intended scale (not a behaviour requirement): a single hall with up to thousands of movies, showings and bookings
  per session. Lookups are linear, so very large sessions slow down quadratically (measured: 10k movies in under
  1.6 s, 100k movies in about 17 s). There is no capacity limit: exhausting memory is a fatal failure.
- Commit only when the owner asks.

## Commands (reference implementation)
- Build: `dotnet build CinemaBooking.sln -c Release`
- Test: `dotnet test CinemaBooking.sln -c Release`
- Run (interactive mode): `dotnet run --project src/CinemaBooking.Cli -c Release`
- Run (file mode): `dotnet run --project src/CinemaBooking.Cli -c Release -- --file script.txt`
- Conformance: `sh conformance/run.sh dotnet "$PWD/src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll"`
