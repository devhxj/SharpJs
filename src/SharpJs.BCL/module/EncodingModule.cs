using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>UTF-8 使用宿主编解码器。ASCII 的非 ASCII 码元和高位字节必须逐个替换为问号。</summary>
/// <remarks>Encoding.GetString 保留输入中的 BOM。TextDecoder 默认会吞掉首个 BOM，
/// 且它的 ASCII 标签解释为 Windows-1252，两种行为均不能直接套用。</remarks>
[Jazor(Op.Allowed, "System.Text.Encoding")]
[Chunk("bcl/EncodingModule.js")]
[Jazor(Op.Allowed, "System.Text.Decoder")]
internal static partial class EncodingModule
{
    // 代码页同时决定前导字节、缓冲区上界和分块解码方式。
    internal enum Page { Ascii = 20127, Utf8 = 65001, Utf16LE = 1200, Utf16BE = 1201, Utf32LE = 12000, Utf32BE = 12001 }
    internal sealed class Codec : IShapeObject
    {
        public Page CodePage { get; set; }
        public bool Preamble { get; set; }
        public bool Strict { get; set; }
    }

    private static Codec? _utf8, _ascii, _unicode, _bigEndian, _utf32, _utf32BigEndian, _default;

    // 名称和别名由框架 EncodingTable 解析。JS 的 TextDecoder 把 ascii 解析成 windows-1252，
    // 因此按 .NET 代码页选择现有的编解码器。代码页 0 对应不带 BOM 的默认 UTF-8。
    [Jazor(Op.Import, "System.Text.Encoding System.Text.Encoding::GetEncoding(int32)", DifferentialCase = "TextCodecs.Page")]
    public static Codec GetEncoding(int codePage) => codePage switch
    {
        0 => _default ??= Create(Page.Utf8, false, false),
        (int)Page.Utf8 => UTF8(),
        (int)Page.Ascii => ASCII(),
        (int)Page.Utf16LE => Unicode(),
        (int)Page.Utf16BE => BigEndianUnicode(),
        (int)Page.Utf32LE => UTF32(),
        (int)Page.Utf32BE => _utf32BigEndian ??= Create(Page.Utf32BE, true, false),
        < 0 or > 65535 => throw new ArgumentOutOfRangeException(nameof(codePage)),
        _ => throw new NotSupportedException("This code page is unavailable.")
    };

    [Jazor(Op.Import, "System.Text.Encoding System.Text.Encoding::get_UTF8()", DifferentialCase = "TextCodecs.UTF8")]
    public static Codec UTF8() => _utf8 ??= Create(Page.Utf8, true, false);

    [Jazor(Op.Import, "System.Text.Encoding System.Text.Encoding::get_ASCII()", DifferentialCase = "TextCodecs.Ascii")]
    public static Codec ASCII() => _ascii ??= Create(Page.Ascii, false, false);

    [Jazor(Op.Import, "System.Text.Encoding System.Text.Encoding::get_Unicode()", DifferentialCase = "StreamText.Wide")]
    public static Codec Unicode() => _unicode ??= Create(Page.Utf16LE, true, false);

    [Jazor(Op.Import, "System.Text.Encoding System.Text.Encoding::get_BigEndianUnicode()", DifferentialCase = "StreamText.Wide")]
    public static Codec BigEndianUnicode() => _bigEndian ??= Create(Page.Utf16BE, true, false);

    [Jazor(Op.Import, "System.Text.Encoding System.Text.Encoding::get_UTF32()", DifferentialCase = "StreamText.Wide")]
    public static Codec UTF32() => _utf32 ??= Create(Page.Utf32LE, true, false);

    [Jazor(Op.Import, "instance void System.Text.UTF8Encoding::.ctor(bool, bool)", DifferentialCase = "TextCodecs.Custom")]
    public static Codec CreateUtf8(bool preamble, bool strict) => Create(Page.Utf8, preamble, strict);

    [Jazor(Op.Import, "instance void System.Text.UnicodeEncoding::.ctor(bool, bool, bool)", DifferentialCase = "StreamText.Wide")]
    public static Codec CreateUnicode(bool bigEndian, bool preamble, bool strict) =>
        Create(bigEndian ? Page.Utf16BE : Page.Utf16LE, preamble, strict);

    [Jazor(Op.Import, "instance void System.Text.UTF32Encoding::.ctor(bool, bool)", DifferentialCase = "StreamText.Wide")]
    public static Codec CreateUtf32(bool bigEndian, bool preamble) => CreateUtf32Strict(bigEndian, preamble, false);

    [Jazor(Op.Import, "instance void System.Text.UTF32Encoding::.ctor(bool, bool, bool)", DifferentialCase = "StreamText.Wide")]
    public static Codec CreateUtf32Strict(bool bigEndian, bool preamble, bool strict) =>
        Create(bigEndian ? Page.Utf32BE : Page.Utf32LE, preamble, strict);

    private static Codec Create(Page page, bool preamble, bool strict)
    {
        var encoding = new Codec { CodePage = page, Preamble = preamble, Strict = strict };
        var type = page switch
        {
            Page.Ascii => "System.Text.ASCIIEncoding",
            Page.Utf8 => "System.Text.UTF8Encoding",
            Page.Utf16LE or Page.Utf16BE => "System.Text.UnicodeEncoding",
            _ => "System.Text.UTF32Encoding"
        };
        MetadataModule.TagResult(encoding, type + "|System.Text.Encoding|System.Object");
        return encoding;
    }

    [Jazor(Op.Import, "instance int32 System.Text.Encoding::get_CodePage()", DifferentialCase = "StreamText.Wide")]
    public static int CodePage(Codec encoding) => (int)encoding.CodePage;

    [Jazor(Op.Import, "instance uint8[] System.Text.Encoding::GetPreamble()", DifferentialCase = "TextCodecs.Custom")]
    public static byte[] Preamble(Codec encoding) => !encoding.Preamble ? System.Array.Empty<byte>() : encoding.CodePage switch
    {
        Page.Utf8 => [0xef, 0xbb, 0xbf],
        Page.Utf16LE => [0xff, 0xfe],
        Page.Utf16BE => [0xfe, 0xff],
        Page.Utf32LE => [0xff, 0xfe, 0, 0],
        Page.Utf32BE => [0, 0, 0xfe, 0xff],
        _ => System.Array.Empty<byte>()
    };

    [Jazor(Op.Import, "instance System.ReadOnlySpan<uint8> System.Text.Encoding::get_Preamble()", DifferentialCase = "StreamText.Wide")]
    public static object? PreambleSpan(Codec encoding) => SpanModule.SpanFromArray(Preamble(encoding));

    [Jazor(Op.Import, "instance uint8[] System.Text.Encoding::GetBytes(string)", DifferentialCase = "TextCodecs.UTF8")]
    public static object GetBytes(Codec encoding, string text)
    {
        RuntimeModule.EnsureNotNull(encoding);
        if (text == null) throw new ArgumentNullException("s");
        if (encoding.CodePage == Page.Ascii)
        {
            var result = JsRuntime.AllocateBytes(JsRuntime.Length(text));
            for (int i = 0; i < JsRuntime.Length(text); i++)
            {
                int code = JsRuntime.CharCodeAt(text, i);
                JsRuntime.SetIndexInt32(result, i, code < 128 ? code : 63);
            }
            return result;
        }
        if (encoding.Strict) CheckSurrogates(text);
        return encoding.CodePage == Page.Utf8 ? JsRuntime.EncodeUtf8(text) : EncodeWide(encoding.CodePage, text);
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
    public static int ByteCount(Codec encoding, string text) => JsRuntime.Length(GetBytes(encoding, text));

    [Jazor(Op.Import, "instance int32 System.Text.Encoding::GetBytes(string, int32, int32, uint8[], int32)",
        DifferentialCase = "TextWindows.Encode")]
    public static int EncodeRange(Codec encoding, string text, int start, int count, object bytes, int offset)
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
    public static int MaxByteCount(Codec encoding, int length)
    {
        int maximum = encoding.CodePage switch
        {
            Page.Ascii => 1, Page.Utf8 => 3, Page.Utf16LE or Page.Utf16BE => 2, _ => 4
        };
        // 编码器可保留一个尚未配对的高代理项。溢出按参数范围异常报告。
        if (length < 0 || length >= int.MaxValue / maximum) throw new ArgumentOutOfRangeException("charCount");
        return (length + 1) * maximum;
    }

    [Jazor(Op.Import, "instance int32 System.Text.Encoding::GetBytes(System.ReadOnlySpan<char>, System.Span<uint8>)",
        DifferentialCase = "TextCodecs.Windows")]
    public static int EncodeSpan(Codec encoding, object? source, object? target)
    {
        var bytes = GetBytes(encoding, SpanModule.SpanToString(source));
        int count = JsRuntime.Length(bytes);
        if (SpanModule.GetSpanLength(target) < count) throw new ArgumentException("Insufficient buffer.", "bytes");
        SpanModule.CopySpanTo(SpanModule.SpanFromArray(bytes), target);
        return count;
    }

    [Jazor(Op.Import, "instance string System.Text.Encoding::GetString(System.ReadOnlySpan<uint8>)",
        DifferentialCase = "TextCodecs.Windows")]
    public static string DecodeSpan(Codec encoding, object? source)
    {
        var span = RuntimeModule.Deref(source);
        int count = SpanModule.GetSpanLength(span);
        if (count == 0) return GetString(encoding, JsRuntime.AllocateBytes(0));
        var array = JsRuntime.Get(span, "$arr");
        int start = JsRuntime.GetInt32(span, "$start");
        if (JsRuntime.IsBufferView(array) && !ArrayModule.RequiresTransfer(array))
            return GetString(encoding, JsRuntime.View(JsRuntime.Uint8View(), array, start, count));
        var bytes = JsRuntime.AllocateBytes(count);
        SpanModule.CopySpanTo(span, SpanModule.SpanFromArray(bytes));
        return GetString(encoding, bytes);
    }

    [Jazor(Op.Import, "instance string System.Text.Encoding::GetString(uint8*, int32)", DifferentialCase = "TextCodecs.Pointer")]
    public static string DecodePointer(Codec encoding, object? source, int length)
    {
        if (JsRuntime.IntegerValue(source) == 0) throw new ArgumentNullException("bytes");
        if (length < 0) throw new ArgumentOutOfRangeException("byteCount");
        return DecodeSpan(encoding, MemoryModule.SpanFromPointer(source, length, 1, "Uint8", JsRuntime.Uint8View()));
    }

    [Jazor(Op.Import, "instance int32 System.Text.Encoding::GetChars(uint8*, int32, char*, int32)", DifferentialCase = "TextCodecs.Pointer")]
    public static int DecodeInto(Codec encoding, object? source, int length, object? destination, int capacity)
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
    public static string GetString(Codec encoding, object? bytes)
    {
        RuntimeModule.EnsureNotNull(encoding);
        if (JsRuntime.IsNullish(bytes)) throw new ArgumentNullException("bytes");
        if (encoding.CodePage == Page.Ascii)
        {
            var result = "";
            for (int i = 0; i < JsRuntime.Length(bytes); i++)
            {
                int code = JsRuntime.IntegerValue(JsRuntime.GetIndex(bytes, i));
                result = JsRuntime.Concat2(result, JsRuntime.FromCharCode(code < 128 ? code : 63));
            }
            return result;
        }
        return DecodeChunk(CreateDecoder(encoding), bytes!, true);
    }

    [Jazor(Op.Import, "instance string System.Text.Encoding::GetString(uint8[], int32, int32)", DifferentialCase = "TextCodecs.Slice")]
    public static string GetRange(Codec encoding, object? bytes, int index, int count)
    {
        RuntimeModule.EnsureNotNull(encoding);
        if (JsRuntime.IsNullish(bytes)) throw new ArgumentNullException("bytes");
        if (index < 0) throw new ArgumentOutOfRangeException("index");
        if (count < 0 || index > JsRuntime.Length(bytes) - count) throw new ArgumentOutOfRangeException("count");
        return GetString(encoding, JsRuntime.View(JsRuntime.Uint8View(), bytes, index, count));
    }
}
