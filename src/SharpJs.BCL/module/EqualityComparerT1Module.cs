using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>相等比较器的值比较与散列。装箱调用保留默认工厂登记的实际元素类型。</summary>
[SharpJs.Web.Chunk("bcl/EqualityComparerT1Module.js")]
internal static class EqualityComparerT1Module
{
    private const string ComparerCase = "language:generics/ComparerDispatch.cs";

    private const string ObjectComparerCase = "language:collections/ComparerIdentity.cs";

    /// <summary>非泛型比较首先按引用短路。StringComparer 对非字符串调用原对象槽，默认比较器则检查 T。</summary>
    [Jazor(Op.Import, "instance bool System.Collections.IEqualityComparer::Equals(object, object)", DifferentialCase = ObjectComparerCase)]
    [Jazor(Op.Import, "instance bool System.StringComparer::Equals(object, object)", DifferentialCase = ObjectComparerCase)]
    public static bool ComparerObjectEquals(object? comparer, object? left, object? right)
    {
        RuntimeModule.EnsureNotNull(comparer);
        if (JsRuntime.StrictEquals(left, right)) return true;
        if (JsRuntime.IsNullish(left) || JsRuntime.IsNullish(right)) return false;
        var layout = MetadataModule.Read(comparer);
        if (layout.BuiltinStringComparer)
            return RuntimeModule.IsString(left) && RuntimeModule.IsString(right) ? StringComparerModule.StringEquals(comparer, left, right) :
                RuntimeModule.FieldEquals(left, right, "System.Object");
        var tag = layout.DefaultComparisonType!;
        return RuntimeModule.ValueEquals(ComparerArgument(left, tag), ComparerArgument(right, tag), tag);
    }

    [Jazor(Op.Import, "instance int32 System.Collections.IEqualityComparer::GetHashCode(object)", DifferentialCase = ObjectComparerCase)]
    [Jazor(Op.Import, "instance int32 System.StringComparer::GetHashCode(object)", DifferentialCase = ObjectComparerCase)]
    public static int ComparerObjectHash(object? comparer, object? value)
    {
        RuntimeModule.EnsureNotNull(comparer);
        var layout = MetadataModule.Read(comparer);
        if (layout.BuiltinStringComparer)
            return JsRuntime.IsNullish(value) || RuntimeModule.IsString(value) ? StringComparerModule.StringHash(comparer, value) :
                HashCodeModule.ValueHash(value, "System.Object");
        if (JsRuntime.IsNullish(value)) return 0;
        var tag = layout.DefaultComparisonType!;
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
        var layout = MetadataModule.Read(comparer);
        if (layout.BuiltinStringComparer) return StringComparerModule.StringEquals(comparer, left, right);
        return RuntimeModule.ValueEquals(left, right, layout.DefaultComparisonType ?? tag);
    }

    [Jazor(Op.Import, "instance int32 System.Collections.Generic.EqualityComparer<T>::GetHashCode(T)",
        ComparisonType = "T", Compare = ComparisonUse.Hash, Optimize = ScalarRewrite.HashInt32, DifferentialCase = "language:generics/ScalarComparers.cs")]
    [Jazor(Op.Import, "instance int32 System.Collections.Generic.IEqualityComparer<T>::GetHashCode(T)",
        ComparisonType = "T", Compare = ComparisonUse.Hash, DifferentialCase = ComparerCase)]
    public static int EqualityComparerHash(object? comparer, object? value, string tag)
    {
        RuntimeModule.EnsureNotNull(comparer);
        var layout = MetadataModule.Read(comparer);
        if (layout.BuiltinStringComparer) return StringComparerModule.StringHash(comparer, value);
        return HashCodeModule.ValueHash(value, layout.DefaultComparisonType ?? tag);
    }
}
