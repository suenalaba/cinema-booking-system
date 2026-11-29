# seat-map Specification

## Purpose
Seat-map rendering.

## Requirements

### Requirement: Seat Map Display
The `seats <showingId>` command SHALL print the seat map of an existing showing. With `S` = seats per row,
`W = 1 + 3·S`, and rows `A` up to the last row, the lines are:
1. `Seat map for {ID}: {showing summary}`
2. `SCREEN` preceded by `max(0, floor((W − 6) / 2))` spaces
3. a single space, then each seat number 1..S right-aligned in a field of 3 characters
4. one line per row, starting with `A`: the row letter, then for each seat 1..S a 3-character field holding two
   spaces and `.` if the seat is available, or two spaces and `X` if it is held by an active booking
5. `Legend: . = available, X = booked`
6. `Available: {available} of {total}`

An unknown showing SHALL produce `Error: Showing '{token}' not found.`.

#### Scenario: Seat map with bookings
- **GIVEN** a 3x5 hall, S1 is `Inception, 2026-12-01 19:00 to 2026-12-01 21:28 SGT`, and A1 and A2 are booked
- **WHEN** the line is `seats S1`
- **THEN** the output is:
```
Seat map for S1: Inception, 2026-12-01 19:00 to 2026-12-01 21:28 SGT
     SCREEN
   1  2  3  4  5
A  X  X  .  .  .
B  .  .  .  .  .
C  .  .  .  .  .
Legend: . = available, X = booked
Available: 13 of 15
```

#### Scenario: Narrow hall has no SCREEN indent
- **GIVEN** a 1x1 hall and S1 is `Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT` with no bookings
- **WHEN** the line is `seats S1`
- **THEN** the output is:
```
Seat map for S1: Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT
SCREEN
   1
A  .
Legend: . = available, X = booked
Available: 1 of 1
```

#### Scenario: Two-digit seat numbers
- **GIVEN** a 1x12 hall and S1 has no bookings
- **WHEN** the line is `seats S1`
- **THEN** lines 2 to 4 of the output are:
```
               SCREEN
   1  2  3  4  5  6  7  8  9 10 11 12
A  .  .  .  .  .  .  .  .  .  .  .  .
```

#### Scenario: Unknown showing
- **WHEN** the line is `seats S9`
- **THEN** the output is `Error: Showing 'S9' not found.`
