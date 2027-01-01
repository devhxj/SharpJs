using SharpJs.BCL.Contracts;
using SharpJs.Web;

namespace SharpJs.BCL;

internal static partial class ListT1Module
{
    [Jazor(Op.Import, "instance int32 System.Collections.Generic.List<T>::get_Capacity()", DifferentialCase = "ListMutations.Capacity")]
    public static int Capacity(object? list) => CollectionModule.ListCapacity(list);

    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::set_Capacity(int32)", DifferentialCase = "ListMutations.Capacity")]
    public static void Capacity(object? list, int value) => CollectionModule.SetListCapacity(list, value);

    [Jazor(Op.Import, "instance int32 System.Collections.Generic.List<T>::EnsureCapacity(int32)", DifferentialCase = "ListMutations.Capacity")]
    public static int EnsureCapacity(object? list, int capacity)
    {
        RuntimeModule.EnsureNotNull(list);
        if (capacity < 0) throw new ArgumentOutOfRangeException("capacity");
        return CollectionModule.GrowList(list, capacity);
    }

    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::TrimExcess()", DifferentialCase = "ListMutations.Capacity")]
    public static void TrimExcess(object? list)
    {
        int count = Count(list);
        if (count < (int)(Capacity(list) * 0.9)) Capacity(list, count);
    }

    [Jazor(Op.Import, "instance int32 System.Collections.Generic.List<T>::IndexOf(T)",
        ComparisonType = "T", Compare = ComparisonUse.Equality, DifferentialCase = "ListMutations.Search")]
    public static int IndexOf(object? list, object? value, string tag) => CollectionModule.CarrierIndexOf(list, value, tag);

    [Jazor(Op.Import, "instance int32 System.Collections.Generic.List<T>::LastIndexOf(T)",
        ComparisonType = "T", Compare = ComparisonUse.Equality, DifferentialCase = "ListMutations.Search")]
    public static int LastIndexOf(object? list, object? value, string tag) => CollectionModule.CarrierIndexOf(list, value, tag, true);

    [Jazor(Op.Import, "instance bool System.Collections.Generic.List<T>::Exists(System.Predicate<T>)", DifferentialCase = "ListMutations.Search")]
    public static bool Exists(object? list, IInvocationCallback? predicate)
        => FindIndex(list, predicate) >= 0;

    [Jazor(Op.Import, "instance int32 System.Collections.Generic.List<T>::FindIndex(System.Predicate<T>)",
        DifferentialCase = "CollectionFactories.Snapshot")]
    public static int FindIndex(object? list, IInvocationCallback? predicate)
    {
        int count = Count(list);
        if (JsRuntime.IsNullish(predicate)) throw new ArgumentNullException("match");
        for (int i = 0; i < count; ++i)
            if (JsRuntime.Truthy(JsRuntime.Invoke1(predicate, RuntimeModule.ValueArgument(JsRuntime.GetIndex(list, i))))) return i;
        return -1;
    }

    [Jazor(Op.Import, "instance int32 System.Collections.Generic.List<T>::BinarySearch(T)",
        ComparisonType = "T", Compare = ComparisonUse.Ordering, DifferentialCase = "ListMutations.Search")]
    public static int BinarySearch(object? list, object? value, string tag, string? elementSlot) =>
        ArrayModule.BinarySearch(list, 0, Count(list), value, null, tag, elementSlot, null);

    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::Reverse()", DifferentialCase = "ListMutations.Ranges")]
    public static void Reverse(Array<object?> list)
    {
        RuntimeModule.EnsureNotNull(list);
        list.Reverse();
        CollectionModule.InvalidateCursors(list);
    }

    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::Sort(System.Collections.Generic.IComparer<T>)",
        ComparisonType = "T", Compare = ComparisonUse.Ordering, Comparer = ComparerUse.Slots, DifferentialCase = "ListMutations.Ranges")]
    public static void SortComparer(object? list, object? comparer, string tag, string? elementSlot, string? compareSlot) =>
        CollectionModule.SortCollection(list, comparer, tag, elementSlot, compareSlot);

    [Jazor(Op.Import, "instance System.Collections.Generic.List<T> System.Collections.Generic.List<T>::GetRange(int32, int32)",
        Context = ImportContext.Sequence, DifferentialCase = "ListMutations.Ranges")]
    public static object GetRange(object? list, int index, int count, string types, object? box)
    {
        int length = Count(list);
        if (index < 0) throw new ArgumentOutOfRangeException("index");
        if (count < 0) throw new ArgumentOutOfRangeException("count");
        if (length - index < count) throw new ArgumentException("Invalid offset and length.");
        var result = WithCapacity(count, types, box);
        for (int i = 0; i < count; i++) result.Push(RuntimeModule.ValueArgument(JsRuntime.GetIndex(list, index + i)));
        return result;
    }

    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::CopyTo(int32, T[], int32, int32)",
        DifferentialCase = "ListMutations.Ranges")]
    public static void CopyRange(object? list, int index, object? array, int arrayIndex, int count)
    {
        if (Count(list) - index < count) throw new ArgumentException("Invalid offset and length.");
        if (JsRuntime.IsNullish(array)) throw new ArgumentNullException("destinationArray");
        if (count < 0) throw new ArgumentOutOfRangeException("length");
        if (index < 0) throw new ArgumentOutOfRangeException("sourceIndex");
        if (arrayIndex < 0) throw new ArgumentOutOfRangeException("destinationIndex");
        if (JsRuntime.Length(array) - arrayIndex < count) throw new ArgumentException("Destination array was not long enough.");
        bool copy = MetadataModule.Read(array).CopyElements;
        bool reference = RuntimeModule.IsReferenceArray(array);
        for (int i = 0; i < count; ++i)
            ArrayModule.WriteCopiedElement(array, arrayIndex + i, copy, reference, JsRuntime.GetIndex(list, index + i));
    }

    /// <summary>已知长度集合只增长一次，自身插入要读取原序列。未知长度按枚举顺序插入，保留异常前的修改。</summary>
    [Jazor(Op.Import, "instance void System.Collections.Generic.List<T>::InsertRange(int32, System.Collections.Generic.IEnumerable<T>)",
        DifferentialCase = "ListMutations.Ranges")]
    public static void InsertRange(object? list, int index, object? collection)
    {
        int length = Count(list);
        if (JsRuntime.IsNullish(collection)) throw new ArgumentNullException("collection");
        if (index < 0 || index > length) throw new ArgumentOutOfRangeException("index");
        if (CollectionModule.IsSequenceCarrier(CollectionModule.UnwrapCollectionView(collection)))
        {
            var values = EnumerableModule.ReadValues(collection);
            CollectionModule.GrowList(list, checked(length + values.Length));
            for (int i = 0; i < values.Length; i++) Insert(list, index + i, values[i]);
            return;
        }
        var cursor = CollectionModule.GetIterator(collection);
        try
        {
            while (true)
            {
                var step = JsRuntime.Next(cursor);
                if (JsRuntime.GetBoolean(step, "done")) return;
                Insert(list, index++, RuntimeModule.ValueArgument(JsRuntime.Get(step, "value")));
            }
        }
        finally { JsRuntime.CloseIterator(cursor); }
    }

    [Jazor(Op.Import, "generic<1> instance System.Collections.Generic.List<U> System.Collections.Generic.List<T>::ConvertAll(System.Converter<T, U>)",
        Context = ImportContext.Sequence, DifferentialCase = "ListMutations.Ranges")]
    public static object ConvertAll(object? list, IInvocationCallback? converter, string types, object? box)
    {
        int length = Count(list);
        if (JsRuntime.IsNullish(converter)) throw new ArgumentNullException("converter");
        var result = WithCapacity(length, types, box);
        for (int i = 0; i < JsRuntime.Length(list); ++i)
            Add(result, RuntimeModule.ValueArgument(JsRuntime.Invoke1(converter, RuntimeModule.ValueArgument(JsRuntime.GetIndex(list, i)))));
        return result;
    }
}
