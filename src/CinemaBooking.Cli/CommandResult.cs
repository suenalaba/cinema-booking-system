namespace CinemaBooking.Cli;

internal sealed record CommandResult(IReadOnlyList<string> Lines, bool IsError, bool ExitRequested);
