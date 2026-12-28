using SharpJs.Bindings;
using SharpJs.Runtime;
using SharpJs.Web;

namespace SharpJs.Bindings.Core;

/// <summary>System.Guid 绑定：使用规范化的小写 36 字符 UUID 文本表示。</summary>
[Jazor(Op.Allowed, "System.Guid")]
[SharpJs.Web.ESModule("clr/GuidModule.js")]
internal static class GuidModule
{
    private const string ZeroGuid = "00000000-0000-0000-0000-000000000000";
    private const string Probe = "language:bcl/GuidProbe.cs";
    private const string FormatProbe = "language:bcl/GuidFormats.cs";

    [Jazor(Op.Import, "ldsfld System.Guid System.Guid::Empty",
        DefaultValueFor = "System.Guid",
        DifferentialCase = Probe)]
    [Jazor(Op.Import, "ldsflda System.Guid System.Guid::Empty",
        DifferentialCase = Probe)]
    public static string Empty() => ZeroGuid;

    [Jazor(Op.Import, "System.Guid System.Guid::NewGuid()",
        DifferentialCase = Probe)]
    public static string NewGuid() => JsRuntime.RandomUuid();

    // 构造器和 Parse 的空参数名不同。X 格式数值溢出时，只有构造器保留 OverflowException。
    [Jazor(Op.Import, "instance void System.Guid::.ctor(string)", DifferentialCase = Probe)]
    public static string FromString(string input) => Required(input, null, true);

    [Jazor(Op.Import, "System.Guid System.Guid::Parse(string)", DifferentialCase = Probe)]
    public static string Parse(string input) => Required(input, null, false);

    [Jazor(Op.Import, "System.Guid System.Guid::ParseExact(string, string)", DifferentialCase = FormatProbe)]
    public static string ParseExact(string input, string format)
    {
        if (input == null) throw new ArgumentNullException("input");
        if (format == null) throw new ArgumentNullException("format");
        return Required(input, format, false);
    }

    [Jazor(Op.Import, "bool System.Guid::TryParse(string, System.Guid&)", DifferentialCase = FormatProbe)]
    public static bool TryParse(string? input, object result) =>
        Store(Normalize(input, null, false), result);

    [Jazor(Op.Import, "bool System.Guid::TryParseExact(string, string, System.Guid&)", DifferentialCase = FormatProbe)]
    public static bool TryParseExact(string? input, string? format, object result) =>
        Store(format == null ? null : Normalize(input, format, false), result);

    private static string Required(string input, string? format, bool constructor)
    {
        if (input == null) throw new ArgumentNullException(constructor ? "g" : "input");
        var value = Normalize(input, format, constructor);
        if (value == null) RuntimeModule.ThrowFormat("Unrecognized Guid format.");
        return value!;
    }

    private static bool Store(string? value, object result)
    {
        // 尝试解析失败仍然覆盖调用方原有的 out 值。
        JsRuntime.SetRef(result, value ?? ZeroGuid);
        return value != null;
    }

    /// <summary>在模块边界归一为 D 格式。精确解析只接受指定外形，普通解析从分隔符选择外形。</summary>
    private static string? Normalize(string? input, string? format, bool constructor)
    {
        if (input == null) return null;
        var text = JsRuntime.ToLowerCase(RuntimeModule.BclTrim(input));
        var size = JsRuntime.StringLength(text);
        if (format == null)
            format = JsRuntime.StartsWith(text, "{") ? (JsRuntime.Includes(text, ",") ? "x" : "b")
                : JsRuntime.StartsWith(text, "(") ? "p" : size == 32 ? "n" : "d";
        else format = JsRuntime.ToLowerCase(format);
        if (JsRuntime.Equal(format, "x")) return HexFields(text, constructor);
        if (JsRuntime.Equal(format, "n"))
            return size == 32 && HexDigits(text) ? Dashed(text) : null;
        if (JsRuntime.Equal(format, "b") || JsRuntime.Equal(format, "p"))
        {
            bool braces = JsRuntime.Equal(format, "b");
            if (size != 38 || !JsRuntime.StartsWith(text, braces ? "{" : "(") ||
                !JsRuntime.EndsWith(text, braces ? "}" : ")")) return null;
            text = JsRuntime.SliceText(text, 1, 36);
        }
        else if (!JsRuntime.Equal(format, "d") || size != 36) return null;
        // CLR 也接受各数值段开头的 + 和 0x，前缀占用该段原有的位数。
        if (JsRuntime.Includes(text, "+") || JsRuntime.Includes(text, "x")) text = NormalizePrefixes(text);
        return IsDashed(text) ? text : null;
    }

    [ESInline("(/^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/).test(__arg1)")]
    private static extern bool IsDashed(string text);

    [ESInline("(/^[0-9a-f]+$/).test(__arg1)")]
    private static extern bool HexDigits(string text);

    [ESInline("(__arg1).replace(/^(.{8})(.{4})(.{4})(.{4})(.{12})$/, '$1-$2-$3-$4-$5')")]
    private static extern string Dashed(string digits);

    [ESInline(@"(__arg1).replace(/(?<![^-])\+0x/g, '000').replace(/(?<![^-])0x/g, '00').replace(/(?<![^-])\+/g, '0')")]
    private static extern string NormalizePrefixes(string text);

    [ESInline(@"(__arg1).replace(/\p{White_Space}/gu, '').split(',')")]
    private static extern SharpJs.Web.Array<string> SplitHexFields(string value);

    [ESInline("(__arg1).replace(/^0+(?=.)/, '')")]
    private static extern string SignificantDigits(string text);

    [ESInline("(__arg1).padStart(__arg2, '0').slice(-__arg2)")]
    private static extern string SizedDigits(string digits, int width);

    // X 由三个 UInt32 输入和八个字节组成，第二、第三个数保留低 16 位。
    // 先检查有效位数再截取，不能让 parseInt 接受无效后缀或丢失超长输入的精度。
    private static string? HexFields(string text, bool constructor)
    {
        var fields = SplitHexFields(text);
        if (JsRuntime.Length(fields) != 11 || !JsRuntime.EndsWith(fields[10], "}}")) return null;
        var digits = "";
        for (int i = 0; i < 11; i++)
        {
            var part = fields[i];
            if (i == 10) part = JsRuntime.SliceText(part, 0, JsRuntime.StringLength(part) - 2);
            string prefix = i == 0 || i == 3 ? "{0x" : "0x";
            if (!JsRuntime.StartsWith(part, prefix)) return null;
            int start = JsRuntime.StringLength(prefix);
            part = JsRuntime.SliceText(part, start, JsRuntime.StringLength(part) - start);
            if (JsRuntime.StartsWith(part, "+")) part = JsRuntime.SliceText(part, 1, JsRuntime.StringLength(part) - 1);
            if (JsRuntime.StartsWith(part, "0x")) part = JsRuntime.SliceText(part, 2, JsRuntime.StringLength(part) - 2);
            if (!HexDigits(part)) return null;
            part = SignificantDigits(part);
            if (JsRuntime.StringLength(part) > 8)
            {
                if (constructor) throw new OverflowException();
                return null;
            }
            if (i >= 3 && JsRuntime.StringLength(part) > 2) return null;
            digits = JsRuntime.Concat2(digits, SizedDigits(part, i == 0 ? 8 : i < 3 ? 4 : 2));
        }
        return Dashed(digits);
    }

    [Jazor(Op.Import, "instance string System.Guid::ToString()", DifferentialCase = Probe)]
    public static string ToText(object? receiver) => JsRuntime.ObjectText(RuntimeModule.Deref(receiver));

    [Jazor(Op.Import, "instance int32 System.Guid::GetHashCode()", DifferentialCase = "language:bcl/ValueHashes.cs")]
    public static int GetHash(object? receiver) => RuntimeModule.GuidHash(ToText(receiver));

    [Jazor(Op.Import, "instance string System.Guid::ToString(string)", DifferentialCase = FormatProbe)]
    public static string Format(object? receiver, string? format)
    {
        var text = ToText(receiver);
        if (format == null || JsRuntime.Equal(format, "")) return text;
        var code = JsRuntime.ToLowerCase(format);
        if (JsRuntime.Equal(code, "d")) return text;
        if (JsRuntime.Equal(code, "n")) return JsRuntime.ReplaceAll(text, "-", "");
        if (JsRuntime.Equal(code, "b")) return JsRuntime.Concat2("{", JsRuntime.Concat2(text, "}"));
        if (JsRuntime.Equal(code, "p")) return JsRuntime.Concat2("(", JsRuntime.Concat2(text, ")"));
        if (JsRuntime.Equal(code, "x")) return FormatHex(JsRuntime.ReplaceAll(text, "-", ""));
        RuntimeModule.ThrowFormat("Invalid Guid format specifier.");
        return "";
    }

    [ESInline("(__arg1).replace(/^(.{8})(.{4})(.{4})(..)(..)(..)(..)(..)(..)(..)(..)$/, '{0x$1,0x$2,0x$3,{0x$4,0x$5,0x$6,0x$7,0x$8,0x$9,0x$10,0x$11}}')")]
    private static extern string FormatHex(string digits);

    [Jazor(Op.Import, "bool System.Guid::op_Equality(System.Guid, System.Guid)", DifferentialCase = Probe)]
    [Jazor(Op.Import, "instance bool System.Guid::Equals(System.Guid)", DifferentialCase = Probe)]
    public static bool GuidEquals(object? left, object? right) => RuntimeModule.ScalarEquals(left, right);

    [Jazor(Op.Import, "bool System.Guid::op_Inequality(System.Guid, System.Guid)", DifferentialCase = Probe)]
    public static bool GuidNotEquals(object? left, object? right) => !GuidEquals(left, right);

    [Jazor(Op.Import, "instance bool System.Guid::Equals(object)", DifferentialCase = Probe)]
    public static bool GuidEqualsObject(object? left, object? right) =>
        RuntimeModule.ScalarEqualsObject(left, right, "System.Guid");
}
