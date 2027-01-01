using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

internal static partial class StringModule
{
    private const string FormatCase = "CompositeText.Format";

    [Jazor(Op.Import, "string System.String::Format(System.IFormatProvider, string, object)", DifferentialCase = FormatCase)]
    public static string FormatOne(object? provider, string format, object? first) =>
        FormatSpan(provider, format, new object?[] { first });

    [Jazor(Op.Import, "string System.String::Format(System.IFormatProvider, string, object, object)", DifferentialCase = FormatCase)]
    public static string FormatTwo(object? provider, string format, object? first, object? second) =>
        FormatSpan(provider, format, new object?[] { first, second });

    [Jazor(Op.Import, "string System.String::Format(System.IFormatProvider, string, object, object, object)", DifferentialCase = FormatCase)]
    public static string FormatThree(object? provider, string format, object? first, object? second, object? third) =>
        FormatSpan(provider, format, new object?[] { first, second, third });

    [Jazor(Op.Import, "string System.String::Format(string, object)", DifferentialCase = FormatCase)]
    public static string FormatOne(string format, object? first) => FormatOne(null, format, first);

    [Jazor(Op.Import, "string System.String::Format(string, object, object)", DifferentialCase = FormatCase)]
    public static string FormatTwo(string format, object? first, object? second) => FormatTwo(null, format, first, second);

    /// <summary>保留 params 数组调用的空值诊断，其余情况使用同一复合格式解析器。</summary>
    [Jazor(Op.Import, "string System.String::Format(System.IFormatProvider, string, object[])",
        DifferentialCase = "CompositeText.Delayed")]
    public static string FormatArray(object? provider, string format, object?[] args)
    {
        if (args == null) throw new ArgumentNullException(format == null ? "format" : "args");
        return FormatSpan(provider, format, args);
    }

    /// <summary>按出现顺序读取格式项，保留相同参数的重复格式化及用户格式化过程对剩余参数的修改。</summary>
    /// <remarks>仅支持已登记的固定区域性。逐项处理转义花括号、对齐和格式串，避免预先枚举所有参数。</remarks>
    [Jazor(Op.Import, "string System.String::Format(System.IFormatProvider, string, System.ReadOnlySpan<object>)",
        DifferentialCase = FormatCase)]
    public static string FormatSpan(object? provider, string format, ReadOnlySpan<object?> args)
    {
        if (format == null) throw new ArgumentNullException("format");
        CultureInfoModule.RequireInvariant(provider);
        int length = JsRuntime.StringLength(format);
        var result = "";
        int start = 0, pos = 0;
        while (pos < length)
        {
            int c = JsRuntime.CharCodeAt(format, pos++);
            if (c != '{' && c != '}') continue;
            if (pos < length && JsRuntime.CharCodeAt(format, pos) == c)
            {
                result = JsRuntime.Concat2(result, JsRuntime.SliceText(format, start, pos - start));
                start = ++pos;
                continue;
            }
            if (c == '}') throw new FormatException();
            result = JsRuntime.Concat2(result, JsRuntime.SliceText(format, start, pos - start - 1));
            int index = ReadFieldNumber(format, ref pos, length);
            int alignment = 0;
            SkipSpaces(format, ref pos, length);
            if (pos < length && JsRuntime.CharCodeAt(format, pos) == ',')
            {
                pos++;
                SkipSpaces(format, ref pos, length);
                bool left = pos < length && JsRuntime.CharCodeAt(format, pos) == '-';
                if (left) pos++;
                alignment = ReadFieldNumber(format, ref pos, length);
                if (left) alignment = -alignment;
                SkipSpaces(format, ref pos, length);
            }
            string? spec = null;
            if (pos < length && JsRuntime.CharCodeAt(format, pos) == ':')
            {
                int begin = ++pos;
                while (pos < length && JsRuntime.CharCodeAt(format, pos) != '}')
                {
                    if (JsRuntime.CharCodeAt(format, pos++) == '{') throw new FormatException();
                }
                if (pos != begin) spec = JsRuntime.SliceText(format, begin, pos - begin);
            }
            if (pos == length || JsRuntime.CharCodeAt(format, pos++) != '}' || index >= args.Length)
                throw new FormatException();
            var value = args[index];
            string text = value is IFormattable custom ? custom.ToString(spec, (IFormatProvider?)provider) ?? "" :
                DefaultInterpolatedStringHandlerModule.ValueText(value, spec);
            result = JsRuntime.Concat2(result, DefaultInterpolatedStringHandlerModule.Align(text, alignment));
            start = pos;
        }
        return JsRuntime.Concat2(result, JsRuntime.SliceText(format, start, length - start));
    }

    private static int ReadFieldNumber(string format, ref int pos, int length)
    {
        int begin = pos, value = 0;
        // 与复合格式语法一致，在读取每个后续数字前检查上限，不能用 parseInt 接受符号或部分输入。
        while (pos < length && value < 1_000_000)
        {
            int digit = JsRuntime.CharCodeAt(format, pos) - '0';
            if (digit < 0 || digit > 9) break;
            value = value * 10 + digit;
            pos++;
        }
        if (pos == begin) throw new FormatException();
        return value;
    }

    private static void SkipSpaces(string format, ref int pos, int length)
    {
        while (pos < length && JsRuntime.CharCodeAt(format, pos) == ' ') pos++;
    }
}
