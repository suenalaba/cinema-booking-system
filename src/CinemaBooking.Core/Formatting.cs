using System.Globalization;
using CinemaBooking.Core.Domain;

namespace CinemaBooking.Core;

/// <summary>
/// Shared output formatting. Date-times are SGT wall-clock values with <see cref="DateTimeKind.Unspecified"/>; no code
/// reads the clock or the host time zone.
/// </summary>
public static class Formatting
{
    public static string DateTime(DateTime value) => value.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

    public static string ShowingSummary(Showing s) => $"{s.Movie.Title}, {DateTime(s.Start)} to {DateTime(s.End)} SGT";

    public static string SeatList(IEnumerable<SeatId> seats) => string.Join(", ", seats.Order());

    public static string Plural(int n, string singular, string plural) => n == 1 ? singular : plural;

    /// <summary>Equal lengths, and each char pair equal after folding only <c>A</c>-<c>Z</c> to <c>a</c>-<c>z</c>.</summary>
    public static bool AsciiEqualsIgnoreCase(string a, string b)
    {
        if (a.Length != b.Length)
        {
            return false;
        }

        for (var i = 0; i < a.Length; i++)
        {
            if (FoldAscii(a[i]) != FoldAscii(b[i]))
            {
                return false;
            }
        }

        return true;
    }

    private static char FoldAscii(char c) => c is >= 'A' and <= 'Z' ? (char)(c + ('a' - 'A')) : c;
}
