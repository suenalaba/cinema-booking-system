using System.Collections.Concurrent;
using CinemaBooking.Core;
using CinemaBooking.Core.Domain;

namespace CinemaBooking.Tests;

/// <summary>
/// booking/No Double Booking under real contention. Every trial uses dedicated threads released together by a barrier.
/// Workers record outcomes only; all assertions run on the test thread after joining.
/// </summary>
public class CinemaServiceConcurrencyTests
{
    private const int Trials = 100;
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);
    private static readonly DateTime Start = new(2026, 12, 1, 19, 0, 0);
    private static readonly SeatId A1 = new('A', 1);

    [Fact]
    public void ConcurrentRequestsForOneSeat()
    {
        for (var trial = 0; trial < Trials; trial++)
        {
            var (service, showing) = CreateShowing(1, 1);
            var outcomes = RunConcurrently(
                50,
                i => service.Book(showing.Id, $"Customer{i}", [A1]));

            Assert.Single(outcomes, o => o.Booking is not null);
            var failures = outcomes.Where(o => o.Booking is null).ToList();
            Assert.Equal(49, failures.Count);
            Assert.All(failures, f => AssertSeatsTaken(f.Error, [A1]));
            Assert.Equal(new HashSet<SeatId> { A1 }, service.GetTakenSeats(showing.Id));
        }
    }

    [Fact]
    public void ConcurrentOverlappingMultiSeatRequests()
    {
        SeatId[][] sets =
        [
            [new('A', 1), new('A', 2)],
            [new('A', 2), new('A', 3)],
            [new('A', 3), new('A', 1)],
            [new('B', 1), new('B', 2)],
        ];

        for (var trial = 0; trial < Trials; trial++)
        {
            var (service, showing) = CreateShowing(3, 3);
            var outcomes = RunConcurrently(
                60,
                i => service.Book(showing.Id, $"Customer{i}", sets[i % 4]));

            var successes = outcomes.Where(o => o.Booking is not null).ToList();
            Assert.Equal(2, successes.Count);
            Assert.Single(successes, s => s.Index % 4 < 3);
            Assert.Single(successes, s => s.Index % 4 == 3);
            Assert.All(outcomes.Where(o => o.Booking is null), f => Assert.IsType<CinemaException>(f.Error));

            foreach (var success in successes)
            {
                Assert.Equal(sets[success.Index % 4].Order(), success.Booking!.Seats);
            }

            AssertTakenEqualsActiveBookings(service, showing);
        }
    }

    [Fact]
    public void ConcurrentCancellationAndBooking()
    {
        for (var trial = 0; trial < Trials; trial++)
        {
            var (service, showing) = CreateShowing(1, 1);
            var initial = service.Book(showing.Id, "Initial", [A1]);
            var outcomes = RunConcurrently(
                21,
                i => i == 0 ? service.Cancel(initial.Id) : service.Book(showing.Id, $"Customer{i}", [A1]));

            var cancel = Assert.Single(outcomes, o => o.Index == 0);
            Assert.NotNull(cancel.Booking);
            Assert.Equal(BookingStatus.Cancelled, cancel.Booking.Status);

            var requests = outcomes.Where(o => o.Index != 0).ToList();
            Assert.True(requests.Count(r => r.Booking is not null) <= 1);
            Assert.All(requests.Where(r => r.Booking is null), f => AssertSeatsTaken(f.Error, [A1]));
            AssertTakenEqualsActiveBookings(service, showing);
        }
    }

    [Fact]
    public void ConcurrentCancellationIsExactlyOnce()
    {
        // Review r1 F-02: duplicate cancellations of each booking race each other, other cancellations, bookings
        // of free seats and readers. Removing the lock from Cancel or Book must make this fail.
        const int pairs = 25;
        for (var trial = 0; trial < Trials; trial++)
        {
            var (service, showing) = CreateShowing(5, 10);
            var bookings = Enumerable.Range(0, pairs).Select(k => service.Book(showing.Id, $"Holder{k}", [Seat(k)])).ToList();
            var outcomes = RunConcurrently(
                pairs * 4,
                i => i switch
                {
                    < pairs * 2 => service.Cancel(bookings[i % pairs].Id),
                    < pairs * 3 => service.Book(showing.Id, $"Customer{i}", [Seat(i - pairs)]),
                    _ => ReadAll(service, showing, bookings[i % pairs].Id),
                });

            for (var k = 0; k < pairs; k++)
            {
                var cancels = outcomes.Where(o => o.Index < pairs * 2 && o.Index % pairs == k).ToList();
                Assert.Single(cancels, o => o.Booking is not null);
                var failed = Assert.Single(cancels, o => o.Booking is null);
                var e = Assert.IsType<CinemaException>(failed.Error);
                Assert.Equal(Messages.AlreadyCancelled(service.FindBooking(bookings[k].Id)!), e.Message);
                Assert.Equal(BookingStatus.Cancelled, service.FindBooking(bookings[k].Id)!.Status);
            }

            Assert.All(outcomes.Where(o => o.Index >= pairs * 2), o => Assert.Null(o.Error));
            Assert.Equal(pairs, service.GetActiveBookings(showing.Id).Count);
            AssertTakenEqualsActiveBookings(service, showing);
        }
    }

    private static SeatId Seat(int k) => new((char)('A' + (k / 10)), (k % 10) + 1);

    private static Booking ReadAll(CinemaService service, Showing showing, int bookingId)
    {
        _ = service.GetTakenSeats(showing.Id).Count;
        _ = service.GetActiveBookings(showing.Id).Count;
        return service.FindBooking(bookingId)!;
    }

    private static List<Outcome> RunConcurrently(int threadCount, Func<int, Booking> work)
    {
        var outcomes = new ConcurrentBag<Outcome>();
        var signalled = new ConcurrentBag<bool>();
        using var barrier = new Barrier(threadCount);
        var threads = new Thread[threadCount];
        for (var i = 0; i < threadCount; i++)
        {
            var index = i;
            threads[i] = new Thread(() =>
            {
                try
                {
                    signalled.Add(barrier.SignalAndWait(Timeout));
                    outcomes.Add(new Outcome(index, work(index), null));
                }
                catch (Exception e)
                {
                    outcomes.Add(new Outcome(index, null, e));
                }
            });
        }

        foreach (var thread in threads)
        {
            thread.Start();
        }

        var joined = threads.Select(t => t.Join(Timeout)).ToList();
        Assert.All(joined, Assert.True);
        Assert.Equal(threadCount, signalled.Count);
        Assert.All(signalled, Assert.True);
        Assert.Equal(threadCount, outcomes.Count);
        return [.. outcomes];
    }

    private static void AssertSeatsTaken(Exception? error, IEnumerable<SeatId> seats)
    {
        var e = Assert.IsType<CinemaException>(error);
        Assert.Equal(Messages.SeatsTaken(seats), e.Message);
    }

    private static void AssertTakenEqualsActiveBookings(CinemaService service, Showing showing)
    {
        var active = service.GetActiveBookings(showing.Id);
        var allSeats = active.SelectMany(b => b.Seats).ToList();
        Assert.Equal(allSeats.Count, allSeats.Distinct().Count());
        Assert.Equal(new HashSet<SeatId>(allSeats), service.GetTakenSeats(showing.Id));
    }

    private static (CinemaService Service, Showing Showing) CreateShowing(int rows, int seatsPerRow)
    {
        var service = new CinemaService();
        service.ConfigureHall(rows, seatsPerRow);
        var movie = service.AddMovie("Inception", 148);
        return (service, service.AddShowing(movie.Id, Start));
    }

    private sealed record Outcome(int Index, Booking? Booking, Exception? Error);
}
