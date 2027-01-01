using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>绝对地址沿用宿主 URL。相对引用只保存原文，直到传入显式基址才进行合并。</summary>
/// <remarks>原文与解析后的地址分别可观察，不能用 location 隐式补齐相对路径，也不能修改宿主 URL 的属性。</remarks>
[Jazor(Op.Allowed, "System.Uri")]
[Chunk("bcl/UriModule.js")]
internal static partial class UriModule
{
    private const string Probe = "ResourceUris.Resolve";
    private static WeakMap<object, UriSource>? _sources;

    private sealed class UriSource : IShapeObject
    {
        public string Original { get; set; } = null!;
        public bool Relative { get; set; }
    }

    [Jazor(Op.Import, "instance void System.Uri::.ctor(string)", DifferentialCase = Probe)]
    public static object Absolute(string? text) => Construct(text, UriKind.Absolute);

    [Jazor(Op.Import, "instance void System.Uri::.ctor(string, System.UriKind)", DifferentialCase = Probe)]
    public static object Construct(string? text, UriKind kind)
    {
        if (text == null) throw new ArgumentNullException("uriString");
        return Parse(text, kind) ?? throw BadUri(kind == UriKind.Relative ? FrameworkResources.net_uri_CannotCreateRelative :
            HasWebScheme(text) ? FrameworkResources.net_uri_BadHostName : FrameworkResources.net_uri_BadFormat);
    }

    [Jazor(Op.Import, "instance void System.Uri::.ctor(System.Uri, string)", DifferentialCase = Probe)]
    public static object Combine(object? basis, string? path)
    {
        if (basis == null) throw new ArgumentNullException("baseUri");
        if (!IsAbsolute(basis)) throw new ArgumentOutOfRangeException("baseUri");
        var url = TryUrl(path ?? "", AbsoluteUri(basis)) ?? throw BadUri(FrameworkResources.net_uri_BadFormat);
        return Record(url, url.Href, false);
    }

    [Jazor(Op.Import, "bool System.Uri::TryCreate(string, System.UriKind, System.Uri&)", DifferentialCase = Probe)]
    public static bool TryCreate(string? text, UriKind kind, out object? result)
    {
        result = text == null ? null : Parse(text, kind);
        return result != null;
    }

    // URL 解析器会把 http:host 自动补成 http://host/。绝对 Web URI 必须包含 authority。
    [Snippet(@"/^(?:https?|wss?|ftp):/i.test(__arg1)")]
    private static extern bool HasWebScheme(string text);

    [Snippet(@"/^[a-z][a-z0-9+.-]*:/i.test(__arg1)")]
    private static extern bool HasScheme(string text);

    [Snippet(@"/^[a-z]:[\\/]/i.test(__arg1)")]
    private static extern bool IsDrivePath(string text);

    private static object? Parse(string original, UriKind kind)
    {
        if ((uint)kind > (uint)UriKind.Relative) throw new ArgumentException(FrameworkResources.ArgumentOutOfRange_Enum, "uriKind");
        var text = JsRuntime.Trim(original);
        bool drive = IsDrivePath(text);
        bool absolute = HasScheme(text);
        // .NET 在 Absolute 模式下将 POSIX 路径视作 file URI，RelativeOrAbsolute 则允许站内相对路径。
        if (drive) text = "file:///" + text;
        else if (!absolute && kind == UriKind.Absolute && JsRuntime.StartsWith(text, "/")) text = "file://" + text;
        else if (!absolute) return kind == UriKind.Absolute ? null : Record(JsRuntime.NewObject(), original, true);
        else if (HasWebScheme(text) && JsRuntime.StringIndexOf(text, "://") != JsRuntime.StringIndexOf(text, ":"))
            return null;
        if (kind == UriKind.Relative) return null;
        var url = TryUrl(text, null);
        return url == null ? null : Record(url, original, false);
    }

    // 限制异常转换的范围。只将宿主构造器对无效地址的拒绝转成解析失败。
    private static URL? TryUrl(string text, string? basis)
    {
        try { return new URL(text, basis); }
        catch { return null; }
    }

    private static object Record(object uri, string original, bool relative)
    {
        MetadataModule.TagResult(uri, "System.Uri|System.ISpanFormattable|System.IFormattable|System.IEquatable<System.Uri>|System.Runtime.Serialization.ISerializable|System.Object");
        JsRuntime.SetIdentity(_sources ??= new WeakMap<object, UriSource>(), uri,
            new UriSource { Original = original, Relative = relative });
        return uri;
    }

    private static UriSource? Source(object value)
    {
        if (value == null) throw new NullReferenceException();
        return _sources == null ? null : JsRuntime.GetIdentity(_sources, value);
    }

    [Jazor(Op.Import, "instance bool System.Uri::get_IsAbsoluteUri()", DifferentialCase = Probe)]
    public static bool IsAbsolute(object value) => Source(value)?.Relative != true;

    [Jazor(Op.Import, "instance string System.Uri::get_OriginalString()", DifferentialCase = Probe)]
    public static string Original(object value) => Source(value)?.Original ?? AbsoluteUri(value);

    [Jazor(Op.Import, "instance string System.Uri::get_AbsoluteUri()", DifferentialCase = Probe)]
    public static string AbsoluteUri(object value)
    {
        if (!IsAbsolute(value)) throw new InvalidOperationException(FrameworkResources.net_uri_NotAbsolute);
        return JsRuntime.GetText(value, "href");
    }

    [Jazor(Op.Import, "instance string System.Uri::get_Scheme()", DifferentialCase = Probe)]
    public static string Scheme(object value)
    {
        if (!IsAbsolute(value)) throw new InvalidOperationException(FrameworkResources.net_uri_NotAbsolute);
        var protocol = JsRuntime.GetText(value, "protocol");
        return JsRuntime.SliceText(protocol, 0, JsRuntime.Length(protocol) - 1);
    }

    private static Exception BadUri(string message)
    {
        var types = new SharpJs.Web.Array<string>();
        types.Push("System.UriFormatException");
        types.Push("System.FormatException");
        types.Push("System.SystemException");
        types.Push("System.Exception");
        types.Push("System.Object");
        return JsRuntime.AsException(ExceptionModule.CreateException(types, message, null, null));
    }

    /// <summary>合法输入直接通过宿主解码。遇到非法 UTF-8 或截断的转义时，逐个保留坏序列并解码相邻的合法字符。</summary>
    [Jazor(Op.Import, "string System.Uri::UnescapeDataString(string)", DifferentialCase = "ResourceUris.Decode")]
    public static string Unescape(string text)
    {
        if (text == null) throw new ArgumentNullException("stringToUnescape");
        if (!JsRuntime.Includes(text, "%")) return text;
        try { return Global.DecodeURIComponent(text); }
        catch { return UnescapePartial(text); }
    }

    // 每个合法标量最多占四个连续的 %XX。失败只跨过第一个百分号，后面的合法起点仍可识别。
    private static string UnescapePartial(string text)
    {
        string result = "";
        int start = 0;
        for (int i = 0; i + 2 < text.Length; i++)
        {
            if (text[i] != '%') continue;
            int lead = Octet(text, i);
            if (lead < 0 || lead is >= 0x80 and < 0xc2 or > 0xf4) continue;
            int count = lead < 0x80 ? 1 : lead < 0xe0 ? 2 : lead < 0xf0 ? 3 : 4;
            int code = count == 1 ? lead : lead & (0x7f >> count);
            for (int k = 1; k < count; k++)
            {
                int next = Octet(text, i + 3 * k);
                if (next is < 0x80 or > 0xbf) { code = -1; break; }
                code = (code << 6) | (next & 63);
            }
            if (code < 0 || code > 0x10ffff || code is >= 0xd800 and <= 0xdfff ||
                (count == 3 && code < 0x800) || (count == 4 && code < 0x10000)) continue;
            result += JsRuntime.SliceText(text, start, i - start) + char.ConvertFromUtf32(code);
            start = i + 3 * count;
            i = start - 1;
        }
        return result + JsRuntime.SliceText(text, start, text.Length - start);
    }

    private static int Octet(string input, int start)
    {
        if (start > input.Length - 3 || input[start] != '%') return -1;
        int first = Hex(input[start + 1]), second = Hex(input[start + 2]);
        return first < 0 || second < 0 ? -1 : first * 16 + second;
    }

    private static int Hex(int code)
    {
        if (code is >= '0' and <= '9') return code - '0';
        code |= 32;
        return code is >= 'a' and <= 'f' ? code - 'a' + 10 : -1;
    }
}
