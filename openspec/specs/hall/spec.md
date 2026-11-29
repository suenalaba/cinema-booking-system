# hall Specification

## Purpose
Hall dimensions, reconfiguration, lock.

## Requirements

### Requirement: Hall Configuration
The system SHALL let the operator configure the single rectangular hall with `hall <rows> <seatsPerRow>`. Rows SHALL be
a whole number from 1 to 26 and seats per row a whole number from 1 to 30. Rows are lettered `A` (nearest the screen)
onward, and seats in a row are numbered from 1 (leftmost when facing the screen). Checks SHALL run in this order:
rows, then seats per row, then the lock (Hall Lock After Scheduling). On success the system SHALL print
`Hall configured: {R} {rowWord} x {S} {seatWord} ({R×S} {totalWord}).`, with every number in decimal without
leading zeros (Text Conventions). Each noun SHALL be singular (`row`, `seat`)
when its number is 1, and plural (`rows`, `seats`) otherwise.

#### Scenario: Configure hall
- **WHEN** the line is `hall 3 5`
- **THEN** the output is `Hall configured: 3 rows x 5 seats (15 seats).`

#### Scenario: Singular nouns
- **WHEN** the line is `hall 1 1`
- **THEN** the output is `Hall configured: 1 row x 1 seat (1 seat).`

#### Scenario: Rows out of range
- **WHEN** the line is `hall 27 5`
- **THEN** the output is `Error: Rows must be a whole number from 1 to 26.`

#### Scenario: Rows checked before seats
- **WHEN** the line is `hall x y`
- **THEN** the output is `Error: Rows must be a whole number from 1 to 26.`

#### Scenario: Seats per row out of range
- **WHEN** the line is `hall 5 0`
- **THEN** the output is `Error: Seats per row must be a whole number from 1 to 30.`

### Requirement: Hall Reconfiguration
The system SHALL allow `hall` to succeed any number of times while no showing exists. Each success replaces the
previous dimensions.

#### Scenario: Reconfigure before showings
- **GIVEN** `hall 3 5` succeeded and no showings exist
- **WHEN** the line is `hall 10 20`
- **THEN** the output is `Hall configured: 10 rows x 20 seats (200 seats).`

### Requirement: Hall Lock After Scheduling
Once at least one showing exists, the system SHALL reject every `hall` command whose arguments are valid with
`Error: The hall cannot be changed after showings have been added.` and leave the dimensions unchanged.

#### Scenario: Hall locked
- **GIVEN** a showing exists
- **WHEN** the line is `hall 4 4`
- **THEN** the output is `Error: The hall cannot be changed after showings have been added.`

### Requirement: Hall Required For Scheduling
Before any `hall` command has succeeded, the system SHALL have no hall. Only `add-showing` depends on the hall (see
showings/Showing Scheduling). Every other command SHALL work without a hall.

#### Scenario: Movies without hall
- **GIVEN** no hall is configured
- **WHEN** the line is `add-movie Up 96`
- **THEN** the output is `Movie M1 added: Up (96 min).`
