# Implementation review r2: add-cinema-seat-booking

- **Mode:** `implementation` for the code, plus `spec` for the one changed sentence (console-session/Session End And Exit Code)
- **Round:** 2. Verifies the r1 triage (D-033) and looks for problems the fixes introduced.
- **Reviewer:** a fresh, independent sub-agent
- **Date:** 2026-11-29
- **Platform probed:** macOS (Darwin 23.4.0), .NET SDK per `global.json`. Windows was reviewed by reading the code only.

## Inputs

```
45cf766ff5cb6018f3603ce9d1fe6b2529751c730f72162fc5bbe61d01d7ddb8  docs/reviews/2026-11-28-implementation-add-cinema-seat-booking-r1.md
aea42a351cbf87e7496c2583ffc7c42d860a9e1fc0fc6e10f3bfcf0933aea19e  docs/decisions.md
ede2dde4c148da0d61f4c857394d9acd420046b369487b9ef74dc2ab7cee6119  CLAUDE.md
6186ed9d41efeca70e58edf2cb6901019d7ab9e8b1a78f078b2c82832ed0a506  .claude/skills/adversarial-review/SKILL.md
7df15e1aa7633ffbda6b9656b9729e404b543a37174a0612eb8e1be094c8effa  test.md
a096959dc7e3d9072783923a801328e5edf7bcd80d30924343fce7da7963fee4  src/CinemaBooking.Cli/Program.cs
bfdcaed37512f1662db387bb96d7ced825bd5d03ec45f3c262624817d6ccb03b  src/CinemaBooking.Cli/App.cs
6292610637c63061b1363a95d09359c7094f483e64a01049bdc9155ea945dce3  src/CinemaBooking.Cli/InputReader.cs
3728272242654254755f7c9090f4af275755c786000a83064437949a819ce734  src/CinemaBooking.Cli/CommandProcessor.cs
4dfce326109c509143435425063f82bbc06c2c2b1a43ca2325a0706e71df7f08  src/CinemaBooking.Core/CinemaService.cs
85f84d2e077521989d97010b0c2d0025509c7caa1d413e9f48b36efcc925bb87  tests/CinemaBooking.Tests/CinemaServiceConcurrencyTests.cs
40528ddd2fd43e3020ef84ade107ff71f5f2e2ac6a0fa699049dde988c762206  tests/CinemaBooking.Tests/InputReaderTests.cs
090e1398d1b6d1c7880d1bfdddcb6e1335d6530cfdf444dd3323a0591c9eb522  tests/CinemaBooking.Tests/ArgumentParsersTests.cs
c0df8d78ac5e19d14bd0874c53b73ebd0ba174095b9c7a8e6860dcc603050b7f  tests/CinemaBooking.Tests/SessionTests.cs
0fb2b28f6fb9b08753d47728abead447e0a8bfcbedd5c073e3ec64600476298d  openspec/changes/add-cinema-seat-booking/specs/console-session/spec.md
11f222d7748eaf7b5cf6e0368f6dca52052ce58ff1db347fe4add45e87748a26  openspec/changes/add-cinema-seat-booking/design.md
30c73af3a3eb408fd4c84a3573822dd407f97354cf2200e118d3adae809f6c43  conformance/run.sh
cd96600159b402ad648930a93dbb4248aecbc072f52d50bc6ecce5a07e541702  conformance/cases (all files concatenated in sorted path order; unchanged since r1)
```

Scratch work (never in the repo) was done in copies under the session scratchpad:
- `copy/`: an exact copy of the source, used for mutation tests and `dotnet format`;
- `old/`: the pre-fix behaviour, with Console streams on every OS, used for comparison;
- `var/`: candidate fixes.

## Findings

| ID | Severity | Location | Finding | Suggested fix or question |
|---|---|---|---|---|
| F-01 | major | `src/CinemaBooking.Cli/Program.cs:38` (`OpenStandard`, non-Windows branch); `design.md:351-356`; console-session/Output Format, Session End And Exit Code | **Regression introduced by the r1 F-01 fix.** On a seekable descriptor (a regular file), .NET's `FileStream` keeps its own position and uses positioned I/O (`pread`/`pwrite`). Since .NET 6 it no longer synchronises that position with the OS file offset, and it never advances the shared offset. The old `Console.OpenStandard*` streams used plain `read`/`write`. Observable effects when stdout or stderr is a regular file (probes R-1 to R-4):<br>(a) `app < cmds >> log` **overwrites the start of `log`** instead of appending. On macOS `pwrite` honours the offset even with `O_APPEND`. On Linux it appends, so the platforms also diverge.<br>(b) `{ echo BEFORE; app < cmds; echo AFTER; } > out` gives `BEFORE\nAFTER\n Seat Booking…`: the later writer overwrites the program's output.<br>(c) `app > out 2>&1` with a fatal failure gives `Fatal error.\nooking. All times…`: the stderr stream starts at offset 0 and overwrites the banner.<br>(d) stdin from a regular file never advances the shared offset, so `{ app; cat; } < file` makes `cat` re-read input the program already consumed.<br>In all four cases the old build and a plain `write(2)`-based implementation (e.g. Python's `sys.stdout.buffer`) produce the correct bytes. So the bytes delivered to stdout differ between implementations in common shell usage (`>>`, `2>&1`, grouped redirection). The conformance runner uses separate fresh files (`run.sh:38`), so it can't see this. | Make every standard stream on POSIX use plain `read`/`write` without terminal initialisation. The cleanest way is a small internal `Stream` over P/Invoked libc `read`/`write`: loop on partial writes, retry on `EINTR`, and throw `IOException` on error. Using `Console.OpenStandard*` only for redirected descriptors does **not** work: probe R-6 shows that opening the console stdout stream while stdin or stderr is a TTY still writes `ESC[?1h ESC=` to the terminal. Choosing by "seekable" doesn't work either, because macOS reports TTYs as seekable (R-5). Add an end-to-end test (process-level, e.g. in the README's manual checks or an opt-in test) for `>>` and `2>&1`. Update design.md §Program. |
| F-02 | minor | `design.md:361-362` | The design note "Note: .NET's standard-output stream silently ignores broken-pipe errors" is now false on POSIX. With the raw `FileStream`, `app < help2000.txt \| head -c 10` writes `Fatal error.` to stderr and exits 2. The old build exited 0 silently (probe R-7). The behaviour itself is platform-defined in the spec, so there is no contract violation, but design.md must describe the code. | Update the note (it changes again if F-01 is fixed with a P/Invoke stream). |
| F-03 | minor | `design.md:385,427` | "except the three concurrent scenarios" (spec scenarios) is still correct. But "Every test uses dedicated `Thread`s" and the table now cover four tests, and the table lists `ConcurrentCancellationIsExactlyOnce` before `ConcurrentCancellationAndBooking`, which is not the source order. This is cosmetic. Also, the new test never re-books **released** seats (the books go to seats 25–49, which were always free), so the cancel-versus-rebook race that r1 described is still covered only by the weak 1x1 `ConcurrentCancellationAndBooking`. The mutation it targets is caught anyway (see §F-02). | Optional: have some book threads target released seats and accept either outcome, or state in design.md that the cancel/rebook race is covered only weakly. |

## 1. Check F-01 (terminal control sequences)

- **ESC bytes on a pseudo-terminal:** none in file mode (P-1), invalid arguments (P-2) or interactive mode (P-3).
  `tr -cd '\033' | wc -c` returned 0 in every case. The `^D\b\b` at the start of P-1 and P-2 is `script(1)` echoing
  the EOF from `/dev/null`, not program output.
- **Pipes, files and /dev/null:**
  - Incremental processing with a FIFO: the banner is flushed before the first read.
  - A partial line (`hel`) produces no output until it is completed.
  - Each command's output arrives before the next read (P-4).
  - Large output: 2000 × `help` gives 2,040,088 bytes, which is exactly 88 + 2000 × 1020, and is identical through a file, a pipe and `--file` (P-5).
  - stdout to `/dev/null` and stdin from `/dev/null` both work (exit 0).
- **stderr** still receives `Fatal error.` (stdin = a directory, exit 2, P-6).
- **`bufferSize: 0`:** no correctness or performance problem. `App` wraps stdout in a `StreamWriter` (which has its
  own buffer) and flushes once per command and before each read, and `InputReader` reads in blocks. 2000 × help ran in
  under 0.1 s.
- **Non-owned `SafeFileHandle`:** fine. Nothing closes fd 0, 1 or 2 twice.
- **Positioned I/O on seekable descriptors:** a correctness problem. See finding F-01 and probes R-1 to R-4.
- **Windows:** the code path is unchanged (`Console.OpenStandard*`, as before r1), so the behaviour is unchanged.
  Windows console streams don't emit VT sequences. This was reviewed by reading only.
- **Broken pipe:** the behaviour changed (F-02).

## 2. Check F-02 (concurrency test)

- `ConcurrentCancellationIsExactlyOnce` matches its design.md row. The assertions hold under every interleaving when
  the lock is present (each booking is cancelled exactly twice, the bookings use always-free seats, and the readers
  don't assert anything that depends on timing), so the test is deterministic.
- Mutation results, run in the scratch `copy/` and never in the repo:
  - `lock (_gate)` removed from `Cancel`: failed 3 of 3 runs (`Assert.Single() Failure: The collection contained 2 matching items`).
  - `lock (_gate)` removed from `Book`: failed 3 of 3 runs (`Assert.Equal() Failure`, `16 out of 50 items … Assert.Null()`, `HashSets differ`).
- Against the real code, the full suite passed 5 of 5 runs (216 tests each).
- Remaining nit: F-03 above.

## 3. Check F-03 (spec mode: closed standard stream at startup)

The new sentence: "Behaviour when a standard stream is closed when the program starts (no valid standard input,
standard output or standard error), when standard output cannot be written (e.g. a closed pipe), and on an interrupt
signal (Ctrl-C, SIGINT), is platform-defined and outside this contract."

- **Language-neutral and precise:** yes. It uses no runtime terms and names the three streams.
- **Overlap with the fatal-failure definition:** the definition says "failure to read the command source after it
  was opened". A stdin closed at startup could arguably fall under it, but the carve-out is the more specific rule
  and two engineers would read it the same way. None found.
- **Contradiction with a scenario or the conformance suite:** none found.
  - "Input read failure is fatal" requires a failure *after the banner*, which is a different condition.
  - `conformance/run.sh` always supplies all three streams.
- **Is the carve-out justified? Can .NET detect a closed fd 0?** I tried it (P-7, P-8).
  - With `<&-`, the program prints the banner and then blocks forever.
  - `lsof` shows that fd 0 is a pipe whose write end is fd 3 **of the same process**. The runtime creates this
    internal pipe before `Main` runs.
  - The only way to detect this is to inspect descriptors through P/Invoke (`fstat` on fd 0 and on every other
    descriptor, then match pipe identities). That is non-portable and fragile.
  - So the carve-out is justified. The Why and Trade-off in D-033 are accurate.
- **Other closed-stream cases:**
  - `--file x <&-` works (exit 1, correct output).
  - stdout closed now gives `Fatal error.` and exit 2.
  - stderr closed with a fatal failure gives exit 2.
  - All of these are allowed by the carve-out.
- **Approval:** this approved spec sentence still needs owner approval under D-016, as D-033 notes.

## 4. Checks F-04, F-05 and F-06

- **F-04:** fixed. `InputReader.cs:76` uses `'﻿'`, and `InputReaderTests.cs:25,59,67,81` use `﻿`/`�`
  escapes. A byte scan of `src/` and `tests/` found no literal U+FEFF or U+FFFD in any `.cs` file.
- **F-05:** fixed.
  - `LowercaseIdentifierAccepted` asserts the full seat map, from the heading to `Available: 15 of 15`.
  - `ErrorsGoToStandardOutput` runs through `Program.Guard` with a captured stderr and asserts that it is empty, that stdout is exact and that the exit code is 1.
- **F-06:** fixed as triaged. The comment at `CommandProcessor.cs:155-157` gives the correct reasons (A-22 sequential
  console, Hall Lock After Scheduling).

## 5. Traceability

No requirement changed apart from the F-03 sentence. The spec-to-test check passes: `tools/check_openspec.py`
reports "40 requirements checked: OK". None found.

## 6. Behaviour in code not in the spec

None found. The new `OpenStandard` adds no observable behaviour that the spec intends. Its side effects are covered
by F-01 and F-02.

## 7. Correctness and concurrency

F-01 (positioned I/O). The concurrency guarantee is verified by mutation. Nothing else found.

## 8. Error handling, style and architecture

F-02 (stale design note). Nothing else found. `dotnet format --verify-no-changes` is clean.

## 9. Build and tests from a clean checkout

All of these pass. Output is below.

## 10. Offline and no infrastructure

None found. No new dependencies were added.

## Probe outputs

`D` = `src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll` (current code). `O` = the scratch build
with Console streams on every OS (pre-fix behaviour).

**P-1: `script -q /dev/null dotnet D --file script.txt </dev/null | od -c`** (excerpt)
```
0000000    ^   D  \b  \b   C   i   n   e   m   a       S   e   a   t
...
0000360    f       c   o   m   m   a   n   d   s   .  \r  \n
ESC bytes: 0
```

**P-2: invalid args on a pty**
```
0000000    ^   D  \b  \b   E   r   r   o   r   :       I   n   v   a   l
...
0000160        f   i   l   e       m   o   d   e   .  \r  \n
ESC bytes: 0
```

**P-3: interactive on a pty** (`help`, `nope`, `exit` fed with delays): exit=1, banner, `> help`, the help text,
`> nope`, the error, `> exit`, `Goodbye.`. ESC bytes: 0.

**P-4: FIFO, incremental**
```
after partial "hel":     88 bytes (banner only)
after "p\nmov":        1108 bytes (help complete, "mov" pending)
after "ies\n":       ... "No movies.\n"
exit=0 stderr=0 bytes
```

**P-5: large output:** `2040088 big.file`; pipe output identical (`cmp`); `--file` output identical; `/dev/null`
stdout exit 0.

**P-6: fatal error to stderr (stdin = directory):** exit=2. In a pipe, stdout shows the banner and stderr shows
`Fatal error.`.

**P-7: interactive with `<&-`**
```
still running after 5s (hang)
dotnet 84841 0  PIPE 0x567d...  ->0xa9b3...
dotnet 84841 3  PIPE 0xa9b3...  ->0x567d...   (same process holds the other end)
```

**P-8: other closed streams:** `--file script.txt <&-` → correct output, exit=1. `>&-` → `Fatal error.`, exit=2.
`2>&-` with a fatal failure → exit=2.

**R-1: append (F-01a)**
```
$ echo PRE > app.out; dotnet D < m.txt >> app.out; cat app.out
Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands.
No movies.                                  <- "PRE" destroyed
$ (same with O)
PRE
Cinema Seat Booking. ...
No movies.
```

**R-2: shared stdout (F-01b)**
```
$ { echo BEFORE; dotnet D < m.txt; echo AFTER; } > shared.out; od -c shared.out
0000000    B   E   F   O   R   E  \n   A   F   T   E   R  \n       S   e
0000020    a   t       B   o   o   k   i   n   g   .  ...
$ (same with O)
BEFORE
Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands.
No movies.
AFTER
```

**R-3: `2>&1` to a file, fatal failure (F-01c)**
```
$ dotnet D < . > both.out 2>&1; od -c both.out
0000000    F   a   t   a   l       e   r   r   o   r   .  \n   o   o   k
0000020    i   n   g   .       A   l   l   ...
$ (same with O)
Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands.
Fatal error.
```

**R-4: stdin offset not advanced (F-01d)**
```
$ printf 'exit\nREMAINDER\n' > ex.txt; { dotnet D >/dev/null; cat; } < ex.txt
exit
REMAINDER
```

**R-5: candidate fix that picks Console streams for seekable descriptors:** under `script`, file mode emitted 2 ESC
bytes. macOS `lseek` succeeds on a TTY, so the TTY was classed as seekable. Rejected.

**R-6: candidate fix that picks Console streams for redirected descriptors:** fixes R-1 to R-3. But
`script -q /dev/null sh -c "dotnet V --file script.txt > out"` (stdout a file, stdin and stderr a TTY) writes
`ESC[?1h ESC=` to the terminal. Rejected, which is why F-01 suggests a P/Invoke `read`/`write` stream.

**R-7: broken pipe (F-02)**
```
$ dotnet D < help2000.txt | head -c 10   -> NEW exit=2 stderr=Fatal error.
$ dotnet O < help2000.txt | head -c 10   -> OLD exit=0 stderr=
```

### Regression command output

```
$ dotnet build -c Release --no-incremental
Build succeeded.
    0 Warning(s)
    0 Error(s)

$ dotnet format CinemaBooking.sln --verify-no-changes      (scratch copy, src identical to repo)
format exit=0

$ dotnet test        (5 runs)
Passed!  - Failed:     0, Passed:   216, Skipped:     0, Total:   216, Duration: 1 s - CinemaBooking.Tests.dll (net10.0)
(x5)

$ sh conformance/run.sh dotnet "$PWD/src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll"
...
PASS 029-file-mode-unicode-traps
Passed: 29, Failed: 0

$ python3 -I tools/check_openspec.py
40 requirements checked: OK
```

## Verdict

**FAIL.** There is one major finding: F-01, a regression introduced by the r1 F-01 fix. The positioned I/O on
redirected regular files corrupts stdout and stderr with `>>`, `2>&1` and grouped redirection. The r1 findings F-02
to F-06 are verified as fixed. The F-03 spec carve-out is justified and precise, and still needs owner approval
(D-016).

## Triage

### Triage entries (authoring agent, 2026-11-29)
| Finding | Response | Action |
|---|---|---|
| F-01 | Accept | New `PosixFdStream`: libc `read`/`write` via classic `DllImport` (no csproj change), `EINTR` retry, partial-write loop. Probes: `>>` appends; grouped output stays in order; no ESC on a pty; 29/29 conformance. New process-level test `SessionTests.RedirectionSharesFileOffset`. Mutation check: it fails with the r1 `FileStream` version. design.md updated. |
| F-02 | Accept | design.md broken-pipe note rewritten |
| F-03 | Accept in part | Table order matches the source. The scenario table notes the strengthening test. Not done: re-booking released seats inside the 100-thread test. A cancel and a re-book of the same seat racing has a non-deterministic result, so it could only assert "≤ 1 re-book and taken = active", which the 1x1 test already asserts over 100 trials, and both are under the same single lock. |

Observation: after `exit`, the program may already have read input beyond the `exit` line, because input is read in
chunks. So in `{ app; cat; } < file`, `cat` does not see the remaining lines. Buffered readers in other languages
behave the same way, and the spec does not pin input consumption beyond `exit`.
