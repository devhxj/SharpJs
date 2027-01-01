using System.Text;
using SharpJs.Web;

[Chunk("stream-text.js")]
public static class StreamText
{
    private static Encoding Select(int mode) => mode switch
    {
        0 => Encoding.UTF8,
        1 => Encoding.Unicode,
        2 => Encoding.BigEndianUnicode,
        3 => Encoding.UTF32,
        4 => new UTF32Encoding(true, true),
        5 => Encoding.ASCII,
        6 => new UnicodeEncoding(true, false, true),
        _ => new UTF32Encoding(false, false, true)
    };

    public static string Wide(int mode)
    {
        var codec = Select(mode);
        var bytes = codec.GetBytes("\ufeffA水😁\ud800");
        return codec.CodePage + "|" + codec.Preamble.Length + "|" + Convert.ToBase64String(bytes)
            + "|" + codec.GetString(bytes) + "|" + codec.GetMaxByteCount(3) + "|" + codec.GetMaxCharCount(7);
    }

    public static string Chunks(int mode)
    {
        var codec = Select(mode);
        var decoder = codec.GetDecoder();
        if (mode == 6) return codec.GetString(new byte[] { 0xd8, 0x00 });
        if (mode == 7) return codec.GetString(new byte[] { 0xff, 0xff, 0xff, 0xff });
        byte[] data = mode == 8 ? [0x41, 0, 0, 0] : codec.GetBytes("水😃\ufeff");
        char[] chars = new char[16];
        if (mode == 9) return decoder.GetChars(data, 0, data.Length, chars, 15, true).ToString();
        int count = decoder.GetChars(data, 0, 1, chars, 1, false);
        decoder.Reset();
        int offset = 1;
        for (int i = 0; i < data.Length; ++i)
            offset += decoder.GetChars(data, i, 1, chars, offset, false);
        offset += decoder.GetChars(data, data.Length, 0, chars, offset, true);
        return count + "|" + new string(chars, 1, offset - 1);
    }

    public static string Read(int mode)
    {
        if (mode == 10) return new StreamReader((Stream)null!).ReadToEnd();
        var codec = Select(mode < 5 ? mode : 0);
        using var data = new MemoryStream();
        if (mode == 7) data.Dispose();
        else if (mode != 9)
        {
            var preamble = codec.GetPreamble();
            var bytes = codec.GetBytes(mode == 5 ? new string('x', 1020) + "😃!" : "á😃水\n");
            data.Write(preamble, 0, preamble.Length);
            data.Write(bytes, 0, bytes.Length);
            if (mode == 6) data.WriteByte(0xc3);
            data.Position = 0;
        }
        using var reader = new StreamReader(data);
        if (mode == 8) reader.Dispose();
        TextReader baseReader = reader;
        string result = baseReader.ReadToEnd();
        return result.Length + "|" + (mode == 5 ? result.Substring(1020) : result) + "|" + reader.ReadToEnd();
    }

    public static string Append(int mode)
    {
        var buffer = new StringBuilder();
        char[]? chars = mode < 2 ? null : ['A', '\ud83d', '\ude03', 'z'];
        if (mode == 0) return buffer.Append(chars, 0, 0).ToString();
        if (mode == 1) return buffer.Append(chars, 1, 0).ToString();
        if (mode == 2) return buffer.Append(chars, -1, 1).ToString();
        var result = buffer.Append(chars, 1, mode - 3).ToString();
        // The trace is UTF-8. Observe a lone surrogate as its exact UTF-16 code unit.
        return result.Length == 1 ? ((int)result[0]).ToString() : result;
    }
}
