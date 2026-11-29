namespace CinemaBooking.Cli;

/// <summary>Splits a line into tokens per console-session/Tokenisation. Whitespace is U+0020 and U+0009 only.</summary>
internal static class Tokenizer
{
    public static IReadOnlyList<string> Tokenize(string line)
    {
        var tokens = new List<string>();
        var i = 0;
        while (true)
        {
            while (i < line.Length && IsWhitespace(line[i]))
            {
                i++;
            }

            if (i >= line.Length)
            {
                return tokens;
            }

            if (line[i] == '"')
            {
                var close = line.IndexOf('"', i + 1);
                if (close < 0)
                {
                    throw new TokenizeException();
                }

                if (close + 1 < line.Length && !IsWhitespace(line[close + 1]))
                {
                    throw new TokenizeException();
                }

                tokens.Add(line[(i + 1)..close]);
                i = close + 1;
            }
            else
            {
                var start = i;
                while (i < line.Length && !IsWhitespace(line[i]))
                {
                    if (line[i] == '"')
                    {
                        throw new TokenizeException();
                    }

                    i++;
                }

                tokens.Add(line[start..i]);
            }
        }
    }

    internal static bool IsWhitespace(char c) => c is ' ' or '\t';
}
