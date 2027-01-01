using SharpJs.Web;

namespace SharpJs.BCL;

/// <summary>
/// 集合载体的身份判定与可变序列语义。List&lt;T&gt;、HashSet&lt;T&gt;、只读包装和接口模块共用，同一操作只有一处定义。
/// </summary>
/// <remarks>
/// List&lt;T&gt; 和 T[] 都可由 JS Array 承载。只读包装、栈和队列也有自己的枚举顺序和版本规则。
/// 类型、私有存储和版本按对象身份查询，避免在数组上公开额外键或读取宿主的同名 getter。
/// </remarks>
[SharpJs.Web.Chunk("bcl/CollectionModule.js")]
internal static partial class CollectionModule
{
    private const string CollectionView = "readOnlyCollection", DictionaryView = "readOnlyDictionary";

    private const string ListKind = "list";
    internal const string SetKind = "set", DictionaryKind = "dictionary";

    internal const string PairKind = "pair";
    private const string KeyView = "keys", ValueView = "values";

    internal static bool IsKeyProjection(object? value) =>
        JsRuntime.Equal(CarrierKind(value), KeyView) || JsRuntime.Equal(CarrierKind(value), ValueView);

    internal static void RegisterKeyProjection(object view, object? storage, bool keys, string types, object? box)
    {
        RegisterSequence(view, keys ? KeyView : ValueView, types, box);
        State(view)!.Source = storage;
    }

    private static WeakMap<object, CollectionState>? _carriers;

    private static CollectionState? State(object? value) =>
        _carriers is null ? null : JsRuntime.GetIdentity(_carriers, value);

    private static CollectionState Attach(object value)
    {
        var state = new CollectionState();
        JsRuntime.SetIdentity(_carriers ??= new WeakMap<object, CollectionState>(), value, state);
        return state;
    }

    /// <summary>载体身份只在这里登记。各模块通过相同的弱表辨别值，避免修改其他模块的导入变量。</summary>
    internal static void RegisterCarrier(object value, string kind) =>
        Attach(value).Kind = kind;

    private static string? CarrierKind(object? value) => State(value)?.Kind;

    /// <summary>冻结发生在填充完成后。字典和集合通过可写接口调用时也必须拒绝修改。</summary>
    internal static object Freeze(object value, string keyType)
    {
        State(value)!.FrozenKeyType = keyType;
        return value;
    }

    internal static string? FrozenKeyType(object? value) => State(value)?.FrozenKeyType;

    internal static bool IsFrozen(object? value) => FrozenKeyType(value) != null;

    /// <summary>登记闭合元素的装箱信息。引用为 null，值类型为标签，枚举为声明表。</summary>
    internal static void RegisterSequence(object value, string kind, string types, object? box)
    {
        RegisterCarrier(value, kind);
        MetadataModule.TagResult(value, types).ElementBox = box;
    }

    /// <summary>一次登记列表身份、闭合类型、装箱信息和初始版本。</summary>
    /// <remarks>空列表也需要完整的元素类型。不能通过检查首项推断，尤其是非泛型枚举需要按原类型装箱。</remarks>
    internal static void RegisterListCarrier(object list, string types, object? box)
    {
        RegisterSequence(list, ListKind, types, box);
        State(list)!.Capacity = JsRuntime.Length(list);
    }

    /// <summary>List 的 Capacity 可由应用观察。长度继续由 JS Array 持有，容量变化不改变枚举版本。</summary>
    internal static int ListCapacity(object? list)
    {
        RequireListCarrier(list);
        return State(list)!.Capacity;
    }

    internal static void SetListCapacity(object? list, int capacity)
    {
        RequireListCarrier(list);
        if (capacity < JsRuntime.Length(list)) throw new ArgumentOutOfRangeException("value");
        State(list)!.Capacity = capacity;
    }

    internal static int GrowList(object? list, int minimum)
    {
        int capacity = ListCapacity(list);
        if (minimum <= capacity) return capacity;
        // 遵循 List<T>.GetNewCapacity 的初次分配和加倍规则，避免大容量翻倍时的整数溢出。
        int next = capacity == 0 ? 4 : capacity > 0x7FFFFFC7 / 2 ? 0x7FFFFFC7 : capacity * 2;
        if (next < minimum) next = minimum;
        State(list)!.Capacity = next;
        return next;
    }

    /// <summary>列表构造与 ToList 共用一次枚举和元素复制。两个入口的空参数名由 API 声明决定。</summary>
    internal static Array<object?> MaterializeList(object? source, string types, object? box, string parameter)
    {
        if (JsRuntime.IsNullish(source)) throw new ArgumentNullException(parameter);
        var list = ListT1Module.Create(types, box);
        ListT1Module.AddRange(list, source);
        return list;
    }

    internal static bool IsListCarrier(object? value) => JsRuntime.Equal(CarrierKind(value), ListKind);

    /// <summary>T[] 的载体：JS Array 或 TypedArray，且不是已登记的列表。</summary>
    internal static bool IsArrayCarrier(object? value) => IsSequenceCarrier(value) && !IsListCarrier(value);

    /// <summary>序列载体：列表或数组。只读包装不是序列，要先经 <see cref="UnwrapCollectionView"/> 取出被包装的载体。</summary>
    internal static bool IsSequenceCarrier(object? value) => JsRuntime.IsTypedArray(value) ||
        JsRuntime.IsArray(value) && !JsRuntime.Equal(MetadataModule.Read(value).TypeName, DecimalLayout.TypeName);

    internal static bool IsDictionaryCarrier(object? value) => JsRuntime.Equal(CarrierKind(value), DictionaryKind);

    internal static bool IsKeyValuePair(object? value) => JsRuntime.Equal(CarrierKind(value), PairKind);

    internal static bool IsSetCarrier(object? value) => JsRuntime.Equal(CarrierKind(value), SetKind);

    internal static bool IsCollectionView(object? value) => JsRuntime.Equal(CarrierKind(value), CollectionView);

    internal static bool IsDictionaryView(object? value) => JsRuntime.Equal(CarrierKind(value), DictionaryView);

    /// <summary>只读集合包装上的读操作落到被包装的载体；其他接收者原样返回。</summary>
    internal static object? UnwrapCollectionView(object? value) =>
        IsCollectionView(value) ? ViewSource(value) : value;

    /// <summary>只读字典包装上的读操作落到被包装的字典；其他接收者原样返回。</summary>
    internal static object? UnwrapDictionaryView(object? value) =>
        IsDictionaryView(value) ? ViewSource(value) : value;

    /// <summary>解开任意一种只读包装，供同时面向集合与字典接口的成员（如 Count）使用。</summary>
    internal static object? UnwrapView(object? value)
    {
        var kind = CarrierKind(value);
        if (JsRuntime.Equal(kind, CollectionView) || JsRuntime.Equal(kind, DictionaryView) || IsKeyProjection(value)) return ViewSource(value);
        return value;
    }

    /// <summary>创建只读集合包装。它保持对 <paramref name="source"/> 的实时观察，并带可枚举协议。</summary>
    internal static object? CreateCollectionView(object? source, string types, object? box, object? instance = null) =>
        CreateView(CollectionView, source, types, box, instance);

    /// <summary>创建只读字典包装。</summary>
    internal static object? CreateDictionaryView(object? source, string types, object? box, object? instance = null) =>
        CreateView(DictionaryView, source, types, box, instance);

    private static object? CreateView(string kind, object? source, string types, object? box, object? instance)
    {
        var view = instance ?? JsRuntime.NewObject();
        if (instance is null) RegisterSequence(view, kind, types, box);
        else
        {
            // 派生实例已有托管原型和实际类型图。基构造只登记集合状态，不能将它重新标成基类。
            RegisterCarrier(view, kind);
            MetadataModule.Define(view).ElementBox = box;
        }
        BindView(view, source);
        return view;
    }

    /// <summary>只读包装和分组每次枚举都打开独立的源游标。源元素不会被暴露为包装上的业务键。</summary>
    internal static unsafe void BindView(object view, object? source)
    {
        var state = State(view) ?? Attach(view);
        state.Source = source;
        JsRuntime.SetIterator(view, JsRuntime.BindReceiver(JsRuntime.Function(&GetIterator), source));
    }

    internal static object? ViewSource(object? view) => State(view)!.Source;

    /// <summary>
    /// 要求接收者是可变列表。null、只读包装和数组分别对应 CLR 的三种失败：空引用、只读、定长。
    /// </summary>
    private static void RequireListCarrier(object? value)
    {
        if (JsRuntime.IsNullish(value)) throw new NullReferenceException();
        if (IsListCarrier(value)) return;
        if (IsCollectionView(value)) throw new NotSupportedException("Collection is read-only.");
        if (IsSequenceCarrier(value)) throw new NotSupportedException("Collection has a fixed size.");
        throw new NotSupportedException("Collection is not a mutable list.");
    }

    /// <summary>只读集合同步失败。调用方在读取被包装的载体之前检查。</summary>
    private static void RequireWritableCollectionView(object? value)
    {
        if (JsRuntime.IsNullish(value)) throw new NullReferenceException();
        if (IsCollectionView(value)) throw new NotSupportedException("Collection is read-only.");
    }

    /// <summary>只读字典的写入统一失败。</summary>
    internal static void RequireWritableDictionaryView(object? value)
    {
        if (JsRuntime.IsNullish(value)) throw new NullReferenceException();
        if (IsDictionaryView(value) || IsFrozen(value)) throw new NotSupportedException("Collection is read-only.");
    }

    // ---- 可变列表与数组的读写。List<T> 模块与接口模块共用，保证两处的边界检查和版本递增一致 ----

    /// <summary>修改已登记的列表后递增版本。原生数组的元素替换不使枚举器失效。</summary>
    private static void MarkChanged(object? list)
    {
        if (!IsListCarrier(list)) return;
        InvalidateCursors(list);
    }

    /// <summary>各载体决定哪些修改会使枚举器失效。读取版本、推进及重置共用同一存储。</summary>
    internal static void InvalidateCursors(object? storage)
    {
        var state = State(storage)!;
        if (state.Concurrent) return;
        state.Version = unchecked(state.Version + 1);
    }

    /// <summary>游标只复制版本号。源集合的下一次修改不能同步改变迭代器记录的版本。</summary>
    internal static void CaptureVersion(object cursor, object? storage) =>
        Attach(cursor).Version = State(storage)!.Version;

    internal static void CheckVersion(object? cursor, object? storage)
    {
        if (State(cursor) is { } snapshot && snapshot.Version != State(storage)!.Version)
            throw new InvalidOperationException(FrameworkResources.InvalidOperation_EnumFailedVersion);
    }

    /// <summary>读取序列元素，越界时抛出 <see cref="ArgumentOutOfRangeException"/>。</summary>
    internal static object? CarrierGetItem(object? sequence, int index)
    {
        if (JsRuntime.IsNullish(sequence)) throw new NullReferenceException();
        if (index < 0 || index >= JsRuntime.Length(sequence)) throw new ArgumentOutOfRangeException("index");
        return JsRuntime.GetIndex(ManagedElements(sequence), index);
    }

    /// <summary>写入序列元素，越界时抛出 <see cref="ArgumentOutOfRangeException"/>。</summary>
    internal static void CarrierSetItem(object? sequence, int index, object? value)
    {
        if (JsRuntime.IsNullish(sequence)) throw new NullReferenceException();
        if (index < 0 || index >= JsRuntime.Length(sequence)) throw new ArgumentOutOfRangeException("index");
        JsRuntime.SetIndex(sequence, index, value);
        MarkChanged(sequence);
    }

    internal static void CarrierAdd(object? list, object? item)
    {
        RequireListCarrier(list);
        GrowList(list, JsRuntime.Length(list) + 1);
        JsRuntime.Push(list, item);
        MarkChanged(list);
    }

    /// <summary>按闭合元素类型比较。引用数组通过非泛型 Array.IndexOf 调用对象重写，列表使用默认比较器。</summary>
    internal static bool CarrierContains(object? sequence, object? item, string tag) =>
        CarrierIndexOf(sequence, item, tag) >= 0;

    internal static int CarrierIndexOf(object? sequence, object? item, string tag, bool reverse = false)
        => IndexOfRange(RuntimeModule.EnsureNotNull(sequence), item, tag, 0, JsRuntime.Length(sequence), reverse);

    internal static int IndexOfRange(object? sequence, object? item, string tag, int start, int count, bool reverse)
    {
        bool objects = RuntimeModule.IsReferenceArray(sequence);
        sequence = ManagedElements(sequence);
        for (int offset = 0; offset < count; offset++)
        {
            int i = start + (reverse ? count - offset - 1 : offset);
            var value = JsRuntime.GetIndex(sequence, i);
            // Array.IndexOf 对 null 直接找空槽，不会执行元素的 Equals(null)。
            if (JsRuntime.IsNullish(item) ? JsRuntime.IsNullish(value) :
                objects ? RuntimeModule.FieldEquals(value, item, tag) : RuntimeModule.ValueEquals(value, item, tag)) return i;
        }
        return -1;
    }

    /// <summary>只删除第一个匹配项，与 List&lt;T&gt;.Remove 一致。</summary>
    internal static bool CarrierRemove(object? list, object? item, string tag)
    {
        RequireListCarrier(list);
        var index = CarrierIndexOf(list, item, tag);
        if (index < 0) return false;
        JsRuntime.SpliceRemove(list, index, 1);
        MarkChanged(list);
        return true;
    }

    internal static void CarrierRemoveAt(object? list, int index)
    {
        RequireListCarrier(list);
        if (index < 0 || index >= JsRuntime.Length(list)) throw new ArgumentOutOfRangeException("index");
        JsRuntime.SpliceRemove(list, index, 1);
        MarkChanged(list);
    }

    /// <summary>空范围不改变版本。先核实区间，避免 JS splice 把过大的索引截到末尾。</summary>
    internal static void CarrierRemoveRange(object? list, int index, int count)
    {
        RequireListCarrier(list);
        if (index < 0) throw new ArgumentOutOfRangeException("index");
        if (count < 0) throw new ArgumentOutOfRangeException("count");
        if (index > JsRuntime.Length(list) - count) throw new ArgumentException("Invalid offset and length.");
        if (count == 0) return;
        JsRuntime.SpliceRemove(list, index, count);
        MarkChanged(list);
    }

    /// <summary>插入允许等于 Count 的下标，与 List&lt;T&gt;.Insert 一致。</summary>
    internal static void CarrierInsert(object? list, int index, object? item)
    {
        RequireListCarrier(list);
        if (index < 0 || index > JsRuntime.Length(list)) throw new ArgumentOutOfRangeException("index");
        GrowList(list, JsRuntime.Length(list) + 1);
        JsRuntime.SpliceInsert(list, index, item);
        MarkChanged(list);
    }

    internal static void CarrierClear(object? list)
    {
        RequireListCarrier(list);
        JsRuntime.Truncate(list);
        MarkChanged(list);
    }

    /// <summary>列表和数组的 CopyTo 遵循 Array.Copy 的异常和复制规则，包含逐项检查协变引用。</summary>
    internal static void CarrierCopyTo(object? sequence, object? array, int arrayIndex)
    {
        if (JsRuntime.IsNullish(sequence)) throw new NullReferenceException();
        if (JsRuntime.IsNullish(array)) throw new ArgumentNullException("destinationArray");
        if (arrayIndex < 0) throw new ArgumentOutOfRangeException("destinationIndex");
        int count = JsRuntime.Length(sequence);
        if (count > JsRuntime.Length(array) - arrayIndex)
            throw new ArgumentException("Not enough space is available in the destination array.", "destinationArray");
        bool copy = MetadataModule.Read(array).CopyElements;
        bool reference = RuntimeModule.IsReferenceArray(array);
        for (int i = 0; i < count; i++)
            ArrayModule.WriteCopiedElement(array, arrayIndex + i, copy, reference, JsRuntime.GetIndex(sequence, i));
    }

    /// <summary>ICollection&lt;T&gt;.Count 在各类载体上的取值：字典和集合不是序列，按各自的存储计数。</summary>
    /// <remarks>调用方须先解开只读包装。</remarks>
    internal static int CarrierCount(object? collection)
    {
        if (JsRuntime.IsNullish(collection)) throw new NullReferenceException();
        if (State(collection)?.Buffer is { } items) return items.Length;
        return IsDictionaryCarrier(collection) || IsSetCarrier(collection)
            ? JsRuntime.GetInt32(collection, "$count") : JsRuntime.Length(collection);
    }

    /// <summary>
    /// 只读包装和固定长度的数组返回 true。字典经键值对集合接口仍可写。
    /// </summary>
    private static bool CarrierIsReadOnly(object? collection)
    {
        if (JsRuntime.IsNullish(collection)) throw new NullReferenceException();
        return IsCollectionView(collection) || IsDictionaryView(collection) || IsKeyProjection(collection) ||
            IsArrayCarrier(collection) || IsFrozen(collection);
    }

    internal static bool CarrierSetContains(object? set, object? item, string tag)
    {
        RequireSetCarrier(set);
        return KeyCollectionModule.KeySlot(set, item, tag, false, false) >= 0;
    }

    internal static bool CarrierSetAdd(object? set, object? item, string tag)
    {
        RequireSetCarrier(set, true);
        return KeyCollectionModule.KeySlot(set, item, tag, true, false) < 0;
    }

    internal static bool CarrierSetRemove(object? set, object? item, string tag)
    {
        RequireSetCarrier(set, true);
        return KeyCollectionModule.KeySlot(set, item, tag, false, true) >= 0;
    }

    internal static void CarrierSetClear(object? set)
    {
        RequireSetCarrier(set, true);
        KeyCollectionModule.ResetKeyStorage(set, false);
    }

    /// <summary>先检查集合身份，写操作还须在比较键前拒绝冻结集合。</summary>
    private static void RequireSetCarrier(object? value, bool writing = false)
    {
        if (JsRuntime.IsNullish(value)) throw new NullReferenceException();
        if (!IsSetCarrier(value)) throw new NotSupportedException("Collection is not a set.");
        if (writing && IsFrozen(value)) throw new NotSupportedException("Collection is read-only.");
    }

    // ---- 接口成员的载体入口：先解开只读包装，再走上面的共享语义 ----

    internal static int InterfaceCollectionCount(object? self) => CarrierCount(UnwrapView(self));

    internal static bool InterfaceCollectionIsReadOnly(object? self) => CarrierIsReadOnly(self);

    internal static bool InterfaceCollectionContains(object? self, object? item, string tag)
    {
        if (JsRuntime.IsNullish(self)) throw new NullReferenceException();
        var source = UnwrapView(self);
        if (IsKeyProjection(self))
            return JsRuntime.Equal(CarrierKind(self), KeyView) ? DictionaryT2Module.ContainsKey(source, item, tag)
                : KeyCollectionModule.ContainsValue(source, item, tag);
        if (IsSetCarrier(source)) return CarrierSetContains(source, item, tag);
        if (IsDictionaryCarrier(source)) return DictionaryT2Module.MatchDictionaryPair(source, item, false);
        return CarrierContains(source, item, tag);
    }

    internal static void InterfaceCollectionAdd(object? self, object? item, string tag)
    {
        RequireWritableDictionaryView(self);
        if (IsSetCarrier(self))
        {
            CarrierSetAdd(self, item, tag);
            return;
        }
        if (IsDictionaryCarrier(self))
        {
            var types = DictionaryT2Module.DictionaryTypes(self);
            DictionaryT2Module.Add(self, KeyValuePairT2Module.GetKey(item), KeyValuePairT2Module.GetValue(item), types[0]);
            return;
        }
        if (IsKeyProjection(self)) throw new NotSupportedException("Collection is read-only.");
        CarrierAdd(self, item);
    }

    internal static void InterfaceCollectionClear(object? self)
    {
        RequireWritableDictionaryView(self);
        if (IsSetCarrier(self)) CarrierSetClear(self);
        else if (IsDictionaryCarrier(self)) DictionaryT2Module.Clear(self);
        else if (IsKeyProjection(self)) throw new NotSupportedException("Collection is read-only.");
        else CarrierClear(self);
    }

    internal static bool InterfaceCollectionRemove(object? self, object? item, string tag)
    {
        RequireWritableDictionaryView(self);
        if (IsSetCarrier(self)) return CarrierSetRemove(self, item, tag);
        if (IsDictionaryCarrier(self)) return DictionaryT2Module.MatchDictionaryPair(self, item, true);
        if (IsKeyProjection(self)) throw new NotSupportedException("Collection is read-only.");
        return CarrierRemove(self, item, tag);
    }

    internal static void InterfaceCollectionCopyTo(object? self, object? array, int arrayIndex)
    {
        var source = UnwrapView(self);
        if (IsSetCarrier(source) || IsDictionaryCarrier(source))
            KeyCollectionModule.CopyKeyEntries(source, array, arrayIndex, JsRuntime.GetInt32(source, "$count"),
                IsKeyProjection(self) ? JsRuntime.ObjectText(JsRuntime.Get(self, "$field")) : null);
        else CarrierCopyTo(source, array, arrayIndex);
    }

    internal static object? InterfaceListGetItem(object? self, int index) =>
        CarrierGetItem(UnwrapView(self), index);

    internal static int InterfaceListIndexOf(object? self, object? item, string tag) =>
        CarrierIndexOf(UnwrapView(self), item, tag);

    internal static void InterfaceListSetItem(object? self, int index, object? value)
    {
        RequireWritableCollectionView(self);
        CarrierSetItem(UnwrapView(self), index, value);
    }
}
