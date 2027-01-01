using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>没有 CLR 原型的基元箱由类型标签和载荷实现非泛型接口。托管类和结构体优先调用实际接口槽。</summary>
/// <remarks>保留 Convert 的托管方法体，由它选择 IConvertible、IFormattable 或 Object 入口。</remarks>
[Chunk("bcl/BoxedConversionModule.js")]
internal static class BoxedConversionModule
{
    [Jazor(Op.Import, "instance int32 System.IComparable::CompareTo(object)", DifferentialCase = "BoxedConversions.Compare")]
    public static int Compare(object? receiver, object? other)
    {
        var value = RuntimeModule.EnsureNotNull(receiver);
        if (other == null) return 1;
        if (value is string text)
        {
            if (other is not string right) throw new ArgumentException("Object must be of type String.");
            return CompareText(text, right);
        }
        var layout = MetadataModule.Read(value);
        if (layout.EnumMap != null) return EnumModule.Compare(value, other);
        if (!RuntimeModule.IsBoxOf(other, layout.TypeName))
            throw new ArgumentException("Object must have the same type.");
        return NullableModule.NullableCompareTyped(RuntimeModule.ReadBox(value), RuntimeModule.ReadBox(other), layout.TypeName);
    }

    // 缺省区域性下 String.CompareTo 使用语言排序，而非 UTF-16 码元差值。
    [Snippet("Math.sign(__arg1.localeCompare(__arg2, 'en-US'))")]
    private static extern int CompareText(string left, string right);

    [Jazor(Op.Import, "instance string System.IConvertible::ToString(System.IFormatProvider)", DifferentialCase = "BoxedConversions.Text")]
    public static string Text(object? receiver, IFormatProvider? provider)
    {
        var value = RuntimeModule.EnsureNotNull(receiver);
        if (value is string text) return text;
        var layout = MetadataModule.Read(value);
        if (JsRuntime.Equal(layout.TypeName, "System.DateTime"))
            return DateTimeModule.Format(RuntimeModule.ReadBox(value), null, provider);
        if (layout.EnumMap == null) CultureInfoModule.RequireInvariant(provider);
        return DefaultInterpolatedStringHandlerModule.ValueText(value, null);
    }
}
