using SharpJs.Web;

namespace SharpJs.Runtime;

/// <summary>
/// 集合载体的身份判定与可变序列语义。List&lt;T&gt;、HashSet&lt;T&gt;、只读包装和接口模块共用，同一操作只有一处定义。
/// </summary>
/// <remarks>
/// List&lt;T&gt; 与 T[] 都以 JS Array 为载体（基元元素为 TypedArray），外形无法区分。只有 List 的构造点与 ToList
/// 会登记。只读包装的 <c>$items</c> 保存被包装的载体。使用 WeakMap 检查实际身份，避免读取宿主对象的同名 getter。
/// </remarks>
public static partial class RuntimeModule
{
    private const string CollectionView = "readOnlyCollection", DictionaryView = "readOnlyDictionary";
    private const string ListKind = "list", SetKind = "set", DictionaryKind = "dictionary";
    private const string PairKind = "pair";
    private static WeakMap<object, string>? _carriers;

    private static string? CarrierKind(object? value) =>
        _carriers is null ? null : JsRuntime.GetIdentity(_carriers, value);

    /// <summary>登记自举返回值的实际类型和可被程序观察的接口。第一项始终为实际类型。</summary>
    private static void TagResult(object? value, string types)
    {
        var tags = JsRuntime.SplitTags(types);
        JsRuntime.Set(value, "$type", tags[0]);
        JsRuntime.Set(value, "$types", tags);
    }

    /// <summary>登记闭合元素的装箱信息。引用为 null，值类型为标签，枚举为声明表。</summary>
    private static void RegisterSequence(object value, string kind, string types, object? box)
    {
        JsRuntime.SetIdentity(_carriers ??= new WeakMap<object, string>(), value, kind);
        TagResult(value, types);
        JsRuntime.Set(value, "$elementBox", box);
    }

    /// <summary>一次登记列表身份、闭合类型、装箱信息和初始版本。</summary>
    /// <remarks>空列表也需要完整的元素类型。不能通过检查首项推断，尤其是非泛型枚举需要按原类型装箱。</remarks>
    public static void RegisterListCarrier(object list, string types, object? box)
    {
        RegisterSequence(list, ListKind, types, box);
        JsRuntime.SetInt32(list, JsRuntime.ListVersion, 0);
    }

    public static bool IsListCarrier(object? value) => JsRuntime.Equal(CarrierKind(value), ListKind);

    /// <summary>T[] 的载体：JS Array 或 TypedArray，且不是已登记的列表。</summary>
    public static bool IsArrayCarrier(object? value) => IsSequenceCarrier(value) && !IsListCarrier(value);

    /// <summary>序列载体：列表或数组。只读包装不是序列，要先经 <see cref="UnwrapCollectionView"/> 取出被包装的载体。</summary>
    public static bool IsSequenceCarrier(object? value) => JsRuntime.IsArray(value) || JsRuntime.IsTypedArray(value);

    public static bool IsDictionaryCarrier(object? value) => JsRuntime.Equal(CarrierKind(value), DictionaryKind);

    private static bool IsKeyValuePair(object? value) => JsRuntime.Equal(CarrierKind(value), PairKind);

    public static bool IsSetCarrier(object? value) => JsRuntime.Equal(CarrierKind(value), SetKind);

    public static bool IsCollectionView(object? value) => JsRuntime.Equal(CarrierKind(value), CollectionView);

    public static bool IsDictionaryView(object? value) => JsRuntime.Equal(CarrierKind(value), DictionaryView);

    /// <summary>只读集合包装上的读操作落到被包装的载体；其他接收者原样返回。</summary>
    public static object? UnwrapCollectionView(object? value) =>
        IsCollectionView(value) ? JsRuntime.Get(value, "$items") : value;

    /// <summary>只读字典包装上的读操作落到被包装的字典；其他接收者原样返回。</summary>
    public static object? UnwrapDictionaryView(object? value) =>
        IsDictionaryView(value) ? JsRuntime.Get(value, "$items") : value;

    /// <summary>解开任意一种只读包装，供同时面向集合与字典接口的成员（如 Count）使用。</summary>
    public static object? UnwrapView(object? value)
    {
        var kind = CarrierKind(value);
        if (JsRuntime.Equal(kind, CollectionView) || JsRuntime.Equal(kind, DictionaryView)) return JsRuntime.Get(value, "$items");
        return value;
    }

    /// <summary>创建只读集合包装。它保持对 <paramref name="source"/> 的实时观察，并带可枚举协议。</summary>
    public static object? CreateCollectionView(object? source, string types, object? box) =>
        CreateView(CollectionView, source, types, box);

    /// <summary>创建只读字典包装。</summary>
    public static object? CreateDictionaryView(object? source, string types, object? box) =>
        CreateView(DictionaryView, source, types, box);

    private static unsafe object? CreateView(string kind, object? source, string types, object? box)
    {
        var view = JsRuntime.NewObject();
        RegisterSequence(view, kind, types, box);
        JsRuntime.Set(view, "$items", source);
        // 包装不是数组，枚举时每次取被包装载体的一个新迭代器。
        JsRuntime.SetIterator(view, JsRuntime.BindReceiver(JsRuntime.Function(&OpenViewCursor), view));
        return view;
    }

    private static object? OpenViewCursor(object? view) => GetIterator(JsRuntime.Get(view, "$items"));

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

    /// <summary>修改已登记的列表后递增版本。原生数组的元素替换不使枚举器失效。</summary>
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
        return JsRuntime.GetIndex(ManagedElements(sequence), index);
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
        sequence = ManagedElements(sequence);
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

    /// <summary>列表和数组的 CopyTo 遵循 Array.Copy 的异常和复制规则，包含逐项检查协变引用。</summary>
    public static void CarrierCopyTo(object? sequence, object? array, int arrayIndex)
    {
        if (JsRuntime.IsNullish(sequence)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(array)) throw new ArgumentNullException("destinationArray");
        if (arrayIndex < 0) throw new ArgumentOutOfRangeException("destinationIndex");
        int count = JsRuntime.Length(sequence);
        if (count > JsRuntime.Length(array) - arrayIndex)
            throw new ArgumentException("Not enough space is available in the destination array.", "destinationArray");
        bool copy = JsRuntime.GetBoolean(array, "$elemIsStruct");
        bool reference = JsRuntime.GetBoolean(array, "$isRefArray");
        for (int i = 0; i < count; i++)
            WriteCopiedElement(array, arrayIndex + i, copy, reference, JsRuntime.GetIndex(sequence, i));
    }

    /// <summary>ICollection&lt;T&gt;.Count 在各类载体上的取值：字典和集合不是序列，按各自的存储计数。</summary>
    /// <remarks>调用方须先解开只读包装。</remarks>
    public static int CarrierCount(object? collection)
    {
        if (JsRuntime.IsNullish(collection)) throw new NullReferenceException();
        return IsDictionaryCarrier(collection) || IsSetCarrier(collection)
            ? JsRuntime.GetInt32(collection, "$count") : JsRuntime.Length(collection);
    }

    /// <summary>
    /// 只读包装和固定长度的数组返回 true。字典经键值对集合接口仍可写。
    /// </summary>
    public static bool CarrierIsReadOnly(object? collection)
    {
        if (JsRuntime.IsNullish(collection)) throw new NullReferenceException();
        return IsCollectionView(collection) || IsDictionaryView(collection) || IsArrayCarrier(collection);
    }

    public static bool CarrierSetContains(object? set, object? item, string tag)
    {
        RequireSetCarrier(set);
        return KeySlot(set, item, tag, false, false) >= 0;
    }

    public static bool CarrierSetAdd(object? set, object? item, string tag)
    {
        RequireSetCarrier(set);
        return KeySlot(set, item, tag, true, false) < 0;
    }

    public static bool CarrierSetRemove(object? set, object? item, string tag)
    {
        RequireSetCarrier(set);
        return KeySlot(set, item, tag, false, true) >= 0;
    }

    public static void CarrierSetClear(object? set)
    {
        RequireSetCarrier(set);
        ResetKeyStorage(set, false);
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
        var source = UnwrapView(self);
        if (IsSetCarrier(source)) return CarrierSetContains(source, item, tag);
        if (IsDictionaryCarrier(source)) return MatchDictionaryPair(source, item, false);
        return CarrierContains(source, item, tag);
    }

    public static void InterfaceCollectionAdd(object? self, object? item, string tag)
    {
        if (JsRuntime.IsNullish(self)) throw new NullReferenceException();
        if (IsSetCarrier(self))
        {
            CarrierSetAdd(self, item, tag);
            return;
        }
        if (IsDictionaryCarrier(self))
        {
            var types = DictionaryTypes(self);
            DictionaryAddValue(self, GetKeyValuePairKey(item), GetKeyValuePairValue(item), types[0]);
            return;
        }
        if (IsDictionaryView(self)) throw new NotSupportedException("Collection is read-only.");
        CarrierAdd(self, item);
    }

    public static void InterfaceCollectionClear(object? self)
    {
        if (JsRuntime.IsNullish(self)) throw new NullReferenceException();
        if (IsSetCarrier(self)) CarrierSetClear(self);
        else if (IsDictionaryCarrier(self)) DictionaryClear(self);
        else if (IsDictionaryView(self)) throw new NotSupportedException("Collection is read-only.");
        else CarrierClear(self);
    }

    public static bool InterfaceCollectionRemove(object? self, object? item, string tag)
    {
        if (JsRuntime.IsNullish(self)) throw new NullReferenceException();
        if (IsSetCarrier(self)) return CarrierSetRemove(self, item, tag);
        if (IsDictionaryCarrier(self)) return MatchDictionaryPair(self, item, true);
        if (IsDictionaryView(self)) throw new NotSupportedException("Collection is read-only.");
        return CarrierRemove(self, item, tag);
    }

    public static void InterfaceCollectionCopyTo(object? self, object? array, int arrayIndex)
    {
        var source = UnwrapView(self);
        if (IsSetCarrier(source) || IsDictionaryCarrier(source))
            CopyKeyEntries(source, array, arrayIndex, JsRuntime.GetInt32(source, "$count"));
        else CarrierCopyTo(source, array, arrayIndex);
    }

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
