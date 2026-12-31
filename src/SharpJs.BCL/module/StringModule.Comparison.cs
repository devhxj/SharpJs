using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class StringModule
{
    internal static string OrdinalUpper(string text) => ChangeCase(text, upper: true, ordinal: true);

    [Snippet(@"/^[\x00-\x7f]*$/.test(__arg1)")]
    private static extern bool IsAscii(string text);

    /// <summary>Invariant 与 OrdinalIgnoreCase 共享简单大小写映射，后者还排除非 ASCII 到 ASCII 的折叠。</summary>
    /// <remarks>JS 对整个字符串使用完整映射，可能展开 ß、连字和带点 I，还会按上下文选取词尾 sigma。
    /// 非 ASCII 按 Unicode 标量读取，保留代理对和未配对码元。纯 ASCII 直接由宿主处理。</remarks>
    private static string ChangeCase(string text, bool upper, bool ordinal)
    {
        if (IsAscii(text)) return upper ? JsRuntime.ToUpperCase(text) : JsRuntime.ToLowerCase(text);
        var result = "";
        for (int i = 0; i < JsRuntime.StringLength(text);)
        {
            string scalar = JsRuntime.ScalarAt(text, i);
            int code = JsRuntime.StringCharCodeAt(scalar, 0);
            string mapped = upper ? JsRuntime.ToUpperCase(scalar) : JsRuntime.ToLowerCase(scalar);
            if (JsRuntime.StringLength(mapped) != JsRuntime.StringLength(scalar))
                mapped = upper ? SimpleUpper(scalar, code) : scalar;
            // InvariantCulture 保留无点 ı。长 s (ſ) 在 Invariant 下映射到 S，序号比较则保留。
            else if (upper && (code == 0x0131 || ordinal && code >= 128 && JsRuntime.StringCharCodeAt(mapped, 0) < 128))
                mapped = scalar;
            result = JsRuntime.Concat2(result, mapped);
            i += JsRuntime.StringLength(scalar);
        }
        return result;
    }

    // Unicode 希腊扩展区的下标 iota 有单码元大写形式。JS 的完整映射会将 iota 拆开。
    // 连续三组各有八对大小写，另外三个无重音字母与对应大写相隔九个码位。
    private static string SimpleUpper(string scalar, int code)
    {
        if (code >= 0x1f80 && code <= 0x1faf) return JsRuntime.FromCharCode(code | 8);
        if (code == 0x1fb3 || code == 0x1fc3 || code == 0x1ff3) return JsRuntime.FromCharCode(code + 9);
        return scalar;
    }

    [Jazor(Op.Import, "instance bool System.String::Contains(string, System.StringComparison)",
        DifferentialCase = "language:audit/text/StringOrdinal.cs")]
    public static bool ContainsComparison(string text, string value, int comparison)
    {
        if (JsRuntime.IsNullish(text)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(value)) throw new ArgumentNullException("value");
        if (comparison == (int)StringComparison.Ordinal) return JsRuntime.Includes(text, value);
        if (comparison == (int)StringComparison.OrdinalIgnoreCase) return JsRuntime.Includes(OrdinalUpper(text), OrdinalUpper(value));
        if (comparison < 0 || comparison > (int)StringComparison.OrdinalIgnoreCase)
            throw new ArgumentException("Invalid comparison type.");
        throw new NotSupportedException("Culture-sensitive string search.");
    }
}
