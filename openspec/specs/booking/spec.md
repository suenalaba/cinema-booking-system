# booking Specification

## Purpose
Booking, all-or-nothing, no double booking (concurrency), cancellation, lookup, listing.

## Requirements

### Requirement: Seat Notation And Order
The system SHALL identify a seat by its row letter and seat number. The **canonical form** of a seat is the uppercase
row letter followed by the decimal seat number without leading zeros, e.g. `A1`. A row letter's **position** is its
place in the alphabet regardless of case (`A` and `a` are 1, `Z` and `z` are 26). **Seat order** sorts by row
position, then by seat number numerically: `A2` before `A10` before `B1`. Every seat list in output SHALL be in seat
order, with canonical seats joined by `, ` (comma, space). All commands are issued by one trusted operator acting for
any customer. There is no authentication.

#### Scenario: Numeric seat order
- **GIVEN** S1 exists in a 3x10 hall with no bookings
- **WHEN** the line is `book S1 Bob b1 A10 a2`
- **THEN** the output is `Booking B1 confirmed: Bob, S1, seats A2, A10, B1.`

### Requirement: Seat Booking
The system SHALL let the operator book one or more specific seats of one showing for a customer with
`book <showingId> <name> <seat> [<seat> ...]`. Seats need not be adjacent, and there is no limit on how many seats
are requested. Checks SHALL run in this order, stopping at the first failure:
1. The showing exists, otherwise `Error: Showing '{token}' not found.`
2. The name, with leading and trailing whitespace removed, is 1 to 50 characters long and every character is
   printable ASCII. Otherwise `Error: Customer name must be 1 to 50 printable ASCII characters.` (Tokenisation means
   a name can never contain `"`.)
3. Every seat token matches `^[A-Za-z][1-9][0-9]*$` (ASCII), checked in input order. Otherwise, for the first
   failing token: `Error: Invalid seat '{token}'. Use a row letter followed by a seat number, e.g. A1.`
4. Every seat exists in the hall, checked in input order: the row letter's position (A=1) is at most the number of
   rows, and the seat number (compared by mathematical value, no overflow) is at most the seats per row. Otherwise,
   for the first failing seat: `Error: Seat '{canonicalSeat}' does not exist in this hall ({rowRange}, {seatRange}).`
   - `rowRange` is `row A` for a 1-row hall, otherwise `rows A-{lastRowLetter}`.
   - `seatRange` is `seat 1` for a 1-seat row, otherwise `seats 1-{S}`.
5. No seat is requested twice. Otherwise `Error: Seat '{canonicalSeat}' was requested more than once.` is printed for
   the first token, in input order, whose canonical seat equals that of an earlier token.
6. Every seat is available. Otherwise `Error: Seat(s) already booked: {list}.`, where `list` is **all** requested
   seats that are unavailable, in seat order.

On success the system SHALL create one active booking holding all requested seats and print
`Booking {ID} confirmed: {name}, {showingID}, seats {list}.`, where `name` is the trimmed name and `list` is all its
seats in seat order. The word `seats` is used even for a single seat.

#### Scenario: Book several seats
- **GIVEN** S1 exists in a 3x5 hall with no bookings
- **WHEN** the line is `book S1 "Alice Tan" A2 a1`
- **THEN** the output is `Booking B1 confirmed: Alice Tan, S1, seats A1, A2.`

#### Scenario: Single seat
- **GIVEN** S1 exists in a 3x5 hall with no bookings
- **WHEN** the line is `book S1 Bob C5`
- **THEN** the output is `Booking B1 confirmed: Bob, S1, seats C5.`

#### Scenario: Unknown showing checked first
- **WHEN** the line is `book S9 "" ZZ`
- **THEN** the output is `Error: Showing 'S9' not found.`

#### Scenario: Invalid name
- **GIVEN** S1 exists
- **WHEN** the line is `book S1 "  " A1`
- **THEN** the output is `Error: Customer name must be 1 to 50 printable ASCII characters.`

#### Scenario: First malformed seat reported
- **GIVEN** S1 exists in a 3x5 hall
- **WHEN** the line is `book S1 Bob A1 A01 1A`
- **THEN** the output is `Error: Invalid seat 'A01'. Use a row letter followed by a seat number, e.g. A1.`

#### Scenario: Format checked before range
- **GIVEN** S1 exists in a 3x5 hall
- **WHEN** the line is `book S1 Bob Z9 A0`
- **THEN** the output is `Error: Invalid seat 'A0'. Use a row letter followed by a seat number, e.g. A1.`

#### Scenario: Seat outside the hall
- **GIVEN** S1 exists in a 3x5 hall
- **WHEN** the line is `book S1 Bob a6`
- **THEN** the output is `Error: Seat 'A6' does not exist in this hall (rows A-C, seats 1-5).`

#### Scenario: Seat outside a one-row hall
- **GIVEN** S1 exists in a 1x1 hall
- **WHEN** the line is `book S1 Bob B1`
- **THEN** the output is `Error: Seat 'B1' does not exist in this hall (row A, seat 1).`

#### Scenario: Huge seat number
- **GIVEN** S1 exists in a 3x5 hall
- **WHEN** the line is `book S1 Bob A99999999999999999999`
- **THEN** the output is `Error: Seat 'A99999999999999999999' does not exist in this hall (rows A-C, seats 1-5).`

#### Scenario: Duplicate seat detected case-insensitively
- **GIVEN** S1 exists in a 3x5 hall
- **WHEN** the line is `book S1 Bob A1 B1 b1 a1`
- **THEN** the output is `Error: Seat 'B1' was requested more than once.`

#### Scenario: All unavailable seats reported
- **GIVEN** in S1, seats A1, A2 and A10 are held by active bookings (hall 3x10)
- **WHEN** the line is `book S1 Bob A10 B1 A2 A1`
- **THEN** the output is `Error: Seat(s) already booked: A1, A2, A10.`

### Requirement: All-Or-Nothing Booking
A booking request SHALL either book every requested seat under one new booking or change nothing.

#### Scenario: Partial availability books nothing
- **GIVEN** in S1, A2 is booked
- **WHEN** the line is `book S1 Bob A1 A2` followed by `seats S1`
- **THEN** the first output is `Error: Seat(s) already booked: A2.`
- **AND** the seat map shows A1 as `.`

### Requirement: Booking Identifiers
The system SHALL assign booking identifiers `B1`, `B2`, … in order of successful creation, shared across all
showings. Failed requests SHALL NOT consume an identifier. Identifiers SHALL never be reused, including after
cancellation.

#### Scenario: Global numbering
- **GIVEN** B1 was created for S1
- **WHEN** a booking for S2 succeeds
- **THEN** it is assigned `B2`

### Requirement: No Double Booking
The system SHALL guarantee that no seat of a showing is ever held by two active bookings, including when booking and
cancellation operations are invoked concurrently from multiple threads. Each booking request SHALL be atomic: the
availability check and the reservation of all its seats happen as one indivisible step with respect to every other
operation. When concurrent requests compete for a seat, exactly one SHALL succeed and the others SHALL fail with the
already-booked error. Which one wins is unspecified. Implementations MUST use explicit synchronisation and MUST NOT
rely on incidental runtime properties (e.g. a global interpreter lock). The same seat label in different showings is a
different seat.

The console reads and executes one line at a time, so concurrency cannot be exercised through the console or the
conformance suite. Each implementation's own automated test suite MUST include multi-threaded tests of this
requirement against the booking service.

#### Scenario: Concurrent cancellation and booking
- **GIVEN** seat A1 of a showing is held by active booking B1
- **WHEN** one thread cancels B1 while 20 other threads simultaneously request A1, repeated over 100 independent trials
- **THEN** in every trial the cancellation succeeds, at most one of the 20 requests succeeds, and every other request
  fails with the already-booked error
- **AND** at the end, the seats held equal exactly the seats of the active bookings

#### Scenario: Same seat in different showings
- **GIVEN** S1 and S2 exist and A1 is booked in S1
- **WHEN** the line is `book S2 Bob A1`
- **THEN** the booking succeeds

#### Scenario: Concurrent requests for one seat
- **GIVEN** a showing with seat A1 available
- **WHEN** 50 threads simultaneously request A1 for different customers, repeated over 100 independent trials
- **THEN** in every trial exactly one request succeeds and 49 fail with the already-booked error

#### Scenario: Concurrent overlapping multi-seat requests
- **GIVEN** a showing with all seats available
- **WHEN** many threads simultaneously request overlapping sets of seats (e.g. {A1,A2}, {A2,A3}, {A3,A1})
- **THEN** no seat is held by two active bookings
- **AND** every successful booking holds all of its requested seats and every failed request holds none
- **AND** exactly one request for the mutually overlapping sets {A1,A2}, {A2,A3}, {A3,A1} succeeds, and exactly one
  request for {B1,B2} succeeds, when each set is requested several times

### Requirement: Booking Cancellation
`cancel <bookingId>` SHALL mark an active booking as cancelled and free all its seats immediately, printing
`Booking {ID} cancelled. Seats released: {list}.`. There is no identity check. Cancelling an already-cancelled
booking SHALL print `Error: Booking {ID} is already cancelled.`. An unknown booking SHALL print
`Error: Booking '{token}' not found.`.

#### Scenario: Cancel frees seats
- **GIVEN** B1 holds A1 and A2 of S1
- **WHEN** the line is `cancel b1`
- **THEN** the output is `Booking B1 cancelled. Seats released: A1, A2.`
- **AND** A1 and A2 are available in S1

#### Scenario: Cancel twice
- **GIVEN** B1 is cancelled
- **WHEN** the line is `cancel B1`
- **THEN** the output is `Error: Booking B1 is already cancelled.`

### Requirement: Booking Lookup
`booking <bookingId>` SHALL print any booking, active or cancelled, as exactly five lines:
```
Booking {ID}
Status: {Active|Cancelled}
Customer: {name}
Showing: {showingID}, {showing summary}
Seats: {list}
```
For a cancelled booking, `Seats` lists the seats it held. An unknown booking SHALL print
`Error: Booking '{token}' not found.`.

#### Scenario: Show cancelled booking
- **GIVEN** B1 (Alice Tan, S1, A1 and A2) was cancelled
- **WHEN** the line is `booking B1`
- **THEN** the output is:
```
Booking B1
Status: Cancelled
Customer: Alice Tan
Showing: S1, Inception, 2026-12-01 19:00 to 2026-12-01 21:28 SGT
Seats: A1, A2
```

### Requirement: Booking Listing
`bookings <showingId>` SHALL print one line per **active** booking of the showing, in ascending identifier-number
order, formatted `{ID} | {name} | {list}`. When there are none it SHALL print `No active bookings for {showingID}.`
An unknown showing SHALL print `Error: Showing '{token}' not found.`.

#### Scenario: List active bookings
- **GIVEN** in S1, B1 (Alice Tan, A1 A2) is active, B2 is cancelled, and B3 (Bob, C5) is active
- **WHEN** the line is `bookings S1`
- **THEN** the output is:
```
B1 | Alice Tan | A1, A2
B3 | Bob | C5
```

#### Scenario: No active bookings
- **GIVEN** S1 has no active bookings
- **WHEN** the line is `bookings s1`
- **THEN** the output is `No active bookings for S1.`
