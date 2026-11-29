namespace CinemaBooking.Tests;

public class MovieCommandTests
{
    private const string InvalidTitle = "Error: Title must be 1 to 100 printable ASCII characters.";
    private const string InvalidDuration = "Error: Duration must be a whole number of minutes from 1 to 600.";

    [Fact]
    public void AddMovieWithQuotedTitle()
    {
        Assert.Equal("Movie M1 added: The Matrix (136 min).", LastLine("add-movie \"  The Matrix \" 0136"));
    }

    [Fact]
    public void WhitespaceOnlyTitle()
    {
        Assert.Equal(InvalidTitle, LastLine("add-movie \"   \" 90"));
    }

    [Fact]
    public void NonASCIITitleRejected()
    {
        Assert.Equal(InvalidTitle, LastLine("add-movie Ébène 90"));
    }

    [Fact]
    public void TitleLengthLimits()
    {
        Assert.Equal($"Movie M1 added: {new string('a', 100)} (1 min).", LastLine($"add-movie {new string('a', 100)} 1"));
        Assert.Equal(InvalidTitle, LastLine($"add-movie {new string('a', 101)} 1"));
    }

    [Fact]
    public void TitleCheckedBeforeDuration()
    {
        Assert.Equal(InvalidTitle, LastLine("add-movie \"\" 0"));
    }

    [Fact]
    public void DurationOutOfRange()
    {
        Assert.Equal(InvalidDuration, LastLine("add-movie Up 601"));
    }

    [Fact]
    public void CaseInsensitiveDuplicate()
    {
        Assert.Equal("Error: A movie titled 'Dune' already exists (M1).", LastLine("add-movie Dune 155", "add-movie dune 166"));
    }

    [Fact]
    public void DurationCheckedBeforeDuplicate()
    {
        Assert.Equal(InvalidDuration, LastLine("add-movie Dune 155", "add-movie dune 0"));
    }

    [Fact]
    public void FailedAddDoesNotConsumeAnID()
    {
        Assert.Equal("Movie M2 added: Heat (170 min).", LastLine("add-movie Up 96", "add-movie Up 96", "add-movie Heat 170"));
    }

    [Fact]
    public void ListMovies()
    {
        var (stdout, _) = TestHarness.Run(TestHarness.Lines("add-movie Inception 148", "add-movie Up 96", "movies"));
        Assert.EndsWith(TestHarness.Lines("M1 | Inception | 148 min", "M2 | Up | 96 min"), stdout);
    }

    [Fact]
    public void NoMovies()
    {
        Assert.Equal("No movies.", LastLine("movies"));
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
