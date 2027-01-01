using SharpJs.Web;

[Chunk("stream-operations.js")]
public static class StreamOperations
{
    private sealed class CancelSink : MemoryStream
    {
        public readonly OperationCanceledException Error = new();
        public override void Write(byte[] buffer, int offset, int count) => throw Error;
    }

    public static async Task<bool> CanceledWriter()
    {
        using var sink = new CancelSink();
        Task write = sink.WriteAsync([1], 0, 1, CancellationToken.None);
        try { await write; }
        catch (OperationCanceledException e) { return write.IsCanceled && ReferenceEquals(e, sink.Error); }
        return false;
    }

    public static int Buffer(bool visible)
    {
        byte[] bytes = [7, 8, 9];
        using var stream = new MemoryStream(bytes, 1, 2, true, visible);
        stream.GetBuffer()[1] = 4;
        return bytes[1];
    }

    private sealed class Sink : Stream
    {
        public int Result;
        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override void Flush() { }
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count)
        {
            if (buffer[offset] == 0) throw new IOException("write");
            for (int i = 0; i < count; i++) Result = Result * 10 + buffer[offset + i];
        }
    }

    public static async Task<string> WriteWindow(int mode)
    {
        var sink = new Sink();
        await using Stream output = sink;
        byte[] bytes = [9, (byte)(mode == 1 ? 0 : 1), 2, 3];
        string outcome = "done";
        try { await output.WriteAsync(bytes.AsMemory(1, 2), new CancellationToken(mode == 2)); }
        catch (OperationCanceledException) { outcome = "cancel"; }
        catch (IOException) { outcome = "error"; }
        return outcome + "/" + sink.Result;
    }

    public static int Storage(int mode)
    {
        if (mode == 0) GC.SuppressFinalize(null!);
        GC.SuppressFinalize(new object());
        if (mode == 1) return GC.AllocateUninitializedArray<int>(-1).Length;
        if (mode == 2) return GC.AllocateUninitializedArray<object>(2)[1] == null ? 1 : -1;
        var bytes = GC.AllocateUninitializedArray<byte>(3, pinned: true);
        bytes[1] = 32;
        return bytes.Length + bytes[1];
    }

    private static int Read(Stream source, byte[] buffer) => source.Read(buffer, 1, 2);

    public static string Memory(int mode)
    {
        if (mode == 0) return new IOException("reading").Message;
        if (mode == 1)
        {
            using var output = new MemoryStream();
            Stream stream = output;
            stream.Write(new byte[] { 1, 2, 3, 4 }, 1, 3);
            stream.Position = 1;
            stream.Write(new byte[] { 7 }, 0, 1);
            return string.Join(",", output.ToArray()) + "/" + stream.Position + "/" + stream.Length;
        }
        byte[] data = [1, 2, 3, 4, 5];
        var slice = new MemoryStream(data, 1, 3);
        using Stream input = slice;
        if (mode == 2)
        {
            var buffer = new byte[4];
            int first = Read(input, buffer);
            int second = Read(input, buffer);
            return first + "/" + second + "/" + Read(input, buffer) + "/" + string.Join(",", buffer);
        }
        if (mode == 3)
        {
            input.Position = 1;
            input.Write(new byte[] { 7, 8 }, 0, 2);
            return string.Join(",", data) + "/" + string.Join(",", slice.ToArray());
        }
        if (mode == 4 || mode == 5)
        {
            var destination = new byte[mode == 4 ? 3 : 4];
            input.ReadExactly(destination.AsSpan());
            return string.Join(",", destination);
        }
        if (mode == 6)
        {
            input.Dispose();
            return input.CanRead + "/" + input.CanSeek + "/" + input.CanWrite + "/" + string.Join(",", slice.ToArray());
        }
        if (mode == 7) input.Dispose();
        if (mode == 8) input.Write(data, 0, data.Length);
        if (mode == 9) input.Position = (long)int.MaxValue + 1;
        if (mode == 10) slice.Capacity = 1;
        if (mode == 11) input.Seek(-1, SeekOrigin.Begin);
        if (mode == 12) input.Seek(0, (SeekOrigin)33);
        if (mode == 13) return new MemoryStream(data, 4, 2).Length.ToString();
        if (mode == 14) new MemoryStream(data, writable: false).Write(data, 0, 1);
        if (mode == 15)
        {
            using var empty = new MemoryStream();
            empty.Position = int.MaxValue;
            empty.Write(data, 0, 1);
        }
        return input.Length.ToString();
    }
}
