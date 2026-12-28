using SharpJs.Web;

namespace SharpJs.Runtime;

/// <summary>
/// 集合载体的身份判定与可变序列语义。List&lt;T&gt;、HashSet&lt;T&gt;、只读包装和接口模块共用，同一操作只有一处定义。
/// </summary>
/// <remarks>
/// List&lt;T&gt; 与 T[] 都以 JS Array 为载体（基元元素为 TypedArray），外形无法区分。只有 List 的构造点与 ToList
/// 会登记，数组从不按外形推断为列表。只读包装是带 <c>$view</c> 属性的对象，<c>$items</c> 保存被包装的载体。
/// </remarks>
public static partial class RuntimeModule
{
    private const string CollectionView = "System.Collections.ObjectModel.ReadOnlyCollection";
    private const string DictionaryView = "System.Collections.ObjectModel.ReadOnlyDictionary";
    private static object? _listCarriers;

    /// <summary>一次登记列表身份、闭合类型、元素的可赋值类型和初始版本。</summary>
    /// <remarks>空列表也需要完整的元素类型。不能通过检查首项推断，尤其是非泛型枚举需要按原类型装箱。</remarks>
    public static void RegisterListCarrier(object? list, string type, string elements)
    {
        if (_listCarriers is null) _listCarriers = JsRuntime.NewWeakSet();
        JsRuntime.SetAdd(_listCarriers!, list);
        JsRuntime.Set(list, "$type", type);
        JsRuntime.Set(list, "$listTypes", JsRuntime.SplitTags(elements));
        JsRuntime.SetInt32(list, JsRuntime.ListVersion, 0);
    }

    public static bool IsListCarrier(object? value)
    {
        var carriers = _listCarriers;
        return carriers is not null && JsRuntime.HasKey(carriers, value);
    }

    /// <summary>T[] 的载体：JS Array 或 TypedArray，且不是已登记的列表。</summary>
    public static bool IsArrayCarrier(object? value) => !IsListCarrier(value) && IsSequenceCarrier(value);

    /// <summary>序列载体：列表或数组。只读包装不是序列，要先经 <see cref="UnwrapCollectionView"/> 取出被包装的载体。</summary>
    public static bool IsSequenceCarrier(object? value) => JsRuntime.IsArray(value) || JsRuntime.IsArrayView(value);

    /// <summary>Dictionary&lt;K, V&gt; 的载体由运行时创建，带 <c>$kind</c> 标记。调用方须先排除 null。</summary>
    public static bool IsDictionaryCarrier(object? value) =>
        JsRuntime.IsNotNullish(value) && JsRuntime.Equal(JsRuntime.GetText(value, "$kind"), "Dictionary");

    public static bool IsSetCarrier(object? value) => JsRuntime.IsSet(value);

    public static bool IsCollectionView(object? value) =>
        JsRuntime.IsNotNullish(value) && JsRuntime.Equal(JsRuntime.GetText(value, "$view"), CollectionView);

    public static bool IsDictionaryView(object? value) =>
        JsRuntime.IsNotNullish(value) && JsRuntime.Equal(JsRuntime.GetText(value, "$view"), DictionaryView);

    /// <summary>只读集合包装上的读操作落到被包装的载体；其他接收者原样返回。</summary>
    public static object? UnwrapCollectionView(object? value) =>
        IsCollectionView(value) ? JsRuntime.Get(value, "$items") : value;

    /// <summary>只读字典包装上的读操作落到被包装的字典；其他接收者原样返回。</summary>
    public static object? UnwrapDictionaryView(object? value) =>
        IsDictionaryView(value) ? JsRuntime.Get(value, "$items") : value;

    /// <summary>解开任意一种只读包装，供同时面向集合与字典接口的成员（如 Count）使用。</summary>
    public static object? UnwrapView(object? value)
    {
        if (IsCollectionView(value) || IsDictionaryView(value)) return JsRuntime.Get(value, "$items");
        return value;
    }

    /// <summary>创建只读集合包装。它保持对 <paramref name="source"/> 的实时观察，并带可枚举协议。</summary>
    public static object? CreateCollectionView(object? source) => CreateView(CollectionView, source);

    /// <summary>创建只读字典包装。</summary>
    public static object? CreateDictionaryView(object? source) => CreateView(DictionaryView, source);

    private static object? CreateView(string kind, object? source)
    {
        var view = JsRuntime.NewObject();
        JsRuntime.Set(view, "$view", kind);
        JsRuntime.Set(view, "$items", source);
        // 包装不是数组，枚举时每次取被包装载体的一个新迭代器。
        JsRuntime.SetIterator(view, JsRuntime.BindReceiver(new Func<object?, object?>(OpenViewCursor), view));
        return view;
    }

    private static object? OpenViewCursor(object? view) => JsRuntime.Iterator(JsRuntime.Get(view, "$items"));

    /// <summary>
    /// 要求接收者是可变列表。null、只读包装和数组分别对应 CLR 的三种失败：空引用、只读、定长。
    /// </summary>
    public static void RequireListCarrier(object? value)
    {
        if (JsRuntime.IsNullish(value)) throw new NullReferenceException();
        if (IsListCarrier(value)) return;
        if (IsCollectionView(value)) throw new NotSupportedException("Collection is read-only.");
        if (IsSequenceCarrier(value)) throw new NotSupportedException("Collection has a fixed size.");
        throw new NotSupportedException("Collection is not a mutable list.");
    }

    /// <summary>只读集合同步失败。调用方在读取被包装的载体之前检查。</summary>
    public static void RequireWritableCollectionView(object? value)
    {
        if (JsRuntime.IsNullish(value)) throw new NullReferenceException();
        if (IsCollectionView(value)) throw new NotSupportedException("Collection is read-only.");
    }

    /// <summary>只读字典的写入统一失败。</summary>
    public static void RequireWritableDictionaryView(object? value)
    {
        if (JsRuntime.IsNullish(value)) throw new NullReferenceException();
        if (IsDictionaryView(value)) throw new NotSupportedException("Collection is read-only.");
    }

    // ---- 可变列表与数组的读写。List<T> 模块与接口模块共用，保证两处的边界检查和版本递增一致 ----

    /// <summary>修改已登记的列表后递增版本，使进行中的枚举在下次 MoveNext 时失效。</summary>
    private static void MarkChanged(object? list)
    {
        if (!IsListCarrier(list)) return;
        JsRuntime.SetInt32(list, JsRuntime.ListVersion,
            JsRuntime.IntegerValue(JsRuntime.Get(list, JsRuntime.ListVersion)) + 1);
    }

    /// <summary>读取序列元素，越界时抛出 <see cref="ArgumentOutOfRangeException"/>。</summary>
    public static object? CarrierGetItem(object? sequence, int index)
    {
        if (JsRuntime.IsNullish(sequence)) throw new NullReferenceException();
        if (index < 0 || index >= JsRuntime.Length(sequence)) throw new ArgumentOutOfRangeException("index");
        return JsRuntime.GetIndex(sequence, index);
    }

    /// <summary>写入序列元素，越界时抛出 <see cref="ArgumentOutOfRangeException"/>。</summary>
    public static void CarrierSetItem(object? sequence, int index, object? value)
    {
        if (JsRuntime.IsNullish(sequence)) throw new NullReferenceException();
        if (index < 0 || index >= JsRuntime.Length(sequence)) throw new ArgumentOutOfRangeException("index");
        JsRuntime.SetIndex(sequence, index, value);
        MarkChanged(sequence);
    }

    public static void CarrierAdd(object? list, object? item)
    {
        RequireListCarrier(list);
        JsRuntime.Push(list, item);
        MarkChanged(list);
    }

    /// <summary>按闭合元素类型比较。引用数组通过非泛型 Array.IndexOf 调用对象重写，列表使用默认比较器。</summary>
    public static bool CarrierContains(object? sequence, object? item, string tag) =>
        CarrierIndexOf(sequence, item, tag) >= 0;

    public static int CarrierIndexOf(object? sequence, object? item, string tag)
    {
        if (JsRuntime.IsNullish(sequence)) throw new NullReferenceException();
        bool objects = JsRuntime.GetBoolean(sequence, "$isRefArray");
        for (int i = 0; i < JsRuntime.Length(sequence); i++)
        {
            var value = JsRuntime.GetIndex(sequence, i);
            // Array.IndexOf 对 null 直接找空槽，不会执行元素的 Equals(null)。
            if (JsRuntime.IsNullish(item) ? JsRuntime.IsNullish(value) :
                objects ? FieldEquals(value, item, tag) : ValueEquals(value, item, tag)) return i;
        }
        return -1;
    }

    /// <summary>只删除第一个匹配项，与 List&lt;T&gt;.Remove 一致。</summary>
    public static bool CarrierRemove(object? list, object? item, string tag)
    {
        RequireListCarrier(list);
        var index = CarrierIndexOf(list, item, tag);
        if (index < 0) return false;
        JsRuntime.SpliceRemove(list, index, 1);
        MarkChanged(list);
        return true;
    }

    public static void CarrierRemoveAt(object? list, int index)
    {
        RequireListCarrier(list);
        if (index < 0 || index >= JsRuntime.Length(list)) throw new ArgumentOutOfRangeException("index");
        JsRuntime.SpliceRemove(list, index, 1);
        MarkChanged(list);
    }

    /// <summary>插入允许等于 Count 的下标，与 List&lt;T&gt;.Insert 一致。</summary>
    public static void CarrierInsert(object? list, int index, object? item)
    {
        RequireListCarrier(list);
        if (index < 0 || index > JsRuntime.Length(list)) throw new ArgumentOutOfRangeException("index");
        JsRuntime.SpliceInsert(list, index, item);
        MarkChanged(list);
    }

    public static void CarrierClear(object? list)
    {
        RequireListCarrier(list);
        JsRuntime.Truncate(list);
        MarkChanged(list);
    }

    /// <summary>把序列复制到目标数组。下标越界与空间不足对应 CLR 的两种参数异常。</summary>
    public static void CarrierCopyTo(object? sequence, object? array, int arrayIndex)
    {
        if (JsRuntime.IsNullish(sequence)) throw new NullReferenceException();
        if (array is null) throw new ArgumentNullException("array");
        if (arrayIndex < 0 || arrayIndex > JsRuntime.Length(array)) throw new ArgumentOutOfRangeException("arrayIndex");
        if (arrayIndex + JsRuntime.Length(sequence) > JsRuntime.Length(array))
            throw new ArgumentException("Not enough space is available in the destination array.", "arrayIndex");
        for (var i = 0; i < JsRuntime.Length(sequence); i++)
            JsRuntime.SetIndex(array, arrayIndex + i, JsRuntime.GetIndex(sequence, i));
    }

    /// <summary>ICollection&lt;T&gt;.Count 在各类载体上的取值：字典和集合不是序列，按各自的存储计数。</summary>
    /// <remarks>调用方须先解开只读包装。</remarks>
    public static int CarrierCount(object? collection)
    {
        if (JsRuntime.IsNullish(collection)) throw new NullReferenceException();
        return IsDictionaryCarrier(collection) ? GetDictionaryCount(collection) :
            IsSetCarrier(collection) ? JsRuntime.SetSize(collection) : JsRuntime.Length(collection);
    }

    /// <summary>
    /// ICollection&lt;T&gt;.IsReadOnly 的载体答案。只读包装、Dictionary 与 T[] 为真（T[] 的 IsReadOnly 为真，
    /// 但索引赋值仍然合法）；List&lt;T&gt; 与 HashSet&lt;T&gt; 为假。
    /// </summary>
    public static bool CarrierIsReadOnly(object? collection)
    {
        if (JsRuntime.IsNullish(collection)) throw new NullReferenceException();
        var target = UnwrapView(collection);
        if (IsCollectionView(collection) || IsDictionaryCarrier(target)) return true;
        if (IsListCarrier(target) || IsSetCarrier(target)) return false;
        if (IsSequenceCarrier(target)) return true;
        return false;
    }

    // 原生 Set 保留枚举时可观察的原键。只有需要规范化或按对象语义比较的键才建立索引。
    private static bool NeedsSetIndex(object? set, object? item) =>
        JsRuntime.IsNotNullish(JsRuntime.Get(set, JsRuntime.KeyNormalizer)) || NeedsKeyHash(item);

    public static bool CarrierSetContains(object? set, object? item, string tag)
    {
        if (JsRuntime.IsNullish(set)) throw new NullReferenceException();
        return NeedsSetIndex(set, item) ? KeySlot(set, item, tag, false, false) >= 0 : JsRuntime.HasKey(set, item);
    }

    public static bool CarrierSetAdd(object? set, object? item, string tag)
    {
        RequireSetCarrier(set);
        if (NeedsSetIndex(set, item) ? KeySlot(set, item, tag, true, false) >= 0 : JsRuntime.HasKey(set, item)) return false;
        JsRuntime.SetAdd(set, item);
        return true;
    }

    public static bool CarrierSetRemove(object? set, object? item, string tag)
    {
        RequireSetCarrier(set);
        if (!NeedsSetIndex(set, item)) return JsRuntime.SetDelete(set, item);
        int index = KeySlot(set, item, tag, false, true);
        if (index < 0) return false;
        var keys = JsRuntime.Get(set, "$keys");
        var original = JsRuntime.GetIndex(keys, index);
        JsRuntime.SetIndex(keys, index, null);
        return JsRuntime.SetDelete(set, original);
    }

    public static void CarrierSetClear(object? set)
    {
        RequireSetCarrier(set);
        JsRuntime.SetClear(set);
        if (JsRuntime.KeyBuckets(set) != null) ResetKeyIndex(set);
    }

    /// <summary>要求接收者是 Set 载体。HashSet&lt;T&gt; 没有只读包装，其他载体一律是不受支持的集合。</summary>
    private static void RequireSetCarrier(object? value)
    {
        if (JsRuntime.IsNullish(value)) throw new NullReferenceException();
        if (!IsSetCarrier(value)) throw new NotSupportedException("Collection is not a set.");
    }

    // ---- 接口成员的载体入口：先解开只读包装，再走上面的共享语义 ----

    public static int InterfaceCollectionCount(object? self) => CarrierCount(UnwrapView(self));

    public static bool InterfaceCollectionIsReadOnly(object? self) => CarrierIsReadOnly(self);

    public static bool InterfaceCollectionContains(object? self, object? item, string tag)
    {
        if (JsRuntime.IsNullish(self)) throw new NullReferenceException();
        if (IsSetCarrier(self)) return CarrierSetContains(self, item, tag);
        return CarrierContains(UnwrapView(self), item, tag);
    }

    public static void InterfaceCollectionAdd(object? self, object? item, string tag)
    {
        if (JsRuntime.IsNullish(self)) throw new NullReferenceException();
        if (IsSetCarrier(self))
        {
            CarrierSetAdd(self, item, tag);
            return;
        }
        CarrierAdd(self, item);
    }

    public static void InterfaceCollectionClear(object? self)
    {
        if (JsRuntime.IsNullish(self)) throw new NullReferenceException();
        if (IsSetCarrier(self))
        {
            CarrierSetClear(self);
            return;
        }
        CarrierClear(self);
    }

    public static bool InterfaceCollectionRemove(object? self, object? item, string tag)
    {
        if (JsRuntime.IsNullish(self)) throw new NullReferenceException();
        if (IsSetCarrier(self)) return CarrierSetRemove(self, item, tag);
        return CarrierRemove(self, item, tag);
    }

    public static void InterfaceCollectionCopyTo(object? self, object? array, int arrayIndex) =>
        CarrierCopyTo(UnwrapView(self), array, arrayIndex);

    public static object? InterfaceListGetItem(object? self, int index) =>
        CarrierGetItem(UnwrapView(self), index);

    public static int InterfaceListIndexOf(object? self, object? item, string tag) =>
        CarrierIndexOf(UnwrapView(self), item, tag);

    public static void InterfaceListSetItem(object? self, int index, object? value)
    {
        RequireWritableCollectionView(self);
        CarrierSetItem(UnwrapView(self), index, value);
    }
}
