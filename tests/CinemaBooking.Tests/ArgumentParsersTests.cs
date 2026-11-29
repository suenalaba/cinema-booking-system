using CinemaBooking.Cli;
using CinemaBooking.Core.Domain;

namespace CinemaBooking.Tests;

public class ArgumentParsersTests
{
    private const string Setup = "hall 3 5\nadd-movie Up 96\nadd-showing M1 2026-12-01 10:00\n";

    [Fact]
    public void LeadingZerosAllowed()
    {
        var (stdout, _) = TestHarness.Run("hall 003 05\n");
        Assert.Equal(TestHarness.Lines(TestHarness.Banner, "Hall configured: 3 rows x 5 seats (15 seats)."), stdout);
    }

    [Fact]
    public void VeryLargeNumber()
    {
        var (stdout, _) = TestHarness.Run("hall 99999999999999999999 5\n");
        Assert.Equal(TestHarness.Lines(TestHarness.Banner, "Error: Rows must be a whole number from 1 to 26."), stdout);
    }

    [Fact]
    public void LowercaseIdentifierAccepted()
    {
        var (stdout, _) = TestHarness.Run(Setup + "seats s1\n");
        Assert.EndsWith(
            TestHarness.Lines(
                "Seat map for S1: Up, 2026-12-01 10:00 to 2026-12-01 11:36 SGT",
                "     SCREEN",
                "   1  2  3  4  5",
                "A  .  .  .  .  .",
                "B  .  .  .  .  .",
                "C  .  .  .  .  .",
                "Legend: . = available, X = booked",
                "Available: 15 of 15"),
            stdout);
    }

    [Fact]
    public void LeadingZeroIsNotAnIdentifier()
    {
        var (stdout, _) = TestHarness.Run(Setup + "seats S01\n");
        Assert.EndsWith("\nError: Showing 'S01' not found.\n", stdout);
    }

    [Fact]
    public void HugeNumberDoesNotOverflow()
    {
        var (stdout, _) = TestHarness.Run("booking B99999999999999999999999\n");
        Assert.Equal(
            TestHarness.Lines(TestHarness.Banner, "Error: Booking 'B99999999999999999999999' not found."),
            stdout);
    }

    [Theory]
    [InlineData("1", true, 1)]
    [InlineData("0026", true, 26)]
    [InlineData("27", false, 0)]
    [InlineData("0", false, 0)]
    [InlineData("000", false, 0)]
    [InlineData("", false, 0)]
    [InlineData("+5", false, 0)]
    [InlineData("-1", false, 0)]
    [InlineData(" 5", false, 0)]
    [InlineData("٥", false, 0)]
    [InlineData("1234567890", false, 0)]
    public void TryParseWholeNumberAcceptsOnlyAsciiDigitsInRange(string token, bool expected, int value)
    {
        Assert.Equal(expected, ArgumentParsers.TryParseWholeNumber(token, 1, 26, out var parsed));
        Assert.Equal(value, parsed);
    }

    [Theory]
    [InlineData("S1", true, 1)]
    [InlineData("s12", true, 12)]
    [InlineData("S01", false, 0)]
    [InlineData("S0", false, 0)]
    [InlineData("S", false, 0)]
    [InlineData("M1", false, 0)]
    [InlineData("S1x", false, 0)]
    [InlineData("S1234567890", false, 0)]
    public void TryParseEntityIdMatchesPattern(string token, bool expected, int id)
    {
        Assert.Equal(expected, ArgumentParsers.TryParseEntityId(token, 'S', out var parsed));
        Assert.Equal(id, parsed);
    }

    [Theory]
    [InlineData("a1", true, 'A', "1")]
    [InlineData("Z30", true, 'Z', "30")]
    [InlineData("A0", false, '\0', "")]
    [InlineData("A01", false, '\0', "")]
    [InlineData("1A", false, '\0', "")]
    [InlineData("AA1", false, '\0', "")]
    [InlineData("É1", false, '\0', "")]
    public void TryParseSeatTokenMatchesPattern(string token, bool expected, char row, string digits)
    {
        Assert.Equal(expected, ArgumentParsers.TryParseSeatToken(token, out var parsedRow, out var parsedDigits));
        Assert.Equal(row, parsedRow);
        Assert.Equal(digits, parsedDigits);
    }

    [Theory]
    [InlineData('C', "5", true)]
    [InlineData('D', "1", false)]
    [InlineData('A', "6", false)]
    [InlineData('A', "10", false)]
    [InlineData('A', "99999999999999999999", false)]
    public void SeatInHallComparesWithoutOverflow(char row, string digits, bool expected)
    {
        Assert.Equal(expected, ArgumentParsers.SeatInHall(row, digits, new Hall(3, 5), out _));
    }

    [Theory]
    [InlineData("2024-02-29", "23:59", true)]
    [InlineData("2000-02-29", "00:00", true)]
    [InlineData("1900-02-29", "10:00", false)]
    [InlineData("0000-01-01", "10:00", false)]
    [InlineData("2026-13-01", "10:00", false)]
    [InlineData("2026-12-01", "24:00", false)]
    [InlineData("2026-12-01", "10:60", false)]
    [InlineData("2026-1-01", "10:00", false)]
    [InlineData("2026/12/01", "10:00", false)]
    [InlineData("2026-12-01", "9:00", false)]
    public void TryParseDateTimeChecksShapeAndRange(string date, string time, bool expected)
    {
        Assert.Equal(expected, ArgumentParsers.TryParseDateTime(date, time, out _));
    }

    [Fact]
    public void EndsInRangeAllowsEndAtLastMinute()
    {
        Assert.True(ArgumentParsers.EndsInRange(new DateTime(9999, 12, 31, 23, 58, 0), 1));
        Assert.False(ArgumentParsers.EndsInRange(new DateTime(9999, 12, 31, 23, 59, 0), 1));
    }

    [Fact]
    public void AsciiEqualsIgnoreCaseFoldsOnlyAsciiLetters()
    {
        Assert.True(ArgumentParsers.AsciiEqualsIgnoreCase("EXIT", "exit"));
        Assert.False(ArgumentParsers.AsciiEqualsIgnoreCase("exıt", "exit"));
        Assert.False(ArgumentParsers.AsciiEqualsIgnoreCase("Kelvin", "kelvin"));
    }

    [Fact]
    public void IsPrintableAsciiChecksLengthAndRange()
    {
        Assert.True(ArgumentParsers.IsPrintableAscii("~ A", 3));
        Assert.False(ArgumentParsers.IsPrintableAscii("", 3));
        Assert.False(ArgumentParsers.IsPrintableAscii("abcd", 3));
        Assert.False(ArgumentParsers.IsPrintableAscii("a\tb", 3));
    }
}
