using CinemaBooking.Cli;

namespace CinemaBooking.Tests;

public class TokenizerTests
{
    private const string Malformed = "Error: Unterminated or malformed quoted text.";

    [Fact]
    public void QuotedTokenWithSpaces()
    {
        Assert.Equal(["add-movie", "  The Matrix ", "136"], Tokenizer.Tokenize("add-movie   \"  The Matrix \"   136"));
    }

    [Fact]
    public void EmptyQuotedTokenIsAToken()
    {
        Assert.Equal(["a", "", "b"], Tokenizer.Tokenize("a \"\" b"));
    }

    [Fact]
    public void TabSeparatesTokens()
    {
        Assert.Equal(["a", "b"], Tokenizer.Tokenize("\ta\t \tb\t"));
    }

    [Theory]
    [InlineData("add-movie \"Up 96")]
    [InlineData("add-movie Up\"s 96")]
    [InlineData("add-movie \"Up\"x 96")]
    public void MalformedQuotesThrow(string line)
    {
        Assert.Throws<TokenizeException>(() => Tokenizer.Tokenize(line));
    }

    [Fact]
    public void UnterminatedQuote()
    {
        AssertMalformed("add-movie \"Up 96");
    }

    [Fact]
    public void QuoteInsideAnUnquotedToken()
    {
        AssertMalformed("add-movie Up\"s 96");
    }

    [Fact]
    public void TextImmediatelyAfterClosingQuote()
    {
        AssertMalformed("add-movie \"Up\"x 96");
    }

    private static void AssertMalformed(string line)
    {
        var (stdout, exitCode) = TestHarness.Run(line + "\n");
        Assert.Equal(TestHarness.Lines(TestHarness.Banner, Malformed), stdout);
        Assert.Equal(1, exitCode);
    }
}
