using CinemaBooking.Core;
using CinemaBooking.Core.Domain;

namespace CinemaBooking.Cli;

/// <summary>
/// Executes one input line and returns its output lines. It is pure with respect to I/O: it never writes, so an output
/// failure can never be mistaken for a command error.
/// </summary>
internal sealed class CommandProcessor(CinemaService service, Action<string>? beforeExecute = null)
{
    private static readonly CommandResult Empty = new([], false, false);

    private static readonly (string Keyword, string Usage, string Description)[] Commands =
    [
        ("hall", "hall <rows> <seatsPerRow>", "Configure the hall (rows 1-26, seats per row 1-30)."),
        ("add-movie", "add-movie <title> <minutes>", "Add a movie (title 1-100 characters, duration 1-600 minutes)."),
        ("movies", "movies", "List all movies."),
        ("add-showing", "add-showing <movieId> <yyyy-MM-dd> <HH:mm>", "Schedule a showing of a movie (date and time in SGT)."),
        ("showings", "showings", "List all showings."),
        ("seats", "seats <showingId>", "Show the seat map of a showing."),
        ("book", "book <showingId> <name> <seat> [<seat> ...]", "Book one or more seats, e.g. book S1 \"Jane Doe\" A1 A2."),
        ("cancel", "cancel <bookingId>", "Cancel a booking and release its seats."),
        ("booking", "booking <bookingId>", "Show a booking."),
        ("bookings", "bookings <showingId>", "List the active bookings of a showing."),
        ("help", "help", "Show this help."),
        ("exit", "exit", "Exit the application."),
    ];

    public CommandResult Execute(string line)
    {
        var trimmed = ArgumentParsers.TrimWhitespace(line);
        if (trimmed.Length == 0 || trimmed[0] == '#')
        {
            return Empty;
        }

        try
        {
            var tokens = Tokenizer.Tokenize(line);
            beforeExecute?.Invoke(line);
            return Dispatch(tokens);
        }
        catch (TokenizeException e)
        {
            return Error(e.Message);
        }
        catch (CinemaException e)
        {
            return Error(e.Message);
        }
        catch (Exception)
        {
            return Error(Messages.UnexpectedError());
        }
    }

    private CommandResult Dispatch(IReadOnlyList<string> tokens)
    {
        var keyword = tokens[0];
        var index = Array.FindIndex(Commands, c => ArgumentParsers.AsciiEqualsIgnoreCase(keyword, c.Keyword));
        if (index < 0)
        {
            return Error(Messages.UnknownCommand(keyword));
        }

        var (name, usage, _) = Commands[index];
        var args = tokens.Skip(1).ToArray();
        var expected = usage.Split(' ').Length - 1;
        var countOk = name == "book" ? args.Length >= 3 : args.Length == expected;
        if (!countOk)
        {
            return Error(Messages.Usage(usage));
        }

        return name switch
        {
            "hall" => Hall(args),
            "add-movie" => AddMovie(args),
            "movies" => Movies(),
            "add-showing" => AddShowing(args),
            "showings" => Showings(),
            "seats" => Seats(args),
            "book" => Book(args),
            "cancel" => Cancel(args),
            "booking" => ShowBooking(args),
            "bookings" => Bookings(args),
            "help" => Help(),
            _ => new CommandResult(["Goodbye."], false, true),
        };
    }

    private CommandResult Hall(string[] args)
    {
        if (!ArgumentParsers.TryParseWholeNumber(args[0], 1, 26, out var rows))
        {
            return Error(Messages.RowsOutOfRange());
        }

        if (!ArgumentParsers.TryParseWholeNumber(args[1], 1, 30, out var seatsPerRow))
        {
            return Error(Messages.SeatsPerRowOutOfRange());
        }

        var hall = service.ConfigureHall(rows, seatsPerRow);
        return Ok(
            $"Hall configured: {hall.Rows} {Formatting.Plural(hall.Rows, "row", "rows")} x " +
            $"{hall.SeatsPerRow} {Formatting.Plural(hall.SeatsPerRow, "seat", "seats")} " +
            $"({hall.Capacity} {Formatting.Plural(hall.Capacity, "seat", "seats")}).");
    }

    private CommandResult AddMovie(string[] args)
    {
        var title = ArgumentParsers.TrimWhitespace(args[0]);
        if (!ArgumentParsers.IsPrintableAscii(title, 100))
        {
            return Error(Messages.InvalidTitle());
        }

        if (!ArgumentParsers.TryParseWholeNumber(args[1], 1, 600, out var minutes))
        {
            return Error(Messages.InvalidDuration());
        }

        var movie = service.AddMovie(title, minutes);
        return Ok($"Movie {movie.Code} added: {movie.Title} ({movie.DurationMinutes} min).");
    }

    private CommandResult Movies()
    {
        var movies = service.GetMovies();
        return movies.Count == 0
            ? Ok("No movies.")
            : new CommandResult([.. movies.Select(m => $"{m.Code} | {m.Title} | {m.DurationMinutes} min")], false, false);
    }

    private CommandResult AddShowing(string[] args)
    {
        var movie = ArgumentParsers.TryParseEntityId(args[0], 'M', out var movieId) ? service.FindMovie(movieId) : null;
        if (movie is null)
        {
            return Error(Messages.MovieNotFound(args[0]));
        }

        if (!ArgumentParsers.TryParseDateTime(args[1], args[2], out var start)
            || !ArgumentParsers.EndsInRange(start, movie.DurationMinutes))
        {
            return Error(Messages.InvalidDateTime(args[1], args[2]));
        }

        var showing = service.AddShowing(movie.Id, start);
        return Ok($"Showing {showing.Code} added: {Formatting.ShowingSummary(showing)}.");
    }

    // The listings below combine several separately locked service calls, so they are not one atomic snapshot.
    // That is safe because the console processes one command at a time (A-22) and the hall cannot change once a
    // showing exists (hall/Hall Lock After Scheduling).
    private CommandResult Showings()
    {
        var showings = service.GetShowings();
        if (showings.Count == 0)
        {
            return Ok("No showings.");
        }

        var total = service.GetHall()!.Capacity;
        return new CommandResult(
            [.. showings.Select(s =>
                $"{s.Code} | {Formatting.ShowingSummary(s)} | {service.CountAvailable(s.Id)} of {total} available")],
            false,
            false);
    }

    private CommandResult Seats(string[] args)
    {
        var showing = ResolveShowing(args[0]);
        if (showing is null)
        {
            return Error(Messages.ShowingNotFound(args[0]));
        }

        var lines = SeatMapRenderer.Render(showing, service.GetHall()!, service.GetTakenSeats(showing.Id));
        return new CommandResult(lines, false, false);
    }

    private CommandResult Book(string[] args)
    {
        var showing = ResolveShowing(args[0]);
        if (showing is null)
        {
            return Error(Messages.ShowingNotFound(args[0]));
        }

        var name = ArgumentParsers.TrimWhitespace(args[1]);
        if (!ArgumentParsers.IsPrintableAscii(name, 50))
        {
            return Error(Messages.InvalidName());
        }

        var seatTokens = args[2..];
        var parsed = new List<(char Row, string Digits)>();
        foreach (var token in seatTokens)
        {
            if (!ArgumentParsers.TryParseSeatToken(token, out var row, out var digits))
            {
                return Error(Messages.InvalidSeat(token));
            }

            parsed.Add((row, digits));
        }

        var hall = service.GetHall()!;
        var seats = new List<SeatId>();
        foreach (var (row, digits) in parsed)
        {
            if (!ArgumentParsers.SeatInHall(row, digits, hall, out var seat))
            {
                return Error(Messages.SeatOutOfRange($"{row}{digits}", hall));
            }

            seats.Add(seat);
        }

        var seen = new HashSet<SeatId>();
        foreach (var seat in seats)
        {
            if (!seen.Add(seat))
            {
                return Error(Messages.DuplicateSeat(seat.ToString()));
            }
        }

        var booking = service.Book(showing.Id, name, seats);
        return Ok(
            $"Booking {booking.Code} confirmed: {booking.CustomerName}, {showing.Code}, seats {Formatting.SeatList(booking.Seats)}.");
    }

    private CommandResult Cancel(string[] args)
    {
        var booking = ResolveBooking(args[0]);
        if (booking is null)
        {
            return Error(Messages.BookingNotFound(args[0]));
        }

        var cancelled = service.Cancel(booking.Id);
        return Ok($"Booking {cancelled.Code} cancelled. Seats released: {Formatting.SeatList(cancelled.Seats)}.");
    }

    private CommandResult ShowBooking(string[] args)
    {
        var booking = ResolveBooking(args[0]);
        if (booking is null)
        {
            return Error(Messages.BookingNotFound(args[0]));
        }

        var showing = service.FindShowing(booking.ShowingId)!;
        return new CommandResult(
            [
                $"Booking {booking.Code}",
                $"Status: {(booking.Status == BookingStatus.Active ? "Active" : "Cancelled")}",
                $"Customer: {booking.CustomerName}",
                $"Showing: {showing.Code}, {Formatting.ShowingSummary(showing)}",
                $"Seats: {Formatting.SeatList(booking.Seats)}",
            ],
            false,
            false);
    }

    private CommandResult Bookings(string[] args)
    {
        var showing = ResolveShowing(args[0]);
        if (showing is null)
        {
            return Error(Messages.ShowingNotFound(args[0]));
        }

        var bookings = service.GetActiveBookings(showing.Id);
        return bookings.Count == 0
            ? Ok($"No active bookings for {showing.Code}.")
            : new CommandResult(
                [.. bookings.Select(b => $"{b.Code} | {b.CustomerName} | {Formatting.SeatList(b.Seats)}")],
                false,
                false);
    }

    private static CommandResult Help() =>
        new(["Available commands:", .. Commands.Select(c => $"  {c.Usage.PadRight(46)}{c.Description}")], false, false);

    private Showing? ResolveShowing(string token) =>
        ArgumentParsers.TryParseEntityId(token, 'S', out var id) ? service.FindShowing(id) : null;

    private Booking? ResolveBooking(string token) =>
        ArgumentParsers.TryParseEntityId(token, 'B', out var id) ? service.FindBooking(id) : null;

    private static CommandResult Ok(string line) => new([line], false, false);

    private static CommandResult Error(string message) => new([$"Error: {message}"], true, false);
}
