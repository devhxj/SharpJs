using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>UTF-8 使用宿主编解码器。ASCII 的非 ASCII 码元和高位字节必须逐个替换为问号。</summary>
/// <remarks>Encoding.GetString 保留输入中的 BOM。TextDecoder 默认会吞掉首个 BOM，
/// 且它的 ASCII 标签解释为 Windows-1252，两种行为均不能直接套用。</remarks>
[Jazor(Op.Allowed, "System.Text.Encoding")]
[Chunk("bcl/EncodingModule.js")]
internal static class EncodingModule
{
    private static object? _utf8, _ascii;

    [Jazor(Op.Import, "System.Text.Encoding System.Text.Encoding::get_UTF8()", DifferentialCase = "TextCodecs.UTF8")]
    public static object UTF8() => _utf8 ??= Create(false, true, false);

    [Jazor(Op.Import, "System.Text.Encoding System.Text.Encoding::get_ASCII()", DifferentialCase = "TextCodecs.Ascii")]
    public static object ASCII() => _ascii ??= Create(true, false, false);

    [Jazor(Op.Import, "instance void System.Text.UTF8Encoding::.ctor(bool, bool)", DifferentialCase = "TextCodecs.Custom")]
    public static object CreateUtf8(bool preamble, bool strict) => Create(false, preamble, strict);

    private static object Create(bool ascii, bool preamble, bool strict)
    {
        var encoding = JsRuntime.NewObject();
        JsRuntime.SetBoolean(encoding, "ascii", ascii);
        JsRuntime.SetBoolean(encoding, "preamble", preamble);
        JsRuntime.SetBoolean(encoding, "strict", strict);
        MetadataModule.TagResult(encoding, ascii
            ? "System.Text.ASCIIEncoding|System.Text.Encoding|System.Object"
            : "System.Text.UTF8Encoding|System.Text.Encoding|System.Object");
        return encoding;
    }

    [Jazor(Op.Import, "instance uint8[] System.Text.Encoding::GetPreamble()", DifferentialCase = "TextCodecs.Custom")]
    public static object Preamble(object? encoding)
        => JsRuntime.GetBoolean(RuntimeModule.EnsureNotNull(encoding), "preamble") ? JsRuntime.EncodeUtf8("\uFEFF") : JsRuntime.AllocateBytes(0);

    [Jazor(Op.Import, "instance uint8[] System.Text.Encoding::GetBytes(string)", DifferentialCase = "TextCodecs.UTF8")]
    public static object GetBytes(object? encoding, string text)
    {
        RuntimeModule.EnsureNotNull(encoding);
        if (text == null) throw new ArgumentNullException("s");
        if (JsRuntime.GetBoolean(encoding, "ascii"))
        {
            var result = JsRuntime.AllocateBytes(JsRuntime.Length(text));
            for (int i = 0; i < JsRuntime.Length(text); i++)
            {
                int code = JsRuntime.CharCodeAt(text, i);
                JsRuntime.SetIndexInt32(result, i, code < 128 ? code : 63);
            }
            return result;
        }
        if (JsRuntime.GetBoolean(encoding, "strict")) CheckSurrogates(text);
        return JsRuntime.EncodeUtf8(text);
    }

    // ES2022 不要求 String.isWellFormed。必须在 TextEncoder 把孤立代理项替换成 U+FFFD 前检查。
    private static void CheckSurrogates(string text)
    {
        for (int i = 0; i < JsRuntime.Length(text); i++)
        {
            int code = JsRuntime.CharCodeAt(text, i);
            if (code < 0xd800 || code > 0xdfff) continue;
            if (code >= 0xdc00 || ++i == JsRuntime.Length(text) || JsRuntime.CharCodeAt(text, i) is < 0xdc00 or > 0xdfff)
                throw new System.Text.EncoderFallbackException();
        }
    }

    [Jazor(Op.Import, "instance int32 System.Text.Encoding::GetByteCount(string)", DifferentialCase = "TextCodecs.UTF8")]
    public static int ByteCount(object? encoding, string text) => JsRuntime.Length(GetBytes(encoding, text));

    [Jazor(Op.Import, "instance int32 System.Text.Encoding::GetBytes(string, int32, int32, uint8[], int32)",
        DifferentialCase = "TextWindows.Encode")]
    public static int EncodeRange(object? encoding, string text, int start, int count, object bytes, int offset)
    {
        RuntimeModule.EnsureNotNull(encoding);
        if (text == null) throw new ArgumentNullException("s");
        if (bytes == null) throw new ArgumentNullException("bytes");
        if (start < 0 || start > JsRuntime.StringLength(text)) throw new ArgumentOutOfRangeException("charIndex");
        if (count < 0 || count > JsRuntime.StringLength(text) - start) throw new ArgumentOutOfRangeException("charCount");
        if (offset < 0 || offset > JsRuntime.Length(bytes)) throw new ArgumentOutOfRangeException("byteIndex");
        return EncodeSpan(encoding, SpanModule.StringAsSpanSlice(text, start, count),
            SpanModule.MakeSpan(bytes, offset, JsRuntime.Length(bytes) - offset, false));
    }

    [Jazor(Op.Import, "instance int32 System.Text.Encoding::GetMaxByteCount(int32)", DifferentialCase = "TextCodecs.Windows")]
    public static int MaxByteCount(object? encoding, int length)
    {
        int maximum = JsRuntime.GetBoolean(RuntimeModule.EnsureNotNull(encoding), "ascii") ? 1 : 3;
        // 编码器可保留一个尚未配对的高代理项。溢出按参数范围异常报告。
        if (length < 0 || length >= int.MaxValue / maximum) throw new ArgumentOutOfRangeException("charCount");
        return (length + 1) * maximum;
    }

    [Jazor(Op.Import, "instance int32 System.Text.Encoding::GetBytes(System.ReadOnlySpan<char>, System.Span<uint8>)",
        DifferentialCase = "TextCodecs.Windows")]
    public static int EncodeSpan(object? encoding, object? source, object? target)
    {
        var bytes = GetBytes(encoding, SpanModule.SpanToString(source));
        int count = JsRuntime.Length(bytes);
        if (SpanModule.GetSpanLength(target) < count) throw new ArgumentException("Insufficient buffer.", "bytes");
        SpanModule.CopySpanTo(SpanModule.SpanFromArray(bytes), target);
        return count;
    }

    [Jazor(Op.Import, "instance string System.Text.Encoding::GetString(System.ReadOnlySpan<uint8>)",
        DifferentialCase = "TextCodecs.Windows")]
    public static string DecodeSpan(object? encoding, object? source)
    {
        var span = RuntimeModule.Deref(source);
        int count = SpanModule.GetSpanLength(span);
        if (count == 0) return GetString(encoding, JsRuntime.AllocateBytes(0));
        var array = JsRuntime.Get(span, "$arr");
        int start = JsRuntime.GetInt32(span, "$start");
        if (JsRuntime.IsBufferView(array) && JsRuntime.IsNullish(ArrayModule.NumberElements(array)))
            return GetString(encoding, JsRuntime.View(JsRuntime.Uint8View(), array, start, count));
        var bytes = JsRuntime.AllocateBytes(count);
        SpanModule.CopySpanTo(span, SpanModule.SpanFromArray(bytes));
        return GetString(encoding, bytes);
    }

    [Jazor(Op.Import, "instance string System.Text.Encoding::GetString(uint8*, int32)", DifferentialCase = "TextCodecs.Pointer")]
    public static string DecodePointer(object? encoding, object? source, int length)
    {
        if (JsRuntime.IntegerValue(source) == 0) throw new ArgumentNullException("bytes");
        if (length < 0) throw new ArgumentOutOfRangeException("byteCount");
        return DecodeSpan(encoding, MemoryModule.SpanFromPointer(source, length, 1, "Uint8", JsRuntime.Uint8View()));
    }

    [Jazor(Op.Import, "instance int32 System.Text.Encoding::GetChars(uint8*, int32, char*, int32)", DifferentialCase = "TextCodecs.Pointer")]
    public static int DecodeInto(object? encoding, object? source, int length, object? destination, int capacity)
    {
        if (JsRuntime.IntegerValue(source) == 0) throw new ArgumentNullException("bytes");
        if (JsRuntime.IntegerValue(destination) == 0) throw new ArgumentNullException("chars");
        if (length < 0) throw new ArgumentOutOfRangeException("byteCount");
        if (capacity < 0) throw new ArgumentOutOfRangeException("charCount");
        var text = DecodePointer(encoding, source, length);
        if (JsRuntime.Length(text) > capacity) throw new ArgumentException("Insufficient buffer.", "chars");
        if (!JsRuntime.Truthy(text)) return 0;
        int address = JsRuntime.IntegerValue(destination);
        var region = MemoryModule.BufferAt(address, checked(JsRuntime.Length(text) * 2));
        for (int i = 0; i < JsRuntime.Length(text); i++)
            ArrayModule.WriteWindow(region.Window, address - region.Start + i * 2, 2, "Uint16",
                JsRuntime.RawNumber(JsRuntime.CharCodeAt(text, i)));
        return JsRuntime.Length(text);
    }

    [Jazor(Op.Import, "instance string System.Text.Encoding::GetString(uint8[])", DifferentialCase = "TextCodecs.UTF8")]
    public static string GetString(object? encoding, object? bytes)
    {
        RuntimeModule.EnsureNotNull(encoding);
        if (JsRuntime.IsNullish(bytes)) throw new ArgumentNullException("bytes");
        if (JsRuntime.GetBoolean(encoding, "ascii"))
        {
            var result = "";
            for (int i = 0; i < JsRuntime.Length(bytes); i++)
            {
                int code = JsRuntime.IntegerValue(JsRuntime.GetIndex(bytes, i));
                result = JsRuntime.Concat2(result, JsRuntime.FromCharCode(code < 128 ? code : 63));
            }
            return result;
        }
        bool strict = JsRuntime.GetBoolean(encoding, "strict");
        try { return Decode(bytes, strict); }
        catch when (strict) { throw new System.Text.DecoderFallbackException(); }
    }

    [Snippet("new TextDecoder('utf-8', { ignoreBOM: true, fatal: !!__arg2 }).decode(__arg1)")]
    private static extern string Decode(object? bytes, bool strict);

    [Jazor(Op.Import, "instance string System.Text.Encoding::GetString(uint8[], int32, int32)", DifferentialCase = "TextCodecs.Slice")]
    public static string GetRange(object? encoding, object? bytes, int index, int count)
    {
        RuntimeModule.EnsureNotNull(encoding);
        if (JsRuntime.IsNullish(bytes)) throw new ArgumentNullException("bytes");
        if (index < 0) throw new ArgumentOutOfRangeException("index");
        if (count < 0 || index > JsRuntime.Length(bytes) - count) throw new ArgumentOutOfRangeException("count");
        return GetString(encoding, JsRuntime.View(JsRuntime.Uint8View(), bytes, index, count));
    }
}
