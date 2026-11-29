namespace CinemaBooking.Core.Domain;

/// <summary>A showing. <see cref="Start"/> is an SGT wall-clock value with <see cref="DateTimeKind.Unspecified"/>.</summary>
public sealed record Showing(int Id, Movie Movie, DateTime Start)
{
    public DateTime End => Start.AddMinutes(Movie.DurationMinutes);

    public string Code => $"S{Id}";
}
