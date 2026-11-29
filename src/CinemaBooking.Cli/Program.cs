using System.Text;

namespace CinemaBooking.Cli;

internal static class Program
{
    static int Main(string[] args)
    {
        var interactive = !Console.IsInputRedirected;
        if (interactive && args.Length == 0 && OperatingSystem.IsWindows())
        {
            Console.InputEncoding = new UTF8Encoding(false);
            Console.OutputEncoding = new UTF8Encoding(false);
        }

        return Guard(
            () => App.Run(args, OpenStandard(0, FileAccess.Read), OpenStandard(1, FileAccess.Write), interactive, OpenForReading),
            OpenStandard(2, FileAccess.Write));
    }

    /// <summary>
    /// Opens a standard stream. On Windows this uses the console streams. Elsewhere it uses <see cref="PosixFdStream"/>,
    /// because the console streams write terminal control sequences when stdout is a terminal.
    /// </summary>
    internal static Stream OpenStandard(int fd, FileAccess access)
    {
        if (OperatingSystem.IsWindows())
        {
            return fd switch
            {
                0 => Console.OpenStandardInput(),
                1 => Console.OpenStandardOutput(),
                _ => Console.OpenStandardError(),
            };
        }

        return new PosixFdStream(fd, access == FileAccess.Read);
    }

    /// <summary>Runs the body. On any exception, tries to write <c>Fatal error.\n</c> to stderr and returns 2.</summary>
    internal static int Guard(Func<int> body, Stream stderr)
    {
        try
        {
            return body();
        }
        catch (Exception)
        {
            try
            {
                var bytes = Encoding.UTF8.GetBytes("Fatal error.\n");
                stderr.Write(bytes, 0, bytes.Length);
                stderr.Flush();
            }
            catch (Exception)
            {
                // Writing the fatal notice is best effort only.
            }

            return 2;
        }
    }

    internal static Stream OpenForReading(string path) =>
        new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
}
