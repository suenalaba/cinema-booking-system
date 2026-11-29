# Assumptions and trade-offs

This note summarises the assumptions with the most visible effect on users. The full list, each with its rationale,
trade-off and rejected alternatives, is in `docs/requirements.md` §5 (`A-NN`); process and tooling decisions are in
`docs/decisions.md`.

- **No clock (A-02).** The system has no notion of the current date or time, so showings and bookings in the past are
  accepted. This keeps every output independent of the run date, so it is byte-for-byte reproducible. The cost is that
  nothing stops a booking for a showing that has already happened.
- **No automatic seat allocation (A-11).** The operator always names the seats. This avoids choosing between
  competing "best seat" policies, at the cost of manual choice.
- **One command source per session (A-17, A-25).** The user chooses interactive mode (standard input) or file mode
  (`--file <path>`). Both use the same interpreter, so output is identical. A file cannot be run and then continued
  interactively in the same session. Workarounds: `cat setup.txt - | <app>`, or paste the script's lines into an
  interactive session. Any other argument list is rejected, so `app setup.txt` cannot silently ignore the file.
- **Fixed-offset SGT (A-26).** All times are Singapore Time, a fixed UTC+08:00 offset on every date, entered and shown
  as wall-clock values and labelled `SGT`. No time-zone database is needed and the host time zone has no effect.
  Singapore's historical offsets (e.g. UTC+07:30 before 1982) are deliberately ignored, and times cannot be entered in
  other zones.
- **In-memory only (A-21).** All state is lost when the program exits. Two copies of the program running at once keep
  separate seat inventories; single-instance use is assumed. File mode makes setup repeatable.
- **Concurrency at service level (A-22).** The no-double-booking guarantee is enforced by a single lock in
  `CinemaService` and proved by multi-threaded tests (`dotnet test --filter FullyQualifiedName~Concurrency`). The
  console itself executes one line at a time, so concurrency cannot be demonstrated from it.
- **ASCII text (A-24).** Titles and customer names are printable ASCII; whitespace means only space and tab. This pins
  behaviour that would otherwise differ between languages and avoids Unicode normalisation issues, at the cost of
  accented or non-Latin titles and names.
