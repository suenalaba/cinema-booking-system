"""Tests: multi-threaded booking guarantees (booking/No Double Booking), plus the session behaviours the
conformance suite cannot reach (prompt on a terminal, incremental output, fatal read failure, fault hook).

Run: python3 -m unittest discover -s impl
"""

import io
import os
import pty
import subprocess
import sys
import threading
import unittest
from unittest import mock

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import cinema  # noqa: E402
from booking_service import CinemaService, DomainError  # noqa: E402

CLI = os.path.join(os.path.dirname(os.path.abspath(__file__)), "cinema.py")
BANNER = cinema.BANNER + "\n"


def make_showing(rows=3, per_row=10):
    svc = CinemaService()
    svc.configure_hall(rows, per_row)
    movie = svc.add_movie("Up", 96)
    return svc, svc.add_showing(movie, 1000 * 1440)


def race(n, fn):
    barrier = threading.Barrier(n)
    results = [None] * n

    def run(i):
        barrier.wait()
        try:
            results[i] = fn(i)
        except DomainError as e:
            results[i] = e

    threads = [threading.Thread(target=run, args=(i,)) for i in range(n)]
    for t in threads:
        t.start()
    for t in threads:
        t.join()
    return results


def assert_consistent(tc, svc, showing):
    held = set()
    for b in svc.active_bookings(showing):
        tc.assertTrue(held.isdisjoint(b.seats))
        held.update(b.seats)
    tc.assertEqual(held, set(svc.held_seats(showing)))


class ConcurrencyTests(unittest.TestCase):
    def setUp(self):
        self._old = sys.getswitchinterval()
        sys.setswitchinterval(1e-6)  # force frequent thread switches

    def tearDown(self):
        sys.setswitchinterval(self._old)

    def test_concurrent_requests_for_one_seat(self):
        for _ in range(100):
            svc, s = make_showing()
            res = race(50, lambda i: svc.book(s, f"C{i}", [(1, 1)]))
            ok = [r for r in res if not isinstance(r, DomainError)]
            self.assertEqual(len(ok), 1)
            for r in res:
                if isinstance(r, DomainError):
                    self.assertEqual(r.message, "Error: Seat(s) already booked: A1.")
            assert_consistent(self, svc, s)

    def test_concurrent_cancellation_and_booking(self):
        for _ in range(100):
            svc, s = make_showing()
            b1 = svc.book(s, "Owner", [(1, 1)])

            def act(i):
                return svc.cancel(b1.number) if i == 0 else svc.book(s, f"C{i}", [(1, 1)])

            res = race(21, act)
            self.assertFalse(isinstance(res[0], DomainError))
            ok = [r for r in res[1:] if not isinstance(r, DomainError)]
            self.assertLessEqual(len(ok), 1)
            for r in res[1:]:
                if isinstance(r, DomainError):
                    self.assertEqual(r.message, "Error: Seat(s) already booked: A1.")
            assert_consistent(self, svc, s)

    def test_concurrent_overlapping_multi_seat_requests(self):
        sets = [[(1, 1), (1, 2)], [(1, 2), (1, 3)], [(1, 3), (1, 1)], [(2, 1), (2, 2)]]
        for _ in range(100):
            svc, s = make_showing()
            res = race(40, lambda i: svc.book(s, f"C{i}", sets[i % 4]))
            ok = [r for r in res if not isinstance(r, DomainError)]
            self.assertEqual(sum(1 for b in ok if b.seats[0][0] == 1), 1)
            self.assertEqual(sum(1 for b in ok if b.seats[0][0] == 2), 1)
            assert_consistent(self, svc, s)


class SessionTests(unittest.TestCase):
    def test_fault_hook_is_contained(self):
        s = cinema.Session()
        s.fail_next = True
        self.assertEqual(s.execute("movies"), ["Error: An unexpected error occurred."])
        self.assertEqual(s.execute("exit"), ["Goodbye."])
        self.assertTrue(s.had_error)

    def test_input_read_failure_is_fatal(self):
        class Broken:
            def readline(self):
                raise OSError("boom")

        out, err = io.BytesIO(), io.StringIO()
        fake_out = mock.Mock(buffer=out)
        with mock.patch.object(sys, "stdin", mock.Mock(buffer=Broken())), \
                mock.patch.object(sys, "stdout", fake_out), mock.patch.object(sys, "stderr", err), \
                mock.patch.object(cinema, "stdin_is_terminal", return_value=False):
            code = cinema.main([])
        self.assertEqual(code, 2)
        self.assertEqual(err.getvalue(), "Fatal error.\n")
        self.assertEqual(out.getvalue().decode(), BANNER)

    def test_terminal_shows_prompt(self):
        master, slave = pty.openpty()
        p = subprocess.Popen([sys.executable, CLI], stdin=slave, stdout=subprocess.PIPE)
        os.close(slave)
        os.write(master, b"movies\n\x04")
        out, _ = p.communicate(timeout=10)
        os.close(master)
        self.assertEqual(out.decode(), BANNER + "> No movies.\n> ")
        self.assertEqual(p.returncode, 0)

    def test_response_before_next_line(self):
        p = subprocess.Popen([sys.executable, CLI], stdin=subprocess.PIPE, stdout=subprocess.PIPE)
        p.stdin.write(b"movies\n")
        p.stdin.flush()
        self.assertEqual(p.stdout.readline().decode(), BANNER)
        self.assertEqual(p.stdout.readline().decode(), "No movies.\n")  # pipe still open
        p.stdin.close()
        p.wait(timeout=10)


if __name__ == "__main__":
    unittest.main()
