# Implementation review r3: add-cinema-seat-booking

- **Mode:** `implementation`
- **Round:** 3, the last round before arbitration. Checks the r2 triage (D-034): `PosixFdStream`, the new
  process-level test, the design.md updates. Also looks for regressions.
- **Reviewer:** a fresh, independent sub-agent that has not seen this project before
- **Date:** 2026-11-29
- **Platform probed:** macOS (Darwin 23.4.0), .NET SDK 10.0.404, runtime 10.0.15. Docker was not running, so Linux
  (glibc and musl) was checked by reading the runtime's behaviour (see §1.6), not by running it. Windows was checked
  by reading the code only.

## Inputs

```
f75afc088ebe57525eeddea81e65b587d44c0c92e63d5222692b5eb117f3a5eb  docs/reviews/2026-11-29-implementation-add-cinema-seat-booking-r2.md
575ab7f3579e12e89a2a644ec173c6216c90266ff9726f66c0d5adf531fec7cf  docs/decisions.md
ede2dde4c148da0d61f4c857394d9acd420046b369487b9ef74dc2ab7cee6119  CLAUDE.md
6186ed9d41efeca70e58edf2cb6901019d7ab9e8b1a78f078b2c82832ed0a506  .claude/skills/adversarial-review/SKILL.md
7df15e1aa7633ffbda6b9656b9729e404b543a37174a0612eb8e1be094c8effa  test.md
b0d96f89942adeffb1a1aeb8e6475fc68441abd838e5f7df18ad52070c67cd01  src/CinemaBooking.Cli/PosixFdStream.cs
7c54e7f12eff1aac528da23be7b027739df70c26f52a9ffff33dd3efcab06307  src/CinemaBooking.Cli/Program.cs
bfdcaed37512f1662db387bb96d7ced825bd5d03ec45f3c262624817d6ccb03b  src/CinemaBooking.Cli/App.cs
6292610637c63061b1363a95d09359c7094f483e64a01049bdc9155ea945dce3  src/CinemaBooking.Cli/InputReader.cs
d07878de7960527ee74dadb84b578998b998ad0d3dc05e5b7762d84851c4a53e  src/CinemaBooking.Cli/CinemaBooking.Cli.csproj
9f3fa0a33fdbba0b1bd94eceb473733b4c4e3658eaf83215fd1ce78a7c3824d7  Directory.Build.props
aaebff17b39baeec15e33fab14f31d6a28a725b9790631f3844f6fa379ed43ff  tests/CinemaBooking.Tests/SessionTests.cs
85f84d2e077521989d97010b0c2d0025509c7caa1d413e9f48b36efcc925bb87  tests/CinemaBooking.Tests/CinemaServiceConcurrencyTests.cs
9a64e683b339d96f9a9fab8bd27159c4ae3ac5f65ab7dd0e4db665c8e42a14c5  openspec/changes/add-cinema-seat-booking/design.md
0fb2b28f6fb9b08753d47728abead447e0a8bfcbedd5c073e3ec64600476298d  openspec/changes/add-cinema-seat-booking/specs/console-session/spec.md
30c73af3a3eb408fd4c84a3573822dd407f97354cf2200e118d3adae809f6c43  conformance/run.sh
```

All mutation and comparison builds were done in a scratch copy (`copy/` in the session scratchpad). Before each
run, `diff -r` confirmed the copy matched the repo apart from the one change under test. Apart from this report,
nothing in the repo was changed. The repo's `bin/`/`obj/` were rebuilt by the normal `dotnet build`/`dotnet test`
commands.

## Findings

| ID | Severity | Location | Finding | Suggested fix or question |
|---|---|---|---|---|
| F-01 | minor | `src/CinemaBooking.Cli/PosixFdStream.cs:60-72` (`Write`), `ThrowUnlessInterrupted` | **`EAGAIN` on a non-blocking stdout is treated as fatal.** If the inherited stdout has `O_NONBLOCK` set (a pipe or TTY shared with a process that set it), `write` returns `EAGAIN` once the pipe buffer is full. The program then prints `Fatal error.` and exits 2 after exactly 65,536 bytes (probe Q-12). The previous `Console.OpenStandardOutput()` stream polls on `EAGAIN`, so it delivered all 2,040,088 bytes and exited 0 (same probe, scratch build). The spec carve-out ("when standard output cannot be written … is platform-defined") arguably covers this, and plain-`write` implementations in other languages (Python, GNU `cat`) fail the same way. So this is not a contract violation, but it is a robustness regression compared with r1 and r0, and design.md doesn't mention it. A non-blocking **stdin** fails in both old and new builds (Q-13), so it is not a regression. | Either retry on `EAGAIN` by calling `poll(fd, POLLOUT)` (or `POLLIN` for reads). `EAGAIN` is 35 on macOS/BSD and 11 on Linux, so the value has to be chosen per OS. Or keep the current behaviour and extend the design.md broken-pipe note: "a non-blocking stdout that would block (`EAGAIN`) is also fatal; allowed by the same carve-out". |
| F-02 | minor | `tests/CinemaBooking.Tests/SessionTests.cs:395-422` (`RedirectionSharesFileOffset`) | Robustness of the new process-level test: (a) It runs `dotnet` from `PATH`. With `PATH=/usr/bin:/bin` and `dotnet` called by full path, the test fails with the misleading `Actual: "LOG\nAFTER\n"` (probe T-2), not an error saying dotnet was missing. (b) `Assert.Equal(0, process.ExitCode)` checks the exit status of the **shell**, which is the exit status of the last command, `echo AFTER`. It never sees the CLI's exit code, which is why the exit-code check still passed in (a). (c) When `WaitForExit(60_000)` times out, the child is never killed, and `finally` then deletes the directory while the child may still be writing to it. (d) If the assembly path contains a `'`, the quoting breaks (cosmetic). The test does fail against the r1 `FileStream` version (§3), so its main purpose is met. | Use `Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet"`, which `dotnet test` sets. Capture the CLI's status inside the script (e.g. `… >> out; s=$?; echo AFTER; exit $s`). Call `process.Kill(true)` before the timeout assertion fails. |
| F-03 | minor | `openspec/changes/add-cinema-seat-booking/design.md:357-367` | The new top-level `PosixFdStream` bullet was inserted between Program's sub-bullets. As a result, `internal static Stream OpenForReading(string path)` and the broken-pipe Note are now indented under `PosixFdStream`. Read literally, design.md puts `OpenForReading` on the wrong type, and design.md is the regeneration source. Code has it on `Program` (`Program.cs:62`). Also, the Cli responsibility list (`design.md:166-173`) doesn't mention standard-stream access. Cosmetic: the design gives the attribute as `[DllImport("libc", SetLastError = true)]`, while the code also sets `EntryPoint` and names the methods `SysRead`/`SysWrite`. | Move the `PosixFdStream` bullet after the Program bullets (or into its own `### PosixFdStream` subsection) so `OpenForReading` and the Note sit under `Main`/Program again. Optionally name the extern methods. |

No blocker or major findings.

## 1. Focus: `PosixFdStream.cs` and `Program.cs`

1. **Pinning.** For a blittable `ref byte` parameter, the classic `DllImport` marshaller passes the pointer directly
   and pins it (a `pinned` local in the IL stub) for the length of the call. Heap arrays (`StreamWriter`'s and
   `InputReader`'s `byte[]`) are therefore pinned for the duration of the call. Stack spans need no pinning. Correct.
   None found.
2. **errno.** `SetLastError = true` together with `Marshal.GetLastPInvokeError()` (.NET 6+) is the documented pair.
   `EINTR` is 4 on both Linux and macOS (also on the BSDs). `ThrowUnlessInterrupted` reads errno right after the
   failed call, with nothing in between that could overwrite it. Correct. In practice `EINTR` is rare, because the
   runtime installs its handlers with `SA_RESTART`, but retrying is harmless. None found.
3. **Partial writes.** `buffer = buffer[(int)n..]` and the loop runs until the buffer is empty. `n <= buffer.Length
   <= int.MaxValue`, so the cast is safe. `nint` matches `ssize_t`/`size_t` on LP64 and ILP32. Correct.
   Theoretical only: if `write` returned 0 for a non-zero count, the loop would never end. POSIX allows that only for
   `count == 0` on regular files, pipes and TTYs, so this is not raised as a finding.
4. **Empty span / `MemoryMarshal.GetReference`.** `Read` returns 0 before it touches the reference.
   `Write`'s `while (!buffer.IsEmpty)` means a zero-length `write` is never issued, and the possibly-null reference
   of a default span is never passed. Correct. None found.
5. **Errors other than EINTR** become `IOException` (`I/O error (errno N).`). `Guard` turns that into
   `Fatal error.` with exit 2. `EPIPE`: confirmed (Q-9, Q-10). `EAGAIN`: see F-01.
6. **Resolving the `libc` library name.**
   - macOS: works (every probe). `libcoreclr.dylib` (10.0.15) contains the strings `libc` and
     `/usr/lib/libc.dylib` next to each other. This is the CoreCLR PAL special case in `LoadLibrary`, which maps the
     exact name `libc` to `/usr/lib/libc.dylib` on Apple, `LIBC_SO` (`libc.so.6`) on glibc, `libc.so.7` on
     FreeBSD, and `libc.so` elsewhere.
   - Linux glibc: the probe order tries `libc.so` first, which may be a linker script or missing without
     `libc6-dev`. It falls through to the bare `libc`, which the PAL maps to `libc.so.6`. This works without dev
     packages. The same mechanism is behind the widely used `DllImport("libc")` in Microsoft's own packages.
   - Linux musl (Alpine): `LIBC_SO` is a glibc header constant, so the PAL uses `libc.so`. musl's dynamic linker
     resolves any `libc.so*` name to itself.
   - **Not run on Linux** (no Docker daemon). This is inferred from the runtime source and the macOS binary.
     None found.
7. **As a `Stream`.**
   - `CanRead`/`CanWrite` are exclusive and set by `access`. `StreamWriter` requires `CanWrite` (fd 1 and 2).
     `InputReader` calls `Read(byte[], int, int)` (`InputReader.cs:54`), which is overridden.
   - `StreamWriter.Flush` calls `Write(ReadOnlySpan<byte>)` on .NET Core, which is overridden. The array overload
     is overridden too. `ReadByte`/`WriteByte` and the async defaults go through these overrides.
   - `Flush` does nothing, which is correct for an unbuffered stream.
   - `Dispose` isn't overridden, so disposing the writer never closes fd 0, 1 or 2. Correct.
   - `Seek`/`Length`/`Position` throw `NotSupportedException`, consistent with `CanSeek = false`.
   - None found.
8. **Windows path.** `OpenStandard` returns `Console.OpenStandard*` on Windows, the same as before r1. The P/Invoke
   is resolved lazily on first call, so `PosixFdStream` is never touched and `libc` is never loaded on Windows. The
   Windows-only encoding block is unchanged. None found (reviewed by reading).
9. **`Console.IsInputRedirected`** still runs on POSIX. It doesn't trigger terminal initialisation: no ESC bytes
   appear in any pty probe. None found.

## 2. Focus: probing the built binary

All probes passed apart from F-01 (non-blocking stdout). Outputs are below.

- `>>` appends (Q-1). Grouped output stays in order (Q-2). `2>&1` with a fatal failure gives banner then
  `Fatal error.`, with both `>` and `>>` (Q-3, Q-3b).
- `/dev/null` as stdout or stdin works (Q-5). Pipes give identical bytes (Q-6, Q-8).
- No ESC bytes on a pty in file mode, with invalid arguments, with stdout to a file while stdin and stderr are TTYs,
  or in interactive mode (Q-7).
- Incremental processing works:
  - the banner arrives before any input;
  - a partial line gives no output;
  - each response is flushed before the next read (coprocess Q-11, FIFO with a slow writer Q-11b).
- Large output: 2000 × `help` is 2,040,088 bytes (88 + 2000 × 1020), identical through a file, a pipe and
  `--file` (Q-8).
- SIGPIPE is ignored by the .NET runtime, so the process is not killed by the signal (Python reports return code 2,
  not −13). `write` returns `EPIPE`, which gives `Fatal error.` and exit 2, as design.md describes (Q-9, Q-10).
- Stdin offset (Q-4): after `exit`, `cat` sees nothing, because input is read in chunks. This matches the r2
  observation note, and the spec does not pin input consumption beyond `exit`. Agreed, not a finding.

## 3. Focus: tests

- `RedirectionSharesFileOffset` passes against the real code.
- **Mutation check (scratch copy):** `OpenStandard` was changed back to the r1
  `new FileStream(new SafeFileHandle((IntPtr)fd, false), access, 0)`. The test **fails**
  (`Expected: "LOG\nCinema Seat Booking…"`, `Actual: "Cinema Seat Booking…"`). The test catches the r2 regression.
- **Second mutation:** `OpenStandard` was changed to `Console.OpenStandard*` on every OS (the pre-r1 code). The test
  passes, which is expected: this test doesn't cover the ESC-byte regression (r1 F-01). No automated pty test exists.
  That is acceptable given the manual checks, but worth knowing.
- **Robustness:** see F-02. Temp cleanup happens in `finally`, which is fine. The 60 s timeout is generous. The test
  depends on `dotnet` being on `PATH`, and its exit-code assertion checks the wrong process.
- **r2 F-03 partial rebuttal: agree.**
  - A cancel and a re-book of the same seat racing under one coarse lock has a winner that depends on scheduling.
    The strongest assertion that holds every time is "at most one re-book succeeds per released seat, and taken
    seats = seats of active bookings". `ConcurrentCancellationAndBooking` already asserts this over 100 trials.
  - The re-book path (`Book`) and the release path (`Cancel`) run under the same `_gate` as in the 100-thread test.
    So adding re-books there would only repeat that assertion on the same lock.
  - r2's mutation results (removing the lock from `Book` or from `Cancel` is caught) show that the suite as it stands
    detects the relevant faults.
  - The concurrency table order now matches the source order (`CinemaServiceConcurrencyTests.cs:19,37,70,92`).

## 4. Focus: design.md matches the code

- Layout: `PosixFdStream.cs` is listed and present. The Cli, Core and Tests file lists match the directories exactly.
  None found.
- §Program:
  - `Main`, `Guard`, `OpenStandard` (Windows: console streams; elsewhere: `new PosixFdStream(fd, access ==
    FileAccess.Read)`) and `OpenForReading` match the code.
  - The rationale for rejecting `FileStream` is accurate.
  - The broken-pipe Note is accurate (Q-9).
  - The nesting is wrong (F-03).
- `PosixFdStream` description: primary constructor, unbuffered, non-seekable, `DllImport("libc", SetLastError =
  true)`, `ref byte`, EINTR = 4, partial-write loop, `IOException`, no-op `Flush`. It matches, except that the
  description doesn't name `EntryPoint`/`SysRead`/`SysWrite` (F-03, cosmetic). It doesn't mention `EAGAIN` (F-01).
- Test notes: `RedirectionSharesFileOffset` is described correctly (POSIX only, `/bin/sh -c`, `>>` plus grouping,
  exact content). None found.
- Concurrency table: four rows in source order, setups and thread counts match. "Removing the lock from `Cancel` must
  make it fail" is consistent with r2's mutation result. None found.
- `RunsOffline` says the runtime projects use "no network, process or file APIs other than the command file". The
  libc `read`/`write` on fd 0, 1 and 2 are standard-stream I/O, not file APIs in that sense. Not a finding.

## 5. Regression

```
$ dotnet build -c Release --no-incremental
Build succeeded.
    0 Warning(s)
    0 Error(s)

$ dotnet format CinemaBooking.sln --verify-no-changes        (scratch copy, diff -r identical to repo)
format-exit=0

$ dotnet test        (3 runs)
Passed!  - Failed:     0, Passed:   217, Skipped:     0, Total:   217, Duration: 1 s - CinemaBooking.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   217, Skipped:     0, Total:   217, Duration: 1 s - CinemaBooking.Tests.dll (net10.0)
Passed!  - Failed:     0, Passed:   217, Skipped:     0, Total:   217, Duration: 2 s - CinemaBooking.Tests.dll (net10.0)

$ sh conformance/run.sh dotnet "$PWD/src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll"
...
PASS 029-file-mode-unicode-traps
Passed: 29, Failed: 0

$ python3 -I tools/check_openspec.py
40 requirements checked: OK
```

`TreatWarningsAsErrors` is on (`Directory.Build.props`), so a clean build also means no analyzer warnings for the
P/Invoke declarations. The csproj is unchanged, as D-034 states (no `AllowUnsafeBlocks`).

## 6. Previously settled (r1 / r2) sanity pass

- r1 F-01 (no terminal control sequences): still holds (Q-7).
- r1 F-02 (concurrency): `CinemaServiceConcurrencyTests` is unchanged since r2 (same hash). The 3 runs pass, and
  `CinemaService.cs` has 14 `lock (_gate)` sites.
- r1 F-03 (closed-stream carve-out): the spec sentence is still at `console-session/spec.md:332`, with the same hash
  as r2.
- r1 F-04: no literal U+FEFF or U+FFFD in any `.cs` file. `InputReader.cs:76` and `InputReaderTests.cs` use
  `﻿`/`�` escapes. The non-ASCII characters that remain in tests are visible test data (`٥`, `É`, `ı`, the
  Kelvin sign), which is intended.
- r1 F-05: `LowercaseIdentifierAccepted`, `ErrorsGoToStandardOutput`, `InputReadFailureIsFatal(InFileMode)` are
  present.
- r1 F-06: the comment at `CommandProcessor.cs:154-156` is present.
- r2 F-02: the design.md broken-pipe note is rewritten and accurate.
- None found.

## Other mode checks

- **Traceability:** no requirement changed. `check_openspec.py` reports 40 requirements, OK. None found.
- **Behaviour not in the spec:** None found. F-01 falls within the platform-defined carve-out.
- **Offline / no infrastructure:** None found. libc is part of the OS, and no package was added.
- **Decision documentation (D-034):** the Why and Trade-off are specific and true. The `app | head` trade-off is
  confirmed by Q-9. The Trade-off doesn't mention the `EAGAIN` behaviour (F-01). None found beyond that.

## Probe outputs

`D` = `src/CinemaBooking.Cli/bin/Release/net10.0/CinemaBooking.Cli.dll` (current code). `O` = the scratch build with
`Console.OpenStandard*` on every OS (pre-r1 behaviour), used only for comparison.

**Q-1: append**
```
$ echo PRE > app.out; dotnet D < m.txt >> app.out; cat app.out
exit=0
PRE
Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands.
No movies.
```

**Q-2: grouped**
```
$ { echo BEFORE; dotnet D < m.txt; echo AFTER; } > shared.out; cat shared.out
BEFORE
Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands.
No movies.
AFTER
```

**Q-3 / Q-3b: `2>&1` with a fatal failure (stdin is a directory)**
```
$ dotnet D < . > both.out 2>&1          -> exit=2
Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands.
Fatal error.
$ echo PRE > both2.out; dotnet D < . >> both2.out 2>&1   -> exit=2
PRE
Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands.
Fatal error.
```

**Q-4: stdin offset after `exit`**
```
$ printf 'exit\nREMAINDER\n' > ex.txt; { dotnet D >/dev/null; cat; } < ex.txt
(cat printed nothing: input was consumed in a chunk; see r2 observation)
```

**Q-5: /dev/null**: `dotnet D < m.txt > /dev/null` gives exit=0. `dotnet D < /dev/null | od -c` gives the banner
only (0130 octal = 88 bytes).

**Q-6: pipe**: `dotnet D < m.txt | cat` gives byte-identical output.

**Q-7: pseudo-terminal (`script -q /dev/null …`)**
```
file mode (--file script.txt </dev/null)          ESC=0   (starts "^D\b\b" = script echoing EOF, then "Cinema Seat")
invalid args (--bogus)                            ESC=0   "Error: Invalid command-line arguments. ..."
stdout -> file, stdin/stderr tty                  ESC tty=0  ESC file=0
interactive (help / nope / exit with delays)      ESC=0
  1:Cinema Seat Booking. ...   2:> help   16:> nope   17:Error: Unknown command 'nope'. ...   18:> exit   19:Goodbye.
```

**Q-8: large output**
```
$ dotnet D < help2000.txt > big.file     exit=0   2040088 big.file
pipe-identical
filemode-identical
```

**Q-9: `| head -c 10`**
```
$ dotnet D < help2000.txt 2>err.txt | head -c 10
app=2 head=0
"Cinema Sea"
stderr=[Fatal error.]
```

**Q-10: SIGPIPE disposition** (Python `Popen`, read 10 bytes, close the pipe)
```
returncode 2 (negative = killed by signal) stderr b'Fatal error.\n'
```
The process isn't killed by SIGPIPE. `write` gets `EPIPE`.

**Q-11: coprocess, incremental**
```
1 before any input: b"Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands.\n"
2 after partial 'hel': b''
3 after 'p\n': 1020 bytes, ends b'                  Exit the application.\n'
4 after movies: b'No movies.\n'
5 after exit: b'Goodbye.\n'
rc 0 stderr b''
```

**Q-11b: FIFO with a slow writer** (`movies`, sleep 1, `help`, sleep 1, `exit`; second-of-minute stamp per line)
```
03 Cinema Seat Booking. All times
03 No movies.
04 Available commands:
05 Goodbye.
```

**Q-12: non-blocking stdout (F-01)**: pipe write end set to `O_NONBLOCK`, reader idle for 2 s, then drained
```
D: rc 2 bytes 65536   stderr b'Fatal error.\n'
O: rc 0 bytes 2040088 stderr b''
```

**Q-13: non-blocking stdin** (no data for 1.5 s)
```
D: rc 2 stdout <banner> stderr b'Fatal error.\n'
O: rc 2 stdout <banner> stderr b'Fatal error.\n'      (same: not a regression)
```

**T-1: mutation, r1 `FileStream` in `OpenStandard` (scratch copy)**
```
Failed CinemaBooking.Tests.SessionTests.RedirectionSharesFileOffset
 Assert.Equal() Failure: Strings differ
Expected: "LOG\nCinema Seat Booking. All times are SG"···
Actual:   "Cinema Seat Booking. All times are SGT (U"···
```
With `Console.OpenStandard*` on every OS: `Passed: 1`.

**T-2: test with `dotnet` not on PATH (F-02)**
```
$ env PATH=/usr/bin:/bin /opt/homebrew/bin/dotnet test --no-build --filter ~RedirectionSharesFileOffset
Failed ... Assert.Equal() Failure: Strings differ
Expected: "LOG\nCinema Seat Booking. All times are SG"···
Actual:   "LOG\nAFTER\n"
```
The exit-code assertion passed, because it checks the shell's last command.

**L-1: libc resolution evidence (macOS runtime binary)**
```
$ strings /usr/local/share/dotnet/shared/Microsoft.NETCore.App/10.0.15/libcoreclr.dylib | grep -n 'libc\.dylib\|^libc$'
4223:libc
4224:/usr/lib/libc.dylib
```

## Verdict

**PASS.** There are no blocker or major findings. The r2 F-01 regression is fixed:
- `>>`, `2>&1` and grouped redirections are correct;
- no ESC bytes appear on a pty;
- incremental flushing, large output and SIGPIPE/EPIPE handling all behave as design.md describes;
- the new test catches the r1 `FileStream` regression.

Three minor findings remain:
- F-01: `EAGAIN` on a non-blocking stdout is fatal (within the carve-out, but a robustness regression and not
  documented);
- F-02: robustness of the new process test;
- F-03: design.md bullet nesting.

## Triage

### Triage entries (authoring agent, 2026-11-29)
| Finding | Response | Action |
|---|---|---|
| F-01 | Accept (document) | design.md §PosixFdStream states that `EAGAIN` is not retried, giving a fatal error. This matches Python and `cat`, and falls within the platform-defined carve-out. No `poll` loop was added, to keep the interop minimal. |
| F-02 | Accept | Test uses `DOTNET_HOST_PATH ?? "dotnet"`, positional shell parameters (no quoting), asserts the CLI's own exit code, and kills the process tree on timeout |
| F-03 | Accept | design.md: `PosixFdStream` has its own section. `OpenForReading` and the broken-pipe note are back under Program. The Cli responsibilities list standard-stream access. EntryPoint and extern names are given. |

Verdict PASS. These fixes are mechanical (CLAUDE.md Rule 4) and get no further review round.
