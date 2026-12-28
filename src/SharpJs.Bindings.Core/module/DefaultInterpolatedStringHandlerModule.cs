using SharpJs.Bindings;
using SharpJs.Runtime;

namespace SharpJs.Bindings.Core;

/// <summary>System.Runtime.CompilerServices.DefaultInterpolatedStringHandler 绑定。</summary>
[Jazor(Op.Allowed, "System.Runtime.CompilerServices.DefaultInterpolatedStringHandler")]
[SharpJs.Web.ESModule("clr/DefaultInterpolatedStringHandlerModule.js")]
internal static class DefaultInterpolatedStringHandlerModule
{
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::.ctor(int32, int32)",
        DifferentialCase = "language:strings/StringInterpolation.cs")]
    public static object? Create(int literalLength, int formattedCount)
        => RuntimeModule.CreateInterpolatedStringHandler(literalLength, formattedCount);

    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendLiteral(string)",
        DifferentialCase = "language:strings/StringInterpolation.cs")]
    public static void AppendLiteral(object? receiver, string? value)
        => RuntimeModule.AppendInterpolatedLiteral(receiver, value);

    [Jazor(Op.Import, "generic<1> instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(T)",
        DifferentialCase = "language:strings/StringInterpolation.cs")]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(string)",
        DifferentialCase = "language:strings/StringInterpolation.cs")]
    public static void AppendFormatted(object? receiver, object? value)
        => RuntimeModule.AppendInterpolatedFormatted(receiver, value, null);

    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(System.ReadOnlySpan<char>)",
        DifferentialCase = "language:strings/StringInterpolation.cs")]
    public static void AppendFormattedSpan(object? receiver, object? value)
        => RuntimeModule.AppendInterpolatedFormatted(receiver, RuntimeModule.SpanToString(value), null);

    [Jazor(Op.Import, "generic<1> instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(T, string)",
        DifferentialCase = "language:m15-text/M15FormatOverloads.cs")]
    public static void AppendFormattedFormat(object? receiver, object? value, string? format)
        => RuntimeModule.AppendInterpolatedFormatted(receiver, value, format);

    [Jazor(Op.Import, "generic<1> instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(T, int32)",
        DifferentialCase = "language:audit/text/FormatAlignment.cs")]
    public static void AppendFormattedAligned(object? receiver, object? value, int alignment)
        => RuntimeModule.AppendAligned(receiver, value, alignment, null);

    [Jazor(Op.Import, "generic<1> instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(T, int32, string)",
        DifferentialCase = "language:m15-text/M15FormatOverloads.cs")]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(string, int32, string)",
        DifferentialCase = "language:m15-text/M15FormatOverloads.cs")]
    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(object, int32, string)",
        DifferentialCase = "language:m15-text/M15FormatOverloads.cs")]
    public static void AppendFormattedAlignedFormat(object? receiver, object? value, int alignment, string? format)
        => RuntimeModule.AppendAligned(receiver, value, alignment, format);

    [Jazor(Op.Import, "instance void System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::AppendFormatted(System.ReadOnlySpan<char>, int32, string)",
        DifferentialCase = "language:m15-text/M15FormatOverloads.cs")]
    public static void AppendFormattedSpanAlignedFormat(object? receiver, object? value, int alignment, string? format)
        => RuntimeModule.AppendAligned(receiver, RuntimeModule.SpanToString(value), alignment, format);

    [Jazor(Op.Import, "instance string System.Runtime.CompilerServices.DefaultInterpolatedStringHandler::ToStringAndClear()",
        DifferentialCase = "language:strings/StringInterpolation.cs")]
    public static string ToStringAndClear(object? receiver)
        => RuntimeModule.ToStringAndClearInterpolated(receiver);
}
