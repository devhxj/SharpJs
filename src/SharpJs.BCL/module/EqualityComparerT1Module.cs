using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>按闭合类型缓存默认比较器，装箱调用保留比较器的类型检查。</summary>
[SharpJs.Web.Chunk("bcl/EqualityComparerT1Module.js")]
internal static class EqualityComparerT1Module
{
    private const string ComparerCase = "language:generics/ComparerDispatch.cs";

    private const string ObjectComparerCase = "language:collections/ComparerIdentity.cs";

    private static Map<string, object>? _comparers;

    /// <summary>缓存闭合比较器的实例。类型对象有自己的身份，不能复用 typeof(T)。</summary>
    /// <remarks>缓存命中不再拆分类型列表。可赋值类型取自元数据，载荷来自原工厂的 T，
    /// 通过逆变接口访问时也不能改用调用方更窄的类型。</remarks>
    [Jazor(Op.Import, "System.Collections.Generic.EqualityComparer<T> System.Collections.Generic.EqualityComparer<T>::get_Default()",
        FactoryType = typeof(EqualityComparer<>), DifferentialCase = ComparerCase)]
    public static object EqualityComparerDefault(string types, string element)
    {
        var table = _comparers ??= new Map<string, object>();
        var value = table.Get(types);
        if (JsRuntime.IsNotNullish(value)) return value!;
        var comparer = JsRuntime.NewObject();
        MetadataModule.TagResult(comparer, types);
        JsRuntime.Set(comparer, "$comparison", element);
        table.Set(types, comparer);
        return comparer;
    }

    /// <summary>非泛型比较首先按引用短路。StringComparer 对非字符串调用原对象槽，默认比较器则检查 T。</summary>
    [Jazor(Op.Import, "instance bool System.Collections.IEqualityComparer::Equals(object, object)", DifferentialCase = ObjectComparerCase)]
    [Jazor(Op.Import, "instance bool System.StringComparer::Equals(object, object)", DifferentialCase = ObjectComparerCase)]
    public static bool ComparerObjectEquals(object? comparer, object? left, object? right)
    {
        RuntimeModule.EnsureNotNull(comparer);
        if (JsRuntime.StrictEquals(left, right)) return true;
        if (JsRuntime.IsNullish(left) || JsRuntime.IsNullish(right)) return false;
        if (JsRuntime.GetBoolean(comparer, "$ordinal"))
            return RuntimeModule.IsString(left) && RuntimeModule.IsString(right) ? StringComparerModule.OrdinalEquals(comparer, left, right) :
                RuntimeModule.FieldEquals(left, right, "System.Object");
        var tag = JsRuntime.GetText(comparer, "$comparison");
        return RuntimeModule.ValueEquals(ComparerArgument(left, tag), ComparerArgument(right, tag), tag);
    }

    [Jazor(Op.Import, "instance int32 System.Collections.IEqualityComparer::GetHashCode(object)", DifferentialCase = ObjectComparerCase)]
    [Jazor(Op.Import, "instance int32 System.StringComparer::GetHashCode(object)", DifferentialCase = ObjectComparerCase)]
    public static int ComparerObjectHash(object? comparer, object? value)
    {
        RuntimeModule.EnsureNotNull(comparer);
        if (JsRuntime.GetBoolean(comparer, "$ordinal"))
            return JsRuntime.IsNullish(value) || RuntimeModule.IsString(value) ? StringComparerModule.OrdinalHash(comparer, value) :
                HashCodeModule.ValueHash(value, "System.Object");
        if (JsRuntime.IsNullish(value)) return 0;
        var tag = JsRuntime.GetText(comparer, "$comparison");
        return HashCodeModule.ValueHash(ComparerArgument(value, tag), tag);
    }

    // Nullable<T> 非空时装箱成 T。仅拆开与声明载荷一致的箱，object 和接口参数仍传递箱本身。
    private static object? ComparerArgument(object? value, string tag)
    {
        if (RuntimeModule.IsBoxOf(value, tag)) return RuntimeModule.Clone(RuntimeModule.ReadBox(value));
        if (RuntimeModule.IsInstance(value, tag) is not null) return value;
        throw new ArgumentException(FrameworkResources.Argument_InvalidArgumentForComparison);
    }

    /// <summary>Enumerable 与 Span 的线性查找共享默认、内置载体和用户接口三种比较方式。</summary>
    internal static bool MatchesElement(object? value, object? item, string tag, object? comparer, string? equals)
    {
        if (JsRuntime.IsNullish(comparer)) return RuntimeModule.ValueEquals(value, item, tag);
        if (JsRuntime.IsNotNullish(equals) && CollectionModule.IsFunction(JsRuntime.Get(comparer, equals!)))
            return JsRuntime.Truthy(JsRuntime.InvokeMethod2(comparer, equals!, RuntimeModule.ValueArgument(value), RuntimeModule.ValueArgument(item)));
        return EqualityComparerEquals(comparer, value, item, tag);
    }

    /// <summary>用户实现由虚槽接收原实参。载体在所有实参求值后才检查接收者。</summary>
    [Jazor(Op.Import, "instance bool System.Collections.Generic.EqualityComparer<T>::Equals(T, T)",
        ComparisonType = "T", Compare = ComparisonUse.Equality, Optimize = ScalarRewrite.Equal, DifferentialCase = "language:generics/ScalarComparers.cs")]
    [Jazor(Op.Import, "instance bool System.Collections.Generic.IEqualityComparer<T>::Equals(T, T)",
        ComparisonType = "T", Compare = ComparisonUse.Equality, DifferentialCase = ComparerCase)]
    public static bool EqualityComparerEquals(object? comparer, object? left, object? right, string tag)
    {
        RuntimeModule.EnsureNotNull(comparer);
        if (JsRuntime.GetBoolean(comparer, "$ordinal")) return StringComparerModule.OrdinalEquals(comparer, left, right);
        return RuntimeModule.ValueEquals(left, right, JsRuntime.GetText(comparer, "$comparison") ?? tag);
    }

    [Jazor(Op.Import, "instance int32 System.Collections.Generic.EqualityComparer<T>::GetHashCode(T)",
        ComparisonType = "T", Compare = ComparisonUse.Hash, Optimize = ScalarRewrite.HashInt32, DifferentialCase = "language:generics/ScalarComparers.cs")]
    [Jazor(Op.Import, "instance int32 System.Collections.Generic.IEqualityComparer<T>::GetHashCode(T)",
        ComparisonType = "T", Compare = ComparisonUse.Hash, DifferentialCase = ComparerCase)]
    public static int EqualityComparerHash(object? comparer, object? value, string tag)
    {
        RuntimeModule.EnsureNotNull(comparer);
        if (JsRuntime.GetBoolean(comparer, "$ordinal")) return StringComparerModule.OrdinalHash(comparer, value);
        return HashCodeModule.ValueHash(value, JsRuntime.GetText(comparer, "$comparison") ?? tag);
    }
}
