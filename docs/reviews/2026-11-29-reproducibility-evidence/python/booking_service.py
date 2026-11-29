"""Thread-safe, in-memory cinema domain: hall, movies, showings, bookings.

Every public method runs entirely under one explicit lock, so each operation is
atomic with respect to every other one (booking/No Double Booking). No method
relies on the interpreter lock for correctness.
"""

from __future__ import annotations

import datetime as _dt
import threading
from dataclasses import dataclass, field

MAX_END_MINUTE = _dt.date(9999, 12, 31).toordinal() * 1440 + 23 * 60 + 59


class DomainError(Exception):
    """A specified error. ``message`` is the full line without the trailing newline."""

    def __init__(self, message: str) -> None:
        super().__init__(message)
        self.message = message


def ascii_fold(text: str) -> str:
    """Case-fold ASCII letters only (Text Conventions)."""
    return "".join(chr(ord(c) + 32) if "A" <= c <= "Z" else c for c in text)


def format_minute(total: int) -> str:
    """Format an absolute minute count as ``yyyy-MM-dd HH:mm`` (4-digit year)."""
    day, rem = divmod(total, 1440)
    d = _dt.date.fromordinal(day)
    return f"{d.year:04d}-{d.month:02d}-{d.day:02d} {rem // 60:02d}:{rem % 60:02d}"


def plural(n: int, word: str) -> str:
    return word if n == 1 else word + "s"


@dataclass(frozen=True)
class Movie:
    number: int
    title: str
    minutes: int

    @property
    def id(self) -> str:
        return f"M{self.number}"


@dataclass
class Showing:
    number: int
    movie: Movie
    start: int  # absolute minutes (date ordinal * 1440 + minute of day)
    held: set[tuple[int, int]] = field(default_factory=set)

    @property
    def id(self) -> str:
        return f"S{self.number}"

    @property
    def end(self) -> int:
        return self.start + self.movie.minutes

    def summary(self) -> str:
        return f"{self.movie.title}, {format_minute(self.start)} to {format_minute(self.end)} SGT"


@dataclass
class Booking:
    number: int
    showing: Showing
    name: str
    seats: tuple[tuple[int, int], ...]  # (row position, seat number), in seat order
    active: bool = True

    @property
    def id(self) -> str:
        return f"B{self.number}"


def seat_label(seat: tuple[int, int]) -> str:
    return f"{chr(ord('A') + seat[0] - 1)}{seat[1]}"


def seat_list(seats) -> str:
    return ", ".join(seat_label(s) for s in sorted(seats))


class CinemaService:
    def __init__(self) -> None:
        self._lock = threading.Lock()
        self.rows: int | None = None
        self.seats_per_row: int | None = None
        self._movies: dict[int, Movie] = {}
        self._showings: dict[int, Showing] = {}
        self._bookings: dict[int, Booking] = {}

    # --- hall -----------------------------------------------------------------
    def configure_hall(self, rows: int, seats_per_row: int) -> None:
        with self._lock:
            if self._showings:
                raise DomainError("Error: The hall cannot be changed after showings have been added.")
            self.rows, self.seats_per_row = rows, seats_per_row

    # --- movies ---------------------------------------------------------------
    def add_movie(self, title: str, minutes: int) -> Movie:
        with self._lock:
            folded = ascii_fold(title)
            for m in self._movies.values():
                if ascii_fold(m.title) == folded:
                    raise DomainError(f"Error: A movie titled '{m.title}' already exists ({m.id}).")
            movie = Movie(len(self._movies) + 1, title, minutes)
            self._movies[movie.number] = movie
            return movie

    def find_movie(self, number: int) -> Movie | None:
        with self._lock:
            return self._movies.get(number)

    def movies(self) -> list[Movie]:
        with self._lock:
            return [self._movies[k] for k in sorted(self._movies)]

    # --- showings -------------------------------------------------------------
    def add_showing(self, movie: Movie, start: int) -> Showing:
        """Date-time validity (including the end bound) is checked by the caller."""
        with self._lock:
            if self.rows is None:
                raise DomainError(
                    "Error: The hall has not been configured. Use 'hall <rows> <seatsPerRow>' first.")
            end = start + movie.minutes
            clashes = [s for s in self._showings.values() if s.start < end and start < s.end]
            if clashes:
                first = min(clashes, key=lambda s: (s.start, s.number))
                raise DomainError(f"Error: Showing overlaps with {first.id}: {first.summary()}.")
            showing = Showing(len(self._showings) + 1, movie, start)
            self._showings[showing.number] = showing
            return showing

    def find_showing(self, number: int) -> Showing | None:
        with self._lock:
            return self._showings.get(number)

    def showings(self) -> list[tuple[Showing, int, int]]:
        """(showing, available, total) ordered by start, then number."""
        with self._lock:
            total = self.rows * self.seats_per_row if self.rows is not None else 0
            ordered = sorted(self._showings.values(), key=lambda s: (s.start, s.number))
            return [(s, total - len(s.held), total) for s in ordered]

    def seat_map(self, showing: Showing) -> tuple[int, int, frozenset]:
        with self._lock:
            return self.rows, self.seats_per_row, frozenset(showing.held)

    # --- bookings -------------------------------------------------------------
    def book(self, showing: Showing, name: str, seats: list[tuple[int, int]]) -> Booking:
        """Atomically book all seats or none. Seats must already be valid and distinct."""
        with self._lock:
            taken = [s for s in seats if s in showing.held]
            if taken:
                raise DomainError(f"Error: Seat(s) already booked: {seat_list(taken)}.")
            booking = Booking(len(self._bookings) + 1, showing, name, tuple(sorted(seats)))
            showing.held.update(seats)
            self._bookings[booking.number] = booking
            return booking

    def cancel(self, number: int) -> Booking | None:
        with self._lock:
            booking = self._bookings.get(number)
            if booking is None:
                return None
            if not booking.active:
                raise DomainError(f"Error: Booking {booking.id} is already cancelled.")
            booking.showing.held.difference_update(booking.seats)
            booking.active = False
            return booking

    def find_booking(self, number: int) -> tuple[Booking, bool] | None:
        with self._lock:
            b = self._bookings.get(number)
            return None if b is None else (b, b.active)

    def active_bookings(self, showing: Showing) -> list[Booking]:
        with self._lock:
            return [self._bookings[k] for k in sorted(self._bookings)
                    if self._bookings[k].showing is showing and self._bookings[k].active]

    def held_seats(self, showing: Showing) -> frozenset:
        with self._lock:
            return frozenset(showing.held)
