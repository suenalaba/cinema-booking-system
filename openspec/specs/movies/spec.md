# movies Specification

## Purpose
Adding and listing movies, unique titles.

## Requirements

### Requirement: Movie Creation
The system SHALL let the operator add a movie with `add-movie <title> <minutes>`. The title value SHALL have its
leading and trailing whitespace removed. It is then valid only if it is 1 to 100 characters long and every character
is printable ASCII (U+0020 to U+007E). Minutes SHALL be a whole number from 1 to 600. Checks SHALL run in this order:
title, then minutes, then uniqueness (Unique Movie Titles). On success the system SHALL print
`Movie {ID} added: {title} ({minutes} min).`, with the trimmed title and the minutes printed as a decimal number
without leading zeros.

(Tokenisation means a title can never contain `"`.)

Errors:
- invalid title: `Error: Title must be 1 to 100 printable ASCII characters.`
- invalid minutes: `Error: Duration must be a whole number of minutes from 1 to 600.`

#### Scenario: Add movie with quoted title
- **WHEN** the line is `add-movie "  The Matrix " 0136`
- **THEN** the output is `Movie M1 added: The Matrix (136 min).`

#### Scenario: Whitespace-only title
- **WHEN** the line is `add-movie "   " 90`
- **THEN** the output is `Error: Title must be 1 to 100 printable ASCII characters.`

#### Scenario: Non-ASCII title rejected
- **WHEN** the line is `add-movie Ébène 90`
- **THEN** the output is `Error: Title must be 1 to 100 printable ASCII characters.`

#### Scenario: Title checked before duration
- **WHEN** the line is `add-movie "" 0`
- **THEN** the output is `Error: Title must be 1 to 100 printable ASCII characters.`

#### Scenario: Duration out of range
- **WHEN** the line is `add-movie Up 601`
- **THEN** the output is `Error: Duration must be a whole number of minutes from 1 to 600.`

### Requirement: Unique Movie Titles
The system SHALL reject a movie whose trimmed title equals an existing movie's title case-insensitively (ASCII letters
only). It SHALL print `Error: A movie titled '{existingTitle}' already exists ({existingID}).`, where
`existingTitle` is the stored title of the existing movie. Uniqueness is checked only after title and duration are
valid.

#### Scenario: Case-insensitive duplicate
- **GIVEN** `add-movie Dune 155` created M1
- **WHEN** the line is `add-movie dune 166`
- **THEN** the output is `Error: A movie titled 'Dune' already exists (M1).`

#### Scenario: Duration checked before duplicate
- **GIVEN** movie `Dune` exists
- **WHEN** the line is `add-movie dune 0`
- **THEN** the output is `Error: Duration must be a whole number of minutes from 1 to 600.`

### Requirement: Movie Identifiers
The system SHALL assign movie identifiers `M1`, `M2`, … in order of successful creation. A failed command SHALL NOT
consume an identifier.

#### Scenario: Failed add does not consume an ID
- **GIVEN** `add-movie Up 96` created M1
- **WHEN** the lines are `add-movie Up 96` then `add-movie Heat 170`
- **THEN** the second line prints `Movie M2 added: Heat (170 min).`

### Requirement: Movie Listing
The `movies` command SHALL print one line per movie in ascending identifier-number order, formatted
`{ID} | {title} | {minutes} min`. When no movies exist it SHALL print `No movies.`.

#### Scenario: List movies
- **GIVEN** M1 `Inception` (148) and M2 `Up` (96) exist
- **WHEN** the line is `movies`
- **THEN** the output is:
```
M1 | Inception | 148 min
M2 | Up | 96 min
```
