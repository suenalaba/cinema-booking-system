using System.Text;
using CinemaBooking.Cli;

namespace CinemaBooking.Tests;

public class ConformanceTests
{
    public static TheoryData<string> Cases()
    {
        var data = new TheoryData<string>();
        foreach (var directory in Directory.GetDirectories(CasesDirectory()).Order(StringComparer.Ordinal))
        {
            data.Add(Path.GetFileName(directory));
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void CasePasses(string caseName)
    {
        var caseDirectory = Path.Combine(CasesDirectory(), caseName);
        var argsPath = Path.Combine(caseDirectory, "args.txt");
        var args = File.Exists(argsPath) ? File.ReadAllLines(argsPath) : [];

        using var stdin = new MemoryStream(File.ReadAllBytes(Path.Combine(caseDirectory, "input.txt")));
        using var stdout = new MemoryStream();
        var exitCode = App.Run(
            args,
            stdin,
            stdout,
            false,
            path => Program.OpenForReading(path.Length == 0 ? path : Path.Combine(caseDirectory, path)));

        var expectedStdout = File.ReadAllBytes(Path.Combine(caseDirectory, "expected-stdout.txt"));
        var expectedExitCode = int.Parse(
            File.ReadAllText(Path.Combine(caseDirectory, "expected-exit-code.txt")).Trim(),
            System.Globalization.CultureInfo.InvariantCulture);
        Assert.Equal(Encoding.UTF8.GetString(expectedStdout), Encoding.UTF8.GetString(stdout.ToArray()));
        Assert.Equal(expectedStdout, stdout.ToArray());
        Assert.Equal(expectedExitCode, exitCode);
    }

    /// <summary>The <c>conformance/cases</c> folder, found by walking up to the folder holding the solution file.</summary>
    internal static string CasesDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "CinemaBooking.sln")))
        {
            directory = directory.Parent;
        }

        if (directory is null)
        {
            throw new InvalidOperationException("CinemaBooking.sln not found above the test output folder.");
        }

        return Path.Combine(directory.FullName, "conformance", "cases");
    }
}
