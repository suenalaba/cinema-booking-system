# Usage examples

Each `NN-<topic>.txt` file is a commented command script for the cinema seat booking console. Next to it,
`NN-<topic>.expected.txt` holds the exact standard output the program produces for that script in file mode.

**All dates and times are Singapore Time (SGT), a fixed UTC+08:00 offset.** They are entered and displayed as SGT
wall-clock values, and the host machine's time zone has no effect.

In a script, empty or whitespace-only lines are ignored, and so is any line whose first non-whitespace character is
`#` (a comment). Neither produces output.

## Running an example

Build Release first (see the root `README.md`), then run these commands from the repository root. In file mode,
commands are read from the file:

```sh
dotnet src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll --file examples/01-quick-start.txt
```

In interactive mode, standard input is redirected from the file. The output is identical, and no `> ` prompt is shown
because standard input is not a terminal:

```sh
dotnet src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll < examples/01-quick-start.txt
```

You can also do this with `dotnet run --project src/CinemaBooking.Cli -c Release -- --file examples/01-quick-start.txt`.

### Running a script and then continuing interactively

A session reads from one source only. To run a script and then keep typing commands, concatenate it with the
terminal:

```sh
cat examples/01-quick-start.txt - | dotnet src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll
```

No prompt is shown, because standard input is then a pipe. Note that `01-quick-start.txt` ends with `exit`, so the
session ends there. To continue after a script, use one without `exit` (such as `08-help.txt`), or a copy with the
`exit` line removed. End input with Ctrl-D (POSIX) when you are done.

## Verifying all examples

From the repository root, this POSIX `sh` loop runs every example in file mode, diffs its output against the
`.expected.txt` file, and prints the exit code:

```sh
DLL="$PWD/src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll"
for script in examples/[0-9][0-9]-*.txt; do
  case "$script" in *.expected.txt) continue ;; esac
  expected="${script%.txt}.expected.txt"
  actual=$(mktemp)
  dotnet "$DLL" --file "$script" > "$actual"
  code=$?
  if diff "$expected" "$actual" > /dev/null; then result=OK; else result=DIFF; fi
  echo "$script: $result, exit code $code"
  rm -f "$actual"
done
```

Every line should say `OK`, with the exit code listed in the table below. To see a difference, run
`diff examples/NN-<topic>.expected.txt <actual output>` yourself.

## Examples

The exit code is `0` if no command in the script failed, and `1` if at least one command printed an error. Several
examples contain errors on purpose, to show the exact messages.

| Example | Theme | Commands demonstrated | Exit code |
|---|---|---|---|
| `01-quick-start.txt` | The shortest useful session, from setting up the hall to looking up a booking | `hall`, `add-movie`, `add-showing`, `seats`, `book`, `booking`, `exit` | 0 |
| `02-hall-setup.txt` | Hall sizes and limits, reconfiguring before the first showing, the lock after it | `hall`, `add-movie`, `add-showing`, `seats`, `exit` | 1 |
| `03-movies-and-showings.txt` | Several movies, quoted titles, duplicate titles, showings on several dates, after-midnight end, overlap rejected, back-to-back allowed, listing by start time | `hall`, `movies`, `add-movie`, `add-showing`, `showings`, `exit` | 1 |
| `04-booking-seats.txt` | Multi-seat and single-seat bookings, seat order, seat map before and after, seats already booked, duplicate seat, all-or-nothing | `hall`, `add-movie`, `add-showing`, `seats`, `book`, `bookings`, `showings`, `exit` | 1 |
| `05-cancellation.txt` | Cancel, look up a cancelled booking, cancel twice, rebook a freed seat, IDs never reused | `hall`, `add-movie`, `add-showing`, `book`, `bookings`, `cancel`, `booking`, `seats`, `showings`, `exit` | 1 |
| `06-error-handling.txt` | Common mistakes and their exact messages: unknown command, wrong argument count, bad quotes, no hall yet, unknown IDs, bad date/time, bad movie data, bad seats and names | `movies`, `hall`, `add-movie`, `add-showing`, `seats`, `book`, `booking`, `cancel`, `bookings`, `exit` (and an unknown command) | 1 |
| `07-full-day-schedule.txt` | A full Saturday with a 10 x 16 hall, a back-to-back programme into the next day, and many customers | `hall`, `add-movie`, `movies`, `add-showing`, `showings`, `book`, `seats`, `cancel`, `bookings`, `booking`, `exit` | 1 |
| `08-help.txt` | The command list. The script has no `exit`: the session ends at end of input | `help` | 0 |
