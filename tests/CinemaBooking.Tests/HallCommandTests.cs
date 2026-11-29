namespace CinemaBooking.Tests;

public class HallCommandTests
{
    [Fact]
    public void ConfigureHall()
    {
        Assert.Equal("Hall configured: 3 rows x 5 seats (15 seats).", LastLine("hall 3 5"));
    }

    [Fact]
    public void SingularNouns()
    {
        Assert.Equal("Hall configured: 1 row x 1 seat (1 seat).", LastLine("hall 1 1"));
    }

    [Fact]
    public void MixedNouns()
    {
        Assert.Equal("Hall configured: 1 row x 30 seats (30 seats).", LastLine("hall 1 30"));
        Assert.Equal("Hall configured: 26 rows x 1 seat (26 seats).", LastLine("hall 26 1"));
    }

    [Fact]
    public void RowsOutOfRange()
    {
        Assert.Equal("Error: Rows must be a whole number from 1 to 26.", LastLine("hall 27 5"));
    }

    [Fact]
    public void RowsCheckedBeforeSeats()
    {
        Assert.Equal("Error: Rows must be a whole number from 1 to 26.", LastLine("hall x y"));
    }

    [Fact]
    public void SeatsPerRowOutOfRange()
    {
        Assert.Equal("Error: Seats per row must be a whole number from 1 to 30.", LastLine("hall 5 0"));
    }

    [Fact]
    public void ReconfigureBeforeShowings()
    {
        Assert.Equal("Hall configured: 10 rows x 20 seats (200 seats).", LastLine("hall 3 5", "hall 10 20"));
    }

    [Fact]
    public void HallLocked()
    {
        var (stdout, exitCode) = TestHarness.Run(TestHarness.Lines(
            "hall 3 5",
            "add-movie Up 96",
            "add-showing M1 2026-12-01 10:00",
            "hall 4 4",
            "seats S1"));
        Assert.Contains("\nError: The hall cannot be changed after showings have been added.\n", stdout);
        Assert.Contains("\nC  .  .  .  .  .\nLegend", stdout);
        Assert.Equal(1, exitCode);
    }

    [Fact]
    public void LockCheckedAfterArguments()
    {
        Assert.Equal(
            "Error: Seats per row must be a whole number from 1 to 30.",
            LastLine("hall 3 5", "add-movie Up 96", "add-showing M1 2026-12-01 10:00", "hall 4 31"));
    }

    [Fact]
    public void MoviesWithoutHall()
    {
        Assert.Equal("Movie M1 added: Up (96 min).", LastLine("add-movie Up 96"));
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
