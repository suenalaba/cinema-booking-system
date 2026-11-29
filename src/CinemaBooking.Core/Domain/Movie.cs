namespace CinemaBooking.Core.Domain;

public sealed record Movie(int Id, string Title, int DurationMinutes)
{
    public string Code => $"M{Id}";
}
