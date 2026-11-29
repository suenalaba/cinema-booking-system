using System.Runtime.InteropServices;

namespace CinemaBooking.Cli;

/// <summary>
/// An unbuffered stream over a POSIX file descriptor that uses plain <c>read</c>/<c>write</c>, so it shares the file
/// offset with other processes (correct for <c>&gt;&gt;</c>, <c>2&gt;&amp;1</c> and grouped redirections) and writes
/// no terminal control sequences. Not used on Windows.
/// </summary>
internal sealed class PosixFdStream(int fd, bool canRead) : Stream
{
    private const int Eintr = 4;

    public override bool CanRead => canRead;

    public override bool CanWrite => !canRead;

    public override bool CanSeek => false;

    public override long Length => throw new NotSupportedException();

    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override int Read(byte[] buffer, int offset, int count) => Read(buffer.AsSpan(offset, count));

    public override int Read(Span<byte> buffer)
    {
        if (buffer.IsEmpty)
        {
            return 0;
        }

        while (true)
        {
            var n = SysRead(fd, ref MemoryMarshal.GetReference(buffer), buffer.Length);
            if (n >= 0)
            {
                return (int)n;
            }

            ThrowUnlessInterrupted();
        }
    }

    public override void Write(byte[] buffer, int offset, int count) => Write(buffer.AsSpan(offset, count));

    public override void Write(ReadOnlySpan<byte> buffer)
    {
        while (!buffer.IsEmpty)
        {
            var n = SysWrite(fd, ref MemoryMarshal.GetReference(buffer), buffer.Length);
            if (n >= 0)
            {
                buffer = buffer[(int)n..];
                continue;
            }

            ThrowUnlessInterrupted();
        }
    }

    public override void Flush()
    {
    }

    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    public override void SetLength(long value) => throw new NotSupportedException();

    private static void ThrowUnlessInterrupted()
    {
        var errno = Marshal.GetLastPInvokeError();
        if (errno != Eintr)
        {
            throw new IOException($"I/O error (errno {errno}).");
        }
    }

    // Classic DllImport (not LibraryImport) so the project needs no AllowUnsafeBlocks (design.md build files are exact).
    [DllImport("libc", EntryPoint = "read", SetLastError = true)]
    private static extern nint SysRead(int fd, ref byte buffer, nint count);

    [DllImport("libc", EntryPoint = "write", SetLastError = true)]
    private static extern nint SysWrite(int fd, ref byte buffer, nint count);
}
