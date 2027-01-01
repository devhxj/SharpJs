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
internal static partial class ListT1Module
{
    [Jazor(Op.Import, "instance T[] System.Collections.Generic.List<T>::ToArray()",
        Context = ImportContext.Sequence, DifferentialCase = "language:arrays/SequenceArrays.cs")]
    public static object ToArray(object? list, string type, object factory) => ArrayModule.ListToArray(list, type, factory);

    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::.ctor()</summary>
    [Jazor(Op.Import, RuntimeOp.ListCreate,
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

    /// <summary>容量与底层 JS Array 长度分开保存，不能提前创建空项。</summary>
    [Jazor(Op.Import, RuntimeOp.ListWithCapacity, "instance void System.Collections.Generic.List<T>::.ctor(int32)",
        Context = ImportContext.Sequence, DifferentialCase = "language:collections/ListRanges.cs")]
    public static Array<object?> WithCapacity(int capacity, string types, object? box)
    {
        if (capacity < 0) throw new ArgumentOutOfRangeException("capacity");
        var list = Create(types, box);
        CollectionModule.SetListCapacity(list, capacity);
        return list;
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
    [Jazor(Op.Import, RuntimeOp.ListCount,
        "instance int32 System.Collections.Generic.List<T>::get_Count()",
        Note = "Returns JS Array length as int32.",
        DifferentialCase = "Collections.ListOps")]
    public static int Count(object? list)
        => CollectionModule.CarrierCount(list);

    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::Add(T)</summary>
    [Jazor(Op.Import, RuntimeOp.ListAdd,
        "instance void System.Collections.Generic.List<T>::Add(T)",
        Note = "Appends element to backing JS Array.",
        DifferentialCase = "Collections.ListOps")]
    public static void Add(object? list, object? item)
        => CollectionModule.CarrierAdd(list, item);

    /// <summary>窗口按原始长度读取并一次扩容。空输入不使已有枚举器失效。</summary>
    [Jazor(Op.Import, "generic<1> void System.Collections.Generic.CollectionExtensions::AddRange(System.Collections.Generic.List<T>, System.ReadOnlySpan<T>)",
        DifferentialCase = "ArrayOrdering.Append")]
    public static void AppendSpan(object? list, object? span)
    {
        if (list == null) throw new ArgumentNullException("list");
        var window = RuntimeModule.Deref(span);
        int length = SpanModule.GetSpanLength(window);
        if (length == 0) return;
        CollectionModule.GrowList(list, checked(JsRuntime.Length(list) + length));
        var array = JsRuntime.Get(window, "$arr");
        int start = JsRuntime.GetInt32(window, "$start");
        bool text = JsRuntime.GetBoolean(window, "$str");
        for (int i = 0; i < length; i++)
            JsRuntime.Push(list, RuntimeModule.ValueArgument(ArrayModule.ReadElement(array, start + i, text)));
        CollectionModule.InvalidateCursors(list);
    }

    /// <summary>自身追加只读原有长度。其他输入每次推进后才写入，枚举中途抛错时保留已追加的项。</summary>
    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::AddRange(System.Collections.Generic.IEnumerable<T>)",
        DifferentialCase = "language:collections/ListRanges.cs")]
    public static void AddRange(object? list, object? collection)
    {
        RuntimeModule.EnsureNotNull(list);
        if (JsRuntime.IsNullish(collection)) throw new ArgumentNullException("collection");
        var source = CollectionModule.UnwrapCollectionView(collection);
        if (CollectionModule.IsSequenceCarrier(source) || CollectionModule.IsBuffer(source) ||
            CollectionModule.IsSetCarrier(source) || CollectionModule.IsDictionaryCarrier(source))
            CollectionModule.GrowList(list, checked(JsRuntime.Length(list) + CollectionModule.CarrierCount(source)));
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
    [Jazor(Op.Import, RuntimeOp.ListItem,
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

    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::RemoveRange(int32, int32)",
        DifferentialCase = "ListMutations.Edit")]
    public static void RemoveRange(object? list, int index, int count)
        => CollectionModule.CarrierRemoveRange(list, index, count);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.List<T>::Remove(T)", ComparisonType = "T",
        Compare = ComparisonUse.Equality, DifferentialCase = "ListMutations.Edit")]
    public static bool Remove(object? list, object? value, string tag)
        => CollectionModule.CarrierRemove(list, value, tag);

    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::Insert(int32, T)",
        DifferentialCase = "ListMutations.Edit")]
    public static void Insert(object? list, int index, object? value)
        => CollectionModule.CarrierInsert(list, index, value);

    /// <summary>按从左到右的顺序就地紧缩。回调只拿到值副本，抛出时保留已经完成的移动。</summary>
    [Jazor(Op.Import, "instance int32 System.Collections.Generic.List<T>::RemoveAll(System.Predicate<T>)",
        DifferentialCase = "ListMutations.Predicate")]
    public static int RemoveAll(object? list, IInvocationCallback? predicate)
    {
        if (JsRuntime.IsNullish(list)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(predicate)) throw new ArgumentNullException("match");
        int write = 0;
        for (int read = 0; read < JsRuntime.Length(list); ++read)
        {
            var value = RuntimeModule.ValueArgument(JsRuntime.GetIndex(list, read));
            if (JsRuntime.Truthy(JsRuntime.Invoke1(predicate, value))) continue;
            if (read != write) JsRuntime.SetIndex(list, write, JsRuntime.GetIndex(list, read));
            write++;
        }
        int removed = JsRuntime.Length(list) - write;
        CollectionModule.CarrierRemoveRange(list, write, removed);
        return removed;
    }

    /// <summary>instance void System.Collections.Generic.List&lt;T&gt;::Clear()</summary>
    [Jazor(Op.Import,
        "instance void System.Collections.Generic.List<T>::Clear()",
        Note = "Clears backing JS Array in place.",
        DifferentialCase = "Collections.ListExtras")]
    public static void Clear(object? list)
        => CollectionModule.CarrierClear(list);

    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::Sort()",
        ComparisonType = "T", Compare = ComparisonUse.Ordering, DifferentialCase = "language:collections/ListSort.cs")]
    public static void Sort(object? list, string tag, string? elementSlot)
        => CollectionModule.SortCollection(list, null, tag, elementSlot);

    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::Sort(System.Comparison<T>)",
        DifferentialCase = "ListMutations.Order")]
    public static void SortWith(object? list, IInvocationCallback? comparison)
    {
        if (JsRuntime.IsNullish(list)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(comparison)) throw new ArgumentNullException("comparison");
        CollectionModule.SortCollection(list, comparison);
    }
}
