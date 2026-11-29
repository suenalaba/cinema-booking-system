namespace CinemaBooking.Tests;

public class ShowingCommandTests
{
    private const string Hall = "hall 3 5";
    private const string Inception = "add-movie Inception 148";
    private const string Up = "add-movie Up 96";

    [Fact]
    public void HostTimeZoneHasNoEffect()
    {
        Assert.Equal(
            "Showing S1 added: Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT.",
            LastLine(Hall, Up, "add-showing M1 2026-12-01 10:00"));

        // Drift check F-03: also run the real executable under a host time zone far from SGT (POSIX only).
        if (!OperatingSystem.IsWindows())
        {
            var psi = new System.Diagnostics.ProcessStartInfo(
                Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet",
                [typeof(CinemaBooking.Cli.Program).Assembly.Location])
            {
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
            };
            psi.Environment["TZ"] = "Pacific/Kiritimati";
            using var process = System.Diagnostics.Process.Start(psi)!;
            process.StandardInput.Write("hall 3 5\nadd-movie Up 96\nadd-showing M1 2026-12-01 10:00\n");
            process.StandardInput.Close();
            var stdout = process.StandardOutput.ReadToEnd();
            if (!process.WaitForExit(60_000))
            {
                process.Kill(entireProcessTree: true);
                Assert.Fail("The CLI did not finish within 60 seconds.");
            }

            Assert.EndsWith("Showing S1 added: Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT.\n", stdout);
        }
    }

    [Fact]
    public void YearBelow1000IsZeroPadded()
    {
        Assert.Equal(
            "Showing S1 added: Up, 0001-01-01 00:00 to 0001-01-01 01:36 SGT.",
            LastLine(Hall, Up, "add-showing M1 0001-01-01 00:00"));
    }

    [Fact]
    public void ScheduleShowing()
    {
        Assert.Equal(
            "Showing S1 added: Inception, 2026-12-01 19:00 to 2026-12-01 21:28 SGT.",
            LastLine(Hall, Inception, "add-showing M1 2026-12-01 19:00"));
    }

    [Fact]
    public void CrossingMidnight()
    {
        Assert.Equal(
            "Showing S1 added: Inception, 2026-12-31 23:00 to 2027-01-01 01:28 SGT.",
            LastLine(Hall, Inception, "add-showing M1 2026-12-31 23:00"));
    }

    [Fact]
    public void ImpossibleDate()
    {
        Assert.Equal(
            "Error: Invalid date/time '2026-02-29 10:00'. Use yyyy-MM-dd HH:mm (SGT).",
            LastLine(Hall, Up, "add-showing M1 2026-02-29 10:00"));
    }

    [Fact]
    public void LeapCenturies()
    {
        Assert.Equal(
            "Error: Invalid date/time '1900-02-29 10:00'. Use yyyy-MM-dd HH:mm (SGT).",
            LastLine(Hall, Up, "add-showing M1 1900-02-29 10:00"));
        Assert.Equal(
            "Showing S1 added: Up, 2000-02-29 10:00 to 2000-02-29 11:36 SGT.",
            LastLine(Hall, Up, "add-showing M1 2000-02-29 10:00"));
    }

    [Fact]
    public void UnpaddedTime()
    {
        Assert.Equal(
            "Error: Invalid date/time '2026-12-01 9:00'. Use yyyy-MM-dd HH:mm (SGT).",
            LastLine(Hall, Up, "add-showing M1 2026-12-01 9:00"));
    }

    [Fact]
    public void EndBeyondRepresentableRange()
    {
        Assert.Equal(
            "Error: Invalid date/time '9999-12-31 23:00'. Use yyyy-MM-dd HH:mm (SGT).",
            LastLine(Hall, Inception, "add-showing M1 9999-12-31 23:00"));
    }

    [Fact]
    public void EndAtLastRepresentableMinute()
    {
        Assert.Equal(
            "Showing S1 added: Inception, 9999-12-31 21:31 to 9999-12-31 23:59 SGT.",
            LastLine(Hall, Inception, "add-showing M1 9999-12-31 21:31"));
    }

    [Fact]
    public void MovieCheckedFirst()
    {
        Assert.Equal("Error: Movie 'M7' not found.", LastLine("add-showing M7 bad bad"));
    }

    [Fact]
    public void HallCheckedAfterDateTime()
    {
        Assert.Equal(
            "Error: The hall has not been configured. Use 'hall <rows> <seatsPerRow>' first.",
            LastLine(Inception, "add-showing M1 2026-12-01 19:00"));
        Assert.Equal(
            "Error: Invalid date/time 'bad bad'. Use yyyy-MM-dd HH:mm (SGT).",
            LastLine(Inception, "add-showing M1 bad bad"));
    }

    [Fact]
    public void OverlapRejected()
    {
        Assert.Equal(
            "Error: Showing overlaps with S1: Inception, 2026-12-01 19:00 to 2026-12-01 21:28 SGT.",
            LastLine(Hall, Inception, Up, "add-showing M1 2026-12-01 19:00", "add-showing M2 2026-12-01 20:00"));
    }

    [Fact]
    public void OverlapReportsEarliestStart()
    {
        Assert.Equal(
            "Error: Showing overlaps with S2: Up, 2026-12-01 17:00 to 2026-12-01 18:36 SGT.",
            LastLine(
                Hall,
                Inception,
                Up,
                "add-showing M1 2026-12-01 19:00",
                "add-showing M2 2026-12-01 17:00",
                "add-showing M1 2026-12-01 17:30"));
    }

    [Fact]
    public void BackToBackAllowed()
    {
        Assert.Equal(
            "Showing S2 added: Up, 2026-12-01 21:28 to 2026-12-01 23:04 SGT.",
            LastLine(Hall, Inception, Up, "add-showing M1 2026-12-01 19:00", "add-showing M2 2026-12-01 21:28"));
    }

    [Fact]
    public void FailedShowingDoesNotConsumeAnID()
    {
        Assert.Equal(
            "Showing S2 added: Up, 2026-12-02 10:00 to 2026-12-02 11:36 SGT.",
            LastLine(
                Hall,
                Inception,
                Up,
                "add-showing M1 2026-12-01 19:00",
                "add-showing M2 2026-12-01 20:00",
                "add-showing M2 2026-12-02 10:00"));
    }

    [Fact]
    public void ListShowings()
    {
        var (stdout, _) = TestHarness.Run(TestHarness.Lines(
            Hall,
            Inception,
            Up,
            "add-showing M1 2026-12-01 19:00",
            "add-showing M2 2026-12-01 21:28",
            "book S1 Bob A1 A2",
            "showings"));
        Assert.EndsWith(
            TestHarness.Lines(
                "S1 | Inception, 2026-12-01 19:00 to 2026-12-01 21:28 SGT | 13 of 15 available",
                "S2 | Up, 2026-12-01 21:28 to 2026-12-01 23:04 SGT | 15 of 15 available"),
            stdout);
    }

    [Fact]
    public void ShowingsSortedByStart()
    {
        var (stdout, _) = TestHarness.Run(TestHarness.Lines(
            Hall,
            Inception,
            Up,
            "add-showing M2 2026-12-01 21:28",
            "add-showing M1 2026-12-01 19:00",
            "showings"));
        Assert.EndsWith(
            TestHarness.Lines(
                "S2 | Inception, 2026-12-01 19:00 to 2026-12-01 21:28 SGT | 15 of 15 available",
                "S1 | Up, 2026-12-01 21:28 to 2026-12-01 23:04 SGT | 15 of 15 available"),
            stdout);
    }

    [Fact]
    public void NoShowings()
    {
        Assert.Equal("No showings.", LastLine("showings"));
    }

    [Fact]
    public void PastShowingAccepted()
    {
        Assert.Equal(
            "Showing S1 added: Up, 2001-01-01 10:00 to 2001-01-01 11:36 SGT.",
            LastLine(Hall, Up, "add-showing M1 2001-01-01 10:00"));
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
