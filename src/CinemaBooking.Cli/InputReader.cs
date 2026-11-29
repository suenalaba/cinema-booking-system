using System.Text;

namespace CinemaBooking.Cli;

/// <summary>
/// Reads the command source as bytes, decodes UTF-8 (invalid sequences become U+FFFD per maximal subpart), drops one
/// leading U+FEFF, and splits lines on U+000A, removing one U+000D before it or at the end of the input. It returns a
/// line as soon as it is complete and never reads further ahead than one line needs.
/// </summary>
internal sealed class InputReader(Stream input)
{
    private const int BufferSize = 4096;

    private readonly Decoder _decoder =
        new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: false).GetDecoder();

    private readonly byte[] _bytes = new byte[BufferSize];
    private readonly char[] _chars = new char[BufferSize + 4];
    private readonly StringBuilder _pending = new();
    private int _scanned;
    private bool _atStart = true;
    private bool _endOfInput;

    public string? ReadLine()
    {
        while (true)
        {
            for (var i = _scanned; i < _pending.Length; i++)
            {
                if (_pending[i] == '\n')
                {
                    var line = _pending.ToString(0, i);
                    _pending.Remove(0, i + 1);
                    _scanned = 0;
                    return RemoveTrailingCarriageReturn(line);
                }
            }

            _scanned = _pending.Length;

            if (_endOfInput)
            {
                if (_pending.Length == 0)
                {
                    return null;
                }

                var last = _pending.ToString();
                _pending.Clear();
                _scanned = 0;
                return RemoveTrailingCarriageReturn(last);
            }

            var read = input.Read(_bytes, 0, _bytes.Length);
            int count;
            if (read == 0)
            {
                _endOfInput = true;
                count = _decoder.GetChars(_bytes, 0, 0, _chars, 0, flush: true);
            }
            else
            {
                count = _decoder.GetChars(_bytes, 0, read, _chars, 0, flush: false);
            }

            Append(count);
        }
    }

    private void Append(int count)
    {
        var start = 0;
        if (_atStart && count > 0)
        {
            _atStart = false;
            if (_chars[0] == '\uFEFF')
            {
                start = 1;
            }
        }

        _pending.Append(_chars, start, count - start);
    }

    private static string RemoveTrailingCarriageReturn(string line) =>
        line.Length > 0 && line[^1] == '\r' ? line[..^1] : line;
}
