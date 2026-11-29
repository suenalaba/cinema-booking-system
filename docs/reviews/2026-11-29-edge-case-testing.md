# Edge-case testing: Cinema Seat Booking CLI (2026-11-29)

- **Tester:** independent sub-agent, no prior involvement in the project.
- **Subject:** the built binary `src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll`, run with `dotnet`
  with stdin redirected, piped, from a pseudo-terminal, and with `--file`. The program was not rebuilt.
- **Normative basis:** `openspec/specs/{console-session,hall,movies,showings,seat-map,booking}/spec.md`, with
  `docs/requirements.md` §5 (A-01 to A-27) for context. The probes focus on what `conformance/cases/001` to `029`
  do not cover.
- **Method:** every expected stdout and exit code was derived from the spec text first and written into the probe
  harness as literal strings or spec-formula helpers (for example the seat-map formula `W = 1 + 3·S` and the
  `SCREEN` indent `max(0, floor((W-6)/2))`, the singular and plural rule, the `help` padding to 46). Only then was the
  binary run. Each probe compares the **whole** stdout byte for byte (banner included), requires stderr to be empty
  (except I08, where `Fatal error.\n` is the expected stderr), and compares the exit code. The harness was checked
  with two deliberately wrong canary expectations, which it reported as FAIL.
- **Artefacts (outside the repo):** `/private/tmp/claude-501/edge/probes.py` (311 table probes),
  `/private/tmp/claude-501/edge/special.py` (18 TTY, pipe, fatal-error, equivalence and environment probes),
  `/private/tmp/claude-501/edge/stress.py` (5 stress probes), and `/private/tmp/claude-501/edge/results.json`.

## Summary

| Group | Probes | PASS | FAIL |
|---|---|---|---|
| Numbers (hall, duration) | 40 | 40 | 0 |
| Movies (titles, quoting, uniqueness) | 29 | 29 | 0 |
| Session and input (decoding, lines, tokens, dispatch, arg counts, exit codes) | 95 | 95 | 0 |
| Hall and seat map | 14 | 14 | 0 |
| Showings (dates, ranges, overlap, listing) | 57 | 57 | 0 |
| Booking (seats, validation order, cancel, lookup, listing) | 53 | 53 | 0 |
| Run modes (`--file`, arguments) | 23 | 23 | 0 |
| Special: TTY prompt, incremental flush, fatal error, file/stdin/pipe equivalence, symlink, FIFO, TZ and locale | 18 | 18 | 0 |
| Stress | 5 | 5 | 0 |
| **Total** | **334** | **334** | **0** |

(Group counts include the `X` probes, which are counted under their own area.)

No probe produced output that differs from the specification. The only observations are about performance under
load, which the spec does not constrain (F-01), and spec-level gaps (section "Spec silent or ambiguous").

## Probe table: deterministic probes (`probes.py`)

"Input" shows the last non-blank command line, or the raw bytes (`\xNN`) for encoding probes. Probes with a `…`
prefix ran setup lines first, usually `hall R S`, `add-movie Up 96` and `add-showing M1 2026-12-01 10:00`.
"Expected" shows the last expected line. The full expected stdout, from the banner to the end, was compared byte
for byte. "byte-identical" means stdout matched exactly, stderr was empty and the exit code matched.

| ID | Area | Input (abbreviated) | Expected (from spec; requirement) | Actual | Result |
|---|---|---|---|---|---|
| N01 | numbers/hall | `hall 0 5` | `Error: Rows must be a whole number from 1 to 26.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N02 | numbers/hall | `hall 1 5` | `Hall configured: 1 row x 5 seats (5 seats).` + rc 0 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 0 | PASS |
| N03 | numbers/hall | `hall 26 30` | `Hall configured: 26 rows x 30 seats (780 seats).` + rc 0 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 0 | PASS |
| N04 | numbers/hall | `hall 27 30` | `Error: Rows must be a whole number from 1 to 26.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N05 | numbers/hall | `hall 26 31` | `Error: Seats per row must be a whole number from 1 to 30.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N06 | numbers/hall | `hall 26 0` | `Error: Seats per row must be a whole number from 1 to 30.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N07 | numbers/hall | `hall 0003 0005` | `Hall configured: 3 rows x 5 seats (15 seats).` + rc 0 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 0 | PASS |
| N08 | numbers/hall | `hall +5 5` | `Error: Rows must be a whole number from 1 to 26.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N09 | numbers/hall | `hall -0 5` | `Error: Rows must be a whole number from 1 to 26.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N10 | numbers/hall | `hall 5.0 5` | `Error: Rows must be a whole number from 1 to 26.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N11 | numbers/hall | `hall 1e1 5` | `Error: Rows must be a whole number from 1 to 26.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N12 | numbers/hall | `hall \uff15 5` | `Error: Rows must be a whole number from 1 to 26.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N13 | numbers/hall | `hall 10000000000000000000000000000000000000000 5` | `Error: Rows must be a whole number from 1 to 26.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N14 | numbers/hall | `hall "" 5` | `Error: Rows must be a whole number from 1 to 26.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N15 | numbers/hall | `hall "5" "5"` | `Hall configured: 5 rows x 5 seats (25 seats).` + rc 0 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 0 | PASS |
| N16 | numbers/hall | `hall 5 -1` | `Error: Seats per row must be a whole number from 1 to 30.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N17 | numbers/hall | `hall 000000000000000000000000000000000000000000000000005 5` | `Hall configured: 5 rows x 5 seats (25 seats).` + rc 0 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 0 | PASS |
| N18 | numbers/hall | `hall 1 30` | `Hall configured: 1 row x 30 seats (30 seats).` + rc 0 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 0 | PASS |
| N19 | numbers/hall | `hall 2 1` | `Hall configured: 2 rows x 1 seat (2 seats).` + rc 0 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 0 | PASS |
| N20 | numbers/hall | `hall 1 2` | `Hall configured: 1 row x 2 seats (2 seats).` + rc 0 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 0 | PASS |
| N21 | numbers/hall | `hall 0 0` | `Error: Rows must be a whole number from 1 to 26.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N22 | numbers/hall | `hall 27 x` | `Error: Rows must be a whole number from 1 to 26.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N23 | numbers/hall | `hall 5 x` | `Error: Seats per row must be a whole number from 1 to 30.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N24 | numbers/hall | `hall "5 " 5` | `Error: Rows must be a whole number from 1 to 26.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N25 | numbers/hall | `hall 5 30` | `Hall configured: 5 rows x 30 seats (150 seats).` + rc 0 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 0 | PASS |
| N26 | numbers/hall | `hall 5 0x1E` | `Error: Seats per row must be a whole number from 1 to 30.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N27 | numbers/hall | `hall 5 999999999999999999999999999999999999999999999999999999999999999…` | `Error: Seats per row must be a whole number from 1 to 30.` + rc 1 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| N28 | numbers/hall | `hall 26 1` | `Hall configured: 26 rows x 1 seat (26 seats).` + rc 0 (hall/Hall Configuration; session/Whole Number Arguments) | byte-identical, rc 0 | PASS |
| D01 | numbers/duration | `add-movie A 0` | `Error: Duration must be a whole number of minutes from 1 to 600.` + rc 1 (movies/Movie Creation; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| D02 | numbers/duration | `add-movie A 1` | `Movie M1 added: A (1 min).` + rc 0 (movies/Movie Creation; session/Whole Number Arguments) | byte-identical, rc 0 | PASS |
| D03 | numbers/duration | `add-movie A 600` | `Movie M1 added: A (600 min).` + rc 0 (movies/Movie Creation; session/Whole Number Arguments) | byte-identical, rc 0 | PASS |
| D04 | numbers/duration | `add-movie A 601` | `Error: Duration must be a whole number of minutes from 1 to 600.` + rc 1 (movies/Movie Creation; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| D05 | numbers/duration | `add-movie A 0600` | `Movie M1 added: A (600 min).` + rc 0 (movies/Movie Creation; session/Whole Number Arguments) | byte-identical, rc 0 | PASS |
| D06 | numbers/duration | `add-movie A 10000000000000000000000000000000000000000` | `Error: Duration must be a whole number of minutes from 1 to 600.` + rc 1 (movies/Movie Creation; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| D07 | numbers/duration | `add-movie A ""` | `Error: Duration must be a whole number of minutes from 1 to 600.` + rc 1 (movies/Movie Creation; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| D08 | numbers/duration | `add-movie A \uff19\uff10` | `Error: Duration must be a whole number of minutes from 1 to 600.` + rc 1 (movies/Movie Creation; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| D09 | numbers/duration | `add-movie A 90.5` | `Error: Duration must be a whole number of minutes from 1 to 600.` + rc 1 (movies/Movie Creation; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| D10 | numbers/duration | `add-movie A -0` | `Error: Duration must be a whole number of minutes from 1 to 600.` + rc 1 (movies/Movie Creation; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| D11 | numbers/duration | `add-movie A 000000000000000000000000000000001` | `Movie M1 added: A (1 min).` + rc 0 (movies/Movie Creation; session/Whole Number Arguments) | byte-identical, rc 0 | PASS |
| D12 | numbers/duration | `add-movie A 9e1` | `Error: Duration must be a whole number of minutes from 1 to 600.` + rc 1 (movies/Movie Creation; session/Whole Number Arguments) | byte-identical, rc 1 | PASS |
| T01 | movies | `add-movie x 5` | `Movie M1 added: x (5 min).` + rc 0 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 0 | PASS |
| T02 | movies | `\u2026 movies` | `M1 \| !Q#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_'abcdefghi…` + rc 0 - 100-char title of all printable ASCII except quote (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 0 | PASS |
| T03 | movies | `add-movie "!Q#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[…` | `Error: Title must be 1 to 100 printable ASCII characters.` + rc 1 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T04 | movies | `add-movie " \t!Q#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWX…` | `Movie M1 added: !Q#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_…` + rc 0 - padded 100-char title, trimmed (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 0 | PASS |
| T05 | movies | `add-movie "A\tB" 5` | `Error: Title must be 1 to 100 printable ASCII characters.` + rc 1 - inner tab is not printable ASCII (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T06 | movies | `add-movie "\tUp" 5` | `Movie M1 added: Up (5 min).` + rc 0 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 0 | PASS |
| T07 | movies | `add-movie "" 90` | `Error: Title must be 1 to 100 printable ASCII characters.` + rc 1 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T08 | movies | `add-movie "Up 96` | `Error: Unterminated or malformed quoted text.` + rc 1 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T09 | movies | `add-movie "Up""Down" 90` | `Error: Unterminated or malformed quoted text.` + rc 1 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T10 | movies | `add-movie Up" 90` | `Error: Unterminated or malformed quoted text.` + rc 1 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T11 | movies | `add-movie "Up" "90"` | `Movie M1 added: Up (90 min).` + rc 0 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 0 | PASS |
| T12 | movies | `add-movie Caf\xe9 90` | `Error: Title must be 1 to 100 printable ASCII characters.` + rc 1 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T13 | movies | `\u2026 add-movie DUNE 155` | `Error: A movie titled 'Dune' already exists (M1).` + rc 1 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T14 | movies | `\u2026 add-movie "dUNE " 100` | `Error: A movie titled 'Dune' already exists (M1).` + rc 1 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T15 | movies | `\u2026 add-movie "Du  ne" 1` | `Movie M2 added: Du  ne (1 min).` + rc 0 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 0 | PASS |
| T16 | movies | `add-movie Up 96 extra` | `Error: Usage: add-movie <title> <minutes>` + rc 1 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T17 | movies | `add-movie Up` | `Error: Usage: add-movie <title> <minutes>` + rc 1 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T18 | movies | `add-movie !~#$%'' 5` | `Movie M1 added: !~#$%'' (5 min).` + rc 0 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 0 | PASS |
| T19 | movies | `add-movie #hash 5` | `Movie M1 added: #hash (5 min).` + rc 0 - # not first non-ws char of line (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 0 | PASS |
| T20 | movies | `add-movie A\x7fB 5` | `Error: Title must be 1 to 100 printable ASCII characters.` + rc 1 - DEL char (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T21 | movies | `\u2026 add-movie "IT'S" 9` | `Error: A movie titled 'It's' already exists (M1).` + rc 1 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T22 | movies | `\u2026 add-movie Dune 155` | `Movie M1 added: Dune (155 min).` + rc 1 - failed adds do not consume IDs (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T23 | movies | `\u2026 movies` | `M3 \| C \| 3 min` + rc 0 - listing in ID order not title order (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 0 | PASS |
| T24 | movies | `add-movie "Dune" 0x10` | `Error: Duration must be a whole number of minutes from 1 to 600.` + rc 1 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T25 | movies | `\u2026 add-movie king 5` | `Movie M1 added: king (5 min).` + rc 1 - Kelvin sign title rejected (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T26 | movies | `add-movie "   x   " 5` | `Movie M1 added: x (5 min).` + rc 0 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 0 | PASS |
| T27 | movies | `\u2026 add-movie "a\tb" 5` | `Error: Title must be 1 to 100 printable ASCII characters.` + rc 1 (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T28 | movies | `add-movie Up 0 extra` | `Error: Usage: add-movie <title> <minutes>` + rc 1 - count check before value checks (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 1 | PASS |
| T29 | movies | `"add-movie" "Up" 96` | `Movie M1 added: Up (96 min).` + rc 0 - quoted keyword (movies/Movie Creation, Unique Movie Titles; session/Tokenisation) | byte-identical, rc 0 | PASS |
| S01 | session | `(empty)` | `Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of co…` + rc 0 - empty input (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S02 | session | `\u2026  \t # y ` | `Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of co…` + rc 0 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S03 | session | `  \t movies \t ` | `No movies.` + rc 0 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S04 | session | `\u2026 exit\r` | `Goodbye.` + rc 0 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S05 | session | `movies\rexit` | `Error: Unknown command 'movies\rexit'. Type 'help' for a list of commands.` + rc 1 - lone CR is ordinary char (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S06 | session | `movies\r` | `No movies.` + rc 0 - CR at end of input removed (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S07 | session | `movies\r\r` | `Error: Unknown command 'movies\r'. Type 'help' for a list of commands.` + rc 1 - only one CR removed (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S08 | session | `\u2026 movies` | `No movies.` + rc 0 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S09 | session | `\xef\xbb\xbf\xef\xbb\xbfmovies` | `Error: Unknown command '\ufeffmovies'. Type 'help' for a list of commands.` + rc 1 - second BOM is ordinary char (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S10 | session | `\u2026 \xef\xbb\xbfmovies` | `Error: Unknown command '\ufeffmovies'. Type 'help' for a list of commands.` + rc 1 - BOM not at start (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S11 | session | `\xc3(` | `Error: Unknown command '\ufffd('. Type 'help' for a list of commands.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S12 | session | `\xe2\x82movies` | `Error: Unknown command '\ufffdmovies'. Type 'help' for a list of commands.` + rc 1 - truncated 3-byte seq = 1 U+FFFD (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S13 | session | `\xf0\x80\x80\x80x` | `Error: Unknown command '\ufffd\ufffd\ufffd\ufffdx'. Type 'help' for a list of co…` + rc 1 - overlong 4-byte = 4 U+FFFD (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S14 | session | `\xed\xa0\x80x` | `Error: Unknown command '\ufffd\ufffd\ufffdx'. Type 'help' for a list of commands…` + rc 1 - surrogate = 3 U+FFFD (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S15 | session | `\xf4\x90\x80\x80x` | `Error: Unknown command '\ufffd\ufffd\ufffd\ufffdx'. Type 'help' for a list of co…` + rc 1 - > U+10FFFF = 4 U+FFFD (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S16 | session | `mov\x00ies` | `Error: Unknown command 'mov\x00ies'. Type 'help' for a list of commands.` + rc 1 - NUL byte echoed raw (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S17 | session | `add-movie aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa…` | `Error: Title must be 1 to 100 printable ASCII characters.` + rc 1 - 1 MB title (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S18 | session | `(empty)` | `No movies.` + rc 0 - 1 MB leading spaces (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S19 | session | `\u2026 ExIt` | `Goodbye.` + rc 0 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S20 | session | `foo bar` | `Error: Unknown command 'foo'. Type 'help' for a list of commands.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S21 | session | `"" movies` | `Error: Unknown command ''. Type 'help' for a list of commands.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S22 | session | `"mov ies"` | `Error: Unknown command 'mov ies'. Type 'help' for a list of commands.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S23 | session | `"movies"` | `No movies.` + rc 0 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S24.01 | session/arg-count | `hall 3` | `Error: Usage: hall <rows> <seatsPerRow>` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.02 | session/arg-count | `hall 3 5 7` | `Error: Usage: hall <rows> <seatsPerRow>` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.03 | session/arg-count | `add-movie` | `Error: Usage: add-movie <title> <minutes>` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.04 | session/arg-count | `movies x` | `Error: Usage: movies` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.05 | session/arg-count | `add-showing M1 2026-12-01` | `Error: Usage: add-showing <movieId> <yyyy-MM-dd> <HH:mm>` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.06 | session/arg-count | `add-showing M1 2026-12-01 10:00 x` | `Error: Usage: add-showing <movieId> <yyyy-MM-dd> <HH:mm>` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.07 | session/arg-count | `showings x` | `Error: Usage: showings` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.08 | session/arg-count | `seats` | `Error: Usage: seats <showingId>` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.09 | session/arg-count | `seats S1 S2` | `Error: Usage: seats <showingId>` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.10 | session/arg-count | `book S1 Bob` | `Error: Usage: book <showingId> <name> <seat> [<seat> ...]` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.11 | session/arg-count | `book` | `Error: Usage: book <showingId> <name> <seat> [<seat> ...]` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.12 | session/arg-count | `cancel` | `Error: Usage: cancel <bookingId>` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.13 | session/arg-count | `cancel B1 B2` | `Error: Usage: cancel <bookingId>` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.14 | session/arg-count | `booking` | `Error: Usage: booking <bookingId>` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.15 | session/arg-count | `booking B1 x` | `Error: Usage: booking <bookingId>` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.16 | session/arg-count | `bookings` | `Error: Usage: bookings <showingId>` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.17 | session/arg-count | `bookings S1 x` | `Error: Usage: bookings <showingId>` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.18 | session/arg-count | `help me` | `Error: Usage: help` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S24.19 | session/arg-count | `exit now` | `Error: Usage: exit` + rc 1 (session/Command Dispatch) | byte-identical, rc 1 | PASS |
| S25 | session | `\u2026 nope` | `Goodbye.` + rc 0 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S26 | session | `\u2026 exit` | `Goodbye.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S27 | session | `\u2026 movies` | `No movies.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S28 | session | `\u2026 showings` | `No showings.` + rc 0 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S29 | session | `movies # comment` | `Error: Usage: movies` + rc 1 - inline comment not supported (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S30 | session | `"` | `Error: Unterminated or malformed quoted text.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S31 | session | `""""` | `Error: Unterminated or malformed quoted text.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S32 | session | `movies ""` | `Error: Usage: movies` + rc 1 - empty quoted token counts as argument (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S33 | session | `help` | `  exit                                          Exit the application.` + rc 0 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S34 | session | `movies\x0c` | `Error: Unknown command 'movies\x0c'. Type 'help' for a list of commands.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S35 | session | `movies\xc2\xa0` | `Error: Unknown command 'movies\xa0'. Type 'help' for a list of commands.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S36 | session | `hall\t3\t\t5` | `Hall configured: 3 rows x 5 seats (15 seats).` + rc 0 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S37 | session | `\x1b[31mred` | `Error: Unknown command '\x1b[31mred'. Type 'help' for a list of commands.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S38 | session | `\u2026 garbage\x00\xff` | `Goodbye.` + rc 0 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S39 | session | `(empty)` | `Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of co…` + rc 0 - CRLF blank lines ignored (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S40 | session | `(empty)` | `Error: Unknown command '\r'. Type 'help' for a list of commands.` + rc 1 - CR not before LF is a token char (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S41 | session | `movies` | `No movies.` + rc 0 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S42 | session | `movies"` | `Error: Unterminated or malformed quoted text.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S43 | session | `seats "S1` | `Error: Unterminated or malformed quoted text.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S44 | session | `seats "S1"x` | `Error: Unterminated or malformed quoted text.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S45 | session | `seats "S1"\t` | `Error: Showing 'S1' not found.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S46 | session | `\u2026   #` | `Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of co…` + rc 0 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S47 | session | `"#" x` | `Error: Unknown command '#'. Type 'help' for a list of commands.` + rc 1 - quoted # is not a comment (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S48 | session | `\xff\xfem\x00o\x00` | `Error: Unknown command '\ufffd\ufffdm\x00o\x00'. Type 'help' for a list of comma…` + rc 1 - UTF-16LE-looking bytes (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S49 | session | `\xc0\xafx` | `Error: Unknown command '\ufffd\ufffdx'. Type 'help' for a list of commands.` + rc 1 - C0 is never valid: 2 U+FFFD (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S50 | session | `\xe0\x80\x80x` | `Error: Unknown command '\ufffd\ufffd\ufffdx'. Type 'help' for a list of commands…` + rc 1 - overlong 3-byte: 3 U+FFFD (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S51 | session | `\xf0\x9f\x98x` | `Error: Unknown command '\ufffdx'. Type 'help' for a list of commands.` + rc 1 - truncated 4-byte: 1 U+FFFD (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S52 | session | `\u2026 nope` | `Error: Unknown command 'nope'. Type 'help' for a list of commands.` + rc 1 - final error line without LF (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S53 | session | `\xef\xbb\xbf` | `Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of co…` + rc 0 - BOM only (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S54 | session | `\xef\xbbmovies` | `Error: Unknown command '\ufffdmovies'. Type 'help' for a list of commands.` + rc 1 - truncated BOM (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S55 | session | `\xef\xbb\xbf\r` | `Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of co…` + rc 0 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 0 | PASS |
| S56 | session | `\xef\xbd\x8dovies` | `Error: Unknown command '\uff4dovies'. Type 'help' for a list of commands.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S57 | session | `movies\x85` | `Error: Unknown command 'movies\ufffd'. Type 'help' for a list of commands.` + rc 1 - lone C1 byte 0x85 invalid UTF-8 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S58 | session | `movies\xe2\x80\xa8` | `Error: Unknown command 'movies\u2028'. Type 'help' for a list of commands.` + rc 1 - LINE SEPARATOR not a line break (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S59 | session | `movies\xc2\x85` | `Error: Unknown command 'movies\x85'. Type 'help' for a list of commands.` + rc 1 - NEL (U+0085, encoded) not a line break (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S60 | session | `seats ""` | `Error: Showing '' not found.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| S61 | session | `booking ""` | `Error: Booking '' not found.` + rc 1 (session/Input Decoding, Tokenisation, Dispatch, Echoed Tokens, Blank Lines, Exit Code) | byte-identical, rc 1 | PASS |
| H01 | hall | `\u2026 seats S1` | `Available: 1 of 1` + rc 0 (hall/Configuration, Reconfiguration, Lock; seat-map/Seat Map Display) | byte-identical, rc 0 | PASS |
| H02 | hall | `\u2026 seats S1` | `Available: 780 of 780` + rc 0 - 26x30 map (hall/Configuration, Reconfiguration, Lock; seat-map/Seat Map Display) | byte-identical, rc 0 | PASS |
| H03 | hall | `\u2026 seats S1` | `Available: 12 of 12` + rc 0 (hall/Configuration, Reconfiguration, Lock; seat-map/Seat Map Display) | byte-identical, rc 0 | PASS |
| H04 | hall | `\u2026 seats S1` | `Available: 15 of 15` + rc 1 (hall/Configuration, Reconfiguration, Lock; seat-map/Seat Map Display) | byte-identical, rc 1 | PASS |
| H05 | hall | `\u2026 hall 1 1` | `Hall configured: 1 row x 1 seat (1 seat).` + rc 1 - failed showing does not lock hall (hall/Configuration, Reconfiguration, Lock; seat-map/Seat Map Display) | byte-identical, rc 1 | PASS |
| H06 | hall | `\u2026 seats S1` | `Available: 4 of 4` + rc 0 (hall/Configuration, Reconfiguration, Lock; seat-map/Seat Map Display) | byte-identical, rc 0 | PASS |
| H07 | hall | `\u2026 seats S1` | `Available: 9 of 9` + rc 0 (hall/Configuration, Reconfiguration, Lock; seat-map/Seat Map Display) | byte-identical, rc 0 | PASS |
| H08 | hall | `\u2026 book S1 Bob A2` | `Error: Seat 'A2' does not exist in this hall (rows A-B, seat 1).` + rc 1 (hall/Configuration, Reconfiguration, Lock; seat-map/Seat Map Display) | byte-identical, rc 1 | PASS |
| H09 | hall | `\u2026 book S1 Bob B1` | `Error: Seat 'B1' does not exist in this hall (row A, seats 1-2).` + rc 1 (hall/Configuration, Reconfiguration, Lock; seat-map/Seat Map Display) | byte-identical, rc 1 | PASS |
| H10 | hall | `\u2026 hall 2 2` | `Error: The hall cannot be changed after showings have been added.` + rc 1 (hall/Configuration, Reconfiguration, Lock; seat-map/Seat Map Display) | byte-identical, rc 1 | PASS |
| H11 | hall | `\u2026 seats S1` | `Available: 15 of 15` + rc 1 - failed hall keeps old dims (hall/Configuration, Reconfiguration, Lock; seat-map/Seat Map Display) | byte-identical, rc 1 | PASS |
| H12 | hall | `\u2026 showings` | `S1 \| Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT \| 780 of 780 available` + rc 0 (hall/Configuration, Reconfiguration, Lock; seat-map/Seat Map Display) | byte-identical, rc 0 | PASS |
| SH01 | showings | `\u2026 add-showing M1 2024-02-29 10:00` | `Showing S1 added: Up, 2024-02-29 10:00 to 2024-02-29 11:36 SGT.` + rc 0 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 0 | PASS |
| SH02 | showings | `\u2026 add-showing M1 2023-02-29 10:00` | `Error: Invalid date/time '2023-02-29 10:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH03 | showings | `\u2026 add-showing M1 2000-02-29 10:00` | `Showing S1 added: Up, 2000-02-29 10:00 to 2000-02-29 11:36 SGT.` + rc 0 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 0 | PASS |
| SH04 | showings | `\u2026 add-showing M1 2026-02-30 10:00` | `Error: Invalid date/time '2026-02-30 10:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH05 | showings | `\u2026 add-showing M1 2026-13-01 10:00` | `Error: Invalid date/time '2026-13-01 10:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH06 | showings | `\u2026 add-showing M1 2026-00-10 10:00` | `Error: Invalid date/time '2026-00-10 10:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH07 | showings | `\u2026 add-showing M1 2026-12-00 10:00` | `Error: Invalid date/time '2026-12-00 10:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH08 | showings | `\u2026 add-showing M1 2026-04-31 10:00` | `Error: Invalid date/time '2026-04-31 10:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH09 | showings | `\u2026 add-showing M1 2026-12-01 24:00` | `Error: Invalid date/time '2026-12-01 24:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH10 | showings | `\u2026 add-showing M1 2026-12-01 23:60` | `Error: Invalid date/time '2026-12-01 23:60'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH11 | showings | `\u2026 add-showing M1 2026-1-1 10:00` | `Error: Invalid date/time '2026-1-1 10:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH13 | showings | `\u2026 add-showing M1 2026-12-01 10:00:00` | `Error: Invalid date/time '2026-12-01 10:00:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH14 | showings | `\u2026 add-showing M1 0000-01-01 10:00` | `Error: Invalid date/time '0000-01-01 10:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH15 | showings | `\u2026 add-showing M1 0001-01-01 00:00` | `Showing S1 added: Up, 0001-01-01 00:00 to 0001-01-01 01:36 SGT.` + rc 0 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 0 | PASS |
| SH16 | showings | `\u2026 add-showing M1 9999-12-31 22:23` | `Showing S1 added: Up, 9999-12-31 22:23 to 9999-12-31 23:59 SGT.` + rc 0 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 0 | PASS |
| SH17 | showings | `\u2026 add-showing M1 9999-12-31 22:24` | `Error: Invalid date/time '9999-12-31 22:24'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH19 | showings | `\u2026 add-showing M1 2024-02-28 23:00` | `Showing S1 added: Up, 2024-02-28 23:00 to 2024-02-29 00:36 SGT.` + rc 0 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 0 | PASS |
| SH27 | showings | `\u2026 add-showing M1 \uff12026-12-01 10:00` | `Error: Invalid date/time '\uff12026-12-01 10:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH28 | showings | `\u2026 add-showing M1 2026/12/01 10:00` | `Error: Invalid date/time '2026/12/01 10:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH37 | showings | `\u2026 add-showing M1 1582-10-10 10:00` | `Showing S1 added: Up, 1582-10-10 10:00 to 1582-10-10 11:36 SGT.` + rc 0 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 0 | PASS |
| SH38 | showings | `\u2026 add-showing M1 0004-02-29 00:00` | `Showing S1 added: Up, 0004-02-29 00:00 to 0004-02-29 01:36 SGT.` + rc 0 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 0 | PASS |
| SH38b | showings | `\u2026 add-showing M1 0100-02-29 00:00` | `Error: Invalid date/time '0100-02-29 00:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH38c | showings | `\u2026 add-showing M1 0400-02-29 00:00` | `Showing S1 added: Up, 0400-02-29 00:00 to 0400-02-29 01:36 SGT.` + rc 0 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 0 | PASS |
| SH42 | showings | `\u2026 add-showing M1 2026-12-01 \uff110:00` | `Error: Invalid date/time '2026-12-01 \uff110:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH43 | showings | `\u2026 add-showing M1 2026-12-01 10.00` | `Error: Invalid date/time '2026-12-01 10.00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH44 | showings | `\u2026 add-showing M1 -026-12-01 10:00` | `Error: Invalid date/time '-026-12-01 10:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH45 | showings | `\u2026 add-showing M1 20260-12-01 10:00` | `Error: Invalid date/time '20260-12-01 10:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH46 | showings | `\u2026 add-showing M1 2026-12-01 1000` | `Error: Invalid date/time '2026-12-01 1000'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH47 | showings | `\u2026 add-showing M1 2026-12-31 23:59` | `Showing S1 added: Up, 2026-12-31 23:59 to 2027-01-01 01:35 SGT.` + rc 0 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 0 | PASS |
| SH48 | showings | `\u2026 add-showing M1 2026-12-01 -1:00` | `Error: Invalid date/time '2026-12-01 -1:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH49 | showings | `\u2026 add-showing M1 2026-02-28 23:59` | `Showing S1 added: Up, 2026-02-28 23:59 to 2026-03-01 01:35 SGT.` + rc 0 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 0 | PASS |
| SH50 | showings | `\u2026 add-showing M1 9999-12-31 23:59` | `Error: Invalid date/time '9999-12-31 23:59'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH12 | showings | `\u2026 add-showing M1 2026-12-01T10:00` | `Error: Usage: add-showing <movieId> <yyyy-MM-dd> <HH:mm>` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH18 | showings | `\u2026 add-showing M1 9999-12-31 23:59` | `Error: Invalid date/time '9999-12-31 23:59'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH34 | showings | `\u2026 add-showing M1 9999-12-31 13:59` | `Showing S1 added: Long, 9999-12-31 13:59 to 9999-12-31 23:59 SGT.` + rc 0 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 0 | PASS |
| SH20 | showings | `\u2026 add-showing M1 2026-12-01 11:36` | `Showing S2 added: Up, 2026-12-01 11:36 to 2026-12-01 13:12 SGT.` + rc 0 - starts exactly at end (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 0 | PASS |
| SH21 | showings | `\u2026 add-showing M1 2026-12-01 08:24` | `Showing S2 added: Up, 2026-12-01 08:24 to 2026-12-01 10:00 SGT.` + rc 0 - ends exactly at start (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 0 | PASS |
| SH21b | showings | `\u2026 add-showing M1 2026-12-01 11:35` | `Error: Showing overlaps with S1: Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT.` + rc 1 - one minute overlap each side (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH22 | showings | `\u2026 add-showing M2 2026-12-01 05:00` | `Error: Showing overlaps with S1: Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT.` + rc 1 - new contains existing (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH23 | showings | `\u2026 add-showing M1 2026-12-01 10:00` | `Error: Showing overlaps with S1: Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT.` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH24 | showings | `\u2026 showings` | `S1 \| Up, 2026-12-01 12:00 to 2026-12-01 13:36 SGT \| 15 of 15 available` + rc 1 - earliest-start overlap reported; listing by start (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH25 | showings | `\u2026 add-showing M2 2026-12-01 10:00` | `Error: Showing overlaps with S1: Long, 2026-12-01 05:00 to 2026-12-01 15:00 SGT.` + rc 1 - new inside existing (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH29 | showings | `\u2026 add-showing m1 2026-12-01 10:00` | `Showing S1 added: Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT.` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH30 | showings | `\u2026 add-showing M2 x y` | `Error: Movie 'M2' not found.` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH31 | showings | `\u2026 add-showing M1 2026-02-30 10:00` | `Error: Invalid date/time '2026-02-30 10:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 - date checked before hall (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH32 | showings | `\u2026 add-showing M1 9999-12-31 23:00` | `Error: Invalid date/time '9999-12-31 23:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 - end-range is part of date check, before hall (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH33 | showings | `\u2026 add-showing "M1" "2026-12-01" "10:00"` | `Showing S1 added: Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT.` + rc 0 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 0 | PASS |
| SH35 | showings | `\u2026 add-showing M1 2026-12-01 " 10:00"` | `Error: Invalid date/time '2026-12-01  10:00'. Use yyyy-MM-dd HH:mm (SGT).` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH39 | showings | `\u2026 add-showing M1 2026-12-02 10:00` | `Showing S2 added: Up, 2026-12-02 10:00 to 2026-12-02 11:36 SGT.` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH41 | showings | `showings` | `No showings.` + rc 0 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 0 | PASS |
| SH51 | showings | `\u2026 add-showing M1 2026-12-02 00:00` | `Error: Showing overlaps with S1: Up, 2026-12-01 23:00 to 2026-12-02 00:36 SGT.` + rc 1 - overlap across midnight (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| SH52 | showings | `\u2026 showings` | `S1 \| Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT \| 15 of 15 available` + rc 0 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 0 | PASS |
| SH53 | showings | `\u2026 add-showing M1 0999-12-31 23:30` | `Showing S1 added: Up, 0999-12-31 23:30 to 1000-01-01 01:06 SGT.` + rc 0 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 0 | PASS |
| SH54 | showings | `\u2026 add-showing M9 bad bad` | `Error: Movie 'M9' not found.` + rc 1 (showings/Showing Scheduling, Overlap Prevention, Listing, Summary) | byte-identical, rc 1 | PASS |
| B01 | booking | `\u2026 book S1 Bob a1` | `Booking B1 confirmed: Bob, S1, seats A1.` + rc 0 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 0 | PASS |
| B02 | booking | `\u2026 book S1 Bob A0` | `Error: Invalid seat 'A0'. Use a row letter followed by a seat number, e.g. A1.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B03 | booking | `\u2026 book S1 Bob A31` | `Error: Seat 'A31' does not exist in this hall (rows A-Z, seats 1-30).` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B04 | booking | `\u2026 book S1 Bob Z30 z29` | `Booking B1 confirmed: Bob, S1, seats Z29, Z30.` + rc 0 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 0 | PASS |
| B05 | booking | `\u2026 book S1 Bob AA1` | `Error: Invalid seat 'AA1'. Use a row letter followed by a seat number, e.g. A1.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B06 | booking | `\u2026 book S1 Bob A01` | `Error: Invalid seat 'A01'. Use a row letter followed by a seat number, e.g. A1.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B07 | booking | `\u2026 book S1 Bob A1 a1` | `Error: Seat 'A1' was requested more than once.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B08 | booking | `\u2026 book S1 Bob A1 X 1A` | `Error: Invalid seat 'X'. Use a row letter followed by a seat number, e.g. A1.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B09 | booking | `\u2026 book S1 Bob A6 1A` | `Error: Invalid seat '1A'. Use a row letter followed by a seat number, e.g. A1.` + rc 1 - format checked for all tokens before existence (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B10 | booking | `\u2026 book S1 Bob A1 A1 Z1` | `Error: Seat 'Z1' does not exist in this hall (rows A-C, seats 1-5).` + rc 1 - existence before duplicate (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B11 | booking | `\u2026 book S1 Bob A1 A1` | `Error: Seat 'A1' was requested more than once.` + rc 1 - duplicate before availability (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B12 | booking | `\u2026 book S1 "" ZZ` | `Error: Customer name must be 1 to 50 printable ASCII characters.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B13 | booking | `\u2026 book S1 "  NNNNNNN` | `Booking B2 confirmed: NNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNNN, S1, se…` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B14 | booking | `\u2026 book S1 Jos\xe9 A1` | `Error: Customer name must be 1 to 50 printable ASCII characters.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B15 | booking | `\u2026 book S-1 Bob A1` | `Error: Showing 'S-1' not found.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B16 | booking | `\u2026 book S1 Bob C5 A2 B3 A1 C4` | `Error: Seat(s) already booked: A1, B3, C5.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B17 | booking | `\u2026 seats S1` | `Available: 14 of 15` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B18 | booking | `\u2026 book S1 X A1` | `Error: Seat(s) already booked: A1.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B20 | booking | `\u2026 cancel B` | `Error: Booking 'B' not found.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B21 | booking | `\u2026 bookings S1` | `B2 \| Al \| A2` + rc 0 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 0 | PASS |
| B23 | booking | `\u2026 bookings s1` | `No active bookings for S1.` + rc 0 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 0 | PASS |
| B25 | booking | `\u2026 book S1 Bob A99999999999999999999999999` | `Error: Seat 'A99999999999999999999999999' does not exist in this hall (row A, se…` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B26 | booking | `\u2026 book S1 Bob A2` | `Error: Seat 'A2' does not exist in this hall (row A, seat 1).` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B28 | booking | `\u2026 book S1 "  Bob  " A1` | `Booking B1 confirmed: Bob, S1, seats A1.` + rc 0 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 0 | PASS |
| B29 | booking | `\u2026 book S1 "Bob  Tan" A3` | `Booking B3 confirmed: Bob  Tan, S1, seats A3.` + rc 0 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 0 | PASS |
| B30 | booking | `\u2026 book S1 X A1` | `Error: Seat(s) already booked: A1.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B31 | booking | `\u2026 book S1 Bob A2 A1 A2 a1` | `Error: Seat 'A2' was requested more than once.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B32 | booking | `\u2026 book S1 Bob A1 C9` | `Error: Seat 'C9' does not exist in this hall (rows A-C, seats 1-5).` + rc 1 - existence before availability (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B33 | booking | `\u2026 book S1 Bob "A 1"` | `Error: Invalid seat 'A 1'. Use a row letter followed by a seat number, e.g. A1.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B35 | booking | `book S9 Bob` | `Error: Usage: book <showingId> <name> <seat> [<seat> ...]` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B38 | booking | `\u2026 book S1 Bob J10 B2 J2 A30 z1` | `Booking B1 confirmed: Bob, S1, seats A30, B2, J2, J10, Z1.` + rc 0 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 0 | PASS |
| B39 | booking | `\u2026 book S1 Bob A0001` | `Error: Invalid seat 'A0001'. Use a row letter followed by a seat number, e.g. A1…` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B43 | booking | `\u2026 book S1 Bob \uff211` | `Error: Invalid seat '\uff211'. Use a row letter followed by a seat number, e.g. …` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B44 | booking | `\u2026 book S1 Bob ""` | `Error: Invalid seat ''. Use a row letter followed by a seat number, e.g. A1.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B45 | booking | `\u2026 book S1 Bob A1 B6 A0` | `Error: Invalid seat 'A0'. Use a row letter followed by a seat number, e.g. A1.` + rc 1 - format error later in list beats earlier existence error (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B46 | booking | `\u2026 book S1 Bob D1 A6` | `Error: Seat 'D1' does not exist in this hall (rows A-C, seats 1-5).` + rc 1 - first nonexistent in input order (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B47 | booking | `\u2026 seats S1` | `Error: Showing 'S1' not found.` + rc 1 - no hall/no entities (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B48 | booking | `\u2026 booking B1` | `Seats: A1` + rc 0 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 0 | PASS |
| B49 | booking | `\u2026 showings` | `S1 \| Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT \| 13 of 15 available` + rc 0 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 0 | PASS |
| B50 | booking | `\u2026 book S1 Al a1` | `Booking B2 confirmed: Al, S1, seats A1.` + rc 0 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 0 | PASS |
| B51 | booking | `\u2026 book S1 "" A0` | `Error: Customer name must be 1 to 50 printable ASCII characters.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B52 | booking | `\u2026 book S1 Bob A` | `Error: Invalid seat 'A'. Use a row letter followed by a seat number, e.g. A1.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B53 | booking | `\u2026 book S1 Bob \u01311` | `Error: Invalid seat '\u01311'. Use a row letter followed by a seat number, e.g. …` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B54 | booking | `\u2026 book S1 Bob A1 A1 A1 A1 A1 A1 A1 A1 A1 A1 A1 A1 A1 A1 A1 A1 A1 …` | `Error: Seat 'A1' was requested more than once.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B55 | booking | `\u2026 book S1 xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx A1` | `Error: Customer name must be 1 to 50 printable ASCII characters.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B56 | booking | `\u2026 book S1 Bob a5 A10` | `Error: Seat 'A10' does not exist in this hall (rows A-C, seats 1-5).` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B57 | booking | `\u2026 book S1 Bob A2` | `Booking B2 confirmed: Bob, S1, seats A2.` + rc 1 - failed requests do not consume booking IDs (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B58 | booking | `\u2026 cancel B99999999999999999999999999999999999` | `Error: Booking 'B99999999999999999999999999999999999' not found.` + rc 1 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 1 | PASS |
| B59 | booking | `\u2026 seats S1` | `Available: 15 of 15` + rc 0 (booking/Seat Notation, Seat Booking, Cancellation, Lookup, Listing; session/Entity Identifier Syntax) | byte-identical, rc 0 | PASS |
| R01 | run-modes | `args ['--file', 'nosuch.txt']` | `Error: Cannot read file 'nosuch.txt'.` + rc 2 (session/Run Modes) | byte-identical, rc 2 | PASS |
| R02 | run-modes | `args ['--file', 'adir']` | `Error: Cannot read file 'adir'.` + rc 2 (session/Run Modes) | byte-identical, rc 2 | PASS |
| R03 | run-modes | `args ['--file', '']` | `Error: Cannot read file ''.` + rc 2 (session/Run Modes) | byte-identical, rc 2 | PASS |
| R04 | run-modes | `args ['--file', '-']` | `Error: Cannot read file '-'.` + rc 2 (session/Run Modes) | byte-identical, rc 2 | PASS |
| R05 | run-modes | `args ['--file', 'with space.txt']` | `No movies.` + rc 0 (session/Run Modes) | byte-identical, rc 0 | PASS |
| R06 | run-modes | `args ['--file', 'caf\xe9 \xfc.txt']` | `No movies.` + rc 0 (session/Run Modes) | byte-identical, rc 0 | PASS |
| R07 | run-modes | `args ['--file', 'script.txt', '--file', 'script.txt']` | `Error: Invalid command-line arguments. Run with no arguments for interactive mod…` + rc 2 (session/Run Modes) | byte-identical, rc 2 | PASS |
| R08 | run-modes | `args ['--unknown']` | `Error: Invalid command-line arguments. Run with no arguments for interactive mod…` + rc 2 (session/Run Modes) | byte-identical, rc 2 | PASS |
| R09 | run-modes | `args ['--file=script.txt']` | `Error: Invalid command-line arguments. Run with no arguments for interactive mod…` + rc 2 (session/Run Modes) | byte-identical, rc 2 | PASS |
| R10 | run-modes | `args ['--file', 'script.txt']` | `Goodbye.` + rc 0 - stdin ignored (session/Run Modes) | byte-identical, rc 0 | PASS |
| R12 | run-modes | `args ['--file', 'noperm.txt']` | `Error: Cannot read file 'noperm.txt'.` + rc 2 (session/Run Modes) | byte-identical, rc 2 | PASS |
| R14 | run-modes | `args ['']` | `Error: Invalid command-line arguments. Run with no arguments for interactive mod…` + rc 2 (session/Run Modes) | byte-identical, rc 2 | PASS |
| R15 | run-modes | `args ['--file', 'empty.txt']` | `Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of co…` + rc 0 (session/Run Modes) | byte-identical, rc 0 | PASS |
| R16 | run-modes | `args ['--file', '/dev/null']` | `Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of co…` + rc 0 (session/Run Modes) | byte-identical, rc 0 | PASS |
| R17 | run-modes | `args ['--file', 'err.txt']` | `Error: Unknown command 'nope'. Type 'help' for a list of commands.` + rc 1 (session/Run Modes) | byte-identical, rc 1 | PASS |
| R18 | run-modes | `args ['-f', 'script.txt']` | `Error: Invalid command-line arguments. Run with no arguments for interactive mod…` + rc 2 (session/Run Modes) | byte-identical, rc 2 | PASS |
| R19 | run-modes | `args ['script.txt', '--file']` | `Error: Invalid command-line arguments. Run with no arguments for interactive mod…` + rc 2 (session/Run Modes) | byte-identical, rc 2 | PASS |
| R20 | run-modes | `args ['--file', 'adir/']` | `Error: Cannot read file 'adir/'.` + rc 2 (session/Run Modes) | byte-identical, rc 2 | PASS |
| R21 | run-modes | `args ['--help']` | `Error: Invalid command-line arguments. Run with no arguments for interactive mod…` + rc 2 (session/Run Modes) | byte-identical, rc 2 | PASS |
| X01 | session | `\xe0\xa0` | `Error: Unknown command '\ufffd'. Type 'help' for a list of commands.` + rc 1 - truncated valid 3-byte prefix = 1 U+FFFD (mixed (see area)) | byte-identical, rc 1 | PASS |
| X02 | session | `\u2026 \xc2` | `Error: Unknown command '\ufffd'. Type 'help' for a list of commands.` + rc 1 - truncated seq at EOF (mixed (see area)) | byte-identical, rc 1 | PASS |
| X03 | session | `(empty)` | `Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of co…` + rc 0 (mixed (see area)) | byte-identical, rc 0 | PASS |
| X04 | session | `movies` | `No movies.` + rc 0 (mixed (see area)) | byte-identical, rc 0 | PASS |
| X05 | session | `add-movie "Up\r` | `Error: Unterminated or malformed quoted text.` + rc 1 (mixed (see area)) | byte-identical, rc 1 | PASS |
| X06 | session | `\u2026 seats S\xff` | `Error: Showing 'S\ufffd' not found.` + rc 1 (mixed (see area)) | byte-identical, rc 1 | PASS |
| X07 | session | `add-movie Up\xff 5` | `Error: Title must be 1 to 100 printable ASCII characters.` + rc 1 (mixed (see area)) | byte-identical, rc 1 | PASS |
| X08 | session | `\u2026 Add-Showing M1 2026-12-01 10:00` | `Error: The hall has not been configured. Use 'hall <rows> <seatsPerRow>' first.` + rc 1 (mixed (see area)) | byte-identical, rc 1 | PASS |
| X09 | session | `ZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZ…` | `Error: Unknown command 'ZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZ…` + rc 1 - 1 MB echoed keyword (mixed (see area)) | byte-identical, rc 1 | PASS |
| X10 | session | `seats """"` | `Error: Unterminated or malformed quoted text.` + rc 1 (mixed (see area)) | byte-identical, rc 1 | PASS |
| X11 | session | `book S1 "Bo"b" A1` | `Error: Unterminated or malformed quoted text.` + rc 1 (mixed (see area)) | byte-identical, rc 1 | PASS |
| X12 | session | `movies\x00` | `Error: Unknown command 'movies\x00'. Type 'help' for a list of commands.` + rc 1 (mixed (see area)) | byte-identical, rc 1 | PASS |
| X13 | session | `\x00` | `Error: Unknown command '\x00'. Type 'help' for a list of commands.` + rc 1 (mixed (see area)) | byte-identical, rc 1 | PASS |
| X14 | session | `(empty)` | `Error: Unknown command '\x0b'. Type 'help' for a list of commands.` + rc 1 (mixed (see area)) | byte-identical, rc 1 | PASS |
| X15 | session | `\u2026 \xff\xff\xff\xff\xff\xff\xff\xff\xff\xff` | `Goodbye.` + rc 0 (mixed (see area)) | byte-identical, rc 0 | PASS |
| X16 | session | `\u2026 hall 3 5` | `Hall configured: 3 rows x 5 seats (15 seats).` + rc 0 (mixed (see area)) | byte-identical, rc 0 | PASS |
| X17 | hall | `\u2026 seats S1` | `Available: 30 of 30` + rc 0 (mixed (see area)) | byte-identical, rc 0 | PASS |
| X18 | hall | `\u2026 seats S1` | `Available: 24 of 26` + rc 0 (mixed (see area)) | byte-identical, rc 0 | PASS |
| X19 | booking | `\u2026 seats S1` | `Available: 777 of 780` + rc 0 (mixed (see area)) | byte-identical, rc 0 | PASS |
| X20 | booking | `\u2026 book S1 "\t" A1` | `Error: Customer name must be 1 to 50 printable ASCII characters.` + rc 1 (mixed (see area)) | byte-identical, rc 1 | PASS |
| X21 | booking | `\u2026 book S1 B\xf6b A1` | `Error: Customer name must be 1 to 50 printable ASCII characters.` + rc 1 (mixed (see area)) | byte-identical, rc 1 | PASS |
| X22 | showings | `\u2026 bookings S1` | `No active bookings for S1.` + rc 1 (mixed (see area)) | byte-identical, rc 1 | PASS |
| X23 | showings | `\u2026 add-showing M2 2026-12-01 11:36` | `Showing S3 added: Short, 2026-12-01 11:36 to 2026-12-01 11:37 SGT.` + rc 1 (mixed (see area)) | byte-identical, rc 1 | PASS |
| X24 | showings | `\u2026 hall 3 5` | `Error: The hall cannot be changed after showings have been added.` + rc 1 - lock even with identical dims (mixed (see area)) | byte-identical, rc 1 | PASS |
| X25 | booking | `\u2026 booking B2` | `Error: Booking 'B2' not found.` + rc 1 (mixed (see area)) | byte-identical, rc 1 | PASS |
| R22 | run-modes | `args ['--file', "it's missing.txt"]` | `Error: Cannot read file 'it's missing.txt'.` + rc 2 (session/Run Modes) | byte-identical, rc 2 | PASS |
| R23 | run-modes | `args ['--file', ' lead ']` | `Error: Cannot read file ' lead '.` + rc 2 (session/Run Modes) | byte-identical, rc 2 | PASS |
| R24 | run-modes | `args ['--file', '--file']` | `Error: Cannot read file '--file'.` + rc 2 (session/Run Modes) | byte-identical, rc 2 | PASS |
| R25 | run-modes | `args ['--file', '/dev/stdin']` | `No movies.` + rc 0 - spec-silent: --file /dev/stdin; recorded as observed (session/Run Modes) | byte-identical, rc 0 | PASS |

## Probe table: special probes (`special.py`)

| ID | Area | Input (abbreviated) | Expected (from spec; requirement) | Actual | Result |
|---|---|---|---|---|---|
| I01 | prompt | stdin is a pty: `movies\n`, then EOF (Ctrl-D); stdout is a pipe | banner + `> No movies.\n> `, with nothing after the last prompt, rc 0 (session/Interactive Prompt) | byte-identical, rc 0 | PASS |
| I02 | prompt | pty: `nope\n`, `exit\n` | banner + `> Error: Unknown command 'nope'. …\n> Goodbye.\n`, rc 1 (Interactive Prompt; Session End) | byte-identical, rc 1 | PASS |
| I03 | file mode + tty | `--file script.txt` (`movies\n`), stdin is a pty that never sends EOF | banner + `No movies.\n`, no `> `, ends without reading stdin, rc 0 (Run Modes scenario "File mode from a terminal") | byte-identical, rc 0, did not block | PASS |
| I04 | prompt | pty: blank line, comment line, EOF | banner + `> > > ` (a prompt before every line read, including ignored lines) (Interactive Prompt) | byte-identical | PASS |
| I05 | flush | open pipe, no input yet | the banner is on stdout before any input arrives (Run Modes; Incremental Processing) | banner received | PASS |
| I06 | flush | write `movies\n`, keep the pipe open | `No movies.\n` appears while the pipe is still open (Incremental Processing) | received | PASS |
| I07 | flush | write `hall 1 1\n`, keep the pipe open | `Hall configured: 1 row x 1 seat (1 seat).\n` (Incremental Processing) | received | PASS |
| I08 | fatal | stdin is an open directory fd (open succeeds, read fails with EISDIR) | stdout = banner; stderr = `Fatal error.\n`; rc 2 (Session End And Exit Code, fatal failure) | exactly that | PASS |
| I09-eq1 | equivalence | BOM, CRLF, invalid byte, error, seats, booking, cancel twice, help, `exit`, a line after exit | `--file f` = `< f` = pipe: same stdout and rc (Run Modes). Content checked by hand against the spec | identical (2017 bytes, rc 1); content correct | PASS |
| I09-eq2 | equivalence | lone CR, NUL line, comment with CRLF, 26x30 hall, show ending 9999-12-31 23:59, final `movies\r` without LF | identical across the 3 modes | identical (3034 bytes, rc 1) | PASS |
| I09-eq3 | equivalence | empty file | identical; banner only, rc 0 | identical | PASS |
| I09-eq4 | equivalence | `\r\n` only | identical; banner only, rc 0 | identical | PASS |
| I10 | run-modes | `--file link.txt` (symlink to a script) | normal file-mode run (Run Modes) | as expected | PASS |
| I11 | run-modes | `--file fifo` (a named pipe fed by another process) | `No movies.\nGoodbye.\n`, rc 0 | as expected | PASS |
| I12 | run-modes | `--file broken` (a dangling symlink) | `Error: Cannot read file 'broken'.\n`, rc 2 | as expected | PASS |
| I13 | session | stdin = `/dev/null` | banner only, rc 0 (Interactive Prompt: the null device is not a terminal) | as expected | PASS |
| I14 | SGT | `TZ=America/New_York`, `LC_ALL=tr_TR.UTF-8`; `add-showing M1 2026-03-08 01:30` (inside the US DST gap) | `… 2026-03-08 01:30 to 2026-03-08 03:06 SGT.` (showings/Singapore Time: the host TZ has no effect) | as expected | PASS |
| I15 | case folding | `LC_ALL=tr_TR.UTF-8`; `EXIT` | `Goodbye.` (Text Conventions: ASCII-only folding; the Turkish-I trap) | as expected | PASS |

Informational, platform-defined by the spec: `--file 'café-missing'` printed
`Error: Cannot read file 'caf\xc3\xa9-missing'.` with rc 2. A path containing byte `\xff` was echoed with that byte
replaced (`'bad\xef\xbf\xbdname'`, rc 2). Both are allowed: "Output is byte-exact only for paths of printable
ASCII".

## Probe table: stress (`stress.py`)

Every stress probe ran in file mode, and its complete expected output was generated from the spec formulas and
compared byte for byte. Times are wall-clock on the test machine, and memory is `/usr/bin/time -l` maximum RSS.

| ID | Input | Expected (from spec) | Actual | Result |
|---|---|---|---|---|
| ST1 | 10,000 `add-movie`, one case-insensitive duplicate (`movie 5000`), `movies` | 10,000 confirmations, `Error: A movie titled 'Movie 5000' already exists (M5000).`, 10,000 listing lines in ID order, rc 1 | byte-identical, 692,055 bytes; 0.73 s, 44 MB | PASS |
| ST2 | 1,000 showings added in **reverse** chronological order, an overlap with the earliest one, `showings` | IDs S1 to S1000; overlap reports S1000; the listing is sorted by start (S1000 down to S1), each with `780 of 780 available`; rc 1 | byte-identical; 0.06 s, 38 MB | PASS |
| ST3 | 26x30 hall: 780 single-seat bookings (mixed case), full seat map, a 780-seat request on the full S1, a 780-seat booking on S2, its cancellation, `showings` | `Available: 0 of 780`; the already-booked error lists **all** 780 seats in seat order; B781 lists 780 seats in seat order; S2 back to 780 of 780 | byte-identical; 0.06 s, 39 MB | PASS |
| ST4 | 100,002 commands: book, failed double-book, cancel and `bookings`, repeated 25,000 times, then `booking B25000` and `exit` | correct outputs throughout; IDs never reused; final lookup shows B25000 as Cancelled; rc 1 | byte-identical, 3.87 MB; 1.57 s, 54 MB | PASS |
| ST5 | 1,000 showings, each fully booked by one 780-seat command (780,000 seats held), then `showings` | 1,000 confirmations with 780-seat lists, `0 of 780 available` for each, rc 0 | byte-identical, 3.85 MB; 0.76 s, 74 MB | PASS |

Scalability observations (not probes, because the spec sets no performance bound): **100,000 movies took 16.8 s**
(56 MB). 10,000 movies took 0.73 s, so the growth is roughly quadratic, consistent with a linear duplicate-title
scan per add. **20,000 one-minute showings** inserted in reverse order took 2.5 s (53 MB), also super-linear (a
linear overlap scan per add). The output was correct in both runs.

## FAIL details

None. No probe failed.

## Findings

| ID | Severity | Finding | Spec reference | Suggested fix |
|---|---|---|---|---|
| F-01 | minor | `add-movie` and `add-showing` cost O(n) per call (a linear duplicate or overlap scan), so a session with n movies costs O(n²). 100k movies take ~17 s. The output stays correct, and no requirement is violated. | none (the spec has no performance requirement); movies/Unique Movie Titles, showings/Showing Overlap Prevention | Optional: index titles by their ASCII-lower-cased form in a hash map, and keep showings in a structure sorted by start, for O(log n) overlap lookup. Or document the expected scale in `openspec/project.md`. |
| F-02 | minor | Free text can contain the output delimiters ` \| `, `, ` and ` to `. For example, `add-movie "a \| b" 5` lists as `M1 \| a \| b \| 5 min`, and the title `x, 2026-12-01 10:00 to y` makes the showing summary read `x, 2026-12-01 10:00 to y, 2026-12-01 10:00 to … SGT`. The same applies to customer names in `bookings`. This conforms to the spec but makes the output ambiguous to read or parse. | movies/Movie Creation; booking/Seat Booking (the name rule); movies/Movie Listing; showings/Showing Summary | Accept as a documented limitation (A-24), or forbid `\|` in titles and names in a future change. |

No blocker or major findings.

## Spec silent or ambiguous (spec gaps, not code bugs)

1. **Performance and capacity are unspecified.** No bound exists on the number of movies, showings, bookings or
   seats per request, on line length, or on response time. The spec also does not say what happens on resource
   exhaustion (out of memory: a "fatal failure", or the unexpected error under "Unexpected Error Containment"?).
   Two conforming implementations can differ greatly in usability at scale (see F-01).
2. **`--file /dev/stdin` (or `/dev/fd/0`, `CON`)** conflicts with "standard input SHALL NOT be read" in file mode. The
   binary opens the path and so reads stdin through it (R25: `No movies.`, rc 0). The spec does not say whether
   that is allowed. It is reasonable, but undecided.
3. **Special files as the `--file` target** (a FIFO, a character device such as `/dev/null`, a dangling symlink) are
   not named. "missing, unreadable, or a directory" does not list them. The binary treats a FIFO and `/dev/null` as
   readable (I11, R16) and a dangling symlink as missing (I12), which seems the natural reading.
4. **Prompt when stdin is a terminal but stdout is redirected.** The spec keys the prompt to stdin only, so `> `
   goes into the redirected stdout file (I01 confirms this). That is consistent with the spec, but the spec gives no
   rationale, and a reader could expect no prompt in a captured transcript. A one-line note would avoid divergence.
5. **Delimiter characters in free text** (F-02): the spec allows ` | `, `, ` and ` to ` in titles and names,
   so listing and summary lines cannot be split back into fields unambiguously. It does not say whether that is
   intended.
6. **Command-line argument decoding.** File paths that are not valid UTF-8, or that contain control characters,
   are "platform-defined" for display. It is not stated whether such a path must still be *opened* correctly
   (byte-exact pass-through to the OS). The binary replaced `\xff` with U+FFFD in the message. Whether it opened
   the right file was not testable with a missing file.
7. **ID counter limits.** Arbitrary-precision comparison is pinned for *input* identifiers, but nothing says what
   happens if a counter would exceed a platform integer (practically unreachable, but unpinned).
8. **Help-line padding** assumes that no usage string is longer than 46 characters (the longest is 44). The rule for
   a longer usage (at least one space? truncation?) is not stated. It matters only if a future command is added.

## Triage

## Verdict

**PASS.** 334 probes were run: 334 PASS, 0 FAIL. There are no blocker or major findings, only two minor
observations (F-01 performance at scale, F-02 delimiter ambiguity in free text), and eight spec-silence notes for
the spec owner.

### Triage entries (authoring agent, 2026-11-29)
| Finding | Response | Action |
|---|---|---|
| F-01 | Accept (document) | project.md Conventions states the intended scale and the measured performance. The code is unchanged: there is no spec bound, and stress at the stated scale finishes in under 1.6 s. |
| F-02 | Accept (document) | The A-24 trade-off states that listing lines are for people to read. Forbidding separators would change behaviour, which needs owner approval, and is not proposed. |

Spec-silence items 1–8: noted, with no spec change. None affects normal use, and each matches the natural reading of the
current text:
- capacity: memory exhaustion is a fatal failure (project.md);
- `--file /dev/stdin` and FIFOs: the named file is read as given;
- prompt: depends on standard input only;
- separators: as in F-02;
- non-UTF-8 paths: platform-defined display;
- counter overflow: unreachable in practice;
- help padding: no usage string exceeds 46 characters.

Any of these can be pinned in a future change, with owner approval under D-016.
