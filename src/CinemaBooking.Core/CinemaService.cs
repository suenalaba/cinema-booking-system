using CinemaBooking.Core.Domain;

namespace CinemaBooking.Core;

/// <summary>
/// The single source of state. Every public method runs its whole body inside one lock, so every operation is atomic
/// with respect to every other: no seat of a showing can ever be held by two active bookings. Each mutation computes
/// its result first and changes state last, so it is either fully applied or not applied at all.
/// </summary>
public sealed class CinemaService
{
    private readonly object _gate = new();
    private readonly List<Movie> _movies = [];
    private readonly List<Showing> _showings = [];
    private readonly List<Booking> _bookings = [];
    private readonly Dictionary<int, HashSet<SeatId>> _taken = [];
    private Hall? _hall;
    private int _nextMovieId = 1;
    private int _nextShowingId = 1;
    private int _nextBookingId = 1;

    public Hall ConfigureHall(int rows, int seatsPerRow)
    {
        lock (_gate)
        {
            if (_showings.Count > 0)
            {
                throw new CinemaException(Messages.HallLocked());
            }

            var hall = new Hall(rows, seatsPerRow);
            _hall = hall;
            return hall;
        }
    }

    public Hall? GetHall()
    {
        lock (_gate)
        {
            return _hall;
        }
    }

    public Movie AddMovie(string title, int durationMinutes)
    {
        lock (_gate)
        {
            var existing = _movies.Find(m => Formatting.AsciiEqualsIgnoreCase(m.Title, title));
            if (existing is not null)
            {
                throw new CinemaException(Messages.DuplicateTitle(existing));
            }

            var movie = new Movie(_nextMovieId, title, durationMinutes);
            _movies.Add(movie);
            _nextMovieId++;
            return movie;
        }
    }

    public Movie? FindMovie(int id)
    {
        lock (_gate)
        {
            return id >= 1 && id <= _movies.Count ? _movies[id - 1] : null;
        }
    }

    public IReadOnlyList<Movie> GetMovies()
    {
        lock (_gate)
        {
            return [.. _movies.OrderBy(m => m.Id)];
        }
    }

    public Showing AddShowing(int movieId, DateTime start)
    {
        lock (_gate)
        {
            var movie = FindMovieLocked(movieId);
            if (_hall is null)
            {
                throw new CinemaException(Messages.NoHall());
            }

            var showing = new Showing(_nextShowingId, movie, DateTime.SpecifyKind(start, DateTimeKind.Unspecified));
            var conflict = _showings
                .Where(s => s.Start < showing.End && showing.Start < s.End)
                .OrderBy(s => s.Start)
                .ThenBy(s => s.Id)
                .FirstOrDefault();
            if (conflict is not null)
            {
                throw new CinemaException(Messages.Overlap(conflict));
            }

            _showings.Add(showing);
            _taken[showing.Id] = [];
            _nextShowingId++;
            return showing;
        }
    }

    public Showing? FindShowing(int id)
    {
        lock (_gate)
        {
            return id >= 1 && id <= _showings.Count ? _showings[id - 1] : null;
        }
    }

    public IReadOnlyList<Showing> GetShowings()
    {
        lock (_gate)
        {
            return [.. _showings.OrderBy(s => s.Start).ThenBy(s => s.Id)];
        }
    }

    public int CountAvailable(int showingId)
    {
        lock (_gate)
        {
            FindShowingLocked(showingId);
            return _hall!.Capacity - _taken[showingId].Count;
        }
    }

    public IReadOnlySet<SeatId> GetTakenSeats(int showingId)
    {
        lock (_gate)
        {
            FindShowingLocked(showingId);
            return new HashSet<SeatId>(_taken[showingId]);
        }
    }

    public Booking Book(int showingId, string customerName, IReadOnlyList<SeatId> seats)
    {
        lock (_gate)
        {
            FindShowingLocked(showingId);
            var taken = _taken[showingId];
            var unavailable = seats.Where(taken.Contains).Distinct().Order().ToList();
            if (unavailable.Count > 0)
            {
                throw new CinemaException(Messages.SeatsTaken(unavailable));
            }

            var booking = new Booking(_nextBookingId, showingId, customerName, [.. seats.Order()], BookingStatus.Active);
            taken.UnionWith(seats);
            _bookings.Add(booking);
            _nextBookingId++;
            return booking;
        }
    }

    public Booking Cancel(int bookingId)
    {
        lock (_gate)
        {
            var booking = FindBookingLocked(bookingId);
            if (booking.Status == BookingStatus.Cancelled)
            {
                throw new CinemaException(Messages.AlreadyCancelled(booking));
            }

            var cancelled = booking with { Status = BookingStatus.Cancelled };
            _bookings[bookingId - 1] = cancelled;
            _taken[booking.ShowingId].ExceptWith(booking.Seats);
            return cancelled;
        }
    }

    public Booking? FindBooking(int id)
    {
        lock (_gate)
        {
            return id >= 1 && id <= _bookings.Count ? _bookings[id - 1] : null;
        }
    }

    public IReadOnlyList<Booking> GetActiveBookings(int showingId)
    {
        lock (_gate)
        {
            FindShowingLocked(showingId);
            return
            [
                .. _bookings
                    .Where(b => b.ShowingId == showingId && b.Status == BookingStatus.Active)
                    .OrderBy(b => b.Id),
            ];
        }
    }

    private Movie FindMovieLocked(int id) =>
        id >= 1 && id <= _movies.Count ? _movies[id - 1] : throw new ArgumentException($"Unknown movie id {id}.", nameof(id));

    private Showing FindShowingLocked(int id) =>
        id >= 1 && id <= _showings.Count ? _showings[id - 1] : throw new ArgumentException($"Unknown showing id {id}.", nameof(id));

    private Booking FindBookingLocked(int id) =>
        id >= 1 && id <= _bookings.Count ? _bookings[id - 1] : throw new ArgumentException($"Unknown booking id {id}.", nameof(id));
}
