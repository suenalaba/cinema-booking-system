namespace CinemaBooking.Core.Domain;

/// <summary>A booking. <see cref="Seats"/> is stored in seat order.</summary>
public sealed record Booking(int Id, int ShowingId, string CustomerName, IReadOnlyList<SeatId> Seats, BookingStatus Status)
{
    public string Code => $"B{Id}";
}
