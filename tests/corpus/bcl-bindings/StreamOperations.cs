using SharpJs.Web;

[Chunk("stream-operations.js")]
public static class StreamOperations
{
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
