using System.Text;
using CinemaBooking.Cli;

namespace CinemaBooking.Tests;

/// <summary>Runs the console application in-process over memory streams.</summary>
internal static class TestHarness
{
    internal const string Banner =
        "Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands.";

    public static (string Stdout, int ExitCode) Run(
        string input,
        bool interactive = false,
        string[]? args = null,
        Action<string>? beforeExecute = null,
        string? baseDirectory = null,
        Stream? stdin = null) =>
        RunBytes(Encoding.UTF8.GetBytes(input), interactive, args, beforeExecute, baseDirectory, stdin);

    public static (string Stdout, int ExitCode) RunBytes(
        byte[] input,
        bool interactive = false,
        string[]? args = null,
        Action<string>? beforeExecute = null,
        string? baseDirectory = null,
        Stream? stdin = null)
    {
        using var source = stdin ?? new MemoryStream(input);
        using var output = new MemoryStream();
        var directory = baseDirectory ?? Directory.GetCurrentDirectory();
        var exitCode = App.Run(
            args ?? [],
            source,
            output,
            interactive,
            path => Program.OpenForReading(path.Length == 0 ? path : Path.Combine(directory, path)),
            beforeExecute);
        return (new UTF8Encoding(false).GetString(output.ToArray()), exitCode);
    }

    public static string Lines(params string[] lines) => string.Join("\n", lines) + "\n";
}
