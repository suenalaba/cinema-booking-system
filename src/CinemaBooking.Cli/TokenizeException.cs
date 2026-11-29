using CinemaBooking.Core;

namespace CinemaBooking.Cli;

internal sealed class TokenizeException() : Exception(Messages.MalformedQuote());
