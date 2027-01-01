using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

// 插值处理器持有目标构建器，每次插值立即写入。后续参数可读取已经写入的前缀，
// 发生异常时也不能回滚。最终 AppendLine 只需向接收者追加换行。
[Jazor(Op.Allowed, "System.Text.StringBuilder/AppendInterpolatedStringHandler")]
internal static partial class StringBuilderModule
{
    private const string InterpolationCase = "TextEditing.Interpolation";

    [Jazor(Op.Import, "instance System.Text.StringBuilder System.Text.StringBuilder::AppendLine()", DifferentialCase = InterpolationCase)]
    public static object AppendLine(object builder) => _7c5a93b3187a7702(builder, Environment.NewLine);

    [Jazor(Op.Import, "instance System.Text.StringBuilder System.Text.StringBuilder::AppendLine(string)", DifferentialCase = InterpolationCase)]
    public static object AppendLineText(object builder, string? text) => AppendLine(_7c5a93b3187a7702(builder, text));

    [Jazor(Op.Import, "instance void System.Text.StringBuilder/AppendInterpolatedStringHandler::.ctor(int32, int32, System.Text.StringBuilder)",
        DifferentialCase = InterpolationCase)]
    public static object CreateHandler(int literalLength, int formattedCount, object builder) => builder;

    [Jazor(Op.Import, "instance void System.Text.StringBuilder/AppendInterpolatedStringHandler::AppendLiteral(string)",
        DifferentialCase = InterpolationCase)]
    [Jazor(Op.Import, "instance void System.Text.StringBuilder/AppendInterpolatedStringHandler::AppendFormatted(string)",
        DifferentialCase = InterpolationCase)]
    public static void AppendLiteral(object? handler, string? text) => _7c5a93b3187a7702(RuntimeModule.Deref(handler)!, text);

    [Jazor(Op.Import, "generic<1> instance void System.Text.StringBuilder/AppendInterpolatedStringHandler::AppendFormatted(T)",
        DifferentialCase = InterpolationCase)]
    public static void AppendFormatted(object? handler, IFormattedValue? value)
    {
        var builder = RuntimeModule.Deref(handler);
        _7c5a93b3187a7702(builder!, DefaultInterpolatedStringHandlerModule.ValueText(value, null));
    }

    [Jazor(Op.Import, "instance System.Text.StringBuilder System.Text.StringBuilder::AppendLine(System.Text.StringBuilder/AppendInterpolatedStringHandler&)",
        DifferentialCase = InterpolationCase)]
    public static object AppendLineHandler(object builder, object? handler) => AppendLine(builder);
}
