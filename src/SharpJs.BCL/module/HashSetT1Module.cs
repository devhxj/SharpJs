using SharpJs.BCL.Contracts;

namespace SharpJs.BCL;

/// <summary>HashSet 与字典共享键索引、槽位复用和枚举版本规则。</summary>
/// <remarks>键规范化与比较由 <see cref="KeyCollectionModule"/> 的载体方法维护，接口模块对同一个载体走同一份实现。</remarks>
[Jazor(Op.Allowed, "System.Collections.Generic.HashSet<T>")]
[SharpJs.Web.ESModule("bcl/HashSetT1Module.js")]
internal static class HashSetT1Module
{
    private const string CopyCase = "language:collections/KeyCollectionCopy.cs";
    private const string CapacityCase = "language:collections/KeyCapacity.cs";

    [Jazor(Op.Import, "instance void System.Collections.Generic.HashSet<T>::.ctor(int32)",
        PassSequenceType = true, DifferentialCase = CapacityCase)]
    public static object WithCapacity(int capacity, string types, object? box) =>
        KeyCollectionModule.ReserveKeys(Create(types, box), capacity);

    [Jazor(Op.Import, "instance void System.Collections.Generic.HashSet<T>::.ctor(int32, System.Collections.Generic.IEqualityComparer<T>)",
        PassSequenceType = true, PassComparerSlots = "T", DifferentialCase = CapacityCase)]
    public static object WithCapacityAndComparer(int capacity, object? comparer, string types, object? box, string? equals, string? hash) =>
        KeyCollectionModule.ReserveKeys(WithComparer(comparer, types, box, equals, hash), capacity);

    [Jazor(Op.Import, "instance System.Collections.Generic.IEqualityComparer<T> System.Collections.Generic.HashSet<T>::get_Comparer()",
        PassResultType = typeof(EqualityComparer<>), DifferentialCase = "language:collections/ComparerIdentity.cs")]
    public static object Comparer(object? set, string types, string element) => KeyCollectionModule.KeyComparer(set, types, element);

    /// <summary>instance void System.Collections.Generic.HashSet&lt;T&gt;::.ctor()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.HashSet<T>::.ctor()",
        PassSequenceType = true, DifferentialCase = "Collections.HashSetOps")]
    public static object Create(string types, object? box) => KeyCollectionModule.CreateKeyCollection(false, types, box);

    /// <summary>instance void System.Collections.Generic.HashSet&lt;T&gt;::.ctor(System.Collections.Generic.IEqualityComparer&lt;T&gt;)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.HashSet<T>::.ctor(System.Collections.Generic.IEqualityComparer<T>)",
        PassSequenceType = true, PassComparerSlots = "T", DifferentialCase = "language:collections/CustomComparers.cs")]
    public static object WithComparer(object? comparer, string types, object? box, string? equals, string? hash)
    {
        var set = Create(types, box);
        KeyCollectionModule.AttachKeyComparer(set, comparer, equals, hash);
        return set;
    }

    [Jazor(Op.Import, "instance void System.Collections.Generic.HashSet<T>::.ctor(System.Collections.Generic.IEnumerable<T>)",
        PassSequenceType = true, PassKeyType = "T", DifferentialCase = CopyCase)]
    public static object FromSource(object? source, string types, object? box, string tag) =>
        KeyCollectionModule.PopulateSet(Create(types, box), source, tag);

    [Jazor(Op.Import, "instance void System.Collections.Generic.HashSet<T>::.ctor(System.Collections.Generic.IEnumerable<T>, System.Collections.Generic.IEqualityComparer<T>)",
        PassSequenceType = true, PassKeyType = "T", PassComparerSlots = "T", PassComparerDefault = true, DifferentialCase = CopyCase)]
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
        "instance bool System.Collections.Generic.HashSet<T>::Add(T)", PassKeyType = "T",
        DifferentialCase = "Collections.HashSetOps")]
    public static bool Add(object? set, object? item, string tag)
        => CollectionModule.CarrierSetAdd(set, item, tag);

    /// <summary>instance bool System.Collections.Generic.HashSet&lt;T&gt;::Contains(T)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.HashSet<T>::Contains(T)", PassKeyType = "T",
        DifferentialCase = "Collections.HashSetOps")]
    public static bool Contains(object? set, object? item, string tag)
        => CollectionModule.CarrierSetContains(set, item, tag);

    /// <summary>instance bool System.Collections.Generic.HashSet&lt;T&gt;::Remove(T)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.HashSet<T>::Remove(T)", PassKeyType = "T",
        Note = "Returns true if element existed and was removed.",
        DifferentialCase = "Collections.HashSetOps")]
    public static bool Remove(object? set, object? item, string tag)
        => CollectionModule.CarrierSetRemove(set, item, tag);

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
