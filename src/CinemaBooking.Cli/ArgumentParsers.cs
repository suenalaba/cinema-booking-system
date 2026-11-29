using System.Globalization;
using CinemaBooking.Core;
using CinemaBooking.Core.Domain;

namespace CinemaBooking.Cli;

/// <summary>ASCII-only argument parsing with no culture and no overflow.</summary>
internal static class ArgumentParsers
{
    private const int MaxIntDigits = 9;

    public static bool IsAsciiDigits(string s)
    {
        if (s.Length == 0)
        {
            return false;
        }

        foreach (var c in s)
        {
            if (c is < '0' or > '9')
            {
                return false;
            }
        }

        return true;
    }

    public static bool TryParseWholeNumber(string token, int min, int max, out int value)
    {
        value = 0;
        if (!IsAsciiDigits(token))
        {
            return false;
        }

        var remainder = token.TrimStart('0');
        if (remainder.Length > MaxIntDigits)
        {
            return false;
        }

        var parsed = Accumulate(remainder);
        if (parsed < min || parsed > max)
        {
            return false;
        }

        value = parsed;
        return true;
    }

    public static bool TryParseEntityId(string token, char prefix, out int id)
    {
        id = 0;
        if (token.Length < 2 || (token[0] != prefix && token[0] != char.ToLowerInvariant(prefix)))
        {
            return false;
        }

        var digits = token[1..];
        if (!IsAsciiDigits(digits) || digits[0] == '0' || digits.Length > MaxIntDigits)
        {
            return false;
        }

        id = Accumulate(digits);
        return true;
    }

    public static bool TryParseSeatToken(string token, out char row, out string digits)
    {
        row = '\0';
        digits = string.Empty;
        if (token.Length < 2)
        {
            return false;
        }

        var c = token[0];
        var rest = token[1..];
        if (!(c is >= 'A' and <= 'Z' or >= 'a' and <= 'z') || !IsAsciiDigits(rest) || rest[0] == '0')
        {
            return false;
        }

        row = c is >= 'a' and <= 'z' ? (char)(c & ~0x20) : c;
        digits = rest;
        return true;
    }

    public static bool SeatInHall(char row, string digits, Hall hall, out SeatId seat)
    {
        seat = default;
        var position = row - 'A' + 1;
        if (position > hall.Rows)
        {
            return false;
        }

        var max = hall.SeatsPerRow.ToString(CultureInfo.InvariantCulture);
        if (digits.Length > max.Length || (digits.Length == max.Length && string.CompareOrdinal(digits, max) > 0))
        {
            return false;
        }

        seat = new SeatId(row, Accumulate(digits));
        return true;
    }

    public static bool TryParseDateTime(string date, string time, out DateTime value)
    {
        value = default;
        if (date.Length != 10 || date[4] != '-' || date[7] != '-' || time.Length != 5 || time[2] != ':')
        {
            return false;
        }

        if (!IsAsciiDigits(date[..4]) || !IsAsciiDigits(date[5..7]) || !IsAsciiDigits(date[8..10])
            || !IsAsciiDigits(time[..2]) || !IsAsciiDigits(time[3..5]))
        {
            return false;
        }

        var year = Accumulate(date[..4]);
        var month = Accumulate(date[5..7]);
        var day = Accumulate(date[8..10]);
        var hour = Accumulate(time[..2]);
        var minute = Accumulate(time[3..5]);
        if (year is < 1 or > 9999 || month is < 1 or > 12 || day < 1 || day > DateTime.DaysInMonth(year, month)
            || hour > 23 || minute > 59)
        {
            return false;
        }

        value = new DateTime(year, month, day, hour, minute, 0, DateTimeKind.Unspecified);
        return true;
    }

    public static bool EndsInRange(DateTime start, int durationMinutes) =>
        start <= new DateTime(9999, 12, 31, 23, 59, 0).AddMinutes(-durationMinutes);

    public static string TrimWhitespace(string s) => s.Trim(' ', '\t');

    public static bool AsciiEqualsIgnoreCase(string a, string b) => Formatting.AsciiEqualsIgnoreCase(a, b);

    public static bool IsPrintableAscii(string s, int maxLength)
    {
        if (s.Length < 1 || s.Length > maxLength)
        {
            return false;
        }

        foreach (var c in s)
        {
            if (c is < ' ' or > '~')
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Accumulates a string of at most nine ASCII digits.</summary>
    private static int Accumulate(string digits)
    {
        var result = 0;
        foreach (var c in digits)
        {
            result = (result * 10) + (c - '0');
        }

        return result;
    }
}
