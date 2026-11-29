using System.Text;
using CinemaBooking.Cli;

namespace CinemaBooking.Tests;

public class SessionTests
{
    private const string InvalidArgumentsLine =
        "Error: Invalid command-line arguments. Run with no arguments for interactive mode, or with --file <path> for file mode.";

    [Fact]
    public void NonASCIILookalikeIsNotFolded()
    {
        var (stdout, _) = TestHarness.Run("exıt\n");
        Assert.Equal(
            TestHarness.Lines(TestHarness.Banner, "Error: Unknown command 'exıt'. Type 'help' for a list of commands."),
            stdout);
    }

    [Fact]
    public void VerticalTabIsNotWhitespace()
    {
        var (stdout, _) = TestHarness.Run("movies\u000B\n");
        Assert.Equal(
            TestHarness.Lines(
                TestHarness.Banner,
                "Error: Unknown command 'movies\u000B'. Type 'help' for a list of commands."),
            stdout);
    }

    [Fact]
    public void RunsOffline()
    {
        var caseDirectory = Path.Combine(ConformanceTests.CasesDirectory(), "001-golden");
        var (stdout, exitCode) = TestHarness.RunBytes(File.ReadAllBytes(Path.Combine(caseDirectory, "input.txt")));
        Assert.Equal(File.ReadAllText(Path.Combine(caseDirectory, "expected-stdout.txt"), new UTF8Encoding(false)), stdout);
        Assert.Equal(1, exitCode);
    }

    [Fact]
    public void StateIsNotPersisted()
    {
        TestHarness.Run(TestHarness.Lines("hall 3 5", "add-movie Up 96", "add-showing M1 2026-12-01 10:00", "exit"));
        var (stdout, _) = TestHarness.Run("showings\n");
        Assert.Equal(TestHarness.Lines(TestHarness.Banner, "No showings."), stdout);
    }

    [Fact]
    public void BannerIsPrintedFirst()
    {
        var (stdout, exitCode) = TestHarness.Run(string.Empty);
        Assert.Equal(TestHarness.Banner + "\n", stdout);
        Assert.Equal(0, exitCode);
    }

    [Fact]
    public void FileModeRunsAScript()
    {
        var directory = CreateTempDirectory();
        File.WriteAllText(Path.Combine(directory, "script.txt"), "movies\nexit\n");
        var (stdout, exitCode) = TestHarness.Run(
            string.Empty,
            args: ["--file", "script.txt"],
            baseDirectory: directory,
            stdin: new ThrowingStream());
        Assert.Equal(TestHarness.Lines(TestHarness.Banner, "No movies.", "Goodbye."), stdout);
        Assert.Equal(0, exitCode);
    }

    [Theory]
    [InlineData("001-golden")]
    [InlineData("009-encoding")]
    [InlineData("014-unicode-traps")]
    [InlineData("017-more-traps")]
    public void FileModeEqualsRedirectedInput(string caseName)
    {
        var inputPath = Path.Combine(ConformanceTests.CasesDirectory(), caseName, "input.txt");
        var bytes = File.ReadAllBytes(inputPath);
        var redirected = TestHarness.RunBytes(bytes);
        var fileMode = TestHarness.RunBytes([], args: ["--file", inputPath], stdin: new ThrowingStream());
        Assert.Equal(redirected.Stdout, fileMode.Stdout);
        Assert.Equal(redirected.ExitCode, fileMode.ExitCode);
    }

    [Fact]
    public void FileModeFromATerminalShowsNoPrompt()
    {
        var directory = CreateTempDirectory();
        File.WriteAllText(Path.Combine(directory, "script.txt"), "movies\n");
        var (stdout, exitCode) = TestHarness.Run(
            string.Empty,
            interactive: true,
            args: ["--file", "script.txt"],
            baseDirectory: directory,
            stdin: new ThrowingStream());
        Assert.Equal(TestHarness.Lines(TestHarness.Banner, "No movies."), stdout);
        Assert.DoesNotContain("> ", stdout);
        Assert.Equal(0, exitCode);
    }

    [Fact]
    public void MissingFile()
    {
        var (stdout, exitCode) = TestHarness.Run(
            string.Empty,
            args: ["--file", "missing.txt"],
            baseDirectory: CreateTempDirectory(),
            stdin: new ThrowingStream());
        Assert.Equal("Error: Cannot read file 'missing.txt'.\n", stdout);
        Assert.Equal(2, exitCode);
    }

    [Fact]
    public void InvalidArguments()
    {
        var (stdout, exitCode) = TestHarness.Run(
            string.Empty,
            args: ["setup.txt"],
            baseDirectory: CreateTempDirectory(),
            stdin: new ThrowingStream());
        Assert.Equal(InvalidArgumentsLine + "\n", stdout);
        Assert.Equal(2, exitCode);
    }

    [Fact]
    public void OptionIsCaseSensitive()
    {
        var directory = CreateTempDirectory();
        File.WriteAllText(Path.Combine(directory, "script.txt"), "movies\n");
        var (stdout, exitCode) = TestHarness.Run(
            string.Empty,
            args: ["--FILE", "script.txt"],
            baseDirectory: directory,
            stdin: new ThrowingStream());
        Assert.Equal(InvalidArgumentsLine + "\n", stdout);
        Assert.Equal(2, exitCode);
    }

    [Fact]
    public void RedirectedInputHasNoPrompt()
    {
        var (stdout, _) = TestHarness.Run("movies\n");
        Assert.Equal(TestHarness.Lines(TestHarness.Banner, "No movies."), stdout);
    }

    [Fact]
    public void TerminalInputShowsPrompt()
    {
        var (stdout, _) = TestHarness.Run("movies\n", interactive: true);
        Assert.Equal(TestHarness.Banner + "\n> No movies.\n> ", stdout);
    }

    [Fact]
    public void ResponseAppearsBeforeTheNextLineIsTyped()
    {
        using var output = new MemoryStream();
        var input = new ScriptedStream(output);
        var exitCode = App.Run([], input, output, false, Program.OpenForReading);
        Assert.Equal(2, input.Reads);
        Assert.Equal(0, exitCode);
    }

    [Fact]
    public void IgnoredLines()
    {
        var (stdout, exitCode) = TestHarness.Run("\n   \t\n# a comment\n   #indented comment\n");
        Assert.Equal(TestHarness.Banner + "\n", stdout);
        Assert.Equal(0, exitCode);
    }

    [Fact]
    public void KeywordIsCaseInsensitive()
    {
        var (stdout, _) = TestHarness.Run("MoViEs\n");
        Assert.Equal(TestHarness.Lines(TestHarness.Banner, "No movies."), stdout);
    }

    [Fact]
    public void UnknownCommand()
    {
        var (stdout, _) = TestHarness.Run("Delete S1\n");
        Assert.Equal(
            TestHarness.Lines(TestHarness.Banner, "Error: Unknown command 'Delete'. Type 'help' for a list of commands."),
            stdout);
    }

    [Fact]
    public void EmptyQuotedKeyword()
    {
        var (stdout, _) = TestHarness.Run("\"\"\n");
        Assert.Equal(
            TestHarness.Lines(TestHarness.Banner, "Error: Unknown command ''. Type 'help' for a list of commands."),
            stdout);
    }

    [Fact]
    public void WrongArgumentCount()
    {
        var (stdout, exitCode) = TestHarness.Run("exit now\nmovies\n");
        Assert.Equal(TestHarness.Lines(TestHarness.Banner, "Error: Usage: exit", "No movies."), stdout);
        Assert.Equal(1, exitCode);
    }

    [Fact]
    public void BookNeedsThreeArguments()
    {
        var (stdout, _) = TestHarness.Run("book S1 Bob\n");
        Assert.Equal(
            TestHarness.Lines(TestHarness.Banner, "Error: Usage: book <showingId> <name> <seat> [<seat> ...]"),
            stdout);
    }

    [Fact]
    public void EchoOfAQuotedToken()
    {
        var (stdout, _) = TestHarness.Run("seats \"s 1\"\n");
        Assert.Equal(TestHarness.Lines(TestHarness.Banner, "Error: Showing 's 1' not found."), stdout);
    }

    [Fact]
    public void ErrorsGoToStandardOutput()
    {
        using var stdin = new MemoryStream(Encoding.UTF8.GetBytes("nope\n"));
        using var stdout = new MemoryStream();
        using var stderr = new MemoryStream();
        var exitCode = Program.Guard(() => App.Run([], stdin, stdout, false, Program.OpenForReading), stderr);
        Assert.Equal(
            TestHarness.Lines(TestHarness.Banner, "Error: Unknown command 'nope'. Type 'help' for a list of commands."),
            Encoding.UTF8.GetString(stdout.ToArray()));
        Assert.Empty(stderr.ToArray());
        Assert.Equal(1, exitCode);
    }

    [Fact]
    public void HelpOutput()
    {
        var expectedPath = Path.Combine(ConformanceTests.CasesDirectory(), "002-session", "expected-stdout.txt");
        var expected = File.ReadAllText(expectedPath, new UTF8Encoding(false)).Split('\n')[1..14];
        var (stdout, exitCode) = TestHarness.Run("help\n");
        Assert.Equal(TestHarness.Lines([TestHarness.Banner, .. expected]), stdout);
        Assert.Equal(0, exitCode);
    }

    [Fact]
    public void InputReadFailureIsFatal()
    {
        using var output = new MemoryStream();
        using var stderr = new MemoryStream();
        var exitCode = Program.Guard(
            () => App.Run([], new ThrowingStream(), output, false, Program.OpenForReading),
            stderr);
        Assert.Equal(2, exitCode);
        Assert.Equal("Fatal error.\n", Encoding.UTF8.GetString(stderr.ToArray()));
        Assert.Equal(TestHarness.Banner + "\n", Encoding.UTF8.GetString(output.ToArray()));
    }

    [Fact]
    public void InputReadFailureIsFatalInFileMode()
    {
        using var output = new MemoryStream();
        using var stderr = new MemoryStream();
        var exitCode = Program.Guard(
            () => App.Run(["--file", "x"], new ThrowingStream(), output, false, _ => new ThrowingStream()),
            stderr);
        Assert.Equal(2, exitCode);
        Assert.Equal("Fatal error.\n", Encoding.UTF8.GetString(stderr.ToArray()));
        Assert.Equal(TestHarness.Banner + "\n", Encoding.UTF8.GetString(output.ToArray()));
    }

    [Fact]
    public void ErrorsSetExitCode1()
    {
        var (stdout, exitCode) = TestHarness.Run("nope\nexit\n");
        Assert.Equal(
            TestHarness.Lines(
                TestHarness.Banner,
                "Error: Unknown command 'nope'. Type 'help' for a list of commands.",
                "Goodbye."),
            stdout);
        Assert.Equal(1, exitCode);
    }

    [Fact]
    public void EndOfInputWithoutExit()
    {
        var (stdout, exitCode) = TestHarness.Run("movies\n");
        Assert.Equal(TestHarness.Lines(TestHarness.Banner, "No movies."), stdout);
        Assert.Equal(0, exitCode);
    }

    [Fact]
    public void LinesAfterExitAreNotRead()
    {
        var (stdout, exitCode) = TestHarness.Run("exit\nnope\n");
        Assert.Equal(TestHarness.Lines(TestHarness.Banner, "Goodbye."), stdout);
        Assert.Equal(0, exitCode);
    }

    [Fact]
    public void InternalFaultIsContained()
    {
        var calls = 0;
        var (stdout, exitCode) = TestHarness.Run(
            "movies\nexit\n",
            beforeExecute: _ =>
            {
                if (++calls == 1)
                {
                    throw new InvalidOperationException("Injected fault.");
                }
            });
        Assert.Equal(TestHarness.Lines(TestHarness.Banner, "Error: An unexpected error occurred.", "Goodbye."), stdout);
        Assert.Equal(1, exitCode);
    }

    private static string CreateTempDirectory() => Directory.CreateTempSubdirectory("cinema-booking-tests-").FullName;

    /// <summary>A readable stream whose every read fails with an I/O error.</summary>
    private sealed class ThrowingStream : Stream
    {
        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Flush()
        {
        }

        public override int Read(byte[] buffer, int offset, int count) => throw new IOException("Read failed.");

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }

    /// <summary>Returns <c>movies\n</c> on the first read; on the second read checks the output is already written.</summary>
    private sealed class ScriptedStream(MemoryStream output) : Stream
    {
        public int Reads { get; private set; }

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Flush()
        {
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            Reads++;
            if (Reads == 1)
            {
                var line = Encoding.ASCII.GetBytes("movies\n");
                line.CopyTo(buffer, offset);
                return line.Length;
            }

            Assert.Equal(
                TestHarness.Lines(TestHarness.Banner, "No movies."),
                Encoding.UTF8.GetString(output.ToArray()));
            return 0;
        }

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }

    [Fact]
    public void RedirectionSharesFileOffset()
    {
        // Implementation review r2 F-01: on POSIX the program must write at the shared file offset, so appending
        // and grouped redirections keep every byte. Runs the real executable through /bin/sh. Not applicable on Windows.
        if (OperatingSystem.IsWindows())
        {
            return;
        }

        var dir = Directory.CreateTempSubdirectory().FullName;
        try
        {
            File.WriteAllText(Path.Combine(dir, "in.txt"), "movies\n");
            var dll = typeof(Program).Assembly.Location;
            var host = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet";
            const string script = "printf 'LOG\\n' > out; { \"$0\" \"$1\" < in.txt >> out; echo \"cli=$?\" > code; echo AFTER; } >> out";
            var psi = new System.Diagnostics.ProcessStartInfo("/bin/sh", ["-c", script, host, dll]) { WorkingDirectory = dir };
            using var process = System.Diagnostics.Process.Start(psi)!;
            if (!process.WaitForExit(60_000))
            {
                process.Kill(entireProcessTree: true);
                Assert.Fail("The CLI did not finish within 60 seconds.");
            }

            Assert.Equal("cli=0\n", File.ReadAllText(Path.Combine(dir, "code")));
            Assert.Equal(
                "LOG\n" + TestHarness.Lines(TestHarness.Banner, "No movies.") + "AFTER\n",
                File.ReadAllText(Path.Combine(dir, "out")));
        }
        finally
        {
            Directory.Delete(dir, true);
        }
    }
}
