namespace CinemaBooking.Tests;

public class BookingCommandTests
{
    private const string Hall35 = "hall 3 5";
    private const string Hall310 = "hall 3 10";
    private const string Movie = "add-movie Inception 148";
    private const string Showing = "add-showing M1 2026-12-01 19:00";

    [Fact]
    public void NumericSeatOrder()
    {
        Assert.Equal(
            "Booking B1 confirmed: Bob, S1, seats A2, A10, B1.",
            LastLine(Hall310, Movie, Showing, "book S1 Bob b1 A10 a2"));
    }

    [Fact]
    public void BookSeveralSeats()
    {
        Assert.Equal(
            "Booking B1 confirmed: Alice Tan, S1, seats A1, A2.",
            LastLine(Hall35, Movie, Showing, "book S1 \"Alice Tan\" A2 a1"));
    }

    [Fact]
    public void SingleSeat()
    {
        Assert.Equal("Booking B1 confirmed: Bob, S1, seats C5.", LastLine(Hall35, Movie, Showing, "book S1 Bob C5"));
    }

    [Fact]
    public void NameIsTrimmed()
    {
        Assert.Equal(
            "Booking B1 confirmed: Jane Doe, S1, seats A1.",
            LastLine(Hall35, Movie, Showing, "book S1 \" Jane Doe\t\" A1"));
    }

    [Fact]
    public void UnknownShowingCheckedFirst()
    {
        Assert.Equal("Error: Showing 'S9' not found.", LastLine("book S9 \"\" ZZ"));
    }

    [Fact]
    public void InvalidName()
    {
        Assert.Equal(
            "Error: Customer name must be 1 to 50 printable ASCII characters.",
            LastLine(Hall35, Movie, Showing, "book S1 \"  \" A1"));
        Assert.Equal(
            "Error: Customer name must be 1 to 50 printable ASCII characters.",
            LastLine(Hall35, Movie, Showing, $"book S1 {new string('n', 51)} A1"));
    }

    [Fact]
    public void FirstMalformedSeatReported()
    {
        Assert.Equal(
            "Error: Invalid seat 'A01'. Use a row letter followed by a seat number, e.g. A1.",
            LastLine(Hall35, Movie, Showing, "book S1 Bob A1 A01 1A"));
    }

    [Fact]
    public void FormatCheckedBeforeRange()
    {
        Assert.Equal(
            "Error: Invalid seat 'A0'. Use a row letter followed by a seat number, e.g. A1.",
            LastLine(Hall35, Movie, Showing, "book S1 Bob Z9 A0"));
    }

    [Fact]
    public void SeatOutsideTheHall()
    {
        Assert.Equal(
            "Error: Seat 'A6' does not exist in this hall (rows A-C, seats 1-5).",
            LastLine(Hall35, Movie, Showing, "book S1 Bob a6"));
    }

    [Fact]
    public void SeatOutsideAOneRowHall()
    {
        Assert.Equal(
            "Error: Seat 'B1' does not exist in this hall (row A, seat 1).",
            LastLine("hall 1 1", Movie, Showing, "book S1 Bob B1"));
    }

    [Fact]
    public void HugeSeatNumber()
    {
        Assert.Equal(
            "Error: Seat 'A99999999999999999999' does not exist in this hall (rows A-C, seats 1-5).",
            LastLine(Hall35, Movie, Showing, "book S1 Bob A99999999999999999999"));
    }

    [Fact]
    public void DuplicateSeatDetectedCaseInsensitively()
    {
        Assert.Equal(
            "Error: Seat 'B1' was requested more than once.",
            LastLine(Hall35, Movie, Showing, "book S1 Bob A1 B1 b1 a1"));
    }

    [Fact]
    public void AllUnavailableSeatsReported()
    {
        Assert.Equal(
            "Error: Seat(s) already booked: A1, A2, A10.",
            LastLine(Hall310, Movie, Showing, "book S1 Ann A1 A2", "book S1 Cy A10", "book S1 Bob A10 B1 A2 A1"));
    }

    [Fact]
    public void PartialAvailabilityBooksNothing()
    {
        var (stdout, _) = TestHarness.Run(TestHarness.Lines(
            Hall35,
            Movie,
            Showing,
            "book S1 Ann A2",
            "book S1 Bob A1 A2",
            "seats S1",
            "book S1 Cy A1"));
        Assert.Contains("\nError: Seat(s) already booked: A2.\n", stdout);
        Assert.Contains("\nA  .  X  .  .  .\n", stdout);
        Assert.EndsWith("\nBooking B2 confirmed: Cy, S1, seats A1.\n", stdout);
    }

    [Fact]
    public void GlobalNumbering()
    {
        Assert.Equal(
            "Booking B2 confirmed: Bob, S2, seats A1.",
            LastLine(Hall35, Movie, Showing, "add-showing M1 2026-12-02 19:00", "book S1 Ann A1", "book S2 Bob A1"));
    }

    [Fact]
    public void SameSeatInDifferentShowings()
    {
        Assert.Equal(
            "Booking B2 confirmed: Bob, S2, seats A1.",
            LastLine(Hall35, Movie, Showing, "add-showing M1 2026-12-02 19:00", "book S1 Ann A1", "book S2 Bob A1"));
    }

    [Fact]
    public void CancelFreesSeats()
    {
        var (stdout, _) = TestHarness.Run(TestHarness.Lines(
            Hall35,
            Movie,
            Showing,
            "book S1 Ann A1 A2",
            "cancel b1",
            "seats S1"));
        Assert.Contains("\nBooking B1 cancelled. Seats released: A1, A2.\n", stdout);
        Assert.Contains("\nA  .  .  .  .  .\n", stdout);
        Assert.EndsWith("\nAvailable: 15 of 15\n", stdout);
    }

    [Fact]
    public void CancelTwice()
    {
        Assert.Equal(
            "Error: Booking B1 is already cancelled.",
            LastLine(Hall35, Movie, Showing, "book S1 Ann A1", "cancel B1", "cancel B1"));
    }

    [Fact]
    public void CancelUnknownBooking()
    {
        Assert.Equal("Error: Booking 'b7' not found.", LastLine("cancel b7"));
    }

    [Fact]
    public void BookingIdsAreNotReused()
    {
        Assert.Equal(
            "Booking B2 confirmed: Bob, S1, seats A1.",
            LastLine(Hall35, Movie, Showing, "book S1 Ann A1", "cancel B1", "book S1 Bob A1"));
    }

    [Fact]
    public void ShowCancelledBooking()
    {
        var (stdout, _) = TestHarness.Run(TestHarness.Lines(
            Hall35,
            Movie,
            Showing,
            "book S1 \"Alice Tan\" A2 A1",
            "cancel B1",
            "booking B1"));
        Assert.EndsWith(
            TestHarness.Lines(
                "Booking B1",
                "Status: Cancelled",
                "Customer: Alice Tan",
                "Showing: S1, Inception, 2026-12-01 19:00 to 2026-12-01 21:28 SGT",
                "Seats: A1, A2"),
            stdout);
    }

    [Fact]
    public void ShowActiveBooking()
    {
        var (stdout, _) = TestHarness.Run(TestHarness.Lines(Hall35, Movie, Showing, "book S1 Bob C5", "booking b1"));
        Assert.EndsWith(
            TestHarness.Lines(
                "Booking B1",
                "Status: Active",
                "Customer: Bob",
                "Showing: S1, Inception, 2026-12-01 19:00 to 2026-12-01 21:28 SGT",
                "Seats: C5"),
            stdout);
    }

    [Fact]
    public void ListActiveBookings()
    {
        var (stdout, _) = TestHarness.Run(TestHarness.Lines(
            Hall35,
            Movie,
            Showing,
            "book S1 \"Alice Tan\" A1 A2",
            "book S1 Carol B1",
            "book S1 Bob C5",
            "cancel B2",
            "bookings S1"));
        Assert.EndsWith(TestHarness.Lines("B1 | Alice Tan | A1, A2", "B3 | Bob | C5"), stdout);
    }

    [Fact]
    public void NoActiveBookings()
    {
        Assert.Equal("No active bookings for S1.", LastLine(Hall35, Movie, Showing, "bookings s1"));
    }

    // Returns the output of the last command and asserts it printed exactly one line (drift check F-02).
    private static string LastLine(params string[] commands)
    {
        var before = TestHarness.Run(TestHarness.Lines(commands[..^1])).Stdout.TrimEnd('\n').Split('\n');
        var lines = TestHarness.Run(TestHarness.Lines(commands)).Stdout.TrimEnd('\n').Split('\n');
        Assert.Equal(before.Length + 1, lines.Length);
        return lines[^1];
    }
}
