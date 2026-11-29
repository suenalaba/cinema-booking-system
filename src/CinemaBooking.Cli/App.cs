using System.Text;
using CinemaBooking.Core;

namespace CinemaBooking.Cli;

/// <summary>The session: argument handling, banner, prompt, read-execute-write loop, flushing and exit codes.</summary>
internal static class App
{
    private const string Banner =
        "Cinema Seat Booking. All times are SGT (UTC+08:00). Type 'help' for a list of commands.";

    private const string Prompt = "> ";

    public static int Run(
        string[] args,
        Stream stdin,
        Stream stdout,
        bool stdinIsTerminal,
        Func<string, Stream> openFile,
        Action<string>? beforeExecute = null)
    {
        var writer = new StreamWriter(stdout, new UTF8Encoding(false)) { NewLine = "\n", AutoFlush = false };

        if (args.Length == 0)
        {
            return RunSession(stdin, writer, stdinIsTerminal, beforeExecute);
        }

        if (args.Length == 2 && string.Equals(args[0], "--file", StringComparison.Ordinal))
        {
            Stream source;
            try
            {
                source = openFile(args[1]);
            }
            catch (Exception)
            {
                writer.WriteLine("Error: " + Messages.CannotReadFile(args[1]));
                writer.Flush();
                return 2;
            }

            using (source)
            {
                return RunSession(source, writer, showPrompt: false, beforeExecute);
            }
        }

        writer.WriteLine("Error: " + Messages.InvalidArguments());
        writer.Flush();
        return 2;
    }

    private static int RunSession(Stream source, StreamWriter writer, bool showPrompt, Action<string>? beforeExecute)
    {
        var processor = new CommandProcessor(new CinemaService(), beforeExecute);
        var reader = new InputReader(source);
        var anyError = false;

        writer.WriteLine(Banner);
        writer.Flush();

        while (true)
        {
            if (showPrompt)
            {
                writer.Write(Prompt);
            }

            writer.Flush();

            var line = reader.ReadLine();
            if (line is null)
            {
                break;
            }

            var result = processor.Execute(line);
            foreach (var output in result.Lines)
            {
                writer.WriteLine(output);
            }

            writer.Flush();
            anyError |= result.IsError;
            if (result.ExitRequested)
            {
                break;
            }
        }

        writer.Flush();
        return anyError ? 1 : 0;
    }
}
