# console-session Specification

## Purpose
Run modes (interactive and file), input decoding, prompt, tokenising, dispatch, output format, help, exit codes, error containment.

## Requirements

### Requirement: Text Conventions
The following terms SHALL have these exact meanings in every specification of this system:
- **Whitespace** is exactly U+0020 SPACE and U+0009 TAB. No other character (e.g. U+000B, U+000C, U+00A0) is
  whitespace.
- **Trimming** removes leading and trailing whitespace only.
- **ASCII letter** means `A`-`Z` or `a`-`z`. **ASCII digit** means `0`-`9`. Patterns written as regular expressions
  match ASCII characters only, and `$` matches only at the very end of the token.
- **Case-insensitive** comparison folds only ASCII letters (`A`-`Z` equals `a`-`z`). Every other character, including
  lookalikes such as U+0131, U+017F and U+212A, is compared by code point.
- **Printable ASCII** means U+0020 to U+007E inclusive.
- **Length** of a text is its number of characters. Text whose length matters is always restricted to printable
  ASCII, so the count is the same in every encoding.
- Numbers in arguments are compared by mathematical value, with no overflow (arbitrary precision).
- Numbers in output are decimal without leading zeros, except in date-times.

#### Scenario: Non-ASCII lookalike is not folded
- **WHEN** the line is `exıt` (with U+0131 DOTLESS I)
- **THEN** the output is `Error: Unknown command 'exıt'. Type 'help' for a list of commands.`

#### Scenario: Vertical tab is not whitespace
- **WHEN** the line is `movies` followed by U+000B
- **THEN** the output is `Error: Unknown command 'movies` + U+000B + `'. Type 'help' for a list of commands.`

### Requirement: Runtime Environment
The system SHALL be a console program with no graphical or web user interface. At runtime it SHALL NOT require
network connectivity, any server process (e.g. a database, message broker or cache server), or any third-party
service. It SHALL keep all state in the memory of its own process, and that state SHALL NOT persist after the program
exits. It SHALL NOT use any external resource other than standard input, standard output, standard error and, in
file mode, the named file. The language runtime and its standard library are not external resources.

#### Scenario: Runs offline
- **GIVEN** the machine has no network connectivity
- **WHEN** the program is run with the input of `conformance/cases/001-golden/input.txt` redirected to standard input
- **THEN** standard output and the exit code equal `conformance/cases/001-golden/expected-stdout.txt` and `1`

#### Scenario: State is not persisted
- **GIVEN** a previous run executed `hall 3 5`, `add-movie Up 96` and `add-showing M1 2026-12-01 10:00`, then exited
- **WHEN** a new run executes `showings`
- **THEN** the output after the banner is `No showings.`

### Requirement: Run Modes
The system SHALL let the user choose one of two run modes with command-line arguments:
- **Interactive mode** is selected by giving no arguments. Commands are read from standard input. If standard input is
  an interactive terminal, a prompt is shown (Interactive Prompt). Standard input may also be redirected from a file
  or pipe.
- **File mode** is selected by giving exactly two arguments: `--file` (exact, case-sensitive) followed by a file path.
  Any second argument, including an empty string and `-`, is taken literally as a path.
  Commands are read from that file, and standard input SHALL NOT be read. No prompt is shown. The file's bytes are
  decoded and split into lines exactly as defined in Input Decoding And Line Splitting. For the same command bytes,
  standard output and the exit code in file mode SHALL be identical to interactive mode with standard input
  redirected from that file.

In both modes, once the command source is open, the system SHALL write the banner line `Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands.` to standard output
before reading any command.

Any other argument list SHALL produce only the line
`Error: Invalid command-line arguments. Run with no arguments for interactive mode, or with --file <path> for file mode.`
on standard output, without the banner and without reading any input, and the exit code SHALL be `2`.

In file mode, if the file cannot be opened for reading (it is missing, unreadable, or a directory), the system SHALL
write only the line `Error: Cannot read file '{path}'.` with the path exactly as given, without the banner, and the
exit code SHALL be `2`. Output is byte-exact only for paths of printable ASCII; how other paths are displayed is
platform-defined.

#### Scenario: Banner is printed first
- **WHEN** the program starts with no arguments and empty standard input
- **THEN** standard output is exactly `Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands.\n`
- **AND** the exit code is `0`

#### Scenario: File mode runs a script
- **GIVEN** a file `script.txt` containing `movies\nexit\n`
- **WHEN** the program is started with the arguments `--file script.txt`
- **THEN** standard output is `Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands.\nNo movies.\nGoodbye.\n` and the exit code is `0`
- **AND** standard input is not read

#### Scenario: File mode equals redirected input
- **GIVEN** any file `f`
- **WHEN** the program is run as `--file f`, and separately with no arguments and standard input redirected from `f`
- **THEN** both runs produce identical standard output and exit codes

#### Scenario: File mode from a terminal shows no prompt
- **GIVEN** standard input is an interactive terminal and `script.txt` contains `movies\n`
- **WHEN** the program is started with the arguments `--file script.txt`
- **THEN** standard output is `Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands.\nNo movies.\n`, with no `> ` anywhere
- **AND** the session ends at the end of the file without reading standard input, with exit code `0`

#### Scenario: Missing file
- **WHEN** the program is started with the arguments `--file missing.txt` and no such file exists
- **THEN** standard output is exactly `Error: Cannot read file 'missing.txt'.\n` and the exit code is `2`

#### Scenario: Invalid arguments
- **WHEN** the program is started with the single argument `setup.txt`
- **THEN** standard output is exactly `Error: Invalid command-line arguments. Run with no arguments for interactive mode, or with --file <path> for file mode.\n`
- **AND** the exit code is `2`

#### Scenario: Option is case-sensitive
- **WHEN** the program is started with the arguments `--FILE script.txt`
- **THEN** the invalid-arguments error is printed and the exit code is `2`

### Requirement: Input Decoding And Line Splitting
The system SHALL read the command source (standard input, or the file in file mode) as bytes and decode them as
UTF-8. Invalid byte sequences SHALL be replaced
by U+FFFD using the "substitution of maximal subparts" practice of the Unicode Standard (chapter 3), which is also
the WHATWG Encoding Standard's UTF-8 decoder behaviour: each maximal subpart of an ill-formed sequence becomes one
U+FFFD. A U+FEFF at the very start of the command source (bytes `EF BB BF`) SHALL be discarded. No other byte order mark or encoding
detection SHALL take place: for example, leading bytes `FF FE` are two invalid bytes, not a UTF-16 marker. Lines SHALL be terminated by U+000A only. One
U+000D immediately before a U+000A, or at the end of the input, SHALL be removed. Any other U+000D is an ordinary
character. A final line without a terminator SHALL be processed like any other line.

This byte-exact contract applies whenever the command source and standard output are files or pipes. When they are an
interactive terminal, implementations SHALL configure terminal input and output as UTF-8 where the platform allows.
The terminal's own text conversion and its end-of-input key (e.g. Ctrl-D on POSIX, Ctrl-Z then Enter on Windows) are
platform-defined and outside the byte-exact contract.

#### Scenario: CRLF line endings and BOM
- **WHEN** the input bytes are `EF BB BF` followed by `movies\r\nexit\r\n`
- **THEN** the output after the banner is `No movies.\nGoodbye.\n`

#### Scenario: UTF-16 byte order mark is not detected
- **WHEN** the input bytes are `FF FE` followed by `movies\n`
- **THEN** the output after the banner is `Error: Unknown command '\uFFFD\uFFFDmovies'. Type 'help' for a list of commands.\n`

#### Scenario: Last line without newline
- **WHEN** the input is `movies` with no trailing newline
- **THEN** the output after the banner is `No movies.\n` and the exit code is `0`

### Requirement: Interactive Prompt
Standard input SHALL be considered an **interactive terminal** if and only if:
- on POSIX systems, `isatty(0)` is true;
- on Windows, standard input is a console handle (a console-mode query on it succeeds).

A file, a pipe or the null device is never a terminal. The system SHALL write the prompt `> ` (U+003E U+0020, no line
terminator) before reading each line if and only if the system is in interactive mode and standard input is an
interactive terminal. It SHALL NOT echo
input. When input ends, it SHALL write nothing further, not even a line terminator after a pending prompt.

#### Scenario: Redirected input has no prompt
- **WHEN** the input is redirected from a file containing `movies\n`
- **THEN** standard output is `Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands.\nNo movies.\n`

#### Scenario: Terminal input shows prompt
- **GIVEN** standard input is a terminal
- **WHEN** the user types `movies` and Enter, then ends input
- **THEN** standard output is `Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands.\n> No movies.\n> `

### Requirement: Incremental Processing
The system SHALL execute each line as soon as that line is complete, without waiting for further input or for the end
of input. It SHALL have written out (flushed) all output produced so far, including any prompt, before it waits to
read the next line.

#### Scenario: Response appears before the next line is typed
- **GIVEN** standard input is a pipe kept open by another process
- **WHEN** that process writes `movies\n` and then waits without closing the pipe
- **THEN** `No movies.\n` appears on standard output while the program is still waiting for more input

### Requirement: Blank And Comment Lines
The system SHALL ignore, without output, any line that is empty or consists only of whitespace, and any line whose
first non-whitespace character is `#`.

#### Scenario: Ignored lines
- **WHEN** the input lines are `` (empty), `   \t`, `# a comment`, `   #indented comment`
- **THEN** nothing is written after the banner and the exit code is `0`

### Requirement: Tokenisation
The system SHALL split each non-ignored line into tokens as follows:
1. Leading and trailing whitespace of the line is ignored, and tokens are separated by one or more whitespace
   characters.
2. A token that begins with `"` is a quoted token. It extends to the next `"`, and its value is the text between the
   quotes, unchanged (it may contain whitespace, and may be empty).
3. The closing `"` MUST be followed by whitespace or the end of the line.
4. A `"` that is not opening or closing a quoted token is an error.
5. A quoted token without a closing `"` is an error.

Every tokenisation error SHALL produce `Error: Unterminated or malformed quoted text.` and the line SHALL NOT be
executed.

#### Scenario: Quoted token with spaces
- **WHEN** the line is `add-movie   "  The Matrix "   136`
- **THEN** the tokens are `add-movie`, `  The Matrix `, `136`

#### Scenario: Unterminated quote
- **WHEN** the line is `add-movie "Up 96`
- **THEN** the output is `Error: Unterminated or malformed quoted text.`

#### Scenario: Quote inside an unquoted token
- **WHEN** the line is `add-movie Up"s 96`
- **THEN** the output is `Error: Unterminated or malformed quoted text.`

#### Scenario: Text immediately after closing quote
- **WHEN** the line is `add-movie "Up"x 96`
- **THEN** the output is `Error: Unterminated or malformed quoted text.`

### Requirement: Command Dispatch
The first token SHALL be the command keyword, matched case-insensitively against: `hall`, `add-movie`, `movies`,
`add-showing`, `showings`, `seats`, `book`, `cancel`, `booking`, `bookings`, `help`, `exit`. An unmatched keyword SHALL
produce `Error: Unknown command '{keyword}'. Type 'help' for a list of commands.` Each command SHALL require exactly
the number of arguments given in its usage string below, except `book`, which requires at least 3. A wrong argument
count SHALL produce `Error: Usage: {usage}`. Argument checks specific to a command run only after the count check
passes.

Usage strings (exact):

| Keyword | Usage |
|---|---|
| hall | `hall <rows> <seatsPerRow>` |
| add-movie | `add-movie <title> <minutes>` |
| movies | `movies` |
| add-showing | `add-showing <movieId> <yyyy-MM-dd> <HH:mm>` |
| showings | `showings` |
| seats | `seats <showingId>` |
| book | `book <showingId> <name> <seat> [<seat> ...]` |
| cancel | `cancel <bookingId>` |
| booking | `booking <bookingId>` |
| bookings | `bookings <showingId>` |
| help | `help` |
| exit | `exit` |

#### Scenario: Keyword is case-insensitive
- **WHEN** the line is `MoViEs` and no movies exist
- **THEN** the output is `No movies.`

#### Scenario: Unknown command
- **WHEN** the line is `Delete S1`
- **THEN** the output is `Error: Unknown command 'Delete'. Type 'help' for a list of commands.`

#### Scenario: Empty quoted keyword
- **WHEN** the line is `""`
- **THEN** the output is `Error: Unknown command ''. Type 'help' for a list of commands.`

#### Scenario: Wrong argument count
- **WHEN** the line is `exit now`
- **THEN** the output is `Error: Usage: exit` and the session continues

#### Scenario: Book needs three arguments
- **WHEN** the line is `book S1 Bob`
- **THEN** the output is `Error: Usage: book <showingId> <name> <seat> [<seat> ...]`

### Requirement: Echoed Tokens
Wherever an error message echoes a user-supplied token (`{keyword}`, `{token}`), the system SHALL echo the token's
value after quote removal, raw and character for character, with no case change and no escaping. In particular it
SHALL include any non-ASCII characters, control characters (e.g. U+000D, U+001B) and U+FFFD replacement characters,
encoded as UTF-8. This raw echo takes precedence over the Output Format rule on control sequences.

#### Scenario: Echo of a quoted token
- **WHEN** the line is `seats "s 1"`
- **THEN** the output is `Error: Showing 's 1' not found.`

### Requirement: Entity Identifier Syntax
Movies, showings and bookings SHALL have identifiers of the form prefix letter plus a positive decimal number without
leading zeros: `M` for movies, `S` for showings, `B` for bookings. On input, an identifier token SHALL match the
pattern `^[Pp][1-9][0-9]*$`, where `P` is the expected prefix and the digits are ASCII. It SHALL then be compared by
numeric value. A token that does not match, or that names no existing entity, SHALL be reported as not found by the
relevant command. Identifiers SHALL always be displayed in uppercase canonical form, e.g. `S12`.

#### Scenario: Lowercase identifier accepted
- **GIVEN** showing S1 exists
- **WHEN** the line is `seats s1`
- **THEN** the seat map of S1 is printed

#### Scenario: Leading zero is not an identifier
- **GIVEN** showing S1 exists
- **WHEN** the line is `seats S01`
- **THEN** the output is `Error: Showing 'S01' not found.`

#### Scenario: Huge number does not overflow
- **WHEN** the line is `booking B99999999999999999999999`
- **THEN** the output is `Error: Booking 'B99999999999999999999999' not found.`

### Requirement: Whole Number Arguments
A whole-number argument SHALL be valid only if it matches `^[0-9]+$` (ASCII digits, leading zeros allowed) and its
mathematical value lies in the command's allowed range. Otherwise the command's range error for that argument SHALL
be produced. There is no overflow: arbitrarily long digit strings are simply out of range.

#### Scenario: Leading zeros allowed
- **WHEN** the line is `hall 003 05` with no showings
- **THEN** the output is `Hall configured: 3 rows x 5 seats (15 seats).`

#### Scenario: Very large number
- **WHEN** the line is `hall 99999999999999999999 5`
- **THEN** the output is `Error: Rows must be a whole number from 1 to 26.`

### Requirement: Output Format
The system SHALL write all output, including error messages, to standard output (the only exception is the fatal
notice on standard error defined in Session End And Exit Code), encoded as UTF-8 without a byte
order mark. Every output line SHALL end with U+000A only. No output line SHALL end with whitespace, except the
prompt. Text generated by the system SHALL contain no colour or other terminal control sequences. Echoed tokens are
written raw (see Echoed Tokens). Every error SHALL be a single line beginning
with `Error: `. Date-times SHALL be displayed as `yyyy-MM-dd HH:mm` (4-digit year, 2-digit month, day, 24-hour hour,
minute, zero-padded).

#### Scenario: Errors go to standard output
- **WHEN** the line is `nope`
- **THEN** the error line appears on standard output and nothing is written to standard error

### Requirement: Help
The `help` command SHALL print `Available commands:` followed by one line per command, in the order of the usage
table in Command Dispatch. Each line SHALL consist of two spaces, the usage string right-padded with spaces to 46
characters, then the description:

| Keyword | Description |
|---|---|
| hall | `Configure the hall (rows 1-26, seats per row 1-30).` |
| add-movie | `Add a movie (title 1-100 characters, duration 1-600 minutes).` |
| movies | `List all movies.` |
| add-showing | `Schedule a showing of a movie (date and time in SGT).` |
| showings | `List all showings.` |
| seats | `Show the seat map of a showing.` |
| book | `Book one or more seats, e.g. book S1 "Jane Doe" A1 A2.` |
| cancel | `Cancel a booking and release its seats.` |
| booking | `Show a booking.` |
| bookings | `List the active bookings of a showing.` |
| help | `Show this help.` |
| exit | `Exit the application.` |

#### Scenario: Help output
- **WHEN** the line is `help`
- **THEN** the output is exactly the content of `conformance/cases/002-session/expected-stdout.txt` lines 2–14

### Requirement: Session End And Exit Code
The `exit` command SHALL print `Goodbye.` and end the session. The end of input SHALL end the session without further
output. A failed command SHALL NOT end the session. The exit code SHALL be:
- `0` if no line in the session produced an error line;
- `1` if at least one line produced an error line;
- `2` for invalid command-line arguments, an unreadable file (see Run Modes), or a fatal failure.

A **fatal failure** is a failure to read the command source after it was opened, or any other failure outside the processing of a single
command. On a fatal failure the system SHALL attempt to write `Fatal error.` followed by U+000A to standard error, and
SHALL exit with code `2`. Behaviour when a standard stream is closed when the program starts (no valid standard input,
standard output or standard error), when standard output cannot be written (e.g. a closed pipe), and on an interrupt
signal (Ctrl-C, SIGINT), is platform-defined and outside this contract.

#### Scenario: Input read failure is fatal
- **GIVEN** reading the command source (standard input, or the opened file in file mode) fails with an I/O error after
  the banner was written
- **WHEN** the system tries to read the next line
- **THEN** standard error receives `Fatal error.\n` and the exit code is `2`

#### Scenario: Errors set exit code 1
- **WHEN** the input lines are `nope` then `exit`
- **THEN** the output after the banner is `Error: Unknown command 'nope'. Type 'help' for a list of commands.\nGoodbye.\n`
- **AND** the exit code is `1`

#### Scenario: End of input without exit
- **WHEN** the input is `movies\n` with no `exit`
- **THEN** the output after the banner is `No movies.\n` and the exit code is `0`

#### Scenario: Lines after exit are not read
- **WHEN** the input lines are `exit` then `nope`
- **THEN** the output after the banner is `Goodbye.\n` and the exit code is `0`

### Requirement: Unexpected Error Containment
If processing a command fails for any reason that is neither a specified error nor a fatal failure, the system SHALL
print `Error: An unexpected error occurred.`, count it as an error for the exit code, and continue the session. Every
state change is atomic, so such a failure SHALL leave each operation either fully applied or not applied at all,
never partially applied.

#### Scenario: Internal fault is contained
- **GIVEN** an implementation-provided test hook makes the next command fail internally
- **WHEN** the line is `movies` followed by `exit`
- **THEN** the output after the banner is `Error: An unexpected error occurred.\nGoodbye.\n` and the exit code is `1`
