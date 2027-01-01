using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>托管字节数组与标准 Base64 文本之间的无损转换。每个码元只携带一个字节。</summary>
[Chunk("bcl/ConvertModule.js")]
internal static class ConvertModule
{
    private const string Probe = "Base64Text.RoundTrip";
    private const string Digits = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/";

    [Snippet(@"(__arg1).replace(/[ \r\n\t]/g, '')")]
    private static extern string Compact(string value);

    // atob 会接受省略填充的文本和换页符，Convert 只忽略空格、TAB、CR 与 LF。
    [Snippet(@"!/[^A-Za-z0-9+/=]/.test(__arg1)")]
    private static extern bool ValidAlphabet(string value);

    [Snippet("atob(__arg1)")]
    private static extern string Decode(string value);

    [Jazor(Op.Import, "uint8[] System.Convert::FromBase64String(string)", DifferentialCase = Probe)]
    public static byte[] FromBase64String(string? value)
    {
        if (value == null) throw new ArgumentNullException("s");
        var text = Compact(value);
        var size = text.Length;
        if (size == 0) return System.Array.Empty<byte>();
        if ((size & 3) != 0 || !ValidAlphabet(text)) throw new FormatException(FrameworkResources.Format_BadBase64Char);
        var padding = JsRuntime.EndsWith(text, "==") ? 2 : JsRuntime.EndsWith(text, "=") ? 1 : 0;
        if (JsRuntime.StringIndexOf(text, "=") != (padding == 0 ? -1 : size - padding))
            throw new FormatException(FrameworkResources.Format_BadBase64Char);
        // .NET 11 要求最后一个六位组未使用的低 2 或 4 位为零。atob 会直接丢弃非零位。
        if (padding != 0 && (JsRuntime.StringIndexOf(Digits, JsRuntime.SliceText(text, size - padding - 1, 1)) &
            (padding == 1 ? 3 : 15)) != 0) throw new FormatException(FrameworkResources.Format_BadBase64Char);
        var binary = Decode(text);
        var bytes = new byte[binary.Length];
        for (int i = 0; i < bytes.Length; ++i)
            bytes[i] = (byte)JsRuntime.StringCharCodeAt(binary, i);
        return bytes;
    }

    [Jazor(Op.Import, "string System.Convert::ToBase64String(uint8[])", DifferentialCase = Probe)]
    public static string ToBase64String(object? bytes)
    {
        if (bytes == null) throw new ArgumentNullException("inArray");
        var text = "";
        int count = JsRuntime.Length(bytes);
        for (int i = 0; i < count; i += 3)
        {
            int bits = JsRuntime.IntegerValue(JsRuntime.GetIndex(bytes, i)) << 16;
            if (i + 1 < count) bits |= JsRuntime.IntegerValue(JsRuntime.GetIndex(bytes, i + 1)) << 8;
            if (i + 2 < count) bits |= JsRuntime.IntegerValue(JsRuntime.GetIndex(bytes, i + 2));
            text += JsRuntime.SliceText(Digits, bits >> 18, 1);
            text += JsRuntime.SliceText(Digits, (bits >> 12) & 63, 1);
            text += i + 1 < count ? JsRuntime.SliceText(Digits, (bits >> 6) & 63, 1) : "=";
            text += i + 2 < count ? JsRuntime.SliceText(Digits, bits & 63, 1) : "=";
        }
        return text;
    }
}
