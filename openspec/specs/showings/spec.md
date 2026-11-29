# showings Specification

## Purpose
Singapore Time (SGT), scheduling, overlap prevention, listing, no current time.

## Requirements

### Requirement: Singapore Time
All showing dates and times SHALL be in **Singapore Time (SGT)**, defined for this system as the fixed offset
UTC+08:00 on every date: no daylight saving and no historical offsets. Times SHALL be entered and displayed as SGT
wall-clock values. The system SHALL NOT convert to or from any other time zone, and the host machine's time zone
setting SHALL NOT affect any behaviour or output. Every displayed date-time range SHALL carry the label `SGT` (see
Showing Summary), the banner SHALL state `All times are SGT (UTC+08:00).`, and the date-time error SHALL name SGT.

#### Scenario: Host time zone has no effect
- **GIVEN** the host machine's time zone is set to UTC-05:00, a hall is configured, and M1 is `Up` (96 min)
- **WHEN** the line is `add-showing M1 2026-12-01 10:00`
- **THEN** the output is `Showing S1 added: Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT.`, the same as on a host set
  to SGT

### Requirement: Showing Summary
A showing's start SHALL be a calendar date in the proleptic Gregorian calendar plus an hour and minute in SGT (see
Singapore Time), with no seconds. Its end SHALL be start plus the movie's duration in minutes. The **showing summary** of a showing
SHALL be `{title}, {start} to {end} SGT`, where start and end are formatted `yyyy-MM-dd HH:mm`: a 4-digit zero-padded year
(e.g. `0001`), then a 2-digit month, day, 24-hour hour and minute.

#### Scenario: Year below 1000 is zero-padded
- **GIVEN** a hall is configured and M1 is `Up` (96 min)
- **WHEN** the line is `add-showing M1 0001-01-01 00:00`
- **THEN** the output is `Showing S1 added: Up, 0001-01-01 00:00 to 0001-01-01 01:36 SGT.`

### Requirement: Showing Scheduling
The system SHALL let the operator schedule a showing with `add-showing <movieId> <date> <time>`. Checks SHALL run in
this order:
1. The movie exists, otherwise `Error: Movie '{token}' not found.`
2. The date-time is valid, otherwise `Error: Invalid date/time '{dateToken} {timeToken}'. Use yyyy-MM-dd HH:mm (SGT).`
   It is valid when:
   - the date matches `^[0-9]{4}-[0-9]{2}-[0-9]{2}$`;
   - the time matches `^[0-9]{2}:[0-9]{2}$`;
   - the year is 0001 to 9999, the month 01 to 12, and the day exists in that month (leap years per the Gregorian
     rules);
   - the hour is 00 to 23 and the minute 00 to 59;
   - start + duration is no later than 9999-12-31 23:59.
3. A hall is configured, otherwise
   `Error: The hall has not been configured. Use 'hall <rows> <seatsPerRow>' first.`
4. No overlap (Showing Overlap Prevention).

On success it SHALL print `Showing {ID} added: {showing summary}.`. A showing MAY end after midnight, i.e. on a later
date than it starts.

#### Scenario: Schedule showing
- **GIVEN** a hall is configured and M1 is `Inception` (148 min)
- **WHEN** the line is `add-showing M1 2026-12-01 19:00`
- **THEN** the output is `Showing S1 added: Inception, 2026-12-01 19:00 to 2026-12-01 21:28 SGT.`

#### Scenario: Crossing midnight
- **GIVEN** a hall is configured and M1 is `Inception` (148 min)
- **WHEN** the line is `add-showing M1 2026-12-31 23:00`
- **THEN** the output is `Showing S1 added: Inception, 2026-12-31 23:00 to 2027-01-01 01:28 SGT.`

#### Scenario: Impossible date
- **GIVEN** a hall is configured and M1 exists
- **WHEN** the line is `add-showing M1 2026-02-29 10:00`
- **THEN** the output is `Error: Invalid date/time '2026-02-29 10:00'. Use yyyy-MM-dd HH:mm (SGT).`

#### Scenario: Leap centuries
- **GIVEN** a hall is configured and M1 exists
- **WHEN** the line is `add-showing M1 1900-02-29 10:00`
- **THEN** the output is `Error: Invalid date/time '1900-02-29 10:00'. Use yyyy-MM-dd HH:mm (SGT).`

#### Scenario: Unpadded time
- **GIVEN** a hall is configured and M1 exists
- **WHEN** the line is `add-showing M1 2026-12-01 9:00`
- **THEN** the output is `Error: Invalid date/time '2026-12-01 9:00'. Use yyyy-MM-dd HH:mm (SGT).`

#### Scenario: End beyond representable range
- **GIVEN** a hall is configured and M1 is 148 minutes
- **WHEN** the line is `add-showing M1 9999-12-31 23:00`
- **THEN** the output is `Error: Invalid date/time '9999-12-31 23:00'. Use yyyy-MM-dd HH:mm (SGT).`

#### Scenario: Movie checked first
- **GIVEN** no hall is configured
- **WHEN** the line is `add-showing M7 bad bad`
- **THEN** the output is `Error: Movie 'M7' not found.`

#### Scenario: Hall checked after date-time
- **GIVEN** no hall is configured and M1 exists
- **WHEN** the line is `add-showing M1 2026-12-01 19:00`
- **THEN** the output is `Error: The hall has not been configured. Use 'hall <rows> <seatsPerRow>' first.`

### Requirement: Showing Overlap Prevention
Each showing SHALL occupy the half-open interval [start, end). The system SHALL reject a new showing whose interval
intersects the interval of any existing showing. It SHALL print `Error: Showing overlaps with {ID}: {showing summary}.`
for the overlapping showing with the earliest start (ties by lowest identifier number). A showing MAY start exactly
when another ends. There is no gap between showings.

#### Scenario: Overlap rejected
- **GIVEN** S1 is `Inception, 2026-12-01 19:00 to 2026-12-01 21:28 SGT` and M2 is `Up` (96 min)
- **WHEN** the line is `add-showing M2 2026-12-01 20:00`
- **THEN** the output is `Error: Showing overlaps with S1: Inception, 2026-12-01 19:00 to 2026-12-01 21:28 SGT.`

#### Scenario: Back-to-back allowed
- **GIVEN** S1 ends at 2026-12-01 21:28 and M2 is `Up` (96 min)
- **WHEN** the line is `add-showing M2 2026-12-01 21:28`
- **THEN** the output is `Showing S2 added: Up, 2026-12-01 21:28 to 2026-12-01 23:04 SGT.`

### Requirement: Showing Identifiers
The system SHALL assign showing identifiers `S1`, `S2`, … in order of successful creation. A failed command SHALL NOT
consume an identifier.

#### Scenario: Failed showing does not consume an ID
- **GIVEN** S1 exists and an overlapping `add-showing` just failed
- **WHEN** a valid `add-showing` succeeds
- **THEN** it is assigned `S2`

### Requirement: Showing Listing
The `showings` command SHALL print one line per showing, ordered by start ascending (ties by identifier number),
formatted `{ID} | {showing summary} | {available} of {total} available`. Here `total` is the hall's seat count and
`available` the number of seats not held by an active booking of that showing. When no showings exist it SHALL print
`No showings.`.

#### Scenario: List showings
- **GIVEN** S1 (Inception, 2026-12-01 19:00, 2 seats booked) and S2 (Up, 2026-12-01 21:28) exist in a 3x5 hall
- **WHEN** the line is `showings`
- **THEN** the output is:
```
S1 | Inception, 2026-12-01 19:00 to 2026-12-01 21:28 SGT | 13 of 15 available
S2 | Up, 2026-12-01 21:28 to 2026-12-01 23:04 SGT | 15 of 15 available
```

### Requirement: No Current Time
The system SHALL have no notion of the current date or time. No behaviour or output SHALL depend on the clock. In
particular, showings and bookings with start times in the past SHALL be accepted.

#### Scenario: Past showing accepted
- **GIVEN** a hall is configured and M1 is `Up` (96 min)
- **WHEN** the line is `add-showing M1 2001-01-01 10:00`
- **THEN** the output is `Showing S1 added: Up, 2001-01-01 10:00 to 2001-01-01 11:36 SGT.`
