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
        => AppendLiteral(receiver, Align(text, alignment));

    /// <summary>复合格式和插值的列宽均以 UTF-16 码元计数，正数右对齐，负数左对齐。</summary>
    internal static string Align(string text, int alignment)
    {
        int width = alignment < 0 ? -alignment : alignment;
        int length = JsRuntime.StringLength(text);
        if (width > length)
        {
            string spaces = JsRuntime.Spaces(width - length);
            text = alignment < 0 ? JsRuntime.Concat2(text, spaces) : JsRuntime.Concat2(spaces, text);
        }
        return text;
    }

    /// <summary>无托管接口槽的装箱值与插值使用同一套格式规则。用户实现由虚分派优先调用。</summary>
    [Jazor(Op.Import, "instance string System.IFormattable::ToString(string, System.IFormatProvider)",
        DifferentialCase = "language:bcl/FormattableDispatch.cs")]
    public static string FormatBox(object? receiver, string? format, object? provider)
    {
        var value = RuntimeModule.EnsureNotNull(receiver);
        CultureInfoModule.RequireInvariant(provider);
        return ValueText(value, format);
    }

    internal static string ValueText(object? value, string? format)
    {
        if (value is null) return "";
        var layout = MetadataModule.Read(value);
        var tag = layout.TypeName;
        var item = RuntimeModule.Payload(value);
        if (layout.EnumMap is { } map) return EnumModule.Format(item, map, format);
        if (format is not null && JsRuntime.StringLength(format) > 0)
        {
            if (JsRuntime.Equal(tag, "System.DateTime")) return DateTimeModule.FormatDefault(item, format);
            if (NumericModule.IntegerTextWidth(tag) != 0) return NumericModule.FormatInteger(item, format, tag);
            if (JsRuntime.Equal(tag, "System.Double") || JsRuntime.Equal(tag, "System.Single"))
                return NumericModule.FormatNumber(item, format, tag);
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

    // 初始栈缓冲区只影响储存策略，生命周期完全归调用方。分块处理器不持有它的引用。
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::.ctor(int32, int32, System.IFormatProvider, System.Span<char>)",
        DifferentialCase = "NumericText.Interpolate")]
    public static object? CreateWithBuffer(int literalLength, int formattedCount, object? provider, object? buffer)
        => CreateWithProvider(literalLength, formattedCount, provider);

    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::.ctor(int32, int32, System.IFormatProvider)",
        DifferentialCase = "TextEditing.Interpolation")]
    public static object? CreateWithProvider(int literalLength, int formattedCount, object? provider)
    {
        CultureInfoModule.RequireInvariant(provider);
        return Create(literalLength, formattedCount);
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
