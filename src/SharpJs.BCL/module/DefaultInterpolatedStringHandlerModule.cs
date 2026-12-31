using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>System.Runtime.CompilerServices.DefaultInterpolatedStringHandler 绑定。</summary>
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.DefaultInterpolatedStringHandler")]
[SharpJs.Web.Chunk("bcl/DefaultInterpolatedStringHandlerModule.js")]
internal static class DefaultInterpolatedStringHandlerModule
{
    [Jazor(Op.Import, "generic<1> instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(T)",
        DifferentialCase = "language:strings/StringInterpolation.cs")]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(string)",
        DifferentialCase = "language:strings/StringInterpolation.cs")]
    public static void AppendFormatted(object? receiver, IFormattedValue? value)
        => AppendFormattedFormat(receiver, value, null);

    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(System.ReadOnlySpan<char>)",
        DifferentialCase = "language:strings/StringInterpolation.cs")]
    public static void AppendFormattedSpan(object? receiver, object? value)
        => AppendLiteral(receiver, SpanModule.SpanToString(value));

    [Jazor(Op.Import, "generic<1> instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(T, int32)",
        DifferentialCase = "language:audit/text/FormatAlignment.cs")]
    public static void AppendFormattedAligned(object? receiver, IFormattedValue? value, int alignment)
        => AppendFormattedAlignedFormat(receiver, value, alignment, null);

    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(System.ReadOnlySpan<char>, int32, string)",
        DifferentialCase = "language:m15-text/M15FormatOverloads.cs")]
    public static void AppendFormattedSpanAlignedFormat(object? receiver, object? value, int alignment, string? format)
        => AppendAligned(receiver, SpanModule.SpanToString(value), alignment);

    // JS toFixed rounds an exact midpoint away from zero. For binary
    // floating point a decimal tie at d places is equivalent to x*2^(d+1)
    // being an odd integer. Scaling by 10^d would create false ties.
    private static string FormatFixed(double value, int digits)
    {
        if (digits < 0 || digits > 100) ExceptionModule.ThrowFormat("Format specifier was invalid.");
        // toFixed 在 1e21 开始改用指数写法。此时所有有限 binary64 都是整数。
        if (JsRuntime.IsFinite(value) && (value >= 1e21 || value <= -1e21))
        {
            string integral = JsRuntime.ObjectText(BigInt.From(value));
            return digits == 0 ? integral : JsRuntime.Concat2(integral, JsRuntime.Concat2(".", JsRuntime.RepeatText("0", digits)));
        }
        string text = JsRuntime.ToFixed(value, digits);
        if (!JsRuntime.IsFinite(value)) return text;
        if (value == 0 && 1d / value < 0) return JsRuntime.Concat2("-", text);
        int last = JsRuntime.StringLength(text) - 1;
        int digit = JsRuntime.StringCharCodeAt(text, last);
        if ((digit & 1) == 0) return text;
        double scaled = value < 0 ? -value : value;
        for (int i = 0; i <= digits; ++i) scaled *= 2;
        if (scaled % 2 != 1) return text;
        return JsRuntime.Concat2(JsRuntime.SliceText(text, 0, last), JsRuntime.FromCharCode(digit - 1));
    }

    [Jazor(Op.Import, "generic<1> instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(T, int32, string)",
        DifferentialCase = "language:m15-text/M15FormatOverloads.cs")]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(string, int32, string)",
        DifferentialCase = "language:m15-text/M15FormatOverloads.cs")]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(object, int32, string)",
        DifferentialCase = "language:m15-text/M15FormatOverloads.cs")]
    public static void AppendFormattedAlignedFormat(object? receiver, IFormattedValue? value, int alignment, string? format)
    {
        AppendAligned(receiver, ValueText(value, format), alignment);
    }

    private static void AppendAligned(object? receiver, string text, int alignment)
    {
        int width = alignment < 0 ? -alignment : alignment;
        int length = JsRuntime.StringLength(text);
        if (width > length)
        {
            string spaces = JsRuntime.Spaces(width - length);
            text = alignment < 0 ? JsRuntime.Concat2(text, spaces) : JsRuntime.Concat2(spaces, text);
        }
        AppendLiteral(receiver, text);
    }

    private static string ValueText(object? value, string? format)
    {
        if (value is null) return "";
        var layout = MetadataModule.Read(value);
        var tag = layout.TypeName;
        var item = RuntimeModule.Payload(value);
        if (layout.EnumMap is { } map) return EnumModule.Format(item, map, format);
        if (format is not null && JsRuntime.StringLength(format) > 0)
        {
            if (NumericModule.IntegerWidth(tag) != 0) return NumericModule.FormatInteger(item, format, tag);
            int code = JsRuntime.StringCharCodeAt(format, 0);
            int upper = code >= 'a' && code <= 'z' ? code - ('a' - 'A') : code;
            if ((upper == 'F' || upper == 'E') &&
                (JsRuntime.Equal(tag, "System.Double") || JsRuntime.Equal(tag, "System.Single")))
            {
                int precision = NumericModule.Precision(format);
                double input = JsRuntime.ToNumber(RuntimeModule.HostValue(value));
                if (upper == 'F') return FormatFixed(input, precision < 0 ? 2 : precision);
                return JsRuntime.ToExponential(input, precision < 0 ? 6 : precision);
            }
        }
        return RuntimeModule.ValueToString(item, tag);
    }

    /// <summary>为插值处理器分配独立的片段数组，按 UTF-16 码元累计长度。</summary>
    /// <remarks>两个容量提示不影响内容。清空时原地重置，保证引用同一处理器的别名可见。</remarks>
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::.ctor(int32, int32)",
        DifferentialCase = "language:strings/StringInterpolation.cs")]
    public static object? Create(int literalLength, int formattedCount)
    {
        var state = JsRuntime.NewObject();
        MetadataModule.Define(state).TypeName = "System.Runtime.CompilerServices.DefaultInterpolatedStringHandler";
        JsRuntime.Set(state, "$parts", JsRuntime.NewArray());
        JsRuntime.SetInt32(state, "$len", 0);
        return state;
    }

    private static object InterpolatedState(object? receiver)
    {
        var state = RuntimeModule.Deref(receiver);
        if (state is null) throw new NullReferenceException();
        return state;
    }

    private static void AppendInterpolatedPart(object state, string value)
    {
        if (JsRuntime.StringLength(value) == 0) return;
        JsRuntime.GetArray(state, "$parts").Push(value);
        JsRuntime.SetInt32(state, "$len", JsRuntime.GetInt32(state, "$len") + JsRuntime.StringLength(value));
    }

    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendLiteral(string)",
        DifferentialCase = "language:strings/StringInterpolation.cs")]
    public static void AppendLiteral(object? receiver, string? value)
    {
        var state = InterpolatedState(receiver);
        if (value is not null) AppendInterpolatedPart(state, value);
    }

    [Jazor(Op.Import, "generic<1> instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(T, string)",
        DifferentialCase = "language:m15-text/M15FormatOverloads.cs")]
    public static void AppendFormattedFormat(object? receiver, IFormattedValue? value, string? format)
    {
        // 格式化可能进入用户的 ToString，先解引用并验证处理器，只读取一次接收者。
        var state = InterpolatedState(receiver);
        AppendInterpolatedPart(state, ValueText(value, format));
    }

    [Jazor(Op.Import, "instance string System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::ToStringAndClear()",
        DifferentialCase = "language:strings/StringInterpolation.cs")]
    public static string ToStringAndClear(object? receiver)
    {
        var state = InterpolatedState(receiver);
        var parts = JsRuntime.GetArray(state, "$parts");
        var result = "";
        for (var i = 0; i < parts.Length; i++) result = JsRuntime.Concat2(result, JsRuntime.GetStringAt(parts, i) ?? "");
        parts.Clear();
        JsRuntime.SetInt32(state, "$len", 0);
        return result;
    }
}
