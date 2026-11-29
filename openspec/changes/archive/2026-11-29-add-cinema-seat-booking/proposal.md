# Change: Add cinema seat booking

## Why
The brief (`test.md`) asks for a console system that lets customers book seats for a movie showing in a single
rectangular hall, so that no two customers can ever book the same seat. The operator must be able to set the hall
dimensions and define movie titles and showtimes. Nothing exists yet. This change introduces the whole system.

## What Changes
- **console-session (ADDED):**
  - a line-oriented command interpreter with two user-selectable run modes: interactive (standard input, prompt on a
    terminal) and file (`--file <path>`);
  - exact tokenising, decoding and output rules;
  - help and the exit-code contract.
- **hall (ADDED):** configure rows (1–26) × seats per row (1–30). Can be reconfigured until the first showing.
- **movies (ADDED):** add movies (unique ASCII title, duration 1–600 minutes) and list them.
- **showings (ADDED):**
  - schedule showings on any date, in Singapore Time (SGT, fixed UTC+08:00), with half-open overlap prevention;
  - list showings with availability;
  - no clock.
- **seat-map (ADDED):** a fixed-width text seat map per showing.
- **booking (ADDED):**
  - book one or more chosen seats, all-or-nothing;
  - a thread-safe no-double-booking guarantee;
  - cancel, show and list bookings.
- **Conformance suite:** a language-neutral suite (`conformance/`) that every implementation must pass.

**Out of scope:**
- pricing and payment, seat categories, holds or expiry;
- automatic seat allocation;
- editing or deleting movies and showings, multiple halls;
- authentication, persistence between runs, time-zone conversion (all times are fixed SGT), a current-time clock;
- running a file and then continuing interactively in the same session.

Rationale for each: `docs/requirements.md` §Assumptions.

## Impact
- **Affected specs:** `console-session`, `hall`, `movies`, `showings`, `seat-map`, `booking` (all new).
- **Affected code:** new `CinemaBooking.sln` with `src/CinemaBooking.Core`, `src/CinemaBooking.Cli` and
  `tests/CinemaBooking.Tests` (see `design.md`), new `conformance/`, new `README.md`.
