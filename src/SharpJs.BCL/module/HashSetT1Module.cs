using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>HashSet 与字典共享键索引、槽位复用和枚举版本规则。</summary>
/// <remarks>键规范化与比较由 <see cref="KeyCollectionModule"/> 的载体方法维护，接口模块对同一个载体走同一份实现。</remarks>
[Jazor(Op.Allowed, "System.Collections.Generic.HashSet<T>", Carrier = ValueCarrier.Iterable)]
[Jazor(Op.Allowed, "System.Collections.Generic.HashSet`1/AlternateLookup<T, TAlternate>")]
[SharpJs.Web.Chunk("bcl/HashSetT1Module.js")]
internal static class HashSetT1Module
{
    private const string CopyCase = "language:collections/KeyCollectionCopy.cs";
    private const string CapacityCase = "language:collections/KeyCapacity.cs";

    [Jazor(Op.Import, "generic<1> instance System.Collections.Generic.HashSet`1/AlternateLookup<string, System.ReadOnlySpan<char>> System.Collections.Generic.HashSet<string>::GetAlternateLookup()",
        DifferentialCase = "CollectionFactories.Alternate")]
    public static object Alternate(object? set) => KeyCollectionModule.CharacterLookup(set);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.HashSet`1/AlternateLookup<string, System.ReadOnlySpan<char>>::Contains(System.ReadOnlySpan<char>)",
        DifferentialCase = "CollectionFactories.Alternate")]
    public static bool AlternateContains(object? lookup, object? key) =>
        Contains(RuntimeModule.Deref(lookup), SpanModule.SpanToString(key), RuntimeModule.StringTypeName);

    [Jazor(Op.Import, "instance void System.Collections.Generic.HashSet<T>::.ctor(int32)",
        Context = ImportContext.Sequence, DifferentialCase = CapacityCase)]
    public static object WithCapacity(int capacity, string types, object? box) =>
        KeyCollectionModule.ReserveKeys(Create(types, box), capacity);

    [Jazor(Op.Import, "instance void System.Collections.Generic.HashSet<T>::.ctor(int32, System.Collections.Generic.IEqualityComparer<T>)",
        Context = ImportContext.Sequence, ComparisonType = "T", Comparer = ComparerUse.Slots, DifferentialCase = CapacityCase)]
    public static object WithCapacityAndComparer(int capacity, object? comparer, string types, object? box, string? equals, string? hash) =>
        KeyCollectionModule.ReserveKeys(WithComparer(comparer, types, box, equals, hash), capacity);

    [Jazor(Op.Import, "instance System.Collections.Generic.IEqualityComparer<T> System.Collections.Generic.HashSet<T>::get_Comparer()",
        FactoryType = typeof(EqualityComparer<>), DifferentialCase = "language:collections/ComparerIdentity.cs")]
    public static object Comparer(object? set, string types, string element) => KeyCollectionModule.KeyComparer(set, types, element);

    /// <summary>instance void System.Collections.Generic.HashSet&lt;T&gt;::.ctor()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.HashSet<T>::.ctor()",
        Context = ImportContext.Sequence, DifferentialCase = "Collections.HashSetOps")]
    public static object Create(string types, object? box) => KeyCollectionModule.CreateKeyCollection(false, types, box);

    /// <summary>instance void System.Collections.Generic.HashSet&lt;T&gt;::.ctor(System.Collections.Generic.IEqualityComparer&lt;T&gt;)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.HashSet<T>::.ctor(System.Collections.Generic.IEqualityComparer<T>)",
        Context = ImportContext.Sequence, ComparisonType = "T", Comparer = ComparerUse.Slots, DifferentialCase = "language:collections/CustomComparers.cs")]
    public static object WithComparer(object? comparer, string types, object? box, string? equals, string? hash)
    {
        var set = Create(types, box);
        KeyCollectionModule.AttachKeyComparer(set, comparer, equals, hash);
        return set;
    }

    [Jazor(Op.Import, "instance void System.Collections.Generic.HashSet<T>::.ctor(System.Collections.Generic.IEnumerable<T>)",
        Context = ImportContext.Sequence, ComparisonType = "T", Compare = ComparisonUse.Key, DifferentialCase = CopyCase)]
    public static object FromSource(object? source, string types, object? box, string tag) =>
        KeyCollectionModule.PopulateSet(Create(types, box), source, tag);

    [Jazor(Op.Import, "instance void System.Collections.Generic.HashSet<T>::.ctor(System.Collections.Generic.IEnumerable<T>, System.Collections.Generic.IEqualityComparer<T>)",
        Context = ImportContext.Sequence, ComparisonType = "T", Compare = ComparisonUse.Key, Comparer = ComparerUse.WithDefault, DifferentialCase = CopyCase)]
    public static object FromSourceWithComparer(object? source, object? comparer, string types, object? box, string tag,
        string? equals, string? hash, string defaults) =>
        KeyCollectionModule.PopulateSet(WithComparer(comparer, types, box, equals, hash), source, tag, defaults);

    [Jazor(Op.Import, "instance void System.Collections.Generic.HashSet<T>::CopyTo(T[])", DifferentialCase = CopyCase)]
    public static void Copy(object? set, object? array) => CopyAt(set, array, 0);

    [Jazor(Op.Import, "instance void System.Collections.Generic.HashSet<T>::CopyTo(T[], int32)", DifferentialCase = CopyCase)]
    public static void CopyAt(object? set, object? array, int index) =>
        KeyCollectionModule.CopyKeyEntries(set, array, index, CollectionModule.CarrierCount(set));

    [Jazor(Op.Import, "instance void System.Collections.Generic.HashSet<T>::CopyTo(T[], int32, int32)", DifferentialCase = CopyCase)]
    public static void CopyCount(object? set, object? array, int index, int count) =>
        KeyCollectionModule.CopyKeyEntries(set, array, index, count);

    /// <summary>instance bool System.Collections.Generic.HashSet&lt;T&gt;::Add(T)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.HashSet<T>::Add(T)", ComparisonType = "T", Compare = ComparisonUse.Key,
        DifferentialCase = "Collections.HashSetOps")]
    public static bool Add(object? set, object? item, string tag)
        => CollectionModule.CarrierSetAdd(set, item, tag);

    /// <summary>instance bool System.Collections.Generic.HashSet&lt;T&gt;::Contains(T)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.HashSet<T>::Contains(T)", ComparisonType = "T", Compare = ComparisonUse.Key,
        DifferentialCase = "Collections.HashSetOps")]
    public static bool Contains(object? set, object? item, string tag)
        => CollectionModule.CarrierSetContains(set, item, tag);

    /// <summary>instance bool System.Collections.Generic.HashSet&lt;T&gt;::Remove(T)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.HashSet<T>::Remove(T)", ComparisonType = "T", Compare = ComparisonUse.Key,
        Note = "Returns true if element existed and was removed.",
        DifferentialCase = "Collections.HashSetOps")]
    public static bool Remove(object? set, object? item, string tag)
        => CollectionModule.CarrierSetRemove(set, item, tag);

    /// <summary>按有效槽位遍历。谓词可能先删除当前元素，只有随后实际删除成功时才计数。</summary>
    [Jazor(Op.Import, "instance int32 System.Collections.Generic.HashSet<T>::RemoveWhere(System.Predicate<T>)",
        ComparisonType = "T", Compare = ComparisonUse.Key, DifferentialCase = "KeyOperations.Filter")]
    public static int RemoveWhere(object? set, IInvocationCallback? match, string tag)
    {
        if (set is null) throw new NullReferenceException();
        if (match is null) throw new ArgumentNullException("match");
        int removed = 0;
        for (int i = KeyCollectionModule.NextKeyIndex(set, 0); i >= 0; i = KeyCollectionModule.NextKeyIndex(set, i + 1))
        {
            var item = RuntimeModule.ValueArgument(JsRuntime.GetIndex(JsRuntime.Get(set, "$keys"), i));
            if (JsRuntime.Truthy(JsRuntime.Invoke1(match, RuntimeModule.ValueArgument(item))) && Remove(set, item, tag))
                removed++;
        }
        return removed;
    }

    /// <summary>instance int32 System.Collections.Generic.HashSet&lt;T&gt;::get_Count()</summary>
    [Jazor(Op.Import,
        "instance int32 System.Collections.Generic.HashSet<T>::get_Count()",
        DifferentialCase = "Collections.HashSetOps")]
    public static int Count(object? set)
        => CollectionModule.CarrierCount(set);

    /// <summary>instance void System.Collections.Generic.HashSet&lt;T&gt;::Clear()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.HashSet<T>::Clear()",
        DifferentialCase = "Collections.HashSetOps")]
    public static void Clear(object? set)
        => CollectionModule.CarrierSetClear(set);
}
