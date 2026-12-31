using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>System.Collections.Generic.List&lt;T&gt; bindings built over <see cref="SharpJs.Web.Array{T}"/>.</summary>
/// <remarks>
/// JS Array 迭代器允许枚举期间写入。每次成功修改后递增版本，运行时在 MoveNext 时与快照比较。
/// 具体语义由 <see cref="CollectionModule"/> 的载体方法维护，接口模块对同一个载体走同一份实现。
/// </remarks>
[Jazor(Op.Alias, "System.Collections.Generic.List<T>", "Array", Carrier = ValueCarrier.Array)]
[SharpJs.Web.Chunk("bcl/ListT1Module.js")]
internal static class ListT1Module
{
    [Jazor(Op.Import, "instance T[] System.Collections.Generic.List<T>::ToArray()",
        Context = ImportContext.Sequence, DifferentialCase = "language:arrays/SequenceArrays.cs")]
    public static object ToArray(object? list, string type, object factory) => ArrayModule.ListToArray(list, type, factory);

    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::.ctor()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.List<T>::.ctor()",
        Context = ImportContext.Sequence,
        Note = "Backed by JS Array; supports iteration for LINQ.",
        DifferentialCase = "Collections.ListOps")]
    public static SharpJs.Web.Array<object?> Create(string types, object? box)
    {
        var list = new SharpJs.Web.Array<object?>();
        CollectionModule.RegisterListCarrier(list, types, box);
        return list;
    }

    /// <summary>JS Array 的长度就是元素数。容量提示只做范围检查，不能提前创建空项。</summary>
    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::.ctor(int32)",
        Context = ImportContext.Sequence, DifferentialCase = "language:collections/ListRanges.cs")]
    public static Array<object?> WithCapacity(int capacity, string types, object? box)
    {
        if (capacity < 0) throw new ArgumentOutOfRangeException("capacity");
        return Create(types, box);
    }

    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::.ctor(System.Collections.Generic.IEnumerable<T>)",
        Context = ImportContext.Sequence, DifferentialCase = "language:collections/EnumeratorReset.cs")]
    public static SharpJs.Web.Array<object?> FromSource(object? source, string types, object? box) =>
        CollectionModule.MaterializeList(source, types, box, "collection");

    /// <summary>只读视图持续观察原列表，迭代时共享列表的版本。</summary>
    [Jazor(Op.Import, "instance System.Collections.ObjectModel.ReadOnlyCollection<T> System.Collections.Generic.List<T>::AsReadOnly()",
        Context = ImportContext.Sequence, DifferentialCase = "language:collections/EnumeratorReset.cs")]
    public static object? AsReadOnly(object? list, string types, object? box) =>
        CollectionModule.CreateCollectionView(RuntimeModule.EnsureNotNull(list), types, box);

    /// <summary>instance int32 System.Collections.Generic.List&lt;T&gt;::get_Count()</summary>
    [Jazor(Op.Import,
        "instance int32 System.Collections.Generic.List<T>::get_Count()",
        Note = "Returns JS Array length as int32.",
        DifferentialCase = "Collections.ListOps")]
    public static int Count(object? list)
        => CollectionModule.CarrierCount(list);

    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::Add(T)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.List<T>::Add(T)",
        Note = "Appends element to backing JS Array.",
        DifferentialCase = "Collections.ListOps")]
    public static void Add(object? list, object? item)
        => CollectionModule.CarrierAdd(list, item);

    /// <summary>自身追加只读原有长度。其他输入每次推进后才写入，枚举中途抛错时保留已追加的项。</summary>
    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::AddRange(System.Collections.Generic.IEnumerable<T>)",
        DifferentialCase = "language:collections/ListRanges.cs")]
    public static void AddRange(object? list, object? collection)
    {
        RuntimeModule.EnsureNotNull(list);
        if (JsRuntime.IsNullish(collection)) throw new ArgumentNullException("collection");
        if (JsRuntime.StrictEquals(list, collection))
        {
            int count = JsRuntime.Length(list);
            for (int i = 0; i < count; i++)
                Add(list, RuntimeModule.ValueArgument(JsRuntime.GetIndex(list, i)));
            return;
        }
        var cursor = CollectionModule.GetIterator(collection);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return;
                Add(list, RuntimeModule.ValueArgument(JsRuntime.Get(step, "value")));
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    /// <summary>instance T System.Collections.Generic.List&lt;T&gt;::get_Item(int32)</summary>
    [Jazor(Op.Import,
        "instance T System.Collections.Generic.List<T>::get_Item(int32)",
        Note = "Bounds-checked read throwing ArgumentOutOfRangeException.",
        DifferentialCase = "Collections.ListOutOfRange")]
    public static object? GetItem(object? list, int index)
        => CollectionModule.CarrierGetItem(list, index);

    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::set_Item(int32, T)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.List<T>::set_Item(int32, T)",
        Note = "Bounds-checked write throwing ArgumentOutOfRangeException.",
        DifferentialCase = "Collections.ListOps")]
    public static void SetItem(object? list, int index, object? value)
        => CollectionModule.CarrierSetItem(list, index, value);

    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::CopyTo(T[])",
        DifferentialCase = "language:collections/KeyCollectionCopy.cs")]
    public static void Copy(object? list, object? array) => CollectionModule.CarrierCopyTo(list, array, 0);

    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::CopyTo(T[], int32)",
        DifferentialCase = "language:collections/KeyCollectionCopy.cs")]
    public static void CopyAt(object? list, object? array, int index) => CollectionModule.CarrierCopyTo(list, array, index);

    /// <summary>instance bool System.Collections.Generic.List&lt;T&gt;::Contains(T)</summary>
    [Jazor(Op.Import,
        "instance bool System.Collections.Generic.List<T>::Contains(T)", ComparisonType = "T", Compare = ComparisonUse.Equality,
        Note = "Uses the declared element type for default equality.",
        DifferentialCase = "Collections.ListExtras")]
    public static bool Contains(object? list, object? item, string tag)
        => CollectionModule.CarrierContains(list, item, tag);

    /// <summary>按当前列表顺序查找。未命中时返回闭合元素类型的默认值。</summary>
    /// <remarks>谓词接收结构体副本。它可能改写列表，命中后需重新读取该位置，不能直接返回回调参数。</remarks>
    [Jazor(Op.Import, "instance T System.Collections.Generic.List<T>::Find(System.Predicate<T>)",
        Context = ImportContext.ResultDefault, DifferentialCase = "Collections.FindValue")]
    public static object? Find(object? list, IInvocationCallback? predicate, object? fallback, int copy)
    {
        if (JsRuntime.IsNullish(list)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(predicate)) throw new ArgumentNullException("match");
        for (int i = 0; i < JsRuntime.Length(list); ++i)
        {
            var value = JsRuntime.GetIndex(list, i);
            if (JsRuntime.Truthy(JsRuntime.Invoke1(predicate, copy == 0 ? value : RuntimeModule.Clone(value))))
                return JsRuntime.GetIndex(list, i);
        }
        return fallback;
    }

    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::RemoveAt(int32)</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.List<T>::RemoveAt(int32)",
        Note = "Bounds-checked removal throwing ArgumentOutOfRangeException.",
        DifferentialCase = "Collections.ListExtras")]
    public static void RemoveAt(object? list, int index)
        => CollectionModule.CarrierRemoveAt(list, index);

    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::Clear()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.List<T>::Clear()",
        Note = "Clears backing JS Array in place.",
        DifferentialCase = "Collections.ListExtras")]
    public static void Clear(object? list)
        => CollectionModule.CarrierClear(list);

    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::Sort()",
        DifferentialCase = "language:collections/ListSort.cs")]
    public static void Sort(object? list)
        => CollectionModule.SortCollection(list, null);
}
