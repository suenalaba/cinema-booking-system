"""Cinema Seat Booking console application (Python 3.12, standard library only).

Usage:
    python3 cinema.py                  # interactive mode (commands from standard input)
    python3 cinema.py --file <path>    # file mode (commands from the file)
"""

from __future__ import annotations

import datetime as _dt
import os
import re
import sys

from booking_service import (
    MAX_END_MINUTE, CinemaService, DomainError, ascii_fold, format_minute, plural, seat_label, seat_list,
)

BANNER = "Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands."
INVALID_ARGS = ("Error: Invalid command-line arguments. Run with no arguments for interactive mode, "
                "or with --file <path> for file mode.")
WS = " \t"

USAGE = {
    "hall": ("hall <rows> <seatsPerRow>", "Configure the hall (rows 1-26, seats per row 1-30)."),
    "add-movie": ("add-movie <title> <minutes>", "Add a movie (title 1-100 characters, duration 1-600 minutes)."),
    "movies": ("movies", "List all movies."),
    "add-showing": ("add-showing <movieId> <yyyy-MM-dd> <HH:mm>",
                    "Schedule a showing of a movie (date and time in SGT)."),
    "showings": ("showings", "List all showings."),
    "seats": ("seats <showingId>", "Show the seat map of a showing."),
    "book": ("book <showingId> <name> <seat> [<seat> ...]",
             'Book one or more seats, e.g. book S1 "Jane Doe" A1 A2.'),
    "cancel": ("cancel <bookingId>", "Cancel a booking and release its seats."),
    "booking": ("booking <bookingId>", "Show a booking."),
    "bookings": ("bookings <showingId>", "List the active bookings of a showing."),
    "help": ("help", "Show this help."),
    "exit": ("exit", "Exit the application."),
}
ARG_COUNT = {"hall": 2, "add-movie": 2, "movies": 0, "add-showing": 3, "showings": 0, "seats": 1,
             "book": 3, "cancel": 1, "booking": 1, "bookings": 1, "help": 0, "exit": 0}

RE_WHOLE = re.compile(r"[0-9]+", re.ASCII)
RE_SEAT = re.compile(r"([A-Za-z])([1-9][0-9]*)", re.ASCII)
RE_DATE = re.compile(r"([0-9]{4})-([0-9]{2})-([0-9]{2})", re.ASCII)
RE_TIME = re.compile(r"([0-9]{2}):([0-9]{2})", re.ASCII)
QUOTE_ERROR = "Error: Unterminated or malformed quoted text."


class TokenError(Exception):
    pass


def tokenise(line: str) -> list[str]:
    tokens, i, n = [], 0, len(line)
    while True:
        while i < n and line[i] in WS:
            i += 1
        if i >= n:
            return tokens
        if line[i] == '"':
            close = line.find('"', i + 1)
            if close < 0 or (close + 1 < n and line[close + 1] not in WS):
                raise TokenError
            tokens.append(line[i + 1:close])
            i = close + 1
        else:
            j = i
            while j < n and line[j] not in WS:
                if line[j] == '"':
                    raise TokenError
                j += 1
            tokens.append(line[i:j])
            i = j


def whole(token: str, lo: int, hi: int) -> int | None:
    """Arbitrary-precision whole-number check, immune to int-conversion digit limits."""
    if not RE_WHOLE.fullmatch(token):
        return None
    digits = token.lstrip("0") or "0"
    if len(digits) > len(str(hi)):
        return None
    value = int(digits)
    return value if lo <= value <= hi else None


def entity_number(token: str, prefix: str) -> int | None:
    m = re.fullmatch(r"[%s%s]([1-9][0-9]*)" % (prefix, prefix.lower()), token, re.ASCII)
    if not m or len(m.group(1)) > 18:  # more than 10^18 entities can never exist
        return None
    return int(m.group(1))


def printable_ascii(text: str, max_len: int) -> bool:
    return 1 <= len(text) <= max_len and all(" " <= c <= "~" for c in text)


def parse_start(date_tok: str, time_tok: str, minutes: int) -> int | None:
    dm, tm = RE_DATE.fullmatch(date_tok), RE_TIME.fullmatch(time_tok)
    if not dm or not tm:
        return None
    y, mo, d = (int(g) for g in dm.groups())
    hh, mi = (int(g) for g in tm.groups())
    if not (1 <= y <= 9999 and 1 <= mo <= 12 and hh <= 23 and mi <= 59):
        return None
    try:
        day = _dt.date(y, mo, d).toordinal()
    except ValueError:
        return None
    start = day * 1440 + hh * 60 + mi
    return start if start + minutes <= MAX_END_MINUTE else None


class Session:
    """Interprets command lines against one CinemaService."""

    def __init__(self, service: CinemaService | None = None) -> None:
        self.service = service or CinemaService()
        self.had_error = False
        self.finished = False
        self.fail_next = False  # test hook: makes the next command fail internally

    def execute(self, line: str) -> list[str]:
        stripped = line.strip(WS)
        if not stripped or stripped.startswith("#"):
            return []
        try:
            if self.fail_next:
                self.fail_next = False
                raise RuntimeError("injected fault")
            out = self._dispatch(line)
        except DomainError as e:
            out = [e.message]
        except Exception:  # Unexpected Error Containment
            out = ["Error: An unexpected error occurred."]
        if any(o.startswith("Error: ") for o in out):
            self.had_error = True
        return out

    def _dispatch(self, line: str) -> list[str]:
        try:
            tokens = tokenise(line)
        except TokenError:
            return [QUOTE_ERROR]
        keyword = ascii_fold(tokens[0])
        args = tokens[1:]
        if keyword not in USAGE:
            return [f"Error: Unknown command '{tokens[0]}'. Type 'help' for a list of commands."]
        need = ARG_COUNT[keyword]
        if (len(args) < need) if keyword == "book" else (len(args) != need):
            return [f"Error: Usage: {USAGE[keyword][0]}"]
        return getattr(self, "cmd_" + keyword.replace("-", "_"))(args)

    # --- lookups --------------------------------------------------------------
    def _showing(self, token: str):
        num = entity_number(token, "S")
        s = self.service.find_showing(num) if num is not None else None
        if s is None:
            raise DomainError(f"Error: Showing '{token}' not found.")
        return s

    # --- commands -------------------------------------------------------------
    def cmd_hall(self, args):
        rows = whole(args[0], 1, 26)
        if rows is None:
            raise DomainError("Error: Rows must be a whole number from 1 to 26.")
        seats = whole(args[1], 1, 30)
        if seats is None:
            raise DomainError("Error: Seats per row must be a whole number from 1 to 30.")
        self.service.configure_hall(rows, seats)
        total = rows * seats
        return [f"Hall configured: {rows} {plural(rows, 'row')} x {seats} {plural(seats, 'seat')} "
                f"({total} {plural(total, 'seat')})."]

    def cmd_add_movie(self, args):
        title = args[0].strip(WS)
        if not printable_ascii(title, 100):
            raise DomainError("Error: Title must be 1 to 100 printable ASCII characters.")
        minutes = whole(args[1], 1, 600)
        if minutes is None:
            raise DomainError("Error: Duration must be a whole number of minutes from 1 to 600.")
        m = self.service.add_movie(title, minutes)
        return [f"Movie {m.id} added: {m.title} ({m.minutes} min)."]

    def cmd_movies(self, args):
        movies = self.service.movies()
        if not movies:
            return ["No movies."]
        return [f"{m.id} | {m.title} | {m.minutes} min" for m in movies]

    def cmd_add_showing(self, args):
        num = entity_number(args[0], "M")
        movie = self.service.find_movie(num) if num is not None else None
        if movie is None:
            raise DomainError(f"Error: Movie '{args[0]}' not found.")
        start = parse_start(args[1], args[2], movie.minutes)
        if start is None:
            raise DomainError(f"Error: Invalid date/time '{args[1]} {args[2]}'. Use yyyy-MM-dd HH:mm (SGT).")
        s = self.service.add_showing(movie, start)
        return [f"Showing {s.id} added: {s.summary()}."]

    def cmd_showings(self, args):
        rows = self.service.showings()
        if not rows:
            return ["No showings."]
        return [f"{s.id} | {s.summary()} | {avail} of {total} available" for s, avail, total in rows]

    def cmd_seats(self, args):
        s = self._showing(args[0])
        rows, per_row, held = self.service.seat_map(s)
        width = 1 + 3 * per_row
        out = [f"Seat map for {s.id}: {s.summary()}",
               " " * max(0, (width - 6) // 2) + "SCREEN",
               " " + "".join(f"{n:>3}" for n in range(1, per_row + 1))]
        for r in range(1, rows + 1):
            out.append(chr(ord("A") + r - 1)
                       + "".join("  X" if (r, n) in held else "  ." for n in range(1, per_row + 1)))
        total = rows * per_row
        out += ["Legend: . = available, X = booked", f"Available: {total - len(held)} of {total}"]
        return out

    def cmd_book(self, args):
        s = self._showing(args[0])
        name = args[1].strip(WS)
        if not printable_ascii(name, 50):
            raise DomainError("Error: Customer name must be 1 to 50 printable ASCII characters.")
        tokens = args[2:]
        parsed = []
        for t in tokens:
            m = RE_SEAT.fullmatch(t)
            if not m:
                raise DomainError(
                    f"Error: Invalid seat '{t}'. Use a row letter followed by a seat number, e.g. A1.")
            parsed.append((m.group(1).upper(), m.group(2)))
        rows, per_row = self.service.rows, self.service.seats_per_row  # hall is locked once S exists
        seats = []
        for letter, digits in parsed:
            row = ord(letter) - ord("A") + 1
            if row > rows or len(digits) > 2 or int(digits) > per_row:
                row_range = "row A" if rows == 1 else f"rows A-{chr(ord('A') + rows - 1)}"
                seat_range = "seat 1" if per_row == 1 else f"seats 1-{per_row}"
                raise DomainError(f"Error: Seat '{letter}{digits}' does not exist in this hall "
                                  f"({row_range}, {seat_range}).")
            seats.append((row, int(digits)))
        seen = set()
        for seat in seats:
            if seat in seen:
                raise DomainError(f"Error: Seat '{seat_label(seat)}' was requested more than once.")
            seen.add(seat)
        b = self.service.book(s, name, seats)
        return [f"Booking {b.id} confirmed: {b.name}, {s.id}, seats {seat_list(b.seats)}."]

    def cmd_cancel(self, args):
        num = entity_number(args[0], "B")
        b = self.service.cancel(num) if num is not None else None
        if b is None:
            raise DomainError(f"Error: Booking '{args[0]}' not found.")
        return [f"Booking {b.id} cancelled. Seats released: {seat_list(b.seats)}."]

    def cmd_booking(self, args):
        num = entity_number(args[0], "B")
        found = self.service.find_booking(num) if num is not None else None
        if found is None:
            raise DomainError(f"Error: Booking '{args[0]}' not found.")
        b, active = found
        return [f"Booking {b.id}",
                f"Status: {'Active' if active else 'Cancelled'}",
                f"Customer: {b.name}",
                f"Showing: {b.showing.id}, {b.showing.summary()}",
                f"Seats: {seat_list(b.seats)}"]

    def cmd_bookings(self, args):
        s = self._showing(args[0])
        active = self.service.active_bookings(s)
        if not active:
            return [f"No active bookings for {s.id}."]
        return [f"{b.id} | {b.name} | {seat_list(b.seats)}" for b in active]

    def cmd_help(self, args):
        return ["Available commands:"] + [f"  {u:<46}{d}" for u, d in USAGE.values()]

    def cmd_exit(self, args):
        self.finished = True
        return ["Goodbye."]


# --- I/O ------------------------------------------------------------------------

def stdin_is_terminal() -> bool:
    """POSIX: isatty(0). Windows: a console-mode query on the stdin handle succeeds."""
    if os.name == "nt":
        try:
            import ctypes
            import msvcrt
            mode = ctypes.c_uint32()
            handle = msvcrt.get_osfhandle(0)
            return bool(ctypes.windll.kernel32.GetConsoleMode(handle, ctypes.byref(mode)))
        except Exception:
            return False
    try:
        return os.isatty(0)
    except OSError:
        return False


def read_lines(stream):
    """Yield decoded lines: split on LF only, strip one CR before LF or at end, drop a leading BOM.

    Splitting happens on raw bytes; LF (0x0A) never occurs inside a multi-byte UTF-8 sequence, and
    it ends any ill-formed subpart, so per-line decoding equals whole-stream decoding. Python's
    'replace' handler substitutes maximal subparts (Unicode ch. 3 / WHATWG).
    """
    first = True
    while True:
        raw = stream.readline()
        if not raw:
            return
        if raw.endswith(b"\n"):
            raw = raw[:-1]
        if raw.endswith(b"\r"):
            raw = raw[:-1]  # CR before LF, or CR at the very end of the input
        if first:
            first = False
            if raw.startswith(b"\xef\xbb\xbf"):
                raw = raw[3:]
        yield raw.decode("utf-8", errors="replace")


def main(argv: list[str]) -> int:
    out = sys.stdout.buffer

    def write(text: str) -> None:
        out.write(text.encode("utf-8", errors="surrogateescape"))

    if not argv:
        source, prompt = sys.stdin.buffer, stdin_is_terminal()
    elif len(argv) == 2 and argv[0] == "--file":
        try:
            source, prompt = open(argv[1], "rb"), False
        except (OSError, ValueError):
            write(f"Error: Cannot read file '{argv[1]}'.\n")
            out.flush()
            return 2
    else:
        write(INVALID_ARGS + "\n")
        out.flush()
        return 2

    session = Session()
    write(BANNER + "\n")
    lines = read_lines(source)
    try:
        while not session.finished:
            if prompt:
                write("> ")
            out.flush()
            try:
                line = next(lines)
            except StopIteration:
                break
            for text in session.execute(line):
                write(text + "\n")
        out.flush()
    except (BrokenPipeError, KeyboardInterrupt):
        raise
    except Exception:
        try:
            out.flush()
        except Exception:
            pass
        try:
            sys.stderr.write("Fatal error.\n")
            sys.stderr.flush()
        except Exception:
            pass
        return 2
    finally:
        if source is not sys.stdin.buffer:
            source.close()
    return 1 if session.had_error else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
