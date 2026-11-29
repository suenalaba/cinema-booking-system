namespace CinemaBooking.Core.Domain;

/// <summary>A seat: an uppercase row letter A-Z and a seat number of at least 1.</summary>
public readonly record struct SeatId(char Row, int Number) : IComparable<SeatId>
{
    /// <summary>Seat order: by row, then by seat number numerically.</summary>
    public int CompareTo(SeatId other)
    {
        var byRow = Row.CompareTo(other.Row);
        return byRow != 0 ? byRow : Number.CompareTo(other.Number);
    }

    /// <summary>The canonical form, e.g. <c>A10</c>.</summary>
    public override string ToString() => $"{Row}{Number}";
}
