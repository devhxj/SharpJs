using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class EncodingModule
{
    [Jazor(Op.Import, "instance int32 System.Text.Encoding::GetMaxCharCount(int32)", DifferentialCase = "StreamText.Wide")]
    public static int MaxCharCount(Codec encoding, int length)
    {
        if (encoding == null) throw new NullReferenceException();
        if (length < 0) throw new ArgumentOutOfRangeException("byteCount");
        return encoding.CodePage switch
        {
            Page.Ascii => length,
            Page.Utf8 => length == int.MaxValue ? throw new ArgumentOutOfRangeException("byteCount") : length + 1,
            Page.Utf16LE or Page.Utf16BE => (length >> 1) + (length & 1) + 1,
            _ => (length >> 1) + 2
        };
    }

    /// <summary>每个 Decoder 独占未消费的字节和高代理项。Encoding 单例不保存读取进度。</summary>
    internal sealed class DecoderState : IShapeObject
    {
        public Codec Encoding { get; set; } = null!;
        public object? Native { get; set; }
        public int PendingBytes { get; set; }
        public int Bits { get; set; }
        public int HighSurrogate { get; set; }
    }

    [Snippet("new TextDecoder('utf-8', { ignoreBOM: true, fatal: !!__arg1 })")]
    private static extern object Utf8Decoder(bool strict);

    [Snippet("(__arg1).decode(__arg2, { stream: !__arg3 })")]
    private static extern string DecodeUtf8(object decoder, object bytes, bool flush);

    [Jazor(Op.Import, "instance System.Text.Decoder System.Text.Encoding::GetDecoder()", DifferentialCase = "StreamText.Chunks")]
    public static DecoderState CreateDecoder(Codec encoding)
    {
        var state = new DecoderState
        {
            Encoding = encoding,
            Native = encoding.CodePage == Page.Utf8 ? Utf8Decoder(encoding.Strict) : null,
            PendingBytes = 0, Bits = 0, HighSurrogate = 0
        };
        MetadataModule.TagResult(state, "System.Text.Decoder|System.Object");
        return state;
    }

    [Jazor(Op.Import, "instance void System.Text.Decoder::Reset()", DifferentialCase = "StreamText.Chunks")]
    public static void Reset(DecoderState decoder)
    {
        if (decoder.Native != null) decoder.Native = Utf8Decoder(decoder.Encoding.Strict);
        decoder.PendingBytes = 0;
        decoder.Bits = 0;
        decoder.HighSurrogate = 0;
    }

    [Jazor(Op.Import, "instance int32 System.Text.Decoder::GetChars(uint8[], int32, int32, char[], int32, bool)",
        DifferentialCase = "StreamText.Chunks")]
    public static int DecodeCharacters(DecoderState decoder, object? bytes, int start, int count, object? chars, int output, bool flush)
    {
        if (decoder == null) throw new NullReferenceException();
        if (bytes == null) throw new ArgumentNullException("bytes");
        if (chars == null) throw new ArgumentNullException("chars");
        if (start < 0) throw new ArgumentOutOfRangeException("byteIndex");
        if (count < 0 || count > JsRuntime.Length(bytes) - start) throw new ArgumentOutOfRangeException("byteCount");
        if (output < 0 || output > JsRuntime.Length(chars)) throw new ArgumentOutOfRangeException("charIndex");
        var text = DecodeChunk(decoder, JsRuntime.View(JsRuntime.Uint8View(), bytes, start, count), flush);
        if (text.Length > JsRuntime.Length(chars) - output) throw new ArgumentException("Insufficient buffer.", "chars");
        for (int i = 0; i < text.Length; i++)
            JsRuntime.SetIndexInt32(chars, output + i, JsRuntime.StringCharCodeAt(text, i));
        return text.Length;
    }

    private static string DecodeChunk(DecoderState decoder, object bytes, bool flush)
    {
        if (decoder.Native != null)
        {
            try { return DecodeUtf8(decoder.Native, bytes, flush); }
            catch when (decoder.Encoding.Strict) { throw new System.Text.DecoderFallbackException(); }
        }
        if (decoder.Encoding.CodePage == Page.Ascii) return GetString(decoder.Encoding, bytes);
        return DecodeWide(decoder, bytes, flush);
    }

    [Snippet("String.fromCodePoint(__arg1)")]
    private static extern string Scalar(int code);

    // UTF-16 需分别保留未配对高代理项和单个未完成字节。UTF-32 可跨块保存最多三个字节。
    // TextDecoder 没有 UTF-32 标签，并且对流尾的半个码元和代理项有不同的替换规则。
    private static string DecodeWide(DecoderState decoder, object bytes, bool flush)
    {
        var page = decoder.Encoding.CodePage;
        bool big = page == Page.Utf16BE || page == Page.Utf32BE;
        int width = page == Page.Utf16BE || page == Page.Utf16LE ? 2 : 4;
        string result = "";
        int count = decoder.PendingBytes;
        int code = decoder.Bits;
        int high = decoder.HighSurrogate;
        for (int i = 0; i < JsRuntime.Length(bytes); i++)
        {
            int value = JsRuntime.IntegerValue(JsRuntime.GetIndex(bytes, i));
            code |= value << ((big ? width - 1 - count : count) * 8);
            if (++count != width) continue;
            if (width == 4)
            {
                result += (uint)code > 0x10ffff || code is >= 0xd800 and <= 0xdfff
                    ? InvalidUnit(decoder) : Scalar(code);
            }
            else if (high != 0 && code is >= 0xdc00 and <= 0xdfff)
            {
                result += JsRuntime.FromCharCode(high) + JsRuntime.FromCharCode(code);
                high = 0;
            }
            else
            {
                if (high != 0) result += InvalidUnit(decoder);
                high = code is >= 0xd800 and < 0xdc00 ? code : 0;
                if (high == 0) result += code is >= 0xdc00 and <= 0xdfff ? InvalidUnit(decoder) : JsRuntime.FromCharCode(code);
            }
            code = count = 0;
        }
        if (flush)
        {
            if (high != 0) result += InvalidUnit(decoder);
            if (count != 0) result += InvalidUnit(decoder);
            code = count = high = 0;
        }
        decoder.PendingBytes = count;
        decoder.Bits = code;
        decoder.HighSurrogate = high;
        return result;
    }

    private static string InvalidUnit(DecoderState decoder) => decoder.Encoding.Strict
        ? throw new System.Text.DecoderFallbackException() : "\ufffd";

    [Snippet("(__arg1).codePointAt(__arg2)")]
    private static extern int ReadScalar(string text, int index);

    private static byte[] EncodeWide(Page page, string text)
    {
        bool big = page == Page.Utf16BE || page == Page.Utf32BE;
        int width = page == Page.Utf16BE || page == Page.Utf16LE ? 2 : 4;
        int size = text.Length;
        if (width == 4)
        {
            for (int i = 0; i < text.Length; i++)
                if (ReadScalar(text, i) > 0xffff) { --size; ++i; }
        }
        var bytes = new byte[checked(size * width)];
        int offset = 0;
        for (int i = 0; i < text.Length; i++)
        {
            int code = ReadScalar(text, i);
            if (code is >= 0xd800 and <= 0xdfff) code = 0xfffd;
            if (code > 0xffff)
            {
                if (width == 2)
                {
                    WriteCode(bytes, offset, width, big, JsRuntime.StringCharCodeAt(text, i));
                    offset += width;
                    code = JsRuntime.StringCharCodeAt(text, i + 1);
                }
                ++i;
            }
            WriteCode(bytes, offset, width, big, code);
            offset += width;
        }
        return bytes;
    }

    private static void WriteCode(byte[] bytes, int offset, int width, bool big, int code)
    {
        for (int i = 0; i < width; ++i)
            bytes[offset + i] = (byte)(code >> ((big ? width - 1 - i : i) * 8));
    }
}
