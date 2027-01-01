using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>按闭合工厂类型缓存相等和排序比较器。默认排序与显式传入 Default 共用同一套元素比较规则。</summary>
/// <remarks>比较入口从 CIL 接收底层存储类型和 IComparable&lt;T&gt; 槽，避免运行时反射构造泛型类。
/// 不能只按 JS 载体缓存，例如 long、ulong 和 UInt128 都用 bigint，排序时的符号解释不同。</remarks>
[SharpJs.Web.Chunk("bcl/ComparerT1Module.js")]
internal static class ComparerT1Module
{
    private const string OrderCase = "language:collections/DefaultOrdering.cs";
    private static Map<string, object>? _comparers;

    /// <summary>缓存键包含完整的工厂类型，Comparer&lt;T&gt; 和 EqualityComparer&lt;T&gt; 各有自己的单例。
    /// 载荷取自原工厂的 T，通过逆变接口访问时仍保留。避免从比较器对象上读取可由宿主改写的属性。</summary>
    [Jazor(Op.Import, "System.Collections.Generic.EqualityComparer<T> System.Collections.Generic.EqualityComparer<T>::get_Default()",
        FactoryType = typeof(EqualityComparer<>), DifferentialCase = "language:generics/ComparerDispatch.cs")]
    [Jazor(Op.Import, "System.Collections.Generic.Comparer<T> System.Collections.Generic.Comparer<T>::get_Default()",
        FactoryType = typeof(Comparer<>), DifferentialCase = OrderCase)]
    public static object DefaultComparer(string types, string element)
    {
        var table = _comparers ??= new Map<string, object>();
        var cached = table.Get(types);
        if (JsRuntime.IsNotNullish(cached)) return cached!;
        var comparer = JsRuntime.NewObject();
        MetadataModule.TagResult(comparer, types).DefaultComparisonType = element;
        table.Set(types, comparer);
        return comparer;
    }

    [Jazor(Op.Import, "instance int32 System.Collections.Generic.Comparer<T>::Compare(T, T)",
        ComparisonType = "T", Compare = ComparisonUse.Ordering, Optimize = ScalarRewrite.IntegerOrder, DifferentialCase = OrderCase)]
    [Jazor(Op.Import, "instance int32 System.Collections.Generic.IComparer<T>::Compare(T, T)",
        ComparisonType = "T", Compare = ComparisonUse.Ordering, DifferentialCase = OrderCase)]
    public static int Compare(object? receiver, object? left, object? right, string tag, string? elementSlot) =>
        CollectionModule.Compare(RuntimeModule.EnsureNotNull(receiver), left, right, tag, elementSlot);
}
