using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class NumericModule
{
    private const string IntegerFormats = "language:audit/boundary/IntegerFormats.cs";

    // Int128 没有对应的 CIL 基元或 TypedArray。格式化只关心补码位宽，不能因此将它
    // 纳入要求 CIL 存储布局的向量操作或基元算术提升。
    internal static int IntegerTextWidth(string tag) =>
        JsRuntime.Equal(tag, "System.Int128") || JsRuntime.Equal(tag, "System.UInt128") ? 128 : IntegerWidth(tag);

    /// <summary>直接调用和插值共用整数格式。接收者的类型决定符号和补码位宽，不能从 JS number 反推。</summary>
    [Jazor(Op.Import, "instance string System.SByte::ToString(string)", Context = ImportContext.PrimitiveReceiver, Optimize = ScalarRewrite.IntegerText, DifferentialCase = IntegerFormats)]
    [Jazor(Op.Import, "instance string System.Byte::ToString(string)", Context = ImportContext.PrimitiveReceiver, Optimize = ScalarRewrite.IntegerText, DifferentialCase = IntegerFormats)]
    [Jazor(Op.Import, "instance string System.Int16::ToString(string)", Context = ImportContext.PrimitiveReceiver, Optimize = ScalarRewrite.IntegerText, DifferentialCase = IntegerFormats)]
    [Jazor(Op.Import, "instance string System.UInt16::ToString(string)", Context = ImportContext.PrimitiveReceiver, Optimize = ScalarRewrite.IntegerText, DifferentialCase = IntegerFormats)]
    [Jazor(Op.Import, "instance string System.Int32::ToString(string)", Context = ImportContext.PrimitiveReceiver, Optimize = ScalarRewrite.IntegerText, DifferentialCase = IntegerFormats)]
    [Jazor(Op.Import, "instance string System.UInt32::ToString(string)", Context = ImportContext.PrimitiveReceiver, Optimize = ScalarRewrite.IntegerText, DifferentialCase = IntegerFormats)]
    [Jazor(Op.Import, "instance string System.Int64::ToString(string)", Context = ImportContext.PrimitiveReceiver, Optimize = ScalarRewrite.IntegerText, DifferentialCase = IntegerFormats)]
    [Jazor(Op.Import, "instance string System.UInt64::ToString(string)", Context = ImportContext.PrimitiveReceiver, Optimize = ScalarRewrite.IntegerText, DifferentialCase = IntegerFormats)]
    [Jazor(Op.Import, "instance string System.IntPtr::ToString(string)", Context = ImportContext.PrimitiveReceiver, Optimize = ScalarRewrite.IntegerText, DifferentialCase = IntegerFormats)]
    [Jazor(Op.Import, "instance string System.UIntPtr::ToString(string)", Context = ImportContext.PrimitiveReceiver, Optimize = ScalarRewrite.IntegerText, DifferentialCase = IntegerFormats)]
    public static string FormatInteger(object? item, string? format, string tag) =>
        IntegerDigits(RuntimeModule.IntegerPayload(item, tag), format, IntegerTextWidth(tag));

    // Int128 和 UInt128 的 bigint 值本身已具有正确的符号。读取接收者时必须等到格式实参求值后。
    [Jazor(Op.Import, "instance string System.Int128::ToString(string)", DifferentialCase = IntegerFormats)]
    [Jazor(Op.Import, "instance string System.UInt128::ToString(string)", DifferentialCase = IntegerFormats)]
    public static string Format128(object? receiver, string? format) =>
        IntegerDigits(RuntimeModule.Deref(receiver), format, 128);

    [Jazor(Op.Import, "instance string System.Int128::ToString(string, System.IFormatProvider)", DifferentialCase = IntegerFormats)]
    [Jazor(Op.Import, "instance string System.UInt128::ToString(string, System.IFormatProvider)", DifferentialCase = IntegerFormats)]
    public static string Format128WithProvider(object? receiver, string? format, object? provider)
    {
        CultureInfoModule.RequireInvariant(provider);
        return Format128(receiver, format);
    }

    private static string IntegerDigits(object? item, string? format, int width)
    {
        if (format == null || JsRuntime.StringLength(format) == 0) return JsRuntime.ObjectText(item);
        int code = JsRuntime.StringCharCodeAt(format, 0);
        int upper = code >= 'a' && code <= 'z' ? code - ('a' - 'A') : code;
        int precision = Precision(format);
        if (upper == 'X' || upper == 'B')
            return RadixText(JsRuntime.ToBigInt(item), width, code, precision);
        string text = JsRuntime.ObjectText(item);
        if (upper == 'G' || upper == 'E') return Scientific(text, code, precision, upper == 'G');
        if (upper == 'F') return FixedDigits(text, precision);
        if (upper != 'D') throw new FormatException("Unsupported integer format.");
        if (precision <= 1) return text;
        // 符号不占十进制精度。直接 padStart 会将负号填在零的右边。
        if (JsRuntime.StringCharCodeAt(text, 0) != '-') return PadDigits(text, precision);
        return JsRuntime.Concat2("-", PadDigits(JsRuntime.SliceText(text, 1, JsRuntime.StringLength(text) - 1), precision));
    }

    internal static string RadixText(BigInt number, int width, int code, int digits)
    {
        string text = BigInt.AsUintN(width, number).ToString(code == 'X' || code == 'x' ? 16 : 2);
        if (code == 'X') text = JsRuntime.ToUpperCase(text);
        return PadDigits(text, digits);
    }

    [Snippet("__arg1.padStart(__arg2, '0')")]
    private static extern string PadDigits(string text, int digits);

    /// <summary>按整数的十进制有效位舍入。G 只在位数超出精度时使用指数，E 始终保留指定小数位。</summary>
    private static string Scientific(string text, int code, int precision, bool general)
    {
        int start = JsRuntime.StringCharCodeAt(text, 0) == '-' ? 1 : 0;
        int length = JsRuntime.StringLength(text) - start;
        if (general && (precision <= 0 || length <= precision)) return text;
        int count = general ? precision : precision < 0 ? 7 : precision + 1;
        int exponent = length - 1;
        string digits = JsRuntime.SliceText(text, start, count);
        // 整数的中点向远离零的方向舍入。仅在进位时做十进制加一，保留无符号槽的有效位。
        if (count < length && JsRuntime.StringCharCodeAt(text, start + count) >= '5')
        {
            digits = JsRuntime.ObjectText(JsRuntime.ToBigInt(digits) + BigInt.One);
            if (JsRuntime.StringLength(digits) > count) exponent++;
        }
        if (general)
        {
            while (count > 1 && JsRuntime.StringCharCodeAt(digits, count - 1) == '0') count--;
        }
        else if (length < count) digits += JsRuntime.RepeatText("0", count - length);
        var result = (start == 0 ? "" : "-") + JsRuntime.SliceText(digits, 0, 1);
        if (count > 1) result += "." + JsRuntime.SliceText(digits, 1, count - 1);
        return result + (code == 'e' || code == 'g' ? "e+" : "E+") + PadDigits(exponent.ToString(), general ? 2 : 3);
    }

    /// <summary>未指定精度返回 -1，与显式零位小数区分。标准格式的精度上限为九位十进制数。</summary>
    internal static int Precision(string format)
    {
        if (JsRuntime.StringLength(format) == 1) return -1;
        int precision = 0;
        for (int i = 1; i < JsRuntime.StringLength(format); i++)
        {
            int digit = JsRuntime.StringCharCodeAt(format, i) - '0';
            if (digit < 0 || digit > 9 || precision > 99999999)
                throw new FormatException("Invalid format specifier.");
            precision = precision * 10 + digit;
        }
        return precision;
    }

    private static string FixedDigits(string text, int digits) => digits == 0 ? text :
        JsRuntime.Concat2(text, JsRuntime.Concat2(".", JsRuntime.RepeatText("0", digits < 0 ? 2 : digits)));
}
