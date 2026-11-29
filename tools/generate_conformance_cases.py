"""Generates conformance/cases/ (spec artefacts). Dev-time tool only (D-018).

Usage: python3 tools/generate_conformance_cases.py [output-dir]   (default: conformance/cases)
Expected outputs are written literally from the specs; they are reviewed as part of the spec, not computed by an
implementation.
"""
import os, sys
root = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "conformance", "cases")
B = "Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands."
USAGE = [("hall <rows> <seatsPerRow>","Configure the hall (rows 1-26, seats per row 1-30)."),
("add-movie <title> <minutes>","Add a movie (title 1-100 characters, duration 1-600 minutes)."),
("movies","List all movies."),
("add-showing <movieId> <yyyy-MM-dd> <HH:mm>","Schedule a showing of a movie (date and time in SGT)."),
("showings","List all showings."),
("seats <showingId>","Show the seat map of a showing."),
("book <showingId> <name> <seat> [<seat> ...]",'Book one or more seats, e.g. book S1 "Jane Doe" A1 A2.'),
("cancel <bookingId>","Cancel a booking and release its seats."),
("booking <bookingId>","Show a booking."),
("bookings <showingId>","List the active bookings of a showing."),
("help","Show this help."),
("exit","Exit the application.")]
HELP = ["Available commands:"] + ["  " + u.ljust(46) + d for u, d in USAGE]
LEG = "Legend: . = available, X = booked"
ET = "Error: Title must be 1 to 100 printable ASCII characters."
ED = "Error: Duration must be a whole number of minutes from 1 to 600."
ER = "Error: Rows must be a whole number from 1 to 26."
ES = "Error: Seats per row must be a whole number from 1 to 30."
EL = "Error: The hall cannot be changed after showings have been added."
EH = "Error: The hall has not been configured. Use 'hall <rows> <seatsPerRow>' first."
EQ = "Error: Unterminated or malformed quoted text."
EN = "Error: Customer name must be 1 to 50 printable ASCII characters."
def edt(d,t): return f"Error: Invalid date/time '{d} {t}'. Use yyyy-MM-dd HH:mm (SGT)."
def unk(k): return f"Error: Unknown command '{k}'. Type 'help' for a list of commands."
INC = "Inception, 2026-12-01 19:00 to 2026-12-01 21:28 SGT"
A100 = "A"*100

def write(name, inp, out_lines, code, args=None):
    d = os.path.join(root, name); os.makedirs(d, exist_ok=True)
    if isinstance(inp, str): inp = inp.encode("utf-8")
    open(os.path.join(d,"input.txt"),"wb").write(inp)
    out = "".join(l + "\n" for l in out_lines).encode("utf-8")
    open(os.path.join(d,"expected-stdout.txt"),"wb").write(out)
    open(os.path.join(d,"expected-exit-code.txt"),"w",newline="\n").write(f"{code}\n")
    if args is not None:
        open(os.path.join(d,"args.txt"),"w",newline="\n").write("".join(a+"\n" for a in args))
    return d

write("001-golden", """hall 3 5
add-movie "Inception" 148
add-movie Up 96
add-showing M1 2026-12-01 19:00
add-showing m2 2026-12-01 20:00
add-showing M2 2026-12-01 21:28
book S1 "Alice Tan" A2 a1
book S1 Bob a2 B3
seats S1
showings
cancel B1
bookings S1
booking b1
exit
""", [B,"Hall configured: 3 rows x 5 seats (15 seats).","Movie M1 added: Inception (148 min).","Movie M2 added: Up (96 min).",
f"Showing S1 added: {INC}.",f"Error: Showing overlaps with S1: {INC}.","Showing S2 added: Up, 2026-12-01 21:28 to 2026-12-01 23:04 SGT.",
"Booking B1 confirmed: Alice Tan, S1, seats A1, A2.","Error: Seat(s) already booked: A2.",
f"Seat map for S1: {INC}","     SCREEN","   1  2  3  4  5","A  X  X  .  .  .","B  .  .  .  .  .","C  .  .  .  .  .",LEG,"Available: 13 of 15",
f"S1 | {INC} | 13 of 15 available","S2 | Up, 2026-12-01 21:28 to 2026-12-01 23:04 SGT | 15 of 15 available",
"Booking B1 cancelled. Seats released: A1, A2.","No active bookings for S1.",
"Booking B1","Status: Cancelled","Customer: Alice Tan",f"Showing: S1, {INC}","Seats: A1, A2","Goodbye."], 1)

write("002-session", 'help\n\n   \t\n# comment\n   # indented\nHELP extra\nDelete S1\n""\nexit now\nadd-movie "Up 96\nadd-movie Up"s 96\nadd-movie "Up"x 96\nbook S1 Bob\nseats "s 1"\nMoViEs\nexit\n',
 [B]+HELP+["Error: Usage: help",unk("Delete"),unk(""),"Error: Usage: exit",EQ,EQ,EQ,
 "Error: Usage: book <showingId> <name> <seat> [<seat> ...]","Error: Showing 's 1' not found.","No movies.","Goodbye."], 1)

write("003-hall", """hall 1 1
hall 003 05
hall 27 5
hall 0 5
hall x y
hall 5 0
hall 5 31
hall 99999999999999999999 5
hall 3 -1
hall 3
add-movie Up 96
add-showing M1 2026-12-01 10:00
hall 4 4
hall 30 4
hall 3 5
exit
""", [B,"Hall configured: 1 row x 1 seat (1 seat).","Hall configured: 3 rows x 5 seats (15 seats).",ER,ER,ER,ES,ES,ER,ES,
"Error: Usage: hall <rows> <seatsPerRow>","Movie M1 added: Up (96 min).","Showing S1 added: Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT.",
EL,ER,EL,"Goodbye."], 1)

write("004-movies", f"""movies
add-movie "  The Matrix " 0136
add-movie "   " 90
add-movie Ébène 90
add-movie "" 0
add-movie Up 601
add-movie Up 0
add-movie Dune 155
add-movie dune 166
add-movie dune 0
add-movie "the matrix" 136
add-movie Heat 170
add-movie "Pipe | Dream" 1
add-movie {"A"*101} 1
add-movie {A100} 600
add-movie "Tab\tTitle" 5
movies
exit
""", [B,"No movies.","Movie M1 added: The Matrix (136 min).",ET,ET,ET,ED,ED,"Movie M2 added: Dune (155 min).",
"Error: A movie titled 'Dune' already exists (M2).",ED,"Error: A movie titled 'The Matrix' already exists (M1).",
"Movie M3 added: Heat (170 min).","Movie M4 added: Pipe | Dream (1 min).",ET,f"Movie M5 added: {A100} (600 min).",ET,
"M1 | The Matrix | 136 min","M2 | Dune | 155 min","M3 | Heat | 170 min","M4 | Pipe | Dream | 1 min",f"M5 | {A100} | 600 min","Goodbye."], 1)

write("005-showings", """showings
add-movie Inception 148
add-movie Up 96
add-showing M7 bad bad
add-showing M1 2026-12-01 19:00
hall 3 5
add-showing M0 2026-12-01 19:00
add-showing M1 2026-02-29 10:00
add-showing M1 2026-12-01 9:00
add-showing M1 2026-13-01 10:00
add-showing M1 2026-12-01 24:00
add-showing M1 2026-12-01 10:60
add-showing M1 0000-01-01 10:00
add-showing M1 9999-12-31 23:00
add-showing M1 2026-12-01 19:00
add-showing M2 2026-12-01 20:00
add-showing M2 2026-12-01 17:30
add-showing M2 2026-12-01 17:24
add-showing M2 2026-12-01 21:28
add-showing M1 2026-12-01 18:00
add-showing m1 2026-12-31 23:00
add-showing M2 2001-01-01 10:00
add-showing M2 2028-02-29 00:00
add-showing M2 9999-12-31 22:23
showings
exit
""", [B,"No showings.","Movie M1 added: Inception (148 min).","Movie M2 added: Up (96 min).","Error: Movie 'M7' not found.",EH,
"Hall configured: 3 rows x 5 seats (15 seats).","Error: Movie 'M0' not found.",edt("2026-02-29","10:00"),edt("2026-12-01","9:00"),
edt("2026-13-01","10:00"),edt("2026-12-01","24:00"),edt("2026-12-01","10:60"),edt("0000-01-01","10:00"),edt("9999-12-31","23:00"),
f"Showing S1 added: {INC}.",f"Error: Showing overlaps with S1: {INC}.",f"Error: Showing overlaps with S1: {INC}.",
"Showing S2 added: Up, 2026-12-01 17:24 to 2026-12-01 19:00 SGT.","Showing S3 added: Up, 2026-12-01 21:28 to 2026-12-01 23:04 SGT.",
"Error: Showing overlaps with S2: Up, 2026-12-01 17:24 to 2026-12-01 19:00 SGT.",
"Showing S4 added: Inception, 2026-12-31 23:00 to 2027-01-01 01:28 SGT.","Showing S5 added: Up, 2001-01-01 10:00 to 2001-01-01 11:36 SGT.",
"Showing S6 added: Up, 2028-02-29 00:00 to 2028-02-29 01:36 SGT.","Showing S7 added: Up, 9999-12-31 22:23 to 9999-12-31 23:59 SGT.",
"S5 | Up, 2001-01-01 10:00 to 2001-01-01 11:36 SGT | 15 of 15 available",
"S2 | Up, 2026-12-01 17:24 to 2026-12-01 19:00 SGT | 15 of 15 available",
f"S1 | {INC} | 15 of 15 available",
"S3 | Up, 2026-12-01 21:28 to 2026-12-01 23:04 SGT | 15 of 15 available",
"S4 | Inception, 2026-12-31 23:00 to 2027-01-01 01:28 SGT | 15 of 15 available",
"S6 | Up, 2028-02-29 00:00 to 2028-02-29 01:36 SGT | 15 of 15 available",
"S7 | Up, 9999-12-31 22:23 to 9999-12-31 23:59 SGT | 15 of 15 available","Goodbye."], 1)

def seat_err(s): return f"Error: Seat '{s}' does not exist in this hall (rows A-C, seats 1-10)."
def bad_seat(s): return f"Error: Invalid seat '{s}'. Use a row letter followed by a seat number, e.g. A1."
write("006-booking", """hall 3 10
add-movie Inception 148
add-showing M1 2026-12-01 19:00
book S9 "" ZZ
book S01 Bob A1
book S1 "  " A1
book S1 "Ébène" A1
book S1 Bob A1 A01 1A
book S1 Bob Z9 A0
book S1 Bob a11
book S1 Bob D1
book S1 Bob A99999999999999999999
book S1 Bob A1 B1 b1 a1
book S1 "Alice Tan" A2 a1
book S1 Carol A10
book S1 Bob A10 B1 A2 A1
book S1 Bob B1
book S1 Dan C10 C2 B10
seats S1
exit
""", [B,"Hall configured: 3 rows x 10 seats (30 seats).","Movie M1 added: Inception (148 min).",f"Showing S1 added: {INC}.",
"Error: Showing 'S9' not found.","Error: Showing 'S01' not found.",EN,EN,bad_seat("A01"),bad_seat("A0"),seat_err("A11"),seat_err("D1"),
seat_err("A99999999999999999999"),"Error: Seat 'B1' was requested more than once.",
"Booking B1 confirmed: Alice Tan, S1, seats A1, A2.","Booking B2 confirmed: Carol, S1, seats A10.",
"Error: Seat(s) already booked: A1, A2, A10.","Booking B3 confirmed: Bob, S1, seats B1.","Booking B4 confirmed: Dan, S1, seats B10, C2, C10.",
f"Seat map for S1: {INC}","            SCREEN","   1  2  3  4  5  6  7  8  9 10",
"A  X  X  .  .  .  .  .  .  .  X","B  X  .  .  .  .  .  .  .  .  X","C  .  X  .  .  .  .  .  .  .  X",LEG,"Available: 23 of 30","Goodbye."], 1)

UP1 = "Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT"
write("007-cancel-lookup", """hall 2 3
add-movie Up 96
add-showing M1 2026-12-01 10:00
add-showing M1 2026-12-01 12:00
book S1 "Alice Tan" A1 A2
book S1 Bob B3
book S2 Carol A1
bookings S1
cancel b1
cancel B1
cancel B9
cancel X1
booking b1
booking B2
booking B0
bookings s1
bookings S2
bookings S3
book S1 Dave A1
seats S1
bookings S1
exit
""", [B,"Hall configured: 2 rows x 3 seats (6 seats).","Movie M1 added: Up (96 min).",f"Showing S1 added: {UP1}.",
"Showing S2 added: Up, 2026-12-01 12:00 to 2026-12-01 13:36 SGT.","Booking B1 confirmed: Alice Tan, S1, seats A1, A2.",
"Booking B2 confirmed: Bob, S1, seats B3.","Booking B3 confirmed: Carol, S2, seats A1.","B1 | Alice Tan | A1, A2","B2 | Bob | B3",
"Booking B1 cancelled. Seats released: A1, A2.","Error: Booking B1 is already cancelled.","Error: Booking 'B9' not found.","Error: Booking 'X1' not found.",
"Booking B1","Status: Cancelled","Customer: Alice Tan",f"Showing: S1, {UP1}","Seats: A1, A2",
"Booking B2","Status: Active","Customer: Bob",f"Showing: S1, {UP1}","Seats: B3","Error: Booking 'B0' not found.",
"B2 | Bob | B3","B3 | Carol | A1","Error: Showing 'S3' not found.","Booking B4 confirmed: Dave, S1, seats A1.",
f"Seat map for S1: {UP1}","  SCREEN","   1  2  3","A  X  .  .","B  .  .  X",LEG,"Available: 4 of 6","B2 | Bob | B3","B4 | Dave | A1","Goodbye."], 1)

write("008-eof-without-exit", "hall 1 1\nadd-movie Up 96\nadd-showing M1 2026-12-01 10:00\nseats S1",
 [B,"Hall configured: 1 row x 1 seat (1 seat).","Movie M1 added: Up (96 min).",f"Showing S1 added: {UP1}.",
 f"Seat map for S1: {UP1}","SCREEN","   1","A  .",LEG,"Available: 1 of 1"], 0)

write("009-encoding", b'\xef\xbb\xbfmovies\r\nCaf\xc3\xa9\r\nx\xffy\r\nseats "\xe2\x82"\r\na\rb\nexit\r\n',
 [B,"No movies.",unk("Café"),unk("x�y"),"Error: Showing '�' not found.",unk("a\rb"),"Goodbye."], 1)

EARGS = "Error: Invalid command-line arguments. Run with no arguments for interactive mode, or with --file <path> for file mode."
write("010-arguments-rejected", "movies\n", [EARGS], 2, args=["setup.txt"])

write("011-lines-after-exit", "exit\nnope\n", [B,"Goodbye."], 0)

write("012-empty-input", "", [B], 0)

write("013-wide-hall", "hall 1 12\nadd-movie Up 96\nadd-showing M1 2026-12-01 10:00\nseats S1\n",
 [B,"Hall configured: 1 row x 12 seats (12 seats).","Movie M1 added: Up (96 min).",f"Showing S1 added: {UP1}.",
 f"Seat map for S1: {UP1}","               SCREEN","   1  2  3  4  5  6  7  8  9 10 11 12","A  .  .  .  .  .  .  .  .  .  .  .  .",LEG,"Available: 12 of 12"], 0)
# --- Cross-language traps (review r2 F-06) ---
F = "\ufffd"
for raw, n in ((b"\xc0\xaf", 2), (b"\xed\xa0\x80", 3), (b"\xf4\x90\x80\x80", 4), (b"\xff\xfe", 2)):
    assert raw.decode("utf-8", "replace") == F * n  # maximal-subpart substitution sanity check
write("014-unicode-traps",
 b"\xff\xfemovies\n" + "exıt\nſeats S1\nboo\u212aings S1\nhall ٣ 5\nhall +5 5\nhall 1_0 5\nmovies\x0b\n\x0cmovies\nmovies\u00a0\n".encode()
 + b"\xc0\xaf\n\xed\xa0\x80\n\xf4\x90\x80\x80\nhall 3 5\n\"exit\"\r",
 [B, unk(F+F+"movies"), unk("exıt"), unk("ſeats"), unk("boo\u212aings"), ER, ER, ER, unk("movies\x0b"), unk("\x0cmovies"),
  unk("movies\u00a0"), unk(F*2), unk(F*3), unk(F*4), "Hall configured: 3 rows x 5 seats (15 seats).", "Goodbye."], 1)

# --- Date edge cases (review r2 F-07) ---
write("015-dates", """hall 1 1
add-movie Up 96
add-showing M1 0001-01-01 00:00
add-showing M1 1900-02-29 10:00
add-showing M1 2000-02-29 10:00
add-showing M1 2100-02-29 10:00
add-showing M1 2024-02-29 23:00
add-showing M1 ٢٠٢٦-12-01 10:00
add-showing M1 2026-1-01 10:00
showings
exit
""", [B, "Hall configured: 1 row x 1 seat (1 seat).", "Movie M1 added: Up (96 min).",
 "Showing S1 added: Up, 0001-01-01 00:00 to 0001-01-01 01:36 SGT.", edt("1900-02-29", "10:00"),
 "Showing S2 added: Up, 2000-02-29 10:00 to 2000-02-29 11:36 SGT.", edt("2100-02-29", "10:00"),
 "Showing S3 added: Up, 2024-02-29 23:00 to 2024-03-01 00:36 SGT.", edt("٢٠٢٦-12-01", "10:00"), edt("2026-1-01", "10:00"),
 "S1 | Up, 0001-01-01 00:00 to 0001-01-01 01:36 SGT | 1 of 1 available",
 "S2 | Up, 2000-02-29 10:00 to 2000-02-29 11:36 SGT | 1 of 1 available",
 "S3 | Up, 2024-02-29 23:00 to 2024-03-01 00:36 SGT | 1 of 1 available", "Goodbye."], 1)

# --- Lowercase unknown identifiers are echoed as typed (review r2 F-08) ---
write("016-lowercase-not-found", """hall 1 1
add-movie Up 96
add-showing m9 2026-12-01 10:00
add-showing M1 2026-12-01 10:00
seats s9
bookings s9
book s9 Bob A1
booking b9
cancel b9
exit
""", [B, "Hall configured: 1 row x 1 seat (1 seat).", "Movie M1 added: Up (96 min).", "Error: Movie 'm9' not found.",
 f"Showing S1 added: {UP1}.", "Error: Showing 's9' not found.", "Error: Showing 's9' not found.", "Error: Showing 's9' not found.",
 "Error: Booking 'b9' not found.", "Error: Booking 'b9' not found.", "Goodbye."], 1)
# --- More traps: trimming, tab separators, non-ASCII digits, CR handling, truncated UTF-8 at EOF (review r3 F-03) ---
write("017-more-traps",
 "hall\t2\t3\nadd-movie \"\x0bUp\" 96\nadd-movie \"\u00a0Up\" 96\nadd-movie \" Up\t\" 96\nadd-movie Heat ٩٠\n"
 "add-movie Heat +90\nadd-showing M١ 2026-12-01 10:00\nadd-showing M+1 2026-12-01 10:00\nadd-showing M1 2026-12-01 10:00\n"
 "book S1 \"\x0bBob\" A1\nbook S1 Bob A١\nbook S1 Bob A+1\nbook S1 \" Bob\t\" A1\nmovies\r\r\n".encode() + b"\xe2\x82",
 [B, "Hall configured: 2 rows x 3 seats (6 seats).", ET, ET, "Movie M1 added: Up (96 min).", ED, ED,
  "Error: Movie 'M١' not found.", "Error: Movie 'M+1' not found.", f"Showing S1 added: {UP1}.", EN,
  bad_seat("A١"), bad_seat("A+1"), "Booking B1 confirmed: Bob, S1, seats A1.", unk("movies\r"), unk(F)], 1)
# --- Run modes (owner D-023, A-25) ---
# File mode: the runner executes every case with the case directory as the working directory (D-025).
GOLD = open(os.path.join(root, "001-golden", "input.txt"), "rb").read()
d = write("018-file-mode", b"nope\n", open(os.path.join(root, "001-golden", "expected-stdout.txt")).read().splitlines(), 1,
          args=["--file", "script.txt"])
open(os.path.join(d, "script.txt"), "wb").write(GOLD)
write("019-file-missing", "movies\n", ["Error: Cannot read file 'no-such-dir/missing.txt'."], 2,
      args=["--file", "no-such-dir/missing.txt"])
write("020-invalid-arguments-file-without-path", "movies\n", [EARGS], 2, args=["--file"])
write("021-invalid-arguments-case", "movies\n", [EARGS], 2, args=["--FILE", "x.txt"])
write("022-invalid-arguments-extra", "movies\n", [EARGS], 2, args=["--file", "a.txt", "b.txt"])
d = write("023-file-mode-directory", "movies\n", ["Error: Cannot read file 'subdir'."], 2, args=["--file", "subdir"])
os.makedirs(os.path.join(d, "subdir"), exist_ok=True)
open(os.path.join(d, "subdir", ".keep"), "w").write("")
# --- File mode coverage (review r4 F-01, F-02, F-04) ---
def reuse(src):
    base = os.path.join(root, src)
    return open(os.path.join(base, "input.txt"), "rb").read(), open(os.path.join(base, "expected-stdout.txt"), "rb").read().decode("utf-8").split("\n")[:-1], int(open(os.path.join(base, "expected-exit-code.txt")).read())
for name, src in (("024-file-mode-encoding", "009-encoding"), ("025-file-mode-traps", "017-more-traps"), ("029-file-mode-unicode-traps", "014-unicode-traps")):
    script, lines, code = reuse(src)
    d = write(name, b"nope\n", lines, code, args=["--file", "script.txt"])
    open(os.path.join(d, "script.txt"), "wb").write(script)
d = write("026-file-mode-ignores-stdin", "nope\nexit\n", [B, "No movies."], 0, args=["--file", "script.txt"])
open(os.path.join(d, "script.txt"), "wb").write(b"movies\n")
write("027-file-mode-dash-path", "movies\n", ["Error: Cannot read file '-'."], 2, args=["--file", "-"])
write("028-file-mode-empty-path", "movies\n", ["Error: Cannot read file ''."], 2, args=["--file", ""])
print("ok")
