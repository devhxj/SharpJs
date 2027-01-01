using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>排序窗口的坐标以键存储为基准。关联元素可能来自另一个起点不同的 Span。</summary>
internal sealed class OrderWindow : IShapeObject
{
    public object Keys { get; set; } = null!;
    public object? Items { get; set; }
    public int Offset { get; set; }
    public bool CopyKeys { get; set; }
    public bool CopyItems { get; set; }
    public object? Comparer { get; set; }
    public string? CompareSlot { get; set; }
    public string? ElementSlot { get; set; }
    public string? ElementType { get; set; }
}

internal static partial class CollectionModule
{
    private static int DefaultCompare(object? left, object? right, string? tag)
    {
        if (JsRuntime.StrictEquals(left, right)) return 0;
        var lt = JsRuntime.TypeOf(left);
        var rt = JsRuntime.TypeOf(right);
        if (!JsRuntime.StrictEquals(lt, rt)) throw new NotSupportedException("Collection values are not comparable.");
        // decimal 的数组原型不能参与 JS 字典序比较。整数符号、NaN 和空值与 Nullable.Compare 共用。
        if (JsRuntime.StrictEquals(lt, "number") || JsRuntime.StrictEquals(lt, "bigint") ||
            JsRuntime.StrictEquals(lt, "string") || JsRuntime.StrictEquals(lt, "boolean") ||
            tag != null && JsRuntime.Equal(tag, DecimalLayout.TypeName))
            return tag == null ? NullableModule.NullableCompare(left, right) : NullableModule.NullableCompareTyped(left, right, tag);
        throw new ArgumentException("At least one object must implement IComparable.");
    }

    private static bool IsDefaultOrder(object? comparer) =>
        JsRuntime.IsNullish(comparer) || MetadataModule.Read(comparer).DefaultComparisonType != null;

    internal static int Compare(object? comparer, object? left, object? right,
        string? tag = null, string? elementSlot = null, string? compareSlot = null)
    {
        if (IsDefaultOrder(comparer))
        {
            // 默认比较器先处理两侧的空值。可空结构体的 CompareTo 接受 T，不能把 null 传入用户槽。
            if (JsRuntime.IsNullish(left) || JsRuntime.IsNullish(right)) return NullableModule.NullableCompare(left, right);
            // GenericArraySortHelper 直接在左操作数的地址上调用 CompareTo，右侧按值传入。
            // IComparer<T>.Compare 与 Comparison<T> 的两个参数才都是值副本。
            if (elementSlot != null && MetadataModule.Method(left, elementSlot) is { } callback)
                return JsRuntime.IntegerValue(JsRuntime.Apply1(callback, left, RuntimeModule.ValueArgument(right)));
            return DefaultCompare(left, right, tag);
        }
        if (IsFunction(comparer)) return JsRuntime.ToInt32(JsRuntime.ToNumber(JsRuntime.Invoke2(comparer,
            RuntimeModule.ValueArgument(left), RuntimeModule.ValueArgument(right))));
        if (compareSlot != null && MetadataModule.Method(comparer, compareSlot) is { } compare)
            return JsRuntime.IntegerValue(JsRuntime.Apply2(compare, comparer,
                RuntimeModule.ValueArgument(left), RuntimeModule.ValueArgument(right)));
        if (MetadataModule.Read(comparer).BuiltinStringComparer)
            return StringComparerModule.Compare(comparer, (string?)left, (string?)right);
        throw new NotSupportedException("Unsupported comparer for collection sort.");
    }

    internal static void SortCollection(object? collection, object? comparer, string? tag = null,
        string? elementSlot = null, string? compareSlot = null)
    {
        var list = RuntimeModule.EnsureNotNull(collection)!;
        SortRange(list, 0, JsRuntime.Length(list), null, 0, comparer, tag, elementSlot, compareSlot);
        // List.Sort 成功后即使元素顺序未变也会使枚举器失效。Array.Sort 不维护列表版本。
        MarkChanged(list);
    }

    /// <summary>数组、列表和 Span 共享原位内省排序。保留比较顺序、重复键的关联项和比较异常前已完成的写入。</summary>
    internal static void SortRange(object keys, int start, int count, object? items, int offset, object? comparer,
        string? tag, string? elementSlot, string? compareSlot)
    {
        if (count < 2) return;
        // 只在进入排序时查一次默认比较器身份，内层循环不再查询弱表。
        if (IsDefaultOrder(comparer)) comparer = null;
        var window = new OrderWindow
        {
            Keys = keys, Items = items, Offset = offset,
            CopyKeys = MetadataModule.Read(keys).CopyElements,
            CopyItems = items != null && MetadataModule.Read(items).CopyElements,
            Comparer = comparer, ElementType = tag, ElementSlot = elementSlot, CompareSlot = compareSlot
        };
        // 默认浮点排序先移出 NaN，关联数组必须应用相同的交换顺序。
        if (comparer == null && tag != null && NumericModule.IsFloatingPoint(tag))
        {
            int first = start;
            for (int i = start; i < start + count; i++)
                if (!JsRuntime.IsSelfEqual(Key(window, i))) Swap(window, first++, i);
            count -= first - start;
            start = first;
        }
        int depth = 0;
        for (int n = count; n > 0; n >>= 1) depth += 2;
        try { IntroSort(window, start, start + count, depth); }
        catch (IndexOutOfRangeException)
        {
            throw new ArgumentException(SRModule.Arg_BogusIComparer(comparer?.ToString() ?? ""));
        }
        catch (Exception error) { throw new InvalidOperationException(FrameworkResources.InvalidOperation_IComparerFailed, error); }
    }

    private static object? Key(OrderWindow window, int index) => ArrayModule.ReadElement(window.Keys, index, false);

    private static object? Item(OrderWindow window, int index) =>
        window.Items == null ? null : ArrayModule.ReadElement(window.Items, index + window.Offset, false);

    private static int Order(OrderWindow window, object? a, object? b) =>
        Compare(window.Comparer, a, b, window.ElementType, window.ElementSlot, window.CompareSlot);

    private static void Put(OrderWindow window, int index, object? key, object? item)
    {
        ArrayModule.WriteElement(window.Keys, index, window.CopyKeys, key);
        if (window.Items != null)
            ArrayModule.WriteElement(window.Items, index + window.Offset, window.CopyItems, item);
    }

    private static void Swap(OrderWindow window, int first, int second)
    {
        // 原位写回会更新已有值对象，保存左侧时必须独立复制。引用元素及已装箱值保留身份。
        var key = RuntimeModule.ValueArgument(Key(window, first));
        var item = RuntimeModule.ValueArgument(Item(window, first));
        Put(window, first, Key(window, second), Item(window, second));
        Put(window, second, key, item);
    }

    private static void OrderPair(OrderWindow window, int a, int b)
    {
        if (Order(window, Key(window, a), Key(window, b)) > 0) Swap(window, a, b);
    }

    private static void IntroSort(OrderWindow window, int start, int end, int depth)
    {
        // CoreLib 的小分区阈值和三点取中顺序可由带副作用的比较器观察。
        while (end - start > 16)
        {
            if (depth-- == 0)
            {
                HeapSort(window, start, end - start);
                return;
            }
            int middle = start + ((end - start - 1) >> 1);
            OrderPair(window, start, middle);
            OrderPair(window, start, end - 1);
            OrderPair(window, middle, end - 1);
            var pivot = RuntimeModule.ValueArgument(Key(window, middle));
            Swap(window, middle, end - 2);
            int left = start, right = end - 2;
            while (left < right)
            {
                // 不一致的比较器可能越过哨兵。必须在读取下一分区或窗口外的元素前失败。
                do { if (++left == end) throw new IndexOutOfRangeException(); }
                while (window.Comparer == null && window.ElementSlot != null ?
                    Order(window, pivot, Key(window, left)) > 0 : Order(window, Key(window, left), pivot) < 0);
                do { if (--right < start) throw new IndexOutOfRangeException(); }
                while (Order(window, pivot, Key(window, right)) < 0);
                if (left < right) Swap(window, left, right);
            }
            if (left != end - 2) Swap(window, left, end - 2);
            IntroSort(window, left + 1, end, depth);
            end = left;
        }
        if (end - start <= 3)
        {
            if (end - start >= 2) OrderPair(window, start, start + 1);
            if (end - start == 3)
            {
                OrderPair(window, start, start + 2);
                OrderPair(window, start + 1, start + 2);
            }
            return;
        }
        for (int i = start + 1; i < end; i++)
        {
            var key = RuntimeModule.ValueArgument(Key(window, i));
            var item = RuntimeModule.ValueArgument(Item(window, i));
            int j = i;
            while (j > start && Order(window, key, Key(window, j - 1)) < 0)
            {
                Put(window, j, Key(window, j - 1), Item(window, j - 1));
                j--;
            }
            Put(window, j, key, item);
        }
    }

    private static void HeapSort(OrderWindow window, int start, int count)
    {
        for (int i = count / 2 - 1; i >= 0; i--) Sift(window, start, i, count);
        while (--count > 0)
        {
            Swap(window, start, start + count);
            Sift(window, start, 0, count);
        }
    }

    private static void Sift(OrderWindow window, int start, int root, int count)
    {
        var key = RuntimeModule.ValueArgument(Key(window, start + root));
        var item = RuntimeModule.ValueArgument(Item(window, start + root));
        while (root < count / 2)
        {
            int child = 2 * root + 1;
            if (child + 1 < count && Order(window, Key(window, start + child), Key(window, start + child + 1)) < 0)
                child++;
            if (Order(window, key, Key(window, start + child)) >= 0) break;
            Put(window, start + root, Key(window, start + child), Item(window, start + child));
            root = child;
        }
        Put(window, start + root, key, item);
    }
}
