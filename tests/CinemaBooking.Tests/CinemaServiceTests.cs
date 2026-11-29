using CinemaBooking.Core;
using CinemaBooking.Core.Domain;

namespace CinemaBooking.Tests;

public class CinemaServiceTests
{
    private static readonly DateTime Evening = new(2026, 12, 1, 19, 0, 0);

    [Fact]
    public void ConfigureHallReplacesDimensions()
    {
        var service = new CinemaService();
        service.ConfigureHall(3, 5);
        service.ConfigureHall(10, 20);
        Assert.Equal(new Hall(10, 20), service.GetHall());
    }

    [Fact]
    public void ConfigureHallAfterShowingThrows()
    {
        var service = new CinemaService();
        service.ConfigureHall(3, 5);
        var movie = service.AddMovie("Up", 96);
        service.AddShowing(movie.Id, Evening);
        var e = Assert.Throws<CinemaException>(() => service.ConfigureHall(4, 4));
        Assert.Equal(Messages.HallLocked(), e.Message);
        Assert.Equal(new Hall(3, 5), service.GetHall());
    }

    [Fact]
    public void AddMovieAssignsSequentialIds()
    {
        var service = new CinemaService();
        var first = service.AddMovie("Up", 96);
        var second = service.AddMovie("Heat", 170);
        Assert.Equal("M1", first.Code);
        Assert.Equal("M2", second.Code);
        Assert.Equal([first, second], service.GetMovies());
    }

    [Fact]
    public void AddMovieDuplicateTitleIgnoringAsciiCaseThrows()
    {
        var service = new CinemaService();
        var dune = service.AddMovie("Dune", 155);
        var e = Assert.Throws<CinemaException>(() => service.AddMovie("dUNE", 166));
        Assert.Equal(Messages.DuplicateTitle(dune), e.Message);
        Assert.Single(service.GetMovies());
        Assert.Equal("M2", service.AddMovie("Heat", 170).Code);
    }

    [Fact]
    public void AddShowingWithoutHallThrows()
    {
        var service = new CinemaService();
        var movie = service.AddMovie("Up", 96);
        var e = Assert.Throws<CinemaException>(() => service.AddShowing(movie.Id, Evening));
        Assert.Equal(Messages.NoHall(), e.Message);
        Assert.Empty(service.GetShowings());
    }

    [Fact]
    public void AddShowingOverlapReportsEarliestConflict()
    {
        var service = new CinemaService();
        service.ConfigureHall(3, 5);
        var up = service.AddMovie("Up", 96);
        var later = service.AddShowing(up.Id, Evening);
        var earlier = service.AddShowing(up.Id, Evening.AddMinutes(-100));
        var longMovie = service.AddMovie("Long", 600);
        var e = Assert.Throws<CinemaException>(() => service.AddShowing(longMovie.Id, Evening.AddHours(-3)));
        Assert.Equal(Messages.Overlap(earlier), e.Message);
        Assert.Equal([earlier, later], service.GetShowings());
    }

    [Fact]
    public void AddShowingBackToBackSucceeds()
    {
        var service = new CinemaService();
        service.ConfigureHall(3, 5);
        var up = service.AddMovie("Up", 96);
        var first = service.AddShowing(up.Id, Evening);
        var second = service.AddShowing(up.Id, first.End);
        Assert.Equal("S2", second.Code);
        Assert.Equal(first.End, second.Start);
    }

    [Fact]
    public void GetShowingsSortedByStartThenId()
    {
        var service = new CinemaService();
        service.ConfigureHall(3, 5);
        var up = service.AddMovie("Up", 96);
        var c = service.AddShowing(up.Id, Evening.AddDays(2));
        var a = service.AddShowing(up.Id, Evening);
        var b = service.AddShowing(up.Id, Evening.AddDays(1));
        Assert.Equal([a, b, c], service.GetShowings());
    }

    [Fact]
    public void BookStoresSeatsInSeatOrder()
    {
        var (service, showing) = CreateShowing(3, 10);
        var booking = service.Book(showing.Id, "Bob", [new('B', 1), new('A', 10), new('A', 2)]);
        Assert.Equal([new SeatId('A', 2), new SeatId('A', 10), new SeatId('B', 1)], booking.Seats);
        Assert.Equal("B1", booking.Code);
        Assert.Equal(BookingStatus.Active, booking.Status);
    }

    [Fact]
    public void BookUnavailableSeatsThrowsWithAllTakenSeats()
    {
        var (service, showing) = CreateShowing(3, 10);
        service.Book(showing.Id, "Ann", [new('A', 1), new('A', 10)]);
        service.Book(showing.Id, "Cy", [new('A', 2)]);
        var e = Assert.Throws<CinemaException>(
            () => service.Book(showing.Id, "Bob", [new('A', 10), new('B', 1), new('A', 2), new('A', 1)]));
        Assert.Equal(Messages.SeatsTaken([new('A', 1), new('A', 2), new('A', 10)]), e.Message);
    }

    [Fact]
    public void BookIsAllOrNothing()
    {
        var (service, showing) = CreateShowing(3, 5);
        service.Book(showing.Id, "Ann", [new('A', 2)]);
        Assert.Throws<CinemaException>(() => service.Book(showing.Id, "Bob", [new('A', 1), new('A', 2)]));
        Assert.Equal(new HashSet<SeatId> { new('A', 2) }, service.GetTakenSeats(showing.Id));
        Assert.Equal("B2", service.Book(showing.Id, "Cy", [new('A', 1)]).Code);
    }

    [Fact]
    public void CancelFreesSeats()
    {
        var (service, showing) = CreateShowing(3, 5);
        var booking = service.Book(showing.Id, "Ann", [new('A', 1), new('A', 2)]);
        var cancelled = service.Cancel(booking.Id);
        Assert.Equal(BookingStatus.Cancelled, cancelled.Status);
        Assert.Equal(booking.Seats, cancelled.Seats);
        Assert.Empty(service.GetTakenSeats(showing.Id));
        Assert.Equal(cancelled, service.FindBooking(booking.Id));
    }

    [Fact]
    public void CancelTwiceThrows()
    {
        var (service, showing) = CreateShowing(3, 5);
        var booking = service.Book(showing.Id, "Ann", [new('A', 1)]);
        var cancelled = service.Cancel(booking.Id);
        var e = Assert.Throws<CinemaException>(() => service.Cancel(booking.Id));
        Assert.Equal(Messages.AlreadyCancelled(cancelled), e.Message);
    }

    [Fact]
    public void GetActiveBookingsExcludesCancelled()
    {
        var (service, showing) = CreateShowing(3, 5);
        var first = service.Book(showing.Id, "Ann", [new('A', 1)]);
        var second = service.Book(showing.Id, "Bob", [new('A', 2)]);
        var third = service.Book(showing.Id, "Cy", [new('A', 3)]);
        service.Cancel(second.Id);
        Assert.Equal([first, third], service.GetActiveBookings(showing.Id));
    }

    [Fact]
    public void CountAvailableReflectsActiveBookings()
    {
        var (service, showing) = CreateShowing(3, 5);
        Assert.Equal(15, service.CountAvailable(showing.Id));
        var booking = service.Book(showing.Id, "Ann", [new('A', 1), new('B', 2)]);
        Assert.Equal(13, service.CountAvailable(showing.Id));
        service.Cancel(booking.Id);
        Assert.Equal(15, service.CountAvailable(showing.Id));
    }

    private static (CinemaService Service, Showing Showing) CreateShowing(int rows, int seatsPerRow)
    {
        var service = new CinemaService();
        service.ConfigureHall(rows, seatsPerRow);
        var movie = service.AddMovie("Inception", 148);
        return (service, service.AddShowing(movie.Id, Evening));
    }
}
