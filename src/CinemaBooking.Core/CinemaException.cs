namespace CinemaBooking.Core;

/// <summary>A specified user-facing error. The message is the exact text without the <c>Error: </c> prefix.</summary>
public sealed class CinemaException(string message) : Exception(message);
