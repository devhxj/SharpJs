using System.Globalization;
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
    private static NumberFormatInfo? _numbers;

    // 默认文化载体没有 CoreLib 的 _numInfo 和 _isInherited。复用托管 NumberFormatInfo
    // 的初始化、只读保护和字段读取，三个默认入口共享同一实例。
    [Jazor(Op.Import, "System.Globalization.NumberFormatInfo System.Globalization.NumberFormatInfo::get_CurrentInfo()",
        DifferentialCase = "GenericNumbers.Provider")]
    public static NumberFormatInfo CurrentNumbers() => _numbers ??= NumberFormatInfo.ReadOnly(new NumberFormatInfo());

    [Jazor(Op.Import, "instance System.Globalization.NumberFormatInfo System.Globalization.CultureInfo::get_NumberFormat()",
        DifferentialCase = "GenericNumbers.Provider")]
    public static NumberFormatInfo Numbers(object? culture)
    {
        RequireInvariant(RuntimeModule.EnsureNotNull(culture));
        return CurrentNumbers();
    }

    /// <summary>自定义提供程序可返回自己的实例，返回其他类型时遵循 GetInstance 的缺省区域性规则。</summary>
    [Jazor(Op.Import, "System.Globalization.NumberFormatInfo System.Globalization.NumberFormatInfo::GetInstance(System.IFormatProvider)",
        DifferentialCase = "GenericNumbers.Provider")]
    public static NumberFormatInfo ResolveNumbers(IFormatProvider? provider)
    {
        if (provider == null || JsRuntime.StrictEquals(provider, _invariant)) return CurrentNumbers();
        if (provider is NumberFormatInfo numbers) return numbers;
        return provider.GetFormat(typeof(NumberFormatInfo)) as NumberFormatInfo ?? CurrentNumbers();
    }

    // 接口的用户实现通过闭合分派槽先行调用。仅默认文化的原生载体没有 CLR 虚方法表。
    [Jazor(Op.Import, "instance object System.IFormatProvider::GetFormat(System.Type)", DifferentialCase = "GenericNumbers.Provider")]
    [Jazor(Op.Import, "instance object System.Globalization.CultureInfo::GetFormat(System.Type)", DifferentialCase = "GenericNumbers.Provider")]
    public static object? GetFormat(object? provider, Type? format)
    {
        RequireInvariant(RuntimeModule.EnsureNotNull(provider));
        if (format == typeof(NumberFormatInfo)) return CurrentNumbers();
        if (format == typeof(DateTimeFormatInfo)) throw new NotSupportedException("Date and time format metadata is unavailable.");
        return null;
    }

    [Jazor(Op.Import, "System.Globalization.CultureInfo System.Globalization.CultureInfo::get_InvariantCulture()",
        FactoryType = typeof(CultureInfo), DifferentialCase = "language:bcl/DecimalRounding.cs")]
    [Jazor(Op.Import, "System.Globalization.CultureInfo System.Globalization.CultureInfo::get_CurrentCulture()",
        Note = "SharpJs uses the invariant formatting environment for the current execution.",
        FactoryType = typeof(CultureInfo), DifferentialCase = "language:bcl/CurrentFormatting.cs")]
    [Jazor(Op.Import, "System.Globalization.CultureInfo System.Globalization.CultureInfo::get_CurrentUICulture()",
        FactoryType = typeof(CultureInfo), DifferentialCase = "CompositeText.Culture")]
    public static object InvariantCulture(string types)
    {
        if (_invariant != null) return _invariant;
        var culture = JsRuntime.NewObject();
        MetadataModule.TagResult(culture, types);
        return _invariant = culture;
    }

    [Jazor(Op.Import, "instance string System.Globalization.CultureInfo::get_Name()", DifferentialCase = "CompositeText.Culture")]
    public static string Name(object? culture)
    {
        RequireInvariant(RuntimeModule.EnsureNotNull(culture));
        return "";
    }

    internal static void RequireInvariant(object? provider)
    {
        if (JsRuntime.IsNotNullish(provider) && !JsRuntime.StrictEquals(provider, _invariant))
            throw new NotSupportedException("Only invariant numeric formatting is supported.");
    }
}
