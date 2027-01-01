using System.IO.Compression;
using SharpJs.Web;

[Chunk("compression.js")]
public static class Compression
{
    private const string Stored = "AQwA8/8wMTIzNDU2Nzg5Ojs=";
    private const string Fixed = "MzA0MjYxNTO3sLSytrG1s3cwGHECAA==";

    private static byte[] Pattern(int count)
    {
        var bytes = new byte[count];
        for (int i = 0; i < count; i++) bytes[i] = (byte)(48 + i % 17);
        return bytes;
    }

    private static int Check(byte[] compressed, int size)
    {
        using var input = new MemoryStream(compressed);
        using var stream = new DeflateStream(input, CompressionMode.Decompress);
        var bytes = new byte[size];
        int pos = 0;
        while (pos < size)
        {
            int n = stream.Read(bytes, pos, Math.Min(13, size - pos));
            if (n == 0) break;
            pos += n;
        }
        if (stream.ReadByte() != -1 || !bytes.AsSpan(0, pos).SequenceEqual(Pattern(pos))) return -1;
        return pos;
    }

    public static int Blocks(int mode)
    {
        if (mode == 0) return Check(Convert.FromBase64String(Stored), 12);
        if (mode == 1) return Check(Convert.FromBase64String(Fixed), 259);
        if (mode == 2) return Check([3, 0], 2);
        if (mode == 3) return Check([7], 2);
        if (mode == 4) return Check([1, 2, 0, 255, 255], 2);
        if (mode == 5) return Check([3, 2, 0], 2);
        if (mode == 6) return Check([1, 12, 0, 243, 255, 48, 49], 12);
        if (mode == 7) return Check([], 5);
        using var data = new MemoryStream();
        if (mode >= 8 && mode <= 11)
        {
            using (var writer = mode == 8 ? new DeflateStream(data, CompressionMode.Compress, true) :
                new DeflateStream(data, mode == 9 ? CompressionLevel.NoCompression : CompressionLevel.Fastest, true))
            {
                var bytes = Pattern(mode == 11 ? 70000 : 4096);
                writer.Write(bytes.AsSpan(0, 17));
                writer.Flush();
                writer.Write(bytes, 17, bytes.Length - 17);
            }
            return Check(data.ToArray(), mode == 11 ? 70000 : 4096);
        }
        if (mode == 12)
        {
            using var writer = new DeflateStream(data, CompressionLevel.Optimal);
            return ReferenceEquals(data, writer.BaseStream) && writer.CanWrite && !writer.CanRead && !writer.CanSeek ? 12 : -1;
        }
        if (mode == 13) new DeflateStream(null!, CompressionMode.Decompress).Dispose();
        if (mode == 14) new DeflateStream(data, (CompressionMode)4).Dispose();
        if (mode == 15) new DeflateStream(data, (CompressionLevel)4).Dispose();
        if (mode == 16)
        {
            using var readOnly = new MemoryStream(new byte[1], false);
            new DeflateStream(readOnly, CompressionMode.Compress).Dispose();
        }
        using var reader = new DeflateStream(data, CompressionMode.Decompress, mode == 17);
        switch (mode)
        {
            case 17: reader.Dispose(); return data.CanRead && !reader.CanRead && reader.BaseStream == null ? 17 : -1;
            case 18: reader.Dispose(); return data.CanRead ? -1 : 18;
            case 19: return (int)reader.Length;
            case 20: return (int)reader.Seek(0, SeekOrigin.Begin);
            case 21: reader.WriteByte(0); break;
            case 22: reader.Dispose(); return reader.ReadByte();
            case 23:
                var compressed = Convert.FromBase64String(Fixed);
                data.Write(compressed);
                data.WriteByte(77);
                data.Position = 0;
                using (var output = new MemoryStream())
                {
                    reader.CopyTo(output);
                    return output.ToArray().AsSpan().SequenceEqual(Pattern(259)) ? data.ReadByte() : -1;
                }
            case 24:
                using (var writer = new DeflateStream(data, CompressionMode.Compress)) return writer.ReadByte();
            case 25: reader.Flush(); return reader.CanRead ? 25 : -1;
            case 26: return reader.Read(new byte[1], -1, 0);
            case 27: return Check([5, 0, 0, 0], 5);
            case 28:
                var missing = new byte[40];
                missing[0] = 5;
                return Check(missing, 5);
            case 29: reader.Dispose(); return data.CanRead || reader.CanRead ? -1 : 29;
        }
        return -1;
    }
}
