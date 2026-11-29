namespace CinemaBooking.Core.Domain;

/// <summary>The single rectangular hall.</summary>
public sealed record Hall(int Rows, int SeatsPerRow)
{
    public int Capacity => Rows * SeatsPerRow;

    public char LastRow => (char)('A' + Rows - 1);

    public bool Contains(SeatId seat) =>
        seat.Row >= 'A' && seat.Row <= LastRow && seat.Number >= 1 && seat.Number <= SeatsPerRow;
}
