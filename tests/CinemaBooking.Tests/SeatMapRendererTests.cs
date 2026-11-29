namespace CinemaBooking.Tests;

public class SeatMapRendererTests
{
    [Fact]
    public void SeatMapWithBookings()
    {
        var (stdout, _) = TestHarness.Run(TestHarness.Lines(
            "hall 3 5",
            "add-movie Inception 148",
            "add-showing M1 2026-12-01 19:00",
            "book S1 Alice A1 A2",
            "seats S1"));
        Assert.EndsWith(
            TestHarness.Lines(
                "Seat map for S1: Inception, 2026-12-01 19:00 to 2026-12-01 21:28 SGT",
                "     SCREEN",
                "   1  2  3  4  5",
                "A  X  X  .  .  .",
                "B  .  .  .  .  .",
                "C  .  .  .  .  .",
                "Legend: . = available, X = booked",
                "Available: 13 of 15"),
            stdout);
    }

    [Fact]
    public void NarrowHallHasNoSCREENIndent()
    {
        var (stdout, _) = TestHarness.Run(TestHarness.Lines(
            "hall 1 1",
            "add-movie Up 96",
            "add-showing M1 2026-12-01 10:00",
            "seats S1"));
        Assert.EndsWith(
            TestHarness.Lines(
                "Seat map for S1: Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT",
                "SCREEN",
                "   1",
                "A  .",
                "Legend: . = available, X = booked",
                "Available: 1 of 1"),
            stdout);
    }

    [Fact]
    public void TwoDigitSeatNumbers()
    {
        var (stdout, _) = TestHarness.Run(TestHarness.Lines(
            "hall 1 12",
            "add-movie Up 96",
            "add-showing M1 2026-12-01 10:00",
            "seats S1"));
        Assert.EndsWith(
            TestHarness.Lines(
                "Seat map for S1: Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT",
                "               SCREEN",
                "   1  2  3  4  5  6  7  8  9 10 11 12",
                "A  .  .  .  .  .  .  .  .  .  .  .  .",
                "Legend: . = available, X = booked",
                "Available: 12 of 12"),
            stdout);
    }

    [Fact]
    public void UnknownShowing()
    {
        var (stdout, exitCode) = TestHarness.Run("seats S9\n");
        Assert.Equal(TestHarness.Lines(TestHarness.Banner, "Error: Showing 'S9' not found."), stdout);
        Assert.Equal(1, exitCode);
    }
}
