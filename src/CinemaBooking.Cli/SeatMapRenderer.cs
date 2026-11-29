using System.Globalization;
using System.Text;
using CinemaBooking.Core;
using CinemaBooking.Core.Domain;

namespace CinemaBooking.Cli;

/// <summary>Renders seat-map/Seat Map Display.</summary>
internal static class SeatMapRenderer
{
    public static IReadOnlyList<string> Render(Showing showing, Hall hall, IReadOnlySet<SeatId> taken)
    {
        var width = 1 + (3 * hall.SeatsPerRow);
        var lines = new List<string>
        {
            $"Seat map for {showing.Code}: {Formatting.ShowingSummary(showing)}",
            new string(' ', Math.Max(0, (width - 6) / 2)) + "SCREEN",
        };

        var header = new StringBuilder(" ");
        for (var n = 1; n <= hall.SeatsPerRow; n++)
        {
            header.Append(n.ToString(CultureInfo.InvariantCulture).PadLeft(3));
        }

        lines.Add(header.ToString());

        for (var r = 0; r < hall.Rows; r++)
        {
            var row = (char)('A' + r);
            var line = new StringBuilder().Append(row);
            for (var n = 1; n <= hall.SeatsPerRow; n++)
            {
                line.Append(taken.Contains(new SeatId(row, n)) ? "  X" : "  .");
            }

            lines.Add(line.ToString());
        }

        lines.Add("Legend: . = available, X = booked");
        lines.Add($"Available: {hall.Capacity - taken.Count} of {hall.Capacity}");
        return lines;
    }
}
