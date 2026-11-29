using CinemaBooking.Core.Domain;

namespace CinemaBooking.Core;

/// <summary>Every user-facing error text, without the <c>Error: </c> prefix, exactly as in the specs.</summary>
public static class Messages
{
    public static string UnknownCommand(string keyword) =>
        $"Unknown command '{keyword}'. Type 'help' for a list of commands.";

    public static string Usage(string usage) => $"Usage: {usage}";

    public static string MalformedQuote() => "Unterminated or malformed quoted text.";

    public static string InvalidArguments() =>
        "Invalid command-line arguments. Run with no arguments for interactive mode, or with --file <path> for file mode.";

    public static string CannotReadFile(string path) => $"Cannot read file '{path}'.";

    public static string UnexpectedError() => "An unexpected error occurred.";

    public static string RowsOutOfRange() => "Rows must be a whole number from 1 to 26.";

    public static string SeatsPerRowOutOfRange() => "Seats per row must be a whole number from 1 to 30.";

    public static string HallLocked() => "The hall cannot be changed after showings have been added.";

    public static string NoHall() => "The hall has not been configured. Use 'hall <rows> <seatsPerRow>' first.";

    public static string InvalidTitle() => "Title must be 1 to 100 printable ASCII characters.";

    public static string InvalidDuration() => "Duration must be a whole number of minutes from 1 to 600.";

    public static string DuplicateTitle(Movie existing) =>
        $"A movie titled '{existing.Title}' already exists ({existing.Code}).";

    public static string MovieNotFound(string token) => $"Movie '{token}' not found.";

    public static string InvalidDateTime(string date, string time) =>
        $"Invalid date/time '{date} {time}'. Use yyyy-MM-dd HH:mm (SGT).";

    public static string Overlap(Showing existing) =>
        $"Showing overlaps with {existing.Code}: {Formatting.ShowingSummary(existing)}.";

    public static string ShowingNotFound(string token) => $"Showing '{token}' not found.";

    public static string InvalidName() => "Customer name must be 1 to 50 printable ASCII characters.";

    public static string InvalidSeat(string token) =>
        $"Invalid seat '{token}'. Use a row letter followed by a seat number, e.g. A1.";

    public static string SeatOutOfRange(string canonicalSeat, Hall hall)
    {
        var rowRange = hall.Rows == 1 ? "row A" : $"rows A-{hall.LastRow}";
        var seatRange = hall.SeatsPerRow == 1 ? "seat 1" : $"seats 1-{hall.SeatsPerRow}";
        return $"Seat '{canonicalSeat}' does not exist in this hall ({rowRange}, {seatRange}).";
    }

    public static string DuplicateSeat(string canonicalSeat) => $"Seat '{canonicalSeat}' was requested more than once.";

    public static string SeatsTaken(IEnumerable<SeatId> seats) => $"Seat(s) already booked: {Formatting.SeatList(seats)}.";

    public static string BookingNotFound(string token) => $"Booking '{token}' not found.";

    public static string AlreadyCancelled(Booking booking) => $"Booking {booking.Code} is already cancelled.";
}
