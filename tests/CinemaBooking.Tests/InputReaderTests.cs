using System.Text;
using CinemaBooking.Cli;

namespace CinemaBooking.Tests;

public class InputReaderTests
{
    [Fact]
    public void CRLFLineEndingsAndBOM()
    {
        byte[] input = [0xEF, 0xBB, 0xBF, .. Encoding.ASCII.GetBytes("movies\r\nexit\r\n")];
        var (stdout, exitCode) = TestHarness.RunBytes(input);
        Assert.Equal(TestHarness.Lines(TestHarness.Banner, "No movies.", "Goodbye."), stdout);
        Assert.Equal(0, exitCode);
    }

    [Fact]
    public void UTF16ByteOrderMarkIsNotDetected()
    {
        byte[] input = [0xFF, 0xFE, .. Encoding.ASCII.GetBytes("movies\n")];
        var (stdout, _) = TestHarness.RunBytes(input);
        Assert.Equal(
            TestHarness.Lines(
                TestHarness.Banner,
                "Error: Unknown command '\uFFFD\uFFFDmovies'. Type 'help' for a list of commands."),
            stdout);
    }

    [Fact]
    public void LastLineWithoutNewline()
    {
        var (stdout, exitCode) = TestHarness.Run("movies");
        Assert.Equal(TestHarness.Lines(TestHarness.Banner, "No movies."), stdout);
        Assert.Equal(0, exitCode);
    }

    [Fact]
    public void SplitsLinesAndRemovesOneCarriageReturn()
    {
        Assert.Equal(["a", "b\r", "c\rd", "e"], ReadAll(Encoding.ASCII.GetBytes("a\r\nb\r\r\nc\rd\ne\r")));
    }

    [Fact]
    public void FinalEmptyRemainderIsNotALine()
    {
        Assert.Equal(["a", ""], ReadAll(Encoding.ASCII.GetBytes("a\n\n")));
    }

    [Fact]
    public void EmptyInputHasNoLines()
    {
        Assert.Empty(ReadAll([]));
    }

    [Fact]
    public void BomOnlyDroppedAtStart()
    {
        byte[] input = [(byte)'a', (byte)'\n', 0xEF, 0xBB, 0xBF, (byte)'b'];
        Assert.Equal(["a", "\uFEFFb"], ReadAll(input));
    }

    [Fact]
    public void InvalidBytesBecomeOneReplacementPerMaximalSubpart()
    {
        // E2 82 is a truncated three-byte sequence (one maximal subpart); C0 and 80 are each invalid on their own.
        byte[] input = [0xE2, 0x82, (byte)'x', 0xC0, 0x80, (byte)'\n'];
        Assert.Equal(["\uFFFDx\uFFFD\uFFFD"], ReadAll(input));
    }

    [Fact]
    public void MultiByteCharacterSplitAcrossReadsIsDecoded()
    {
        var reader = new InputReader(new OneByteStream(Encoding.UTF8.GetBytes("é€\n")));
        Assert.Equal("é€", reader.ReadLine());
        Assert.Null(reader.ReadLine());
    }

    [Fact]
    public void TruncatedSequenceAtEndOfInputIsReplaced()
    {
        Assert.Equal(["a\uFFFD"], ReadAll([(byte)'a', 0xE2, 0x82]));
    }

    private static List<string> ReadAll(byte[] bytes)
    {
        var reader = new InputReader(new MemoryStream(bytes));
        var lines = new List<string>();
        while (reader.ReadLine() is { } line)
        {
            lines.Add(line);
        }

        return lines;
    }

    private sealed class OneByteStream(byte[] data) : MemoryStream(data)
    {
        public override int Read(byte[] buffer, int offset, int count) => base.Read(buffer, offset, Math.Min(count, 1));
    }
}
