using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>数字格式化共用的固定区域性。保持 InvariantCulture 的单例身份。</summary>
/// <remarks>当前运行时缺省使用固定区域性。未知提供程序可能定义自有符号，不能静默套用默认格式。</remarks>
[Jazor(Op.Allowed, "System.Globalization.CultureInfo")]
[Jazor(Op.Allowed, "System.IFormatProvider")]
[SharpJs.Web.Chunk("bcl/CultureInfoModule.js")]
internal static class CultureInfoModule
{
    private static object? _invariant;

    [Jazor(Op.Import, "System.Globalization.CultureInfo System.Globalization.CultureInfo::get_InvariantCulture()",
        DifferentialCase = "language:bcl/DecimalRounding.cs")]
    [Jazor(Op.Import, "System.Globalization.CultureInfo System.Globalization.CultureInfo::get_CurrentCulture()",
        Note = "SharpJs uses the invariant formatting environment for the current execution.",
        DifferentialCase = "language:bcl/CurrentFormatting.cs")]
    public static object InvariantCulture() => _invariant ??= JsRuntime.NewObject();

    internal static void RequireInvariant(object? provider)
    {
        if (JsRuntime.IsNotNullish(provider) && !JsRuntime.StrictEquals(provider, InvariantCulture()))
            throw new NotSupportedException("Only invariant numeric formatting is supported.");
    }
}
